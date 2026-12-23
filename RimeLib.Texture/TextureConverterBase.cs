using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Extensions;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Texture.DDS;
using RimeLib.Texture.Images;
using SharpDX;
using SharpDX.Direct3D;
using SharpDX.Direct3D11;
using SharpDX.DXGI;
using Device = SharpDX.Direct3D11.Device;

namespace RimeLib.Texture;

/// <summary>
/// An <see cref="ITextureConverter"/> for the Frostbite texture headers. An engine reads its header
/// into a <see cref="TextureImage"/> without its data; the export works on that. The header is read
/// as it is, without the checks of <see cref="TextureHeaderCodec"/>, so PS3 textures and resources
/// without a name convert too.
/// </summary>
public abstract class TextureConverterBase : ITextureConverter
{
    /// <param name="FormatName">The engine's own name for the texture's format.</param>
    /// <param name="RowAlignment">What the chunk pads each row of texels to.</param>
    protected sealed record TextureHeader(TextureImage Image, string FormatName, int RowAlignment);

    private static readonly Dictionary<TexturePixelFormat, DDSPixelFormat> s_DDSFormatMap = new()
    {
        { TexturePixelFormat.Dxt1, new DDSPixelFormat("DXT1") },
        { TexturePixelFormat.Dxt3, new DDSPixelFormat("DXT3") },
        { TexturePixelFormat.Dxt5, new DDSPixelFormat("DXT5") },
        { TexturePixelFormat.Dxt5A, new DDSPixelFormat("DX10") },
        { TexturePixelFormat.Dxn, new DDSPixelFormat("DX10") },
        { TexturePixelFormat.NormalDxn, new DDSPixelFormat("DX10") },
        { TexturePixelFormat.NormalDxt1, new DDSPixelFormat("DXT1") },
        { TexturePixelFormat.NormalDxt5, new DDSPixelFormat("DXT5") },
        { TexturePixelFormat.NormalDxt5Rga, new DDSPixelFormat("DX10") },

        { TexturePixelFormat.Rgb565, new DDSPixelFormat(DDSFormatFlags.Rgb, 16, 0x0000f800, 0x000007e0, 0x0000001f) },
        { TexturePixelFormat.Rgb888, new DDSPixelFormat(DDSFormatFlags.Rgb, 24, 0x00ff0000, 0x0000ff00, 0x000000ff) },
        { TexturePixelFormat.Argb1555, new DDSPixelFormat(DDSFormatFlags.Rgba, 16, 0x00007c00, 0x000003e0, 0x0000001f, 0x00008000) },
        { TexturePixelFormat.Argb4444, new DDSPixelFormat(DDSFormatFlags.Rgba, 16, 0xF000, 0x0F00, 0x00F0, 0x000F) },
        { TexturePixelFormat.Argb8888, new DDSPixelFormat(DDSFormatFlags.Rgba, 32, 0xFF0000, 0xFF00, 0xFF, 0xFF000000) },

        // Luminance gets the same mask in every channel, which only makes the file easier to view.
        { TexturePixelFormat.L8, new DDSPixelFormat(DDSFormatFlags.Luminance, 8, 0xFF, 0xFF, 0xFF) },
        { TexturePixelFormat.L16, new DDSPixelFormat(DDSFormatFlags.Luminance, 16, 0xFFFF, 0xFFFF, 0xFFFF) },

        { TexturePixelFormat.R16F, new DDSPixelFormat("DX10") },
        { TexturePixelFormat.Abgr16F, new DDSPixelFormat("DX10") },
    };

    public abstract EngineType[] GetSupportedEngines();

    public abstract GUID GetTextureChunkId(IResourceObject p_Resource);

    /// <summary>Reads a DxTexture or Ps3Texture resource's header. The image's data is left empty.</summary>
    protected abstract TextureHeader ReadHeader(IResourceObject p_Resource);

    public void ConvertToDDS(IResourceObject p_Resource, IEngineMounter p_Mounter, RimeWriter p_OutputWriter)
    {
        var (s_Image, _, s_RowAlignment) = ReadHeader(p_Resource);
        using var s_ChunkReader = GetFullVariant(s_Image.ChunkId, p_Mounter).GetReader();

        GenerateDDSHeader(s_Image).Serialize(p_OutputWriter);

        if (s_Image.DataSize(s_RowAlignment) == s_Image.DataSize())
        {
            s_ChunkReader.CopyTo(p_OutputWriter);
            return;
        }

        p_OutputWriter.Write(s_Image.RealignRows(s_ChunkReader.ToArray(), s_RowAlignment, 1));
    }

    public ShaderResourceView CreateTextureResourceView(IResourceObject p_Resource, IEngineMounter p_Mounter, Device p_D3DDevice)
    {
        if (p_Resource.GetResourceType() != ResourceType.DxTexture)
            throw new ArgumentException("This converter only supports DxTexture resources.", nameof(p_Resource));

        var (s_Image, _, s_RowAlignment) = ReadHeader(p_Resource);

        byte[] s_TextureData;
        using (var s_ChunkReader = GetFullVariant(s_Image.ChunkId, p_Mounter).GetReader())
            s_TextureData = s_ChunkReader.ToArray();

        using var s_DataStream = DataStream.Create(s_TextureData, true, true);
        var s_Format = DXGIFormatFromTexture(s_Image, true);

        if (s_Image.Kind == TextureKind.Texture1D)
        {
            var s_Desc = new Texture1DDescription()
            {
                ArraySize = 1,
                BindFlags = BindFlags.ShaderResource,
                Format = s_Format,
                MipLevels = s_Image.MipCount,
                Width = s_Image.Width,
                Usage = ResourceUsage.Default,
            };

            using var s_Texture = new Texture1D(p_D3DDevice, s_Desc, GetInitData(s_Image, 1, s_RowAlignment, s_DataStream));

            return new ShaderResourceView(
                p_D3DDevice,
                s_Texture,
                new ShaderResourceViewDescription()
                {
                    Format = s_Format,
                    Dimension = ShaderResourceViewDimension.Texture1D,
                    Texture1D = new ShaderResourceViewDescription.Texture1DResource()
                    {
                        MipLevels = s_Image.MipCount,
                    }
                }
            );
        }

        if (s_Image.Kind == TextureKind.Texture2D)
        {
            var s_Desc = new Texture2DDescription()
            {
                Width = s_Image.Width,
                Height = s_Image.Height,
                MipLevels = s_Image.MipCount,
                ArraySize = s_Image.Depth,
                BindFlags = BindFlags.ShaderResource,
                Format = s_Format,
                Usage = ResourceUsage.Default,
                SampleDescription = new SampleDescription(1, 0)
            };

            using var s_Texture = new Texture2D(p_D3DDevice, s_Desc, GetInitData(s_Image, s_Image.Depth, s_RowAlignment, s_DataStream));

            return new ShaderResourceView(
                p_D3DDevice,
                s_Texture,
                new ShaderResourceViewDescription()
                {
                    Format = s_Format,
                    Dimension = ShaderResourceViewDimension.Texture2D,
                    Texture2D = new ShaderResourceViewDescription.Texture2DResource()
                    {
                        MipLevels = s_Image.MipCount,
                    }
                }
            );
        }

        if (s_Image.Kind == TextureKind.Texture3D)
        {
            var s_Desc = new Texture3DDescription()
            {
                Depth = s_Image.Depth,
                BindFlags = BindFlags.ShaderResource,
                Format = s_Format,
                MipLevels = s_Image.MipCount,
                Width = s_Image.Width,
                Height = s_Image.Height,
                Usage = ResourceUsage.Default,
            };

            using var s_Texture = new Texture3D(p_D3DDevice, s_Desc, GetInitData(s_Image, 1, s_RowAlignment, s_DataStream));

            return new ShaderResourceView(
                p_D3DDevice,
                s_Texture,
                new ShaderResourceViewDescription()
                {
                    Format = s_Format,
                    Dimension = ShaderResourceViewDimension.Texture3D,
                    Texture3D = new ShaderResourceViewDescription.Texture3DResource()
                    {
                        MipLevels = s_Image.MipCount,
                    }
                }
            );
        }

        throw new Exception($"Unsupported texture type {s_Image.Kind}.");
    }

    public RawTextureData? GetRawTextureData(IResourceObject p_Resource, IEngineMounter p_Mounter)
    {
        if (p_Resource.GetResourceType() != ResourceType.DxTexture)
            throw new ArgumentException("This converter only supports DxTexture resources.", nameof(p_Resource));

        var (s_Image, s_FormatName, s_RowAlignment) = ReadHeader(p_Resource);

        if (!p_Mounter.TryGetChunk(s_Image.ChunkId, out var s_Chunk))
            return null;

        var s_RawData = s_Image.RealignRows(s_Chunk.Whole().ReadAll(), s_RowAlignment, 1);

        var s_Width = s_Image.Width;
        var s_Height = s_Image.Height;

        byte[]? s_Pixels = s_Image.Format switch
        {
            TexturePixelFormat.Dxt1 or TexturePixelFormat.NormalDxt1 => DXTDecoder.DecodeDXT1Texture(s_Width, s_Height, s_RawData, false),
            TexturePixelFormat.Dxt3 => DXTDecoder.DecodeDXT23Texture(s_Width, s_Height, s_RawData, false),
            TexturePixelFormat.Dxt5 => DXTDecoder.DecodeDXT45Texture(s_Width, s_Height, s_RawData, false),
            TexturePixelFormat.Dxt5A => DXTDecoder.DecodeBC4(s_Width, s_Height, s_RawData),
            TexturePixelFormat.NormalDxn => DXTDecoder.DecodeBC5Texture(s_Width, s_Height, s_RawData, false),
            TexturePixelFormat.Argb8888 => DXTDecoder.DecodeARGB8888(s_Width, s_Height, s_RawData),
            TexturePixelFormat.L8 => DXTDecoder.DecodeL8(s_Width, s_Height, s_RawData),
            _ => null
        };

        if (s_Pixels == null)
            return null;

        return new RawTextureData
        {
            Width = s_Width,
            Height = s_Height,
            Pixels = s_Pixels,
            FormatName = s_FormatName
        };
    }

    private static IChunkVariant GetFullVariant(GUID p_ChunkId, IEngineMounter p_Mounter) =>
        p_Mounter.TryGetChunk(p_ChunkId, out var s_Chunk)
            ? s_Chunk.Whole()
            : throw new Exception($"Could not find chunk '{p_ChunkId}' bound to this texture resource.");

    /// <summary>
    /// One box per mip level of each of <paramref name="p_ArraySize"/> slices, read from data whose rows
    /// are padded to <paramref name="p_RowAlignment"/>.
    /// </summary>
    private static DataBox[] GetInitData(TextureImage p_Image, int p_ArraySize, int p_RowAlignment, DataStream p_Data)
    {
        var s_Boxes = new List<DataBox>();
        var s_Offset = 0L;

        for (var i = 0; i < p_ArraySize; ++i)
        {
            for (var j = 0; j < p_Image.MipCount; ++j)
            {
                var s_Width = TextureImage.Level(p_Image.Width, j);
                var s_Height = TextureImage.Level(p_Image.Height, j);
                var s_MipSize = p_Image.MipSize(j, p_RowAlignment);

                if (s_Offset + s_MipSize > p_Data.Length)
                    throw new Exception("Texture data was out of bounds.");

                s_Boxes.Add(new DataBox(
                    p_Data.DataPointer + (nint)s_Offset,
                    (int)p_Image.Format.RowSize(s_Width, p_RowAlignment),
                    (int)p_Image.Format.SurfaceSize(s_Width, s_Height, p_RowAlignment)
                ));

                s_Offset += s_MipSize;
            }
        }

        return s_Boxes.ToArray();
    }

    private static bool IsCompressed(TextureImage p_Image) => p_Image.Format.BlockSize() != 0;

    private static DDSCaps CapsFromTexture(TextureImage p_Image)
    {
        // Every texture kind is a complex surface.
        var s_Caps = DDSCaps.Texture | DDSCaps.Complex;

        if (p_Image.MipCount > 1)
            s_Caps |= DDSCaps.Mipmap;

        return s_Caps;
    }

    private static DDSCaps2 Caps2FromTexture(TextureImage p_Image) => p_Image.Kind switch
    {
        TextureKind.Texture3D => DDSCaps2.Volume,
        TextureKind.Cube or TextureKind.CubeArray => DDSCaps2.AllFaces,
        _ => 0,
    };

    private static DDSResoruceDimension ResourceDimensionFromTexture(TextureImage p_Image) => p_Image.Kind switch
    {
        TextureKind.Texture1D or TextureKind.Texture1DArray => DDSResoruceDimension.Texture1D,
        TextureKind.Texture3D => DDSResoruceDimension.Texture3D,
        _ => DDSResoruceDimension.Texture2D,
    };

    private static bool IsCube(TextureImage p_Image) => p_Image.Kind is TextureKind.Cube or TextureKind.CubeArray;

    private static DDSFlags DDSFlagsFromTexture(TextureImage p_Image)
    {
        var s_Flags = DDSFlags.Caps | DDSFlags.Height | DDSFlags.Width | DDSFlags.PixelFormat;

        s_Flags |= IsCompressed(p_Image) ? DDSFlags.LinearSize : DDSFlags.Pitch;

        if (p_Image.MipCount > 1)
            s_Flags |= DDSFlags.MipmapCount;

        if (p_Image.Depth > 1)
            s_Flags |= DDSFlags.Depth;

        if (p_Image.Options.HasFlag(TextureOptions.SrgbGamma))
            s_Flags |= DDSFlags.Srgb;

        return s_Flags;
    }

    private static Format DXGIFormatFromTexture(TextureImage p_Image, bool p_IgnoreSrgb = false)
    {
        var s_IsSrgb = !p_IgnoreSrgb && p_Image.Options.HasFlag(TextureOptions.SrgbGamma);

        return p_Image.Format switch
        {
            TexturePixelFormat.Dxt1 or TexturePixelFormat.NormalDxt1 => s_IsSrgb ? Format.BC1_UNorm_SRgb : Format.BC1_UNorm,
            TexturePixelFormat.Dxt3 => s_IsSrgb ? Format.BC2_UNorm_SRgb : Format.BC2_UNorm,
            TexturePixelFormat.Dxt5 or TexturePixelFormat.NormalDxt5 or TexturePixelFormat.NormalDxt5Rga => s_IsSrgb
                ? Format.BC3_UNorm_SRgb
                : Format.BC3_UNorm,
            TexturePixelFormat.Dxt5A => Format.BC4_UNorm,
            TexturePixelFormat.Dxn or TexturePixelFormat.NormalDxn => Format.BC5_UNorm,
            TexturePixelFormat.Rgb565 => Format.B5G6R5_UNorm,
            TexturePixelFormat.Argb1555 => Format.B5G5R5A1_UNorm,
            TexturePixelFormat.Argb4444 => Format.B4G4R4A4_UNorm,
            TexturePixelFormat.Argb8888 => s_IsSrgb ? Format.R8G8B8A8_UNorm_SRgb : Format.R8G8B8A8_UNorm,
            TexturePixelFormat.L8 => Format.R8_UNorm,
            TexturePixelFormat.L16 or TexturePixelFormat.D16 => Format.R16_UNorm,
            TexturePixelFormat.Abgr16 => Format.R16G16B16A16_UNorm,
            TexturePixelFormat.Abgr16F => Format.R16G16B16A16_Float,
            TexturePixelFormat.Abgr32F => Format.R32G32B32A32_Float,
            TexturePixelFormat.R16F => Format.R16_Float,
            TexturePixelFormat.R32F => Format.D32_Float,
            TexturePixelFormat.Gr16 => Format.R16G16_UNorm,
            TexturePixelFormat.Gr16F => Format.R16G16_Float,
            TexturePixelFormat.D24S8 => Format.D24_UNorm_S8_UInt,
            TexturePixelFormat.D32F => Format.D32_Float,
            TexturePixelFormat.Abgr32 => Format.R32G32B32A32_UInt,
            TexturePixelFormat.Gr32F => Format.R32G32_Float,
            TexturePixelFormat.A2R10G10B10 => Format.R10G10B10A2_UNorm,
            _ => Format.Unknown
        };
    }

    private static DDSHeader GenerateDDSHeader(TextureImage p_Image)
    {
        var s_DXGIFormat = DXGIFormatFromTexture(p_Image);

        if (!s_DDSFormatMap.TryGetValue(p_Image.Format, out var s_PixelFormat))
            s_PixelFormat = new DDSPixelFormat();

        DDSDX10Header? s_Dx10Header = null;

        if (s_PixelFormat.FourCC == DDSUtils.MakeFourCC("DX10"))
        {
            s_Dx10Header = new DDSDX10Header
            {
                DxgiFormat = s_DXGIFormat,
                ResourceDimension = ResourceDimensionFromTexture(p_Image),
                MiscFlag = IsCube(p_Image) ? DDSMiscFlag1.TextureCube : 0,
                ArraySize = IsCube(p_Image) ? 6u : 0u,
                MiscFlags2 = 0,
            };
        }

        DDSUtils.ComputePitch(
            s_DXGIFormat,
            p_Image.Width,
            p_Image.Height,
            out var s_RowPitch,
            out var s_SlicePitch,
            DDSUtils.CPFLAGS.NONE
        );

        return new DDSHeader
        {
            Magic = DDSHeader.c_DDSMagic,
            // https://docs.microsoft.com/en-us/windows/win32/direct3ddds/dds-header
            Flags = DDSFlagsFromTexture(p_Image),
            Height = (uint)p_Image.Height,
            Width = (uint)p_Image.Width,
            PitchOrLinearSize = (uint)(IsCompressed(p_Image) ? s_SlicePitch : s_RowPitch), // TODO: Verify
            Depth = (uint)p_Image.Depth,
            MipMapCount = (uint)p_Image.MipCount,
            Reserved = new uint[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, DDSUtils.MakeFourCC("RIME") },
            PixelFormat = s_PixelFormat,
            Caps = CapsFromTexture(p_Image),
            Caps2 = Caps2FromTexture(p_Image),
            Caps3 = 0,
            Caps4 = 0,
            Reserved2 = 0,
            Dx10Header = s_Dx10Header,
        };
    }
}
