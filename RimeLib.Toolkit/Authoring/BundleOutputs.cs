using RimeLib.Content.Building;

namespace RimeLib.Toolkit.Authoring;

/// <summary>Adds the outputs of an asset's build steps to bundles and superbundles.</summary>
public static class BundleOutputs
{
    public static BundleBuilder WithPartition(this BundleBuilder p_Bundle, PartitionData p_Partition) =>
        p_Bundle.WithPartition(p_Partition.Name, new MemoryObject(p_Partition.Data));

    public static BundleBuilder WithResource(this BundleBuilder p_Bundle, ResourceData p_Resource) =>
        p_Bundle.WithResource(p_Resource.Name, new MemoryResource(p_Resource.Name, p_Resource.Data, p_Resource.Type, p_Resource.Meta));

    public static BundleBuilder WithChunk(this BundleBuilder p_Bundle, ChunkData p_Chunk) =>
        p_Bundle.WithChunk(AssetIds.Reference(p_Chunk.Id), new MemoryChunk(p_Chunk.Data, null, p_Chunk.NameHash));

    public static SuperbundleBuilder WithChunk(this SuperbundleBuilder p_Superbundle, ChunkData p_Chunk) =>
        p_Superbundle.WithChunk(AssetIds.Reference(p_Chunk.Id), new MemoryChunk(p_Chunk.Data, null, p_Chunk.NameHash));
}
