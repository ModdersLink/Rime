using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Content.Frostbite2_0.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Content.Frostbite2_0.Frostbite.Chunks;
using RimeLib.Content.Frostbite2_0.Frostbite.Sb;
using RimeLib.Content.Frostbite2_0.IO;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using PackageManifest = RimeLib.Content.Frostbite2_0.Frostbite.PackageManifest;

namespace RimeLib.Content.Frostbite2_0.Mounting
{
    public class EngineMounter : IEngineMounter, ICatalogProbe
    {
        private const string c_Platform = "Win32/";

        private Dictionary<GUID, SbChunkEntry>? m_GameChunks;

        private readonly ConcurrentDictionary<(string Superbundle, string Bundle), BundleManifest?> m_ReferencedBundles = new();

        protected string m_GamePath = "";
        
        protected PackageManifest? m_AuthoritativePackage;

        // The authoritative package whose layout.toc and catalog form the patch level, which the
        // engine reads before the base Data level.
        protected PackageManifest? m_PatchPackage;

        protected List<PackageManifest> m_Packages = new List<PackageManifest>();
        protected List<(PackageManifest Package, string Reason)> m_SkippedPackages = new List<(PackageManifest, string)>();

        // Superbundles in the content manifest that only a skipped package holds.
        protected Dictionary<string, (PackageManifest Package, string Reason)> m_SkippedSuperbundles = new(StringComparer.OrdinalIgnoreCase);

        protected List<SuperbundleEntry> m_Superbundles = new List<SuperbundleEntry>();
        protected Catalog? m_Catalog;

        protected ConcurrentDictionary<string, BundleManifest> m_Bundles = new();
        protected ConcurrentDictionary<string, CasBundleEntry> m_CasBundles = new();

        private LayeredDictionary<string, IMountedObject<IResourceVariant>> m_MountedResources = new();
        private ConcurrentDictionary<uint, string> m_MountedResourceLowerNameHashes = new();
        
        private LayeredDictionary<string, IMountedObject> m_MountedPartitions = new();

        // A cas bundle's dbx entries, the editor's text form of its EBX: kept so a rebuilt bundle can
        // list them as the game's does.
        private LayeredDictionary<string, IMountedObject> m_MountedDbx = new();
        private ConcurrentDictionary<uint, string> m_MountedPartitionsLowerNameHashes = new();
        private ConcurrentDictionary<GUID, string> m_MountedPartitionsGuids = new();

        // Partitions mounted since the GUID index was last brought up to date. Reading a partition's
        // GUID means opening and decompressing its ebx, so it happens the first time something looks a
        // partition up by GUID, not while mounting.
        private List<(IObjectVariant Variant, string Name, Sha1 Hash)> m_PendingPartitionGuids = new();
        private object m_PartitionGuidsLock = new();

        private LayeredDictionary<GUID, IMountedObject<IChunkVariant>> m_MountedChunks = new();

        private HashSet<string> m_MountedSuperbundles = new HashSet<string>();
        private HashSet<string> m_MountedBundles = new HashSet<string>();

        public async Task Mount(string p_GamePath, bool p_AutoMount, EngineType p_Type)
        {
            m_GamePath = p_GamePath;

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

        /// <inheritdoc />
        public IEngineMounter Copy()
        {
            IndexPendingPartitionGuids();

            var s_Copy = (EngineMounter)MemberwiseClone();
            s_Copy.Mounted = null;
            s_Copy.m_Superbundles = new(m_Superbundles);
            s_Copy.m_Bundles = new(m_Bundles);
            s_Copy.m_CasBundles = new(m_CasBundles);
            s_Copy.m_MountedResources = new(m_MountedResources, p_Object => p_Object.Own().Copy());
            s_Copy.m_MountedResourceLowerNameHashes = new(m_MountedResourceLowerNameHashes);
            s_Copy.m_MountedPartitions = new(m_MountedPartitions, p_Object => p_Object.Own().Copy());
            s_Copy.m_MountedDbx = new(m_MountedDbx, p_Object => p_Object.Own().Copy());
            s_Copy.m_MountedPartitionsLowerNameHashes = new(m_MountedPartitionsLowerNameHashes);
            s_Copy.m_MountedPartitionsGuids = new(m_MountedPartitionsGuids);
            s_Copy.m_PendingPartitionGuids = new();
            s_Copy.m_PartitionGuidsLock = new();
            s_Copy.m_MountedChunks = new(m_MountedChunks, p_Object => p_Object.Own().Copy());
            s_Copy.m_MountedSuperbundles = new(m_MountedSuperbundles);
            s_Copy.m_MountedBundles = new(m_MountedBundles);
            return s_Copy;
        }

        public string GetGamePath()
        {
            return m_GamePath;
        }

        public EngineType GetEngineType()
        {
            return EngineType.Frostbite2_0;
        }

        // Multiplayer levels load with these. Single player levels are not covered.
        public IEnumerable<string> GetSharedSuperbundles() => ["win32/globals", "win32/mpchunks"];

        public IEnumerable<string> GetAvailableSuperbundles()
        {
            foreach (var s_Superbundle in m_Superbundles)
                yield return s_Superbundle.Name;
        }

        private bool TryFindSuperbundle(string p_Name, [NotNullWhen(true)] out SuperbundleEntry? p_Superbundle)
        {
            p_Superbundle = m_Superbundles.FirstOrDefault(p_Sb =>
                p_Sb.Name.Equals(p_Name, StringComparison.OrdinalIgnoreCase));
            return p_Superbundle != null;
        }

        public async Task MountSuperbundle(string p_Superbundle, bool p_AutoMount)
        {
            // TODO: Remove this. It's just here to get rid of compiler errors.
            await Task.Delay(0);

            if (!TryFindSuperbundle(p_Superbundle, out var s_Superbundle))
            {
                if (m_SkippedSuperbundles.TryGetValue(p_Superbundle, out var s_Skipped))
                    throw new ArgumentException($"Superbundle '{p_Superbundle}' is in package '{s_Skipped.Package.Name}', which was not mounted: {s_Skipped.Reason}.", nameof(p_Superbundle));

                throw new ArgumentException($"Could not find a superbundle to mount with the provided name '{p_Superbundle}'.", nameof(p_Superbundle));
            }

            // Now that we know that we do, let's mount it.
            ParseSuperbundle(s_Superbundle, p_AutoMount);

            MarkSuperbundleMounted(p_Superbundle);
        }

        public IEnumerable<string> GetMountedSuperbundles()
        {
            lock (m_MountedSuperbundles)
                return m_MountedSuperbundles.ToArray();
        }

        // The bundle ids and toc-level chunk refs of a superbundle, as mounting resolves them. A
        // complete clone of a level superbundle has to reproduce both, since the terrain streaming
        // chunks live at toc level and the game hangs loading terrain without them.
        public IEnumerable<string> GetSuperbundleBundleIds(string p_Superbundle)
        {
            if (!TryFindSuperbundle(p_Superbundle, out var s_Superbundle))
                return [];

            return GetEffectiveBundleIds(s_Superbundle);
        }

        public IEnumerable<(GUID Id, Sha1? Sha1)> GetSuperbundleTocChunks(string p_Superbundle)
        {
            if (!TryFindSuperbundle(p_Superbundle, out var s_Superbundle))
                return [];

            return GetEffectiveTocChunks(s_Superbundle).Select(p_Entry => (p_Entry.Chunk.Id, p_Entry.Chunk.Sha1));
        }

        /// <summary>
        /// The bundle ids fb::FileSuperBundleManager::mount keeps for a superbundle: those of each
        /// level that are not marked base, patch level first.
        /// </summary>
        private static IEnumerable<string> GetEffectiveBundleIds(SuperbundleEntry p_Superbundle)
        {
            var s_Seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var s_Toc in new[] { p_Superbundle.PatchToc, p_Superbundle.Toc })
            {
                foreach (var s_Bundle in s_Toc?.Layout.Bundles ?? [])
                {
                    if (s_Bundle.Base != true && s_Seen.Add(s_Bundle.Id))
                        yield return s_Bundle.Id;
                }
            }
        }

        /// <summary>
        /// The toc-level chunks of a superbundle as fb::FileSuperBundleManager::mount resolves them,
        /// in the order each id first appears, patch level first. For a repeated id the first sb range
        /// is kept, but each cas hash overwrites the one before it, so the base level's hash wins over
        /// the patch's. A range beats a hash, since findChunk looks ranges up first.
        /// </summary>
        private static IEnumerable<(ChunkInfo Chunk, bool Patch)> GetEffectiveTocChunks(SuperbundleEntry p_Superbundle)
        {
            var s_Order = new List<GUID>();
            var s_Ranges = new Dictionary<GUID, (ChunkInfo Chunk, bool Patch)>();
            var s_Hashes = new Dictionary<GUID, (ChunkInfo Chunk, bool Patch)>();

            foreach (var (s_Toc, s_Patch) in new[] { (p_Superbundle.PatchToc, true), (p_Superbundle.Toc, false) })
            {
                foreach (var s_Chunk in s_Toc?.Layout.Chunks ?? [])
                {
                    if (!s_Ranges.ContainsKey(s_Chunk.Id) && !s_Hashes.ContainsKey(s_Chunk.Id))
                        s_Order.Add(s_Chunk.Id);

                    if (s_Chunk.Sha1 != null)
                        s_Hashes[s_Chunk.Id] = (s_Chunk, s_Patch);
                    else
                        s_Ranges.TryAdd(s_Chunk.Id, (s_Chunk, s_Patch));
                }
            }

            foreach (var s_Id in s_Order)
                yield return s_Ranges.TryGetValue(s_Id, out var s_Range) ? s_Range : s_Hashes[s_Id];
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
            lock (m_MountedBundles)
                return m_MountedBundles.ToArray();
        }

        /// <inheritdoc />
        public event EventHandler<MountedEventArgs>? Mounted;

        private void MarkBundleMounted(string p_Bundle)
        {
            var s_Name = p_Bundle.ToLowerInvariant();

            lock (m_MountedBundles)
                m_MountedBundles.Add(s_Name);

            Mounted?.Invoke(this, new MountedEventArgs(MountKind.Bundle, s_Name));
        }

        private void MarkSuperbundleMounted(string p_Superbundle)
        {
            var s_Name = p_Superbundle.ToLowerInvariant();

            lock (m_MountedSuperbundles)
                m_MountedSuperbundles.Add(s_Name);

            Mounted?.Invoke(this, new MountedEventArgs(MountKind.Superbundle, s_Name));
        }

        public IEnumerable<(string Name, ResourceType ResourceType)> GetResourcesInBundle(string p_Bundle)
        {
            if (m_CasBundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_CasBundle))
            {
                foreach (var s_Resource in s_CasBundle.Bundle.ResourceEntries)
                    yield return (s_Resource.Name, (ResourceType)s_Resource.ResourceType);
            }
            else if (m_Bundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_Bundle))
            {
                foreach (var s_Resource in s_Bundle.Resources)
                    yield return (s_Resource.Name, (ResourceType)s_Resource.ResourceType);
            }
        }

        public IEnumerable<GUID> GetChunksInSuperbundle(string p_Superbundle)
        {
            if (!TryFindSuperbundle(p_Superbundle, out var s_Superbundle))
                return [];

            return GetEffectiveTocChunks(s_Superbundle).Select(p_Entry => p_Entry.Chunk.Id);
        }

        public IEnumerable<GUID> GetChunksInBundle(string p_Bundle)
        {
            if (m_CasBundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_CasBundle))
            {
                if (s_CasBundle.Bundle.ChunkEntries is not null)
                {
                    foreach (var s_Chunk in s_CasBundle.Bundle.ChunkEntries)
                        yield return s_Chunk.Id;
                }
            }
            else if (m_Bundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_Bundle))
            {
                foreach (var s_Chunk in s_Bundle.Chunks)
                    yield return s_Chunk.Id;
            }
        }

        public IEnumerable<(GUID Guid, int AssetNameHash)> GetChunksWithHashInBundle(string p_Bundle)
        {
            if (m_CasBundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_CasBundle))
            {
                if (s_CasBundle.Bundle.ChunkEntries is not null)
                {
                    if (s_CasBundle.Bundle.ChunkMeta is not null)
                    {
                        for (int i = 0; i < s_CasBundle.Bundle.ChunkEntries.Length; i++)
                            yield return (s_CasBundle.Bundle.ChunkEntries[i].Id, s_CasBundle.Bundle.ChunkMeta[i].AssetNameHash);
                    }
                }
            }
            else if (m_Bundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_Bundle))
            {
                foreach (var s_Chunk in s_Bundle.Chunks)
                    yield return (s_Chunk.Id, s_Chunk.Meta?.AssetNameHash ?? 0);
            }
        }

        public IEnumerable<DbObject> GetUnpairedChunkMeta(string p_Bundle)
        {
            if (m_CasBundles.ContainsKey(p_Bundle.ToLowerInvariant()) || !m_Bundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_Bundle))
                return [];

            var s_Paired = s_Bundle.Chunks.Where(p_C => p_C.Meta != null).Select(p_C => p_C.Meta!).ToHashSet(ReferenceEqualityComparer.Instance);
            return s_Bundle.ChunkMeta.Where(p_M => !s_Paired.Contains(p_M)).Select(p_M => DbObjectConverter.ToDbObject(p_M));
        }

        public bool TryGetChunkMeta(string p_Bundle, int p_AssetNameHash, [NotNullWhen(true)] out DbObject? p_Meta)
        {
            IEnumerable<ChunkEntry.ChunkMetaEntry>? s_Table = null;
            if (m_CasBundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_CasBundle))
                s_Table = s_CasBundle.Bundle.ChunkMeta;
            else if (m_Bundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_Bundle))
                s_Table = s_Bundle.ChunkMeta;

            var s_Entry = s_Table?.FirstOrDefault(p_E => p_E.AssetNameHash == p_AssetNameHash);
            p_Meta = s_Entry == null ? null : DbObjectConverter.ToDbObject(s_Entry);
            return p_Meta != null;
        }

        public IEnumerable<string> GetPartitionsInBundle(string p_Bundle)
        {
            if (m_CasBundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_CasBundle))
            {
                foreach (var s_Partition in s_CasBundle.Bundle.EbxEntries)
                    yield return s_Partition.Name;
            }
            else if (m_Bundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_Bundle))
            {
                foreach (var s_Partition in s_Bundle.Ebx)
                    yield return s_Partition.Name;
            }
        }

        public IEnumerable<(string Name, IObjectVariant Variant)> GetPartitionVariantsInBundle(string p_Bundle)
        {
            if (m_CasBundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_CasBundle))
            {
                foreach (var s_Partition in s_CasBundle.Bundle.EbxEntries)
                    yield return (s_Partition.Name, CreatePartitionVariant(s_CasBundle, s_Partition));
            }
            else if (m_Bundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_Bundle))
            {
                foreach (var s_Partition in s_Bundle.Ebx)
                    yield return (s_Partition.Name, CreatePartitionVariant(s_Bundle, s_Partition));
            }
        }

        public IEnumerable<string> GetSuperbundleFiles(string p_Superbundle)
        {
            if (!TryFindSuperbundle(p_Superbundle, out var s_Superbundle))
                yield break;

            foreach (var s_Path in new[] { s_Superbundle.Path, s_Superbundle.PatchPath })
            {
                if (s_Path == null)
                    continue;

                yield return s_Path + ".toc";
                yield return s_Path + ".sb";
            }
        }

        public bool TryGetResource(string p_Path, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource)
        {
            if (m_MountedResources.TryGetValue(p_Path.ToLowerInvariant(), out var s_Resource))
            {
                p_Resource = s_Resource;
                return true;
            }
            
            p_Resource = null;
            return false;
        }
        
        public bool TryGetResource(ResourceRef p_Ref, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource)
        {
            throw new NotImplementedException("ResourceRef not supported on fb2");
        }


        public bool TryGetResourceByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource)
        {
            if (m_MountedResourceLowerNameHashes.TryGetValue(p_Hash, out var s_Name))
                return TryGetResource(s_Name, out p_Resource);

            p_Resource = null;
            return false;
        }

        public bool TryGetChunk(GUID p_GUID, [NotNullWhen(true)] out IMountedObject<IChunkVariant>? p_Chunk)
        {
            if (m_MountedChunks.TryGetValue(p_GUID, out var s_Chunk))
            {
                p_Chunk = s_Chunk;
                return true;
            }
            
            p_Chunk = null;
            return false;
        }

        public bool TryGetPartition(string p_Path, [NotNullWhen(true)] out IMountedObject? p_Partition)
        {
            if (m_MountedPartitions.TryGetValue(p_Path.ToLowerInvariant(), out var s_Partition))
            {
                p_Partition = s_Partition;
                return true;
            }
            
            p_Partition = null;
            return false;
        }

        public bool TryGetPartitionByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject? p_Partition)
        {
            if (m_MountedPartitionsLowerNameHashes.TryGetValue(p_Hash, out var s_Name))
                return TryGetPartition(s_Name, out p_Partition);

            p_Partition = null;
            return false;
        }

        public bool TryGetPartitionByGuid(GUID p_GUID, [NotNullWhen(true)] out string? p_Name, [NotNullWhen(true)] out IMountedObject? p_Partition)
        {
            IndexPendingPartitionGuids();

            if (m_MountedPartitionsGuids.TryGetValue(p_GUID, out p_Name))
                return TryGetPartition(p_Name, out p_Partition);

            p_Partition = null;
            return false;
        }

        /// <summary>
        /// Reads the GUIDs of partitions mounted since the last call into the GUID index.
        /// </summary>
        private void IndexPendingPartitionGuids()
        {
            if (m_PendingPartitionGuids.Count == 0)
                return;

            lock (m_PartitionGuidsLock)
            {
                var s_Pending = m_PendingPartitionGuids;

                // Read in parallel, then apply in mount order, so a GUID shared by two partitions
                // resolves to the one mounted last. Most partitions are in many bundles: each is read once.
                var s_Read = new ConcurrentDictionary<(string, Sha1), GUID>();
                var s_Guids = new GUID[s_Pending.Count];
                Parallel.For(0, s_Pending.Count, i => s_Guids[i] = s_Read.GetOrAdd((s_Pending[i].Name, s_Pending[i].Hash), _ => EbxReader.GetPartitionGuid(s_Pending[i].Variant)));

                for (var i = 0; i < s_Pending.Count; i++)
                    m_MountedPartitionsGuids[s_Guids[i]] = s_Pending[i].Name;

                m_PendingPartitionGuids = new();
            }
        }

        private void AddPendingPartitionGuid(IObjectVariant p_Variant, string p_Name, Sha1 p_Hash)
        {
            lock (m_PartitionGuidsLock)
                m_PendingPartitionGuids.Add((p_Variant, p_Name, p_Hash));
        }

        public IReadOnlyDictionary<string, IMountedObject<IResourceVariant>> GetResources()
        {
            return m_MountedResources;
        }

        public IReadOnlyDictionary<GUID, IMountedObject<IChunkVariant>> GetChunks()
        {
            return m_MountedChunks;
        }

        public IReadOnlyDictionary<string, IMountedObject> GetPartitions()
        {
            return m_MountedPartitions;
        }
        
        public IReadOnlyDictionary<string, IMountedObject>  GetDbxPartitions()
        {
            return m_MountedDbx;
        }

        public IEnumerable<string> GetDbxPartitionsInBundle(string p_Bundle)
        {
            if (m_CasBundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_CasBundle))
            {
                foreach (var s_Dbx in s_CasBundle.Bundle.DbxEntries)
                    yield return s_Dbx.Name;
            }
        }


        public IEnumerable<string> GetBundlesInSuperbundle(string p_Superbundle)
        {
            if (!TryFindSuperbundle(p_Superbundle, out var s_Superbundle))
                throw new ArgumentException($"Could not find a superbundle with the provided name '{p_Superbundle}'.", nameof(p_Superbundle));

            return GetEffectiveBundleIds(s_Superbundle).Select(p_Id => p_Id.ToLowerInvariant());
        }

        public string GetSuperbundleOriginalName(string p_Superbundle) =>
            TryFindSuperbundle(p_Superbundle, out var s_Superbundle) && !string.IsNullOrEmpty(s_Superbundle.Toc?.Layout.Name)
            && string.Equals(s_Superbundle.Toc.Layout.Name, p_Superbundle, StringComparison.OrdinalIgnoreCase)
                ? s_Superbundle.Toc.Layout.Name
                : p_Superbundle;

        public string GetBundleOriginalName(string p_Superbundle, string p_Bundle)
        {
            if (!TryFindSuperbundle(p_Superbundle, out var s_Superbundle))
                return p_Bundle;

            foreach (var s_Toc in new[] { s_Superbundle.PatchToc, s_Superbundle.Toc })
            {
                foreach (var s_Bundle in s_Toc?.Layout.Bundles ?? [])
                {
                    if (string.Equals(s_Bundle.Id, p_Bundle, StringComparison.OrdinalIgnoreCase))
                        return s_Bundle.Id;
                }
            }

            return p_Bundle;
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

        /// <summary>
        /// Selects packages the way fb::PatchFramework::endContentRegistration and
        /// mountContentFilesystems do. The authoritative package with the highest version masks the
        /// others. A package without the license or authoritative version it requires is skipped, and
        /// a failed authoritative package masks every package. The rest are ordered by descending
        /// mount order, which is the order the engine searches them for a superbundle.
        /// </summary>
        protected void DiscoverPackages()
        {
            var s_UpdateDir = Path.Join(m_GamePath, "Update");

            // Check if we have an Update folder.
            if (!Directory.Exists(s_UpdateDir))
                return;

            // The engine registers packages in directory listing order, which only decides ties. Sort
            // by name so they resolve the same way on every host.
            var s_Manifests = new List<PackageManifest>();

            // Every manifest declares its licenses while it is preparsed, even one without content.
            var s_Licenses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var s_Directory in Directory.EnumerateDirectories(s_UpdateDir).Order(StringComparer.OrdinalIgnoreCase))
            {
                var s_ManifestPath = Path.Join(s_Directory, "package.mft");

                if (!File.Exists(s_ManifestPath))
                    continue;

                var s_Manifest = new PackageManifest(s_ManifestPath);
                s_Licenses.UnionWith(s_Manifest.Licenses);

                if (s_Manifest.Authoritative || s_Manifest.HasMountOrder)
                    s_Manifests.Add(s_Manifest);
            }

            foreach (var s_Manifest in s_Manifests.Where(p_Manifest => p_Manifest.Authoritative))
            {
                if (m_AuthoritativePackage == null)
                {
                    m_AuthoritativePackage = s_Manifest;
                }
                else if (s_Manifest.Version > m_AuthoritativePackage.Version)
                {
                    SkipPackage(m_AuthoritativePackage, $"authoritative version {m_AuthoritativePackage.Version} is masked by '{s_Manifest.Name}' version {s_Manifest.Version}");
                    m_AuthoritativePackage = s_Manifest;
                }
                else
                {
                    SkipPackage(s_Manifest, $"authoritative version {s_Manifest.Version} is masked by '{m_AuthoritativePackage.Name}' version {m_AuthoritativePackage.Version}");
                }
            }

            if (m_AuthoritativePackage != null && !HasRequiredLicenses(m_AuthoritativePackage, s_Licenses, out var s_MissingLicenses))
            {
                SkipPackage(m_AuthoritativePackage, $"requires one of the licenses '{s_MissingLicenses}', which no package declares");

                foreach (var s_Manifest in s_Manifests.Where(p_Manifest => !p_Manifest.Authoritative))
                    SkipPackage(s_Manifest, $"authoritative package '{m_AuthoritativePackage.Name}' was masked");

                m_AuthoritativePackage = null;
                return;
            }

            // The engine's insertion sort places a package before earlier ones with the same mount order.
            var s_Ordered = s_Manifests
                .Where(p_Manifest => !p_Manifest.Authoritative)
                .Reverse()
                .OrderByDescending(p_Manifest => p_Manifest.MountOrder);

            // A package takes the name of a mounted file system, so a repeated name or '-' is not mounted.
            var s_MountedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "-" };

            // An authoritative package that is not mounted still sets the version other packages require.
            if (m_AuthoritativePackage != null)
            {
                if (m_AuthoritativePackage.RequireVersion > 0 && m_AuthoritativePackage.Version < m_AuthoritativePackage.RequireVersion)
                {
                    SkipPackage(m_AuthoritativePackage, $"requires authoritative version {m_AuthoritativePackage.RequireVersion}, found version {m_AuthoritativePackage.Version}");
                }
                else if (!s_MountedNames.Add(m_AuthoritativePackage.Name))
                {
                    SkipPackage(m_AuthoritativePackage, $"name '{m_AuthoritativePackage.Name}' is already mounted");
                }
                else if (File.Exists(Path.Join(GetPackagePath(m_AuthoritativePackage), "layout.toc")))
                {
                    m_PatchPackage = m_AuthoritativePackage;
                }
                else
                {
                    // fb::FileSuperBundleManager::addManifest adds no level for a missing layout.
                    Console.Error.WriteLine($"Authoritative package '{m_AuthoritativePackage.Name}' has no layout.toc, so it adds no superbundles or catalog.");
                }
            }

            foreach (var s_Manifest in s_Ordered)
            {
                if (!HasRequiredLicenses(s_Manifest, s_Licenses, out s_MissingLicenses))
                {
                    SkipPackage(s_Manifest, $"requires one of the licenses '{s_MissingLicenses}', which no package declares");
                    continue;
                }

                if (s_Manifest.RequireVersion > 0 && (m_AuthoritativePackage == null || m_AuthoritativePackage.Version < s_Manifest.RequireVersion))
                {
                    var s_Found = m_AuthoritativePackage == null ? "no authoritative package" : $"version {m_AuthoritativePackage.Version}";
                    SkipPackage(s_Manifest, $"requires authoritative version {s_Manifest.RequireVersion}, found {s_Found}");
                    continue;
                }

                if (!s_MountedNames.Add(s_Manifest.Name))
                {
                    SkipPackage(s_Manifest, $"name '{s_Manifest.Name}' is already mounted");
                    continue;
                }

                m_Packages.Add(s_Manifest);
            }
        }

        private static bool HasRequiredLicenses(PackageManifest p_Manifest, HashSet<string> p_Licenses, out string p_Missing)
        {
            var s_Missing = p_Manifest.RequiredLicenses.FirstOrDefault(p_Choices => !p_Choices.Any(p_Licenses.Contains));
            p_Missing = s_Missing == null ? "" : string.Join('|', s_Missing);
            return s_Missing == null;
        }

        private void SkipPackage(PackageManifest p_Manifest, string p_Reason)
        {
            m_SkippedPackages.Add((p_Manifest, p_Reason));
            Console.Error.WriteLine($"Skipped package '{p_Manifest.Name}': {p_Reason}.");
        }

        // Build-time membership probe set by mount_external_cat. It stays out of the read chain,
        // since the build only asks whether an entry exists in order to choose between a ref and an
        // embedded copy; it never reads these bytes. Putting it in AuthoritativeCatalog instead
        // would break the base to patch read chain that partition parsing relies on.
        private Catalog? m_ExternalProbeCatalog;

        /// <summary>
        /// Whether any mounted catalog holds a payload with this hash, and so whether a bundle entry
        /// for it can be a bare sha1 reference rather than an embedded copy. The authoritative
        /// catalog is checked before the base one.
        /// </summary>
        public bool CatalogContainsEntry(Sha1 p_Hash)
        {
            if (m_ExternalProbeCatalog != null && m_ExternalProbeCatalog.ContainsEntry(p_Hash))
                return true;
            if (m_Catalog == null)
                return false;
            if (m_Catalog.AuthoritativeCatalog != null && m_Catalog.AuthoritativeCatalog.ContainsEntry(p_Hash))
                return true;
            return m_Catalog.ContainsEntry(p_Hash);
        }

        /// <inheritdoc />
        public IReadOnlyDictionary<Sha1, DataSource> FindSources(IEnumerable<Sha1> p_Hashes)
        {
            var s_Wanted = p_Hashes.ToHashSet();
            var s_Sources = new Dictionary<Sha1, DataSource>();

            // VU must read the list of each bundle that it takes data from. The shortest list wins when two have the same.
            var s_Bundles = m_Bundles.Values
                .Concat(m_ReferencedBundles.Values.OfType<BundleManifest>())
                .Where(IsSource)
                .Select(p_Bundle => (Bundle: p_Bundle, Hashes: s_Wanted.Where(p_Bundle.StoredData.ContainsKey).ToHashSet()))
                .Where(p_Found => p_Found.Hashes.Count > 0)
                .OrderBy(p_Found => p_Found.Bundle.ManifestSize)
                .ThenBy(p_Found => p_Found.Bundle.ContainedBundle.Id, StringComparer.Ordinal)
                .ToList();

            while (s_Bundles.Count > 0)
            {
                var (s_Bundle, s_Hashes) = s_Bundles.MaxBy(p_Found => p_Found.Hashes.Count);
                var s_Source = new DataSource(SourceName(s_Bundle.ContainedSuperbundle), s_Bundle.ContainedBundle.Id[c_Platform.Length..]);
                foreach (var s_Hash in s_Hashes)
                    s_Sources.Add(s_Hash, s_Source);

                s_Bundles.RemoveAll(p_Found =>
                {
                    p_Found.Hashes.RemoveWhere(s_Sources.ContainsKey);
                    return p_Found.Hashes.Count == 0;
                });
            }

            return s_Sources;
        }

        /// <inheritdoc />
        public (DataSource Source, IReadableObject Chunk)? FindTocChunk(GUID p_Id) => GameChunks.TryGetValue(p_Id, out var s_Chunk)
            ? (new DataSource(SourceName(s_Chunk.ContainedSuperbundle), null), s_Chunk)
            : null;

        /// <inheritdoc />
        public IReadOnlyList<GameResource> FindResources(ResourceType p_Type) => m_CasBundles.Values
            .Where(p_Bundle => IsInEveryGame(p_Bundle.ContainedSuperbundle))
            .SelectMany(p_Bundle => p_Bundle.Bundle.ResourceEntries
                .Where(p_Entry => p_Entry.ResourceType == (int)p_Type && CatalogContainsEntry(p_Entry.Hash))
                .Select(p_Entry => new GameResource(p_Entry.Name, p_Entry.Hash, p_Entry.Size, p_Entry.OriginalSize ?? p_Entry.Size,
                    GetReadable(p_Bundle.Bundle, p_Entry))))
            .Concat(m_Bundles.Values
                .Where(IsSource)
                .SelectMany(p_Bundle => p_Bundle.Resources)
                .Where(p_Entry => p_Entry.ResourceType == (uint)p_Type)
                .Select(p_Entry => new GameResource(p_Entry.Name, p_Entry.Hash, p_Entry.PayloadSize, p_Entry.GetSize(), p_Entry)))
            .DistinctBy(p_Resource => p_Resource.Hash)
            .OrderBy(p_Resource => p_Resource.Name, StringComparer.Ordinal)
            .ThenBy(p_Resource => p_Resource.Hash.ToString(), StringComparer.Ordinal)
            .ToList();

        private bool IsSource(BundleManifest p_Bundle) =>
            p_Bundle is { InUpdate: false, PatchBundle: null } && IsInEveryGame(p_Bundle.ContainedSuperbundle);

        private string SourceName(SuperbundleEntry p_Superbundle) => GetSuperbundleOriginalName(p_Superbundle.Name)[c_Platform.Length..];

        /// <summary>
        /// Whether a superbundle is in the game's Data folder. Those of a language are left out, as another player can
        /// have another language.
        /// </summary>
        private bool IsInEveryGame(SuperbundleEntry p_Superbundle) =>
            p_Superbundle.Path.StartsWith(GetMainPackagePath(), StringComparison.Ordinal)
            && !p_Superbundle.Name.StartsWith("win32/loc/", StringComparison.Ordinal);

        /// <summary>Every chunk that one of the game's superbundles stores and lists in its toc.</summary>
        private Dictionary<GUID, SbChunkEntry> GameChunks => m_GameChunks ??= m_Superbundles
            .Where(IsInEveryGame)
            .SelectMany(p_Superbundle => p_Superbundle.Toc.Layout.Chunks
                .Where(p_Chunk => p_Chunk.Sha1 == null)
                .Select(p_Chunk => new SbChunkEntry(p_Chunk.Id, p_Chunk.Offset!.Value, p_Chunk.Size!.Value, p_Superbundle, false)))
            .DistinctBy(p_Chunk => p_Chunk.Id)
            .ToDictionary(p_Chunk => p_Chunk.Id);

        /// <summary>The data of an entry of a cas bundle. The bundle of the game that it can refer to need not be mounted.</summary>
        public IReadableObjectWithHash GetReadable(CasBundle p_Bundle, CasBundle.IEntry p_Entry)
        {
            if (p_Entry.InlineData != null)
                return new InlineReadable(p_Entry.InlineData, p_Entry.Hash, p_Entry.IsCompressed);

            if (p_Entry is CasBundle.Resource { Pieces: { } s_Pieces })
                return new PiecesReadable(s_Pieces, p_Entry.Hash, p_Index => GetReadable(p_Bundle, p_Bundle.Bases![p_Index]).ReadAll());

            if (p_Entry.From == null || CatalogContainsEntry(p_Entry.Hash))
                return new CatalogReadable(m_Catalog!, p_Entry.Hash, p_Entry.IsCompressed);

            var s_Source = p_Bundle.Sources![p_Entry.From.Value];
            IReadableObjectWithHash? s_Data;
            if (s_Source.Bundle == null)
                s_Data = p_Entry is CasBundle.Chunk s_Chunk ? GameChunks.GetValueOrDefault(s_Chunk.Id) : null;
            else
                s_Data = m_ReferencedBundles.GetOrAdd((s_Source.Superbundle, s_Source.Bundle), _ => ReadGameBundle(s_Source))?.StoredData.GetValueOrDefault(p_Entry.Hash);

            return s_Data ?? throw new InvalidDataException($"The bundle '{p_Bundle.Path}' refers to data in '{s_Source.Bundle ?? s_Source.Superbundle}', but the game does not have it.");
        }

        private BundleManifest? ReadGameBundle(CasBundle.Source p_Source)
        {
            if (!TryFindSuperbundle(c_Platform + p_Source.Superbundle, out var s_Superbundle)
                || !IsInEveryGame(s_Superbundle)
                || !s_Superbundle.Toc.Layout.TryGetBundle(c_Platform + p_Source.Bundle, out var s_Info))
                return null;

            using var s_Reader = new RimeReader(File.Open(s_Superbundle.Path + ".sb", FileMode.Open, FileAccess.Read, FileShare.Read), Endianness.BigEndian);
            s_Reader.Seek(s_Info!.Offset, SeekOrigin.Begin);
            return new BundleManifest(s_Reader, s_Superbundle, s_Info, false);
        }

        /// <summary>
        /// Builds a catalog-backed chunk variant from an id and sha1 alone, with its range and
        /// chunkMeta supplied by the caller rather than copied from a mounted source. Fails when no
        /// mounted catalog holds the hash, since the engine could then never fetch the payload.
        ///
        /// The range is passed through as given: an entry that is a slice, such as the persistent mips
        /// of a streaming texture, has to stay a slice. Widening it to the full payload breaks the
        /// agreement between the texture header and its chunk, and the texture fails to create.
        /// </summary>
        public bool TryMakeCasChunkVariant(GUID p_Id, string p_Sha1Hex, [NotNullWhen(true)] out IChunkVariant? p_Variant,
            int? p_H32 = null, int? p_FirstMip = null, uint? p_RangeStart = null, uint? p_RangeEnd = null, uint? p_LogicalOffset = null)
        {
            p_Variant = null;
            if (m_Catalog == null)
                return false;

            Sha1 s_Hash;
            try { s_Hash = new Sha1(p_Sha1Hex); }
            catch { return false; }

            if (!CatalogContainsEntry(s_Hash))
                return false;

            var s_Entry = new CasChunkEntry(p_Id, s_Hash, m_Catalog);

            var s_Meta = p_H32.HasValue
                ? new ChunkEntry.ChunkMetaEntry { AssetNameHash = p_H32.Value, Payload = new() { FirstMip = p_FirstMip } }
                : null;

            p_Variant = new ChunkVariant(s_Entry, p_RangeStart ?? 0, p_RangeEnd,
                p_LogicalOffset ?? 0, s_Meta, "manifest", null);
            return true;
        }

        /// <summary>
        /// The stored frame of a readable, exactly as a cas-ification would content-address it: the
        /// inline data verbatim, the original zlib block frame, or the raw window.
        /// </summary>
        private static byte[] GetReadableStoredBytes(object p_Readable)
        {
            if (p_Readable is InlineReadable s_Inline)
                return s_Inline.GetCompressedData();

            using var s_Reader = ((IReadableObject)p_Readable).GetReader();
            if (s_Reader is ZlibRimeReader s_SelfZlib)
                return s_SelfZlib.GetRawBytes();
            if (s_Reader.BaseStream is ZlibRimeReader s_Zlib)
                return s_Zlib.GetRawBytes();

            var s_Length = (int)(s_Reader.Length - s_Reader.Position);
            return s_Length > 0 ? s_Reader.ReadBytes(s_Length) : Array.Empty<byte>();
        }

        /// <summary>
        /// Builds a catalogue from the stored frames of the named mounted objects that no mounted
        /// catalog already holds, so a mod's cas refs resolve against it and the bytes themselves do
        /// not have to be shipped. Objects that are already cas-backed, or that the base catalog
        /// already carries, are skipped. Each name is resolved first as a resource, then as a
        /// partition; chunks are passed separately by guid.
        /// </summary>
        public string BuildCasCatalog(IEnumerable<string> p_Names, string p_OutDir, uint p_StartIndex = 1, IEnumerable<GUID>? p_ChunkGuids = null)
        {
            var s_Writer = new Building.CasCatalogWriter(p_StartIndex);
            long s_Bytes = 0;
            int s_Names = 0, s_NotFound = 0, s_SkipBase = 0, s_SkipRef = 0, s_Errors = 0, s_Chunks = 0;

            void AddVariant(IObjectVariant p_Variant)
            {
                object s_Readable = p_Variant is ObjectVariant s_ObjectVariant ? s_ObjectVariant.GetReadable() : p_Variant;
                if (s_Readable is CatalogReadable || s_Readable is CasChunkEntry)
                {
                    s_SkipRef++;
                    return;
                }

                try
                {
                    var s_Stored = GetReadableStoredBytes(s_Readable);
                    var s_Hash = Sha1.FromData(s_Stored);
                    if (CatalogContainsEntry(s_Hash))
                    {
                        s_SkipBase++;
                        return;
                    }

                    if (!s_Writer.Entries.ContainsKey(s_Hash))
                        s_Bytes += s_Stored.Length;

                    s_Writer.Add(s_Stored);
                }
                catch { s_Errors++; }
            }

            foreach (var s_Name in p_Names)
            {
                s_Names++;
                var s_Lower = s_Name.ToLowerInvariant();
                if (TryGetResource(s_Lower, out var s_Resource))
                    foreach (var s_Variant in s_Resource!.Variants) AddVariant(s_Variant);
                else if (TryGetPartition(s_Lower, out var s_Partition))
                    foreach (var s_Variant in s_Partition!.Variants) AddVariant(s_Variant);
                else
                    s_NotFound++;
            }

            if (p_ChunkGuids != null)
                foreach (var s_Guid in p_ChunkGuids)
                    if (TryGetChunk(s_Guid, out var s_Chunk))
                    {
                        s_Chunks++;
                        foreach (var s_Variant in s_Chunk!.Variants) AddVariant(s_Variant);
                    }

            s_Writer.Write(p_OutDir);
            return $"build_cas_catalog: names={s_Names} chunks={s_Chunks} notFound={s_NotFound} blobs={s_Writer.Entries.Count} MB={s_Bytes / 1024 / 1024} skippedInBaseCat={s_SkipBase} alreadyRef={s_SkipRef} errors={s_Errors} -> {p_OutDir}";
        }

        /// <summary>
        /// Registers an external catalogue as a build-time membership probe, so
        /// <see cref="CatalogContainsEntry"/> reports its sha1s as catalogued and the build emits refs
        /// to them instead of embedding or regenerating the content. It is deliberately kept out of
        /// the read chain, since the build never reads these bytes.
        /// </summary>
        public string MountExternalCatalog(string p_CatPath)
        {
            var s_Catalog = new Catalog(p_CatPath);
            m_ExternalProbeCatalog = s_Catalog;
            return $"mount_external_cat: probe catalog {p_CatPath} ({s_Catalog.Entries.Count} entries), refs will be emitted to these sha1s.";
        }

        protected void ParseCatalogs()
        {
            // Parse the main catalog.
            var s_MainCatalogPath = Path.Join(GetMainPackagePath(), "cas.cat");

            if (!File.Exists(s_MainCatalogPath))
                return;

            m_Catalog = new Catalog(s_MainCatalogPath);

            // If we have a patch level then parse its catalog too.
            if (m_PatchPackage == null)
                return;

            var s_PatchCatalogPath = Path.Join(GetPackagePath(m_PatchPackage), "cas.cat");

            if (File.Exists(s_PatchCatalogPath))
                m_Catalog.AuthoritativeCatalog = new Catalog(s_PatchCatalogPath);
        }

        protected void DiscoverSuperbundles()
        {
            var s_BaseLayoutPath = Path.Join(GetMainPackagePath(), "layout.toc");
            var s_BaseLayout = File.Exists(s_BaseLayoutPath) ? ReadToc<ContentManifest>(s_BaseLayoutPath).Layout : null;

            var s_PatchLayout = m_PatchPackage != null
                ? ReadToc<ContentManifest>(Path.Join(GetPackagePath(m_PatchPackage), "layout.toc")).Layout
                : null;

            // fb::SuperBundleManager::parseManifest takes the superbundle names from the first level alone.
            var s_FirstLayout = s_PatchLayout ?? s_BaseLayout ?? throw new Exception("Could not find content manifest (layout.toc).");

            foreach (var s_Sb in s_FirstLayout.Superbundles)
            {
                // A superbundle marked same is not read from that level. One marked delta is also read
                // from the level below, as the lower layout marks it there. One marked complete is not.
                var s_InPatch = s_PatchLayout != null && !s_Sb.Same;
                var s_InBase = !s_Sb.Same;

                if (s_PatchLayout != null)
                {
                    var s_BaseSb = s_BaseLayout?.Superbundles.FirstOrDefault(p_BaseSb =>
                        p_BaseSb.Name.Equals(s_Sb.Name, StringComparison.OrdinalIgnoreCase));

                    s_InBase = (s_Sb.Same || s_Sb.Delta) && s_BaseSb != null && !s_BaseSb.Same;
                }

                // FileSuperBundleManager::addSuperbundlePath reads the base level from a package that
                // holds the superbundle whatever the layouts say, and searches packages before Data.
                var s_ContainedPackage = m_Packages.FirstOrDefault(p_Package =>
                    File.Exists(Path.Join(GetPackagePath(p_Package), s_Sb.Name + ".toc")));

                string? s_SbPath = null;

                if (s_ContainedPackage != null)
                    s_SbPath = Path.Join(GetPackagePath(s_ContainedPackage), s_Sb.Name);
                else if (s_InBase && File.Exists(Path.Join(GetMainPackagePath(), s_Sb.Name + ".toc")))
                    s_SbPath = Path.Join(GetMainPackagePath(), s_Sb.Name);

                string? s_PatchPath = null;

                if (s_InPatch && File.Exists(Path.Join(GetPackagePath(m_PatchPackage!), s_Sb.Name + ".toc")))
                    s_PatchPath = Path.Join(GetPackagePath(m_PatchPackage!), s_Sb.Name);

                // Skip if we didn't find this superbundle.
                if (s_SbPath == null && s_PatchPath == null)
                {
                    var s_Skipped = m_SkippedPackages.FirstOrDefault(p_Skipped =>
                        File.Exists(Path.Join(GetPackagePath(p_Skipped.Package), s_Sb.Name + ".toc")));

                    if (s_Skipped.Package != null)
                        m_SkippedSuperbundles[s_Sb.Name] = s_Skipped;

                    Debug.WriteLine($"Superbundle '{s_Sb.Name}' was listed in content manifest but could not be found.");
                    continue;
                }

                // A superbundle that only the patch level holds is read from there as a base one.
                var s_SbEntry = s_SbPath != null
                    ? new SuperbundleEntry(s_Sb.Name.ToLowerInvariant(), s_SbPath, ReadToc<SuperbundleLayout>(s_SbPath + ".toc")) { ContainedPackage = s_ContainedPackage }
                    : new SuperbundleEntry(s_Sb.Name.ToLowerInvariant(), s_PatchPath!, ReadToc<SuperbundleLayout>(s_PatchPath + ".toc")) { ContainedPackage = m_PatchPackage };

                if (s_SbPath != null && s_PatchPath != null)
                {
                    s_SbEntry.PatchPath = s_PatchPath;
                    s_SbEntry.PatchToc = ReadToc<SuperbundleLayout>(s_PatchPath + ".toc");
                }

                // Add to the list of discovered superbundles.
                m_Superbundles.Add(s_SbEntry);
            }
        }

        private static TableOfContents<T> ReadToc<T>(string p_Path) where T : DbObjectSerializable, new()
        {
            using var s_Reader = new RimeReader(File.Open(p_Path, FileMode.Open, FileAccess.Read, FileShare.Read));
            return new TableOfContents<T>(s_Reader);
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

            // Mount.
            var s_Variant = new ChunkVariant(s_ChunkEntry, 0, null, 0, null, p_SbEntry.Name, null);

            m_MountedChunks.AddOrUpdate(s_ChunkEntry.Id, p_GUID => new MountedObject<IChunkVariant>(s_Variant, p_GUID.ToString()), (p_GUID, p_MountedObject) =>
            {
                p_MountedObject.Own().AddOrUpdateVariant(v => v.GetContainedSuperbundle() == p_SbEntry.Name && v.GetContainedBundle() == null, s_Variant);
                return p_MountedObject;
            });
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
            foreach (var s_Object in m_MountedPartitions.Values.Concat(m_MountedDbx.Values))
                s_Object.Own().SortVariants(SuperbundleIndex);
            foreach (var s_Object in m_MountedResources.Values)
                s_Object.Own().SortVariants(SuperbundleIndex);
            foreach (var s_Object in m_MountedChunks.Values)
                s_Object.Own().SortVariants(SuperbundleIndex);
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
            foreach (var (s_Chunk, s_Patch) in GetEffectiveTocChunks(p_Superbundle))
                ProcessChunk(s_Chunk, p_Superbundle, s_Patch);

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
        
        protected void ParseBundle(RimeReader p_Reader, BundleInfo p_BundleInfo, SuperbundleEntry p_Superbundle, bool p_InUpdate, bool p_AutoMount)
        {
            // TODO: Use a limited reader.
            p_Reader.Seek(p_BundleInfo.Offset, SeekOrigin.Begin);
            var s_Manifest = new BundleManifest(p_Reader, p_Superbundle, p_BundleInfo, p_InUpdate);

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

            // Use a multiplexed reader to parse this manifest.
            using var s_MultiplexedReader = new RimeMultiplexedReader(p_PatchReader, p_BaseReader, Endianness.BigEndian, false);

            var s_Manifest = new BundleManifest(s_MultiplexedReader, p_Superbundle, p_BaseBundle, false, p_PatchBundle);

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
                    // The engine reads a bundle marked base from the level below, which this one lacks.
                    if (s_Bundle.Base.HasValue && s_Bundle.Base.Value)
                        continue;

                    if (s_Bundle.Delta.HasValue && s_Bundle.Delta.Value)
                        throw new Exception($"Found a delta bundle ({s_Bundle.Id}) without a base bundle entry. This probably means you're missing some content.");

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

                    // A bundle marked base has no lower entry to read, so the engine never mounts it.
                    if (s_Bundle.Base.HasValue && s_Bundle.Base.Value)
                        continue;

                    // If this is a delta entry for a bundle we've never seen before
                    // there's something wrong (usually missing content).
                    // TODO: We might not want to throw an error here.
                    if (s_Bundle.Delta.HasValue && s_Bundle.Delta.Value)
                        throw new Exception($"Found a delta bundle ({s_Bundle.Id}) without a base bundle entry. This probably means you're missing some content.");
                    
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
            // Mount all resources.
            foreach (var s_Resource in p_Bundle.Bundle.ResourceEntries)
            {
                var s_Readable = GetReadable(p_Bundle.Bundle, s_Resource);
                var s_Variant = new ResourceVariant(s_Readable, (ResourceType) s_Resource.ResourceType, s_Resource.Meta,
                    p_Bundle.ContainedSuperbundle.Name, p_Bundle.Bundle.Path);

                // Mount.
                var s_Name = Shared.Name(s_Resource.Name.ToLowerInvariant());

                m_MountedResources.AddOrUpdate(s_Name, _ => new MountedObject<IResourceVariant>(s_Variant, s_Resource.Name), (p_GUID, p_MountedObject) =>
                {
                    // If this was already mounted, just add the variant.
                    p_MountedObject.Own().AddVariant(s_Variant);
                    return p_MountedObject;
                });

                m_MountedResourceLowerNameHashes[RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Resource.Name)] = s_Name;
            }

            // Mount all chunks.
            if (p_Bundle.Bundle.ChunkEntries is not null) {
                for (var i = 0; i < p_Bundle.Bundle.ChunkEntries.Length; i++)
                {
                    var s_Chunk = p_Bundle.Bundle.ChunkEntries[i];
                    ChunkEntry.ChunkMetaEntry? s_Meta = null;

                    // If we have any meta, set it.
                    if (p_Bundle.Bundle.ChunkMeta is not null && p_Bundle.Bundle.ChunkMeta.Length > i)
                        s_Meta = p_Bundle.Bundle.ChunkMeta[i];

                    var s_Readable = GetReadable(p_Bundle.Bundle, s_Chunk);
                    var s_RangeStart = s_Chunk.RangeStart is not null ? (uint)s_Chunk.RangeStart : 0;
                    var s_RangeEnd = s_Chunk.RangeEnd is not null ? (uint)s_Chunk.RangeEnd : (uint)s_Chunk.Size;
                    var s_LogicalOffset = s_Chunk.LogicalOffset is not null ? (uint)s_Chunk.LogicalOffset : 0;
                    var s_Variant = new ChunkVariant(s_Readable, s_RangeStart, s_RangeEnd, s_LogicalOffset, s_Meta, p_Bundle.ContainedSuperbundle.Name,
                        p_Bundle.Bundle.Path);

                    // Mount.
                    m_MountedChunks.AddOrUpdate(s_Chunk.Id, p_GUID => new MountedObject<IChunkVariant>(s_Variant, p_GUID.ToString()), (p_GUID, p_MountedObject) =>
                    {
                        // If this was already mounted, just add the variant.
                        p_MountedObject.Own().AddVariant(s_Variant);
                        return p_MountedObject;
                    });
                }
            }

            foreach (var s_Dbx in p_Bundle.Bundle.DbxEntries)
            {
                var s_DbxReadable = new DbxReadable(s_Dbx, m_Catalog);
                var s_DbxVariant = new ObjectVariant(s_DbxReadable, p_Bundle.ContainedSuperbundle.Name, p_Bundle.Bundle.Path);
                m_MountedDbx.AddOrUpdate(Shared.Name(s_Dbx.Name.ToLowerInvariant()), _ => new MountedObject(s_DbxVariant, s_Dbx.Name), (_, p_Existing) =>
                {
                    p_Existing.Own().AddVariant(s_DbxVariant);
                    return p_Existing;
                });
            }

            // Mount all partitions.
            foreach (var s_Partition in p_Bundle.Bundle.EbxEntries)
            {
                var s_Variant = CreatePartitionVariant(p_Bundle, s_Partition);

                // Mount.
                var s_Name = Shared.Name(s_Partition.Name.ToLowerInvariant());

                m_MountedPartitions.AddOrUpdate(s_Name, _ => new MountedObject(s_Variant, s_Partition.Name), (p_GUID, p_MountedObject) =>
                {
                    // If this was already mounted, just add the variant.
                    p_MountedObject.Own().AddVariant(s_Variant);
                    return p_MountedObject;
                });

                m_MountedPartitionsLowerNameHashes[RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Partition.Name)] = s_Name;

                AddPendingPartitionGuid(s_Variant, s_Name, s_Partition.Hash);
            }

            
            return true;
        }

        protected bool MountEmbeddedBundle(BundleManifest p_Bundle)
        {
            // Mount all resources.
            foreach (var s_Resource in p_Bundle.Resources)
            {
                // Create variant.
                var s_Variant = new ResourceVariant(s_Resource, (ResourceType) s_Resource.ResourceType, s_Resource.ResourceMeta,
                    p_Bundle.ContainedSuperbundle.Name, p_Bundle.ContainedBundle.Id);

                // Mount.
                var s_Name = Shared.Name(s_Resource.Name.ToLowerInvariant());

                m_MountedResources.AddOrUpdate(s_Name, _ => new MountedObject<IResourceVariant>(s_Variant, s_Resource.Name), (p_GUID, p_MountedObject) =>
                {
                    // If this was already mounted, just add the variant.
                    p_MountedObject.Own().AddVariant(s_Variant);
                    return p_MountedObject;
                });

                m_MountedResourceLowerNameHashes[RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Resource.Name)] = s_Name;
            }

            // Mount all chunks.
            Building.TextureChunks.PairMeta(p_Bundle);
            foreach (var s_Chunk in p_Bundle.Chunks)
            {
                // Create variant.
                var s_Variant = new ChunkVariant(s_Chunk, s_Chunk.RangeStart, s_Chunk.RangeEnd, s_Chunk.LogicalOffset, s_Chunk.Meta,
                    p_Bundle.ContainedSuperbundle.Name, p_Bundle.ContainedBundle.Id);

                // Mount.
                m_MountedChunks.AddOrUpdate(s_Chunk.Id, p_GUID => new MountedObject<IChunkVariant>(s_Variant, p_GUID.ToString()), (p_GUID, p_MountedObject) =>
                {
                    // If this was already mounted, just add the variant.
                    p_MountedObject.Own().AddVariant(s_Variant);
                    return p_MountedObject;
                });
            }

            // Mount all partitions.
            foreach (var s_Partition in p_Bundle.Ebx)
            {
                var s_Variant = CreatePartitionVariant(p_Bundle, s_Partition);

                // Mount.
                var s_Name = Shared.Name(s_Partition.Name.ToLowerInvariant());

                m_MountedPartitions.AddOrUpdate(s_Name, _ => new MountedObject(s_Variant, s_Partition.Name), (p_GUID, p_MountedObject) =>
                {
                    // If this was already mounted, just add the variant.
                    p_MountedObject.Own().AddVariant(s_Variant);
                    return p_MountedObject;
                });

                m_MountedPartitionsLowerNameHashes[RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Partition.Name)] = s_Name;

                AddPendingPartitionGuid(s_Variant, s_Name, s_Partition.Hash);
            }

            return true;
        }

        private ObjectVariant CreatePartitionVariant(CasBundleEntry p_Bundle, CasBundle.Ebx p_Partition) =>
            new(GetReadable(p_Bundle.Bundle, p_Partition), p_Bundle.ContainedSuperbundle.Name, p_Bundle.Bundle.Path);

        private static ObjectVariant CreatePartitionVariant(BundleManifest p_Bundle, EbxEntry p_Partition) =>
            new(p_Partition, p_Bundle.ContainedSuperbundle.Name, p_Bundle.ContainedBundle.Id);

        public EngineType[] GetSupportedEngines()
        {
            return new[] { EngineType.Frostbite2_0 };
        }
    }
}
