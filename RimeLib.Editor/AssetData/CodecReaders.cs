using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Editor.Sessions;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Mesh.Sets;
using RimeLib.Texture.Images;

namespace RimeLib.Editor.AssetData;

/// <summary>
/// Reads MeshSets through the engine's <see cref="IMeshSetCodec"/> (engine bytes → <see cref="MeshSetModel"/>),
/// then decodes the geometry with <see cref="MeshGeometry"/>. Works for every engine with a mesh codec.
/// </summary>
public sealed class CodecMeshDataReader : IMeshDataReader
{
    public bool CanRead(GameSession p_Session, string p_Name) =>
        p_Session.GetEngineInterface<IMeshSetCodec>() is not null && MountedAssets.IsResource(p_Session, p_Name, ResourceType.MeshSet);

    public MeshData Read(GameSession p_Session, string p_Name, CancellationToken p_Cancel = default)
    {
        var s_Codec = p_Session.GetEngineInterface<IMeshSetCodec>() ?? throw new NotSupportedException($"{p_Session.Engine} has no mesh codec.");
        var s_Variant = MountedAssets.Resource(p_Session, p_Name).FirstVariant;
        if (!s_Variant.TryGetMeta(out var s_Meta))
            throw new InvalidDataException($"The MeshSet {p_Name} has no meta.");

        var s_Model = s_Codec.Decode(new MeshSetPayload(MountedAssets.ReadAll(s_Variant), s_Meta));

        // LODs without a chunk keep their data in the MeshSet, one after another in LOD order (assumed; verify with real data).
        var s_EmbeddedOffsets = new Dictionary<int, long>();
        var s_Offset = 0L;
        for (var i = 0; i < s_Model.Lods.Count; ++i)
        {
            if (s_Model.Lods[i].ChunkId != GUID.Empty)
                continue;
            s_EmbeddedOffsets[i] = s_Offset;
            s_Offset += s_Model.Lods[i].VertexDataSize + s_Model.Lods[i].IndexDataSize;
        }

        return MeshGeometry.Decode(p_Name, p_Session.Engine, s_Model, (p_Index, p_Lod) =>
        {
            if (p_Lod.ChunkId == GUID.Empty)
            {
                var s_Start = s_EmbeddedOffsets[p_Index];
                var s_Length = p_Lod.VertexDataSize + p_Lod.IndexDataSize;
                return s_Start + s_Length <= s_Model.EmbeddedData.Length ? s_Model.EmbeddedData.AsSpan((int)s_Start, (int)s_Length).ToArray() : null;
            }

            return MountedAssets.TryReadChunk(p_Session.Mounter, p_Lod.ChunkId);
        }, p_Cancel);
    }
}

/// <summary>
/// Reads textures through the engine's <see cref="ITextureCodec"/> (header and chunk → <see cref="TextureImage"/>),
/// then splits the texels into surfaces. Works for every engine with a texture codec.
/// </summary>
public sealed class CodecTextureDataReader : ITextureDataReader
{
    public bool CanRead(GameSession p_Session, string p_Name) =>
        p_Session.GetEngineInterface<ITextureCodec>() is not null && MountedAssets.IsResource(p_Session, p_Name, ResourceType.DxTexture);

    public TextureData Read(GameSession p_Session, string p_Name, CancellationToken p_Cancel = default)
    {
        var s_Codec = p_Session.GetEngineInterface<ITextureCodec>() ?? throw new NotSupportedException($"{p_Session.Engine} has no texture codec.");
        var s_Header = MountedAssets.ReadAll(MountedAssets.Resource(p_Session, p_Name).FirstVariant);

        // The header names the chunk; then read again with the chunk's texels.
        var s_Image = s_Codec.Decode(p_Name, s_Header, []);
        p_Cancel.ThrowIfCancellationRequested();

        var s_Warnings = new List<string>();
        var s_Chunk = MountedAssets.TryReadChunk(p_Session.Mounter, s_Image.ChunkId);
        if (s_Chunk is null)
            s_Warnings.Add($"Its chunk {s_Image.ChunkId} isn't mounted: no texels.");
        else
            s_Image = s_Codec.Decode(p_Name, s_Header, s_Chunk);

        return TextureSurfaces.ToData(p_Name, p_Session.Engine, s_Image, s_Warnings);
    }
}

/// <summary>Splits a <see cref="TextureImage"/>'s tightly packed texels into surfaces.</summary>
public static class TextureSurfaces
{
    public static TextureData ToData(string p_Name, EngineType p_Engine, TextureImage p_Image, List<string>? p_Warnings = null)
    {
        var s_Warnings = p_Warnings ?? new List<string>();
        var s_Layers = new List<IReadOnlyList<TextureSurface>>();
        var s_Data = p_Image.Data;

        if (s_Data.Length > 0)
        {
            if (s_Data.Length < p_Image.DataSize())
                s_Warnings.Add($"{s_Data.Length} bytes of texels for a layout of {p_Image.DataSize()}: the missing surfaces are left out.");

            var s_Offset = 0L;
            for (var l = 0; l < p_Image.Layers; ++l)
            {
                var s_Surfaces = new List<TextureSurface>();
                for (var m = 0; m < p_Image.MipCount; ++m)
                {
                    var s_Size = p_Image.MipSize(m);
                    if (s_Offset + s_Size <= s_Data.Length)
                    {
                        s_Surfaces.Add(new TextureSurface(m,
                            TextureImage.Level(p_Image.Width, m),
                            TextureImage.Level(p_Image.Height, m),
                            p_Image.Kind == TextureKind.Texture3D ? TextureImage.Level(p_Image.Depth, m) : 1,
                            s_Data.AsMemory((int)s_Offset, (int)s_Size)));
                    }

                    s_Offset += s_Size;
                }

                s_Layers.Add(s_Surfaces);
            }
        }

        return new TextureData
        {
            Name = p_Name,
            Engine = p_Engine,
            Kind = p_Image.Kind,
            Format = p_Image.Format,
            Width = p_Image.Width,
            Height = p_Image.Height,
            Depth = p_Image.Kind == TextureKind.Texture3D ? p_Image.Depth : 1,
            MipCount = p_Image.MipCount,
            MipBaseIndex = p_Image.MipBaseIndex,
            Group = p_Image.Group,
            Layers = s_Layers,
            Source = p_Image,
            Warnings = s_Warnings,
        };
    }
}

/// <summary>Reading mounted resources and chunks for the readers.</summary>
internal static class MountedAssets
{
    public static bool IsResource(GameSession p_Session, string p_Name, ResourceType p_Type) =>
        p_Session.Mounter.TryGetResource(p_Name, out var s_Resource) && s_Resource.FirstVariant.GetResourceType() == p_Type;

    public static IMountedObject<IResourceVariant> Resource(GameSession p_Session, string p_Name) =>
        p_Session.Mounter.TryGetResource(p_Name, out var s_Resource) ? s_Resource : throw new KeyNotFoundException($"The resource {p_Name} isn't mounted.");

    public static byte[] ReadAll(IReadableObject p_Object)
    {
        using var s_Reader = p_Object.GetReader();
        return s_Reader.ReadBytes((int)s_Reader.Length);
    }

    /// <summary>A whole chunk: the variant read from its start, where others hold a range of it. None when it isn't mounted.</summary>
    public static byte[]? TryReadChunk(IEngineMounter p_Mounter, GUID p_Id)
    {
        if (p_Id == GUID.Empty || !p_Mounter.TryGetChunk(p_Id, out var s_Chunk))
            return null;
        var s_Variant = s_Chunk.Variants.FirstOrDefault(p_V => p_V.GetLogicalOffset() == 0) ?? s_Chunk.FirstVariant;
        return ReadAll(s_Variant);
    }
}
