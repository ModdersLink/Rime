using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using RimeLib.Frostbite;
using RimeLib.Serialization;
using RimeLib.Texture.Frostbite2013_2.Frostbite;
using RimeLib.Texture.Images;

namespace RimeLib.Texture.Frostbite2013_2;

/// <summary>
/// Frostbite 2013.2's texture header as a <see cref="TextureImage"/>. Its two mip offsets are where
/// the second and third mip levels start in the compressed chunk, so they come from the template:
/// only whoever compresses the chunk knows them. Need for Speed Rivals has Frostbite 2's header instead, without them.
/// </summary>
public class TextureCodec : TextureHeaderCodec, IGameInterface
{
    private IContainerTypeResolver? m_Types;

    private IContainerTypeResolver Types => m_Types ?? GameTypes.Default(EngineType.Frostbite2013_2);

    internal GameTextureFormats GameFormats => GameTextureFormats.Of(Types);

    public void UseGame(Assembly p_Types) => m_Types = GameTypes.In(p_Types);

    public Assembly UsedTypes => Types.GetType("DataContainer").Assembly;

    public override EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2, EngineType.Frostbite2014_1];

    public override IReadOnlyCollection<TexturePixelFormat> Formats => GameFormats.All;

    protected override int MipSlots => 15;

    private static DxTexture Read(byte[] p_Header)
    {
        if (p_Header.Length is not (DxTexture.Size or DxTexture.HardlineSize))
            throw new InvalidDataException($"A texture header is {DxTexture.Size} bytes or Hardline's {DxTexture.HardlineSize}, not {p_Header.Length}.");

        var s_Header = new DxTexture();
        s_Header.Deserialize(p_Header);
        return s_Header;
    }

    protected override Fields ReadHeader(byte[] p_Header)
    {
        var s_Header = Read(p_Header);
        return new Fields(
            (TextureKind)s_Header.Type, GameFormats.ToImage(s_Header.Format), (uint)s_Header.Flags,
            s_Header.Width, s_Header.Height, s_Header.Depth, s_Header.SliceCount, s_Header.MipmapCount, s_Header.MipmapBaseIndex,
            s_Header.StreamingChunkId, s_Header.MipmapSizes, s_Header.MipmapChainSize, s_Header.ResourceNameHash, s_Header.TextureGroup);
    }

    protected override byte[] WriteHeader(Fields p_Fields, byte[]? p_Template)
    {
        var s_Template = p_Template != null ? Read(p_Template) : null;
        var s_Header = new DxTexture
        {
            IsOld = s_Template?.IsOld ?? UsedTypes.GetName().Name!.EndsWith(".Jupiter", StringComparison.Ordinal),
            MipOffsets = s_Template?.MipOffsets ?? new uint[2],
            SkipMipLevelOverrides = s_Template?.SkipMipLevelOverrides,
            Type = (TextureType)p_Fields.Kind,
            Format = GameFormats.ToGame(p_Fields.Format),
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
