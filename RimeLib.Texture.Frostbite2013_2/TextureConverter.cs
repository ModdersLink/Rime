using System;
using System.Reflection;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Texture.Frostbite2013_2.Frostbite;
using RimeLib.Texture.Images;

namespace RimeLib.Texture.Frostbite2013_2;

public class TextureConverter : TextureConverterBase, IGameInterface
{
    private readonly TextureCodec m_Codec = new();

    public void UseGame(Assembly p_Types) => m_Codec.UseGame(p_Types);

    public Assembly UsedTypes => m_Codec.UsedTypes;

    public override EngineType[] GetSupportedEngines()
    {
        return new[] { EngineType.Frostbite2013_2, EngineType.Frostbite2014_1 };
    }

    public override GUID GetTextureChunkId(IResourceObject p_Resource) => Read(p_Resource).StreamingChunkId;

    protected override TextureHeader ReadHeader(IResourceObject p_Resource)
    {
        var s_Header = Read(p_Resource);

        var s_Image = new TextureImage
        {
            Kind = (TextureKind)s_Header.Type,
            Format = m_Codec.GameFormats.ToImage(s_Header.Format),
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

        return new TextureHeader(s_Image, m_Codec.GameFormats.Name(s_Header.Format), 1);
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
