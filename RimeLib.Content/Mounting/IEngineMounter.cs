using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;

namespace RimeLib.Content.Mounting
{
    public interface IResourceObject : IReadableObject
    {
        ResourceType GetResourceType();
        bool TryGetMeta([NotNullWhen(true)] out byte[]? p_Meta);
        ResourceRef GetId(string? p_Name = null);
    }

    public interface IChunkObject : IReadableObject
    {
        bool TryGetMeta([NotNullWhen(true)] out DbObject? p_Meta);
        uint GetRangeStart();
        uint GetRangeEnd();
        uint GetLogicalOffset();
        uint GetLogicalSize();
        int? GetAssetNameHash();
    }

    public interface IReadableObjectWithHash : IReadableObject, IObjectWithHash 
    { 

    }

    public interface IObjectVariant : IReadableObjectWithHash
    {
        bool Cas { get; }

        string GetContainedSuperbundle();
        string? GetContainedBundle();

        /// <summary>Whether this is the variant the bundle ships; bundle names ignore case.</summary>
        bool IsInBundle(string p_Bundle) => string.Equals(GetContainedBundle(), p_Bundle, System.StringComparison.OrdinalIgnoreCase);
    }

    public interface IResourceVariant : IResourceObject, IObjectVariant {}

    public interface IChunkVariant : IChunkObject, IObjectVariant 
    {
        /// <summary>This variant with other chunk meta: the same stored bytes and range, shipped with the meta given
        /// (the owner's entry of a bundle's chunk meta table, which is keyed by name hash).</summary>
        IChunkVariant WithMeta(DbObject p_Meta) => this;

        /// <summary>This variant with the stored bytes of another copy of the chunk, and its own range and meta.</summary>
        IChunkVariant WithPayload(IChunkVariant p_Copy) => this;
    }

    /// <summary>
    /// Represents a mounted game object (eg. a resource or chunk) and holds
    /// a collection of all the different mounted variants of this object,
    /// contained in different bundles or superbundles.
    /// </summary>
    /// <typeparam name="T">The variant type.</typeparam>
    public interface IMountedObject<T> where T : IObjectVariant
    {
        IEnumerable<T> Variants { get; }
        T FirstVariant { get; }
        string OriginalName { get; }

        /// <summary>The variant the bundle ships, or <see cref="FirstVariant"/> when it ships none.</summary>
        T VariantIn(string p_Bundle)
        {
            foreach (var s_Variant in Variants)
            {
                if (s_Variant.IsInBundle(p_Bundle))
                    return s_Variant;
            }

            return FirstVariant;
        }
    }

    public interface IMountedObject : IMountedObject<IObjectVariant> {}

    public interface IEngineMounter : IEngineInterface
    {
        /// <summary>
        /// Raised after a superbundle or bundle finishes mounting, once it shows in
        /// <see cref="GetMountedSuperbundles"/> / <see cref="GetMountedBundles"/> and its contents in the
        /// mounted dictionaries. Raised on the mounting thread, possibly several at once while
        /// superbundles mount in parallel; handlers must be quick, thread-safe and must not throw.
        /// </summary>
        event System.EventHandler<MountedEventArgs>? Mounted;

        /// <summary>
        /// Mount the game at the specified path.
        /// </summary>
        /// <param name="p_GamePath">The path of the game.</param>
        /// <param name="p_AutoMount">Whether to automatically mount superbundles and their contained bundles.</param>
        Task Mount(string p_GamePath, bool p_AutoMount, EngineType p_Type);

        /// <summary>
        /// Get the path of the mounted game.
        /// </summary>
        /// <returns></returns>
        string GetGamePath();

        /// <summary>
        /// Get the engine type of the mounted game.
        /// </summary>
        /// <returns></returns>
        EngineType GetEngineType();

        /// <summary>
        /// List all the available superbundles in the currently mounted game.
        /// </summary>
        /// <returns>A list of superbundle names.</returns>
        IEnumerable<string> GetAvailableSuperbundles();

        /// <summary>The superbundles the game loads before any level, which a level's content is read with.</summary>
        IEnumerable<string> GetSharedSuperbundles() => System.Array.Empty<string>();

        /// <summary>
        /// Mount a specific superbundle by its name.
        /// </summary>
        /// <param name="p_Superbundle">The name of the superbundle.</param>
        /// <param name="p_AutoMount">Whether to automatically mount the contained bundles.</param>
        Task MountSuperbundle(string p_Superbundle, bool p_AutoMount);

        /// <summary>
        /// Lists all mounted superbundles.
        /// </summary>
        /// <returns>A snapshot of the mounted superbundle names, in lower case.</returns>
        IEnumerable<string> GetMountedSuperbundles();

        /// <summary>
        /// List all the available bundles in the currently mounted superbundles.
        /// </summary>
        /// <returns>A list of bundle names.</returns>
        IEnumerable<string> GetAvailableBundles();

        /// <summary>
        /// Mount a specific bundle by its name.
        /// </summary>
        /// <param name="p_Bundle">The name of the bundle.</param>
        Task MountBundle(string p_Bundle);

        /// <summary>
        /// Lists all mounted bundles.
        /// </summary>
        /// <returns>A snapshot of the mounted bundle names, in lower case.</returns>
        IEnumerable<string> GetMountedBundles();

        /// <summary>
        /// List all the resources contained in a specific mounted bundle.
        /// </summary>
        /// <param name="p_Bundle">The name of the bundle.</param>
        /// <returns>A list of resource names.</returns>
        IEnumerable<(string Name, ResourceType ResourceType)> GetResourcesInBundle(string p_Bundle);


        /// <summary>
        /// List all the chunks contained in a specific mounted superbundle.
        /// </summary>
        /// <param name="p_Superbundle">The name of the superbundle.</param>
        /// <returns>A list of chunk ids.</returns>
        IEnumerable<GUID> GetChunksInSuperbundle(string p_Superbundle);

        /// <summary>
        /// List all the chunks contained in a specific mounted bundle.
        /// </summary>
        /// <param name="p_Bundle">The name of the bundle.</param>
        /// <returns>A list of chunk ids.</returns>
        IEnumerable<GUID> GetChunksInBundle(string p_Bundle);

        /// <summary>
        /// List all the chunks (with their asset name hash) contained in a specific mounted bundle. (Only non cas bundles.)
        /// </summary>
        /// <param name="p_Bundle">The name of the bundle.</param>
        /// <returns>A list of chunk ids.</returns>
        IEnumerable<(GUID Guid, int AssetNameHash)> GetChunksWithHashInBundle(string p_Bundle);

        /// <summary>The rows of a bundle's chunk meta table (see <see cref="TryGetChunkMeta"/>) whose chunk is not known.</summary>
        IEnumerable<DbObject> GetUnpairedChunkMeta(string p_Bundle) => [];

        /// <summary>
        /// List all the partitions contained in a specific mounted bundle.
        /// </summary>
        /// <param name="p_Bundle">The name of the bundle.</param>
        /// <returns>A list of partition names.</returns>
        IEnumerable<string> GetPartitionsInBundle(string p_Bundle);

        /// <summary>
        /// The partitions of a bundle whose superbundle is mounted, as readable variants, without mounting the bundle.
        /// None where the engine does not support it.
        /// </summary>
        IEnumerable<(string Name, IObjectVariant Variant)> GetPartitionVariantsInBundle(string p_Bundle) =>
            System.Array.Empty<(string, IObjectVariant)>();

        /// <summary>The installed files a superbundle is read from, base and patch level; none where unknown.</summary>
        IEnumerable<string> GetSuperbundleFiles(string p_Superbundle) => System.Array.Empty<string>();

        /// <summary>
        /// Try to get a mounted resource. The resource will be provided in an output parameter.
        /// </summary>
        /// <param name="p_Path">The path to the resource.</param>
        /// <param name="p_Resource">The output resource object.</param>
        /// <returns>When the return value is `true` then the output will **not** be `null`. When it's `false` it **will** be `null`.</returns>
        bool TryGetResource(string p_Path, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource);

        /// <summary>
        /// Try to get a mounted resource. The resource will be provided in an output parameter. This is only used on fb2013+
        /// </summary>
        /// <param name="p_Ref">ResourceRef/resource id of the resource.</param>
        /// <param name="p_Resource">The output resource object.</param>
        /// <returns>When the return value is `true` then the output will **not** be `null`. When it's `false` it **will** be `null`.</returns>
        bool TryGetResource(ResourceRef p_Ref, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource);
        
        /// <summary>
        /// Try to get a mounted resource. The resource will be provided in an output parameter.
        /// </summary>
        /// <param name="p_Hash">The fnv hash.</param>
        /// <param name="p_Resource">The output resource object.</param>
        /// <returns>When the return value is `true` then the output will **not** be `null`. When it's `false` it **will** be `null`.</returns>
        bool TryGetResourceByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource);

        /// <summary>
        /// Try to get a mounted chunk. The chunk will be provided in an output parameter.
        /// </summary>
        /// <param name="p_GUID">The id of the chunk.</param>
        /// <param name="p_Chunk">The output chunk object.</param>
        /// <returns>When the return value is `true` then the output will **not** be `null`. When it's `false` it **will** be `null`.</returns>
        bool TryGetChunk(GUID p_GUID, [NotNullWhen(true)] out IMountedObject<IChunkVariant>? p_Chunk);

        /// <summary>A bundle's chunk meta entry for an asset name hash. The chunk meta is a table the engine keys by the
        /// owner's name hash ({h32, meta}: the game builds its chunk meta records from it and
        /// the texture manager finds a texture's firstMip by its name hash), not one entry per chunk.</summary>
        bool TryGetChunkMeta(string p_Bundle, int p_AssetNameHash, [NotNullWhen(true)] out DbObject? p_Meta)
        {
            p_Meta = null;
            return false;
        }

        /// <summary>
        /// Try to get a mounted partition. The partition will be provided in an output parameter.
        /// </summary>
        /// <param name="p_Path">The path to the partition.</param>
        /// <param name="p_Partition">The output partition object.</param>
        /// <returns>When the return value is `true` then the output will **not** be `null`. When it's `false` it **will** be `null`.</returns>
        bool TryGetPartition(string p_Path, [NotNullWhen(true)] out IMountedObject? p_Partition);

        /// <summary>
        /// Try to get a mounted partition. The partition will be provided in an output parameter.
        /// </summary>
        /// <param name="p_Hash">The partition name hashed.</param>
        /// <param name="p_Partition">The output partition object.</param>
        /// <returns>When the return value is `true` then the output will **not** be `null`. When it's `false` it **will** be `null`.</returns>
        bool TryGetPartitionByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject? p_Partition);

        /// <summary>
        /// Try to get a mounted partition. The partition will be provided in an output parameter.
        /// </summary>
        /// <param name="p_GUID">The Guid of the partition.</param>
        /// <param name="p_Name">The output partition name.</param>
        /// <param name="p_Partition">The output partition object.</param>
        /// <returns>When the return value is `true` then the output will **not** be `null`. When it's `false` it **will** be `null`.</returns>
        bool TryGetPartitionByGuid(GUID p_GUID, [NotNullWhen(true)] out string? p_Name, [NotNullWhen(true)] out IMountedObject? p_Partition);

        /// <summary>
        /// Get all mounted resources and their different variants.
        /// </summary>
        /// <returns>The mounter's own dictionary, not a copy: it shows objects mounted later, and it is
        /// safe to enumerate while mounting continues. On it, <c>Count</c>, <c>Keys</c> and <c>Values</c>
        /// snapshot the whole dictionary; enumerate it directly on hot paths.</returns>
        IReadOnlyDictionary<string, IMountedObject<IResourceVariant>> GetResources();

        /// <summary>
        /// Get all mounted chunks and their different variants.
        /// </summary>
        /// <returns>A live, read-only view of the mounter's chunks, not a copy.</returns>
        IReadOnlyDictionary<GUID, IMountedObject<IChunkVariant>> GetChunks();

        /// <summary>
        /// Get all mounted partitions and their different variants.
        /// </summary>
        /// <returns>A live, read-only view of the mounter's partitions, not a copy.</returns>
        IReadOnlyDictionary<string, IMountedObject> GetPartitions();
        
        /// <summary>
        /// Get all mounted dbx partitions and their different variants.
        /// </summary>
        /// <returns>A live, read-only view of the mounter's partitions, not a copy.</returns>
        IReadOnlyDictionary<string, IMountedObject> GetDbxPartitions();

        /// <summary>The names of a bundle's dbx entries, in bundle order; none where dbx is not mounted.</summary>
        IEnumerable<string> GetDbxPartitionsInBundle(string p_Bundle) => System.Array.Empty<string>();

        /// <summary>
        /// Counts what a bundle holds, from its manifest; the bundle need not be mounted.
        /// Unknown bundles count as empty.
        /// </summary>
        BundleCounts GetBundleCounts(string p_Bundle) => new(
            System.Linq.Enumerable.Count(GetPartitionsInBundle(p_Bundle)),
            System.Linq.Enumerable.Count(GetDbxPartitionsInBundle(p_Bundle)),
            System.Linq.Enumerable.Count(GetResourcesInBundle(p_Bundle)),
            System.Linq.Enumerable.Count(GetChunksInBundle(p_Bundle)));

        /// <summary>
        /// Counts a superbundle's bundles and its own chunks, from its table of contents.
        /// </summary>
        SuperbundleCounts GetSuperbundleCounts(string p_Superbundle) => new(
            System.Linq.Enumerable.Count(GetBundlesInSuperbundle(p_Superbundle)),
            System.Linq.Enumerable.Count(GetChunksInSuperbundle(p_Superbundle)));

        /// <summary>
        /// Gets a list of bundles that are contained within a specific superbundle.
        /// </summary>
        /// <param name="p_Superbundle">The name of the superbundle.</param>
        /// <returns>A list of bundle names.</returns>
        IEnumerable<string> GetBundlesInSuperbundle(string p_Superbundle);

        /// <summary>
        /// A bundle's name as the superbundle's toc spells it (bundle names are otherwise given in lower case), for
        /// writing a superbundle the way the game ships it; the name given when the mounter doesn't keep it.
        /// </summary>
        string GetBundleOriginalName(string p_Superbundle, string p_Bundle) => p_Bundle;

        /// <summary>A superbundle's name as its toc spells it (<c>Win32/Levels/MP_001/MP_001</c>); the name given when unknown.</summary>
        string GetSuperbundleOriginalName(string p_Superbundle) => p_Superbundle;

        /// <summary>
        /// Mount a standalone superbundle that's not described in the game's manifest.
        /// </summary>
        /// <param name="p_Name">The name of the superbundle.</param>
        /// <param name="p_Path">The full path to the superbundle file.</param>
        /// <param name="p_AutoMount">Whether to automatically mount the contained bundles.</param>
        /// <returns></returns>
        Task MountStandaloneSuperbundle(string p_Name, string p_Path, bool p_AutoMount);

        /// <summary>
        /// A mounter with the same content, which goes its own way from here: what is mounted in one of the two later is not
        /// in the other.
        /// </summary>
        IEngineMounter Copy() => throw new System.NotSupportedException($"The mounter of {GetEngineType()} cannot be copied.");
    }
}
