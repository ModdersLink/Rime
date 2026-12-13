namespace RimeLib.Editor.AssetData;

/// <summary>
/// Decodes one 4x4 block of a block-compressed format into 16 RGBA texels (64 bytes, row by row).
/// BC1–BC5 as D3D10 defines them, and BC7.
/// </summary>
public static class BlockDecoders
{
    /// <summary>BC1 (DXT1). Without <paramref name="p_PunchThrough"/> the three-colour mode's fourth colour is opaque black.</summary>
    public static void Bc1(ReadOnlySpan<byte> p_Block, Span<byte> p_Rgba, bool p_PunchThrough = true)
    {
        ColorBlock(p_Block, p_Rgba, false, p_PunchThrough ? (byte)0 : (byte)255);
    }

    /// <summary>BC2 (DXT3): explicit 4-bit alpha, then a BC1 colour block (always four colours).</summary>
    public static void Bc2(ReadOnlySpan<byte> p_Block, Span<byte> p_Rgba)
    {
        ColorBlock(p_Block.Slice(8, 8), p_Rgba, true, 255);
        for (var i = 0; i < 16; ++i)
        {
            var s_Nibble = (p_Block[i / 2] >> (i % 2 * 4)) & 0xF;
            p_Rgba[i * 4 + 3] = (byte)(s_Nibble * 17);
        }
    }

    /// <summary>BC3 (DXT5): a BC4 alpha block, then a BC1 colour block (always four colours).</summary>
    public static void Bc3(ReadOnlySpan<byte> p_Block, Span<byte> p_Rgba)
    {
        ColorBlock(p_Block.Slice(8, 8), p_Rgba, true, 255);
        ChannelBlock(p_Block[..8], p_Rgba, 3);
    }

    /// <summary>BC4 (DXT5A, ATI1): one channel, into red; green and blue are 0, alpha 255.</summary>
    public static void Bc4(ReadOnlySpan<byte> p_Block, Span<byte> p_Rgba)
    {
        Fill(p_Rgba, 0, 0, 0, 255);
        ChannelBlock(p_Block, p_Rgba, 0);
    }

    /// <summary>BC5 (DXN, ATI2): two channels, into red and green; blue is 0, alpha 255.</summary>
    public static void Bc5(ReadOnlySpan<byte> p_Block, Span<byte> p_Rgba)
    {
        Fill(p_Rgba, 0, 0, 0, 255);
        ChannelBlock(p_Block[..8], p_Rgba, 0);
        ChannelBlock(p_Block.Slice(8, 8), p_Rgba, 1);
    }

    private static void Fill(Span<byte> p_Rgba, byte p_R, byte p_G, byte p_B, byte p_A)
    {
        for (var i = 0; i < 16; ++i)
        {
            p_Rgba[i * 4] = p_R;
            p_Rgba[i * 4 + 1] = p_G;
            p_Rgba[i * 4 + 2] = p_B;
            p_Rgba[i * 4 + 3] = p_A;
        }
    }

    /// <summary>
    /// A BC1 colour block. <paramref name="p_FourColors"/> forces the four-colour mode (BC2, BC3); otherwise
    /// colour 0 &lt;= colour 1 selects three colours and black, whose alpha is <paramref name="p_BlackAlpha"/>.
    /// </summary>
    private static void ColorBlock(ReadOnlySpan<byte> p_Block, Span<byte> p_Rgba, bool p_FourColors, byte p_BlackAlpha)
    {
        var s_C0 = p_Block[0] | (p_Block[1] << 8);
        var s_C1 = p_Block[2] | (p_Block[3] << 8);
        Span<int> s_Palette = stackalloc int[16];
        Unpack565(s_C0, s_Palette[..4]);
        Unpack565(s_C1, s_Palette.Slice(4, 4));

        if (p_FourColors || s_C0 > s_C1)
        {
            for (var c = 0; c < 3; ++c)
            {
                s_Palette[8 + c] = (2 * s_Palette[c] + s_Palette[4 + c] + 1) / 3;
                s_Palette[12 + c] = (s_Palette[c] + 2 * s_Palette[4 + c] + 1) / 3;
            }

            s_Palette[11] = s_Palette[15] = 255;
        }
        else
        {
            for (var c = 0; c < 3; ++c)
                s_Palette[8 + c] = (s_Palette[c] + s_Palette[4 + c]) / 2;
            s_Palette[11] = 255;
            s_Palette[12] = s_Palette[13] = s_Palette[14] = 0;
            s_Palette[15] = p_BlackAlpha;
        }

        var s_Bits = (uint)(p_Block[4] | (p_Block[5] << 8) | (p_Block[6] << 16) | (p_Block[7] << 24));
        for (var i = 0; i < 16; ++i)
        {
            var s_Index = (int)((s_Bits >> (i * 2)) & 3) * 4;
            for (var c = 0; c < 4; ++c)
                p_Rgba[i * 4 + c] = (byte)s_Palette[s_Index + c];
        }
    }

    private static void Unpack565(int p_Color, Span<int> p_Rgba)
    {
        var s_R = (p_Color >> 11) & 0x1F;
        var s_G = (p_Color >> 5) & 0x3F;
        var s_B = p_Color & 0x1F;
        p_Rgba[0] = (s_R << 3) | (s_R >> 2);
        p_Rgba[1] = (s_G << 2) | (s_G >> 4);
        p_Rgba[2] = (s_B << 3) | (s_B >> 2);
        p_Rgba[3] = 255;
    }

    /// <summary>A BC4 block's 16 values into channel <paramref name="p_Channel"/> of each texel.</summary>
    private static void ChannelBlock(ReadOnlySpan<byte> p_Block, Span<byte> p_Rgba, int p_Channel)
    {
        int s_V0 = p_Block[0], s_V1 = p_Block[1];
        Span<int> s_Palette = stackalloc int[8];
        s_Palette[0] = s_V0;
        s_Palette[1] = s_V1;
        if (s_V0 > s_V1)
        {
            for (var i = 1; i < 7; ++i)
                s_Palette[i + 1] = ((7 - i) * s_V0 + i * s_V1 + 3) / 7;
        }
        else
        {
            for (var i = 1; i < 5; ++i)
                s_Palette[i + 1] = ((5 - i) * s_V0 + i * s_V1 + 2) / 5;
            s_Palette[6] = 0;
            s_Palette[7] = 255;
        }

        ulong s_Bits = 0;
        for (var i = 7; i >= 2; --i)
            s_Bits = (s_Bits << 8) | p_Block[i];

        for (var i = 0; i < 16; ++i)
            p_Rgba[i * 4 + p_Channel] = (byte)s_Palette[(int)((s_Bits >> (i * 3)) & 7)];
    }

    // ---- BC7 ----------------------------------------------------------------------------------------

    private readonly record struct Bc7Mode(int Subsets, int PartitionBits, int RotationBits, int IndexSelectionBits,
        int ColorBits, int AlphaBits, int EndpointPBits, int SharedPBits, int IndexBits, int IndexBits2);

    private static readonly Bc7Mode[] s_Bc7Modes =
    [
        new(3, 4, 0, 0, 4, 0, 1, 0, 3, 0),
        new(2, 6, 0, 0, 6, 0, 0, 1, 3, 0),
        new(3, 6, 0, 0, 5, 0, 0, 0, 2, 0),
        new(2, 6, 0, 0, 7, 0, 1, 0, 2, 0),
        new(1, 0, 2, 1, 5, 6, 0, 0, 2, 3),
        new(1, 0, 2, 0, 7, 8, 0, 0, 2, 2),
        new(1, 0, 0, 0, 7, 7, 1, 0, 4, 0),
        new(2, 6, 0, 0, 5, 5, 1, 0, 2, 0),
    ];

    /// <summary>Two-subset partitions: bit i set puts texel i in subset 1.</summary>
    internal static readonly ushort[] c_Partitions2 =
    [
        0xcccc, 0x8888, 0xeeee, 0xecc8, 0xc880, 0xfeec, 0xfec8, 0xec80,
        0xc800, 0xffec, 0xfe80, 0xe800, 0xffe8, 0xff00, 0xfff0, 0xf000,
        0xf710, 0x008e, 0x7100, 0x08ce, 0x008c, 0x7310, 0x3100, 0x8cce,
        0x088c, 0x3110, 0x6666, 0x366c, 0x17e8, 0x0ff0, 0x718e, 0x399c,
        0xaaaa, 0xf0f0, 0x5a5a, 0x33cc, 0x3c3c, 0x55aa, 0x9696, 0xa55a,
        0x73ce, 0x13c8, 0x324c, 0x3bdc, 0x6996, 0xc33c, 0x9966, 0x0660,
        0x0272, 0x04e4, 0x4e40, 0x2720, 0xc936, 0x936c, 0x39c6, 0x639c,
        0x9336, 0x9cc6, 0x817e, 0xe718, 0xccf0, 0x0fcc, 0x7744, 0xee22,
    ];

    /// <summary>Three-subset partitions: bits 2i..2i+1 are texel i's subset.</summary>
    internal static readonly uint[] c_Partitions3 =
    [
        0xaa685050, 0x6a5a5040, 0x5a5a4200, 0x5450a0a8, 0xa5a50000, 0xa0a05050, 0x5555a0a0, 0x5a5a5050,
        0xaa550000, 0xaa555500, 0xaaaa5500, 0x90909090, 0x94949494, 0xa4a4a4a4, 0xa9a59450, 0x2a0a4250,
        0xa5945040, 0x0a425054, 0xa5a5a500, 0x55a0a0a0, 0xa8a85454, 0x6a6a4040, 0xa4a45000, 0x1a1a0500,
        0x0050a4a4, 0xaaa59090, 0x14696914, 0x69691400, 0xa08585a0, 0xaa821414, 0x50a4a450, 0x6a5a0200,
        0xa9a58000, 0x5090a0a8, 0xa8a09050, 0x24242424, 0x00aa5500, 0x24924924, 0x24499224, 0x50a50a50,
        0x500aa550, 0xaaaa4444, 0x66660000, 0xa5a0a5a0, 0x50a050a0, 0x69286928, 0x44aaaa44, 0x66666600,
        0xaa444444, 0x54a854a8, 0x95809580, 0x96969600, 0xa85454a8, 0x80959580, 0xaa141414, 0x96960000,
        0xaaaa1414, 0xa05050a0, 0xa0a5a5a0, 0x96000000, 0x40804080, 0xa9a8a9a8, 0xaaaaaa44, 0x2a4a5254,
    ];

    /// <summary>The anchor texel of subset 1 in a two-subset partition.</summary>
    internal static readonly byte[] c_Anchors2 =
    [
        15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15,
        15, 2, 8, 2, 2, 8, 8, 15, 2, 8, 2, 2, 8, 8, 2, 2,
        15, 15, 6, 8, 2, 8, 15, 15, 2, 8, 2, 2, 2, 15, 15, 6,
        6, 2, 6, 8, 15, 15, 2, 2, 15, 15, 15, 15, 15, 2, 2, 15,
    ];

    /// <summary>The anchor texel of subset 1 in a three-subset partition.</summary>
    internal static readonly byte[] c_Anchors3A =
    [
        3, 3, 15, 15, 8, 3, 15, 15, 8, 8, 6, 6, 6, 5, 3, 3,
        3, 3, 8, 15, 3, 3, 6, 10, 5, 8, 8, 6, 8, 5, 15, 15,
        8, 15, 3, 5, 6, 10, 8, 15, 15, 3, 15, 5, 15, 15, 15, 15,
        3, 15, 5, 5, 5, 8, 5, 10, 5, 10, 8, 13, 15, 12, 3, 3,
    ];

    /// <summary>The anchor texel of subset 2 in a three-subset partition.</summary>
    internal static readonly byte[] c_Anchors3B =
    [
        15, 8, 8, 3, 15, 15, 3, 8, 15, 15, 15, 15, 15, 15, 15, 8,
        15, 8, 15, 3, 15, 8, 15, 8, 3, 15, 6, 10, 15, 15, 10, 8,
        15, 3, 15, 10, 10, 8, 9, 10, 6, 15, 8, 15, 3, 6, 6, 8,
        15, 3, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 3, 15, 15, 8,
    ];

    private static readonly byte[] s_Weights2 = [0, 21, 43, 64];
    private static readonly byte[] s_Weights3 = [0, 9, 18, 27, 37, 46, 55, 64];
    private static readonly byte[] s_Weights4 = [0, 4, 9, 13, 17, 21, 26, 30, 34, 38, 43, 47, 51, 55, 60, 64];

    /// <summary>The subset of texel <paramref name="p_Texel"/> in a partition.</summary>
    internal static int Subset(int p_Subsets, int p_Partition, int p_Texel) => p_Subsets switch
    {
        2 => (c_Partitions2[p_Partition] >> p_Texel) & 1,
        3 => (int)(c_Partitions3[p_Partition] >> (p_Texel * 2)) & 3,
        _ => 0,
    };

    private static bool IsAnchor(int p_Subsets, int p_Partition, int p_Texel) =>
        p_Texel == 0
        || (p_Subsets == 2 && p_Texel == c_Anchors2[p_Partition])
        || (p_Subsets == 3 && (p_Texel == c_Anchors3A[p_Partition] || p_Texel == c_Anchors3B[p_Partition]));

    private ref struct BitReader(ReadOnlySpan<byte> p_Data)
    {
        private readonly ReadOnlySpan<byte> m_Data = p_Data;
        private int m_Position;

        public int Read(int p_Count)
        {
            var s_Value = 0;
            for (var i = 0; i < p_Count; ++i, ++m_Position)
                s_Value |= ((m_Data[m_Position >> 3] >> (m_Position & 7)) & 1) << i;
            return s_Value;
        }
    }

    /// <summary>BC7. A reserved mode (the first byte is 0) decodes to transparent black, as D3D does.</summary>
    public static void Bc7(ReadOnlySpan<byte> p_Block, Span<byte> p_Rgba)
    {
        var s_Bits = new BitReader(p_Block);
        var s_ModeIndex = 0;
        while (s_ModeIndex < 8 && s_Bits.Read(1) == 0)
            ++s_ModeIndex;

        if (s_ModeIndex == 8)
        {
            Fill(p_Rgba, 0, 0, 0, 0);
            return;
        }

        var s_Mode = s_Bc7Modes[s_ModeIndex];
        var s_Partition = s_Bits.Read(s_Mode.PartitionBits);
        var s_Rotation = s_Bits.Read(s_Mode.RotationBits);
        var s_IndexSelection = s_Bits.Read(s_Mode.IndexSelectionBits);

        // [endpoint][channel]: endpoints 2s and 2s+1 belong to subset s.
        var s_EndpointCount = s_Mode.Subsets * 2;
        Span<int> s_Endpoints = stackalloc int[6 * 4];
        for (var c = 0; c < 3; ++c)
            for (var e = 0; e < s_EndpointCount; ++e)
                s_Endpoints[e * 4 + c] = s_Bits.Read(s_Mode.ColorBits);
        for (var e = 0; e < s_EndpointCount; ++e)
            s_Endpoints[e * 4 + 3] = s_Mode.AlphaBits > 0 ? s_Bits.Read(s_Mode.AlphaBits) : 255;

        var s_ColorBits = s_Mode.ColorBits;
        var s_AlphaBits = s_Mode.AlphaBits;
        if (s_Mode.EndpointPBits > 0 || s_Mode.SharedPBits > 0)
        {
            Span<int> s_PBits = stackalloc int[6];
            if (s_Mode.EndpointPBits > 0)
            {
                for (var e = 0; e < s_EndpointCount; ++e)
                    s_PBits[e] = s_Bits.Read(1);
            }
            else
            {
                for (var s = 0; s < s_Mode.Subsets; ++s)
                    s_PBits[s * 2] = s_PBits[s * 2 + 1] = s_Bits.Read(1);
            }

            for (var e = 0; e < s_EndpointCount; ++e)
            {
                for (var c = 0; c < 3; ++c)
                    s_Endpoints[e * 4 + c] = (s_Endpoints[e * 4 + c] << 1) | s_PBits[e];
                if (s_AlphaBits > 0)
                    s_Endpoints[e * 4 + 3] = (s_Endpoints[e * 4 + 3] << 1) | s_PBits[e];
            }

            ++s_ColorBits;
            if (s_AlphaBits > 0)
                ++s_AlphaBits;
        }

        for (var e = 0; e < s_EndpointCount; ++e)
        {
            for (var c = 0; c < 3; ++c)
                s_Endpoints[e * 4 + c] = Expand(s_Endpoints[e * 4 + c], s_ColorBits);
            if (s_AlphaBits > 0)
                s_Endpoints[e * 4 + 3] = Expand(s_Endpoints[e * 4 + 3], s_AlphaBits);
        }

        Span<int> s_Indices = stackalloc int[16];
        Span<int> s_Indices2 = stackalloc int[16];
        for (var i = 0; i < 16; ++i)
            s_Indices[i] = s_Bits.Read(IsAnchor(s_Mode.Subsets, s_Partition, i) ? s_Mode.IndexBits - 1 : s_Mode.IndexBits);
        if (s_Mode.IndexBits2 > 0)
        {
            for (var i = 0; i < 16; ++i)
                s_Indices2[i] = s_Bits.Read(i == 0 ? s_Mode.IndexBits2 - 1 : s_Mode.IndexBits2);
        }

        Span<int> s_Texel = stackalloc int[4];
        for (var i = 0; i < 16; ++i)
        {
            var s_Subset = Subset(s_Mode.Subsets, s_Partition, i);
            var s_E0 = s_Subset * 2 * 4;
            var s_E1 = s_E0 + 4;

            int s_ColorIndex, s_ColorIndexBits, s_AlphaIndex, s_AlphaIndexBits;
            if (s_Mode.IndexBits2 == 0)
            {
                s_ColorIndex = s_AlphaIndex = s_Indices[i];
                s_ColorIndexBits = s_AlphaIndexBits = s_Mode.IndexBits;
            }
            else if (s_IndexSelection == 0)
            {
                (s_ColorIndex, s_ColorIndexBits) = (s_Indices[i], s_Mode.IndexBits);
                (s_AlphaIndex, s_AlphaIndexBits) = (s_Indices2[i], s_Mode.IndexBits2);
            }
            else
            {
                (s_ColorIndex, s_ColorIndexBits) = (s_Indices2[i], s_Mode.IndexBits2);
                (s_AlphaIndex, s_AlphaIndexBits) = (s_Indices[i], s_Mode.IndexBits);
            }

            var s_ColorWeight = Weight(s_ColorIndexBits, s_ColorIndex);
            var s_AlphaWeight = Weight(s_AlphaIndexBits, s_AlphaIndex);
            for (var c = 0; c < 3; ++c)
                s_Texel[c] = Interpolate(s_Endpoints[s_E0 + c], s_Endpoints[s_E1 + c], s_ColorWeight);
            s_Texel[3] = s_Mode.AlphaBits > 0 ? Interpolate(s_Endpoints[s_E0 + 3], s_Endpoints[s_E1 + 3], s_AlphaWeight) : 255;

            if (s_Rotation > 0)
                (s_Texel[3], s_Texel[s_Rotation - 1]) = (s_Texel[s_Rotation - 1], s_Texel[3]);

            for (var c = 0; c < 4; ++c)
                p_Rgba[i * 4 + c] = (byte)s_Texel[c];
        }
    }

    private static int Expand(int p_Value, int p_Bits) =>
        p_Bits >= 8 ? p_Value : (p_Value << (8 - p_Bits)) | (p_Value >> (2 * p_Bits - 8));

    private static int Weight(int p_Bits, int p_Index) => p_Bits switch
    {
        2 => s_Weights2[p_Index],
        3 => s_Weights3[p_Index],
        _ => s_Weights4[p_Index],
    };

    private static int Interpolate(int p_E0, int p_E1, int p_Weight) => ((64 - p_Weight) * p_E0 + p_Weight * p_E1 + 32) >> 6;
}
