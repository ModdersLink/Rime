using System;
using RimeLib.Editor.AssetData;
using RimeLib.Texture.Images;
using Xunit;

namespace RimeLib.Tests.Editor;

public sealed class TexelDecoderTest
{
    /// <summary>Writes BC7 fields least significant bit first, as the format reads them.</summary>
    private sealed class BitWriter
    {
        public readonly byte[] Bytes = new byte[16];
        private int m_Position;

        public BitWriter Write(int p_Value, int p_Count)
        {
            for (var i = 0; i < p_Count; ++i, ++m_Position)
                Bytes[m_Position >> 3] |= (byte)(((p_Value >> i) & 1) << (m_Position & 7));
            return this;
        }
    }

    private static byte[] Texel(DecodedTexels p_Texels, int p_X, int p_Y) =>
        p_Texels.Rgba8.AsSpan((p_Y * p_Texels.Width + p_X) * 4, 4).ToArray();

    // A BC1 block: colour 0 = pure red (0xF800), colour 1 = pure blue (0x001F), with the given indices.
    private static byte[] Bc1Block(ushort p_C0, ushort p_C1, uint p_Indices) =>
    [
        (byte)p_C0, (byte)(p_C0 >> 8), (byte)p_C1, (byte)(p_C1 >> 8),
        (byte)p_Indices, (byte)(p_Indices >> 8), (byte)(p_Indices >> 16), (byte)(p_Indices >> 24),
    ];

    [Fact]
    public void Bc1_FourColourMode_InterpolatesThirds()
    {
        // Texels 0..3 use indices 0, 1, 2, 3.
        var s_Texels = TexelDecoder.Decode(TexturePixelFormat.Dxt1, 4, 4, Bc1Block(0xF800, 0x001F, 0b11_10_01_00));

        Assert.Equal(new byte[] { 255, 0, 0, 255 }, Texel(s_Texels, 0, 0));
        Assert.Equal(new byte[] { 0, 0, 255, 255 }, Texel(s_Texels, 1, 0));
        Assert.Equal(new byte[] { 170, 0, 85, 255 }, Texel(s_Texels, 2, 0));
        Assert.Equal(new byte[] { 85, 0, 170, 255 }, Texel(s_Texels, 3, 0));
        Assert.Equal(TexelChannels.Rgb, s_Texels.Channels);
    }

    [Fact]
    public void Bc1_ThreeColourMode_IndexThreeIsTransparentOnlyWithAlpha()
    {
        // colour 0 <= colour 1 selects the three-colour mode; texel 0 uses index 3.
        var s_Block = Bc1Block(0x001F, 0xF800, 0b11);

        Assert.Equal(new byte[] { 0, 0, 0, 0 }, Texel(TexelDecoder.Decode(TexturePixelFormat.Dxt1A, 4, 4, s_Block), 0, 0));
        Assert.Equal(new byte[] { 0, 0, 0, 255 }, Texel(TexelDecoder.Decode(TexturePixelFormat.Dxt1, 4, 4, s_Block), 0, 0));
    }

    [Fact]
    public void Bc3_AlphaPalette_EightValues()
    {
        // Alpha endpoints 255 and 0 (eight-value mode); texel 0 index 0, texel 1 index 1, texel 2 index 2.
        var s_AlphaBits = 0b010_001_000UL;
        var s_Block = new byte[16];
        s_Block[0] = 255;
        s_Block[1] = 0;
        for (var i = 0; i < 6; ++i)
            s_Block[2 + i] = (byte)(s_AlphaBits >> (i * 8));
        Bc1Block(0xFFFF, 0xFFFF, 0).CopyTo(s_Block, 8);

        var s_Texels = TexelDecoder.Decode(TexturePixelFormat.Dxt5, 4, 4, s_Block);

        Assert.Equal(255, Texel(s_Texels, 0, 0)[3]);
        Assert.Equal(0, Texel(s_Texels, 1, 0)[3]);
        Assert.Equal((6 * 255 + 3) / 7, Texel(s_Texels, 2, 0)[3]);
        Assert.Equal(255, Texel(s_Texels, 0, 0)[0]);
    }

    [Fact]
    public void Bc4AndBc5_FillRedAndGreen()
    {
        byte[] s_Channel = [200, 100, 0, 0, 0, 0, 0, 0];
        var s_Bc4 = TexelDecoder.Decode(TexturePixelFormat.Dxt5A, 4, 4, s_Channel);
        Assert.Equal(new byte[] { 200, 0, 0, 255 }, Texel(s_Bc4, 3, 3));
        Assert.Equal(TexelChannels.R, s_Bc4.Channels);

        byte[] s_Two = [200, 100, 0, 0, 0, 0, 0, 0, 50, 10, 0, 0, 0, 0, 0, 0];
        var s_Bc5 = TexelDecoder.Decode(TexturePixelFormat.NormalDxn, 4, 4, s_Two);
        Assert.Equal(new byte[] { 200, 50, 0, 255 }, Texel(s_Bc5, 1, 2));
    }

    [Fact]
    public void Blocks_SmallerSurface_KeepsOnlyTexelsInside()
    {
        // A 2x2 surface still takes a whole block; texel (1,1) is block texel 5 (index 1 = blue).
        var s_Texels = TexelDecoder.Decode(TexturePixelFormat.Dxt1, 2, 2, Bc1Block(0xF800, 0x001F, 1u << 10));

        Assert.Equal(16, s_Texels.Rgba8!.Length);
        Assert.Equal(new byte[] { 255, 0, 0, 255 }, Texel(s_Texels, 0, 1));
        Assert.Equal(new byte[] { 0, 0, 255, 255 }, Texel(s_Texels, 1, 1));
    }

    [Fact]
    public void Blocks_SeveralBlocks_LaidOutRowByRow()
    {
        // An 8x4 surface: a red block, then a blue one.
        var s_Data = new byte[16];
        Bc1Block(0xF800, 0xF800, 0).CopyTo(s_Data, 0);
        Bc1Block(0x001F, 0x001F, 0).CopyTo(s_Data, 8);

        var s_Texels = TexelDecoder.Decode(TexturePixelFormat.Dxt1, 8, 4, s_Data);

        Assert.Equal(255, Texel(s_Texels, 3, 3)[0]);
        Assert.Equal(255, Texel(s_Texels, 4, 0)[2]);
    }

    [Fact]
    public void Bc7_Mode6_InterpolatesEndpointsWithPBits()
    {
        var s_Bits = new BitWriter().Write(1 << 6, 7);
        // R, G, B, A: endpoint 0 then endpoint 1, 7 bits each.
        s_Bits.Write(50, 7).Write(10, 7);
        s_Bits.Write(60, 7).Write(20, 7);
        s_Bits.Write(70, 7).Write(30, 7);
        s_Bits.Write(127, 7).Write(0, 7);
        s_Bits.Write(1, 1).Write(0, 1);
        // Texel 0 (the anchor) has 3 index bits, the rest 4: texel 1 uses index 15 (endpoint 1).
        s_Bits.Write(0, 3).Write(15, 4);

        var s_Texels = TexelDecoder.Decode(TexturePixelFormat.Bc7, 4, 4, s_Bits.Bytes);

        Assert.Equal(new byte[] { 101, 121, 141, 255 }, Texel(s_Texels, 0, 0));
        Assert.Equal(new byte[] { 20, 40, 60, 0 }, Texel(s_Texels, 1, 0));
    }

    [Fact]
    public void Bc7_ReservedMode_IsTransparentBlack()
    {
        var s_Texels = TexelDecoder.Decode(TexturePixelFormat.Bc7, 4, 4, new byte[16]);
        Assert.Equal(new byte[] { 0, 0, 0, 0 }, Texel(s_Texels, 2, 2));
    }

    [Fact]
    public void Bc7_PartitionTables_AnchorsLieInTheirSubsets()
    {
        for (var p = 0; p < 64; ++p)
        {
            Assert.Equal(0, BlockDecoders.Subset(2, p, 0));
            Assert.Equal(1, BlockDecoders.Subset(2, p, BlockDecoders.c_Anchors2[p]));
            Assert.Equal(0, BlockDecoders.Subset(3, p, 0));
            Assert.Equal(1, BlockDecoders.Subset(3, p, BlockDecoders.c_Anchors3A[p]));
            Assert.Equal(2, BlockDecoders.Subset(3, p, BlockDecoders.c_Anchors3B[p]));
        }
    }

    [Fact]
    public void Argb8888_IsStoredBgra()
    {
        var s_Texels = TexelDecoder.Decode(TexturePixelFormat.Argb8888, 1, 1, [1, 2, 3, 4]);
        Assert.Equal(new byte[] { 3, 2, 1, 4 }, Texel(s_Texels, 0, 0));
    }

    [Fact]
    public void Rgb565_ExpandsToFullRange()
    {
        var s_Texels = TexelDecoder.Decode(TexturePixelFormat.Rgb565, 2, 1, [0x00, 0xF8, 0xE0, 0x07]);
        Assert.Equal(new byte[] { 255, 0, 0, 255 }, Texel(s_Texels, 0, 0));
        Assert.Equal(new byte[] { 0, 255, 0, 255 }, Texel(s_Texels, 1, 0));
    }

    [Fact]
    public void FloatFormats_DecodeToFloats()
    {
        var s_Half = TexelDecoder.Decode(TexturePixelFormat.Abgr16F, 1, 1, [0x00, 0x3C, 0x00, 0x40, 0x00, 0x38, 0x00, 0x00]);
        Assert.True(s_Half.IsFloat);
        Assert.Equal(TexelValueKind.Float, s_Half.ValueKind);
        Assert.Equal(new[] { 1f, 2f, 0.5f, 0f }, s_Half.RgbaF);

        // R11G11B10F: 1.0 is exponent 15, mantissa 0, in each field.
        var s_Packed = (15u << 6) | ((15u << 6) << 11) | ((15u << 5) << 22);
        var s_Small = TexelDecoder.Decode(TexturePixelFormat.R11G11B10F, 1, 1, BitConverter.GetBytes(s_Packed));
        Assert.Equal(new[] { 1f, 1f, 1f, 1f }, s_Small.RgbaF);

        // R9G9B9E5: mantissa 256 with exponent 16 is 256 * 2^(16 - 24) = 1.
        var s_Shared = 256u | (128u << 9) | (16u << 27);
        var s_SharedTexels = TexelDecoder.Decode(TexturePixelFormat.R9G9B9E5F, 1, 1, BitConverter.GetBytes(s_Shared));
        Assert.Equal(new[] { 1f, 0.5f, 0f, 1f }, s_SharedTexels.RgbaF);
    }

    [Fact]
    public void Depth_D24S8_SplitsDepthAndStencil()
    {
        var s_Texels = TexelDecoder.Decode(TexturePixelFormat.D24S8, 1, 1, [0xFF, 0xFF, 0xFF, 7]);
        Assert.Equal(1f, s_Texels.Get(0, 0, 0));
        Assert.Equal(7f, s_Texels.Get(0, 0, 1));
        Assert.Equal(TexelValueKind.Depth, s_Texels.ValueKind);
    }

    [Fact]
    public void Decode_ThreeDSurface_ReadsTheSlice()
    {
        var s_Surface = new TextureSurface(0, 1, 1, 2, new byte[] { 0, 0, 10, 255, 0, 0, 20, 255 });
        Assert.Equal(20, TexelDecoder.Decode(TexturePixelFormat.Argb8888, s_Surface, 1).Rgba8![0]);
    }

    [Fact]
    public void Decode_ShortData_Throws()
    {
        Assert.Throws<ArgumentException>(() => TexelDecoder.Decode(TexturePixelFormat.Dxt5, 8, 8, new byte[16]));
    }

    [Fact]
    public void Decode_EveryFormat_Decodes()
    {
        foreach (var s_Format in Enum.GetValues<TexturePixelFormat>())
        {
            var s_Data = new byte[s_Format.SurfaceSize(4, 4)];
            var s_Texels = TexelDecoder.Decode(s_Format, 4, 4, s_Data);
            Assert.Equal(64, s_Texels.IsFloat ? s_Texels.RgbaF!.Length : s_Texels.Rgba8!.Length);
        }
    }
}
