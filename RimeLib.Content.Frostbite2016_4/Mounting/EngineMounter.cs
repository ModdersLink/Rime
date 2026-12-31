using System.Diagnostics.CodeAnalysis;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;

namespace RimeLib.Content.Frostbite2016_4.Mounting;

/// <summary>
/// Content of Frostbite 2016.4. Its games are of two kinds, which only their files tell apart: Need for Speed Payback has
/// superbundles as in 2014.4, Battlefront II and Squadrons have one list of all bundles instead.
/// </summary>
public class EngineMounter : IEngineMounter
{
    private const string c_NotMounted = "No game is mounted.";

    private IEngineMounter? m_Mounter;

    private IEngineMounter Mounter => m_Mounter ?? throw new InvalidOperationException(c_NotMounted);

    /// <inheritdoc />
    public event EventHandler<MountedEventArgs>? Mounted;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2016_4];
    public EngineType GetEngineType() => EngineType.Frostbite2016_4;

    public Task Mount(string p_GamePath, bool p_AutoMount, EngineType p_Type)
    {
        m_Mounter = CasEngineMounter.ReadContentManifest(p_GamePath).Manifest != null
            ? new CasEngineMounter(EngineType.Frostbite2016_4)
            : new Frostbite2014_4.Mounting.EngineMounter();

        m_Mounter.Mounted += (_, p_Event) => Mounted?.Invoke(this, p_Event);
        return m_Mounter.Mount(p_GamePath, p_AutoMount, p_Type);
    }

    public string GetGamePath() => m_Mounter?.GetGamePath() ?? "";

    public IEnumerable<string> GetAvailableSuperbundles() => Mounter.GetAvailableSuperbundles();
    public IEnumerable<string> GetSharedSuperbundles() => Mounter.GetSharedSuperbundles();
    public IEnumerable<string> GetMountedSuperbundles() => Mounter.GetMountedSuperbundles();
    public Task MountSuperbundle(string p_Superbundle, bool p_AutoMount) => Mounter.MountSuperbundle(p_Superbundle, p_AutoMount);
    public Task MountStandaloneSuperbundle(string p_Name, string p_Path, bool p_AutoMount) => Mounter.MountStandaloneSuperbundle(p_Name, p_Path, p_AutoMount);
    public IEnumerable<string> GetSuperbundleFiles(string p_Superbundle) => Mounter.GetSuperbundleFiles(p_Superbundle);
    public string GetSuperbundleOriginalName(string p_Superbundle) => Mounter.GetSuperbundleOriginalName(p_Superbundle);
    public SuperbundleCounts GetSuperbundleCounts(string p_Superbundle) => Mounter.GetSuperbundleCounts(p_Superbundle);

    public IEnumerable<string> GetAvailableBundles() => Mounter.GetAvailableBundles();
    public IEnumerable<string> GetMountedBundles() => Mounter.GetMountedBundles();
    public Task MountBundle(string p_Bundle) => Mounter.MountBundle(p_Bundle);
    public IEnumerable<string> GetBundlesInSuperbundle(string p_Superbundle) => Mounter.GetBundlesInSuperbundle(p_Superbundle);
    public string GetBundleOriginalName(string p_Superbundle, string p_Bundle) => Mounter.GetBundleOriginalName(p_Superbundle, p_Bundle);
    public BundleCounts GetBundleCounts(string p_Bundle) => Mounter.GetBundleCounts(p_Bundle);

    public IEnumerable<(string Name, ResourceType ResourceType)> GetResourcesInBundle(string p_Bundle) => Mounter.GetResourcesInBundle(p_Bundle);
    public bool TryGetResource(string p_Path, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource) => Mounter.TryGetResource(p_Path, out p_Resource);
    public bool TryGetResource(ResourceRef p_Ref, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource) => Mounter.TryGetResource(p_Ref, out p_Resource);
    public bool TryGetResourceByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource) => Mounter.TryGetResourceByHashLower(p_Hash, out p_Resource);
    public IReadOnlyDictionary<string, IMountedObject<IResourceVariant>> GetResources() => Mounter.GetResources();

    public IEnumerable<GUID> GetChunksInSuperbundle(string p_Superbundle) => Mounter.GetChunksInSuperbundle(p_Superbundle);
    public IEnumerable<GUID> GetChunksInBundle(string p_Bundle) => Mounter.GetChunksInBundle(p_Bundle);
    public IEnumerable<(GUID Guid, int AssetNameHash)> GetChunksWithHashInBundle(string p_Bundle) => Mounter.GetChunksWithHashInBundle(p_Bundle);
    public IEnumerable<DbObject> GetUnpairedChunkMeta(string p_Bundle) => Mounter.GetUnpairedChunkMeta(p_Bundle);
    public bool TryGetChunk(GUID p_GUID, [NotNullWhen(true)] out IMountedObject<IChunkVariant>? p_Chunk) => Mounter.TryGetChunk(p_GUID, out p_Chunk);
    public bool TryGetChunkMeta(string p_Bundle, int p_AssetNameHash, [NotNullWhen(true)] out DbObject? p_Meta) => Mounter.TryGetChunkMeta(p_Bundle, p_AssetNameHash, out p_Meta);
    public IReadOnlyDictionary<GUID, IMountedObject<IChunkVariant>> GetChunks() => Mounter.GetChunks();

    public IEnumerable<string> GetPartitionsInBundle(string p_Bundle) => Mounter.GetPartitionsInBundle(p_Bundle);
    public IEnumerable<(string Name, IObjectVariant Variant)> GetPartitionVariantsInBundle(string p_Bundle) => Mounter.GetPartitionVariantsInBundle(p_Bundle);
    public bool TryGetPartition(string p_Path, [NotNullWhen(true)] out IMountedObject? p_Partition) => Mounter.TryGetPartition(p_Path, out p_Partition);
    public bool TryGetPartitionByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject? p_Partition) => Mounter.TryGetPartitionByHashLower(p_Hash, out p_Partition);
    public bool TryGetPartitionByGuid(GUID p_GUID, [NotNullWhen(true)] out string? p_Name, [NotNullWhen(true)] out IMountedObject? p_Partition) => Mounter.TryGetPartitionByGuid(p_GUID, out p_Name, out p_Partition);
    public IReadOnlyDictionary<string, IMountedObject> GetPartitions() => Mounter.GetPartitions();
    public IReadOnlyDictionary<string, IMountedObject> GetDbxPartitions() => Mounter.GetDbxPartitions();
    public IEnumerable<string> GetDbxPartitionsInBundle(string p_Bundle) => Mounter.GetDbxPartitionsInBundle(p_Bundle);
}
