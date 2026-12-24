using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace RimeLib.Terrain.Resources;

/// <summary>One dab of a colour stroke. A negative amount takes painted colour away.</summary>
public readonly record struct TerrainColorDab(TerrainDab Dab, byte Red, byte Green, byte Blue);

/// <summary>
/// Colour strokes written into the tiles of the colour tree, with the rule of vu-ng's TerrainColorPainter, which shows the
/// strokes in the editor: a build and the editor give the same ground.
/// </summary>
public static class TerrainColorPainter
{
    private const int c_BlockSide = 4;
    private const int c_BlockSamples = c_BlockSide * c_BlockSide;

    /// <summary>A DXT1 block: two colours of 16 bits, then an index of 2 bits for each sample.</summary>
    [StructLayout(LayoutKind.Sequential, Pack = 2)]
    private readonly record struct Block(ushort First, ushort Second, uint Indices);

    public static void Paint(TerrainColorLayer p_Colors, IReadOnlyList<TerrainColorDab> p_Dabs)
    {
        if (p_Colors.AtlasTextureFormat != TerrainColorLayer.Dxt1Format)
            throw new InvalidDataException($"The colour map has the format {p_Colors.AtlasTextureFormat}, which cannot be painted.");

        var s_Dabs = p_Dabs.Where(p_D => p_D.Dab.IsUsable && p_D.Dab.Amount != 0).ToList();
        Parallel.For(0, p_Colors.Nodes.Count, i =>
        {
            if (p_Colors.Nodes[i].Bc1 is { } s_Tile)
                p_Colors.Nodes[i] = p_Colors.Nodes[i] with { Bc1 = PaintTile(p_Colors, p_Colors.Nodes[i], s_Tile, s_Dabs) };
        });
    }

    private static byte[] PaintTile(TerrainColorLayer p_Colors, TerrainColorNode p_Node, byte[] p_Tile, List<TerrainColorDab> p_Dabs)
    {
        var s_Border = (int)p_Colors.TileBorderWidth;
        var s_NodeSize = (p_Colors.Coverage[2] - p_Colors.Coverage[0]) / (1 << p_Node.Level);
        var s_Spacing = s_NodeSize / (p_Colors.NodeSamplesPerSide - 2 * s_Border);
        var s_Min = new Vector2(p_Colors.Coverage[0] + p_Node.IndexX * s_NodeSize, p_Colors.Coverage[1] + p_Node.IndexY * s_NodeSize) - new Vector2(s_Border * s_Spacing);
        var s_Dabs = Over(p_Dabs, s_Min, p_Colors.NodeSamplesPerSide * s_Spacing);
        if (s_Dabs.Count == 0)
            return p_Tile;

        var s_Tile = (byte[])p_Tile.Clone();
        var s_Blocks = MemoryMarshal.Cast<byte, Block>(s_Tile.AsSpan());
        var s_BlocksPerSide = (int)p_Colors.NodeSamplesPerSide / c_BlockSide;
        for (var i = 0; i < s_Blocks.Length; ++i)
        {
            var s_BlockMin = s_Min + new Vector2(i % s_BlocksPerSide, i / s_BlocksPerSide) * c_BlockSide * s_Spacing;
            s_Blocks[i] = PaintBlock(s_Blocks[i], s_BlockMin, s_Spacing, Over(s_Dabs, s_BlockMin, c_BlockSide * s_Spacing));
        }

        return s_Tile;
    }

    /// <summary>The dabs that reach a square, in their order.</summary>
    private static List<TerrainColorDab> Over(List<TerrainColorDab> p_Dabs, Vector2 p_Min, float p_Size) => p_Dabs.FindAll(p_D =>
        p_D.Dab.X + p_D.Dab.Radius > p_Min.X && p_D.Dab.X - p_D.Dab.Radius < p_Min.X + p_Size &&
        p_D.Dab.Z + p_D.Dab.Radius > p_Min.Y && p_D.Dab.Z - p_D.Dab.Radius < p_Min.Y + p_Size);

    private static Block PaintBlock(Block p_Block, Vector2 p_Min, float p_Spacing, List<TerrainColorDab> p_Dabs)
    {
        Span<Vector3> s_Colors = stackalloc Vector3[c_BlockSamples];
        var s_Palette = Palette(p_Block.First, p_Block.Second);
        var s_IsPainted = false;
        for (var i = 0; i < c_BlockSamples; ++i)
        {
            var s_X = p_Min.X + (i % c_BlockSide + 0.5f) * p_Spacing;
            var s_Z = p_Min.Y + (i / c_BlockSide + 0.5f) * p_Spacing;
            var s_Paint = Vector3.Zero;
            var s_Coverage = 0f;
            foreach (var (s_Dab, s_Red, s_Green, s_Blue) in p_Dabs)
            {
                var s_Amount = MathF.Min((float)s_Dab.Falloff(s_X, s_Z) * MathF.Abs(s_Dab.Amount), 1);
                var s_Added = s_Dab.Amount > 0 ? s_Amount : 0;
                s_Coverage += s_Added - s_Coverage * s_Amount;
                s_Paint += new Vector3(s_Red, s_Green, s_Blue) * s_Added - s_Paint * s_Amount;
            }

            s_IsPainted |= s_Coverage != 0;
            s_Colors[i] = s_Palette[p_Block.Indices >> 2 * i & 3] * (1 - s_Coverage) + s_Paint;
        }

        return s_IsPainted ? Encode(s_Colors) : p_Block;
    }

    /// <summary>The palette goes between the two samples that differ the most.</summary>
    private static Block Encode(ReadOnlySpan<Vector3> p_Colors)
    {
        var (s_First, s_Second, s_Longest) = (p_Colors[0], p_Colors[0], 0f);
        for (var i = 0; i < p_Colors.Length; ++i)
        {
            for (var k = i + 1; k < p_Colors.Length; ++k)
            {
                var s_Distance = Vector3.DistanceSquared(p_Colors[i], p_Colors[k]);
                if (s_Distance > s_Longest)
                    (s_First, s_Second, s_Longest) = (p_Colors[i], p_Colors[k], s_Distance);
            }
        }

        var (s_Color0, s_Color1) = (ToRgb565(s_First), ToRgb565(s_Second));
        if (s_Color0 < s_Color1)
            (s_Color0, s_Color1) = (s_Color1, s_Color0);
        if (s_Color0 == s_Color1)
            return new Block(s_Color0, s_Color1, 0);

        var s_Palette = Palette(s_Color0, s_Color1);
        var s_Indices = 0u;
        for (var i = 0; i < p_Colors.Length; ++i)
        {
            var s_Nearest = 0;
            for (var k = 1; k < s_Palette.Length; ++k)
            {
                if (Vector3.DistanceSquared(p_Colors[i], s_Palette[k]) < Vector3.DistanceSquared(p_Colors[i], s_Palette[s_Nearest]))
                    s_Nearest = k;
            }

            s_Indices |= (uint)s_Nearest << 2 * i;
        }

        return new Block(s_Color0, s_Color1, s_Indices);
    }

    private static Vector3[] Palette(ushort p_First, ushort p_Second)
    {
        var s_A = FromRgb565(p_First);
        var s_B = FromRgb565(p_Second);
        return p_First > p_Second
            ? [s_A, s_B, s_A + (s_B - s_A) * (1 / 3f), s_A + (s_B - s_A) * (2 / 3f)]
            : [s_A, s_B, s_A + (s_B - s_A) * 0.5f, Vector3.Zero];
    }

    private static Vector3 FromRgb565(ushort p_Color) => new((p_Color >> 11) / 31f * 255, (p_Color >> 5 & 63) / 63f * 255, (p_Color & 31) / 31f * 255);

    private static ushort ToRgb565(Vector3 p_Color) =>
        (ushort)((int)(p_Color.X / 255 * 31 + 0.5f) << 11 | (int)(p_Color.Y / 255 * 63 + 0.5f) << 5 | (int)(p_Color.Z / 255 * 31 + 0.5f));
}
