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
        protected string m_GamePath = "";
        
        protected PackageManifest? m_AuthoritativePackage;
        protected List<PackageManifest> m_Packages = new List<PackageManifest>();
        
        protected List<SuperbundleEntry> m_Superbundles = new List<SuperbundleEntry>();
        protected Catalog? m_Catalog;

        protected ConcurrentDictionary<GUID, ChunkEntry> m_Chunks = new();
        protected ConcurrentDictionary<string, BundleManifest> m_Bundles = new();
        protected ConcurrentDictionary<string, CasBundleEntry> m_CasBundles = new();

        private readonly ConcurrentDictionary<string, IMountedObject<IResourceVariant>> m_MountedResources = new();
        private readonly ConcurrentDictionary<uint, string> m_MountedResourceLowerNameHashes = new();
        
        private readonly ConcurrentDictionary<string, IMountedObject> m_MountedPartitions = new();

        // A cas bundle's dbx entries, the editor's text form of its EBX: kept so a rebuilt bundle can
        // list them as the game's does.
        private readonly ConcurrentDictionary<string, IMountedObject> m_MountedDbx = new();
        private readonly ConcurrentDictionary<uint, string> m_MountedPartitionsLowerNameHashes = new();
        private readonly ConcurrentDictionary<GUID, string> m_MountedPartitionsGuids = new();

        // Partitions mounted since the GUID index was last brought up to date. Reading a partition's
        // GUID means opening and decompressing its ebx, so it happens the first time something looks a
        // partition up by GUID, not while mounting.
        private readonly ConcurrentQueue<(IObjectVariant Variant, string Name)> m_PendingPartitionGuids = new();
        private readonly object m_PartitionGuidsLock = new();

        private readonly ConcurrentDictionary<GUID, IMountedObject<IChunkVariant>> m_MountedChunks = new();

        // Every mounted bundle's chunkMeta records, by h32. See IEngineMounter.TryGetChunkMeta.
        private readonly ConcurrentDictionary<int, ChunkEntry.ChunkMetaEntry> m_ChunkMetaByHash = new();

        private readonly HashSet<string> m_MountedSuperbundles = new HashSet<string>();
        private readonly HashSet<string> m_MountedBundles = new HashSet<string>();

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

        public string GetGamePath()
        {
            return m_GamePath;
        }

        public EngineType GetEngineType()
        {
            return EngineType.Frostbite2_0;
        }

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
                throw new ArgumentException($"Could not find a superbundle to mount with the provided name '{p_Superbundle}'.", nameof(p_Superbundle));

            // Now that we know that we do, let's mount it.
            ParseSuperbundle(s_Superbundle, p_AutoMount);

            MarkSuperbundleMounted(p_Superbundle);
        }

        public IEnumerable<string> GetMountedSuperbundles()
        {
            lock (m_MountedSuperbundles)
                return m_MountedSuperbundles.ToArray();
        }

        // The bundle ids and toc-level chunk refs of a superbundle, patch layered first. A complete
        // clone of a level superbundle has to reproduce both, since the terrain streaming chunks live
        // at toc level and the game hangs loading terrain without them.
        public IEnumerable<string> GetSuperbundleBundleIds(string p_Superbundle)
        {
            if (!TryFindSuperbundle(p_Superbundle, out var s_Superbundle))
                yield break;

            var s_Seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var s_Toc in new[] { s_Superbundle.PatchToc, s_Superbundle.Toc })
            {
                if (s_Toc?.Layout?.Bundles == null)
                    continue;

                foreach (var s_Bundle in s_Toc.Layout.Bundles)
                    if (!string.IsNullOrEmpty(s_Bundle.Id) && s_Seen.Add(s_Bundle.Id))
                        yield return s_Bundle.Id;
            }
        }

        public IEnumerable<(GUID Id, Sha1? Sha1)> GetSuperbundleTocChunks(string p_Superbundle)
        {
            if (!TryFindSuperbundle(p_Superbundle, out var s_Superbundle))
                yield break;

            var s_Seen = new HashSet<GUID>();
            foreach (var s_Toc in new[] { s_Superbundle.PatchToc, s_Superbundle.Toc })
            {
                if (s_Toc?.Layout?.Chunks == null)
                    continue;

                foreach (var s_Chunk in s_Toc.Layout.Chunks)
                    if (s_Seen.Add(s_Chunk.Id))
                        yield return (s_Chunk.Id, s_Chunk.Sha1);
            }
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
                { 
                    if (s_Chunk.Meta != null)
                        yield return (s_Chunk.Id, s_Chunk.Meta.AssetNameHash);
                }
            }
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

        public bool TryGetChunkMeta(int p_AssetNameHash, [NotNullWhen(true)] out DbObject? p_Meta)
        {
            p_Meta = m_ChunkMetaByHash.TryGetValue(p_AssetNameHash, out var s_Entry) ? DbObjectConverter.ToDbObject(s_Entry) : null;
            return p_Meta != null;
        }

        public IReadOnlyList<(GUID Guid, DbObject? Meta)>? GetChunksWithBundleMeta(string p_Bundle)
        {
            if (m_CasBundles.ContainsKey(p_Bundle.ToLowerInvariant()) || !m_Bundles.TryGetValue(p_Bundle.ToLowerInvariant(), out var s_Bundle))
                return null;
            var s_Records = s_Bundle.ChunkMeta;
            var s_Out = new List<(GUID, DbObject?)>(s_Bundle.Chunks.Count);
            for (var i = 0; i < s_Bundle.Chunks.Count; i++)
                s_Out.Add((s_Bundle.Chunks[i].Id, i < s_Records.Count ? DbObjectConverter.ToDbObject(s_Records[i]) : null));
            return s_Out;
        }

        private void IndexChunkMeta(IEnumerable<ChunkEntry.ChunkMetaEntry>? p_Records)
        {
            if (p_Records == null)
                return;
            foreach (var s_Record in p_Records)
                if (s_Record.AssetNameHash != 0)
                    m_ChunkMetaByHash.TryAdd(s_Record.AssetNameHash, s_Record);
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
            if (m_PendingPartitionGuids.IsEmpty)
                return;

            lock (m_PartitionGuidsLock)
            {
                var s_Pending = new List<(IObjectVariant Variant, string Name)>();
                while (m_PendingPartitionGuids.TryDequeue(out var s_Entry))
                    s_Pending.Add(s_Entry);

                // Read in parallel, then apply in mount order, so a GUID shared by two partitions
                // resolves to the one mounted last.
                var s_Guids = new GUID[s_Pending.Count];
                Parallel.For(0, s_Pending.Count, i => s_Guids[i] = EbxReader.GetPartitionGuid(s_Pending[i].Variant));

                for (var i = 0; i < s_Pending.Count; i++)
                    m_MountedPartitionsGuids[s_Guids[i]] = s_Pending[i].Name;
            }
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
                    if (m_AuthoritativePackage != null)
                        throw new Exception("Found more than one authoritative packages for game. This is unsupported.");

                    m_AuthoritativePackage = s_Manifest;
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

                // The current EA app / Steam BF3 install (build 1776553, Dec 2026) no longer ships
                // Update/Patch: the patch content is merged into the base Data folder, while the
                // xpack manifests still say "RequireVersion 6". With no authoritative package the
                // base Data IS the patched game, and everything below (catalog, layout.toc,
                // superbundles) already falls back to it. Refusing to mount here made Rime
                // unusable on every up-to-date install.
                if (m_AuthoritativePackage == null)
                    continue;

                if (m_AuthoritativePackage.Version < s_Manifest.RequireVersion)
                    throw new Exception($"Package '{s_Manifest.Name}' requires authoritative package with version {s_Manifest.RequireVersion} but we have version {m_AuthoritativePackage.Version}.");
            }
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
            return GameCatalogContainsEntry(p_Hash);
        }

        public bool GameCatalogContainsEntry(Sha1 p_Hash)
        {
            if (m_Catalog == null)
                return false;
            if (m_Catalog.AuthoritativeCatalog != null && m_Catalog.AuthoritativeCatalog.ContainsEntry(p_Hash))
                return true;
            return m_Catalog.ContainsEntry(p_Hash);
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

            DbObject? s_Meta = null;
            if (p_H32.HasValue)
            {
                s_Meta = new DbObject();
                s_Meta.AddElement(new DbObjectElement("h32", p_H32.Value));

                var s_Inner = new DbObject();
                if (p_FirstMip.HasValue)
                    s_Inner.AddElement(new DbObjectElement("firstMip", p_FirstMip.Value));
                s_Meta.AddElement(new DbObjectElement("meta", s_Inner, false));
            }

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

            // If we have an authoritative package then parse that too.
            if (m_AuthoritativePackage == null) 
                return;

            var s_PatchCatalogPath = Path.Join(GetPackagePath(m_AuthoritativePackage), "cas.cat");

            if (File.Exists(s_PatchCatalogPath))
                m_Catalog.AuthoritativeCatalog = new Catalog(s_PatchCatalogPath);
        }

        protected void DiscoverSuperbundles()
        {
            // Parse the content manifest.
            var s_ContentManifestPath = m_AuthoritativePackage != null
                ? Path.Join(GetPackagePath(m_AuthoritativePackage), "layout.toc")
                : Path.Join(GetMainPackagePath(), "layout.toc");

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

                // If we have an authoritative package then check if there's a patched sb.
                if (m_AuthoritativePackage != null && File.Exists(Path.Join(GetPackagePath(m_AuthoritativePackage), s_Sb.Name + ".toc")))
                {
                    s_SbEntry.PatchPath = Path.Join(GetPackagePath(m_AuthoritativePackage), s_Sb.Name);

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
            var s_Variant = new ChunkVariant(s_ChunkEntry, 0, null, 0, null, p_SbEntry.Name, null);
            var s_MountedObject = new MountedObject<IChunkVariant>(s_Variant, s_ChunkEntry.Id.ToString());

            m_MountedChunks.AddOrUpdate(s_ChunkEntry.Id, s_MountedObject, (p_GUID, p_MountedObject) =>
            {
                p_MountedObject.Own().AddOrUpdateVariant(v => v.GetContainedSuperbundle() == p_SbEntry.Name && v.GetContainedBundle() == null, s_Variant);
                return p_MountedObject;
            });
        }

        protected void ParseSuperbundles()
        {
            Parallel.ForEach(m_Superbundles, p_Superbundle =>
            {
                ParseSuperbundle(p_Superbundle, true);

                MarkSuperbundleMounted(p_Superbundle.Name);
            });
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
            IndexChunkMeta(p_Bundle.Bundle.ChunkMeta);

            // Mount all resources.
            foreach (var s_Resource in p_Bundle.Bundle.ResourceEntries)
            {
                // Create variant. Prefer catalog instead of inline. ContainsEntry seems expensive
                IReadableObjectWithHash? s_Readable = null;
                if (s_Resource.InlineData != null)
                    s_Readable = new InlineReadable(s_Resource.InlineData, s_Resource.Hash, s_Resource.OriginalSize != s_Resource.Size);
                else
                    s_Readable = new CatalogReadable(m_Catalog!, s_Resource.Hash, s_Resource.OriginalSize != s_Resource.Size);
                
                var s_Variant = new ResourceVariant(s_Readable, (ResourceType) s_Resource.ResourceType, s_Resource.Meta,
                    p_Bundle.ContainedSuperbundle.Name, p_Bundle.Bundle.Path);

                // Mount.
                var s_MountedObject = new MountedObject<IResourceVariant>(s_Variant, s_Resource.Name);

                m_MountedResources.AddOrUpdate(s_Resource.Name.ToLowerInvariant(), s_MountedObject, (p_GUID, p_MountedObject) =>
                {
                    // If this was already mounted, just add the variant.
                    p_MountedObject.Own().AddVariant(s_Variant);
                    return p_MountedObject;
                });

                m_MountedResourceLowerNameHashes.AddOrUpdate(
                    RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Resource.Name),
                    s_Resource.Name.ToLowerInvariant(),
                    (_, _) => s_Resource.Name.ToLowerInvariant()
                );
            }

            // Mount all chunks.
            if (p_Bundle.Bundle.ChunkEntries is not null) {
                for (var i = 0; i < p_Bundle.Bundle.ChunkEntries.Length; i++)
                {
                    var s_Chunk = p_Bundle.Bundle.ChunkEntries[i];
                    DbObject? s_Meta = null;

                    // If we have any meta, set it.
                    if (p_Bundle.Bundle.ChunkMeta is not null && p_Bundle.Bundle.ChunkMeta.Length > i)
                        s_Meta = DbObjectConverter.ToDbObject(p_Bundle.Bundle.ChunkMeta[i]);

                    // Create variant. Prefer catalog instead of inline. ContainsEntry seems expensive
                    IReadableObjectWithHash? s_Readable = null;
                    if (s_Chunk.InlineData != null)
                        s_Readable = new InlineReadable(s_Chunk.InlineData, s_Chunk.Hash, s_Chunk.Id.HasCompressionFlag());
                    else 
                        s_Readable = new CatalogReadable(m_Catalog!, s_Chunk.Hash, s_Chunk.Id.HasCompressionFlag());

                    var s_RangeStart = s_Chunk.RangeStart is not null ? (uint)s_Chunk.RangeStart : 0;
                    var s_RangeEnd = s_Chunk.RangeEnd is not null ? (uint)s_Chunk.RangeEnd : (uint)s_Chunk.Size;
                    var s_LogicalOffset = s_Chunk.LogicalOffset is not null ? (uint)s_Chunk.LogicalOffset : 0;
                    var s_Variant = new ChunkVariant(s_Readable, s_RangeStart, s_RangeEnd, s_LogicalOffset, s_Meta, p_Bundle.ContainedSuperbundle.Name,
                        p_Bundle.Bundle.Path);

                    // Mount.
                    var s_MountedObject = new MountedObject<IChunkVariant>(s_Variant, s_Chunk.Id.ToString());

                    m_MountedChunks.AddOrUpdate(s_Chunk.Id, s_MountedObject, (p_GUID, p_MountedObject) =>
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
                var s_DbxObject = new MountedObject(s_DbxVariant, s_Dbx.Name);
                m_MountedDbx.AddOrUpdate(s_Dbx.Name.ToLowerInvariant(), s_DbxObject, (_, p_Existing) =>
                {
                    p_Existing.Own().AddVariant(s_DbxVariant);
                    return p_Existing;
                });
            }

            // Mount all partitions.
            foreach (var s_Partition in p_Bundle.Bundle.EbxEntries)
            {
                // Create variant. Prefer catalog instead of inline. ContainsEntry seems expensive
                IReadableObjectWithHash? s_Readable = null;
                if (s_Partition.InlineData != null)
                    s_Readable = new InlineReadable(s_Partition.InlineData, s_Partition.Hash, s_Partition.OriginalSize != s_Partition.Size);
                else 
                    s_Readable = new CatalogReadable(m_Catalog!, s_Partition.Hash, s_Partition.OriginalSize != s_Partition.Size);
                
                var s_Variant = new ObjectVariant(s_Readable, p_Bundle.ContainedSuperbundle.Name, p_Bundle.Bundle.Path);

                // Mount.
                var s_MountedObject = new MountedObject(s_Variant, s_Partition.Name);

                m_MountedPartitions.AddOrUpdate(s_Partition.Name.ToLowerInvariant(), s_MountedObject, (p_GUID, p_MountedObject) =>
                {
                    // If this was already mounted, just add the variant.
                    p_MountedObject.Own().AddVariant(s_Variant);
                    return p_MountedObject;
                });

                m_MountedPartitionsLowerNameHashes.AddOrUpdate(
                    RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Partition.Name),
                    s_Partition.Name.ToLowerInvariant(),
                    (_, _) => s_Partition.Name.ToLowerInvariant()
                );

                m_PendingPartitionGuids.Enqueue((s_Variant, s_Partition.Name.ToLowerInvariant()));
            }

            
            return true;
        }

        protected bool MountEmbeddedBundle(BundleManifest p_Bundle)
        {
            IndexChunkMeta(p_Bundle.ChunkMeta);

            // Mount all resources.
            foreach (var s_Resource in p_Bundle.Resources)
            {
                // Create variant.
                var s_Variant = new ResourceVariant(s_Resource, (ResourceType) s_Resource.ResourceType, s_Resource.ResourceMeta,
                    p_Bundle.ContainedSuperbundle.Name, p_Bundle.ContainedBundle.Id);

                // Mount.
                var s_MountedObject = new MountedObject<IResourceVariant>(s_Variant, s_Resource.Name);

                m_MountedResources.AddOrUpdate(s_Resource.Name.ToLowerInvariant(), s_MountedObject, (p_GUID, p_MountedObject) =>
                {
                    // If this was already mounted, just add the variant.
                    p_MountedObject.Own().AddVariant(s_Variant);
                    return p_MountedObject;
                });

                m_MountedResourceLowerNameHashes.AddOrUpdate(
                    RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Resource.Name),
                    s_Resource.Name.ToLowerInvariant(),
                    (_, _) => s_Resource.Name.ToLowerInvariant()
                );
            }

            // Mount all chunks.
            foreach (var s_Chunk in p_Bundle.Chunks)
            {
                // Create variant.
                var s_Variant = new ChunkVariant(s_Chunk, s_Chunk.RangeStart, s_Chunk.RangeEnd, s_Chunk.LogicalOffset, s_Chunk.Meta != null ? DbObjectConverter.ToDbObject(s_Chunk.Meta) : null,
                    p_Bundle.ContainedSuperbundle.Name, p_Bundle.ContainedBundle.Id);

                // Mount.
                var s_MountedObject = new MountedObject<IChunkVariant>(s_Variant, s_Chunk.Id.ToString());

                m_MountedChunks.AddOrUpdate(s_Chunk.Id, s_MountedObject, (p_GUID, p_MountedObject) =>
                {
                    // If this was already mounted, just add the variant.
                    p_MountedObject.Own().AddVariant(s_Variant);
                    return p_MountedObject;
                });
            }

            // Mount all partitions.
            foreach (var s_Partition in p_Bundle.Ebx)
            {
                // Create variant.
                var s_Variant = new ObjectVariant(s_Partition, p_Bundle.ContainedSuperbundle.Name, p_Bundle.ContainedBundle.Id);

                // Mount.
                var s_MountedObject = new MountedObject(s_Variant, s_Partition.Name);

                m_MountedPartitions.AddOrUpdate(s_Partition.Name.ToLowerInvariant(), s_MountedObject, (p_GUID, p_MountedObject) =>
                {
                    // If this was already mounted, just add the variant.
                    p_MountedObject.Own().AddVariant(s_Variant);
                    return p_MountedObject;
                });

                m_MountedPartitionsLowerNameHashes.AddOrUpdate(
                    RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Partition.Name),
                    s_Partition.Name.ToLowerInvariant(),
                    (_, _) => s_Partition.Name.ToLowerInvariant()
                );

                m_PendingPartitionGuids.Enqueue((s_Variant, s_Partition.Name.ToLowerInvariant()));
            }

            return true;
        }

        public EngineType[] GetSupportedEngines()
        {
            return new[] { EngineType.Frostbite2_0 };
        }
    }
}
