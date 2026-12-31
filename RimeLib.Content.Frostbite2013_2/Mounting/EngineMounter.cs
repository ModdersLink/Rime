using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2013_2.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Content.Frostbite2_0.Frostbite.Chunks;
using RimeLib.Content.Frostbite2_0.Frostbite.Sb;
using RimeLib.Content.Frostbite2_0.Mounting;
using RimeLib.Content.Frostbite2013_2.IO;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using CasChunkEntry = RimeLib.Content.Frostbite2013_2.Frostbite.Chunks.CasChunkEntry;
using PackageManifest = RimeLib.Content.Frostbite2_0.Frostbite.PackageManifest;
using SbChunkEntry = RimeLib.Content.Frostbite2013_2.Frostbite.Chunks.SbChunkEntry;

namespace RimeLib.Content.Frostbite2013_2.Mounting;

public class EngineMounter : IEngineMounter
{
    protected string m_GamePath = "";
    private EngineType m_Engine = EngineType.Frostbite2013_2;
    
    protected PackageManifest? m_AuthoritativePackage;
    protected List<PackageManifest> m_Packages = new List<PackageManifest>();
    
    protected List<SuperbundleEntry> m_Superbundles = new List<SuperbundleEntry>();
    protected Catalog? m_Catalog;

    protected ConcurrentDictionary<GUID, ChunkEntry> m_Chunks = new();
    protected ConcurrentDictionary<string, BundleManifest> m_Bundles = new();
    protected ConcurrentDictionary<string, CasBundleEntry> m_CasBundles = new();

    private readonly MountedContentIndex m_Mounted = new();
    private readonly ConcurrentDictionary<GUID, string> m_MountedEbxPartitionsGuids = new();

    // Partitions mounted since the GUID index was last brought up to date. Reading a partition's GUID
    // means opening and decompressing its ebx, so it happens the first time something looks a
    // partition up by GUID, not while mounting.
    private readonly ConcurrentQueue<(IObjectVariant Variant, string Name)> m_PendingPartitionGuids = new();
    private readonly object m_PartitionGuidsLock = new();

    public async Task Mount(string p_GamePath, bool p_AutoMount, EngineType p_Type)
    {
        // TODO: Remove this. It's just here to get rid of compiler errors.
        await Task.Delay(0);

        m_GamePath = p_GamePath;
        m_Engine = p_Type;

        // Discover game packages.
        DiscoverPackages();

        // Parse catalogs.
        ParseCatalogs();

        // Discover superbundles.
        DiscoverSuperbundles();

        // Parse superbundles.
        // Do this only when in "automount" mode.
        if (p_AutoMount)
            ParseSuperbundles();
    }

    /// <summary>The cas catalogs (the patch's authoritative), for reading stored payloads.</summary>
    public Catalog? Catalog => m_Catalog;

    /// <summary>A bundle from a cas superbundle, by name (any case).</summary>
    public bool TryGetCasBundle(string p_Name, [NotNullWhen(true)] out CasBundleEntry? p_Bundle) =>
        m_CasBundles.TryGetValue(p_Name.ToLowerInvariant(), out p_Bundle);

    /// <summary>A bundle stored in a non-cas superbundle, by name (any case).</summary>
    public bool TryGetEmbeddedBundle(string p_Name, [NotNullWhen(true)] out BundleManifest? p_Bundle) =>
        m_Bundles.TryGetValue(p_Name.ToLowerInvariant(), out p_Bundle);

    /// <summary>Every bundle of the cas superbundles.</summary>
    public IEnumerable<CasBundleEntry> CasBundles => m_CasBundles.Values;

    /// <summary>A superbundle chunk (listed in a toc, not in a bundle).</summary>
    public bool TryGetSuperbundleChunk(GUID p_Id, [NotNullWhen(true)] out ChunkEntry? p_Chunk)
    {
        if (m_Chunks.TryGetValue(p_Id, out p_Chunk)) return true;
        // toc chunks of superbundles mounted on their own (languages): only in the mounted chunk's variants
        p_Chunk = m_Mounted.TryGetChunk(p_Id, out var s_Mounted)
            ? s_Mounted.Variants.OfType<ObjectVariant>().Select(v => v.GetReadable()).OfType<ChunkEntry>().FirstOrDefault()
            : null;
        return p_Chunk != null;
    }

    public string GetGamePath()
    {
        return m_GamePath;
    }

    public EngineType GetEngineType()
    {
        return m_Engine;
    }

    public IEnumerable<string> GetAvailableSuperbundles()
    {
        foreach (var s_Superbundle in m_Superbundles)
            yield return s_Superbundle.Name;
    }

    public async Task MountSuperbundle(string p_Superbundle, bool p_AutoMount)
    {
        // TODO: Remove this. It's just here to get rid of compiler errors.
        await Task.Delay(0);

        // Check if we have this superbundle.
        var s_Superbundle = m_Superbundles.FirstOrDefault(p_Sb =>
            p_Sb.Name.Equals(p_Superbundle, StringComparison.InvariantCultureIgnoreCase));

        if (s_Superbundle == null)
            throw new ArgumentException($"Could not find a superbundle to mount with the provided name '{p_Superbundle}'.", nameof(p_Superbundle));

        // Now that we know that we do, let's mount it.
        ParseSuperbundle(s_Superbundle, p_AutoMount);

        MarkSuperbundleMounted(p_Superbundle);
    }

    public IEnumerable<string> GetMountedSuperbundles()
    {
        return m_Mounted.GetMountedSuperbundles();
    }

    public IEnumerable<string> GetAvailableBundles()
    {
        var s_Keys = new HashSet<string>();

        s_Keys.UnionWith(m_CasBundles.Keys);
        s_Keys.UnionWith(m_Bundles.Keys);

        return s_Keys;
    }

    public async Task MountBundle(string p_Bundle)
    {
        // TODO: Remove this. It's just here to get rid of compiler errors.
        await Task.Delay(0);

        // Check to see if this is a CAS bundle or an embedded bundle and mount it accordingly.
        if (m_CasBundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_CasBundle))
        {
            MountCasBundle(s_CasBundle);

            MarkBundleMounted(p_Bundle);

            return;
        }

        if (m_Bundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_EmbeddedBundle))
        {
            MountEmbeddedBundle(s_EmbeddedBundle);

            MarkBundleMounted(p_Bundle);

            return;
        }

        throw new ArgumentException($"Could not find a bundle to mount with the provided name '{p_Bundle}'.", nameof(p_Bundle));
    }

    public IEnumerable<string> GetMountedBundles()
    {
        return m_Mounted.GetMountedBundles();
    }

    /// <inheritdoc />
    public event EventHandler<MountedEventArgs>? Mounted;

    private void MarkBundleMounted(string p_Bundle)
    {
        var s_Name = m_Mounted.MarkBundleMounted(p_Bundle);
        Mounted?.Invoke(this, new MountedEventArgs(MountKind.Bundle, s_Name));
    }

    private void MarkSuperbundleMounted(string p_Superbundle)
    {
        var s_Name = m_Mounted.MarkSuperbundleMounted(p_Superbundle);
        Mounted?.Invoke(this, new MountedEventArgs(MountKind.Superbundle, s_Name));
    }

    /// <summary>A bundle by name (any case): from a cas superbundle where there is one, otherwise embedded in a superbundle.</summary>
    private IBundleContents? FindBundle(string p_Bundle)
    {
        var s_Name = p_Bundle.ToLowerInvariant();

        if (m_CasBundles.TryGetValue(s_Name, out var s_CasBundle))
            return s_CasBundle;

        return m_Bundles.TryGetValue(s_Name, out var s_Bundle) ? s_Bundle : null;
    }

    public IEnumerable<(string Name, ResourceType ResourceType)> GetResourcesInBundle(string p_Bundle)
    {
        return FindBundle(p_Bundle)?.ResourceNames ?? [];
    }

    public IEnumerable<GUID> GetChunksInSuperbundle(string p_Superbundle)
    {
        foreach (var s_Superbundle in m_Superbundles)
        {
            if (s_Superbundle.Name == p_Superbundle.ToLowerInvariant())
            {
                if (s_Superbundle.PatchToc != null)
                {
                    foreach (var s_ChunkInfo in s_Superbundle.PatchToc.Layout.Chunks)
                        yield return s_ChunkInfo.Id;
                }
                if (s_Superbundle.Toc != null)
                {
                    foreach (var s_ChunkInfo in s_Superbundle.Toc.Layout.Chunks)
                        yield return s_ChunkInfo.Id;
                }
            }
        }
    }

    public bool TryGetChunkMeta(string p_Bundle, int p_AssetNameHash, [NotNullWhen(true)] out DbObject? p_Meta)
    {
        p_Meta = null;
        IEnumerable<ChunkEntry.ChunkMetaEntry>? s_Table = null;
        if (m_CasBundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_CasBundle))
            s_Table = s_CasBundle.Current.ChunkMeta;
        else if (m_Bundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_Bundle))
            s_Table = s_Bundle.ChunkMetaEntries;
        var s_Entry = s_Table?.FirstOrDefault(p_E => p_E.AssetNameHash == p_AssetNameHash);
        if (s_Entry == null)
            return false;
        p_Meta = DbObjectConverter.ToDbObject(s_Entry);
        return true;
    }

    public IEnumerable<GUID> GetChunksInBundle(string p_Bundle)
    {
        return FindBundle(p_Bundle)?.ChunkIds ?? [];
    }

    public IEnumerable<(GUID Guid, int AssetNameHash)> GetChunksWithHashInBundle(string p_Bundle)
    {
        return FindBundle(p_Bundle)?.ChunkNameHashes ?? [];
    }

    public IEnumerable<string> GetPartitionsInBundle(string p_Bundle)
    {
        return FindBundle(p_Bundle)?.PartitionNames ?? [];
    }

    public bool TryGetResource(string p_Path, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource)
    {
        return m_Mounted.TryGetResource(p_Path, out p_Resource);
    }

    public bool TryGetResource(ResourceRef p_Ref, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource)
    {
        return m_Mounted.TryGetResource(p_Ref, out p_Resource);
    }

    public bool TryGetResourceByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource)
    {
        return m_Mounted.TryGetResourceByHashLower(p_Hash, out p_Resource);
    }

    public bool TryGetChunk(GUID p_GUID, [NotNullWhen(true)] out IMountedObject<IChunkVariant>? p_Chunk)
    {
        return m_Mounted.TryGetChunk(p_GUID, out p_Chunk);
    }

    public bool TryGetPartition(string p_Path, [NotNullWhen(true)] out IMountedObject? p_Partition)
    {
        return m_Mounted.TryGetPartition(p_Path, out p_Partition);
    }

    public bool TryGetPartitionByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject? p_Partition)
    {
        return m_Mounted.TryGetPartitionByHashLower(p_Hash, out p_Partition);
    }

    public bool TryGetPartitionByGuid(GUID p_GUID, [NotNullWhen(true)] out string? p_Name, [NotNullWhen(true)] out IMountedObject? p_Partition)
    {
        IndexPendingPartitionGuids();

        if (m_MountedEbxPartitionsGuids.TryGetValue(p_GUID, out p_Name))
            return TryGetPartition(p_Name, out p_Partition);

        p_Partition = null;
        return false;
    }

    /// <summary>The sha1 a partition's payload is named by, where its readable has one.</summary>
    private static Sha1? PayloadHash(IObjectVariant p_Variant)
    {
        var s_Hash = (p_Variant as ObjectVariant)?.GetReadable() switch
        {
            CatalogReadable s_Catalog => s_Catalog.PayloadHash,
            // Inline data is not named by a catalog entry, and its entry's sha1 can be empty: its own bytes are.
            InlineReadable s_Inline => Sha1.FromData(s_Inline.GetCompressedData()),
            // A noncas bundle's partition, delta-patched ones included: the most expensive to read for the GUID.
            EbxEntry s_Ebx => s_Ebx.Hash,
            _ => null,
        };

        // An empty hash names no payload: every partition without one would share its GUID.
        return s_Hash == null || s_Hash.Hash.All(p_B => p_B == 0) ? null : s_Hash;
    }

    /// <summary>
    /// Reads the GUIDs of partitions mounted since the last call into the GUID index.
    /// </summary>
    private void IndexPendingPartitionGuids()
    {
        if (m_PendingPartitionGuids.IsEmpty)
            return;

        lock (m_PartitionGuidsLock)
        {
            // They stay queued until they are indexed: a thread that finds the queue empty reads the index without waiting.
            var s_Pending = m_PendingPartitionGuids.ToList();

            // One read per partition (a partition ships in many bundles, every copy with the same header): the cas
            // copy where there is one, read directly rather than replayed from a patched superbundle. Kept in mount
            // order (superbundles mounted in parallel queue theirs interleaved), so a GUID shared by two partitions
            // resolves to the one mounted last.
            var s_Last = new Dictionary<string, int>(StringComparer.Ordinal);
            var s_Best = new Dictionary<string, IObjectVariant>(StringComparer.Ordinal);
            s_Pending = s_Pending.OrderBy(p_P => SuperbundleIndex(p_P.Variant)).ToList();
            for (var i = 0; i < s_Pending.Count; i++)
            {
                var (s_V, s_N) = s_Pending[i];
                s_Last[s_N] = i;
                if (!s_Best.TryGetValue(s_N, out var s_B) || (!s_B.Cas && s_V.Cas))
                    s_Best[s_N] = s_V;
            }

            var s_Order = s_Last.OrderBy(p_P => p_P.Value).Select(p_P => p_P.Key).ToList();
            var s_Guids = new GUID?[s_Order.Count];
            var s_Hashes = new Sha1?[s_Order.Count];

            // What an earlier run read, by the payload's sha1.
            var s_Cache = PartitionGuidCache.Load();
            Parallel.For(0, s_Order.Count, i =>
            {
                s_Hashes[i] = PayloadHash(s_Best[s_Order[i]]);
                if (s_Hashes[i] is { } s_Hash && s_Cache.TryGet(s_Order[i], s_Hash, out var s_Cached))
                    s_Guids[i] = s_Cached;
            });

            // A partition in a patched bundle is read out of the bundle rebuilt from its patch, and rebuilding it walks
            // the whole bundle. Rebuild each such bundle once and read all of its partitions from it.
            var s_Single = new List<int>();
            var s_ByBundle = new Dictionary<BundleManifest, List<(int Index, EbxEntry Entry)>>(ReferenceEqualityComparer.Instance);
            for (var i = 0; i < s_Order.Count; i++)
            {
                if (s_Guids[i] is not null)
                    continue;

                if ((s_Best[s_Order[i]] as ObjectVariant)?.GetReadable() is EbxEntry { IsPatched: true } s_Entry)
                {
                    if (!s_ByBundle.TryGetValue(s_Entry.ContainedBundle, out var s_Entries))
                        s_ByBundle[s_Entry.ContainedBundle] = s_Entries = new List<(int Index, EbxEntry Entry)>();
                    s_Entries.Add((i, s_Entry));
                }
                else
                {
                    s_Single.Add(i);
                }
            }

            var s_Read = 0;

            void Read(int i, Func<GUID> p_Read)
            {
                try
                {
                    s_Guids[i] = p_Read();
                    Interlocked.Increment(ref s_Read);
                    if (s_Hashes[i] is { } s_Hash)
                        s_Cache.Add(s_Order[i], s_Hash, s_Guids[i]!);
                }
                catch (Exception s_Exception)
                {
                    Debug.WriteLine($"Could not read the partition GUID of {s_Order[i]}: {s_Exception.Message}");
                }
            }

            // Read in parallel, the biggest bundles first, so one is not left running alone at the end.
            var s_Bundles = s_ByBundle.Values.OrderByDescending(p_E => p_E.Count).ToList();
            Parallel.ForEach(Partitioner.Create(s_Bundles, EnumerablePartitionerOptions.NoBuffering), s_Entries =>
            {
                RimePatchReader s_Bundle;
                try
                {
                    s_Bundle = s_Entries[0].Entry.OpenPatchedBundle();
                }
                catch (Exception s_Exception)
                {
                    Debug.WriteLine($"Could not open the patched bundle {s_Entries[0].Entry.ContainedBundle.ContainedBundle.Id}: {s_Exception.Message}");
                    return;
                }

                using (s_Bundle)
                {
                    foreach (var (s_Index, s_Entry) in s_Entries)
                        Read(s_Index, () =>
                        {
                            using var s_Reader = s_Entry.GetReader(s_Bundle);
                            return EbxFile.ReadPartitionGuid(s_Reader);
                        });
                }
            });

            Parallel.ForEach(s_Single, i => Read(i, () => EbxFile.ReadPartitionGuid(s_Best[s_Order[i]])));

            if (s_Read > 0)
                s_Cache.Save();

            // Then applied in mount order.
            for (var i = 0; i < s_Order.Count; i++)
            {
                if (s_Guids[i] is { } s_Guid)
                    m_MountedEbxPartitionsGuids[s_Guid] = s_Order[i];
            }

            for (var i = 0; i < s_Pending.Count; i++)
                m_PendingPartitionGuids.TryDequeue(out _);
        }
    }

    public IReadOnlyDictionary<string, IMountedObject<IResourceVariant>> GetResources()
    {
        return m_Mounted.Resources;
    }

    public IReadOnlyDictionary<GUID, IMountedObject<IChunkVariant>> GetChunks()
    {
        return m_Mounted.Chunks;
    }

    public IReadOnlyDictionary<string, IMountedObject> GetPartitions()
    {
        return m_Mounted.EbxPartitions;
    }

    public IReadOnlyDictionary<string, IMountedObject>  GetDbxPartitions()
    {
        return m_Mounted.DbxPartitions;
    }

    public IEnumerable<string> GetBundlesInSuperbundle(string p_Superbundle)
    {
        // Check if we have this superbundle.
        var s_Superbundle = m_Superbundles.FirstOrDefault(p_Sb =>
            p_Sb.Name.Equals(p_Superbundle, StringComparison.InvariantCultureIgnoreCase));

        if (s_Superbundle == null)
            throw new ArgumentException($"Could not find a superbundle with the provided name '{p_Superbundle}'.", nameof(p_Superbundle));

        var s_Bundles = new HashSet<string>();

        foreach (var s_Bundle in s_Superbundle.Toc.Layout.Bundles)
            s_Bundles.Add(s_Bundle.Id.ToLowerInvariant());

        if (s_Superbundle.PatchToc != null)
        {
            foreach (var s_Bundle in s_Superbundle.PatchToc.Layout.Bundles)
                s_Bundles.Add(s_Bundle.Id.ToLowerInvariant());
        }

        return s_Bundles;
    }

    public async Task MountStandaloneSuperbundle(string p_Name, string p_Path, bool p_AutoMount)
    {
        if (string.IsNullOrWhiteSpace(p_Name))
            throw new ArgumentException("Superbundle name cannot be empty.", nameof(p_Name));

        if (!p_Path.EndsWith(".sb"))
            throw new ArgumentException("Superbundle file must have a '.sb' extension.", nameof(p_Path));

        if (!File.Exists(p_Path))
            throw new ArgumentException("The specified superbundle file does not exist.", nameof(p_Path));

        var s_TocPath = p_Path.Replace(".sb", ".toc");

        if (!File.Exists(s_TocPath))
            throw new Exception("Could not find corresponding toc file for superbundle.");

        TableOfContents<SuperbundleLayout> s_Toc;

        // Parse the superbundle layout.
        using (var s_Reader = new RimeReader(File.Open(s_TocPath, FileMode.Open, FileAccess.Read, FileShare.Read)))
            s_Toc = new TableOfContents<SuperbundleLayout>(s_Reader);

        // Create a superbundle entry for this superbundle.
        var s_SbEntry = new SuperbundleEntry(p_Name.ToLowerInvariant(), p_Path.Replace(".sb", ""), s_Toc);

        // Add to the list of discovered superbundles.
        m_Superbundles.Add(s_SbEntry);

        await MountSuperbundle(p_Name, p_AutoMount);
    }

    protected string GetMainPackagePath()
    {
        return Path.Join(m_GamePath, "Data");
    }

    protected string GetPackagePath(PackageManifest p_Manifest)
    {
        return Path.Join(Path.GetDirectoryName(p_Manifest.Path), "Data");
    }

    /// <summary>The folder with the content of the game's patch, null without one.</summary>
    protected virtual string? GetPatchPath()
    {
        return m_AuthoritativePackage == null ? null : GetPackagePath(m_AuthoritativePackage);
    }

    protected void DiscoverPackages()
    {
        var s_UpdateDir = Path.Join(m_GamePath, "Update");

        // Check if we have an Update folder.
        if (!Directory.Exists(s_UpdateDir))
            return;

        foreach (var s_Directory in Directory.EnumerateDirectories(s_UpdateDir))
        {
            // Look for a package manifest in this directory.
            var s_ManifestPath = Path.Join(s_Directory, "package.mft");

            if (!File.Exists(s_ManifestPath))
                continue;

            // Parse the manifest!
            var s_Manifest = new PackageManifest(s_ManifestPath);

            // Store the authoritative package separately.
            if (s_Manifest.Authoritative)
            {
                m_AuthoritativePackage = m_AuthoritativePackage == null ? s_Manifest : SamePackage(m_AuthoritativePackage, s_Manifest);
                continue;
            }

            // Add the package to the list.
            m_Packages.Add(s_Manifest);
        }

        // Sort the manifests based on mount order.
        m_Packages.Sort((p_Left, p_Right) => p_Left.MountOrder.CompareTo(p_Right.MountOrder));
        
        // Make sure version requirements are satisfied.
        foreach (var s_Manifest in m_Packages)
        {
            if (s_Manifest.RequireVersion <= 0) 
                continue;

            if (m_AuthoritativePackage == null)
                throw new Exception($"Package '{s_Manifest.Name}' requires an authoritative package, but one is not found.");

            if (m_AuthoritativePackage.Version < s_Manifest.RequireVersion)
                throw new Exception($"Package '{s_Manifest.Name}' requires authoritative package with version {s_Manifest.RequireVersion} but we have version {m_AuthoritativePackage.Version}.");
        }
    }

    /// <summary>
    /// The one to mount of two copies of the same authoritative package: the one in the folder named after it. The other
    /// is a copy set aside under another name (Update\Patch beside a renamed one the game was repaired over).
    /// </summary>
    private static PackageManifest SamePackage(PackageManifest p_First, PackageManifest p_Second)
    {
        static bool InOwnFolder(PackageManifest p_Manifest) =>
            string.Equals(Path.GetFileName(Path.GetDirectoryName(p_Manifest.Path)), p_Manifest.Name, StringComparison.OrdinalIgnoreCase);

        if (!string.Equals(p_First.Name, p_Second.Name, StringComparison.OrdinalIgnoreCase) || InOwnFolder(p_First) == InOwnFolder(p_Second))
            throw new Exception($"Found more than one authoritative package for the game: '{p_First.Path}' and '{p_Second.Path}'.");

        return InOwnFolder(p_First) ? p_First : p_Second;
    }

    protected virtual void ParseCatalogs()
    {
        // Parse the main catalog.
        var s_MainCatalogPath = Path.Join(GetMainPackagePath(), "cas.cat");

        if (!File.Exists(s_MainCatalogPath))
            return;

        m_Catalog = new Catalog(s_MainCatalogPath);

        // If the game is patched then parse the catalog of the patch too.
        if (GetPatchPath() is not { } s_PatchPath)
            return;

        var s_PatchCatalogPath = Path.Join(s_PatchPath, "cas.cat");

        if (File.Exists(s_PatchCatalogPath))
            m_Catalog.AuthoritativeCatalog = new Catalog(s_PatchCatalogPath);
    }

    protected void DiscoverSuperbundles()
    {
        // Parse the content manifest.
        var s_PatchPath = GetPatchPath();
        var s_ContentManifestPath = Path.Join(s_PatchPath ?? GetMainPackagePath(), "layout.toc");

        if (!File.Exists(s_ContentManifestPath))
            throw new Exception("Could not find content manifest (layout.toc).");

        using var s_ContentManifestReader = new RimeReader(File.Open(s_ContentManifestPath, FileMode.Open, FileAccess.Read, FileShare.Read));
        var s_ManifestToc = new TableOfContents<ContentManifest>(s_ContentManifestReader);
        var s_ContentManifest = s_ManifestToc.Layout;

        foreach (var s_Sb in s_ContentManifest.Superbundles)
        {
            var s_SbPath = "";
            PackageManifest? s_ContainedPackage = null;

            // First check if this exists in the main package.
            if (File.Exists(Path.Join(GetMainPackagePath(), s_Sb.Name + ".toc")))
            {
                s_SbPath = Path.Join(GetMainPackagePath(), s_Sb.Name);
            }
            else
            {
                // Check all the packages if it doesn't.
                foreach (var s_Package in m_Packages)
                {
                    if (!File.Exists(Path.Join(GetPackagePath(s_Package), s_Sb.Name + ".toc")))
                        continue;

                    // Found it!
                    s_SbPath = Path.Join(GetPackagePath(s_Package), s_Sb.Name);
                    s_ContainedPackage = s_Package;
                    break;
                }
            }

            // Skip if we didn't find this superbundle.
            if (string.IsNullOrWhiteSpace(s_SbPath))
            {
                Debug.WriteLine($"Superbundle '{s_Sb.Name}' was listed in content manifest but could not be found.");
                continue;
            }

            TableOfContents<SuperbundleLayout> s_Toc;
            
            // Parse the superbundle layout.
            using (var s_Reader = new RimeReader(File.Open(s_SbPath + ".toc", FileMode.Open, FileAccess.Read, FileShare.Read)))
                s_Toc = new TableOfContents<SuperbundleLayout>(s_Reader);

            // Create a superbundle entry for this superbundle.
            var s_SbEntry = new SuperbundleEntry(s_Sb.Name.ToLowerInvariant(), s_SbPath, s_Toc)
            {
                ContainedPackage = s_ContainedPackage,
            };

            // If the game is patched then check if there's a patched sb.
            if (s_PatchPath != null && File.Exists(Path.Join(s_PatchPath, s_Sb.Name + ".toc")))
            {
                s_SbEntry.PatchPath = Path.Join(s_PatchPath, s_Sb.Name);

                // Parse the patched superbundle layout.
                using var s_Reader = new RimeReader(File.Open(s_SbEntry.PatchPath + ".toc", FileMode.Open, FileAccess.Read, FileShare.Read));
                s_SbEntry.PatchToc = new TableOfContents<SuperbundleLayout>(s_Reader);
            }

            // Add to the list of discovered superbundles.
            m_Superbundles.Add(s_SbEntry);
        }
    }

    protected void ProcessChunk(ChunkInfo p_Chunk, SuperbundleEntry p_SbEntry, bool p_Patch)
    {
        ChunkEntry s_ChunkEntry;

        if (p_Chunk.Sha1 != null)
        {
            // If there's a SHA1 specified then this is a cas-backed chunk.
            if (m_Catalog == null)
                throw new Exception("Found a cas chunk entry but the game has no catalog!");

            s_ChunkEntry = new CasChunkEntry(p_Chunk.Id, p_Chunk.Sha1, m_Catalog);
        }
        else
        {
            // Otherwise, it's an sb-backed chunk.
            s_ChunkEntry = new SbChunkEntry(p_Chunk.Id, p_Chunk.Offset!.Value, p_Chunk.Size!.Value, p_SbEntry, p_Patch);
        }

        // Add to list of chunks.
        // TODO: Remove this.
        m_Chunks.AddOrUpdate(s_ChunkEntry.Id, s_ChunkEntry, (p_Key, p_Old) => s_ChunkEntry);

        // Mount.
        m_Mounted.SetSuperbundleChunk(s_ChunkEntry.Id, new ChunkVariant(s_ChunkEntry, 0, null, null, p_SbEntry.Name, null), p_SbEntry.Name);
    }

    protected void ParseSuperbundles()
    {
        Parallel.ForEach(m_Superbundles, p_Superbundle => ParseSuperbundle(p_Superbundle, true));

        // In their order, so that what is kept for a game as mounted is found again.
        foreach (var s_Superbundle in m_Superbundles)
            MarkSuperbundleMounted(s_Superbundle.Name);

        // Superbundles finish in any order, and content in several of them gets its variants in the
        // order they finished. Put everything in superbundle order, as parsing them one after
        // another would, so the first variant is the same on every mount.
        m_Mounted.SortVariants(SuperbundleIndex);
        m_Mounted.OrderMountedSuperbundles(m_Superbundles.Select(p_S => p_S.Name));
    }

    private Dictionary<string, int>? m_SuperbundleIndices;

    /// <summary>The position of a variant's superbundle in the game's superbundle list.</summary>
    private int SuperbundleIndex(IObjectVariant p_Variant)
    {
        m_SuperbundleIndices ??= m_Superbundles.Select((p_S, i) => (p_S.Name, i))
            .GroupBy(p_P => p_P.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(p_G => p_G.Key, p_G => p_G.First().i, StringComparer.OrdinalIgnoreCase);
        return m_SuperbundleIndices.TryGetValue(p_Variant.GetContainedSuperbundle() ?? "", out var s_Index) ? s_Index : int.MaxValue;
    }

    protected void ParseSuperbundle(SuperbundleEntry p_Superbundle, bool p_AutoMount)
    {
        Debug.WriteLine($"Parsing superbundle {p_Superbundle.Name}");

        // Parse any chunks first.
        foreach (var s_Chunk in p_Superbundle.Toc.Layout.Chunks)
            ProcessChunk(s_Chunk, p_Superbundle, false);
            
        // If we have a patch toc process the chunks for that too.
        if (p_Superbundle.PatchToc != null)
            foreach (var s_Chunk in p_Superbundle.PatchToc.Layout.Chunks)
                ProcessChunk(s_Chunk, p_Superbundle, true);

        // Now it's time to parse bundles, oh boy!
        ParseBundles(p_Superbundle, p_Superbundle.Toc.Layout, p_Superbundle.PatchToc?.Layout, p_AutoMount);
    }

    protected void ParseCasBundle(RimeReader p_Reader, BundleInfo p_BundleInfo, SuperbundleEntry p_Superbundle, bool p_AutoMount)
    {
        // TODO: Use a limited reader.
        p_Reader.Seek(p_BundleInfo.Offset, SeekOrigin.Begin);

        var (s_Bundle, _) = DbObjectConverter.FromDbObjectReader<CasBundle>(p_Reader, p_BundleInfo.Size);
        var s_BundleEntry = new CasBundleEntry(s_Bundle, p_Superbundle);

        m_CasBundles.AddOrUpdate(p_BundleInfo.Id.ToLowerInvariant(), s_BundleEntry, (p_Key, p_Prev) =>
        {
            // TODO: Exception?
            Debug.WriteLine($"Replacing previous cas bundle {p_BundleInfo.Id}");
            return s_BundleEntry;
        });

        // Don't do if automount isn't on.
        if (p_AutoMount && !MountCasBundle(s_BundleEntry)) 
            throw new Exception($"Failed to mount bundle '{s_Bundle.Path}'.");
        if (p_AutoMount)
            MarkBundleMounted(p_BundleInfo.Id);
    }
    
    protected void ParseDeltaCasBundle(RimeReader p_BaseReader, RimeReader p_PatchReader, 
        BundleInfo p_BaseBundle, BundleInfo p_PatchBundle, SuperbundleEntry p_Superbundle, bool p_AutoMount)
    {
        p_BaseReader.Seek(p_BaseBundle.Offset, SeekOrigin.Begin);
        p_PatchReader.Seek(p_PatchBundle.Offset, SeekOrigin.Begin);

        var (s_PatchBundleDb, _) = DbObjectConverter.FromDbObjectReader<CasBundle>(p_PatchReader, p_PatchBundle.Size);

        CasBundleEntry s_BundleEntry;
        if (p_BaseBundle.Size > 0)
        {
            var (s_BaseBundleDb, _) = DbObjectConverter.FromDbObjectReader<CasBundle>(p_BaseReader, p_BaseBundle.Size);
            s_BundleEntry = new CasBundleEntry(s_BaseBundleDb, s_PatchBundleDb, p_Superbundle);
        }
        else
        {
            s_BundleEntry = new CasBundleEntry(s_PatchBundleDb, p_Superbundle);
        }

        m_CasBundles.AddOrUpdate(p_BaseBundle.Id.ToLowerInvariant(), s_BundleEntry, (p_Key, p_Prev) =>
        {
            // TODO: Exception?
            Debug.WriteLine($"Replacing previous cas bundle {p_BaseBundle.Id}");
            return s_BundleEntry;
        });

        // Don't do if automount isn't on.
        if (p_AutoMount && !MountCasBundle(s_BundleEntry)) 
            throw new Exception($"Failed to mount bundle '{s_PatchBundleDb.Path}'.");
        if (p_AutoMount)
            MarkBundleMounted(p_BaseBundle.Id);
        

    }
    
    protected void ParseBundle(RimeReader p_Reader, BundleInfo p_BundleInfo, SuperbundleEntry p_Superbundle, bool p_InUpdate, bool p_AutoMount)
    {
        // TODO: Use a limited reader.
        p_Reader.Seek(p_BundleInfo.Offset, SeekOrigin.Begin);
        var s_Reader = new LimitedRimeReader(p_Reader, p_BundleInfo.Size);
        
        
        var s_Manifest = new BundleManifest(s_Reader, p_Superbundle, p_BundleInfo, p_InUpdate);

        m_Bundles.AddOrUpdate(p_BundleInfo.Id.ToLowerInvariant(), s_Manifest, (p_Key, p_Prev) =>
        {
            // TODO: Exception?
            Debug.WriteLine($"Replacing previous embedded bundle {p_BundleInfo.Id}");
            return s_Manifest;
        });

        // Don't do if automount isn't on.
        if (p_AutoMount && !MountEmbeddedBundle(s_Manifest)) 
            throw new Exception($"Failed to mount embedded bundle '{p_BundleInfo.Id}'.");
        if (p_AutoMount)
            MarkBundleMounted(p_BundleInfo.Id);
    }

    protected void ParseDeltaBundle(RimeReader p_BaseReader, RimeReader p_PatchReader, 
        BundleInfo p_BaseBundle, BundleInfo p_PatchBundle, SuperbundleEntry p_Superbundle, bool p_AutoMount)
    {
        p_BaseReader.Seek(p_BaseBundle.Offset, SeekOrigin.Begin);
        p_PatchReader.Seek(p_PatchBundle.Offset, SeekOrigin.Begin);
        
        // ParseBundles owns the superbundle readers and reuses them for every bundle in the
        // superbundle, so these limited views must not own them.
        using var s_BaseReaderLimited = new LimitedRimeReader(p_BaseReader, p_BaseBundle.Size, false);
        using var s_PatchReaderLimited = new LimitedRimeReader(p_PatchReader, p_PatchBundle.Size, false);

        // Use a multiplexed reader to parse this manifest.
        using var s_PatchedReader = new RimePatchReader(s_BaseReaderLimited, s_PatchReaderLimited, Endianness.BigEndian, false);
        
        var s_Manifest = new BundleManifest(s_PatchedReader, p_Superbundle, p_BaseBundle, false, p_PatchBundle);

        m_Bundles.AddOrUpdate(p_BaseBundle.Id.ToLowerInvariant(), s_Manifest, (p_Key, p_Prev) =>
        {
            // TODO: Exception?
            Debug.WriteLine($"Replacing previous embedded bundle {p_BaseBundle.Id}");
            return s_Manifest;
        });

        // Don't do if automount isn't on.
        if (p_AutoMount && !MountEmbeddedBundle(s_Manifest)) 
            throw new Exception($"Failed to mount embedded delta bundle '{p_BaseBundle.Id}'.");
        if (p_AutoMount)
            MarkBundleMounted(p_BaseBundle.Id);
    }

    protected void ParseBundles(SuperbundleEntry p_Superbundle, SuperbundleLayout p_Toc, SuperbundleLayout? p_PatchToc, bool p_AutoMount)
    {
        // Figure out which endianness our readers should have.
        var s_Cas = (p_Toc.Cas.HasValue && p_Toc.Cas.Value);
        var s_Endianness = s_Cas ? Endianness.LittleEndian : Endianness.BigEndian;

        if (!File.Exists(p_Superbundle.Path + ".sb"))
            return;

        // Open up our superbundle readers.  
        using var s_Reader = new RimeReader(File.Open(p_Superbundle.Path + ".sb", FileMode.Open, FileAccess.Read, FileShare.Read), s_Endianness);
        // Anything below can throw, so the patch reader is scoped instead of disposed at the end.
        using var s_PatchReader = p_Superbundle.PatchPath != null
            ? new RimeReader(File.Open(p_Superbundle.PatchPath + ".sb", FileMode.Open, FileAccess.Read, FileShare.Read), s_Endianness)
            : null;

        var s_ParsedBundles = new HashSet<string>();

        // Go through the base bundles first.
        foreach (var s_Bundle in p_Toc.Bundles)
        {
            s_ParsedBundles.Add(s_Bundle.Id.ToLowerInvariant());
            
            

            // If we don't have a patched toc, or
            // if we do but don't have a corresponding bundle entry, or
            // if the base flag is set, then
            // parse straight away!
            if (p_PatchToc == null || !p_PatchToc.TryGetBundle(s_Bundle.Id, out var s_PatchBundle) || (s_PatchBundle!.Base.HasValue && s_PatchBundle.Base.Value))
            {
                if (s_Cas)
                {
                    ParseCasBundle(s_Reader, s_Bundle, p_Superbundle, p_AutoMount);
                    continue;
                }

                ParseBundle(s_Reader, s_Bundle, p_Superbundle, false, p_AutoMount);
                continue;
            }

            // If we do have a corresponding bundle entry, then figure out what to do with it.
            // If it's a delta entry then we have special handling for it.
            if (s_PatchBundle!.Delta.HasValue && s_PatchBundle!.Delta.Value)
            {
                if (s_Cas)
                {
                    ParseDeltaCasBundle(s_Reader, s_PatchReader!, s_Bundle, s_PatchBundle, p_Superbundle, p_AutoMount);
                    continue;
                }

                ParseDeltaBundle(s_Reader, s_PatchReader!, s_Bundle, s_PatchBundle, p_Superbundle, p_AutoMount);
                continue;
            }

            // If this wasn't a delta entry then parse as we normally would.
            if (s_Cas)
            {
                ParseCasBundle(s_PatchReader!, s_PatchBundle, p_Superbundle, p_AutoMount);
                continue;
            }

            ParseBundle(s_PatchReader!, s_PatchBundle, p_Superbundle, true, p_AutoMount);
        }
        
        // Now that we're done with the base bundles it's time to go over the patched ones.
        if (p_PatchToc != null)
        {
            foreach (var s_Bundle in p_PatchToc.Bundles)
            {                
                // We only care about bundles we haven't seen before.
                if (s_ParsedBundles.Contains(s_Bundle.Id.ToLowerInvariant()))
                    continue;

                if (s_Bundle.Delta.HasValue && s_Bundle.Delta.Value)
                {
                    Debug.WriteLine($"Found a delta bundle ({s_Bundle.Id}) without a base bundle entry. Treating as delta-only.");
                    // Use an empty stream as the base — valid when the delta uses only type-3/new-block instructions.
                    using var s_EmptyBase = new RimeReader(new MemoryStream(), s_Endianness);
                    var s_EmptyBundleInfo = new BundleInfo { Id = s_Bundle.Id, Offset = 0, Size = 0 };

                    if (p_PatchToc.Cas.HasValue && p_PatchToc.Cas.Value)
                        ParseDeltaCasBundle(s_EmptyBase, s_PatchReader!, s_EmptyBundleInfo, s_Bundle, p_Superbundle, p_AutoMount);
                    else
                        ParseDeltaBundle(s_EmptyBase, s_PatchReader!, s_EmptyBundleInfo, s_Bundle, p_Superbundle, p_AutoMount);

                    continue;
                }

                if (p_PatchToc.Cas.HasValue && p_PatchToc.Cas.Value)
                {
                    ParseCasBundle(s_PatchReader!, s_Bundle, p_Superbundle, p_AutoMount);
                    continue;
                }

                // If all is good, parse as we normally would.
                ParseBundle(s_PatchReader!, s_Bundle, p_Superbundle, true, p_AutoMount);
            }
        }
    }

    protected bool MountCasBundle(CasBundleEntry p_Bundle)
    {
        // A patched bundle is mounted from its patch listing only (see CasBundleEntry.Current);
        // patched entries read through CatalogReadable, which applies the cas delta.
        var s_Superbundle = p_Bundle.ContainedSuperbundle.Name;
        var s_Bundle = p_Bundle.Current.Path;

        foreach (var s_Resource in p_Bundle.Current.ResourceEntries)
        {
            var s_Readable = Readable(s_Resource.InlineData, s_Resource.Hash, s_Resource.OriginalSize != s_Resource.Size, s_Resource);
            var s_Variant = new ResourceVariant(s_Readable, (ResourceType) s_Resource.ResourceType, s_Resource.Meta, (ulong) s_Resource.ResourceIdInt,
                s_Superbundle, s_Bundle);

            m_Mounted.AddResource(s_Resource.Name, s_Variant, s_Resource.ResourceIdInt != 0 ? s_Resource.ResourceId : null);
        }

        for (var i = 0; i < p_Bundle.Current.ChunkEntries?.Length; i++)
        {
            var s_Chunk = p_Bundle.Current.ChunkEntries[i];
            ChunkEntry.ChunkMetaEntry? s_Meta = null;

            // If we have any meta, set it.
            if (p_Bundle.Current.ChunkMeta?.Length > i)
                s_Meta = p_Bundle.Current.ChunkMeta[i];

            var s_Readable = Readable(s_Chunk.InlineData, s_Chunk.Hash, s_Chunk.Id.HasCompressionFlag(), s_Chunk);
            m_Mounted.AddChunk(s_Chunk.Id, new ChunkVariant(s_Readable, s_Chunk.LogicalOffset, s_Chunk.LogicalSize, s_Meta, s_Superbundle, s_Bundle));
        }

        foreach (var s_Partition in p_Bundle.Current.EbxEntries)
        {
            var s_Readable = Readable(s_Partition.InlineData, s_Partition.Hash, s_Partition.OriginalSize != s_Partition.Size, s_Partition);
            var s_Variant = new ObjectVariant(s_Readable, s_Superbundle, s_Bundle);

            m_Mounted.AddEbxPartition(s_Partition.Name, s_Variant);
            m_PendingPartitionGuids.Enqueue((s_Variant, s_Partition.Name.ToLowerInvariant()));
        }

        for (int i = 0; i < p_Bundle.Current.DbxEntries?.Length; i++)
        {
            var s_Partition = p_Bundle.Current.DbxEntries[i];

            // Mount only available dbx
            if (m_Catalog is null || !m_Catalog.ContainsEntry(s_Partition.Hash))
                continue;

            var s_Readable = Readable(s_Partition.InlineData, s_Partition.Hash, s_Partition.OriginalSize != s_Partition.Size, s_Partition);
            m_Mounted.AddDbxPartition(s_Partition.Name, new ObjectVariant(s_Readable, s_Superbundle, s_Bundle));
        }

        return true;
    }

    /// <summary>A cas bundle entry's payload: stored in the bundle listing itself, or in the catalog by hash.</summary>
    private protected virtual IReadableObjectWithHash Readable(byte[]? p_InlineData, Sha1 p_Hash, bool p_Compressed, IPatchableEntry p_Entry)
    {
        if (p_InlineData != null)
            return new InlineReadable(p_InlineData, p_Hash, p_Compressed, p_Entry);

        return new CatalogReadable(m_Catalog!, p_Hash, p_Compressed, p_Entry);
    }

    protected bool MountEmbeddedBundle(BundleManifest p_Bundle)
    {
        var s_Superbundle = p_Bundle.ContainedSuperbundle.Name;
        var s_Bundle = p_Bundle.ContainedBundle.Id;

        foreach (var s_Resource in p_Bundle.Resources)
        {
            var s_Variant = new ResourceVariant(s_Resource, (ResourceType) s_Resource.ResourceType, s_Resource.ResourceMeta, s_Resource.ResourceId,
                s_Superbundle, s_Bundle);

            m_Mounted.AddResource(s_Resource.Name, s_Variant, null);
        }

        foreach (var s_Chunk in p_Bundle.Chunks)
            m_Mounted.AddChunk(s_Chunk.Id, new ChunkVariant(s_Chunk, s_Chunk.LogicalOffset, s_Chunk.LogicalSize, s_Chunk.Meta, s_Superbundle, s_Bundle));

        foreach (var s_Partition in p_Bundle.Ebx)
        {
            var s_Variant = new ObjectVariant(s_Partition, s_Superbundle, s_Bundle);

            if (p_Bundle.IsDbx)
            {
                m_Mounted.AddDbxPartition(s_Partition.Name, s_Variant);
                continue;
            }

            m_Mounted.AddEbxPartition(s_Partition.Name, s_Variant);
            m_PendingPartitionGuids.Enqueue((s_Variant, s_Partition.Name.ToLowerInvariant()));
        }

        return true;
    }

    public virtual EngineType[] GetSupportedEngines()
    {
        return new[] { EngineType.Frostbite2013_2, EngineType.Frostbite2014_1 };
    }
}