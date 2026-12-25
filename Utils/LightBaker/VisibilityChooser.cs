using System.Collections.Concurrent;
using System.Numerics;

namespace LightBaker;

/// <summary>
/// Chooses again which probes the surfaces in a part of a cell read. The rays of <see cref="Placer"/> end in the middle of the part,
/// and a wall can stand between it and the surfaces. Neighbours get nearly the same light at their border, so that nobody sees it.
/// </summary>
public sealed class VisibilityChooser(EmbreeScene p_Rays, PlaceSampler p_Sampler, ProbeGrid p_Grid, int p_Threads)
{
    private const float c_PlacesPerSquareMetre = 16.0f;
    private const int c_MostBacks = 4;
    private const float c_SmallestSpace = 0.5f;

    /// <summary>A part is chosen again if this weight of one look is on probes with a wrong bit.</summary>
    private const float c_WrongWeight = 0.05f;
    private const int c_LooksPerPart = 64;

    private const float c_SmallestLight = 0.0005f;
    /// <summary>In stops, squared.</summary>
    private const float c_LargestError = 9.0f;
    /// <summary>Too bright counts more than too dark by this factor more in the dark, and the same in light far above <see cref="c_DarkLight"/>.</summary>
    private const float c_PriceOfLeak = 1.0f;
    private const float c_DarkLight = 0.01f;
    private const float c_PriceOfBorder = 3.0f;
    private const float c_PriceOfChange = 0.01f;
    private const float c_SmallestGain = 1.0f;
    /// <summary>For parts with a corner in a wall, which have surfaces that no other probe sees.</summary>
    private const float c_SmallestGainInWall = 0.5f;
    /// <summary>The first turn has the parts with an even sum of X, Y and Z, the second the others, and so on.</summary>
    private const int c_Turns = 6;

    private const int c_Sets = 1 << 8;
    private const int c_PartsPerBatch = 2048;
    private const int c_CellsPerStrip = 1 << 13;

    /// <summary>One time that the game looks for the light of a surface.</summary>
    /// <param name="Place">In cells.</param>
    /// <param name="Number">Random, for the choice between the looks of a part.</param>
    private readonly record struct Look(Vector3 Position, Vector3 Normal, Vector3 Place, int Number)
    {
        /// <summary>The part of the cell, half as large as a cell.</summary>
        public Cell Part => Cell.At(Place * 2.0f);
    }

    /// <summary>A part of a cell for which a set of corners is chosen. Bit i of a set is corner i.</summary>
    /// <param name="Baked">The set before the choice.</param>
    /// <param name="Existing">The corners with a probe.</param>
    /// <param name="SmallestGain">A set with a smaller gain than this is not taken.</param>
    /// <param name="Errors">The mean error of the looks with each set.</param>
    private sealed record Part(Cell Place, int Baked, int Existing, float SmallestGain, List<Look> Looks, float[] Errors);

    private static readonly Cell[] s_Neighbours = [new(-1, 0, 0), new(1, 0, 0), new(0, -1, 0), new(0, 1, 0), new(0, 0, -1), new(0, 0, 1)];

    private readonly (float Low, float High)[] m_Extents = p_Sampler.FindExtents();
    private readonly ParallelOptions m_Parallel = new() { MaxDegreeOfParallelism = p_Threads };
    /// <summary>For the probes of a strip the brightness at each time.</summary>
    private Dictionary<Cell, Vector4[]> m_Brightness = [];

    /// <returns>The number of parts with a wrong bit.</returns>
    public int Choose(ILightBaker p_Baker)
    {
        var s_Count = 0;
        foreach (var (s_First, s_End) in p_Grid.SplitIntoStrips(c_CellsPerStrip))
        {
            // The garbage of a strip needs as much memory as the grids
            GC.Collect();
            m_Brightness = p_Grid.Probes.Where(p_Pair => p_Pair.Key.X >= s_First - 1 && p_Pair.Key.X <= s_End + 1)
                .ToDictionary(p_Pair => p_Pair.Key, p_Pair => Enumerable.Range(0, GridLight.TimeCount).Select(p_Pair.Value.Light!.GetBrightness).ToArray());
            s_Count += ChooseInStrip(p_Baker, p_Grid.Cells.Where(p_Cell => p_Cell.X >= s_First && p_Cell.X < s_End).ToHashSet());
        }

        return s_Count;
    }

    private int ChooseInStrip(ILightBaker p_Baker, HashSet<Cell> p_Cells)
    {
        var s_Parts = FindParts(p_Cells);
        FindLooks(p_Cells, s_Parts);

        foreach (var s_Batch in s_Parts.Chunk(c_PartsPerBatch))
        {
            var s_Light = BakeLooks(p_Baker, s_Batch);
            var s_Firsts = new int[s_Batch.Length];
            for (var i = 1; i < s_Batch.Length; ++i)
                s_Firsts[i] = s_Firsts[i - 1] + s_Batch[i - 1].Looks.Count * GridLight.TimeCount;

            Parallel.For(0, s_Batch.Length, m_Parallel, i =>
            {
                foreach (var (s_Number, s_Look) in s_Batch[i].Looks.Index())
                    AddErrors(s_Batch[i].Errors, s_Look, s_Light.AsSpan(s_Firsts[i] + s_Number * GridLight.TimeCount), c_PriceOfLeak, 1.0f / s_Batch[i].Looks.Count);
            });
        }

        ChooseSets(s_Parts, p_Part => p_Part.Errors);
        HashSet<Cell> s_Changed = [];
        for (var s_Turn = 0; s_Turn < c_Turns; ++s_Turn)
        {
            // From the third turn on, only those next to a change of the turn before can change
            var s_IsNew = s_Turn < 2;
            s_Changed = ChooseSets([.. s_Parts.Where(p_Part => (p_Part.Place.X + p_Part.Place.Y + p_Part.Place.Z & 1) == s_Turn % 2 &&
                                                               (s_IsNew || s_Neighbours.Any(p_Offset => s_Changed.Contains(p_Part.Place + p_Offset))))], AddErrorsOfBorder);
        }

        return s_Parts.Length;
    }

    /// <summary>The parts with a wrong bit or without any.</summary>
    private Part[] FindParts(HashSet<Cell> p_Cells)
    {
        var s_Wrong = new ConcurrentDictionary<Cell, bool>();
        ForEachLook(p_Cells, p_Look => !s_Wrong.ContainsKey(p_Look.Part) && HasWrongBit(p_Look), p_Look => s_Wrong.TryAdd(p_Look.Part, true));

        return Array.ConvertAll([.. s_Wrong.Keys.Order()], p_Place =>
        {
            var (s_Set, s_Existing, s_SmallestGain) = (0, 0, c_SmallestGain);
            foreach (var (i, (s_Corner, s_Bit)) in FindCorners(p_Place).Index())
            {
                if (!p_Grid.Probes.TryGetValue(s_Corner, out var s_Probe))
                    continue;

                if (s_Probe.Position != null)
                    s_SmallestGain = c_SmallestGainInWall;

                s_Existing |= 1 << i;
                s_Set |= (int)(s_Probe.Visibility >> s_Bit & 1) << i;
            }

            return new Part(p_Place, s_Set, s_Existing, s_SmallestGain, new List<Look>(c_LooksPerPart), new float[c_Sets]);
        });
    }

    /// <summary>Finds for each part the visible looks with the lowest numbers.</summary>
    private void FindLooks(HashSet<Cell> p_Cells, Part[] p_Parts)
    {
        var s_Parts = p_Parts.ToDictionary(p_Part => p_Part.Place);

        // The highest number is the last one
        bool IsWanted(List<Look> p_Looks, in Look p_Look) => p_Looks.Count < c_LooksPerPart || p_Look.Number < p_Looks[^1].Number;

        ForEachLook(p_Cells, p_Look =>
        {
            if (!s_Parts.TryGetValue(p_Look.Part, out var s_Part))
                return false;

            lock (s_Part)
                return IsWanted(s_Part.Looks, p_Look);
        }, p_Look =>
        {
            var s_Part = s_Parts[p_Look.Part];

            lock (s_Part)
            {
                if (!IsWanted(s_Part.Looks, p_Look))
                    return;

                if (s_Part.Looks.Count == c_LooksPerPart)
                    s_Part.Looks.RemoveAt(c_LooksPerPart - 1);

                var s_Index = s_Part.Looks.FindIndex(p_Other => p_Other.Number > p_Look.Number);
                s_Part.Looks.Insert(s_Index < 0 ? s_Part.Looks.Count : s_Index, p_Look);
            }
        });
    }

    /// <summary>Random looks from all surfaces into some cells, without those that nobody can see.</summary>
    private void ForEachLook(HashSet<Cell> p_Cells, Func<Look, bool> p_IsWanted, Action<Look> p_Use)
    {
        var s_Low = (p_Cells.Min(p_Cell => p_Cell.X) - 1) * p_Grid.CellSize;
        var s_High = (p_Cells.Max(p_Cell => p_Cell.X) + 2) * p_Grid.CellSize;

        Parallel.For(0, p_Sampler.PieceCount, m_Parallel, i =>
        {
            if (m_Extents[i].High < s_Low || m_Extents[i].Low > s_High)
                return;

            var s_Random = new Random(i);

            foreach (var (s_Position, s_Normal) in p_Sampler.FindInPiece(i, c_PlacesPerSquareMetre, (p_Low, p_High) => IsNear(p_Cells, p_Low, p_High), s_Random))
            {
                var s_First = new Look(s_Position, s_Normal, s_Position / p_Grid.CellSize + s_Normal * Placer.ReadOffset, s_Random.Next());
                if (!p_Grid.Cells.Contains(Cell.At(s_First.Place)))
                    continue;

                var s_Second = s_First with { Number = s_Random.Next() };
                if (FindCamera(s_Position, s_Normal, s_Random) is { } s_Camera)
                    s_Second = s_Second with { Place = FindSecondPlace(s_Position, s_Normal, s_Camera) };

                var s_IsFirstWanted = p_Cells.Contains(Cell.At(s_First.Place)) && p_IsWanted(s_First);
                var s_IsSecondWanted = s_Second.Place != s_First.Place && p_Cells.Contains(Cell.At(s_Second.Place)) && p_IsWanted(s_Second);
                if (!s_IsFirstWanted && !s_IsSecondWanted || !p_Sampler.IsVisible(s_Position, s_Normal, c_MostBacks, c_SmallestSpace, new Random(s_First.Number)))
                    continue;

                if (s_IsFirstWanted)
                    p_Use(s_First);
                if (s_IsSecondWanted)
                    p_Use(s_Second);
            }
        });
    }

    private bool IsNear(HashSet<Cell> p_Cells, Vector3 p_Low, Vector3 p_High)
    {
        var s_Low = Cell.At(p_Low / p_Grid.CellSize - new Vector3(Placer.ReadOffset));
        var s_High = Cell.At(p_High / p_Grid.CellSize + new Vector3(Placer.ReadOffset));

        for (var x = s_Low.X; x <= s_High.X; ++x)
        {
            for (var y = s_Low.Y; y <= s_High.Y; ++y)
            {
                for (var z = s_Low.Z; z <= s_High.Z; ++z)
                {
                    if (p_Cells.Contains(new Cell(x, y, z)))
                        return true;
                }
            }
        }

        return false;
    }

    /// <summary>A place from which somebody can see the surface.</summary>
    private Vector3? FindCamera(Vector3 p_Position, Vector3 p_Normal, Random p_Random)
    {
        const float c_SmallestDistance = 0.5f;
        const float c_LargestDistance = 12.0f;
        var s_Origin = p_Position + p_Normal * 0.02f;
        var s_Direction = Vector3.Normalize(PlaceSampler.FindDirection(p_Random) + p_Normal * 1.05f);
        var s_Share = 0.3f + 0.65f * p_Random.NextSingle();

        var s_Distance = c_LargestDistance;
        if (p_Rays.Trace(s_Origin, s_Direction, out var s_Hit))
        {
            if (s_Hit.IsBackFace || s_Hit.Distance < c_SmallestDistance)
                return null;

            s_Distance = MathF.Min(s_Distance, s_Hit.Distance);
        }

        return s_Origin + s_Direction * (s_Distance * s_Share);
    }

    /// <summary>Where the game looks when the first look finds only probes behind a wall.</summary>
    private Vector3 FindSecondPlace(Vector3 p_Position, Vector3 p_Normal, Vector3 p_Camera)
    {
        const float c_NormalOffset = 0.15f;
        const float c_CameraOffset = 0.35f;
        const float c_MostOfWay = 0.9f;
        var s_ToCamera = (p_Camera - p_Position) / p_Grid.CellSize;
        var s_Distance = s_ToCamera.Length();
        return p_Position / p_Grid.CellSize + p_Normal * c_NormalOffset + s_ToCamera * MathF.Min(c_CameraOffset / s_Distance, c_MostOfWay);
    }

    /// <summary>If the bits of the probes say something else than rays from the surface itself, or that none of them sees it.</summary>
    private bool HasWrongBit(in Look p_Look)
    {
        var s_Cell = Cell.At(p_Look.Place);
        var s_Total = 0.0f;
        var s_IsUnseen = true;

        foreach (var s_Offset in ProbeGrid.Corners)
        {
            var s_Corner = s_Cell + s_Offset;
            if (!p_Grid.Probes.TryGetValue(s_Corner, out var s_Probe))
                continue;

            var s_IsSeen = (s_Probe.Visibility >> ProbeGrid.FindBit(p_Look.Place - s_Corner.ToVector()) & 1) != 0;
            s_IsUnseen &= !s_IsSeen;
            if (s_IsSeen != CanSee(p_Look, p_Grid.GetPosition(s_Corner)))
                s_Total += GetWeight(p_Look, s_Corner);
        }

        return s_IsUnseen || s_Total > c_WrongWeight;
    }

    private bool CanSee(in Look p_Look, Vector3 p_Probe)
    {
        const float c_Tolerance = 0.02f;
        var s_Origin = p_Look.Position + p_Look.Normal * 0.03f;
        var s_Distance = (p_Probe - s_Origin).Length();
        return !p_Rays.Trace(s_Origin, (p_Probe - s_Origin) / s_Distance, out var s_Hit) || s_Hit.Distance > s_Distance - c_Tolerance;
    }

    /// <summary>The weight of a probe if the bits say that it sees the place.</summary>
    private float GetWeight(in Look p_Look, Cell p_Corner)
    {
        var s_Near = Vector3.One - Vector3.Abs(p_Look.Place - p_Corner.ToVector());
        var s_IsBehind = Vector3.Dot(p_Corner.ToVector() * p_Grid.CellSize - p_Look.Position, p_Look.Normal) <= 0.0f;
        return s_Near.X * s_Near.Y * s_Near.Z * (s_IsBehind ? ProbeGrid.WeightBehind : 1.0f);
    }

    /// <summary>The right brightness of each look at each time.</summary>
    private float[] BakeLooks(ILightBaker p_Baker, Part[] p_Parts)
    {
        (Vector3, Vector3)[] s_Places = [.. p_Parts.SelectMany(p_Part => p_Part.Looks).Select(p_Look => (p_Look.Position, p_Look.Normal))];
        var s_Right = new float[s_Places.Length * GridLight.TimeCount];

        foreach (var (s_First, s_Count, s_Light) in p_Baker.BakeSurfaces(s_Places, p_Threads))
        {
            Parallel.For(0, s_Count, m_Parallel, i =>
            {
                for (var s_Time = 0; s_Time < GridLight.TimeCount; ++s_Time)
                    s_Right[(s_First + i) * GridLight.TimeCount + s_Time] = GridLight.GetBrightness(s_Light.AsSpan(i * GridLight.PartCount, GridLight.PartCount), s_Time);
            });
        }

        return s_Right;
    }

    /// <summary>Gives each part the set with the smallest error.</summary>
    /// <returns>The parts that have another set now.</returns>
    private HashSet<Cell> ChooseSets(Part[] p_Parts, Func<Part, float[]> p_GetErrors)
    {
        var s_Sets = new int[p_Parts.Length];
        Parallel.For(0, p_Parts.Length, m_Parallel, i => s_Sets[i] = FindBestSet(p_Parts[i], p_GetErrors(p_Parts[i])));

        return p_Parts.Where((p_Part, i) => SetVisibility(p_Part.Place, s_Sets[i])).Select(p_Part => p_Part.Place).ToHashSet();
    }

    private static int FindBestSet(Part p_Part, float[] p_Errors)
    {
        var s_Best = p_Part.Baked;
        var s_Smallest = p_Errors[p_Part.Baked];

        for (var s_Set = 0; s_Set < c_Sets; ++s_Set)
        {
            var s_Error = p_Errors[s_Set] + c_PriceOfChange * BitOperations.PopCount((uint)(s_Set ^ p_Part.Baked));
            if ((s_Set & ~p_Part.Existing) == 0 && s_Error < s_Smallest)
                (s_Best, s_Smallest) = (s_Set, s_Error);
        }

        return p_Errors[p_Part.Baked] - s_Smallest > p_Part.SmallestGain ? s_Best : p_Part.Baked;
    }

    /// <summary>The errors of a part and the differences to the light that its neighbours have now at the border.</summary>
    private float[] AddErrorsOfBorder(Part p_Part)
    {
        var s_Errors = new float[c_Sets];
        var s_Count = 0;
        Span<float> s_Light = stackalloc float[GridLight.TimeCount];

        foreach (var s_Look in p_Part.Looks)
        {
            if (FindPlaceBehindBorder(s_Look) is not { } s_Place || !Read(s_Look with { Place = s_Place }, s_Light))
                continue;

            AddErrors(s_Errors, s_Look, s_Light, 0.0f, c_PriceOfBorder);
            ++s_Count;
        }

        for (var i = 0; i < c_Sets; ++i)
            s_Errors[i] = p_Part.Errors[i] + s_Errors[i] / Math.Max(s_Count, 1);

        return s_Errors;
    }

    /// <summary>The place just behind the nearest border along the surface, or null if there is none near.</summary>
    private static Vector3? FindPlaceBehindBorder(in Look p_Look)
    {
        const float c_LargestNormal = 0.7f;
        const float c_Behind = 0.001f;
        var s_Nearest = 0.1f;
        Vector3? s_Result = null;

        for (var i = 0; i < 3; ++i)
        {
            if (MathF.Abs(p_Look.Normal[i]) > c_LargestNormal)
                continue;

            var s_Border = MathF.Round(p_Look.Place[i] * 2.0f) / 2.0f;
            var s_Way = s_Border - p_Look.Place[i];
            if (MathF.Abs(s_Way) >= s_Nearest)
                continue;

            var s_Place = p_Look.Place;
            s_Place[i] = s_Border + MathF.CopySign(c_Behind, s_Way);
            (s_Nearest, s_Result) = (MathF.Abs(s_Way), s_Place);
        }

        return s_Result;
    }

    /// <summary>The brightness that a look finds now at each time.</summary>
    /// <returns>False if there is no probe.</returns>
    private bool Read(in Look p_Look, Span<float> p_Light)
    {
        var s_Normal = new Vector4(p_Look.Normal, 1.0f);
        var s_Total = 0.0f;
        p_Light.Clear();

        foreach (var (s_Corner, s_Bit) in FindCorners(p_Look.Part))
        {
            if (!m_Brightness.TryGetValue(s_Corner, out var s_Brightness))
                continue;

            var s_Weight = GetWeight(p_Look, s_Corner) * ((p_Grid.Probes[s_Corner].Visibility >> s_Bit & 1) != 0 ? 1.0f : ProbeGrid.HiddenWeight);
            s_Total += s_Weight;
            for (var i = 0; i < p_Light.Length; ++i)
                p_Light[i] += Vector4.Dot(s_Brightness[i], s_Normal) * s_Weight;
        }

        foreach (ref var s_Light in p_Light)
            s_Light = MathF.Max(s_Light, 0.0f) / s_Total;

        return s_Total > 0.0f;
    }

    /// <summary>Adds the mean error over the day of one look with each set.</summary>
    /// <param name="p_Right">The brightness that the look should find at each time.</param>
    private void AddErrors(float[] p_Errors, in Look p_Look, ReadOnlySpan<float> p_Right, float p_PriceOfLeak, float p_Factor)
    {
        var s_Normal = new Vector4(p_Look.Normal, 1.0f);
        var s_Cell = Cell.At(p_Look.Place);
        Span<float> s_Weights = stackalloc float[8];
        Span<float> s_Values = stackalloc float[8 * GridLight.TimeCount];
        Span<float> s_Totals = stackalloc float[c_Sets];
        Span<float> s_Sums = stackalloc float[c_Sets];

        for (var i = 0; i < 8; ++i)
        {
            var s_Corner = s_Cell + ProbeGrid.Corners[i];
            if (!m_Brightness.TryGetValue(s_Corner, out var s_Brightness))
                continue;

            s_Weights[i] = GetWeight(p_Look, s_Corner);
            for (var s_Time = 0; s_Time < GridLight.TimeCount; ++s_Time)
                s_Values[s_Time * 8 + i] = s_Weights[i] * Vector4.Dot(s_Brightness[s_Time], s_Normal);
        }

        AddSets(s_Weights, s_Totals);
        for (var s_Time = 0; s_Time < GridLight.TimeCount; ++s_Time)
        {
            AddSets(s_Values.Slice(s_Time * 8, 8), s_Sums);
            var s_FactorTooBright = 1.0f + p_PriceOfLeak * c_DarkLight / (c_DarkLight + p_Right[s_Time]);
            AddErrors(p_Errors, s_Sums, s_Totals, p_Right[s_Time], s_FactorTooBright, p_Factor / GridLight.TimeCount);
        }
    }

    private static void AddErrors(Span<float> p_Errors, ReadOnlySpan<float> p_Sums, ReadOnlySpan<float> p_Totals, float p_Right, float p_FactorTooBright, float p_Factor)
    {
        var s_Right = new Vector<float>(MathF.Log2(p_Right + c_SmallestLight));

        for (var i = 0; i < c_Sets; i += Vector<float>.Count)
        {
            var s_Light = Vector.Max(new Vector<float>(p_Sums[i..]), Vector<float>.Zero) / Vector.Max(new Vector<float>(p_Totals[i..]), new Vector<float>(1e-12f));
            var s_Stops = Vector.Log2(s_Light + new Vector<float>(c_SmallestLight)) - s_Right;
            var s_Error = Vector.Min(s_Stops * s_Stops, new Vector<float>(c_LargestError)) * p_Factor;
            s_Error = Vector.ConditionalSelect(Vector.GreaterThan(s_Stops, Vector<float>.Zero), s_Error * p_FactorTooBright, s_Error);
            (new Vector<float>(p_Errors[i..]) + s_Error).CopyTo(p_Errors[i..]);
        }
    }

    /// <summary>The sum of the values for each set. The corners that are not in the set count little, as in the game.</summary>
    private static void AddSets(ReadOnlySpan<float> p_Values, Span<float> p_Sums)
    {
        p_Sums[0] = 0.0f;
        foreach (var s_Value in p_Values)
            p_Sums[0] += s_Value * ProbeGrid.HiddenWeight;

        for (var i = 0; i < 8; ++i)
        {
            for (var s_Set = 0; s_Set < 1 << i; ++s_Set)
                p_Sums[s_Set + (1 << i)] = p_Sums[s_Set] + p_Values[i] * (1.0f - ProbeGrid.HiddenWeight);
        }
    }

    /// <returns>If the part had another set.</returns>
    private bool SetVisibility(Cell p_Part, int p_Set)
    {
        var s_IsChanged = false;
        foreach (var (i, (s_Corner, s_Bit)) in FindCorners(p_Part).Index())
        {
            if (!p_Grid.Probes.TryGetValue(s_Corner, out var s_Probe))
                continue;

            var s_Visibility = s_Probe.Visibility & ~(1ul << s_Bit) | (ulong)(p_Set >> i & 1) << s_Bit;
            if (s_Visibility == s_Probe.Visibility)
                continue;

            p_Grid.Probes[s_Corner] = s_Probe with { Visibility = s_Visibility };
            s_IsChanged = true;
        }

        return s_IsChanged;
    }

    /// <summary>The corners around a part of a cell, and for each the bit of the part in <see cref="Probe.Visibility"/>.</summary>
    private static (Cell Corner, int Bit)[] FindCorners(Cell p_Part)
    {
        var s_Cell = p_Part.Half;
        var s_Middle = (p_Part.ToVector() + new Vector3(0.5f)) / 2.0f;
        return Array.ConvertAll(ProbeGrid.Corners, p_Offset => (s_Cell + p_Offset, ProbeGrid.FindBit(s_Middle - (s_Cell + p_Offset).ToVector())));
    }
}
