using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2021_1.Frostbite.Bundles;
using RimeLib.Content.Frostbite2021_1.Frostbite.Cas;
using RimeLib.Content.Frostbite2021_1.Frostbite.Sb;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Codec;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.Frostbite.Fs;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2021_1.Mounting;

/// <summary>
/// Mounts games whose data is only in the cas files of install chunks: tocs name every bundle, chunk and bundle entry by its place
/// in them, so there are neither catalogs nor sb files, and patches replace the game's files instead of adding to them.
/// </summary>
public class EngineMounter : IEngineMounter
{
    private string m_GamePath = "";
    private CasStorage m_Storage = null!;
    private readonly ConcurrentDictionary<string, SuperbundleEntry> m_Superbundles = new();
    private readonly List<SuperbundleEntry> m_SuperbundleOrder = new();

    // Bundles of the superbundles mounted so far, and the manifests read of them
    private readonly ConcurrentDictionary<string, (BundleInfo Info, SuperbundleEntry Superbundle)> m_Bundles = new();
    private readonly ConcurrentDictionary<string, Lazy<BundleManifest>> m_Manifests = new();

    private readonly ConcurrentDictionary<string, IMountedObject> m_Partitions = new();
    private readonly ConcurrentDictionary<uint, string> m_PartitionNameHashes = new();
    private readonly ConcurrentDictionary<string, IMountedObject> m_DbxPartitions = new();

    private readonly ConcurrentDictionary<string, IMountedObject<IResourceVariant>> m_Resources = new();
    private readonly ConcurrentDictionary<uint, string> m_ResourceNameHashes = new();
    private readonly ConcurrentDictionary<ulong, string> m_ResourceIds = new();

    private readonly ConcurrentDictionary<GUID, IMountedObject<IChunkVariant>> m_Chunks = new();

    private readonly object m_PartitionGuidsLock = new();
    private readonly ConcurrentQueue<string> m_PendingPartitionGuids = new();
    private readonly ConcurrentDictionary<GUID, string> m_PartitionGuids = new();

    private readonly HashSet<string> m_MountedSuperbundles = new();
    private readonly HashSet<string> m_MountedBundles = new();

    /// <inheritdoc />
    public event EventHandler<MountedEventArgs>? Mounted;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2021_1];
    public EngineType GetEngineType() => EngineType.Frostbite2021_1;
    public string GetGamePath() => m_GamePath;

    public async Task Mount(string p_GamePath, bool p_AutoMount, EngineType p_Type)
    {
        m_GamePath = p_GamePath;
        OodleCodec.UseLibraryOf(p_GamePath);
        ReadLayout();

        if (!p_AutoMount)
            return;

        foreach (var s_Superbundle in m_SuperbundleOrder.ToArray())
            await MountSuperbundle(s_Superbundle.Name, true);
    }

    private void ReadLayout()
    {
        var s_DataPath = Path.Join(m_GamePath, "Data");
        var s_LayoutPath = Path.Join(s_DataPath, "layout.toc");

        if (!File.Exists(s_LayoutPath))
            throw new Exception("Could not find content manifest (layout.toc).");

        using var s_File = new RimeReader(File.OpenRead(s_LayoutPath));
        FileObfuscation.Deserialize(s_File, out var s_Reader, out _, true);
        var (s_Layout, _) = DbObjectConverter.FromDbObjectReader<ContentManifest>(s_Reader);

        m_Storage = new CasStorage(s_DataPath, s_Layout.Install.Chunks);

        // The parts of split superbundles, by superbundle
        var s_Parts = s_Layout.Install.Chunks
            .SelectMany(p_Chunk => p_Chunk.SplitSuperbundles, (p_Chunk, p_Split) => (p_Split.Name, Path: Path.Join(s_DataPath, p_Chunk.InstallBundle, WithoutPlatform(p_Split.Name) + ".toc")))
            .ToLookup(p_Part => p_Part.Name, p_Part => p_Part.Path, StringComparer.OrdinalIgnoreCase);

        foreach (var s_Superbundle in s_Layout.Superbundles)
        {
            // Without its own toc or a part's, the superbundle isn't installed
            var s_Tocs = s_Parts[s_Superbundle.Name].Prepend(Path.Join(s_DataPath, s_Superbundle.Name + ".toc")).Where(File.Exists).ToArray();
            if (s_Tocs.Length > 0)
                AddSuperbundle(new SuperbundleEntry(s_Superbundle.Name, s_Tocs));
        }
    }

    /// <summary>A superbundle's name without the folder of its platform (<c>Win32/</c>), which an install chunk's folder is already in.</summary>
    private static string WithoutPlatform(string p_Superbundle) => p_Superbundle[(p_Superbundle.IndexOf('/') + 1)..];

    private void AddSuperbundle(SuperbundleEntry p_Superbundle)
    {
        if (!m_Superbundles.TryAdd(p_Superbundle.Name, p_Superbundle))
            throw new ArgumentException($"There is already a superbundle with the name '{p_Superbundle.OriginalName}'.");

        lock (m_SuperbundleOrder)
            m_SuperbundleOrder.Add(p_Superbundle);
    }

    private SuperbundleEntry GetSuperbundle(string p_Name) => m_Superbundles.TryGetValue(p_Name.ToLowerInvariant(), out var s_Superbundle)
        ? s_Superbundle
        : throw new ArgumentException($"Could not find a superbundle with the provided name '{p_Name}'.", nameof(p_Name));

    public IEnumerable<string> GetAvailableSuperbundles()
    {
        lock (m_SuperbundleOrder)
            return m_SuperbundleOrder.Select(p_Superbundle => p_Superbundle.Name).ToArray();
    }

    public Task MountSuperbundle(string p_Superbundle, bool p_AutoMount) => Task.Run(() =>
    {
        var s_Superbundle = GetSuperbundle(p_Superbundle);

        lock (s_Superbundle)
        {
            if (!s_Superbundle.Mounted)
            {
                MountChunks(s_Superbundle);

                foreach (var s_Bundle in s_Superbundle.Bundles)
                    m_Bundles.TryAdd(s_Bundle.Name.ToLowerInvariant(), (s_Bundle, s_Superbundle));

                s_Superbundle.Mounted = true;
            }
        }

        if (p_AutoMount)
        {
            // Read side by side, then mounted in the toc's order, which an object's variants keep
            foreach (var s_Manifest in s_Superbundle.Bundles.AsParallel().AsOrdered().Select(p_Bundle => GetManifest(p_Bundle.Name)!))
                MountManifest(s_Manifest);
        }

        MarkMounted(m_MountedSuperbundles, MountKind.Superbundle, s_Superbundle.Name);
    });

    public Task MountStandaloneSuperbundle(string p_Name, string p_Path, bool p_AutoMount)
    {
        if (string.IsNullOrWhiteSpace(p_Name))
            throw new ArgumentException("Superbundle name cannot be empty.", nameof(p_Name));

        var s_TocPath = Path.ChangeExtension(p_Path, ".toc");
        if (!File.Exists(s_TocPath))
            throw new ArgumentException("The specified superbundle does not exist.", nameof(p_Path));

        AddSuperbundle(new SuperbundleEntry(p_Name, [s_TocPath]));
        return MountSuperbundle(p_Name, p_AutoMount);
    }

    public Task MountBundle(string p_Bundle) => Task.Run(() => MountManifest(GetManifest(p_Bundle)
        ?? throw new ArgumentException($"Could not find a bundle to mount with the provided name '{p_Bundle}'.", nameof(p_Bundle))));

    /// <summary>A bundle's manifest, read once; none if no mounted superbundle has the bundle.</summary>
    private BundleManifest? GetManifest(string p_Bundle)
    {
        var s_Name = p_Bundle.ToLowerInvariant();
        if (!m_Bundles.TryGetValue(s_Name, out var s_Bundle))
            return null;

        return m_Manifests.GetOrAdd(s_Name, _ => new Lazy<BundleManifest>(() =>
        {
            using var s_Reader = m_Storage.Open(s_Bundle.Info.Manifest);
            return new BundleManifest(s_Reader, s_Bundle.Info, s_Bundle.Superbundle.Name);
        })).Value;
    }

    private void MountChunks(SuperbundleEntry p_Superbundle)
    {
        // Parts of a superbundle repeat each other's chunks
        var s_Seen = new HashSet<GUID>();

        foreach (var (s_Id, s_Location) in p_Superbundle.Layouts.SelectMany(p_Layout => p_Layout.Chunks))
        {
            if (s_Seen.Add(s_Id))
                AddChunk(s_Id, new ChunkVariant(new CasReadable(m_Storage, s_Location, null, null), null, p_Superbundle.Name, null));
        }
    }

    private void MountManifest(BundleManifest p_Manifest)
    {
        lock (p_Manifest)
        {
            if (p_Manifest.Mounted)
                return;

            p_Manifest.Mounted = true;
        }

        foreach (var s_Entry in p_Manifest.Partitions)
        {
            var s_Name = s_Entry.Name.ToLowerInvariant();
            var s_Variant = new ObjectVariant(new CasReadable(m_Storage, s_Entry.Location, s_Entry.Hash, s_Entry.Size), p_Manifest.Superbundle, p_Manifest.Name);

            m_Partitions.AddOrUpdate(s_Name, _ =>
            {
                m_PendingPartitionGuids.Enqueue(s_Name);
                return new MountedObject(s_Variant, s_Entry.Name);
            }, (_, p_Object) =>
            {
                p_Object.Own().AddVariant(s_Variant);
                return p_Object;
            });
            m_PartitionNameHashes[RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Name)] = s_Name;
        }

        foreach (var s_Entry in p_Manifest.Resources)
        {
            var s_Name = s_Entry.Name.ToLowerInvariant();
            var s_Variant = new ResourceVariant(new CasReadable(m_Storage, s_Entry.Location, s_Entry.Hash, s_Entry.Size), s_Entry, p_Manifest.Superbundle, p_Manifest.Name);

            m_Resources.AddOrUpdate(s_Name, _ => new MountedObject<IResourceVariant>(s_Variant, s_Entry.Name), (_, p_Object) =>
            {
                p_Object.Own().AddVariant(s_Variant);
                return p_Object;
            });
            m_ResourceNameHashes[RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Name)] = s_Name;

            // Resources without an id share 0
            if (s_Entry.Id.Id != 0)
                m_ResourceIds[s_Entry.Id.Id] = s_Name;
        }

        foreach (var s_Entry in p_Manifest.Chunks)
            AddChunk(s_Entry.Id, new ChunkVariant(new CasReadable(m_Storage, s_Entry.Location, s_Entry.Hash, s_Entry.LogicalSize), s_Entry, p_Manifest.Superbundle, p_Manifest.Name));

        MarkMounted(m_MountedBundles, MountKind.Bundle, p_Manifest.Name.ToLowerInvariant());
    }

    private void AddChunk(GUID p_Id, ChunkVariant p_Variant)
    {
        m_Chunks.AddOrUpdate(p_Id, _ => new MountedObject<IChunkVariant>(p_Variant, p_Id.ToString()), (_, p_Object) =>
        {
            p_Object.Own().AddVariant(p_Variant);
            return p_Object;
        });
    }

    private void MarkMounted(HashSet<string> p_Mounted, MountKind p_Kind, string p_Name)
    {
        lock (p_Mounted)
            p_Mounted.Add(p_Name);

        Mounted?.Invoke(this, new MountedEventArgs(p_Kind, p_Name));
    }

    public IEnumerable<string> GetMountedSuperbundles()
    {
        lock (m_MountedSuperbundles)
            return m_MountedSuperbundles.ToArray();
    }

    public IEnumerable<string> GetMountedBundles()
    {
        lock (m_MountedBundles)
            return m_MountedBundles.ToArray();
    }

    public IEnumerable<string> GetAvailableBundles() => m_Bundles.Keys;

    public IEnumerable<string> GetBundlesInSuperbundle(string p_Superbundle) => GetSuperbundle(p_Superbundle).Bundles.Select(p_Bundle => p_Bundle.Name.ToLowerInvariant());

    public string GetSuperbundleOriginalName(string p_Superbundle) => GetSuperbundle(p_Superbundle).OriginalName;

    public IEnumerable<GUID> GetChunksInSuperbundle(string p_Superbundle) =>
        GetSuperbundle(p_Superbundle).Layouts.SelectMany(p_Layout => p_Layout.Chunks).Select(p_Chunk => p_Chunk.Id).Distinct();

    public IEnumerable<string> GetPartitionsInBundle(string p_Bundle) => GetManifest(p_Bundle)?.Partitions.Select(p_Entry => p_Entry.Name) ?? [];

    public IEnumerable<(string Name, ResourceType ResourceType)> GetResourcesInBundle(string p_Bundle) =>
        GetManifest(p_Bundle)?.Resources.Select(p_Entry => (p_Entry.Name, p_Entry.Type)) ?? [];

    public IEnumerable<GUID> GetChunksInBundle(string p_Bundle) => GetManifest(p_Bundle)?.Chunks.Select(p_Entry => p_Entry.Id) ?? [];

    public IEnumerable<(GUID Guid, int AssetNameHash)> GetChunksWithHashInBundle(string p_Bundle) =>
        GetManifest(p_Bundle)?.Chunks.Select(p_Entry => (p_Entry.Id, p_Entry.Meta.AssetNameHash)) ?? [];

    public bool TryGetPartition(string p_Path, [NotNullWhen(true)] out IMountedObject? p_Partition) =>
        m_Partitions.TryGetValue(p_Path.ToLowerInvariant(), out p_Partition);

    public bool TryGetPartitionByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject? p_Partition)
    {
        p_Partition = null;
        return m_PartitionNameHashes.TryGetValue(p_Hash, out var s_Name) && TryGetPartition(s_Name, out p_Partition);
    }

    public bool TryGetPartitionByGuid(GUID p_GUID, [NotNullWhen(true)] out string? p_Name, [NotNullWhen(true)] out IMountedObject? p_Partition)
    {
        IndexPendingPartitionGuids();

        p_Partition = null;
        return m_PartitionGuids.TryGetValue(p_GUID, out p_Name) && TryGetPartition(p_Name, out p_Partition);
    }

    /// <summary>Reads the GUIDs of the partitions mounted since the last call, which nothing but their files names.</summary>
    private void IndexPendingPartitionGuids()
    {
        lock (m_PartitionGuidsLock)
        {
            var s_Pending = new List<string>();
            while (m_PendingPartitionGuids.TryDequeue(out var s_Name))
                s_Pending.Add(s_Name);

            Parallel.ForEach(s_Pending, p_Name => m_PartitionGuids[PartitionGuidReader.Read(m_Partitions[p_Name].FirstVariant)] = p_Name);
        }
    }

    public bool TryGetResource(string p_Path, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource) =>
        m_Resources.TryGetValue(p_Path.ToLowerInvariant(), out p_Resource);

    public bool TryGetResource(ResourceRef p_Ref, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource)
    {
        p_Resource = null;
        return m_ResourceIds.TryGetValue(p_Ref.Id, out var s_Name) && TryGetResource(s_Name, out p_Resource);
    }

    public bool TryGetResourceByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource)
    {
        p_Resource = null;
        return m_ResourceNameHashes.TryGetValue(p_Hash, out var s_Name) && TryGetResource(s_Name, out p_Resource);
    }

    public bool TryGetChunk(GUID p_GUID, [NotNullWhen(true)] out IMountedObject<IChunkVariant>? p_Chunk) => m_Chunks.TryGetValue(p_GUID, out p_Chunk);

    public IReadOnlyDictionary<string, IMountedObject> GetPartitions() => m_Partitions;
    public IReadOnlyDictionary<string, IMountedObject> GetDbxPartitions() => m_DbxPartitions;
    public IReadOnlyDictionary<string, IMountedObject<IResourceVariant>> GetResources() => m_Resources;
    public IReadOnlyDictionary<GUID, IMountedObject<IChunkVariant>> GetChunks() => m_Chunks;
}
