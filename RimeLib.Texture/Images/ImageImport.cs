using System;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.IO;
using RimeLib.Texture.DDS;
using DxgiFormat = SharpDX.DXGI.Format;
using StbImageSharp;

namespace RimeLib.Texture.Images;

/// <summary>Turns a PNG or DDS file into a <see cref="TextureImage"/> with its mip chain.</summary>
public static class ImageImport
{
    private const int c_MaxSize = 8192;

    private static readonly byte[] s_PngSignature = [0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A];

    /// <summary>
    /// A PNG as a 2D <see cref="TexturePixelFormat.Argb8888"/> image of one mip level: texels in the
    /// byte order R, G, B, A with straight alpha. The colour values are the file's own: its gamma and
    /// colour profile are not applied, and 16-bit channels keep their high byte. The caller sets the
    /// options and the chunk.
    /// </summary>
    public static TextureImage Decode(byte[] p_Png)
    {
        if (!p_Png.AsSpan().StartsWith(s_PngSignature))
            throw new InvalidDataException("The image is not a PNG.");

        var s_Info = ImageInfo.FromStream(new MemoryStream(p_Png, false)) ?? throw new InvalidDataException("The PNG has no readable header.");
        if (s_Info.Width > c_MaxSize || s_Info.Height > c_MaxSize)
            throw new InvalidDataException($"A {s_Info.Width}x{s_Info.Height} PNG; textures are at most {c_MaxSize} texels on each side.");

        ImageResult s_Result;
        try
        {
            s_Result = ImageResult.FromMemory(p_Png, ColorComponents.RedGreenBlueAlpha);
        }
        catch (InvalidOperationException s_Error)
        {
            throw new InvalidDataException("The PNG could not be decoded.", s_Error);
        }

        return new TextureImage
        {
            Kind = TextureKind.Texture2D,
            Format = TexturePixelFormat.Argb8888,
            Width = s_Result.Width,
            Height = s_Result.Height,
            Data = s_Result.Data,
        };
    }

    /// <summary>
    /// A DDS as an image with the file's own mip levels, faces or slices, its texels as they are
    /// stored. A normal map takes the normal formats of its DXT1 or DXT5 blocks. The caller sets the
    /// options, the group and the chunk.
    /// </summary>
    public static TextureImage DecodeDds(byte[] p_Dds, bool p_NormalMap = false)
    {
        if (p_Dds.Length < 4 || BitConverter.ToUInt32(p_Dds) != DDSHeader.c_DDSMagic)
            throw new InvalidDataException("The image is not a DDS.");

        using var s_Reader = new RimeReader(new MemoryStream(p_Dds, false));
        DDSHeader s_Header;
        try
        {
            s_Header = new DDSHeader(s_Reader);
        }
        catch (EndOfStreamException s_Error)
        {
            throw new InvalidDataException("The DDS header is cut short.", s_Error);
        }

        var s_Format = DdsFormat(s_Header);
        if (p_NormalMap)
        {
            s_Format = s_Format switch
            {
                TexturePixelFormat.Dxt1 => TexturePixelFormat.NormalDxt1,
                TexturePixelFormat.Dxt5 => TexturePixelFormat.NormalDxt5,
                _ => s_Format,
            };
        }

        var s_Dx10 = s_Header.Dx10Header;
        var s_Volume = s_Header.Caps2.HasFlag(DDSCaps2.Volume) || s_Dx10?.ResourceDimension == DDSResoruceDimension.Texture3D;
        var s_Cube = s_Header.Caps2.HasFlag(DDSCaps2.Cubemap) || s_Dx10?.MiscFlag.HasFlag(DDSMiscFlag1.TextureCube) == true;
        var s_Items = (int)System.Math.Max(1u, s_Dx10?.ArraySize ?? 1u);

        if (s_Dx10 == null && s_Cube && (s_Header.Caps2 & DDSCaps2.AllFaces) != DDSCaps2.AllFaces)
            throw new InvalidDataException("A DDS cube map without all six faces.");

        var s_Kind = s_Volume ? TextureKind.Texture3D
            : s_Cube ? (s_Items > 1 ? TextureKind.CubeArray : TextureKind.Cube)
            : s_Items > 1 ? TextureKind.Texture2DArray : TextureKind.Texture2D;
        var s_Slices = s_Volume ? 1 : s_Cube ? 6 * s_Items : s_Items;

        var s_Image = new TextureImage
        {
            Kind = s_Kind,
            Format = s_Format,
            Width = checked((int)s_Header.Width),
            Height = checked((int)s_Header.Height),
            Depth = s_Volume ? checked((int)System.Math.Max(1u, s_Header.Depth)) : s_Slices,
            SliceCount = s_Slices,
            MipCount = checked((int)System.Math.Max(1u, s_Header.MipMapCount)),
        };

        var s_Texels = p_Dds.Length - s_Reader.Position;
        if (s_Texels != s_Image.DataSize())
            throw new InvalidDataException($"The DDS holds {s_Texels} bytes of texels; a {s_Image.Width}x{s_Image.Height} {s_Format} {s_Kind} " +
                                           $"of {s_Image.MipCount} mip levels and {s_Slices} layers needs {s_Image.DataSize()}.");

        s_Image.Data = p_Dds[(int)s_Reader.Position..];
        return s_Image;
    }

    private static TexturePixelFormat DdsFormat(DDSHeader p_Header)
    {
        var s_Format = p_Header.PixelFormat;
        if (!s_Format.Flags.HasFlag(DDSFormatFlags.FourCC))
            return DdsMaskFormat(s_Format);

        if (s_Format.FourCC == DDSUtils.MakeFourCC("DXT1"))
            return TexturePixelFormat.Dxt1;

        if (s_Format.FourCC == DDSUtils.MakeFourCC("DXT3"))
            return TexturePixelFormat.Dxt3;

        if (s_Format.FourCC == DDSUtils.MakeFourCC("DXT5"))
            return TexturePixelFormat.Dxt5;

        // D3DFMT_R16F.
        if (s_Format.FourCC == 111)
            return TexturePixelFormat.R16F;

        if (s_Format.FourCC != DDSUtils.MakeFourCC("DX10"))
            throw new InvalidDataException($"A DDS of FourCC 0x{s_Format.FourCC:X8}, which no texture format matches.");

        var s_DxgiFormat = p_Header.Dx10Header!.DxgiFormat;
        return s_DxgiFormat switch
        {
            DxgiFormat.BC1_UNorm or DxgiFormat.BC1_UNorm_SRgb => TexturePixelFormat.Dxt1,
            DxgiFormat.BC2_UNorm or DxgiFormat.BC2_UNorm_SRgb => TexturePixelFormat.Dxt3,
            DxgiFormat.BC3_UNorm or DxgiFormat.BC3_UNorm_SRgb => TexturePixelFormat.Dxt5,
            DxgiFormat.BC4_UNorm => TexturePixelFormat.Dxt5A,
            DxgiFormat.BC5_UNorm => TexturePixelFormat.Dxn,
            DxgiFormat.B5G6R5_UNorm => TexturePixelFormat.Rgb565,
            DxgiFormat.B5G5R5A1_UNorm => TexturePixelFormat.Argb1555,
            DxgiFormat.B4G4R4A4_UNorm => TexturePixelFormat.Argb4444,
            DxgiFormat.R8G8B8A8_UNorm or DxgiFormat.R8G8B8A8_UNorm_SRgb => TexturePixelFormat.Argb8888,
            DxgiFormat.R8_UNorm => TexturePixelFormat.L8,
            DxgiFormat.R16_UNorm => TexturePixelFormat.L16,
            DxgiFormat.R16G16B16A16_UNorm => TexturePixelFormat.Abgr16,
            DxgiFormat.R16G16B16A16_Float => TexturePixelFormat.Abgr16F,
            DxgiFormat.R32G32B32A32_Float => TexturePixelFormat.Abgr32F,
            DxgiFormat.R16_Float => TexturePixelFormat.R16F,
            DxgiFormat.D32_Float => TexturePixelFormat.R32F,
            DxgiFormat.R16G16_UNorm => TexturePixelFormat.Gr16,
            DxgiFormat.R16G16_Float => TexturePixelFormat.Gr16F,
            DxgiFormat.D24_UNorm_S8_UInt => TexturePixelFormat.D24S8,
            DxgiFormat.R32G32B32A32_UInt => TexturePixelFormat.Abgr32,
            DxgiFormat.R32G32_Float => TexturePixelFormat.Gr32F,
            DxgiFormat.R10G10B10A2_UNorm => TexturePixelFormat.A2R10G10B10,
            _ => throw new InvalidDataException($"A DDS of DXGI format {s_DxgiFormat}, which no texture format matches."),
        };
    }

    /// <summary>
    /// The format of an uncompressed DDS, which describes itself by its bit count and channel masks.
    /// 32-bit colour is ARGB8888 whichever way round the masks read: the texels are kept as they are.
    /// </summary>
    private static TexturePixelFormat DdsMaskFormat(DDSPixelFormat p_Format)
    {
        var s_Bits = p_Format.RGBBitCount;

        if (p_Format.Flags.HasFlag(DDSFormatFlags.Luminance) && s_Bits is 8 or 16)
            return s_Bits == 8 ? TexturePixelFormat.L8 : TexturePixelFormat.L16;

        if (p_Format.Flags.HasFlag(DDSFormatFlags.Rgb))
        {
            switch (s_Bits)
            {
                case 32:
                    return TexturePixelFormat.Argb8888;

                case 24:
                    return TexturePixelFormat.Rgb888;

                case 16:
                    if (p_Format.RBitMask == 0x7C00 && p_Format.Flags.HasFlag(DDSFormatFlags.AlphaPixels))
                        return TexturePixelFormat.Argb1555;

                    if (p_Format.RBitMask == 0x0F00)
                        return TexturePixelFormat.Argb4444;

                    return TexturePixelFormat.Rgb565;
            }
        }

        if (p_Format.Flags.HasFlag(DDSFormatFlags.Alpha) && s_Bits == 8)
            return TexturePixelFormat.L8;

        throw new InvalidDataException($"An uncompressed DDS of {s_Bits} bits, flags {p_Format.Flags}, masks R=0x{p_Format.RBitMask:X8} " +
                                       $"G=0x{p_Format.GBitMask:X8} B=0x{p_Format.BBitMask:X8} A=0x{p_Format.ABitMask:X8}, which no texture format matches.");
    }

    /// <summary>
    /// Replaces every level after the first with a full chain down to 1x1. Each texel averages the
    /// box of texels above it, and the boxes of an odd size take in its last row and column. Colour
    /// is averaged in linear light when the image is <see cref="TextureOptions.SrgbGamma"/>, alpha
    /// on its own, so transparent texels keep their colour.
    /// </summary>
    public static void GenerateMips(TextureImage p_Image)
    {
        if (p_Image.Kind != TextureKind.Texture2D || p_Image.Format != TexturePixelFormat.Argb8888 || p_Image.Layers != 1)
            throw new ArgumentException($"Mips are generated for one 2D {TexturePixelFormat.Argb8888} image, not a {p_Image.Format} {p_Image.Kind} of {p_Image.Layers} layers.", nameof(p_Image));

        var s_Srgb = p_Image.Options.HasFlag(TextureOptions.SrgbGamma);
        var s_Linear = Enumerable.Range(0, 256).Select(i => s_Srgb ? Linear(i / 255f) : i).ToArray();

        var s_Base = checked((int)p_Image.MipSize(0));
        p_Image.MipCount = 1 + BitOperations.Log2((uint)System.Math.Max(p_Image.Width, p_Image.Height));
        var s_Data = new byte[p_Image.DataSize()];
        Array.Copy(p_Image.Data, s_Data, s_Base);

        var s_Write = s_Base;
        var s_Start = 0;
        var s_Width = p_Image.Width;
        var s_Height = p_Image.Height;
        for (var i = 1; i < p_Image.MipCount; ++i)
        {
            var s_Next = s_Write;
            var s_W = TextureImage.Level(p_Image.Width, i);
            var s_H = TextureImage.Level(p_Image.Height, i);

            for (var y = 0; y < s_H; ++y)
            for (var x = 0; x < s_W; ++x)
            {
                var s_Sum = Vector4.Zero;
                var s_Count = 0;
                for (var v = y * s_Height / s_H; v < (y + 1) * s_Height / s_H; ++v)
                for (var u = x * s_Width / s_W; u < (x + 1) * s_Width / s_W; ++u)
                {
                    var j = s_Start + (v * s_Width + u) * 4;
                    s_Sum += new Vector4(s_Linear[s_Data[j]], s_Linear[s_Data[j + 1]], s_Linear[s_Data[j + 2]], s_Data[j + 3]);
                    ++s_Count;
                }

                var s_Color = s_Sum / s_Count;
                s_Data[s_Write++] = s_Srgb ? Srgb(s_Color.X) : Round(s_Color.X);
                s_Data[s_Write++] = s_Srgb ? Srgb(s_Color.Y) : Round(s_Color.Y);
                s_Data[s_Write++] = s_Srgb ? Srgb(s_Color.Z) : Round(s_Color.Z);
                s_Data[s_Write++] = Round(s_Color.W);
            }

            s_Start = s_Next;
            s_Width = s_W;
            s_Height = s_H;
        }

        p_Image.Data = s_Data;
    }

    private static float Linear(float p_Srgb) => p_Srgb <= 0.04045f
        ? p_Srgb / 12.92f
        : MathF.Pow((p_Srgb + 0.055f) / 1.055f, 2.4f);

    private static byte Srgb(float p_Linear) => Round(255 * (p_Linear <= 0.0031308f
        ? 12.92f * p_Linear
        : 1.055f * MathF.Pow(p_Linear, 1 / 2.4f) - 0.055f));

    private static byte Round(float p_Value) => (byte)MathF.Round(p_Value);
}
