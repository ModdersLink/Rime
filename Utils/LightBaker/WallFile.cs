using System.Numerics;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <summary>What a probe gains when a wall is gone, or what it gains more than that when two are gone.</summary>
/// <param name="Second">-1 for one wall.</param>
/// <param name="Parts">A bit for each part of the light that changes.</param>
/// <param name="Values">Seven numbers for each of these parts: the exponent of a scale, the colour and the direction.</param>
public sealed record WallChange(int First, int Second, int Grid, Cell Corner, uint Parts, sbyte[] Values);

/// <summary>Makes the changes of walls and of lamps that break, and puts them behind the probes of a tile. See docs/formats/light-grid.md for the form.</summary>
public sealed class WallFile(Wall[] p_Walls)
{
    private const int c_Numbers = 7;
    private const int c_Colours = 3;
    private const double c_Floor = 0.0005;
    private const double c_SmallestShare = 0.1;
    /// <summary>Rooms have many lamps, so each one alone is a small part.</summary>
    private const double c_SmallestShareOfLamp = 0.03;
    /// <summary>In stops.</summary>
    public const double LargestError = 1.0;
    /// <summary>The errors of several holes in a room add up.</summary>
    private const double c_LargestErrorOfLamps = 0.25;
    private const ushort c_NoWall = 0xffff;

    private readonly Dictionary<(int Grid, int X, int Z), List<WallChange>> m_Tiles = [];

    /// <summary>The walls, then the objects with lamps.</summary>
    private readonly List<Wall> m_Walls = [.. p_Walls];

    /// <summary>For each wall the fall of its whole building, or -1.</summary>
    private readonly List<int> m_Falls = [.. p_Walls.Select(p_Wall => p_Wall.IsFall ? -1 : Array.FindIndex(p_Walls, p_Fall => p_Fall.IsFall && p_Wall.Gone.All(p_Fall.Gone.Contains)))];

    public bool IsEmpty => m_Tiles.Count == 0;

    /// <summary>Adds an object with a lamp.</summary>
    /// <returns>Its number for the changes.</returns>
    public int Add(Wall p_Holder)
    {
        m_Walls.Add(p_Holder);
        m_Falls.Add(-1);
        return m_Walls.Count - 1;
    }

    public void Add(IEnumerable<WallChange> p_Changes)
    {
        foreach (var s_Change in p_Changes)
        {
            var s_Key = (s_Change.Grid, s_Change.Corner.Tile.X, s_Change.Corner.Tile.Z);
            if (!m_Tiles.TryGetValue(s_Key, out var s_Tile))
                m_Tiles.Add(s_Key, s_Tile = []);
            s_Tile.Add(s_Change);
        }
    }

    /// <summary>The change as the file has it. Null if no part of the light changes enough.</summary>
    public WallChange? Encode(int p_Wall, int p_Grid, Cell p_Corner, GridLight p_Before, double[] p_Change) =>
        Encode(p_Wall, -1, p_Grid, p_Corner, Numbers(p_Before), p_Change, c_SmallestShare);

    /// <summary>The same for the light that goes away with a lamp.</summary>
    public WallChange? EncodeLamp(int p_Lamp, int p_Grid, Cell p_Corner, GridLight p_Before, GridLight p_Lost) =>
        Encode(p_Lamp, -1, p_Grid, p_Corner, Numbers(p_Before), Negate(p_Lost), c_SmallestShareOfLamp);

    /// <param name="p_SmallestShare">A part counts when it changes the brightness or its direction by this share at any time.</param>
    private WallChange? Encode(int p_First, int p_Second, int p_Grid, Cell p_Corner, double[] p_Before, double[] p_Change, double p_SmallestShare)
    {
        var s_Before = Brightness(p_Before);
        var s_Change = Brightness(p_Change);
        var s_Parts = 0u;
        for (var t = 0; t < s_Before.Length; ++t)
        {
            var s_Limit = p_SmallestShare * (Math.Max(Math.Abs(s_Before[t]), Math.Abs(Math.Abs(s_Before[t]) + s_Change[t])) + c_Floor);
            for (var k = 0; k < GridLight.PartCount; ++k)
            {
                for (var v = 0; v < 4 && (s_Parts >> k & 1) == 0; ++v)
                {
                    var s_Sum = 0.0;
                    for (var c = 0; c < c_Colours; ++c)
                        s_Sum += Weight(t, k, c) * Math.Abs(p_Change[(k * c_Colours + c) * 4 + v]);
                    if (s_Sum > s_Limit)
                        s_Parts |= 1u << k;
                }
            }
        }

        if (s_Parts == 0)
            return null;

        var s_Values = new List<sbyte>();
        static sbyte Round(double p_Value) => (sbyte)Math.Clamp(Math.Round(p_Value), -127, 127);
        for (var k = 0; k < GridLight.PartCount; ++k)
        {
            if ((s_Parts >> k & 1) == 0)
                continue;

            var s_Colours = Enumerable.Range(0, c_Colours).Select(c => p_Change[(k * c_Colours + c) * 4 + 3]).ToArray();
            var s_Exponent = Math.Clamp(Math.Ceiling(Math.Log2(Math.Max(s_Colours.Max(Math.Abs), 1e-12))), -100, 30);
            var s_Scale = Math.Pow(2, s_Exponent) / 127;
            s_Values.Add((sbyte)s_Exponent);
            s_Values.AddRange(s_Colours.Select(p => Round(p / s_Scale)));
            for (var v = 0; v < 3; ++v)
                s_Values.Add(Round(Enumerable.Range(0, c_Colours).Sum(c => p_Change[(k * c_Colours + c) * 4 + v] * GridLight.Luma[c]) / s_Scale / 2));
        }

        return new WallChange(p_First, p_Second, p_Grid, p_Corner, s_Parts, [.. s_Values]);
    }

    /// <summary>What two walls change more than both alone. Null if the sum is about right at all times.</summary>
    /// <param name="p_LargestError">In stops.</param>
    public WallChange? EncodePair(int p_First, int p_Second, int p_Grid, Cell p_Corner, GridLight p_Before, double[] p_Change, double p_LargestError, params WallChange?[] p_Alone)
    {
        var s_Before = Numbers(p_Before);
        var s_Sum = Decode(p_Alone.OfType<WallChange>());
        return IsWrong(s_Before, s_Sum, p_Change, p_LargestError) ? Encode(p_First, p_Second, p_Grid, p_Corner, s_Before, [.. p_Change.Zip(s_Sum, (a, b) => a - b)], c_SmallestShare) : null;
    }

    /// <summary>The light of lamps through the hole of a wall, which goes away with the lamps. Nothing if the sum is about right at all times.</summary>
    /// <param name="p_Before">With the wall and the lamps.</param>
    /// <param name="p_ThroughHole">For each lamp.</param>
    /// <param name="p_LampsAlone">What each lamp takes away while the wall stands.</param>
    public IEnumerable<WallChange> EncodeLampsOfHole(WallChange p_Wall, GridLight p_Before, (int Lamp, GridLight Light)[] p_ThroughHole, IEnumerable<WallChange> p_LampsAlone)
    {
        var s_Before = Numbers(p_Before);
        var s_Hole = Decode([p_Wall]);
        var s_Sum = Decode([p_Wall, .. p_LampsAlone]);
        var s_Lost = p_ThroughHole.Select(p_Lamp => (p_Lamp.Lamp, Change: Negate(p_Lamp.Light))).ToArray();
        if (!IsWrong(s_Before, s_Sum, s_Lost.Aggregate(s_Sum, (p_Sum, p_Lamp) => Add(p_Sum, p_Lamp.Change)), c_LargestErrorOfLamps))
            return [];

        var s_Open = Add(s_Before, s_Hole);
        return s_Lost.Select(p_Lamp => Encode(p_Wall.First, p_Lamp.Lamp, p_Wall.Grid, p_Wall.Corner, s_Open, p_Lamp.Change, c_SmallestShareOfLamp)).OfType<WallChange>();
    }

    /// <summary>If the light after a change differs from the right one by more than the largest error at any time.</summary>
    private bool IsWrong(double[] p_Before, double[] p_Change, double[] p_Right, double p_LargestError)
    {
        var s_Before = Brightness(p_Before);
        var s_Have = Brightness(p_Change);
        var s_Right = Brightness(p_Right);
        double Light(int t, double[] p_Added) => Math.Log2(Math.Max(Math.Abs(s_Before[t]) + p_Added[t], 0) + c_Floor);
        return Enumerable.Range(0, s_Before.Length).Any(t => Math.Abs(Light(t, s_Right) - Light(t, s_Have)) > p_LargestError);
    }

    private static double[] Add(double[] p_First, double[] p_Second) => [.. p_First.Zip(p_Second, (a, b) => a + b)];

    private static double[] Negate(GridLight p_Light) => Array.ConvertAll(Numbers(p_Light), p_Number => -p_Number);

    /// <summary>All numbers of a light in the order of its parts and colours.</summary>
    public static double[] Numbers(GridLight p_Light) => [.. MemoryMarshal.Cast<ProbeLight, float>(p_Light.Parts.AsSpan()).ToArray().Select(p => (double)p)];

    private double Weight(int p_Time, int p_Part, int p_Colour) => Daylight.Weights[(p_Time * GridLight.PartCount + p_Part) * c_Colours + p_Colour] * GridLight.Luma[p_Colour];

    private double[] Brightness(double[] p_Numbers)
    {
        var s_Result = new double[Daylight.Weights.Length / (GridLight.PartCount * c_Colours)];
        for (var t = 0; t < s_Result.Length; ++t)
        {
            for (var i = 0; i < GridLight.PartCount * c_Colours; ++i)
                s_Result[t] += Weight(t, i / c_Colours, i % c_Colours) * p_Numbers[i * 4 + 3];
        }

        return s_Result;
    }

    /// <summary>The sum of changes as the game reads them.</summary>
    private static double[] Decode(IEnumerable<WallChange> p_Changes)
    {
        var s_Sum = new double[GridLight.PartCount * c_Colours * 4];
        foreach (var s_Change in p_Changes)
            Decode(s_Change, s_Sum);
        return s_Sum;
    }

    private static void Decode(WallChange p_Change, double[] p_Sum)
    {
        var s_From = 0;
        for (var k = 0; k < GridLight.PartCount; ++k)
        {
            if ((p_Change.Parts >> k & 1) == 0)
                continue;

            var s_Values = p_Change.Values.AsSpan(s_From, c_Numbers);
            var s_Scale = Math.Pow(2, s_Values[0]) / 127;
            for (var c = 0; c < c_Colours; ++c)
            {
                p_Sum[(k * c_Colours + c) * 4 + 3] += s_Values[1 + c] * s_Scale;
                // The direction is the same for all colours, so each one gets its share of it
                var s_Luma = Math.Max(Enumerable.Range(0, c_Colours).Sum(i => Math.Abs(p_Change.Values[s_From + 1 + i]) * GridLight.Luma[i]), 1e-12);
                for (var v = 0; v < 3; ++v)
                    p_Sum[(k * c_Colours + c) * 4 + v] += s_Values[4 + v] * s_Scale * 2 * Math.Abs(s_Values[1 + c]) / s_Luma;
            }

            s_From += c_Numbers;
        }
    }

    /// <summary>All changes so far by their probe.</summary>
    public ILookup<(int Grid, Cell Corner), WallChange> FindChanges() => m_Tiles.Values.SelectMany(p => p).ToLookup(p => (p.Grid, p.Corner));

    /// <summary>The changes of a tile in the order of its file.</summary>
    /// <param name="p_NumberOf">The number of a probe in the tile, or -1 if the objects of a game mode took its place.</param>
    public WallChange[] FindChanges(int p_Grid, int p_X, int p_Z, Func<Cell, int> p_NumberOf) =>
        [.. m_Tiles.GetValueOrDefault((p_Grid, p_X, p_Z), []).Where(p => p_NumberOf(p.Corner) >= 0).OrderBy(p => p.First).ThenBy(p => p.Second).ThenBy(p => p_NumberOf(p.Corner))];

    /// <summary>The bytes for the changes of a tile, or none.</summary>
    /// <param name="p_PartsOf">Gives the parts of a change the numbers that they have in the tile.</param>
    public byte[] Pack(WallChange[] p_Changes, Func<Cell, int> p_NumberOf, Func<uint, uint> p_PartsOf)
    {
        if (p_Changes.Length == 0)
            return [];

        var s_Walls = p_Changes.SelectMany(p => new[] { p.First, p.Second }).Where(p => p >= 0).Distinct().Order().ToList();
        s_Walls.AddRange(s_Walls.Select(p => m_Falls[p]).Where(p => p >= 0).Distinct().Except(s_Walls).Order().ToArray());
        ushort Local(int p_Wall) => p_Wall < 0 ? c_NoWall : (ushort)s_Walls.IndexOf(p_Wall);
        var s_Sets = p_Changes.CountBy(p => (p.First, p.Second)).ToArray();

        var s_Data = new MemoryStream();
        using var s_Out = new BinaryWriter(s_Data);
        s_Out.Write(s_Walls.Count);
        s_Out.Write(s_Sets.Length);
        s_Out.Write(p_Changes.Length);
        s_Out.Write(p_Changes.Sum(p => p.Values.Length) / c_Numbers);

        foreach (var s_Number in s_Walls)
        {
            var s_Wall = m_Walls[s_Number];
            s_Out.Write(HashName(s_Wall.Mesh));
            s_Out.Write(s_Wall.Place.X);
            s_Out.Write(s_Wall.Place.Y);
            s_Out.Write(s_Wall.Place.Z);
            s_Out.Write((ushort)s_Wall.Part);
            s_Out.Write(Local(m_Falls[s_Number]));
        }

        foreach (var ((s_First, s_Second), s_Count) in s_Sets)
        {
            s_Out.Write(Local(s_First));
            s_Out.Write(Local(s_Second));
            s_Out.Write(checked((ushort)s_Count));
            s_Out.Write((ushort)0);
        }

        foreach (var s_Change in p_Changes)
            s_Out.Write(checked((ushort)p_NumberOf(s_Change.Corner)));
        foreach (var s_Change in p_Changes)
            s_Out.Write(p_PartsOf(s_Change.Parts));
        for (var i = 0; i < c_Numbers; ++i)
        {
            foreach (var s_Change in p_Changes)
            {
                for (var k = i; k < s_Change.Values.Length; k += c_Numbers)
                    s_Out.Write(s_Change.Values[k]);
            }
        }

        s_Out.Flush();
        return s_Data.ToArray();
    }

    /// <summary>FNV-1a of the name in small letters.</summary>
    private static uint HashName(string p_Name) => p_Name.ToLowerInvariant().Aggregate(0x811c9dc5u, (p_Hash, p_Letter) => (p_Hash ^ p_Letter) * 0x01000193);
}
