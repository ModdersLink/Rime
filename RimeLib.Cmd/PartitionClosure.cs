using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Mesh.Sets;
using RimeLib.Serialization;
using RimeLib.Texture;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Adds existing partitions to a bundle with everything the game reaches for once they load.
    ///
    /// The closure has three layers. A bundle that stops after the first one still crashes:
    ///  1. EBX instance fields: other partitions, resources named after an Asset, chunk guids.
    ///  2. Chunk guids read out of a resource payload (MeshSet lods, DxTexture mips).
    ///  3. Resource names read out of a resource payload (terrain, Enlighten).
    ///
    /// Anything a dependency bundle already carries is skipped, so the level's own copy wins and
    /// nothing is registered twice. What the bundle already holds counts as done, so adding a
    /// second root does not re-walk the first one's closure.
    /// </summary>
    public sealed class PartitionClosure
    {
        /// <summary>What one root added, and the references it could not resolve.</summary>
        public sealed record Result(int Partitions, int Resources, int Chunks, int Meshes, int Skipped, int Walked, IReadOnlyList<string> Unresolved);

        private readonly Queue<string> m_PartitionQueue = new();
        private readonly Queue<string> m_ResourceQueue = new();
        // AssetName picks the variant, and is set only for a chunk named by a resource payload.
        // Origin is for the log, so a chunk traces back to whatever asked for it.
        private readonly Queue<(GUID Id, string? AssetName, string Origin)> m_ChunkQueue = new();

        private readonly HashSet<string> m_SeenPartitions = new(StringComparer.OrdinalIgnoreCase);
        // The partition that first referenced each queued one, for the log.
        private readonly Dictionary<string, string> m_ReferencedFrom = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> m_SeenResources = new(StringComparer.OrdinalIgnoreCase);
        // The bundle each added resource's copy came from: its chunks are taken from the same bundle (see ProcessChunk).
        private readonly Dictionary<string, string> m_ResourceBundles = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<GUID> m_SeenChunks = new();

        private readonly List<string> m_Unresolved = new();

        private HashSet<string> m_ExcludedPartitions = new(StringComparer.OrdinalIgnoreCase);
        private HashSet<string> m_ExcludedResources = new(StringComparer.OrdinalIgnoreCase);

        // Excluded partitions whose references are still walked: those only walked dependency
        // bundles carry.
        private HashSet<string> m_WalkedPartitions = new(StringComparer.OrdinalIgnoreCase);
        // The partitions of bundles of this superbundle that are loaded before this one.
        private Dictionary<string, IReadableObject> m_BuiltPartitions = new(StringComparer.OrdinalIgnoreCase);
        private readonly LoadedNames m_LoadedNames;
        private readonly string[] m_SkipPrefixes;

        private readonly BundleBuildingContext m_Context;
        private readonly IEngineMounter m_Mounter;
        private readonly AssetReferenceScanner m_Scanner;
        private readonly TextWriter m_Log;

        private int m_AddedPartitions;
        private int m_AddedResources;
        private int m_AddedChunks;
        private int m_AddedMeshes;
        private int m_Skipped;
        private int m_Walked;

        private PartitionClosure(BundleBuildingContext p_Context, IEngineMounter p_Mounter, AssetReferenceScanner p_Scanner, string[] p_SkipPrefixes, TextWriter p_Log)
        {
            m_Context = p_Context;
            m_Mounter = p_Mounter;
            m_Scanner = p_Scanner;
            m_SkipPrefixes = p_SkipPrefixes;
            m_Log = p_Log;
            m_LoadedNames = new LoadedNames(p_Mounter, EngineInterfaceRegistry.Create<IPartitionConverter>(p_Mounter.GetEngineType()),
                p_Name => m_BuiltPartitions.GetValueOrDefault(p_Name) ?? m_Context.GetPartitions().GetValueOrDefault(p_Name.ToLowerInvariant()));
        }

        /// <summary>
        /// A closure over the bundle being built, from the game mounted as <paramref name="p_Id"/>.
        /// Null, with the reason written to <paramref name="p_Log"/>, when there is no such game or it
        /// is another engine's.
        /// </summary>
        /// <param name="p_SkipPrefixes">Partition name prefixes left out of the closure.</param>
        /// <param name="p_Log">Each item added, and the warnings.</param>
        public static PartitionClosure? Create(BundleBuildingContext p_Context, int p_Id, IReadOnlyList<string> p_SkipPrefixes, TextWriter p_Log)
        {
            var s_SbBuildingContext = (SbBuildingContext)p_Context.Parent!;
            var s_BaseContext = (BaseContext)s_SbBuildingContext.Parent!;

            if (!s_BaseContext.GetMounters().TryGetValue(p_Id, out var s_Mounter))
            {
                p_Log.WriteLine($"Id ({p_Id}) is not valid, ensure you mounted a game first.");
                return null;
            }

            if (s_Mounter.GetEngineType() != s_SbBuildingContext.EngineType)
            {
                p_Log.WriteLine($"Cross-engine support has not been added, ({s_Mounter.GetEngineType()} != {s_SbBuildingContext.EngineType})");
                return null;
            }

            var s_PartitionConverter = s_BaseContext.PartitionsOf(s_Mounter).Reader;

            ITextureConverter? s_TextureConverter = null;
            try
            {
                s_TextureConverter = EngineInterfaceRegistry.Create<ITextureConverter>(s_SbBuildingContext.EngineType);
            }
            catch (Exception s_Ex)
            {
                // Without it every texture ships its header and no pixels, so warn instead of
                // quietly building a bundle of blank textures.
                p_Log.WriteLine($"WARN: no texture converter ({s_Ex.Message}). Texture chunks will not be resolved.");
            }

            IMeshSetCodec? s_MeshCodec = null;
            try
            {
                s_MeshCodec = EngineInterfaceRegistry.Create<IMeshSetCodec>(s_SbBuildingContext.EngineType);
            }
            catch (Exception s_Ex)
            {
                // Same as textures: without it every mesh ships without its streamed geometry.
                p_Log.WriteLine($"WARN: no mesh codec ({s_Ex.Message}). Mesh chunks will not be resolved.");
            }

            var s_Scanner = new AssetReferenceScanner(s_Mounter, s_PartitionConverter, s_TextureConverter, s_MeshCodec)
            {
                BindMeshVariationTextures = p_Context.BindMeshVariationTextures,
            };

            var s_Closure = new PartitionClosure(p_Context, s_Mounter, s_Scanner, p_SkipPrefixes.ToArray(), p_Log);
            s_Closure.WarnOnPartialMount(p_Log);
            s_Closure.CollectExclusions();
            Timed("mvdb index", () => { MeshVariationDbIndex.Build(s_Mounter, s_PartitionConverter, p_Log); return 0; });
            return s_Closure;
        }

        /// <summary>Adds the named partition, even if the bundle already holds it, and its closure.</summary>
        public Result Add(string p_Name)
        {
            CollectPresent();
            return AddOne(p_Name);
        }

        /// <summary>Adds resources with what they need, but no partition: for a bundle whose partitions another one holds.</summary>
        public Result AddResources(IEnumerable<string> p_Names)
        {
            CollectPresent();
            Begin();
            m_ResourcesOnly = true;
            foreach (var s_Name in p_Names)
                m_ResourceQueue.Enqueue(s_Name.ToLowerInvariant());
            Drain();
            m_ResourcesOnly = false;
            return Summary();
        }

        private bool m_ResourcesOnly;

        private void CollectPresent()
        {
            m_SeenPartitions.Clear();
            m_SeenResources.Clear();
            m_SeenChunks.Clear();
            m_SeenPartitions.UnionWith(m_Context.GetPartitions().Keys);
            m_SeenResources.UnionWith(m_Context.GetResources().Keys);
            m_SeenChunks.UnionWith(m_Context.GetChunks().Keys);
        }

        private void Begin()
        {
            m_PartitionQueue.Clear();
            m_ResourceQueue.Clear();
            m_ChunkQueue.Clear();
            m_ReferencedFrom.Clear();
            m_Unresolved.Clear();
            m_ResourceBundles.Clear();
            m_AddedPartitions = m_AddedResources = m_AddedChunks = m_AddedMeshes = m_Skipped = m_Walked = 0;
        }

        private Result Summary() => new(m_AddedPartitions, m_AddedResources, m_AddedChunks, m_AddedMeshes, m_Skipped, m_Walked, m_Unresolved.ToList());

        private Result AddOne(string p_Name)
        {
            Begin();
            var s_Root = p_Name.ToLowerInvariant();
            m_SeenPartitions.Remove(s_Root);
            m_PartitionQueue.Enqueue(s_Root);
            Drain();
            return Summary();
        }

        private void Drain()
        {
            while (m_PartitionQueue.Count > 0 || m_ResourceQueue.Count > 0 || m_ChunkQueue.Count > 0)
            {
                while (m_PartitionQueue.Count > 0)
                    ProcessPartition(m_PartitionQueue.Dequeue());

                while (m_ResourceQueue.Count > 0)
                    ProcessResource(m_ResourceQueue.Dequeue());

                while (m_ChunkQueue.Count > 0)
                {
                    var (s_Id, s_AssetName, s_Origin) = m_ChunkQueue.Dequeue();
                    ProcessChunk(s_Id, s_AssetName, s_Origin);
                }
            }
        }

        /// <summary>
        /// Adds each of the named partitions with its closure, and reports what they could not
        /// resolve to <paramref name="p_Writer"/>. For commands that add what another step found.
        /// </summary>
        public void AddAll(IEnumerable<string> p_Names, TextWriter p_Writer)
        {
            // What one name added or could not find counts as done for the next ones.
            CollectPresent();

            var s_Unresolved = new List<string>();
            foreach (var s_Name in p_Names)
                s_Unresolved.AddRange(AddOne(s_Name).Unresolved);

            if (s_Unresolved.Count == 0)
                return;

            p_Writer.WriteLine($"{s_Unresolved.Count} reference(s) in their closure could not be resolved:");
            foreach (var s_Line in s_Unresolved.Distinct())
                p_Writer.WriteLine($"  {s_Line}");
        }

        /// <summary>
        /// A partial mount makes the closure wrong in two ways, and only one of them is visible.
        /// A referenced partition in an unmounted superbundle is reported as unresolved, which strict
        /// mode catches. A MeshVariationDatabase in an unmounted superbundle is simply absent from the
        /// index, so the meshes it binds ship without their textures and nothing reports it.
        /// </summary>
        private void WarnOnPartialMount(TextWriter p_Writer)
        {
            var s_Mounted = m_Mounter.GetMountedSuperbundles().Count();
            var s_Available = m_Mounter.GetAvailableSuperbundles().Count();

            if (s_Mounted >= s_Available)
                return;

            p_Writer.WriteLine($"WARN: {s_Mounted} of {s_Available} superbundles mounted. References and mesh textures outside them cannot be found. Mount the game with automount for a complete closure.");
        }

        /// <summary>
        /// A dependency bundle is declared loaded before ours, so everything it carries is already
        /// there and a second copy registers it twice.
        ///
        /// Chunks are deliberately not excluded. A bundle-resident chunk resolves through a hash
        /// table the engine builds per bundle, so a chunk in the level's bundle is not reachable
        /// from ours, and a miss on that path hangs retail instead of failing.
        /// </summary>
        private void CollectExclusions() => Timed("dependency coverage", () => { CollectExclusionsUntimed(); return 0; });

        private void CollectExclusionsUntimed()
        {
            // The same for every root of the bundle, so worked out once.
            if (m_Context.Coverage is { } s_Coverage && s_Coverage.Mounter == m_Mounter)
            {
                (m_ExcludedPartitions, m_ExcludedResources, m_WalkedPartitions, m_BuiltPartitions) = (s_Coverage.Partitions, s_Coverage.Resources, s_Coverage.Walked, s_Coverage.Built);
                return;
            }

            var s_Walked = m_Context.GetWalkedDependencyBundles();
            var s_SelfContained = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var s_Bundle in m_Context.GetDependencyBundles())
            {
                foreach (var (s_Name, s_Object) in ((SbBuildingContext)m_Context.Parent!).GetBuiltBundle(s_Bundle)?.Partitions ?? [])
                    m_BuiltPartitions.TryAdd(s_Name, s_Object);
                AddBundleCoverage(s_Bundle, m_ExcludedPartitions, m_ExcludedResources);
                if (s_Walked.Contains(s_Bundle))
                    AddBundleCoverage(s_Bundle, m_WalkedPartitions, new HashSet<string>());
                else
                    AddBundleCoverage(s_Bundle, s_SelfContained, new HashSet<string>());
            }
            m_WalkedPartitions.ExceptWith(s_SelfContained);

            // what the target already has loaded without a bundle naming it (add_loaded_content)
            m_ExcludedPartitions.UnionWith(m_Context.GetLoadedPartitions());
            m_ExcludedResources.UnionWith(m_Context.GetLoadedResources());
            m_WalkedPartitions.ExceptWith(m_Context.GetLoadedPartitions());

            CollectScenarioExclusions();

            if (m_ExcludedPartitions.Count > 0 || m_ExcludedResources.Count > 0)
                m_Log.WriteLine($"Dependency bundles cover {m_ExcludedPartitions.Count} partition(s) and {m_ExcludedResources.Count} resource(s).");

            m_Context.Coverage = new DependencyCoverage(m_Mounter, m_ExcludedPartitions, m_ExcludedResources, m_WalkedPartitions, m_BuiltPartitions);
        }

        /// <summary>
        /// Scenarios are mutually exclusive loadouts, so only what every one of them carries is
        /// certain to be there. That is the intersection, not the union: anything a single scenario
        /// lacks has to ship, or the bundle breaks on that one.
        /// </summary>
        private void CollectScenarioExclusions()
        {
            var s_Scenarios = m_Context.GetScenarios();

            if (s_Scenarios.Count == 0)
                return;

            HashSet<string>? s_Shared = null;
            HashSet<string>? s_SharedResources = null;

            foreach (var s_Scenario in s_Scenarios)
            {
                var s_Partitions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var s_Resources = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var s_Bundle in s_Scenario.Value)
                {
                    if (!BundleExists(s_Bundle, s_Scenario.Key))
                        continue;

                    AddBundleCoverage(s_Bundle, s_Partitions, s_Resources);
                }

                if (s_Shared == null)
                {
                    s_Shared = s_Partitions;
                    s_SharedResources = s_Resources;
                    continue;
                }

                s_Shared.IntersectWith(s_Partitions);
                s_SharedResources!.IntersectWith(s_Resources);
            }

            m_ExcludedPartitions.UnionWith(s_Shared!);
            m_ExcludedResources.UnionWith(s_SharedResources!);

            m_Log.WriteLine(
                $"{s_Scenarios.Count} scenario(s) all carry {s_Shared!.Count} partition(s) and {s_SharedResources!.Count} resource(s).");
        }

        /// <summary>
        /// An unknown bundle enumerates as empty rather than failing, which would silently empty the
        /// intersection and turn the whole gate off. A named scenario bundle has to exist.
        /// </summary>
        private bool BundleExists(string p_Bundle, string p_Scenario)
        {
            if (m_Mounter.GetAvailableBundles().Contains(p_Bundle, StringComparer.OrdinalIgnoreCase))
                return true;

            if (m_Mounter.GetAvailableSuperbundles().Contains(p_Bundle, StringComparer.OrdinalIgnoreCase))
            {
                m_Log.WriteLine(
                    $"WARN: scenario '{p_Scenario}' names superbundle '{p_Bundle}', which is not a bundle. Only some of a superbundle's bundles load at once. Name the bundles that load.");
            }
            else
            {
                m_Log.WriteLine($"WARN: scenario '{p_Scenario}' names unknown bundle '{p_Bundle}'.");
            }

            return false;
        }

        /// <summary>
        /// What a dependency bundle carries: one built earlier into this superbundle (a level's main
        /// bundle, for its sub-worlds), or the mounted game's.
        /// </summary>
        private void AddBundleCoverage(string p_Bundle, HashSet<string> p_Partitions, HashSet<string> p_Resources)
        {
            if (((SbBuildingContext)m_Context.Parent!).GetBuiltBundle(p_Bundle) is { } s_Built)
            {
                p_Partitions.UnionWith(s_Built.Partitions.Keys);
                p_Resources.UnionWith(s_Built.Resources.Keys);
                return;
            }

            try
            {
                foreach (var s_Partition in m_Mounter.GetPartitionsInBundle(p_Bundle))
                    p_Partitions.Add(s_Partition);

                foreach (var s_Resource in m_Mounter.GetResourcesInBundle(p_Bundle))
                    p_Resources.Add(s_Resource.Name);
            }
            catch (Exception s_Ex)
            {
                m_Log.WriteLine($"WARN: could not enumerate dependency bundle '{p_Bundle}': {s_Ex.Message}");
            }
        }

        /// <summary>Where closure time goes, summed over every closure since the last <see cref="ProfileReport"/>.</summary>
        public static readonly Dictionary<string, (long Ticks, int Count)> Profile = new();

        private static T Timed<T>(string p_What, Func<T> p_Fn)
        {
            var s_Start = System.Diagnostics.Stopwatch.GetTimestamp();
            try { return p_Fn(); }
            finally
            {
                var s_Ticks = System.Diagnostics.Stopwatch.GetTimestamp() - s_Start;
                lock (Profile) { Profile.TryGetValue(p_What, out var s_P); Profile[p_What] = (s_P.Ticks + s_Ticks, s_P.Count + 1); }
            }
        }

        public static string ProfileReport()
        {
            lock (Profile)
                return string.Join(Environment.NewLine, Profile.OrderByDescending(p_P => p_P.Value.Ticks)
                    .Select(p_P => $"  {p_P.Key,-28} {p_P.Value.Ticks / (double)System.Diagnostics.Stopwatch.Frequency,8:0.00} s  x{p_P.Value.Count}"));
        }

        private void ProcessPartition(string p_Name)
        {
            if (!m_SeenPartitions.Add(p_Name))
                return;

            if (IsSkippedByPrefix(p_Name))
            {
                m_Skipped++;
                return;
            }

            // A self-contained dependency bundle brings its own closure, so there is nothing left to
            // walk here. A walked one does not: its content's references still ship with us.
            if (m_ExcludedPartitions.Contains(p_Name))
            {
                m_Skipped++;
                if (m_WalkedPartitions.Contains(p_Name) && m_Mounter.TryGetPartition(p_Name, out var s_Walked))
                {
                    m_Walked++;
                    Enqueue(m_Scanner.ScanPartition(p_Name, s_Walked.FirstVariant), p_Name);
                }
                return;
            }

            IMountedObject? s_Partition = null;
            if (!Timed("lookup partition", () => m_Mounter.TryGetPartition(p_Name, out s_Partition)) || s_Partition == null)
            {
                m_Unresolved.Add($"partition {p_Name}");
                return;
            }

            var s_Variant = m_Context.Cas()
                ? s_Partition.Variants.FirstOrDefault(p_V => p_V.Cas && p_V.GetContainedBundle() != null) ?? s_Partition.FirstVariant
                : s_Partition.FirstVariant;

            m_Context.AddPartition(p_Name, s_Variant);
            m_AddedPartitions++;
            m_Log.WriteLine(m_ReferencedFrom.TryGetValue(p_Name, out var s_From) ? $"PART {p_Name} <- {s_From}" : $"PART {p_Name}");

            var s_References = Timed("scan partition", () => m_Scanner.ScanPartition(p_Name, s_Variant));
            if (s_References.PartitionGuids.Exists(p_G => m_LoadedNames.For(p_G) != null))
                PointAtLoaded(p_Name, s_Variant);
            Enqueue(s_References, p_Name);
            if (s_References.TypeName == c_Screen)
                EnqueueNamed($"ui/assets/{p_Name[(p_Name.LastIndexOf('/') + 1)..]}", p_Name);
        }

        /// <summary>Puts a copy of the partition in its place whose references lead to what is loaded (<see cref="LoadedNames"/>).</summary>
        private void PointAtLoaded(string p_Name, IObjectVariant p_Variant)
        {
            // Others read the parsed one, so this one is parsed anew.
            var s_Partition = EngineInterfaceRegistry.Create<IPartitionConverter>(m_Mounter.GetEngineType()).FromPartitionObject(p_Name, p_Variant);
            var s_Counts = LoadedNames.Point(s_Partition, m_LoadedNames.For);
            m_Context.AddPartition(p_Name, new BundlePartitionVariant(new MemoryObject(((SbBuildingContext)m_Context.Parent!).Partitions.Writer.ToBytes(s_Partition)), m_Context.BundleName));
            foreach (var s_Line in LoadedNames.Lines(s_Counts))
                m_Log.WriteLine($"{s_Line}, from {p_Name}");
        }

        /// <summary>A screen of the interface: the game draws it with the movie of its name, which nothing refers to.</summary>
        private const string c_Screen = "UIScreenAsset";

        /// <summary>Queues what the game finds by name: the partition, if there is one, and the resource.</summary>
        private void EnqueueNamed(string p_Name, string p_From)
        {
            m_ResourceQueue.Enqueue(p_Name);
            if (m_ResourcesOnly || !m_Mounter.TryGetPartition(p_Name, out _) || m_SeenPartitions.Contains(p_Name))
                return;

            m_ReferencedFrom.TryAdd(p_Name, p_From);
            m_PartitionQueue.Enqueue(p_Name);
        }

        private void ProcessResource(string p_Name)
        {
            if (!m_SeenResources.Add(p_Name))
                return;

            if (IsSkippedByPrefix(p_Name) || m_ExcludedResources.Contains(p_Name))
            {
                m_Skipped++;
                return;
            }

            IMountedObject<IResourceVariant>? s_Resource = null;
            if (!Timed("lookup resource", () => m_Mounter.TryGetResource(p_Name, out s_Resource)) || s_Resource == null)
            {
                // Most names tried here are speculative suffixes, so a miss is normal and not worth
                // reporting.
                return;
            }

            var s_Variant = m_Context.Cas()
                ? s_Resource.Variants.FirstOrDefault(p_V => p_V.Cas && p_V.GetContainedBundle() != null) ?? s_Resource.FirstVariant
                : s_Resource.Variants.FirstOrDefault(p_V => p_V.GetContainedBundle() != null) ?? s_Resource.FirstVariant;

            m_Context.AddResource(p_Name, s_Variant);
            m_AddedResources++;
            if (s_Variant.GetContainedBundle() is { } s_ResourceBundle)
                m_ResourceBundles[p_Name] = s_ResourceBundle;

            var s_Type = s_Variant.GetResourceType();
            m_Log.WriteLine($"RES  {p_Name} ({s_Type})");

            if (s_Type == ResourceType.MeshSet)
                m_AddedMeshes++;

            // A movie's pictures are named under it, and lie in its bundle.
            if (s_Type == ResourceType.SwfMovie && s_Variant.GetContainedBundle() is { } s_MovieBundle)
            {
                foreach (var (s_Picture, _) in m_Mounter.GetResourcesInBundle(s_MovieBundle).Where(p_R => p_R.Name.StartsWith(p_Name + "/", StringComparison.OrdinalIgnoreCase)))
                    EnqueueNamed(s_Picture.ToLowerInvariant(), p_Name);
            }

            var s_References = Timed("scan resource", () => m_Scanner.ScanResource(p_Name, s_Variant));

            foreach (var s_PayloadResource in s_References.PayloadResources)
                m_Log.WriteLine($"PAY  {p_Name} -> res {s_PayloadResource}");

            Enqueue(s_References, $"res {p_Name}");
        }

        private IChunkMetaWriter? m_ChunkMetaWriter;
        private bool m_ChunkMetaWriterTried;

        /// <summary>The mounted engine's chunk meta writer, or null when it has none.</summary>
        private IChunkMetaWriter? ChunkMetaWriter()
        {
            if (!m_ChunkMetaWriterTried)
            {
                m_ChunkMetaWriterTried = true;
                var s_Engine = m_Mounter.GetEngineType();
                if (EngineInterfaceRegistry.IsSupported<IChunkMetaWriter>(s_Engine))
                    m_ChunkMetaWriter = EngineInterfaceRegistry.Create<IChunkMetaWriter>(s_Engine);
            }
            return m_ChunkMetaWriter;
        }

        /// <summary>
        /// A chunk with the meta that names its owner: the bundle's entry for the owner's name hash, or a new one that has
        /// only the hash. None when the bundle has no entry and the engine no writer.
        /// </summary>
        internal static IChunkVariant? WithOwner(IEngineMounter p_Mounter, IChunkMetaWriter? p_Writer, IChunkVariant p_Chunk, string? p_Bundle, int p_NameHash) =>
            p_Bundle != null && p_Mounter.TryGetChunkMeta(p_Bundle, p_NameHash, out var s_Meta) ? p_Chunk.WithMeta(s_Meta)
            : p_Writer != null ? p_Chunk.WithMeta(p_Writer.Create(p_NameHash, null))
            : null;

        /// <summary>The asset a chunk was reached from: "name#Type" or "res name" -> name.</summary>
        private static string OwnerOf(string p_Origin)
        {
            var s_Name = p_Origin.StartsWith("res ", StringComparison.Ordinal) ? p_Origin[4..] : p_Origin;
            var s_Hash = s_Name.IndexOf('#');
            return (s_Hash >= 0 ? s_Name[..s_Hash] : s_Name).ToLowerInvariant();
        }

        private void ProcessChunk(GUID p_Id, string? p_AssetName, string p_Origin)
        {
            if (!m_SeenChunks.Add(p_Id))
                return;

            IMountedObject<IChunkVariant>? s_Chunk = null;
            if (!Timed("lookup chunk", () => m_Mounter.TryGetChunk(p_Id, out s_Chunk)) || s_Chunk == null)
            {
                m_Unresolved.Add($"chunk {p_Id} (from {p_Origin})");
                return;
            }

            // A chunk that only chunk superbundles carry, outside any bundle (BF4's localisation
            // and mpchunks voice-over), loads with them, not with a bundle. A level's own
            // superbundle-level chunks, which other levels borrow, are not such.
            if (s_Chunk.Variants.All(p_V => p_V.GetContainedBundle() == null && !p_V.GetContainedSuperbundle().Contains("/levels/", StringComparison.OrdinalIgnoreCase)))
            {
                m_Skipped++;
                return;
            }

            // Optionally (RIME_SKIP_CHUNK_SBS: comma-separated chunk superbundles the game keeps mounted, e.g.
            // win32/mpchunks0) a chunk one of those carries is left to it as well.
            if (Environment.GetEnvironmentVariable("RIME_SKIP_CHUNK_SBS") is { Length: > 0 } s_SkipSbs
                && s_Chunk.Variants.Any(p_V => p_V.GetContainedBundle() == null && s_SkipSbs.Split(',').Contains(p_V.GetContainedSuperbundle(), StringComparer.OrdinalIgnoreCase)))
            {
                m_Skipped++;
                return;
            }

            // The variant that carries the owner's name hash is the one the game's own bundle ships.
            // It is ranged to exactly the slice that resource asks for. Any other variant is a
            // different slice of the same payload and reads the wrong bytes.
            // Without an asset name the owner is what the chunk was reached from (a sound wave, a texture): the meta
            // the game pairs with a chunk carries its owner's name hash. Taking that copy matters beyond ranges: the
            // non-cas bundles (every expansion's) give a chunk another entry's meta as rime pairs them, so their copy
            // can carry another asset's name hash - a sound chunk claiming a texture's, which the texture manager then
            // finds twice and stops on ("appears more than once"), or a sound wave's chunk nobody claims.
            IChunkVariant? s_Variant = null;
            var s_Owner = !string.IsNullOrEmpty(p_AssetName) ? p_AssetName! : OwnerOf(p_Origin);

            // The copy in the bundle the owner resource was taken from: a resource and the chunk slice it reads go
            // together (an expansion's bundles each ship their own version of a texture, naming its own chunk and range),
            // and the chunk meta goes with them - a table keyed by the owner's name hash, not one entry per chunk
            // (rime's per-chunk pairing is by index, which the non-cas bundles do not keep), so that bundle's entry for
            // the owner is looked up by hash.
            if (!string.IsNullOrEmpty(s_Owner) && m_ResourceBundles.TryGetValue(s_Owner, out var s_OwnerBundle)
                && s_Chunk.Variants.FirstOrDefault(p_V => p_V.IsInBundle(s_OwnerBundle)) is { } s_Same)
            {
                var s_OwnerHash = (int)RimeLib.Frostbite.Utils.HashQuick(s_Owner);
                // No entry for the owner there: the texture ships without a firstMip, so its chunk carries just its name hash
                s_Variant = s_Same.GetAssetNameHash() == s_OwnerHash ? s_Same
                    : WithOwner(m_Mounter, ChunkMetaWriter(), s_Same, s_OwnerBundle, s_OwnerHash);
                // A mounter whose variants keep the meta they came with leaves another asset's on it: the copy naming the
                // owner is looked for instead.
                if (s_Variant?.GetAssetNameHash() != s_OwnerHash || !Streams(s_Chunk, s_Variant))
                    s_Variant = null;
            }
            // Otherwise the copy read in full, then the one naming the owner, then a cas bundle's, whose pairing is right.
            if (s_Variant == null)
            {
                int? s_Hash = string.IsNullOrEmpty(s_Owner) ? null : (int)RimeLib.Frostbite.Utils.HashQuick(s_Owner);
                s_Variant = s_Chunk.Variants
                    .OrderByDescending(p_V => Streams(s_Chunk, p_V))
                    .ThenByDescending(p_V => s_Hash != null && p_V.GetAssetNameHash() == s_Hash)
                    .ThenByDescending(p_V => p_V.GetAssetNameHash() != null)
                    .ThenByDescending(p_V => p_V.Cas)
                    .First();
                // Where no copy names the owner, the one taken carries another asset's meta. BF3 finds a texture's chunk entry by
                // that name and keeps no mip of a texture without one loaded, so it went on streaming the texture into the
                // level's pool after the level had destroyed it, and crashed.
                if (s_Hash != null && s_Variant.GetAssetNameHash() != s_Hash && m_ResourceBundles.ContainsKey(s_Owner!)
                    && ChunkMetaWriter() is { } s_Meta)
                    s_Variant = s_Variant.WithMeta(s_Meta.Create(s_Hash, null));
                if (!Streams(s_Chunk, s_Variant))
                    m_Log.WriteLine($"SLICE {p_Id} <- {p_Origin}: no copy of it is whole, and no superbundle every level loads has the rest");
            }

            // A cas bundle counts the range from the start of the chunk. A non-cas one ships only the range.
            if (m_Context.Cas() && !s_Variant.Cas && s_Variant.GetRangeStart() != 0
                && s_Chunk.Variants.Where(p_V => p_V.GetRangeStart() == 0).OrderByDescending(p_V => p_V.Cas).FirstOrDefault() is { } s_Whole)
                s_Variant = s_Variant.WithPayload(s_Whole);

            m_Context.AddChunk(p_Id, s_Variant);
            m_AddedChunks++;
            m_Log.WriteLine($"CHNK {p_Id} <- {p_Origin}");
        }

        /// <summary>
        /// Whether a level shipping this copy of a chunk can read all of it. A bundle may ship only a texture's small mips,
        /// which the game fills up from the whole chunk: one of the chunk superbundles every level loads (chunks0 and its
        /// like) has to have it. An expansion's textures have theirs in the expansion's own, which other levels do not load.
        /// </summary>
        private static bool Streams(IMountedObject<IChunkVariant> p_Chunk, IChunkVariant p_Variant) =>
            (p_Variant.GetRangeStart() == 0 && p_Variant.GetLogicalOffset() == 0)
            || p_Chunk.Variants.Any(p_V => p_V.GetContainedBundle() == null
                && p_V.GetContainedSuperbundle().Split('/')[^1].StartsWith("chunks", StringComparison.OrdinalIgnoreCase));

        /// <summary>Queues everything one scanned item references, and records what it could not scan.</summary>
        private void Enqueue(AssetReferenceScanner.References p_References, string? p_From)
        {
            foreach (var s_Partition in p_References.Partitions)
            {
                if (p_From != null)
                    m_ReferencedFrom.TryAdd(s_Partition, p_From);
                m_PartitionQueue.Enqueue(s_Partition);
            }

            foreach (var s_Resource in p_References.Resources)
                m_ResourceQueue.Enqueue(s_Resource);

            foreach (var s_Chunk in p_References.Chunks)
                m_ChunkQueue.Enqueue(s_Chunk);

            m_Unresolved.AddRange(p_References.Problems);
        }

        private bool IsSkippedByPrefix(string p_Name)
        {
            foreach (var s_Prefix in m_SkipPrefixes)
            {
                if (p_Name.StartsWith(s_Prefix, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }
    }

    /// <summary>The partitions and resources a bundle's dependencies carry, and those of them still walked.</summary>
    internal sealed record DependencyCoverage(IEngineMounter Mounter, HashSet<string> Partitions, HashSet<string> Resources, HashSet<string> Walked, Dictionary<string, IReadableObject> Built);
}
