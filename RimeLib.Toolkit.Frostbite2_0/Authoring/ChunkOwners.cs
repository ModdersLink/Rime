using Rime.Serialization.Types;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2_0;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Mesh.Frostbite2_0.Frostbite;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Texture.Frostbite2_0.Frostbite;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

internal sealed class ChunkOwners
{
    private const string c_Texture = "TextureAsset";

    private readonly HashSet<uint> m_TextureNames = new();
    private readonly HashSet<uint> m_OtherNames = new();
    private readonly Dictionary<GUID, HashSet<uint>> m_Meta = new();

    // Null for a chunk that the server reads or that assets of several types name.
    private readonly Dictionary<GUID, string?> m_Owners = new();

    public void AddMeta(GUID p_Id, uint p_Hash)
    {
        if (p_Hash == 0)
            return;

        if (!m_Meta.TryGetValue(p_Id, out var s_Hashes))
            m_Meta.Add(p_Id, s_Hashes = new());

        s_Hashes.Add(p_Hash);
    }

    public void AddResourceName(string p_Name, ResourceType p_Type)
    {
        var s_Names = p_Type == ResourceType.DxTexture ? m_TextureNames : m_OtherNames;
        s_Names.Add(RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name));
    }

    private void AddOwner(GUID p_Id, string? p_Type)
    {
        if (p_Id != GUID.Empty && !m_Owners.TryAdd(p_Id, p_Type) && m_Owners[p_Id] != p_Type)
            m_Owners[p_Id] = null;
    }

    /// <summary>The type of the asset that a chunk belongs to, or null if the server copy keeps the chunk.</summary>
    public string? OmittedType(GUID p_Id)
    {
        // A resource names its streaming chunk directly. Name hashes also match unrelated assets.
        if (m_Owners.TryGetValue(p_Id, out var s_Type))
            return s_Type;

        if (!m_Meta.TryGetValue(p_Id, out var s_Hashes) || m_OtherNames.Overlaps(s_Hashes))
            return null;

        return m_TextureNames.Overlaps(s_Hashes) ? c_Texture : null;
    }

    public static bool HasChunks(ResourceType p_Type) =>
        p_Type is ResourceType.DxTexture or ResourceType.MeshSet or ResourceType.TerrainStreamingTree;

    public void ReadResource(ResourceType p_Type, byte[] p_Data)
    {
        if (p_Type == ResourceType.TerrainStreamingTree)
        {
            var s_Tree = new ResourcePayloadReader().Read(p_Type, p_Data);
            if (s_Tree.Error != null)
                throw new InvalidDataException(s_Tree.Error);

            foreach (var s_Id in s_Tree.ChunkIds)
                AddOwner(s_Id, null);

            return;
        }

        using var s_Reader = new RimeReader(new MemoryStream(p_Data));
        if (p_Type == ResourceType.DxTexture)
        {
            var s_Texture = new DxTexture(s_Reader);
            AddOwner(s_Texture.StreamingChunkId, c_Texture);
            m_TextureNames.Add(s_Texture.ResourceNameHash);
            return;
        }

        var s_Set = new MeshSetLayout(s_Reader);
        foreach (var s_Lod in s_Set.Lods.Take((int)s_Set.LodCount))
            AddOwner(s_Lod.Object!.DataChunkId, nameof(ResourceType.MeshSet));
    }

    public void ReadPartition(string p_Name, byte[] p_Data)
    {
        var s_Variant = new MemoryPartition(p_Data);
        var s_Type = EbxFile.ReadPrimaryTypeName(s_Variant);
        if (s_Type is "TextureAsset" or "TextureArrayAsset")
        {
            m_TextureNames.Add(RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name));
            return;
        }

        if (s_Type is not ("SoundWaveAsset" or "ImpulseResponseAsset" or "MovieTextureAsset" or "UITextDatabase"))
            return;

        using var s_Reader = new EbxReader(GameTypes.Default(EngineType.Frostbite2_0));
        var s_Partition = s_Reader.ParsePartition(p_Name, s_Variant);
        foreach (var s_Instance in s_Partition.Instances)
        {
            switch (s_Instance)
            {
                case ISoundDataAsset s_Sound:
                    m_OtherNames.Add(s_Sound.NameHash);
                    foreach (var s_Chunk in s_Sound.Chunks)
                        AddOwner(s_Chunk.ChunkId, s_Type);
                    break;
                case IMovieTextureAsset s_Movie:
                    AddOwner(s_Movie.ChunkGuid, s_Type);
                    AddOwner(s_Movie.SubtitleChunkGuid, s_Type);
                    break;
                case IUITextDatabase s_Text:
                    AddOwner(s_Text.BinaryChunk, null);
                    AddOwner(s_Text.HistogramChunk, null);
                    break;
            }
        }
    }
}
