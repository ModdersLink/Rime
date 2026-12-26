using System;
using System.Linq;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using RimeLib.Terrain.Frostbite2_0.Frostbite.Heightfield;

namespace RimeLib.Terrain.Frostbite2013_2;

/// <summary>
/// Heightfield tiles of twice the side. Every terrain Frostbite 2 ships has tiles of 128 steps, and the engine draws a
/// terrain by its tiles, into a list of fixed length. A terrain of smaller ones has four times as many for the same ground:
/// here each tile takes the ground of its four children, which go, and what has none is drawn from the tile itself.
/// </summary>
public sealed class HeightfieldTiles(uint p_SamplesPerSide, uint p_Border, uint p_MinMaxDepth, uint p_OccluderDepth)
{
    /// <summary>The steps of a side of Frostbite 2's tiles.</summary>
    public const uint Steps = 128;

    private readonly int m_Border = (int)p_Border;
    private readonly int m_Side = (int)p_SamplesPerSide;
    private readonly int m_Steps = (int)(p_SamplesPerSide - 2 * p_Border - 1);

    /// <summary>The side of the tiles this makes.</summary>
    public int Side => 2 * m_Steps + 2 * m_Border + 1;

    /// <summary>The tile with the ground of its children, and what is finer than them below it.</summary>
    public HeightfieldTreeNode Merge(HeightfieldTreeNode p_Node)
    {
        if (p_Node.Disabled)
            return p_Node;

        var s_Children = p_Node.Children.Cast<HeightfieldTreeNode>().ToArray();
        if (p_Node.HasData)
        {
            var s_Quarters = new HeightfieldTreeNode?[4];
            foreach (var s_Child in s_Children.Where(p_C => p_C.HasData))
                s_Quarters[s_Child.ID.IndexX - 2 * p_Node.ID.IndexX + 2 * (s_Child.ID.IndexY - 2 * p_Node.ID.IndexY)] = s_Child;
            (p_Node.EmbeddedData, p_Node.MinMaxData, p_Node.OccluderGridData) = (Samples(p_Node, s_Quarters), MinMax(p_Node, s_Quarters), Occluders(p_Node, s_Quarters));
        }

        // Children without any of their own only had the ground that is in this tile now; one left out stays so.
        p_Node.Children = s_Children.All(p_C => p_C is { HasData: true, Children.Length: 0 }) ? [] : s_Children.Select(p_C => (RasterTreeNode)Merge(p_C)).ToArray();
        return p_Node;
    }

    private static ushort Read(byte[] p_Data, int p_Index) => BitConverter.ToUInt16(p_Data, 2 * p_Index);

    private static void Write(byte[] p_Data, int p_Index, int p_Value) => BitConverter.TryWriteBytes(p_Data.AsSpan(2 * p_Index), (ushort)p_Value);

    /// <summary>The samples of the quarters, and between the tile's own where one is not there; what is next to no ground is none.</summary>
    private byte[] Samples(HeightfieldTreeNode p_Node, HeightfieldTreeNode?[] p_Quarters)
    {
        var s_Samples = new byte[Side * Side * 2];
        for (var y = 0; y < Side; ++y)
        {
            for (var x = 0; x < Side; ++x)
            {
                // In steps from the tile's corner; the border is outside of it.
                var (s_X, s_Y) = (x - m_Border, y - m_Border);
                var (s_Right, s_Below) = (s_X > m_Steps ? 1 : 0, s_Y > m_Steps ? 1 : 0);
                if (p_Quarters[s_Right + 2 * s_Below] is { } s_Quarter)
                {
                    Write(s_Samples, x + y * Side, Read(s_Quarter.EmbeddedData, s_X - s_Right * m_Steps + m_Border + (s_Y - s_Below * m_Steps + m_Border) * m_Side));
                    continue;
                }

                var (s_Left, s_Above) = ((s_X >> 1) + m_Border, (s_Y >> 1) + m_Border);
                int[] s_Around = [Read(p_Node.EmbeddedData, s_Left + s_Above * m_Side), Read(p_Node.EmbeddedData, s_Left + (s_X & 1) + s_Above * m_Side),
                    Read(p_Node.EmbeddedData, s_Left + (s_Above + (s_Y & 1)) * m_Side), Read(p_Node.EmbeddedData, s_Left + (s_X & 1) + (s_Above + (s_Y & 1)) * m_Side)];
                Write(s_Samples, x + y * Side, s_Around.Contains(0) ? 0 : (s_Around.Sum() + 2) / 4);
            }
        }
        return s_Samples;
    }

    /// <summary>
    /// The lowest and highest ground of the whole tile, then of ever smaller squares of it, down to those the quarters had;
    /// in the tile's own part each square is as the one it is in.
    /// </summary>
    private byte[] MinMax(HeightfieldTreeNode p_Node, HeightfieldTreeNode?[] p_Quarters)
    {
        // A level begins after those before it, of 1, 4, 16 squares.
        static int Start(int p_Level) => ((1 << 2 * p_Level) - 1) / 3;
        var s_Levels = (int)p_MinMaxDepth + 1;
        var s_Data = new byte[Start(s_Levels) * 4];
        var (s_Least, s_Most) = (ushort.MaxValue, ushort.MinValue);
        for (var s_Level = 1; s_Level < s_Levels; ++s_Level)
        {
            var (s_Squares, s_Half) = (1 << s_Level, 1 << s_Level - 1);
            for (var i = 0; i < s_Squares * s_Squares; ++i)
            {
                var (s_X, s_Y) = (i % s_Squares, i / s_Squares);
                var s_Quarter = p_Quarters[s_X / s_Half + 2 * (s_Y / s_Half)];
                var s_From = Start(s_Level - 1) + (s_Quarter != null ? s_X % s_Half + s_Y % s_Half * s_Half : s_X / 2 + s_Y / 2 * s_Half);
                var (s_Min, s_Max) = (Read((s_Quarter ?? p_Node).MinMaxData, 2 * s_From), Read((s_Quarter ?? p_Node).MinMaxData, 2 * s_From + 1));
                Write(s_Data, 2 * (Start(s_Level) + i), s_Min);
                Write(s_Data, 2 * (Start(s_Level) + i) + 1, s_Max);
                (s_Least, s_Most) = (System.Math.Min(s_Least, s_Min), System.Math.Max(s_Most, s_Max));
            }
        }

        Write(s_Data, 0, s_Least);
        Write(s_Data, 1, s_Most);
        return s_Data;
    }

    /// <summary>
    /// The grids what the ground hides is told by, each of one square more a side than the one before is wide: the quarters'
    /// beside each other, the lower where they meet, so that nothing is hidden that was not.
    /// </summary>
    private byte[] Occluders(HeightfieldTreeNode p_Node, HeightfieldTreeNode?[] p_Quarters)
    {
        static int Points(int p_Level) => (1 << p_Level) + 1;
        static int Start(int p_Level) => Enumerable.Range(0, p_Level).Sum(p_L => Points(p_L) * Points(p_L));
        var s_Levels = (int)p_OccluderDepth + 1;
        var s_Data = new byte[Start(s_Levels) * 2];
        var s_Least = (int)ushort.MaxValue;
        for (var s_Level = 1; s_Level < s_Levels; ++s_Level)
        {
            var (s_Points, s_Half) = (Points(s_Level), 1 << s_Level - 1);
            for (var i = 0; i < s_Points * s_Points; ++i)
            {
                var (s_X, s_Y, s_Lowest) = (i % s_Points, i / s_Points, (int)ushort.MaxValue);
                for (var q = 0; q < 4; ++q)
                {
                    var (s_InX, s_InY) = (s_X - (q & 1) * s_Half, s_Y - (q >> 1) * s_Half);
                    if (s_InX < 0 || s_InY < 0 || s_InX > s_Half || s_InY > s_Half)
                        continue;

                    if (p_Quarters[q] is { } s_Quarter)
                        s_Lowest = System.Math.Min(s_Lowest, Read(s_Quarter.OccluderGridData, Start(s_Level - 1) + s_InX + s_InY * (s_Half + 1)));
                    else
                    {
                        foreach (var (s_OwnX, s_OwnY) in new[] { (s_X / 2, s_Y / 2), ((s_X + 1) / 2, s_Y / 2), (s_X / 2, (s_Y + 1) / 2), ((s_X + 1) / 2, (s_Y + 1) / 2) })
                            s_Lowest = System.Math.Min(s_Lowest, Read(p_Node.OccluderGridData, Start(s_Level - 1) + s_OwnX + s_OwnY * (s_Half + 1)));
                    }
                }
                Write(s_Data, Start(s_Level) + i, s_Lowest);
                s_Least = System.Math.Min(s_Least, s_Lowest);
            }
        }

        for (var i = 0; i < 4; ++i)
            Write(s_Data, i, s_Least);
        return s_Data;
    }
}
