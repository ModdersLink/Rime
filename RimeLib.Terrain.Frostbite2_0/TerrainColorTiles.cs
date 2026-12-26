using System;
using System.Linq;
using ColorTree = RimeLib.Terrain.Frostbite2_0.Frostbite.TerrainColor.TerrainColorTree;

namespace RimeLib.Terrain.Frostbite2_0;

/// <summary>Colour tiles in DXT1, as the colour tree keeps them.</summary>
public static class TerrainColorTiles
{
    /// <summary>
    /// A pruned colour node's DXT1 tile from its children's, as Frostbite 2 retries a terrain tile at
    /// ever coarser colour until it finds a loaded node and never finds one under a pruned root: each
    /// sample the average of the 2x2 child samples it covers, edge samples clamped, a child without a
    /// tile the 50% grey Frostbite 2 draws for one.
    /// </summary>
    public static byte[] FromChildren(ColorTree.Node p_Node, int p_Side, int p_Border)
    {
        var s_Inner = p_Side - 2 * p_Border;
        var s_Children = new uint[]?[4];
        foreach (var s_Child in p_Node.Children.Cast<ColorTree.Node>())
            s_Children[(s_Child.ID.IndexX - 2 * p_Node.ID.IndexX) + 2 * (s_Child.ID.IndexY - 2 * p_Node.ID.IndexY)] =
                s_Child is { HasData: true, Samples.Length: > 0 } ? DecodeDxt1(s_Child.Samples, p_Side) : null;

        uint Sample(int p_X, int p_Y)
        {
            var s_Child = s_Children[p_X / s_Inner + 2 * (p_Y / s_Inner)];
            return s_Child == null ? 0x808080u : s_Child[p_X % s_Inner + p_Border + (p_Y % s_Inner + p_Border) * p_Side];
        }

        var s_Pixels = new uint[p_Side * p_Side];
        for (var y = 0; y < p_Side; ++y)
        {
            for (var x = 0; x < p_Side; ++x)
            {
                var s_X = 2 * System.Math.Clamp(x - p_Border, 0, s_Inner - 1);
                var s_Y = 2 * System.Math.Clamp(y - p_Border, 0, s_Inner - 1);
                uint s_R = 0, s_G = 0, s_B = 0;
                foreach (var s_C in (uint[])[Sample(s_X, s_Y), Sample(s_X + 1, s_Y), Sample(s_X, s_Y + 1), Sample(s_X + 1, s_Y + 1)])
                {
                    s_R += s_C >> 16 & 0xFF;
                    s_G += s_C >> 8 & 0xFF;
                    s_B += s_C & 0xFF;
                }

                s_Pixels[x + y * p_Side] = (s_R + 2) / 4 << 16 | (s_G + 2) / 4 << 8 | (s_B + 2) / 4;
            }
        }

        return EncodeDxt1(s_Pixels, p_Side);
    }

    private static uint Rgb565(ushort p_Color) =>
        (uint)((p_Color >> 11 & 0x1F) * 255 / 31) << 16 | (uint)((p_Color >> 5 & 0x3F) * 255 / 63) << 8 | (uint)((p_Color & 0x1F) * 255 / 31);

    private static uint Mix(uint p_A, uint p_B, int p_WeightA, int p_WeightB)
    {
        uint Channel(int p_Shift) => (uint)(((p_A >> p_Shift & 0xFF) * p_WeightA + (p_B >> p_Shift & 0xFF) * p_WeightB) / (p_WeightA + p_WeightB)) << p_Shift;
        return Channel(16) | Channel(8) | Channel(0);
    }

    private static uint[] Palette(ushort p_Color0, ushort p_Color1)
    {
        var s_A = Rgb565(p_Color0);
        var s_B = Rgb565(p_Color1);
        return p_Color0 > p_Color1 ? [s_A, s_B, Mix(s_A, s_B, 2, 1), Mix(s_A, s_B, 1, 2)] : [s_A, s_B, Mix(s_A, s_B, 1, 1), 0];
    }

    /// <summary>A DXT1 image's samples as 0xRRGGBB, its side a whole number of blocks or less.</summary>
    private static uint[] DecodeDxt1(byte[] p_Data, int p_Side)
    {
        var s_Blocks = (p_Side + 3) / 4;
        var s_Pixels = new uint[p_Side * p_Side];
        for (var s_Block = 0; s_Block < s_Blocks * s_Blocks; ++s_Block)
        {
            var s_Offset = 8 * s_Block;
            var s_Palette = Palette(BitConverter.ToUInt16(p_Data, s_Offset), BitConverter.ToUInt16(p_Data, s_Offset + 2));
            var s_Indices = BitConverter.ToUInt32(p_Data, s_Offset + 4);
            for (var i = 0; i < 16; ++i)
            {
                var s_X = s_Block % s_Blocks * 4 + i % 4;
                var s_Y = s_Block / s_Blocks * 4 + i / 4;
                if (s_X < p_Side && s_Y < p_Side)
                    s_Pixels[s_X + s_Y * p_Side] = s_Palette[s_Indices >> 2 * i & 3];
            }
        }

        return s_Pixels;
    }

    /// <summary>Samples of 0xRRGGBB as DXT1, each block between its darkest and brightest channels.</summary>
    public static byte[] EncodeDxt1(uint[] p_Pixels, int p_Side)
    {
        static ushort To565(uint p_C) => (ushort)(((p_C >> 16 & 0xFF) * 31 + 127) / 255 << 11 | ((p_C >> 8 & 0xFF) * 63 + 127) / 255 << 5 | ((p_C & 0xFF) * 31 + 127) / 255);

        var s_Blocks = (p_Side + 3) / 4;
        var s_Data = new byte[s_Blocks * s_Blocks * 8];
        var s_Block = new uint[16];
        for (var b = 0; b < s_Blocks * s_Blocks; ++b)
        {
            uint s_Min = 0xFFFFFF, s_Max = 0;
            for (var i = 0; i < 16; ++i)
            {
                var s_X = System.Math.Min(b % s_Blocks * 4 + i % 4, p_Side - 1);
                var s_Y = System.Math.Min(b / s_Blocks * 4 + i / 4, p_Side - 1);
                var s_C = s_Block[i] = p_Pixels[s_X + s_Y * p_Side];
                s_Min = System.Math.Min(s_Min >> 16 & 0xFF, s_C >> 16 & 0xFF) << 16 | System.Math.Min(s_Min >> 8 & 0xFF, s_C >> 8 & 0xFF) << 8 | System.Math.Min(s_Min & 0xFF, s_C & 0xFF);
                s_Max = System.Math.Max(s_Max >> 16 & 0xFF, s_C >> 16 & 0xFF) << 16 | System.Math.Max(s_Max >> 8 & 0xFF, s_C >> 8 & 0xFF) << 8 | System.Math.Max(s_Max & 0xFF, s_C & 0xFF);
            }

            var s_Color0 = To565(s_Max);
            var s_Color1 = To565(s_Min);
            if (s_Color0 < s_Color1)
                (s_Color0, s_Color1) = (s_Color1, s_Color0);
            var s_Palette = Palette(s_Color0, s_Color1);
            var s_Count = s_Color0 > s_Color1 ? 4 : 1;
            uint s_Indices = 0;
            for (var i = 0; i < 16; ++i)
            {
                var s_Best = 0;
                var s_BestError = int.MaxValue;
                for (var k = 0; k < s_Count; ++k)
                {
                    int Diff(int p_Shift) => (int)(s_Block[i] >> p_Shift & 0xFF) - (int)(s_Palette[k] >> p_Shift & 0xFF);
                    var s_Error = Diff(16) * Diff(16) + Diff(8) * Diff(8) + Diff(0) * Diff(0);
                    if (s_Error < s_BestError)
                        (s_Best, s_BestError) = (k, s_Error);
                }

                s_Indices |= (uint)s_Best << 2 * i;
            }

            BitConverter.TryWriteBytes(s_Data.AsSpan(8 * b), s_Color0);
            BitConverter.TryWriteBytes(s_Data.AsSpan(8 * b + 2), s_Color1);
            BitConverter.TryWriteBytes(s_Data.AsSpan(8 * b + 4), s_Indices);
        }

        return s_Data;
    }
}
