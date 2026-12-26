using System.Numerics;

namespace LightBaker;

/// <summary>A cube of a <see cref="ProbeGrid"/>, or the corner of cubes with the lowest numbers.</summary>
public readonly record struct Cell(int X, int Y, int Z) : IComparable<Cell>
{
    public int CompareTo(Cell p_Other) => (X, Y, Z).CompareTo((p_Other.X, p_Other.Y, p_Other.Z));

    public static Cell At(Vector3 p_Place) => new((int)MathF.Floor(p_Place.X), (int)MathF.Floor(p_Place.Y), (int)MathF.Floor(p_Place.Z));

    public static Cell operator +(Cell a, Cell b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

    public Vector3 ToVector() => new(X, Y, Z);

    /// <summary>The number of this cell in its block of 4 x 4 x 4.</summary>
    public int NumberInBlock => (X & 3) + 4 * ((Y & 3) + 4 * (Z & 3));

    public Cell Block => new(X >> 2, Y >> 2, Z >> 2);

    /// <summary>The cell that this one is a part of, if this one is half as large.</summary>
    public Cell Half => new(X >> 1, Y >> 1, Z >> 1);

    /// <summary>The tile of 32 x 32 columns of cells, with a height of 0.</summary>
    public Cell Tile => new(X >> 5, 0, Z >> 5);
}

/// <param name="Visibility">The 4 x 4 x 4 parts of the space up to one cell away that the probe sees, with z first and x last.</param>
/// <param name="Light">Null until the bake.</param>
/// <param name="Position">Where the light is baked, if the corner itself is in a wall or on a surface.</param>
public sealed record Probe(ulong Visibility, GridLight? Light = null, Vector3? Position = null, bool IsInWall = false);

/// <summary>Cells of one size at the surfaces of a level, with probes at their corners.</summary>
public sealed class ProbeGrid(float p_CellSize)
{
    /// <summary>The factor of a probe that does not see the place.</summary>
    public const float HiddenWeight = 0.001f;
    /// <summary>The factor of a probe behind the surface.</summary>
    public const float WeightBehind = 0.02f;

    public static readonly Cell[] Corners = Enumerable.Range(0, 8).Select(i => new Cell(i & 1, i >> 1 & 1, i >> 2)).ToArray();

    public float CellSize => p_CellSize;

    /// <summary>The cells in which the game reads this grid.</summary>
    public HashSet<Cell> Cells { get; set; } = [];

    /// <summary>All cells with a surface, also those that another grid lights.</summary>
    public HashSet<Cell> Surfaces { get; init; } = [];

    public Dictionary<Cell, Probe> Probes { get; set; } = [];

    /// <summary>Where the light of a probe is baked.</summary>
    public Vector3 GetPosition(Cell p_Corner) => Probes[p_Corner].Position ?? p_Corner.ToVector() * p_CellSize;

    /// <summary>The probes of several grids in order, with the places where their light is baked.</summary>
    public static (int Grid, Cell Corner, Vector3 Position)[] ListProbes(ProbeGrid[] p_Grids) =>
        [.. p_Grids.SelectMany((p_Grid, i) => p_Grid.Probes.Keys.Order().Select(p_Corner => (i, p_Corner, p_Grid.GetPosition(p_Corner))))];

    /// <summary>The probes around a place in the air, each with the weight that the game gives it.</summary>
    /// <param name="p_Place">In cells.</param>
    public IEnumerable<(Cell Corner, Probe Probe, float Weight)> FindProbes(Vector3 p_Place)
    {
        var s_Cell = Cell.At(p_Place);

        foreach (var s_Offset in Corners)
        {
            var s_Corner = s_Cell + s_Offset;
            if (!Probes.TryGetValue(s_Corner, out var s_Probe))
                continue;

            var s_From = p_Place - s_Corner.ToVector();
            var s_Near = Vector3.One - Vector3.Abs(s_From);
            var s_IsSeen = (s_Probe.Visibility >> FindBit(s_From) & 1) != 0;
            yield return (s_Corner, s_Probe, s_Near.X * s_Near.Y * s_Near.Z * (s_IsSeen ? 1.0f : HiddenWeight));
        }
    }

    /// <summary>The bit of <see cref="Probe.Visibility"/> for a place.</summary>
    /// <param name="p_FromProbe">In cells.</param>
    public static int FindBit(Vector3 p_FromProbe)
    {
        var s_Part = Cell.At(Vector3.Clamp((p_FromProbe + Vector3.One) * 2.0f, Vector3.Zero, new Vector3(3.0f)));
        return s_Part.X * 16 + s_Part.Y * 4 + s_Part.Z;
    }

    /// <summary>The probes that light a surface.</summary>
    public (Cell Corner, Probe Probe, float Weight)[] FindProbesOfSurface(Vector3 p_Position, Vector3 p_Normal)
    {
        const float c_SmallWeight = 0.1f;

        (Cell Corner, Probe Probe, float Weight)[] Find(float p_Distance) =>
            FindProbes(p_Position / p_CellSize + p_Normal * p_Distance).Select(p_Found => p_Found with
            {
                Weight = p_Found.Weight * (Vector3.Dot(p_Found.Corner.ToVector() * p_CellSize - p_Position, p_Normal) > 0.0f ? 1.0f : WeightBehind),
            }).ToArray();

        // The game looks a second time towards the camera. The bake takes one that looks straight at the surface.
        var s_Found = Find(Placer.ReadOffset);
        var s_Total = s_Found.Sum(p_Found => p_Found.Weight);
        if (s_Total >= c_SmallWeight)
            return s_Found;

        var s_Second = Find(0.5f);
        return s_Second.Sum(p_Found => p_Found.Weight) > s_Total ? s_Second : s_Found;
    }

    /// <summary>The colours that probes give to a surface, one for each part of the light.</summary>
    /// <param name="p_Total">The weight of all probes that light the surface.</param>
    public static Vector3[] GetColours(IEnumerable<(Cell Corner, Probe Probe, float Weight)> p_Probes, Vector3 p_Normal, float p_Total)
    {
        var s_Colours = new Vector3[GridLight.PartCount];
        foreach (var (_, s_Probe, s_Weight) in p_Probes)
        {
            for (var k = 0; k < s_Colours.Length; ++k)
                s_Colours[k] += GridLight.GetColour(s_Probe.Light!.Parts[k], new Vector4(p_Normal, 1.0f)) * (s_Weight / p_Total);
        }

        return s_Colours;
    }

    /// <summary>If no probe before the surface sees it.</summary>
    public bool IsUnseen(Vector3 p_Position, Vector3 p_Normal) =>
        FindProbes(p_Position / p_CellSize + p_Normal * Placer.ReadOffset)
            .Where(p_Found => Vector3.Dot(p_Found.Corner.ToVector() * p_CellSize - p_Position, p_Normal) > 0.0f)
            .Sum(p_Found => p_Found.Weight) < 2.0f * HiddenWeight;

    /// <summary>The cell in which a surface looks for its probes.</summary>
    public Cell GetCellOfSurface(Vector3 p_Position, Vector3 p_Normal) => Cell.At(p_Position / p_CellSize + p_Normal * Placer.ReadOffset);

    /// <summary>The light in the air between the probes, and the weight of the probes that the place sees.</summary>
    public (GridLight Light, float Weight) Read(Vector3 p_Position)
    {
        var s_Sum = new GridLight();
        var s_Total = 0.0f;

        foreach (var (_, s_Probe, s_Weight) in FindProbes(p_Position / p_CellSize))
        {
            s_Sum.Add(s_Probe.Light!, s_Weight);
            s_Total += s_Weight;
        }

        if (s_Total > 0.0f)
            s_Sum.Scale(1.0f / s_Total);

        return (s_Sum, s_Total);
    }

    /// <summary>
    /// Ranges of X with about <paramref name="p_CellsPerStrip"/> cells each, for work that needs much memory for each cell.
    /// The last one ends behind all probes.
    /// </summary>
    public IEnumerable<(int First, int End)> SplitIntoStrips(int p_CellsPerStrip)
    {
        var s_Columns = Cells.CountBy(p_Cell => p_Cell.X).OrderBy(p_Column => p_Column.Key).ToArray();
        var s_First = 0;
        var s_Count = 0;

        for (var i = 0; i < s_Columns.Length; ++i)
        {
            s_Count += s_Columns[i].Value;
            if (s_Count < p_CellsPerStrip && i < s_Columns.Length - 1)
                continue;

            yield return (s_Columns[s_First].Key, i < s_Columns.Length - 1 ? s_Columns[i + 1].Key : s_Columns[i].Key + 2);
            s_First = i + 1;
            s_Count = 0;
        }
    }

    /// <summary>The probes at the border to a wider grid, without those in walls.</summary>
    public HashSet<Cell> FindBorder() =>
        Surfaces.Except(Cells).SelectMany(p_Cell => Corners.Select(p_Corner => p_Cell + p_Corner))
            .Where(p_Corner => Probes.TryGetValue(p_Corner, out var s_Probe) && !s_Probe.IsInWall).ToHashSet();

    /// <summary>Probes at the border to a wider grid take its light, so that both sides of the border agree.</summary>
    /// <param name="p_WiderGrids">The next wider one first.</param>
    public void JoinWith(IReadOnlyList<ProbeGrid> p_WiderGrids)
    {
        const float c_EnoughWeight = 0.5f;

        var s_Changed = FindBorder().AsParallel().Select(p_Corner =>
        {
            var s_Wider = p_WiderGrids.Select(p_Grid => p_Grid.Read(p_Corner.ToVector() * p_CellSize)).FirstOrDefault(p_Read => p_Read.Weight > c_EnoughWeight);
            return (Corner: p_Corner, s_Wider.Light);
        }).ToArray();

        foreach (var (s_Corner, s_Light) in s_Changed)
        {
            if (s_Light != null)
                Probes[s_Corner] = Probes[s_Corner] with { Light = s_Light with { OpenSky = Probes[s_Corner].Light!.OpenSky } };
        }
    }

    /// <summary>Removes the blocks of 4 x 4 x 4 cells in which a wider grid gives nearly the same light.</summary>
    public void RemoveBlocksLike(ProbeGrid p_WiderGrid)
    {
        // In stops, the mean over a block
        const float c_SmallestDifference = 0.2f;

        Cells = Cells.GroupBy(p_Cell => p_Cell.Block).AsParallel()
            .Where(p_Block => p_Block.Average(p_Cell => CompareLight(p_WiderGrid, p_Cell)) > c_SmallestDifference)
            .SelectMany(p_Block => p_Block).ToHashSet();
        KeepProbesOfCells();
    }

    public void KeepProbesOfCells() =>
        Probes = Cells.SelectMany(p_Cell => Corners.Select(p_Corner => p_Cell + p_Corner)).Distinct()
            .Where(Probes.ContainsKey).ToDictionary(p_Corner => p_Corner, p_Corner => Probes[p_Corner]);

    /// <summary>The mean difference in stops between the light of two grids in the middle of a cell.</summary>
    private float CompareLight(ProbeGrid p_WiderGrid, Cell p_Cell)
    {
        const float c_EnoughWeight = 0.3f;
        const float c_NoLight = 9.0f;
        var s_Position = (p_Cell.ToVector() + new Vector3(0.5f)) * p_CellSize;
        if (!p_WiderGrid.Cells.Contains(Cell.At(s_Position / p_WiderGrid.CellSize)))
            return c_NoLight;

        var (s_Wider, s_Weight) = p_WiderGrid.Read(s_Position);
        if (s_Weight <= c_EnoughWeight)
            return c_NoLight;

        return Read(s_Position).Light.SampleBrightness().Zip(s_Wider.SampleBrightness(), (a, b) => MathF.Abs(MathF.Log2(a / b))).Average();
    }
}
