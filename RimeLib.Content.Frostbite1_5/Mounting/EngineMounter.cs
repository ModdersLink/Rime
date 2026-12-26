using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Frostbite1_5;

namespace RimeLib.Content.Frostbite1_5.Mounting;

/// <summary>
/// Mounts Battlefield: Bad Company 2. What the game asks for as one archive counts as a superbundle, and the archives its
/// manifest makes that up of as the bundles in it. The entries that are DBX are the partitions, those with a type the
/// resources; the other files, such as scripts, are left out. The engine has no chunks.
/// </summary>
public class EngineMounter : IEngineMounter
{
    private const string c_Partition = ".dbx";
    private const string c_Resource = ".res";

    private readonly ConcurrentDictionary<string, IMountedObject<IResourceVariant>> m_Resources = new();
    private readonly ConcurrentDictionary<uint, string> m_ResourceHashes = new();
    private readonly ConcurrentDictionary<string, IMountedObject> m_Partitions = new();
    private readonly ConcurrentDictionary<uint, string> m_PartitionHashes = new();
    private readonly ConcurrentDictionary<GUID, string> m_PartitionGuids = new();
    private readonly List<string> m_PendingGuids = new();

    private readonly Dictionary<string, Archive> m_Bundles = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> m_MountedSuperbundles = new();
    private readonly HashSet<string> m_MountedBundles = new();
    private readonly Lock m_Lock = new();

    private Dictionary<string, List<string>> m_Superbundles = new(StringComparer.OrdinalIgnoreCase);
    private string m_GamePath = "";

    public event EventHandler<MountedEventArgs>? Mounted;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite1_5];
    public EngineType GetEngineType() => EngineType.Frostbite1_5;
    public string GetGamePath() => m_GamePath;

    public async Task Mount(string p_GamePath, bool p_AutoMount, EngineType p_Type)
    {
        m_GamePath = p_GamePath;
        var s_Manifest = PackageManifest.Resolve(p_GamePath, PackageManifest.Location)
            ?? throw new FileNotFoundException($"{p_GamePath} has no {PackageManifest.Location}.");
        m_Superbundles = PackageManifest.Read(await File.ReadAllLinesAsync(s_Manifest));

        // Not everything: the levels hold different versions of the same entries, and which one counts depends on the level.
        if (p_AutoMount)
        {
            foreach (var s_Superbundle in GetSharedSuperbundles())
                await MountSuperbundle(s_Superbundle, true);
        }
    }

    public IEnumerable<string> GetAvailableSuperbundles() => m_Superbundles.Keys;

    public IEnumerable<string> GetSharedSuperbundles() => ["win32/overlay"];

    public Task MountSuperbundle(string p_Superbundle, bool p_AutoMount)
    {
        if (!m_Superbundles.TryGetValue(p_Superbundle, out var s_Archives))
        {
            // The manifest leaves out what the game always loads.
            s_Archives = PackageManifest.Archives(p_Superbundle);
            if (s_Archives.All(p_Archive => PackageManifest.Resolve(m_GamePath, p_Archive) == null))
                throw new ArgumentException($"Could not find a superbundle to mount with the provided name '{p_Superbundle}'.", nameof(p_Superbundle));
            m_Superbundles[p_Superbundle] = s_Archives;
        }

        MountArchives(p_Superbundle.ToLowerInvariant(), s_Archives.Select(p_Archive => PackageManifest.Resolve(m_GamePath, p_Archive) is { } s_Path
            ? (PackageManifest.BundleName(p_Archive), s_Path)
            : default).Where(p_Archive => p_Archive.Item2 != null), p_AutoMount);
        return Task.CompletedTask;
    }

    public Task MountStandaloneSuperbundle(string p_Name, string p_Path, bool p_AutoMount)
    {
        var s_Name = p_Name.ToLowerInvariant();
        m_Superbundles[s_Name] = [s_Name];
        MountArchives(s_Name, [(s_Name, p_Path)], p_AutoMount);
        return Task.CompletedTask;
    }

    public Task MountBundle(string p_Bundle)
    {
        var s_Bundle = p_Bundle.ToLowerInvariant();
        lock (m_Lock)
        {
            if (!m_Bundles.TryGetValue(s_Bundle, out var s_Archive))
                throw new ArgumentException($"Could not find a bundle to mount with the provided name '{p_Bundle}'.", nameof(p_Bundle));
            if (!m_MountedBundles.Add(s_Bundle))
                return Task.CompletedTask;

            var s_Superbundle = m_MountedSuperbundles.First(p_Superbundle => GetBundlesInSuperbundle(p_Superbundle).Contains(s_Bundle));
            foreach (var s_Entry in s_Archive.Entries)
            {
                if (!s_Entry.IsLive)
                    continue;
                if (s_Entry.Type != Archive.NoResource)
                {
                    var s_Name = Stem(s_Entry.Name, c_Resource);
                    var s_Key = s_Name.ToLowerInvariant();
                    ((MountedObject<IResourceVariant>)m_Resources.GetOrAdd(s_Key, _ => new MountedObject<IResourceVariant>(s_Name)))
                        .Add(new ResourceVariant(s_Archive, s_Entry, s_Superbundle, s_Bundle));
                    m_ResourceHashes.TryAdd(RimeLib.Frostbite.Utils.HashQuick(s_Key), s_Key);
                }
                else if (s_Entry.Name.EndsWith(c_Partition, StringComparison.OrdinalIgnoreCase))
                {
                    var s_Name = Stem(s_Entry.Name, c_Partition);
                    var s_Key = s_Name.ToLowerInvariant();
                    ((MountedPartition)m_Partitions.GetOrAdd(s_Key, _ => new MountedPartition(s_Name)))
                        .Add(new ObjectVariant(s_Archive, s_Entry, s_Superbundle, s_Bundle));
                    if (m_PartitionHashes.TryAdd(RimeLib.Frostbite.Utils.HashQuick(s_Key), s_Key))
                        m_PendingGuids.Add(s_Key);
                }
            }
        }

        Mounted?.Invoke(this, new MountedEventArgs(MountKind.Bundle, s_Bundle));
        return Task.CompletedTask;
    }

    public IEnumerable<string> GetMountedSuperbundles()
    {
        lock (m_Lock)
            return m_MountedSuperbundles.ToArray();
    }

    public IEnumerable<string> GetAvailableBundles()
    {
        lock (m_Lock)
            return m_Bundles.Keys.ToArray();
    }

    public IEnumerable<string> GetMountedBundles()
    {
        lock (m_Lock)
            return m_MountedBundles.ToArray();
    }

    public IEnumerable<string> GetBundlesInSuperbundle(string p_Superbundle) =>
        m_Superbundles.TryGetValue(p_Superbundle, out var s_Archives)
            ? s_Archives.Select(p_Archive => p_Archive.EndsWith(".fbrb") ? PackageManifest.BundleName(p_Archive) : p_Archive).Where(m_Bundles.ContainsKey)
            : [];

    public IEnumerable<string> GetSuperbundleFiles(string p_Superbundle) =>
        GetBundlesInSuperbundle(p_Superbundle).Select(p_Bundle => m_Bundles[p_Bundle].Path);

    public IEnumerable<(string Name, ResourceType ResourceType)> GetResourcesInBundle(string p_Bundle) => LiveEntries(p_Bundle)
        .Where(p_Entry => p_Entry.Type != Archive.NoResource)
        .Select(p_Entry => (Stem(p_Entry.Name, c_Resource), (ResourceType)RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Entry.Type)));

    public IEnumerable<string> GetPartitionsInBundle(string p_Bundle) => LiveEntries(p_Bundle)
        .Where(p_Entry => p_Entry.Type == Archive.NoResource && p_Entry.Name.EndsWith(c_Partition, StringComparison.OrdinalIgnoreCase))
        .Select(p_Entry => Stem(p_Entry.Name, c_Partition));

    public bool TryGetResource(string p_Path, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource) =>
        m_Resources.TryGetValue(p_Path.ToLowerInvariant(), out p_Resource);

    public bool TryGetResource(ResourceRef p_Ref, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource)
    {
        p_Resource = null;
        return false;
    }

    public bool TryGetResourceByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource)
    {
        p_Resource = null;
        return m_ResourceHashes.TryGetValue(p_Hash, out var s_Name) && m_Resources.TryGetValue(s_Name, out p_Resource);
    }

    public bool TryGetPartition(string p_Path, [NotNullWhen(true)] out IMountedObject? p_Partition) =>
        m_Partitions.TryGetValue(p_Path.ToLowerInvariant(), out p_Partition);

    public bool TryGetPartitionByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject? p_Partition)
    {
        p_Partition = null;
        return m_PartitionHashes.TryGetValue(p_Hash, out var s_Name) && m_Partitions.TryGetValue(s_Name, out p_Partition);
    }

    public bool TryGetPartitionByGuid(GUID p_GUID, [NotNullWhen(true)] out string? p_Name, [NotNullWhen(true)] out IMountedObject? p_Partition)
    {
        p_Partition = null;
        lock (m_Lock)
        {
            // Reading them all takes a while, and the engine's own references are by name.
            foreach (var s_Key in m_PendingGuids)
            {
                if (Guid.TryParse(new DbxPartition(s_Key, m_Partitions[s_Key].FirstVariant.ReadAll()).Guid, out var s_Guid))
                    m_PartitionGuids.TryAdd(s_Guid, s_Key);
            }

            m_PendingGuids.Clear();
        }

        return m_PartitionGuids.TryGetValue(p_GUID, out p_Name) && m_Partitions.TryGetValue(p_Name, out p_Partition);
    }

    public IReadOnlyDictionary<string, IMountedObject<IResourceVariant>> GetResources() => m_Resources;
    public IReadOnlyDictionary<string, IMountedObject> GetPartitions() => m_Partitions;
    public IReadOnlyDictionary<string, IMountedObject> GetDbxPartitions() => m_Partitions;
    public IEnumerable<string> GetDbxPartitionsInBundle(string p_Bundle) => GetPartitionsInBundle(p_Bundle);

    public IEnumerable<GUID> GetChunksInSuperbundle(string p_Superbundle) => [];
    public IEnumerable<GUID> GetChunksInBundle(string p_Bundle) => [];
    public IEnumerable<(GUID Guid, int AssetNameHash)> GetChunksWithHashInBundle(string p_Bundle) => [];
    public IReadOnlyDictionary<GUID, IMountedObject<IChunkVariant>> GetChunks() => new Dictionary<GUID, IMountedObject<IChunkVariant>>();

    public bool TryGetChunk(GUID p_GUID, [NotNullWhen(true)] out IMountedObject<IChunkVariant>? p_Chunk)
    {
        p_Chunk = null;
        return false;
    }

    private void MountArchives(string p_Superbundle, IEnumerable<(string Bundle, string Path)> p_Archives, bool p_AutoMount)
    {
        var s_Archives = p_Archives.ToArray();
        lock (m_Lock)
        {
            foreach (var (s_Bundle, s_Path) in s_Archives)
            {
                if (!m_Bundles.ContainsKey(s_Bundle))
                    m_Bundles[s_Bundle] = new Archive(s_Path, Path.GetTempPath());
            }

            m_MountedSuperbundles.Add(p_Superbundle);
        }

        if (p_AutoMount)
        {
            foreach (var (s_Bundle, _) in s_Archives)
                MountBundle(s_Bundle);
        }

        Mounted?.Invoke(this, new MountedEventArgs(MountKind.Superbundle, p_Superbundle));
    }

    private IEnumerable<ArchiveEntry> LiveEntries(string p_Bundle) =>
        m_Bundles.TryGetValue(p_Bundle, out var s_Archive) ? s_Archive.Entries.Where(p_Entry => p_Entry.IsLive) : [];

    private static string Stem(string p_Name, string p_Extension) =>
        p_Name.EndsWith(p_Extension, StringComparison.OrdinalIgnoreCase) ? p_Name[..^p_Extension.Length] : p_Name;
}
