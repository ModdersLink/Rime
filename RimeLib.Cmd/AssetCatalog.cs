using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;
using RimeLib.Animation.Authoring;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Shader;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Every EBX partition the installed game ships, across all levels and expansions, whatever is mounted.
    /// The index lives in a cache folder and is rebuilt in the background when an installed superbundle
    /// changes. A changed shared asset can affect every level, so the rebuild reads every superbundle again.
    /// Queries answer at once from the last good index.
    /// </summary>
    internal sealed class AssetCatalog
    {
        private const int c_Version = 5;
        private const string c_FileName = "catalog.json.gz";
        private const string c_GroundTextures = "Ground textures";
        private const string c_Vehicle = "VehicleBlueprint";
        private const string c_Variation = "ObjectVariation";

        private static readonly ConcurrentDictionary<string, AssetCatalog> s_Catalogs = new(StringComparer.Ordinal);

        private readonly string m_Path;
        private readonly object m_Lock = new();

        private Snapshot? m_Snapshot;
        private bool m_Loaded;
        private Task? m_Rebuild;
        private string? m_FailedSources;
        private string? m_Error;

        private AssetCatalog(string p_Folder)
        {
            m_Path = Path.Join(p_Folder, c_FileName);
        }

        /// <summary>The catalog cached in a folder, shared by every query in this process.</summary>
        public static AssetCatalog For(string p_Folder) => s_Catalogs.GetOrAdd(Path.GetFullPath(p_Folder), p_Key => new AssetCatalog(p_Key));

        /// <summary>The browser categories in browser order.</summary>
        private static readonly string[] s_Categories =
        [
            "Objects", "Prefab blueprints", "Vehicles", "Weapons", "Soldiers", "Effects", "Levels", "Materials", "Meshes", "Textures", c_GroundTextures, "Sounds",
            "Animations", "Other"
        ];

        /// <summary>The categories general search lists, up to Levels. Reusable records appear only when their category is asked for.</summary>
        private static readonly HashSet<string> s_HighLevelCategories = new(s_Categories[..7], StringComparer.Ordinal);

        /// <summary>The browser category of an EBX type.</summary>
        private static string CategoryOf(string p_Type)
        {
            switch (p_Type)
            {
                case "ObjectBlueprint":
                    return "Objects";
                case "PrefabBlueprint":
                case "SpatialPrefabBlueprint":
                case "LogicPrefabBlueprint":
                    return "Prefab blueprints";
                case c_Vehicle:
                    return "Vehicles";
                case "SoldierBlueprint":
                    return "Soldiers";
                case "EffectBlueprint":
                    return "Effects";
                case "LevelData":
                case "SubWorldData":
                    return "Levels";
                case c_Variation:
                case "MeshVariationDatabase":
                    return "Materials";
            }

            if (p_Type.EndsWith("WeaponBlueprint", StringComparison.Ordinal))
                return "Weapons";
            if (p_Type.EndsWith("MeshAsset", StringComparison.Ordinal))
                return "Meshes";
            if (p_Type.Contains("Material", StringComparison.Ordinal) || p_Type.Contains("Shader", StringComparison.Ordinal))
                return "Materials";
            if (p_Type.Contains("Texture", StringComparison.Ordinal))
                return "Textures";
            if (p_Type.StartsWith("Sound", StringComparison.Ordinal) || p_Type.Contains("Wave", StringComparison.Ordinal))
                return "Sounds";
            if (p_Type.StartsWith("Ant", StringComparison.Ordinal) || p_Type.Contains("Animation", StringComparison.Ordinal))
                return "Animations";

            return "Other";
        }

        /// <summary>
        /// The names of the partitions with these identifiers. An identifier that the game does not have is not in the result.
        /// Waits for the first index.
        /// </summary>
        public IReadOnlyDictionary<string, string> NamesOf(IEngineMounter p_Mounter, IReadOnlySet<string> p_Ids)
        {
            var (s_Snapshot, s_Rebuild, s_Error) = Current(p_Mounter);

            if (s_Snapshot == null && s_Rebuild != null)
            {
                s_Rebuild.Wait();
                (s_Snapshot, _, s_Error) = Current(p_Mounter);
            }

            if (s_Snapshot == null)
                throw new BuildException(BuildError.Unsupported, s_Error ?? "The game has no index of its partitions.");

            return s_Snapshot.Items
                .Where(p_Item => p_Ids.Contains(p_Item.Id))
                .DistinctBy(p_Item => p_Item.Id)
                .ToDictionary(p_Item => p_Item.Id, p_Item => p_Item.Name, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// The last good index, the background rebuild that runs and the last error. Starts a rebuild when there is no index or the
        /// installed superbundles of the mounter's game changed since it was built.
        /// </summary>
        private (Snapshot? Snapshot, Task? Rebuild, string? Error) Current(IEngineMounter p_Mounter)
        {
            bool s_CheckSources;
            lock (m_Lock)
                s_CheckSources = m_Rebuild == null;

            // A running rebuild already has the sources it indexes, so they are checked again only after it ends.
            List<(string Name, string Fingerprint)> s_Sources = [];
            var s_SourcesKey = "";
            if (s_CheckSources)
            {
                s_Sources = ReadSources(p_Mounter);
                s_SourcesKey = SourcesKey(p_Mounter.GetGamePath(), s_Sources);
            }

            lock (m_Lock)
            {
                if (s_CheckSources && m_Rebuild == null && m_Snapshot?.SourcesKey != s_SourcesKey && m_FailedSources != s_SourcesKey)
                {
                    var s_GamePath = p_Mounter.GetGamePath();
                    var s_Engine = p_Mounter.GetEngineType();
                    m_Rebuild = Task.Run(() => Rebuild(s_GamePath, s_Engine, s_Sources, s_SourcesKey));
                }

                return (m_Snapshot, m_Rebuild, m_Error);
            }
        }

        /// <summary>
        /// A page of the last good index, starting a background rebuild first when there is none or the
        /// installed superbundles of the mounter's game changed since it was built. An empty category lists only
        /// the high-level categories. Matches whose file name holds every search word come first.
        /// The facets count every match of the search, categories across all of them and types within the category.
        /// With meshes, the query is only about the object variations that one superbundle has for all of them. With partitions,
        /// it is only about those. With a map, it is only about the partitions of that level, its own before the shared ones.
        /// </summary>
        public CatalogPage Query(IEngineMounter p_Mounter, string p_Search, string p_Category, string p_Type, IReadOnlyList<Guid>? p_Meshes, int p_Offset,
            int p_Limit, string p_Map, List<string>? p_Partitions)
        {
            var (s_Snapshot, s_Rebuild, s_Error) = Current(p_Mounter);
            QueryResult s_Result;

            if (p_Meshes != null)
                s_Result = Match(s_Snapshot?.VariationsOf(p_Meshes) ?? [], p_Search, CategoryOf(c_Variation), p_Type);
            else if (p_Partitions != null)
            {
                var s_Ids = p_Partitions.ToHashSet(StringComparer.OrdinalIgnoreCase);
                var s_Items = s_Snapshot?.Items.Where(p_Item => s_Ids.Contains(p_Item.Id)).ToList() ?? [];
                s_Result = Match(s_Items, p_Search, p_Category, p_Type);
            }
            else if (s_Snapshot?.LastQuery is { } s_Last && s_Last.Search == p_Search && s_Last.Category == p_Category && s_Last.Type == p_Type &&
                     s_Last.Map == p_Map)
                s_Result = s_Last;
            else
            {
                s_Result = Match(s_Snapshot?.Items ?? [], p_Search, p_Category, p_Type, p_Map);

                if (s_Snapshot != null)
                    s_Snapshot.LastQuery = s_Result;
            }

            return new CatalogPage(s_Result.Matches.Count, s_Result.Matches.Skip(p_Offset).Take(p_Limit).ToList(), s_Rebuild != null, s_Error,
                s_Result.Categories, s_Result.Types, s_Snapshot?.CategoryTypes ?? CategoryTypes([]), IWeaponMotionBuilder.Version);
        }

        private static QueryResult Match(List<CatalogItem> p_Items, string p_Search, string p_Category, string p_Type, string p_Map = "")
        {
            if (p_Map.Length > 0)
                p_Items = p_Items.Where(p_Item => p_Item.Maps.Contains(p_Map) || p_Item.SharedMaps.Contains(p_Map)).ToList();

            var s_Terms = p_Search.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            var s_Searched = s_Terms.Length == 0
                ? p_Items
                : p_Items.Where(p_Item => s_Terms.All(p_Term => p_Item.Name.Contains(p_Term, StringComparison.OrdinalIgnoreCase))).ToList();

            var s_InCategory = s_Searched
                .Where(p_Item => p_Category.Length > 0 ? p_Item.Category == p_Category : s_HighLevelCategories.Contains(p_Item.Category))
                .ToList();

            var s_Matches = s_InCategory.Where(p_Item => p_Type.Length == 0 || p_Item.Type == p_Type);
            if (s_Terms.Length > 0)
                s_Matches = s_Matches.OrderBy(p_Item => s_Terms.All(p_Term => FileName(p_Item.Name).Contains(p_Term, StringComparison.OrdinalIgnoreCase)) ? 0 : 1);

            if (p_Map.Length > 0)
                s_Matches = s_Matches.OrderBy(p_Item => p_Item.SharedMaps.Contains(p_Map));

            return new QueryResult(p_Search, p_Category, p_Type, p_Map, s_Matches.ToList(),
                Facets(s_Searched.Select(p_Item => p_Item.Category)), Facets(s_InCategory.Select(p_Item => p_Item.Type)));
        }

        /// <summary>Every category in browser order with the indexed types it holds.</summary>
        private static List<CatalogCategory> CategoryTypes(IEnumerable<CatalogItem> p_Items)
        {
            var s_Types = p_Items.Select(p_Item => (p_Item.Category, p_Item.Type)).Distinct().ToLookup(p_T => p_T.Category, p_T => p_T.Type);
            return s_Categories.Select(p_Name => new CatalogCategory(p_Name, s_Types[p_Name].Order(StringComparer.Ordinal).ToList())).ToList();
        }

        private static string FileName(string p_Name) => p_Name.Substring(p_Name.LastIndexOf('/') + 1);

        private static List<CatalogFacet> Facets(IEnumerable<string> p_Values) => p_Values
            .GroupBy(p_Value => p_Value, StringComparer.Ordinal)
            .Select(p_Group => new CatalogFacet(p_Group.Key, p_Group.Count()))
            .OrderBy(p_Facet => p_Facet.Name, StringComparer.Ordinal)
            .ToList();

        /// <summary>Each superbundle of the game, in layout order, with the size and time of the files it is read from.</summary>
        private static List<(string Name, string Fingerprint)> ReadSources(IEngineMounter p_Mounter)
        {
            return p_Mounter.GetAvailableSuperbundles()
                .Where(p_Superbundle => p_Mounter.GetSuperbundleFiles(p_Superbundle).All(p_File => p_File.StartsWith(p_Mounter.GetGamePath())))
                .Select(p_Superbundle => (p_Superbundle, string.Join("|", p_Mounter.GetSuperbundleFiles(p_Superbundle).Select(FileFingerprint))))
                .ToList();
        }

        private static string FileFingerprint(string p_Path)
        {
            var s_File = new FileInfo(p_Path);
            return s_File.Exists ? $"{p_Path}:{s_File.Length}:{s_File.LastWriteTimeUtc.Ticks}" : $"{p_Path}:-";
        }

        private static string SourcesKey(string p_GamePath, IEnumerable<(string Name, string Fingerprint)> p_Sources)
        {
            var s_Text = new StringBuilder(p_GamePath);
            foreach (var (s_Name, s_Fingerprint) in p_Sources)
                s_Text.Append('\n').Append(s_Name).Append('=').Append(s_Fingerprint);

            return Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(s_Text.ToString())));
        }

        /// <summary>Loads the disk cache on the first run, then indexes the sources it does not match.</summary>
        private void Rebuild(string p_GamePath, EngineType p_Engine, List<(string Name, string Fingerprint)> p_Sources, string p_SourcesKey)
        {
            try
            {
                // Only this task writes the snapshot, so it reads it without the lock.
                if (!m_Loaded)
                {
                    var s_Loaded = Load();
                    lock (m_Lock)
                    {
                        m_Snapshot = s_Loaded;
                        m_Loaded = true;
                    }

                    if (s_Loaded?.SourcesKey == p_SourcesKey)
                        return;
                }

                var s_Stored = Index(p_GamePath, p_Engine, p_Sources, m_Snapshot?.Stored, out var s_Failures);
                var s_Snapshot = new Snapshot(s_Stored, p_SourcesKey);
                lock (m_Lock)
                {
                    m_Snapshot = s_Snapshot;
                    m_Error = s_Failures.Count == 0 ? null : string.Join(" ", s_Failures);
                }

                // Windows refuses to replace the file while another process reads it. This process can use its index even then.
                Save(s_Stored);
            }
            catch (Exception s_Exception)
            {
                lock (m_Lock)
                {
                    m_FailedSources = p_SourcesKey;
                    m_Error = $"Indexing installed assets failed: {s_Exception.GetBaseException().Message}";
                }
            }
            finally
            {
                lock (m_Lock)
                    m_Rebuild = null;
            }
        }

        /// <summary>
        /// Lists the partitions of the superbundles through a mounter of its own, so the selected game keeps what it has
        /// mounted, and reads the identity of each partition content. A superbundle that cannot be read keeps its last good entry.
        /// </summary>
        private static Stored Index(string p_GamePath, EngineType p_Engine, List<(string Name, string Fingerprint)> p_Sources, Stored? p_Previous,
            out List<string> p_Failures)
        {
            var s_Previous = p_Previous?.Game == p_GamePath
                ? p_Previous.Superbundles.ToDictionary(p_Superbundle => p_Superbundle.Name, StringComparer.Ordinal)
                : new Dictionary<string, StoredSuperbundle>();

            var s_Stored = new Stored { Version = c_Version, Game = p_GamePath };
            var s_Unread = new Dictionary<string, IObjectVariant>(StringComparer.Ordinal);
            p_Failures = new List<string>();

            var s_Mounter = EngineInterfaceRegistry.Create<IEngineMounter>(p_Engine);
            s_Mounter.Mount(p_GamePath, false, p_Engine).Wait();

            foreach (var (s_Name, s_Fingerprint) in p_Sources)
            {
                try
                {
                    s_Mounter.MountSuperbundle(s_Name, false).Wait();
                    s_Stored.Superbundles.Add(new StoredSuperbundle
                    {
                        Name = s_Name, Fingerprint = s_Fingerprint, Partitions = ListPartitions(s_Mounter, s_Name, s_Unread),
                        GroundTextures = ListGroundTextures(s_Mounter, s_Name, p_Failures), Variations = ListVariations(s_Mounter, s_Name, p_Failures)
                    });
                }
                catch (Exception s_Exception)
                {
                    // The last good entry keeps its old fingerprint, so a later process retries this superbundle.
                    if (s_Previous.TryGetValue(s_Name, out var s_Unchanged))
                        s_Stored.Superbundles.Add(s_Unchanged);

                    p_Failures.Add($"Superbundle {s_Name} could not be indexed: {s_Exception.GetBaseException().Message}");
                }
            }

            var s_Read = new ConcurrentDictionary<string, Header>(StringComparer.Ordinal);
            if (s_Unread.Count > 0)
            {
                var s_Reader = EngineInterfaceRegistry.Create<IPartitionImportReader>(p_Engine);
                Parallel.ForEach(s_Unread, p_Entry =>
                {
                    if (ReadHeader(s_Reader, p_Entry.Value) is { } s_Header)
                        s_Read[p_Entry.Key] = s_Header;
                });
            }

            foreach (var s_Sha1 in s_Stored.Superbundles.SelectMany(p_Superbundle => p_Superbundle.Partitions).Select(p_Partition => p_Partition.Sha1))
            {
                if (s_Stored.Headers.ContainsKey(s_Sha1))
                    continue;

                if (s_Read.TryGetValue(s_Sha1, out var s_Header) || p_Previous != null && p_Previous.Headers.TryGetValue(s_Sha1, out s_Header))
                    s_Stored.Headers[s_Sha1] = s_Header;
            }

            IndexSharedMaps(s_Stored);
            return s_Stored;
        }

        // An import into a shared bundle can lead to more shared assets, but never into another level.
        private static void IndexSharedMaps(Stored p_Stored)
        {
            var s_ByLevel = p_Stored.Superbundles.ToLookup(p_Superbundle => p_Superbundle.Level);
            var s_Shared = HeadersIn(s_ByLevel[""]).ToLookup(p_Header => new GUID(p_Header.Id));

            foreach (var s_Level in s_ByLevel.Where(p_Level => p_Level.Key.Length > 0))
            {
                var s_Pending = new Stack<Header>(HeadersIn(s_Level));
                while (s_Pending.TryPop(out var s_Header))
                {
                    foreach (var s_Target in s_Header.Imports.SelectMany(p_Import => s_Shared[p_Import]))
                    {
                        s_Target.SharedMaps ??= [];
                        if (s_Target.SharedMaps.Add(s_Level.Key))
                            s_Pending.Push(s_Target);
                    }
                }
            }

            foreach (var s_Header in p_Stored.Headers.Values)
                s_Header.Imports = [];

            return;

            IEnumerable<Header> HeadersIn(IEnumerable<StoredSuperbundle> p_Superbundles) => p_Superbundles
                .SelectMany(p_Superbundle => p_Superbundle.Partitions)
                .Select(p_Partition => p_Stored.Headers.GetValueOrDefault(p_Partition.Sha1))
                .OfType<Header>()
                .Distinct();
        }

        /// <summary>One entry per partition name and content in the superbundle, with the bundles that list it.</summary>
        private static List<StoredPartition> ListPartitions(IEngineMounter p_Mounter, string p_Superbundle,
            Dictionary<string, IObjectVariant> p_Unread)
        {
            var s_Partitions = new Dictionary<(string, string), StoredPartition>();

            foreach (var s_Bundle in p_Mounter.GetBundlesInSuperbundle(p_Superbundle))
            {
                foreach (var (s_Name, s_Variant) in p_Mounter.GetPartitionVariantsInBundle(s_Bundle))
                {
                    if (s_Variant.GetSha1() is not { } s_Hash)
                        continue;

                    var s_Sha1 = s_Hash.ToString().ToLowerInvariant();
                    if (!s_Partitions.TryGetValue((s_Name.ToLowerInvariant(), s_Sha1), out var s_Partition))
                    {
                        s_Partition = new StoredPartition { Name = s_Name, Sha1 = s_Sha1 };
                        s_Partitions.Add((s_Name.ToLowerInvariant(), s_Sha1), s_Partition);
                    }

                    if (!s_Partition.Bundles.Contains(s_Bundle))
                        s_Partition.Bundles.Add(s_Bundle);

                    p_Unread.TryAdd(s_Sha1, s_Variant);
                }
            }

            return s_Partitions.Values.ToList();
        }

        /// <summary>The textures that the ground of the levels in the superbundle shows. None when the ground cannot be read.</summary>
        private static List<string> ListGroundTextures(IEngineMounter p_Mounter, string p_Superbundle, List<string> p_Failures)
        {
            var s_Textures = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                foreach (var s_Bundle in p_Mounter.GetBundlesInSuperbundle(p_Superbundle))
                {
                    foreach (var (s_Name, _) in p_Mounter.GetResourcesInBundle(s_Bundle).Where(p_R => p_R.ResourceType == ResourceType.VisualTerrain).ToList())
                    {
                        p_Mounter.MountBundle(s_Bundle).Wait();
                        if (LevelTerrain.ReadVisual(p_Mounter, s_Name) is not { } s_Visual ||
                            !p_Mounter.TryGetResource(s_Bundle["win32/".Length..] + "/shaderdb", out var s_Database) || s_Database.FirstVariant == null)
                            continue;

                        var s_Resolver = EngineInterfaceRegistry.Create<IShaderResolver>(p_Mounter.GetEngineType());
                        s_Resolver.Initialize(s_Database.FirstVariant, p_Mounter);
                        var s_ByShader = s_Resolver.GetTexturesByShader();
                        s_Textures.UnionWith(s_Visual.Draws.Where(p_D => s_ByShader.ContainsKey(p_D.Shader)).SelectMany(p_D => s_ByShader[p_D.Shader]));
                    }
                }
            }
            catch (Exception s_Exception)
            {
                p_Failures.Add($"The ground textures of superbundle {p_Superbundle} could not be read: {s_Exception.GetBaseException().Message}");
            }

            return s_Textures.ToList();
        }

        /// <summary>
        /// The variations that the superbundle has for each mesh, by the instance of the mesh. A redirected one looks like the
        /// plain mesh.
        /// </summary>
        private static Dictionary<Guid, StoredVariations> ListVariations(IEngineMounter p_Mounter, string p_Superbundle, List<string> p_Failures)
        {
            var s_Reader = p_Mounter.Create<IPartitionConverter>();
            var s_Rules = EngineInterfaceRegistry.Create<IMeshVariationRules>(p_Mounter.GetEngineType());
            var s_Variations = new Dictionary<Guid, StoredVariations>();

            foreach (var (s_Name, s_Variant) in p_Mounter.GetBundlesInSuperbundle(p_Superbundle).SelectMany(p_Mounter.GetPartitionVariantsInBundle)
                         .Where(p_P => p_P.Name.EndsWith("meshvariationdb_win32", StringComparison.OrdinalIgnoreCase)).DistinctBy(p_P => p_P.Variant.GetSha1()))
            {
                try
                {
                    var s_Database = s_Reader.FromPartitionObject(s_Name, s_Variant);

                    foreach (var (s_Mesh, s_Hash, _) in s_Rules.ReadEntries(s_Database).Where(p_E => p_E.VariationHash != 0))
                        Of(s_Mesh)?.Own.Add(s_Hash);
                    foreach (var (s_Mesh, s_Hash) in s_Rules.ReadRedirects(s_Database))
                        Of(s_Mesh)?.Redirected.Add(s_Hash);
                }
                catch (Exception s_Exception)
                {
                    p_Failures.Add($"The variations in {s_Name} could not be read: {s_Exception.GetBaseException().Message}");
                }
            }

            return s_Variations;

            StoredVariations? Of(CtrRefBase p_Mesh)
            {
                if (p_Mesh.InstanceId is not DataContainerId.Guid s_Id)
                    return null;

                var s_Key = new Guid(s_Id.Id.Id);
                if (!s_Variations.TryGetValue(s_Key, out var s_Found))
                    s_Variations[s_Key] = s_Found = new StoredVariations();
                return s_Found;
            }
        }

        private static Header? ReadHeader(IPartitionImportReader p_Reader, IObjectVariant p_Variant)
        {
            try
            {
                var (s_Partition, s_Type, s_Imports) = p_Reader.ReadIdentity(p_Variant);
                return new Header
                {
                    Id = s_Partition.ToString(), Type = s_Type ?? "", Imports = s_Imports,
                    Vehicle = s_Type == c_Vehicle ? p_Reader.ReadVehicleMenu(p_Variant) : null
                };
            }
            catch (Exception)
            {
                // An unreadable partition is left out of the catalog and read again on the next rebuild.
                return null;
            }
        }

        private Snapshot? Load()
        {
            if (!File.Exists(m_Path))
                return null;

            try
            {
                using var s_File = new GZipStream(File.OpenRead(m_Path), CompressionMode.Decompress);
                var s_Stored = JsonSerializer.Deserialize<Stored>(s_File);
                if (s_Stored?.Version != c_Version)
                    return null;

                // An incomplete superbundle does not match its files, so it is read again.
                var s_Sources = s_Stored.Superbundles.Select(p_Superbundle => (p_Superbundle.Name,
                    p_Superbundle.IsComplete(s_Stored.Headers) ? p_Superbundle.Fingerprint : ""));

                return new Snapshot(s_Stored, SourcesKey(s_Stored.Game, s_Sources));
            }
            catch (Exception s_Exception) when (s_Exception is IOException or InvalidDataException or JsonException)
            {
                // A damaged cache is rebuilt.
                return null;
            }
        }

        private void Save(Stored p_Stored)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(m_Path)!);

            // Other processes can write the same index at the same time.
            var s_Temporary = $"{m_Path}.{Environment.ProcessId}.tmp";
            using (var s_File = new GZipStream(File.Create(s_Temporary), CompressionLevel.Fastest))
                JsonSerializer.Serialize(s_File, p_Stored);

            File.Move(s_Temporary, m_Path, true);
        }

        /// <summary>A stored index and the partitions it lists, one per name from the first superbundle that lists it.</summary>
        private sealed class Snapshot
        {
            public Stored Stored { get; }
            public string SourcesKey { get; }
            public List<CatalogItem> Items { get; }

            public List<CatalogCategory> CategoryTypes { get; }

            /// <summary>The matches of the last query, so paging through them does not search again.</summary>
            public QueryResult? LastQuery { get; set; }

            public Snapshot(Stored p_Stored, string p_SourcesKey)
            {
                Stored = p_Stored;
                SourcesKey = p_SourcesKey;

                var s_Ground = p_Stored.Superbundles.SelectMany(p_S => p_S.GroundTextures ?? []).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var s_Items = new Dictionary<string, (CatalogItem Item, SortedSet<string> Hashes)>(StringComparer.OrdinalIgnoreCase);
                foreach (var s_Superbundle in p_Stored.Superbundles)
                {
                    var s_Map = s_Superbundle.Level;
                    foreach (var s_Partition in s_Superbundle.Partitions)
                    {
                        if (!p_Stored.Headers.TryGetValue(s_Partition.Sha1, out var s_Header) || s_Header.Type.Length == 0)
                            continue;

                        if (!s_Items.TryGetValue(s_Partition.Name, out var s_Entry))
                        {
                            var s_Category = s_Ground.Contains(s_Partition.Name) ? c_GroundTextures : CategoryOf(s_Header.Type);
                            s_Entry = (new CatalogItem(s_Partition.Name, s_Header.Type, s_Category, s_Header.Id, s_Superbundle.Name,
                                    new List<string>(), "", s_Header.Vehicle),
                                new SortedSet<string>(StringComparer.Ordinal));
                            s_Items.Add(s_Partition.Name, s_Entry);
                        }

                        if (s_Map.Length > 0 && !s_Entry.Item.Maps.Contains(s_Map))
                            s_Entry.Item.Maps.Add(s_Map);
                        if (s_Header.SharedMaps != null)
                            s_Entry.Item.SharedMaps.AddRange(s_Header.SharedMaps.Except(s_Entry.Item.SharedMaps));

                        if (s_Entry.Item.Source != s_Superbundle.Name)
                        {
                            // A dependency loads from its source alone, so the bundles and contents of other superbundles cannot be used.
                            continue;
                        }

                        s_Entry.Item.Bundles.AddRange(s_Partition.Bundles.Where(p_Bundle => !s_Entry.Item.Bundles.Contains(p_Bundle)));
                        s_Entry.Hashes.Add(s_Partition.Sha1);
                    }
                }

                foreach (var (s_Item, _) in s_Items.Values)
                    s_Item.SharedMaps.RemoveAll(s_Item.Maps.Contains);

                Items = s_Items.Values
                    .Select(p_Entry => p_Entry.Item with { Revision = Revision(p_Entry.Hashes) })
                    .OrderBy(p_Item => p_Item.Name, StringComparer.OrdinalIgnoreCase)
                    .ToList();
                CategoryTypes = AssetCatalog.CategoryTypes(Items);
            }

            /// <summary>
            /// The object variations that a superbundle has for all these meshes, each from the first one that has it. One that
            /// changes none of them is not in the list.
            /// </summary>
            public List<CatalogItem> VariationsOf(IReadOnlyList<Guid> p_Meshes)
            {
                var s_Items = new Dictionary<string, CatalogItem>(StringComparer.Ordinal);

                foreach (var s_Superbundle in Stored.Superbundles)
                {
                    var s_OfMeshes = p_Meshes.Select(p_M => s_Superbundle.Variations?.GetValueOrDefault(p_M) ?? new StoredVariations()).ToList();
                    var s_Hashes = s_OfMeshes.SelectMany(p_V => p_V.Own).Where(p_H => s_OfMeshes.All(p_V => p_V.Own.Contains(p_H) || p_V.Redirected.Contains(p_H)))
                        .ToHashSet();
                    if (s_Hashes.Count == 0)
                        continue;

                    foreach (var s_Partition in s_Superbundle.Partitions)
                    {
                        if (Stored.Headers.TryGetValue(s_Partition.Sha1, out var s_Header) && s_Header.Type == c_Variation &&
                            s_Hashes.Contains(RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Partition.Name)))
                            s_Items.TryAdd(s_Header.Id, new CatalogItem(s_Partition.Name, c_Variation, CategoryOf(c_Variation), s_Header.Id, s_Superbundle.Name,
                                s_Partition.Bundles, s_Partition.Sha1, null));
                    }
                }

                return s_Items.Values.OrderBy(p_Item => p_Item.Name, StringComparer.OrdinalIgnoreCase).ToList();
            }

            /// <summary>The content hash, or a hash of the distinct contents when installed variants differ.</summary>
            private static string Revision(SortedSet<string> p_Hashes) => p_Hashes.Count == 1
                ? p_Hashes.Min!
                : Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes(string.Join(",", p_Hashes)))).ToLowerInvariant();
        }

        private sealed class Stored
        {
            public int Version { get; set; }
            public string Game { get; set; } = "";
            public List<StoredSuperbundle> Superbundles { get; set; } = new();

            /// <summary>The identity read from each partition content, by its lower-case SHA1.</summary>
            public Dictionary<string, Header> Headers { get; set; } = new(StringComparer.Ordinal);
        }

        private sealed class StoredSuperbundle
        {
            public string Name { get; set; } = "";
            public string Fingerprint { get; set; } = "";

            /// <summary>The level that the superbundle belongs to, such as MP_007. Empty for a shared one.</summary>
            [JsonIgnore]
            public string Level
            {
                get
                {
                    var s_Path = Name.Split('/');
                    var s_Index = Array.FindIndex(s_Path, p_Name => p_Name.Equals("levels", StringComparison.OrdinalIgnoreCase));
                    return s_Index >= 0 && s_Index + 1 < s_Path.Length ? s_Path[s_Index + 1].ToUpperInvariant() : "";
                }
            }

            public List<StoredPartition> Partitions { get; set; } = new();

            /// <summary>Null in an index from before the category for them.</summary>
            public List<string>? GroundTextures { get; set; }

            /// <summary>Null in an index from before them.</summary>
            public Dictionary<Guid, StoredVariations>? Variations { get; set; }

            /// <summary>Whether the identities of all its contents, its ground textures and its variations were read.</summary>
            public bool IsComplete(IReadOnlyDictionary<string, Header> p_Headers) =>
                GroundTextures != null && Variations != null && Partitions.All(p_Partition => p_Headers.ContainsKey(p_Partition.Sha1));
        }

        private sealed class StoredVariations
        {
            /// <summary>Those with materials of their own.</summary>
            public HashSet<uint> Own { get; set; } = [];

            /// <summary>Those that look like the plain mesh.</summary>
            public HashSet<uint> Redirected { get; set; } = [];
        }

        private sealed class StoredPartition
        {
            public string Name { get; set; } = "";
            public string Sha1 { get; set; } = "";
            public List<string> Bundles { get; set; } = new();
        }

        private sealed class Header
        {
            public string Id { get; set; } = "";
            public string Type { get; set; } = "";
            public VehicleMenu? Vehicle { get; set; }

            /// <summary>The levels that import a shared partition, also through other shared partitions.</summary>
            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            public HashSet<string>? SharedMaps { get; set; }

            /// <summary>Only there until <see cref="IndexSharedMaps"/> has read them. They would double the size of the cache.</summary>
            [JsonIgnore]
            public IReadOnlyCollection<GUID> Imports { get; set; } = [];
        }

        private sealed record QueryResult(string Search, string Category, string Type, string Map, List<CatalogItem> Matches, List<CatalogFacet> Categories,
            List<CatalogFacet> Types);
    }

    /// <summary>Maps are the levels with the partition in a superbundle of their own. SharedMaps only import it from a shared one.</summary>
    internal sealed record CatalogItem(string Name, string Type, string Category, string Id, string Source, List<string> Bundles, string Revision,
        VehicleMenu? Vehicle)
    {
        public List<string> Maps { get; } = [];
        public List<string> SharedMaps { get; } = [];
    }

    internal sealed record CatalogFacet(string Name, int Count);

    /// <summary>A browser category and the EBX types in it.</summary>
    internal sealed record CatalogCategory(string Name, List<string> Types);

    /// <summary>MotionBuilder is <see cref="IWeaponMotionBuilder.Version"/>. The editor compares it with the motions that a project keeps.</summary>
    internal sealed record CatalogPage(int Total, List<CatalogItem> Items, bool Indexing, string? Error, List<CatalogFacet> Categories,
        List<CatalogFacet> Types, List<CatalogCategory> CategoryTypes, int MotionBuilder);
}
