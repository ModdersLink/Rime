using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Texture.Frostbite2_0.Frostbite;
using RimeLib.Texture.Images;

namespace RimeLib.Texture.Frostbite2_0;

/// <summary>
/// Frostbite 2's texture header (version 10), whose chunk pads each row of texels to 4 bytes. The
/// engine creates ARGB8888 textures as R8G8B8A8, so their texels are in the byte order R, G, B, A.
/// </summary>
public class TextureCodec : TextureHeaderCodec
{
    internal static readonly Dictionary<TextureFormat, TexturePixelFormat> s_ToImage = new()
    {
        [TextureFormat.TextureFormat_DXT1] = TexturePixelFormat.Dxt1,
        [TextureFormat.TextureFormat_DXT3] = TexturePixelFormat.Dxt3,
        [TextureFormat.TextureFormat_DXT5] = TexturePixelFormat.Dxt5,
        [TextureFormat.TextureFormat_DXT5A] = TexturePixelFormat.Dxt5A,
        [TextureFormat.TextureFormat_DXN] = TexturePixelFormat.Dxn,
        [TextureFormat.TextureFormat_RGB565] = TexturePixelFormat.Rgb565,
        [TextureFormat.TextureFormat_RGB888] = TexturePixelFormat.Rgb888,
        [TextureFormat.TextureFormat_ARGB1555] = TexturePixelFormat.Argb1555,
        [TextureFormat.TextureFormat_ARGB4444] = TexturePixelFormat.Argb4444,
        [TextureFormat.TextureFormat_ARGB8888] = TexturePixelFormat.Argb8888,
        [TextureFormat.TextureFormat_L8] = TexturePixelFormat.L8,
        [TextureFormat.TextureFormat_L16] = TexturePixelFormat.L16,
        [TextureFormat.TextureFormat_ABGR16] = TexturePixelFormat.Abgr16,
        [TextureFormat.TextureFormat_ABGR16F] = TexturePixelFormat.Abgr16F,
        [TextureFormat.TextureFormat_ABGR32F] = TexturePixelFormat.Abgr32F,
        [TextureFormat.TextureFormat_R16F] = TexturePixelFormat.R16F,
        [TextureFormat.TextureFormat_R32F] = TexturePixelFormat.R32F,
        [TextureFormat.TextureFormat_NormalDXN] = TexturePixelFormat.NormalDxn,
        [TextureFormat.TextureFormat_NormalDXT1] = TexturePixelFormat.NormalDxt1,
        [TextureFormat.TextureFormat_NormalDXT5] = TexturePixelFormat.NormalDxt5,
        [TextureFormat.TextureFormat_NormalDXT5RGA] = TexturePixelFormat.NormalDxt5Rga,
        [TextureFormat.TextureFormat_RG8] = TexturePixelFormat.Rg8,
        [TextureFormat.TextureFormat_GR16] = TexturePixelFormat.Gr16,
        [TextureFormat.TextureFormat_GR16F] = TexturePixelFormat.Gr16F,
        [TextureFormat.TextureFormat_D16] = TexturePixelFormat.D16,
        [TextureFormat.TextureFormat_D24S8] = TexturePixelFormat.D24S8,
        [TextureFormat.TextureFormat_D24FS8] = TexturePixelFormat.D24FS8,
        [TextureFormat.TextureFormat_D32F] = TexturePixelFormat.D32F,
        [TextureFormat.TextureFormat_ABGR32] = TexturePixelFormat.Abgr32,
        [TextureFormat.TextureFormat_GR32F] = TexturePixelFormat.Gr32F,
        [TextureFormat.TextureFormat_A2R10G10B10] = TexturePixelFormat.A2R10G10B10,
    };

    private static readonly Dictionary<TexturePixelFormat, TextureFormat> s_ToEngine = s_ToImage.ToDictionary(p_E => p_E.Value, p_E => p_E.Key);

    private const int c_HeaderSize = 128;

    /// <summary>Every texture of the game's bundles ships with empty meta.</summary>
    protected override byte[]? Meta => new byte[16];

    public override EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public override IReadOnlyCollection<TexturePixelFormat> Formats => s_ToEngine.Keys;

    protected override int MipSlots => 15;

    internal const int c_RowAlignment = 4;

    protected override int RowAlignment => c_RowAlignment;

    protected override Fields ReadHeader(byte[] p_Header)
    {
        if (p_Header.Length != c_HeaderSize)
            throw new InvalidDataException($"A texture header is {c_HeaderSize} bytes, not {p_Header.Length}.");

        var s_Header = new DxTexture();
        s_Header.Deserialize(p_Header);
        if (s_Header.Unused0 != 0)
            throw new InvalidDataException($"A texture header with {s_Header.Unused0} in its unused field.");

        return new Fields(
            (TextureKind)s_Header.Type, Format(s_Header.Format), (uint)s_Header.Flags,
            s_Header.Width, s_Header.Height, s_Header.Depth, s_Header.SliceCount, s_Header.MipmapCount, s_Header.MipmapBaseIndex,
            s_Header.StreamingChunkId, s_Header.MipmapSizes, s_Header.MipmapChainSize, s_Header.ResourceNameHash, s_Header.TextureGroup);
    }

    private static TexturePixelFormat Format(TextureFormat p_Format) => s_ToImage.TryGetValue(p_Format, out var s_Format)
        ? s_Format
        : throw new InvalidDataException($"A texture header of format {p_Format}, which has no {nameof(TexturePixelFormat)}.");

    protected override byte[] WriteHeader(Fields p_Fields, byte[]? p_Template)
    {
        var s_Header = new DxTexture
        {
            Type = (TextureType)p_Fields.Kind,
            Format = s_ToEngine[p_Fields.Format],
            Flags = (TextureFlags)checked((ushort)p_Fields.Flags),
            Width = checked((short)p_Fields.Width),
            Height = checked((short)p_Fields.Height),
            Depth = checked((short)p_Fields.Depth),
            SliceCount = checked((short)p_Fields.SliceCount),
            MipmapCount = checked((byte)p_Fields.MipCount),
            MipmapBaseIndex = checked((byte)p_Fields.MipBaseIndex),
            StreamingChunkId = p_Fields.ChunkId,
            MipmapSizes = p_Fields.MipSizes,
            MipmapChainSize = p_Fields.ChainSize,
            ResourceNameHash = p_Fields.NameHash,
            TextureGroup = p_Fields.Group,
        };

        s_Header.Serialize(out var s_Data);
        return s_Data!;
    }
}
