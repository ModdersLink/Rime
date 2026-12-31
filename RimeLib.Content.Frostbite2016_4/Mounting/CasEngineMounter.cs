using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2014_4.Frostbite.Cas;
using RimeLib.Content.Frostbite2016_4.Frostbite.Bundles;
using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Content.Frostbite2016_4.Frostbite.Sb;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Codec;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.Frostbite.Fs;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2016_4.Mounting;

/// <summary>
/// Mounts games whose data is only in the cas files of install packages: superbundles, or one list for the whole game, name
/// every bundle and chunk by its place in them.
/// </summary>
public class CasEngineMounter : IEngineMounter
{
    /// <summary>What the bundles of a game without tocs are listed under, as it doesn't say which superbundle they are of.</summary>
    private const string c_ManifestSuperbundle = "manifest";

    private readonly EngineType m_Engine;
    private string m_GamePath = "";

    private readonly ConcurrentDictionary<string, SuperbundleEntry> m_Superbundles = new();
    private readonly List<SuperbundleEntry> m_SuperbundleOrder = [];

    // Bundles of the superbundles mounted so far, and the manifests read of them
    private readonly ConcurrentDictionary<string, (BundleInfo Info, SuperbundleEntry Superbundle)> m_Bundles = new();
    private readonly ConcurrentDictionary<string, Lazy<BundleManifest>> m_Manifests = new();
    private readonly EntryPool m_Entries = new();

    private readonly MountedContentIndex m_Mounted = new();
    private CasStorage m_Storage = null!;

    private readonly object m_PartitionGuidsLock = new();
    private readonly ConcurrentQueue<(string Name, IObjectVariant Variant)> m_PendingPartitionGuids = new();
    private readonly ConcurrentDictionary<GUID, string> m_PartitionGuids = new();

    /// <inheritdoc />
    public event EventHandler<MountedEventArgs>? Mounted;

    public CasEngineMounter() : this(EngineType.Frostbite2018_2)
    {
    }

    internal CasEngineMounter(EngineType p_Engine)
    {
        m_Engine = p_Engine;
    }

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2018_2, EngineType.Frostbite2021_1, EngineType.Frostbite2024_1, EngineType.Frostbite2025_1];
    public EngineType GetEngineType() => m_Engine;
    public string GetGamePath() => m_GamePath;

    public async Task Mount(string p_GamePath, bool p_AutoMount, EngineType p_Type)
    {
        m_GamePath = p_GamePath;
        OodleCodec.UseLibraryOf(p_GamePath);
        ReadLayout();

        if (!p_AutoMount)
            return;

        foreach (var s_Superbundle in GetAvailableSuperbundles())
            await MountSuperbundle(s_Superbundle, true);
    }

    /// <summary>The game's layout.toc, the patch's if there is one: it lists everything of the game.</summary>
    internal static ContentManifest ReadContentManifest(string p_GamePath)
    {
        var s_Path = new[] { "Patch", "Data" }.Select(p_Folder => Path.Join(p_GamePath, p_Folder, "layout.toc")).FirstOrDefault(File.Exists)
            ?? throw new FileNotFoundException("Could not find the game's content manifest (layout.toc).");

        using var s_File = new RimeReader(File.OpenRead(s_Path));
        FileObfuscation.Deserialize(s_File, out var s_Reader, out _, true);
        return DbObjectConverter.FromDbObjectReader<ContentManifest>(s_Reader).Item1;
    }

    private void ReadLayout()
    {
        var s_Content = ReadContentManifest(m_GamePath);
        m_Storage = new CasStorage(m_GamePath, s_Content.Install.Chunks);

        if (s_Content.Manifest != null)
        {
            AddSuperbundle(new SuperbundleEntry(c_ManifestSuperbundle, [() => new ManifestLayout(s_Content, m_Storage, new InstallCatalog(FindCatalogs()))]));
            return;
        }

        // The parts of split superbundles, by superbundle
        var s_Parts = s_Content.Install.Chunks
            .SelectMany(p_Chunk => p_Chunk.SplitSuperbundles, (p_Chunk, p_Split) => (p_Split.Name, Path: Path.Join(p_Chunk.InstallBundle, WithoutPlatform(p_Split.Name) + ".toc")))
            .ToLookup(p_Part => p_Part.Name, p_Part => p_Part.Path, StringComparer.OrdinalIgnoreCase);

        foreach (var s_Superbundle in s_Content.Superbundles)
        {
            // Without its own toc or a part's, the superbundle isn't installed
            var s_Layouts = s_Parts[s_Superbundle.Name].Prepend(s_Superbundle.Name + ".toc").Select(FindLayout).OfType<Func<SuperbundleLayout>>().ToArray();
            if (s_Layouts.Length > 0)
                AddSuperbundle(new SuperbundleEntry(s_Superbundle.Name, s_Layouts));
        }
    }

    /// <summary>The patch's catalogs first: of data in both, its copy is the one to read.</summary>
    private IEnumerable<string> FindCatalogs() => new[] { "Patch", "Data" }.Select(p_Folder => Path.Join(m_GamePath, p_Folder)).Where(Directory.Exists)
        .SelectMany(p_Folder => Directory.EnumerateFiles(p_Folder, "cas.cat", SearchOption.AllDirectories).Order(StringComparer.Ordinal));

    /// <summary>What reads a toc of the game and its patch; none if neither has it.</summary>
    private Func<SuperbundleLayout>? FindLayout(string p_Toc)
    {
        var s_Base = Path.Join(m_GamePath, "Data", p_Toc);
        var s_Patch = Path.Join(m_GamePath, "Patch", p_Toc);

        return (File.Exists(s_Base), File.Exists(s_Patch)) switch
        {
            (true, true) => () => new TocLayout(new TocLayout(s_Base, m_Storage), new TocLayout(s_Patch, m_Storage)),
            (true, false) => () => new TocLayout(s_Base, m_Storage),
            (false, true) => () => new TocLayout(s_Patch, m_Storage),
            _ => null,
        };
    }

    /// <summary>A superbundle's name without the folder of its platform (<c>Win32/</c>), which an install package's folder is already in.</summary>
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
                // Parts of a superbundle repeat each other's chunks
                foreach (var (s_Id, s_Location) in s_Superbundle.Layouts.SelectMany(p_Layout => p_Layout.Chunks).DistinctBy(p_Chunk => p_Chunk.Id))
                    m_Mounted.AddChunk(s_Id, new ChunkVariant(new StoredEntry(s_Location, null, null), s_Superbundle.Name, null));

                foreach (var s_Bundle in s_Superbundle.Bundles)
                    m_Bundles.TryAdd(s_Bundle.Name.ToLowerInvariant(), (s_Bundle, s_Superbundle));

                s_Superbundle.Mounted = true;
            }
        }

        if (p_AutoMount)
        {
            // Read side by side, then mounted in the toc's order, which an object's variants keep
            foreach (var s_Manifest in s_Superbundle.Bundles.Where(p_Bundle => p_Bundle.IsInstalled).AsParallel().AsOrdered().Select(p_Bundle => GetManifest(p_Bundle.Name)!))
                MountManifest(s_Manifest);
        }

        var s_Name = m_Mounted.MarkSuperbundleMounted(s_Superbundle.Name);
        Mounted?.Invoke(this, new MountedEventArgs(MountKind.Superbundle, s_Name));
    });

    public Task MountStandaloneSuperbundle(string p_Name, string p_Path, bool p_AutoMount)
    {
        if (string.IsNullOrWhiteSpace(p_Name))
            throw new ArgumentException("Superbundle name cannot be empty.", nameof(p_Name));

        var s_TocPath = Path.ChangeExtension(p_Path, ".toc");
        if (!File.Exists(s_TocPath))
            throw new ArgumentException("The specified superbundle does not exist.", nameof(p_Path));

        AddSuperbundle(new SuperbundleEntry(p_Name, [() => new TocLayout(s_TocPath, m_Storage)]));
        return MountSuperbundle(p_Name, p_AutoMount);
    }

    public Task MountBundle(string p_Bundle) => Task.Run(() => MountManifest(GetManifest(p_Bundle)
        ?? throw new ArgumentException($"Could not find a bundle to mount with the provided name '{p_Bundle}'.", nameof(p_Bundle))));

    /// <summary>A bundle's manifest, read once; none if no mounted superbundle has the bundle.</summary>
    private BundleManifest? GetManifest(string p_Bundle)
    {
        var s_Name = p_Bundle.ToLowerInvariant();

        return m_Bundles.TryGetValue(s_Name, out var s_Bundle)
            ? m_Manifests.GetOrAdd(s_Name, _ => new Lazy<BundleManifest>(() => new BundleManifest(s_Bundle.Info, s_Bundle.Superbundle.Name, m_Entries))).Value
            : null;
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
            var s_Variant = new ObjectVariant(s_Entry, p_Manifest.Superbundle, p_Manifest.Name);

            if (p_Manifest.Header.IsDbx)
            {
                m_Mounted.AddDbxPartition(s_Entry.Name, s_Variant);
                continue;
            }

            // Every copy of a partition has the same GUID
            if (!m_Mounted.TryGetPartition(s_Entry.Name, out _))
                m_PendingPartitionGuids.Enqueue((s_Entry.Name.ToLowerInvariant(), s_Variant));

            m_Mounted.AddEbxPartition(s_Entry.Name, s_Variant);
        }

        foreach (var s_Entry in p_Manifest.Resources)
        {
            m_Mounted.AddResource(s_Entry.Name, new ResourceVariant(s_Entry, p_Manifest.Superbundle, p_Manifest.Name), s_Entry.Id.Id != 0 ? s_Entry.Id : null);
        }

        foreach (var s_Entry in p_Manifest.Chunks)
            m_Mounted.AddChunk(s_Entry.Id, new ChunkVariant(s_Entry, p_Manifest.Superbundle, p_Manifest.Name));

        var s_Name = m_Mounted.MarkBundleMounted(p_Manifest.Name);
        Mounted?.Invoke(this, new MountedEventArgs(MountKind.Bundle, s_Name));
    }

    public IEnumerable<string> GetMountedSuperbundles() => m_Mounted.GetMountedSuperbundles();
    public IEnumerable<string> GetMountedBundles() => m_Mounted.GetMountedBundles();
    public IEnumerable<string> GetAvailableBundles() => m_Bundles.Keys;

    public IEnumerable<string> GetBundlesInSuperbundle(string p_Superbundle) => GetSuperbundle(p_Superbundle).Bundles.Select(p_Bundle => p_Bundle.Name.ToLowerInvariant());

    public string GetSuperbundleOriginalName(string p_Superbundle) => GetSuperbundle(p_Superbundle).OriginalName;

    public string GetBundleOriginalName(string p_Superbundle, string p_Bundle) =>
        m_Bundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_Bundle) ? s_Bundle.Info.Name : p_Bundle;

    public IEnumerable<GUID> GetChunksInSuperbundle(string p_Superbundle) =>
        GetSuperbundle(p_Superbundle).Layouts.SelectMany(p_Layout => p_Layout.Chunks).Select(p_Chunk => p_Chunk.Id).Distinct();

    public IEnumerable<string> GetPartitionsInBundle(string p_Bundle) => GetPartitionNames(p_Bundle, false);
    public IEnumerable<string> GetDbxPartitionsInBundle(string p_Bundle) => GetPartitionNames(p_Bundle, true);

    private IEnumerable<string> GetPartitionNames(string p_Bundle, bool p_Dbx) =>
        GetManifest(p_Bundle) is { } s_Manifest && s_Manifest.Header.IsDbx == p_Dbx ? s_Manifest.Partitions.Select(p_Entry => p_Entry.Name) : [];

    public IEnumerable<(string Name, ResourceType ResourceType)> GetResourcesInBundle(string p_Bundle) =>
        GetManifest(p_Bundle)?.Resources.Select(p_Entry => (p_Entry.Name, p_Entry.Type)) ?? [];

    public IEnumerable<GUID> GetChunksInBundle(string p_Bundle) => GetManifest(p_Bundle)?.Chunks.Select(p_Entry => p_Entry.Id) ?? [];

    public IEnumerable<(GUID Guid, int AssetNameHash)> GetChunksWithHashInBundle(string p_Bundle) =>
        GetManifest(p_Bundle)?.Chunks.Where(p_Entry => p_Entry.Meta.AssetNameHash != null).Select(p_Entry => (p_Entry.Id, p_Entry.Meta.AssetNameHash!.Value)) ?? [];

    public bool TryGetPartition(string p_Path, [NotNullWhen(true)] out IMountedObject? p_Partition) => m_Mounted.TryGetPartition(p_Path, out p_Partition);

    public bool TryGetPartitionByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject? p_Partition) =>
        m_Mounted.TryGetPartitionByHashLower(p_Hash, out p_Partition);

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
            var s_Pending = new List<(string Name, IObjectVariant Variant)>();
            while (m_PendingPartitionGuids.TryDequeue(out var s_Partition))
                s_Pending.Add(s_Partition);

            Parallel.ForEach(s_Pending, p_Partition =>
            {
                try
                {
                    m_PartitionGuids[PartitionGuidReader.Read(p_Partition.Variant)] = p_Partition.Name;
                }
                catch (Exception s_Exception)
                {
                    Debug.WriteLine($"Could not read the partition GUID of {p_Partition.Name}: {s_Exception.Message}");
                }
            });
        }
    }

    public bool TryGetResource(string p_Path, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource) => m_Mounted.TryGetResource(p_Path, out p_Resource);

    public bool TryGetResource(ResourceRef p_Ref, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource) => m_Mounted.TryGetResource(p_Ref, out p_Resource);

    public bool TryGetResourceByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource) =>
        m_Mounted.TryGetResourceByHashLower(p_Hash, out p_Resource);

    public bool TryGetChunk(GUID p_GUID, [NotNullWhen(true)] out IMountedObject<IChunkVariant>? p_Chunk) => m_Mounted.TryGetChunk(p_GUID, out p_Chunk);

    public IReadOnlyDictionary<string, IMountedObject> GetPartitions() => m_Mounted.EbxPartitions;
    public IReadOnlyDictionary<string, IMountedObject> GetDbxPartitions() => m_Mounted.DbxPartitions;
    public IReadOnlyDictionary<string, IMountedObject<IResourceVariant>> GetResources() => m_Mounted.Resources;
    public IReadOnlyDictionary<GUID, IMountedObject<IChunkVariant>> GetChunks() => m_Mounted.Chunks;
}
