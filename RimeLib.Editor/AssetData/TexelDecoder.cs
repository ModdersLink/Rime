using System.Buffers.Binary;
using RimeLib.Texture.Images;

namespace RimeLib.Editor.AssetData;

/// <summary>Which of a decoded texel's channels the stored format holds; the others are filled with 0 (alpha 1).</summary>
[Flags]
public enum TexelChannels
{
    R = 1,
    G = 2,
    B = 4,
    A = 8,
    Rg = R | G,
    Rgb = R | G | B,
    Rgba = R | G | B | A,
}

/// <summary>What a format's values mean, which decides how a viewer maps them to the screen.</summary>
public enum TexelValueKind
{
    /// <summary>0..1.</summary>
    Unorm,

    /// <summary>-1..1.</summary>
    Snorm,

    /// <summary>Any float, possibly above 1 (HDR).</summary>
    Float,

    /// <summary>Whole numbers, decoded as floats.</summary>
    Uint,

    /// <summary>Depth 0..1 in red; stencil, if any, as a whole number in green.</summary>
    Depth,
}

/// <summary>
/// One 2D surface (a mip level of a face, or one slice of a 3D level) decoded to four channels per
/// texel, row by row: <see cref="Rgba8"/> for 8-bit-or-less unorm formats, <see cref="RgbaF"/> for the rest.
/// </summary>
public sealed class DecodedTexels
{
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required TexturePixelFormat Format { get; init; }
    public required TexelChannels Channels { get; init; }
    public required TexelValueKind ValueKind { get; init; }

    /// <summary>RGBA, a byte each; set for 8-bit unorm and block-compressed formats.</summary>
    public byte[]? Rgba8 { get; init; }

    /// <summary>RGBA, a float each; set for every other format.</summary>
    public float[]? RgbaF { get; init; }

    public bool IsFloat => RgbaF is not null;

    /// <summary>Channel <paramref name="p_Channel"/> (0..3) of texel (x, y), as a float (8-bit values / 255).</summary>
    public float Get(int p_X, int p_Y, int p_Channel)
    {
        var s_Index = (p_Y * Width + p_X) * 4 + p_Channel;
        return RgbaF is not null ? RgbaF[s_Index] : Rgba8![s_Index] / 255f;
    }
}

/// <summary>Decodes texels in any <see cref="TexturePixelFormat"/> to RGBA. Data is little-endian (PC).</summary>
public static class TexelDecoder
{
    /// <summary>The channels a format holds.</summary>
    public static TexelChannels ChannelsOf(TexturePixelFormat p_Format) => p_Format switch
    {
        TexturePixelFormat.Dxt5A or TexturePixelFormat.L8 or TexturePixelFormat.L16 or TexturePixelFormat.L16Uint
            or TexturePixelFormat.L32 or TexturePixelFormat.R16F or TexturePixelFormat.R32F or TexturePixelFormat.D16
            or TexturePixelFormat.D32F or TexturePixelFormat.S8 => TexelChannels.R,
        TexturePixelFormat.Dxn or TexturePixelFormat.NormalDxn or TexturePixelFormat.Rg8 or TexturePixelFormat.Gr16
            or TexturePixelFormat.Gr16F or TexturePixelFormat.Gr32F or TexturePixelFormat.Gr16Uint or TexturePixelFormat.Gr32Uint
            or TexturePixelFormat.D24S8 or TexturePixelFormat.D24FS8 or TexturePixelFormat.D32FS8 => TexelChannels.Rg,
        TexturePixelFormat.Dxt1 or TexturePixelFormat.NormalDxt1 or TexturePixelFormat.Rgb565 or TexturePixelFormat.Rgb888
            or TexturePixelFormat.R11G11B10F or TexturePixelFormat.R9G9B9E5F => TexelChannels.Rgb,
        _ => TexelChannels.Rgba,
    };

    public static TexelValueKind ValueKindOf(TexturePixelFormat p_Format) => p_Format switch
    {
        TexturePixelFormat.Abgr16F or TexturePixelFormat.Abgr32F or TexturePixelFormat.R16F or TexturePixelFormat.R32F
            or TexturePixelFormat.Gr16F or TexturePixelFormat.Gr32F or TexturePixelFormat.R11G11B10F
            or TexturePixelFormat.R9G9B9E5F => TexelValueKind.Float,
        TexturePixelFormat.Abgr16Snorm => TexelValueKind.Snorm,
        TexturePixelFormat.Abgr32 or TexturePixelFormat.Abgr16Uint or TexturePixelFormat.L16Uint or TexturePixelFormat.L32
            or TexturePixelFormat.Gr16Uint or TexturePixelFormat.Gr32Uint or TexturePixelFormat.S8 => TexelValueKind.Uint,
        TexturePixelFormat.D16 or TexturePixelFormat.D24S8 or TexturePixelFormat.D24FS8 or TexturePixelFormat.D32F
            or TexturePixelFormat.D32FS8 => TexelValueKind.Depth,
        _ => TexelValueKind.Unorm,
    };

    /// <summary>Whether a format decodes to <see cref="DecodedTexels.Rgba8"/>.</summary>
    public static bool IsEightBit(TexturePixelFormat p_Format) =>
        p_Format.BlockSize() > 0 || p_Format is TexturePixelFormat.Rgb565 or TexturePixelFormat.Rgb888 or TexturePixelFormat.Argb1555
            or TexturePixelFormat.Argb4444 or TexturePixelFormat.Argb8888 or TexturePixelFormat.L8 or TexturePixelFormat.Rg8;

    /// <summary>Slice <paramref name="p_Slice"/> of a surface (0 unless it is a 3D level).</summary>
    public static DecodedTexels Decode(TexturePixelFormat p_Format, TextureSurface p_Surface, int p_Slice = 0)
    {
        if (p_Slice < 0 || p_Slice >= p_Surface.Depth)
            throw new ArgumentOutOfRangeException(nameof(p_Slice), $"The surface has {p_Surface.Depth} slice(s).");

        var s_SliceSize = (int)p_Format.SurfaceSize(p_Surface.Width, p_Surface.Height);
        return Decode(p_Format, p_Surface.Width, p_Surface.Height, p_Surface.Data.Span.Slice(p_Slice * s_SliceSize));
    }

    /// <summary>One width x height surface, packed tightly.</summary>
    public static DecodedTexels Decode(TexturePixelFormat p_Format, int p_Width, int p_Height, ReadOnlySpan<byte> p_Data)
    {
        if (p_Width <= 0 || p_Height <= 0)
            throw new ArgumentOutOfRangeException(nameof(p_Width), $"A {p_Width}x{p_Height} surface has no texels.");

        var s_Size = p_Format.SurfaceSize(p_Width, p_Height);
        if (p_Data.Length < s_Size)
            throw new ArgumentException($"A {p_Width}x{p_Height} {p_Format} surface needs {s_Size} bytes; {p_Data.Length} were given.", nameof(p_Data));

        byte[]? s_Rgba8 = null;
        float[]? s_RgbaF = null;
        if (p_Format.BlockSize() > 0)
            s_Rgba8 = DecodeBlocks(p_Format, p_Width, p_Height, p_Data);
        else if (IsEightBit(p_Format))
            s_Rgba8 = DecodeEightBit(p_Format, p_Width * p_Height, p_Data);
        else
            s_RgbaF = DecodeFloat(p_Format, p_Width * p_Height, p_Data);

        return new DecodedTexels
        {
            Width = p_Width,
            Height = p_Height,
            Format = p_Format,
            Channels = ChannelsOf(p_Format),
            ValueKind = ValueKindOf(p_Format),
            Rgba8 = s_Rgba8,
            RgbaF = s_RgbaF,
        };
    }

    private static byte[] DecodeBlocks(TexturePixelFormat p_Format, int p_Width, int p_Height, ReadOnlySpan<byte> p_Data)
    {
        var s_Rgba = new byte[p_Width * p_Height * 4];
        var s_BlockSize = p_Format.BlockSize();
        var s_BlocksX = (p_Width + 3) / 4;
        var s_BlocksY = (p_Height + 3) / 4;
        Span<byte> s_Block = stackalloc byte[64];

        for (var s_By = 0; s_By < s_BlocksY; ++s_By)
        for (var s_Bx = 0; s_Bx < s_BlocksX; ++s_Bx)
        {
            var s_Source = p_Data.Slice((s_By * s_BlocksX + s_Bx) * s_BlockSize, s_BlockSize);
            switch (p_Format)
            {
                case TexturePixelFormat.Dxt1 or TexturePixelFormat.NormalDxt1:
                    BlockDecoders.Bc1(s_Source, s_Block, false);
                    break;
                case TexturePixelFormat.Dxt1A:
                    BlockDecoders.Bc1(s_Source, s_Block);
                    break;
                case TexturePixelFormat.Dxt3:
                    BlockDecoders.Bc2(s_Source, s_Block);
                    break;
                case TexturePixelFormat.Dxt5 or TexturePixelFormat.NormalDxt5 or TexturePixelFormat.NormalDxt5Rga:
                    BlockDecoders.Bc3(s_Source, s_Block);
                    break;
                case TexturePixelFormat.Dxt5A:
                    BlockDecoders.Bc4(s_Source, s_Block);
                    break;
                case TexturePixelFormat.Dxn or TexturePixelFormat.NormalDxn:
                    BlockDecoders.Bc5(s_Source, s_Block);
                    break;
                case TexturePixelFormat.Bc7:
                    BlockDecoders.Bc7(s_Source, s_Block);
                    break;
                default:
                    throw new NotSupportedException($"{p_Format} blocks aren't decoded.");
            }

            // Copy the block's texels that fall inside the surface (the last row and column of blocks may overhang).
            for (var y = 0; y < 4; ++y)
            {
                var s_Y = s_By * 4 + y;
                if (s_Y >= p_Height)
                    break;

                var s_Columns = System.Math.Min(4, p_Width - s_Bx * 4);
                s_Block.Slice(y * 16, s_Columns * 4).CopyTo(s_Rgba.AsSpan((s_Y * p_Width + s_Bx * 4) * 4));
            }
        }

        return s_Rgba;
    }

    private static byte[] DecodeEightBit(TexturePixelFormat p_Format, int p_Count, ReadOnlySpan<byte> p_Data)
    {
        var s_Rgba = new byte[p_Count * 4];
        for (var i = 0; i < p_Count; ++i)
        {
            byte r = 0, g = 0, b = 0, a = 255;
            switch (p_Format)
            {
                case TexturePixelFormat.Rgb565:
                {
                    var v = BinaryPrimitives.ReadUInt16LittleEndian(p_Data[(i * 2)..]);
                    r = Expand((v >> 11) & 0x1F, 5);
                    g = Expand((v >> 5) & 0x3F, 6);
                    b = Expand(v & 0x1F, 5);
                    break;
                }
                case TexturePixelFormat.Rgb888:
                    (b, g, r) = (p_Data[i * 3], p_Data[i * 3 + 1], p_Data[i * 3 + 2]);
                    break;
                case TexturePixelFormat.Argb1555:
                {
                    var v = BinaryPrimitives.ReadUInt16LittleEndian(p_Data[(i * 2)..]);
                    r = Expand((v >> 10) & 0x1F, 5);
                    g = Expand((v >> 5) & 0x1F, 5);
                    b = Expand(v & 0x1F, 5);
                    a = (byte)((v >> 15) * 255);
                    break;
                }
                case TexturePixelFormat.Argb4444:
                {
                    var v = BinaryPrimitives.ReadUInt16LittleEndian(p_Data[(i * 2)..]);
                    a = (byte)(((v >> 12) & 0xF) * 17);
                    r = (byte)(((v >> 8) & 0xF) * 17);
                    g = (byte)(((v >> 4) & 0xF) * 17);
                    b = (byte)((v & 0xF) * 17);
                    break;
                }
                case TexturePixelFormat.Argb8888:
                    (b, g, r, a) = (p_Data[i * 4], p_Data[i * 4 + 1], p_Data[i * 4 + 2], p_Data[i * 4 + 3]);
                    break;
                case TexturePixelFormat.L8:
                    r = p_Data[i];
                    break;
                case TexturePixelFormat.Rg8:
                    (r, g) = (p_Data[i * 2], p_Data[i * 2 + 1]);
                    break;
                default:
                    throw new NotSupportedException($"{p_Format} isn't an 8-bit format.");
            }

            s_Rgba[i * 4] = r;
            s_Rgba[i * 4 + 1] = g;
            s_Rgba[i * 4 + 2] = b;
            s_Rgba[i * 4 + 3] = a;
        }

        return s_Rgba;
    }

    private static byte Expand(int p_Value, int p_Bits) => (byte)((p_Value << (8 - p_Bits)) | (p_Value >> (2 * p_Bits - 8)));

    private static float[] DecodeFloat(TexturePixelFormat p_Format, int p_Count, ReadOnlySpan<byte> p_Data)
    {
        var s_Rgba = new float[p_Count * 4];
        var s_TexelSize = p_Format.TexelSize();
        for (var i = 0; i < p_Count; ++i)
        {
            var s_Texel = p_Data.Slice(i * s_TexelSize, s_TexelSize);
            float r = 0, g = 0, b = 0, a = 1;
            switch (p_Format)
            {
                case TexturePixelFormat.L16:
                    r = U16(s_Texel, 0) / 65535f;
                    break;
                case TexturePixelFormat.L16Uint:
                    r = U16(s_Texel, 0);
                    break;
                case TexturePixelFormat.L32:
                    r = U32(s_Texel, 0);
                    break;
                case TexturePixelFormat.R16F:
                    r = Half(s_Texel, 0);
                    break;
                case TexturePixelFormat.R32F:
                    r = F32(s_Texel, 0);
                    break;
                case TexturePixelFormat.S8:
                    r = s_Texel[0];
                    break;
                case TexturePixelFormat.Gr16:
                    (r, g) = (U16(s_Texel, 0) / 65535f, U16(s_Texel, 1) / 65535f);
                    break;
                case TexturePixelFormat.Gr16F:
                    (r, g) = (Half(s_Texel, 0), Half(s_Texel, 1));
                    break;
                case TexturePixelFormat.Gr16Uint:
                    (r, g) = (U16(s_Texel, 0), U16(s_Texel, 1));
                    break;
                case TexturePixelFormat.Gr32F:
                    (r, g) = (F32(s_Texel, 0), F32(s_Texel, 1));
                    break;
                case TexturePixelFormat.Gr32Uint:
                    (r, g) = (U32(s_Texel, 0), U32(s_Texel, 1));
                    break;
                case TexturePixelFormat.Abgr16:
                    (r, g, b, a) = (U16(s_Texel, 0) / 65535f, U16(s_Texel, 1) / 65535f, U16(s_Texel, 2) / 65535f, U16(s_Texel, 3) / 65535f);
                    break;
                case TexturePixelFormat.Abgr16Snorm:
                    (r, g, b, a) = (S16(s_Texel, 0), S16(s_Texel, 1), S16(s_Texel, 2), S16(s_Texel, 3));
                    break;
                case TexturePixelFormat.Abgr16Uint:
                    (r, g, b, a) = (U16(s_Texel, 0), U16(s_Texel, 1), U16(s_Texel, 2), U16(s_Texel, 3));
                    break;
                case TexturePixelFormat.Abgr16F:
                    (r, g, b, a) = (Half(s_Texel, 0), Half(s_Texel, 1), Half(s_Texel, 2), Half(s_Texel, 3));
                    break;
                case TexturePixelFormat.Abgr32F:
                    (r, g, b, a) = (F32(s_Texel, 0), F32(s_Texel, 1), F32(s_Texel, 2), F32(s_Texel, 3));
                    break;
                case TexturePixelFormat.Abgr32:
                    (r, g, b, a) = (U32(s_Texel, 0), U32(s_Texel, 1), U32(s_Texel, 2), U32(s_Texel, 3));
                    break;
                case TexturePixelFormat.A2R10G10B10:
                {
                    var v = U32(s_Texel, 0);
                    (r, g, b, a) = ((v & 0x3FF) / 1023f, ((v >> 10) & 0x3FF) / 1023f, ((v >> 20) & 0x3FF) / 1023f, (v >> 30) / 3f);
                    break;
                }
                case TexturePixelFormat.R11G11B10F:
                {
                    var v = U32(s_Texel, 0);
                    (r, g, b) = (SmallFloat(v & 0x7FF, 6), SmallFloat((v >> 11) & 0x7FF, 6), SmallFloat(v >> 22, 5));
                    break;
                }
                case TexturePixelFormat.R9G9B9E5F:
                {
                    var v = U32(s_Texel, 0);
                    var s_Scale = MathF.Pow(2, (int)(v >> 27) - 15 - 9);
                    (r, g, b) = ((v & 0x1FF) * s_Scale, ((v >> 9) & 0x1FF) * s_Scale, ((v >> 18) & 0x1FF) * s_Scale);
                    break;
                }
                case TexturePixelFormat.D16:
                    r = U16(s_Texel, 0) / 65535f;
                    break;
                case TexturePixelFormat.D24S8 or TexturePixelFormat.D24FS8:
                {
                    // D24FS8's 24-bit float depth isn't decoded: it's shown as unorm, like D24S8.
                    var v = U32(s_Texel, 0);
                    (r, g) = ((v & 0xFFFFFF) / 16777215f, v >> 24);
                    break;
                }
                case TexturePixelFormat.D32F:
                    r = F32(s_Texel, 0);
                    break;
                case TexturePixelFormat.D32FS8:
                    (r, g) = (F32(s_Texel, 0), s_Texel[4]);
                    break;
                default:
                    throw new NotSupportedException($"{p_Format} texels aren't decoded.");
            }

            s_Rgba[i * 4] = r;
            s_Rgba[i * 4 + 1] = g;
            s_Rgba[i * 4 + 2] = b;
            s_Rgba[i * 4 + 3] = a;
        }

        return s_Rgba;
    }

    private static uint U16(ReadOnlySpan<byte> p_Texel, int p_Index) => BinaryPrimitives.ReadUInt16LittleEndian(p_Texel[(p_Index * 2)..]);
    private static float S16(ReadOnlySpan<byte> p_Texel, int p_Index) =>
        System.Math.Max(-1f, BinaryPrimitives.ReadInt16LittleEndian(p_Texel[(p_Index * 2)..]) / 32767f);
    private static uint U32(ReadOnlySpan<byte> p_Texel, int p_Index) => BinaryPrimitives.ReadUInt32LittleEndian(p_Texel[(p_Index * 4)..]);
    private static float F32(ReadOnlySpan<byte> p_Texel, int p_Index) => BinaryPrimitives.ReadSingleLittleEndian(p_Texel[(p_Index * 4)..]);
    private static float Half(ReadOnlySpan<byte> p_Texel, int p_Index) => (float)BinaryPrimitives.ReadHalfLittleEndian(p_Texel[(p_Index * 2)..]);

    /// <summary>An unsigned 11- or 10-bit float: a 5-bit exponent (bias 15) and a 6- or 5-bit mantissa.</summary>
    internal static float SmallFloat(uint p_Bits, int p_MantissaBits)
    {
        var s_Exponent = (int)(p_Bits >> p_MantissaBits) & 0x1F;
        var s_Mantissa = p_Bits & ((1u << p_MantissaBits) - 1);
        var s_Fraction = s_Mantissa / (float)(1 << p_MantissaBits);
        return s_Exponent switch
        {
            0 => s_Fraction * MathF.Pow(2, -14),
            31 => s_Mantissa == 0 ? float.PositiveInfinity : float.NaN,
            _ => (1 + s_Fraction) * MathF.Pow(2, s_Exponent - 15),
        };
    }
}
