using System;
using System.IO;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Texture.Frostbite2_0.Frostbite;
using RimeLib.Texture.Images;

namespace RimeLib.Texture.Frostbite2_0;

public class TextureConverter : TextureConverterBase
{
    public override EngineType[] GetSupportedEngines()
    {
        return new[] { EngineType.Frostbite2_0 };
    }

    public override GUID GetTextureChunkId(IResourceObject p_Resource) => Read(p_Resource).StreamingChunkId;

    protected override TextureHeader ReadHeader(IResourceObject p_Resource)
    {
        var s_Header = Read(p_Resource);

        if (!TextureCodec.s_ToImage.TryGetValue(s_Header.Format, out var s_Format))
            throw new InvalidDataException($"A texture of format {s_Header.Format}, which has no {nameof(TexturePixelFormat)}.");

        var s_Image = new TextureImage
        {
            Kind = (TextureKind)s_Header.Type,
            Format = s_Format,
            Options = (TextureOptions)s_Header.Flags,
            Width = s_Header.Width,
            Height = s_Header.Height,
            Depth = s_Header.Depth,
            SliceCount = s_Header.SliceCount,
            MipCount = s_Header.MipmapCount,
            MipBaseIndex = s_Header.MipmapBaseIndex,
            Group = s_Header.TextureGroup,
            ChunkId = s_Header.StreamingChunkId,
        };

        // The PS3 export keeps its chunk as it is stored.
        var s_RowAlignment = p_Resource.GetResourceType() == ResourceType.DxTexture ? TextureCodec.c_RowAlignment : 1;

        return new TextureHeader(s_Image, s_Header.Format.ToString(), s_RowAlignment);
    }

    private static ITexture Read(IResourceObject p_Resource)
    {
        using var s_ResourceReader = p_Resource.GetReader();

        return p_Resource.GetResourceType() switch
        {
            ResourceType.DxTexture => new DxTexture(s_ResourceReader),
            ResourceType.Ps3Texture => new Ps3Texture(s_ResourceReader),
            _ => throw new ArgumentException("This converter only supports DxTexture and Ps3Texture resources.", nameof(p_Resource)),
        };
    }
}
