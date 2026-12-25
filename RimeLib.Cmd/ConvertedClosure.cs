using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using RimeLib.Animation.Frostbite;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Enlighten;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.Havok;
using RimeLib.IO;
using RimeLib.Mesh.Sets;
using RimeLib.Shader;
using RimeLib.Shader.Authoring;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using RimeLib.Terrain.Resources;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Conversion;

namespace RimeLib.Cmd
{
    /// <summary>
    /// The partitions a root reaches in a game of another engine, converted to the engine of the
    /// bundle being built and added to it. Every partition is converted before any is written, as
    /// some fields depend on others. Partitions the level's bundle, the superbundle's first to convert,
    /// converted are referenced, not added again; references to partitions the closure leaves out are left null.
    /// Physics, destruction, mesh, texture, occluder and terrain resources are converted to the bundle's engine with the
    /// chunks they stream from, keeping their ids, which the partitions refer to them by; other
    /// resources and chunks are counted, not converted.
    /// </summary>
    internal sealed class ConvertedClosure
    {
        public sealed record Result(int Partitions, int Skipped, int Resources, int ConvertedResources, int Chunks, IReadOnlyList<string> Unresolved);

        private readonly BundleBuildingContext m_Context;
        private readonly SbBuildingContext m_Sb;
        private readonly IEngineMounter m_Mounter;

        /// <summary>The mounted game the superbundle is built for, none where there is no game of its engine.</summary>
        private readonly IEngineMounter? m_Target;
        private readonly AssetReferenceScanner m_Scanner;
        private readonly IPartitionConverter m_Reader;
        private readonly string[] m_SkipPrefixes;

        /// <summary>Exceptions to the prefixes to leave out: what starts with one is converted all the same.</summary>
        private readonly string[] m_KeepPrefixes;

        /// <summary>Skipped prefixes whose partitions the target game supplies itself, under the same name and GUID.</summary>
        private readonly string[] m_TargetOwnPrefixes;
        private readonly (string From, string To)? m_Move;

        /// <summary>What hangs an object on the world, by the moved name of its physics resource in lower case.</summary>
        private readonly Dictionary<string, WorldHinge> m_Hinges = new();

        /// <summary>The physics resources whose shape is a list with each part at its index, a debris cluster's, by name.</summary>
        private IReadOnlySet<string> m_PartLists = new HashSet<string>();

        /// <summary>The physics resources of ladders, by name.</summary>
        private IReadOnlySet<string> m_Ladders = new HashSet<string>();

        /// <summary>The physics assets that are others at a scale, by the moved name of the one they are of, in lower case.</summary>
        private ILookup<string, ScaledPhysics> m_Scaled = Array.Empty<ScaledPhysics>().ToLookup(p_S => p_S.Asset);

        /// <summary>The parts taken out of a static model group's physics resource, as the source numbers them, by its moved name in lower case.</summary>
        private readonly Dictionary<string, IReadOnlyList<(int First, int Count)>> m_PartsTaken = new();

        /// <summary>The source's terrain resources that a height tree of the target was made from.</summary>
        private readonly HashSet<string> m_HeightTrees = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Per source MeshSet, the vertex layouts subsets are repacked to, by LOD and subset index,
        /// for their shader to have a solution for them.
        /// </summary>
        private readonly Dictionary<string, Dictionary<(int Lod, int Subset), VertexLayout>> m_Layouts = new(StringComparer.OrdinalIgnoreCase);

        private readonly ResourceConverters m_Converters;

        public ConversionReport Report { get; private set; } = new();

        /// <summary>Further names to move beside the level's, which what converts the level's own shaders and terrain goes by.</summary>
        public IReadOnlyList<(string From, string To)> MoreMoves { get; set; } = [];

        /// <summary>Mesh variation databases to take the entries of the meshes converted from; what else they list is not wanted by it.</summary>
        public IReadOnlyList<string> Variations { get; set; } = [];

        /// <summary>Where to write each converted partition as JSON, if anywhere.</summary>
        public DirectoryInfo? Dump { get; set; }

        private ConvertedClosure(BundleBuildingContext p_Context, SbBuildingContext p_Sb, IEngineMounter p_Mounter, IPartitionConverter p_Reader,
            string[] p_SkipPrefixes, (string From, string To)? p_Move)
        {
            m_Context = p_Context;
            m_Sb = p_Sb;
            m_Mounter = p_Mounter;
            m_Target = p_Sb.Target?.Game;
            // A prefix marked '+' is the target's own: skipped, its partitions shipped from the target game.
            m_SkipPrefixes = p_SkipPrefixes.Where(p_P => !p_P.StartsWith('!')).Select(p_P => p_P.TrimStart('+')).Concat(p_Sb.LeftOut).ToArray();
            m_KeepPrefixes = p_SkipPrefixes.Where(p_P => p_P.StartsWith('!')).Select(p_P => p_P[1..]).ToArray();
            m_TargetOwnPrefixes = p_SkipPrefixes.Where(p_P => p_P.StartsWith('+')).Select(p_P => p_P[1..]).ToArray();
            m_Move = p_Move;
            m_Reader = p_Reader;
            m_Scanner = new AssetReferenceScanner(p_Mounter, m_Reader, null, null) { BindMeshVariationTextures = false };
            m_Converters = new ResourceConverters(this, p_Mounter.GetEngineType(), p_Sb.EngineType);
        }

        /// <summary>
        /// A closure over the bundle being built, from the game mounted as <paramref name="p_Id"/>.
        /// Null, with the reason written to <paramref name="p_Log"/>, when there is no such game or it
        /// is of the bundle's own engine.
        /// </summary>
        /// <param name="p_Move">Names, and strings naming them, starting with From are moved under To.</param>
        public static ConvertedClosure? Create(BundleBuildingContext p_Context, int p_Id, IReadOnlyList<string> p_SkipPrefixes, (string From, string To)? p_Move, TextWriter p_Log)
        {
            var s_SbBuildingContext = (SbBuildingContext)p_Context.Parent!;
            var s_BaseContext = (BaseContext)s_SbBuildingContext.Parent!;

            if (!s_BaseContext.GetMounters().TryGetValue(p_Id, out var s_Mounter))
            {
                p_Log.WriteLine($"Id ({p_Id}) is not valid, ensure you mounted a game first.");
                return null;
            }

            if (s_Mounter.GetEngineType() == s_SbBuildingContext.EngineType)
            {
                p_Log.WriteLine($"The game mounted as {p_Id} is of the bundle's own engine; reference_existing_partition adds its content as it is.");
                return null;
            }

            return new ConvertedClosure(p_Context, s_SbBuildingContext, s_Mounter, s_BaseContext.PartitionsOf(s_Mounter).Reader, p_SkipPrefixes.ToArray(), p_Move);
        }

        /// <summary>Converts the named partitions and their closure, and adds them to the bundle.</summary>
        public Result Add(IEnumerable<string> p_Roots, TextWriter p_Log)
        {
            p_Roots = p_Roots.ToList();
            var s_Parsed = new Dictionary<string, DatabasePartitionBase>(StringComparer.OrdinalIgnoreCase);
            var s_Seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var s_Next = p_Roots.Select(p_R => p_R.ToLowerInvariant()).ToList();
            var s_Resources = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var s_MissingResources = new Dictionary<ResourceRef, string>();
            var s_LeftOut = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var s_Chunks = new Dictionary<GUID, string>();
            var s_Unresolved = new List<string>();
            var s_Skipped = 0;
            var s_TargetOwn = new Dictionary<string, GUID>(StringComparer.OrdinalIgnoreCase);

            var s_Earlier = m_Sb.ConvertedPartitions;
            m_Sb.SharedConversionBundle ??= m_Context.BundleName;
            var s_Shares = SharesConversions;
            var s_Conversion = PartitionConversion.Between(m_Mounter.GetEngineType(), m_Sb.EngineType);
            var s_Databases = new Queue<string>(Variations);
            while (s_Next.Count > 0 || s_Databases.Count > 0)
            {
                // Once all meshes are known.
                if (s_Next.Count == 0)
                {
                    var s_Name = s_Databases.Dequeue().ToLowerInvariant();
                    if (s_Seen.Add(s_Name) && VariationsOf(s_Name, s_Parsed.Values.Concat(s_Earlier.Values)) is { } s_Database)
                    {
                        s_Parsed[s_Name] = s_Database;
                        s_Next.AddRange(m_Scanner.PartitionNames(s_Database, m_Scanner.ScanPartitionGuids(s_Database, _ => false)));
                    }
                }

                var s_Names = s_Next.Where(p_N => s_Seen.Add(p_N) && !s_Earlier.ContainsKey(p_N)).ToList();
                s_Next.Clear();

                foreach (var (s_Name, s_References) in s_Names.AsParallel().AsOrdered().Select(p_N => (p_N, Scan(p_N))))
                {
                    if (LeavesOut(s_Name))
                    {
                        s_Skipped++;
                        s_LeftOut.Add(s_Name);
                        if (m_TargetOwnPrefixes.Any(p_P => s_Name.StartsWith(p_P, StringComparison.OrdinalIgnoreCase)) && TargetOwn(s_Name) is { } s_Own)
                            s_TargetOwn[s_Name] = s_Own;
                        continue;
                    }

                    if (s_References == null)
                    {
                        s_Unresolved.Add($"partition {s_Name}");
                        continue;
                    }

                    if (s_References.Parsed == null)
                    {
                        s_Unresolved.AddRange(s_References.Problems);
                        continue;
                    }

                    var s_Type = s_References.Parsed.PrimaryInstance.GetType().Name;
                    if (s_ResourceAssets.TryGetValue(s_Type, out var s_Converts) && !s_Converts(m_Mounter.GetEngineType(), m_Sb))
                    {
                        s_Skipped++;
                        p_Log.WriteLine($"SKIP {s_Name}: a {s_Type} keeps its data in a resource that is not converted");
                        continue;
                    }

                    if (s_Conversion.Rules.HeldByReferrers.Contains(s_Type))
                    {
                        s_Skipped++;
                        p_Log.WriteLine($"SKIP {s_Name}: what references a {s_Type} holds what it says");
                        continue;
                    }

                    if (s_Type == "ShaderGraph" && RenamedInTarget(s_Name, s_References.Parsed.PartitionGuid) is { } s_Renamed)
                    {
                        s_Skipped++;
                        s_TargetOwn[s_Renamed] = s_References.Parsed.PartitionGuid;
                        p_Log.WriteLine($"SKIP {s_Name}: the target has this shader as {s_Renamed}");
                        continue;
                    }

                    s_Parsed[s_Name] = s_References.Parsed;
                    s_Resources.UnionWith(s_References.Resources.Where(p_R => m_Mounter.TryGetResource(p_R, out _)));
                    foreach (var (s_Id, s_Origin) in s_References.MissingResources)
                        s_MissingResources.TryAdd(s_Id, s_Origin);
                    foreach (var s_Chunk in s_References.Chunks)
                        s_Chunks.TryAdd(s_Chunk.Id, s_Name);
                    s_Next.AddRange(s_References.Partitions);
                }
            }

            foreach (var s_Group in s_MissingResources.GroupBy(p_M => p_M.Value[(p_M.Value.LastIndexOf('#') + 1)..]).OrderBy(p_G => p_G.Key, StringComparer.Ordinal))
                p_Log.WriteLine($"RESOURCES LEFT {s_Group.Count()} not mounted, named by id by a {s_Group.Key}, e.g. {s_Group.First().Key.Id:x16} by {s_Group.First().Value}");

            var s_Ground = s_Parsed.Values.ToList();
            var s_Read = s_Ground.Concat(s_Earlier.Values).Select(p_P => p_P.PartitionGuid).ToHashSet();
            if (TerrainNeeds.Missing(s_Ground, p_G => s_Read.Contains(p_G) || m_Mounter.TryGetPartitionByGuid(p_G, out var s_Named, out _) && s_LeftOut.Contains(s_Named),
                    p_R => m_Mounter.TryGetResource(p_R, out _)) is { } s_Lacks)
                throw new BuildException(BuildError.DependencyMissing, $"The level would have no ground: {s_Lacks}.");

            var s_Sounds = new SoundClosure(m_Mounter, s_Conversion.Rules);
            foreach (var (s_Name, s_Reason) in s_Sounds.TakeIncomplete(s_Parsed, s_Earlier.Values))
            {
                s_Skipped++;
                foreach (var s_Chunk in s_Chunks.Where(p_C => p_C.Value == s_Name).ToList())
                    s_Chunks.Remove(s_Chunk.Key);
                p_Log.WriteLine($"SKIP {s_Name}: {s_Reason}");
            }

            s_Conversion.ShippedPartitions = s_Parsed.Values.Select(p_P => p_P.PartitionGuid).Concat(s_Earlier.Values.Select(p_P => p_P.PartitionGuid))
                .Concat(s_TargetOwn.Values).ToHashSet();
            s_Conversion.Strings = Moved;
            s_Conversion.LetsGo = p_Name =>
            {
                if (!m_Sb.LetGo.Contains(p_Name.ToLowerInvariant()))
                    return false;

                p_Log.WriteLine($"LET GO {p_Name}");
                return true;
            };
            // A resource the target names is named as it ships: moved, in lower case as bundles keep it.
            s_Conversion.ResourceNames = p_Ref => m_Mounter.TryGetResource(p_Ref, out var s_Named)
                && m_Converters.Converts(s_Named.FirstVariant.GetResourceType())
                    ? Moved(s_Named.OriginalName).ToLowerInvariant()
                    : null;
            var s_Materials = Materials(s_Conversion.Rules, p_Roots, p_Log);
            if (s_Materials != null)
            {
                var s_SourceRules = EngineInterfaceRegistry.Create<IMaterialGridRules>(m_Mounter.GetEngineType());
                s_Conversion.Values = (p_Value, p_Type) =>
                    s_SourceRules.TryGetPackedMaterial(p_Value, _ => null, out var s_Packed) && s_Materials.TryMap(s_Packed, out _, out var s_Value)
                    && p_Type.IsInstanceOfType(s_Value)
                        ? s_Value
                        : null;
            }

            var s_ParsedByGuid = s_Parsed.Values.ToDictionary(p_P => p_P.PartitionGuid);
            s_Conversion.SourcePartitions = p_Guid => s_ParsedByGuid.GetValueOrDefault(p_Guid)
                ?? (m_Mounter.TryGetPartitionByGuid(p_Guid, out var s_Name, out var s_Mounted) ? m_Reader.FromPartitionObject(s_Name, s_Mounted.FirstVariant) : null);

            var s_Converted = new List<(string Name, DatabasePartitionBase Partition)>();
            var s_Failed = new Dictionary<GUID, string>();
            foreach (var (s_Name, s_Source) in s_Parsed)
            {
                try
                {
                    s_Converted.Add((s_Name, s_Conversion.Convert(s_Source)));
                }
                catch (InvalidDataException s_Ex)
                {
                    s_Failed[s_Source.PartitionGuid] = s_Name;
                    s_Unresolved.Add($"partition {s_Name} not converted: {s_Ex.Message}");
                }
            }

            LeaveOutSwitchedOff(s_Conversion, s_Converted, p_Roots, false, p_Log);
            LightEffects(s_Conversion, s_Converted, s_Parsed, p_Log);
            var s_Collision = PlaceCollisionBoxes(s_Conversion, s_Converted, s_Parsed, s_Earlier.Values, p_Log);
            s_Collision.AddRange(PlaceWater(s_Conversion, s_Converted, s_Parsed, p_Log));
            var s_ResourcesByTarget = s_Resources.GroupBy(p_R => Moved(p_R).ToLowerInvariant()).ToDictionary(p_G => p_G.Key, p_G => p_G.First());
            s_Conversion.PartScales = p_Asset => s_ResourcesByTarget.TryGetValue(p_Asset.ToLowerInvariant(), out var s_Physics) ? PartScales(s_Physics, p_Asset.ToLowerInvariant(), p_Log) : null;
            var s_EarlierByGuid = s_Earlier.Values.ToDictionary(p_P => p_P.PartitionGuid);
            foreach (var s_Object in s_Conversion.LetHangingGo(s_Converted.Select(p_C => p_C.Partition).ToList(), p_Guid => s_EarlierByGuid.GetValueOrDefault(p_Guid),
                         p_Asset => s_ResourcesByTarget.TryGetValue(p_Asset.ToLowerInvariant(), out var s_Physics) ? PartPlacements(s_Physics) : null,
                         p_Mesh => s_ResourcesByTarget.TryGetValue(p_Mesh.ToLowerInvariant(), out var s_Name) ? MeshBounds(s_Name) : null))
                p_Log.WriteLine($"HANGS {s_Object.Name} on walls that break, and goes with them");
            if (m_Sb.LiveRadiosity)
                m_Sb.LitPlacements.AddRange(s_Conversion.LitPlacements(s_Converted.Select(p_C => p_C.Partition).ToList(), p_Guid => s_EarlierByGuid.GetValueOrDefault(p_Guid),
                    p_Asset => s_ResourcesByTarget.TryGetValue(p_Asset.ToLowerInvariant(), out var s_Physics) ? PartPlacements(s_Physics) : null));
            if (EngineInterfaceRegistry.IsSupported<IGroupMembers>(m_Mounter.GetEngineType()))
            {
                var s_Members = EngineInterfaceRegistry.Create<IGroupMembers>(m_Mounter.GetEngineType());
                foreach (var (s_Asset, s_Parts) in s_Conversion.PlaceMembers(s_Converted.Select(p_C => p_C.Partition).ToList(), p_Guid => s_EarlierByGuid.GetValueOrDefault(p_Guid), s_Members.Of,
                             p_Asset => s_ResourcesByTarget.TryGetValue(p_Asset.ToLowerInvariant(), out var s_Physics) ? PartPlacements(s_Physics) : null, p_Line => p_Log.WriteLine($"GROUP {p_Line}")))
                    m_PartsTaken[s_Asset.ToLowerInvariant()] = s_Parts.Select(p_P => (p_P.First, p_P.Count)).ToList();
                LeaveOutSwitchedOff(s_Conversion, s_Converted, p_Roots, true, p_Log);
            }
            foreach (var s_Hinge in s_Conversion.TakeHinges(s_Converted.Select(p_C => p_C.Partition).ToList(), p_Guid => s_EarlierByGuid.GetValueOrDefault(p_Guid)))
            {
                if (s_ResourcesByTarget.ContainsKey(s_Hinge.Asset.ToLowerInvariant()))
                    m_Hinges[s_Hinge.Asset.ToLowerInvariant()] = s_Hinge;
                else
                    s_Unresolved.Add($"{s_Hinge.Asset} hangs on a hinge, but is not converted with what places it");
                p_Log.WriteLine($"HINGE {s_Hinge.Asset} about {s_Hinge.Axis} at {s_Hinge.Pivot}{(s_Hinge.Limits is var (s_Min, s_Max) ? $", {s_Min} to {s_Max} degrees" : "")}");
            }
            // After what is switched off is left out, and before an object at a scale gets physics of its own.
            var s_Solid = s_Conversion.Collision(s_Converted.Select(p_C => p_C.Partition).ToList(), p_Guid => s_EarlierByGuid.GetValueOrDefault(p_Guid));
            m_Sb.Collision.AddRange(s_Solid.Placed);
            m_Sb.Spawns.AddRange(s_Solid.Spawns);
            foreach (var (s_Target, s_Resource) in s_ResourcesByTarget)
            {
                if (m_Mounter.TryGetResource(s_Resource, out var s_Physics) && s_Physics.FirstVariant.GetResourceType() == ResourceType.HavokPhysicsData)
                    m_Sb.SourceShapes[s_Target] = SourceShapes(m_Mounter, s_Physics.FirstVariant, m_PartsTaken.GetValueOrDefault(s_Target));
            }
            m_Scaled = s_Conversion.ScaleAssets(s_Converted.Select(p_C => p_C.Partition).ToList(), p_Guid => s_EarlierByGuid.GetValueOrDefault(p_Guid),
                    p_Asset => s_ResourcesByTarget.TryGetValue(p_Asset.ToLowerInvariant(), out var s_Physics) && m_Mounter.TryGetResource(s_Physics, out var s_Resource)
                        && s_Resource.FirstVariant.GetResourceType() == ResourceType.HavokPhysicsData)
                .ToLookup(p_S => p_S.Asset.ToLowerInvariant());
            s_Conversion.DeriveAcross(s_Converted.Select(p_C => p_C.Partition).ToList(), p_Guid => s_EarlierByGuid.GetValueOrDefault(p_Guid));
            m_PartLists = s_Conversion.PartListAssets(s_Converted.Select(p_C => p_C.Partition).ToList(), p_Guid => s_EarlierByGuid.GetValueOrDefault(p_Guid));
            m_Ladders = s_Conversion.LadderAssets(s_Converted.Select(p_C => p_C.Partition).ToList(), p_Guid => s_EarlierByGuid.GetValueOrDefault(p_Guid));
            foreach (var s_Ladder in m_Ladders.Order(StringComparer.Ordinal))
                p_Log.WriteLine($"LADDER {s_Ladder}: climbed by its plain shape, without a detail mesh");
            AddRegistries(s_Conversion, s_Converted, p_Log);
            ExcludeSkippedSubWorlds(s_Converted, p_Log);
            DropEmptyReferences(s_Converted, p_Log);
            // After those, as a link goes with the object it leads to.
            foreach (var s_Unlinked in UnlinkedObjects.Rest(s_Converted.Select(p_C => p_C.Partition).ToList()).GroupBy(p_T => p_T))
                p_Log.WriteLine($"AT REST {s_Unlinked.Count()} {s_Unlinked.Key} without the object it works on");
            var s_StandInShaders = RebindShaders(s_Converted, p_Log);
            PointAtLoaded(s_Converted, s_StandInShaders.Concat(s_TargetOwn.Keys), p_Log);
            ReportDangling(s_Converted, s_Failed, s_Unresolved);
            DropDangling(s_Converted, s_Parsed, p_Log);

            var s_Writer = m_Sb.Partitions.Writer;
            var s_Written = s_Converted.AsParallel().AsOrdered().Select(p_C => (p_C.Name, p_C.Partition, s_Writer.ToBytes(p_C.Partition)));
            foreach (var (s_Name, s_Partition, s_Bytes) in s_Written)
            {
                var s_Target = s_Partition.Name.ToLowerInvariant();
                if (Dump != null)
                {
                    var s_File = new FileInfo(Path.Combine(Dump.FullName, s_Target + ".json"));
                    s_File.Directory!.Create();
                    s_Partition.ToJsonFile(s_File.FullName, Newtonsoft.Json.Formatting.Indented);
                }

                m_Context.AddPartition(s_Target, new BundlePartitionVariant(new MemoryObject(s_Bytes), m_Context.BundleName));
                if (s_Shares)
                    s_Earlier[s_Name] = s_Partition;
                p_Log.WriteLine(s_Target == s_Name ? $"PART {s_Name}" : $"PART {s_Target} <- {s_Name}");
            }

            Report = s_Conversion.Report;
            var s_ConvertedResources = AddResources(s_Resources, s_Unresolved, p_Log);
            foreach (var (s_Terrain, s_Tree) in TerrainNeeds.HeightTrees(s_Ground))
            {
                var s_Heights = m_Mounter.TryGetResource(s_Tree, out var s_Found) ? s_Found.OriginalName : "";
                if (!m_HeightTrees.Contains(s_Heights) || s_Failed.Values.Contains(s_Terrain, StringComparer.OrdinalIgnoreCase))
                    throw new BuildException(BuildError.Unsupported, $"The level would have no ground: the terrain {s_Terrain} is not converted. "
                        + s_Unresolved.Find(p_U => p_U.StartsWith($"resource {s_Heights} ", StringComparison.OrdinalIgnoreCase) || p_U.StartsWith($"partition {s_Terrain} ", StringComparison.OrdinalIgnoreCase)));
            }
            foreach (var (s_Name, s_Data, s_Meta) in s_Collision)
                m_Context.AddGeneratedResource(s_Name, s_Data, ResourceType.HavokPhysicsData, s_Meta);
            AddTargetPartitions(s_StandInShaders.Concat(s_TargetOwn.Keys).ToList(), p_Log);
            s_Sounds.AddChunks(s_Converted.Select(p_C => p_C.Partition), m_Context, p_Log);
            s_Sounds.AddMovies(s_Converted.Select(p_C => p_C.Partition), m_Context, p_Log);
            // The game waits for a chunk it cannot find rather than failing, so each one left is listed by what names it.
            var s_ChunksLeft = s_Chunks.Where(p_C => !m_Context.GetChunks().ContainsKey(p_C.Key) && !m_Sb.GetChunks().ContainsKey(p_C.Key)).ToList();
            foreach (var s_Group in s_ChunksLeft.GroupBy(p_C => string.Join('/', p_C.Value.Split('/').Take(2))).OrderByDescending(p_G => p_G.Count()))
                p_Log.WriteLine($"CHUNKS LEFT {s_Group.Count()} named by {s_Group.Key}/..., e.g. {s_Group.First().Value}");
            return new Result(s_Converted.Count, s_Skipped, s_Resources.Count, s_ConvertedResources, s_ChunksLeft.Count, s_Unresolved);
        }

        private bool LeavesOut(string p_Name) => m_SkipPrefixes.Any(p_P => p_Name.StartsWith(p_P, StringComparison.OrdinalIgnoreCase))
            && !m_KeepPrefixes.Any(p_P => p_Name.StartsWith(p_P, StringComparison.OrdinalIgnoreCase));

        /// <summary>A mesh variation database with only the entries of the given meshes; null when it has none.</summary>
        private DatabasePartitionBase? VariationsOf(string p_Name, IEnumerable<DatabasePartitionBase> p_Meshes)
        {
            if (!m_Mounter.TryGetPartition(p_Name, out var s_Mounted) || !EngineInterfaceRegistry.IsSupported<IMeshVariationRules>(m_Mounter.GetEngineType()))
                return null;

            var s_Rules = EngineInterfaceRegistry.Create<IMeshVariationRules>(m_Mounter.GetEngineType());
            var s_Held = p_Meshes.Select(p_P => p_P.PartitionGuid).ToHashSet();
            var s_Database = m_Reader.FromPartitionObject(p_Name, s_Mounted.FirstVariant);
            var s_Entries = s_Rules.ReadEntries(s_Database).Where(p_E => !p_E.Mesh.IsNull() && s_Held.Contains(p_E.Mesh.PartitionGuid)).Select(p_E => p_E.Entry).ToList();
            s_Rules.SetEntries(s_Database, s_Entries);
            return s_Entries.Count > 0 ? s_Database : null;
        }

        /// <summary>What a partition refers to; null for one that is left out or not mounted.</summary>
        private AssetReferenceScanner.References? Scan(string p_Name) =>
            !LeavesOut(p_Name) && m_Mounter.TryGetPartition(p_Name, out var s_Partition) ? m_Scanner.ScanPartition(p_Name, s_Partition.FirstVariant) : null;

        /// <summary>Makes each light a converted effect's source has an emitter that is only a light.</summary>
        private void LightEffects(PartitionConversion p_Conversion, List<(string Name, DatabasePartitionBase Partition)> p_Converted,
            IReadOnlyDictionary<string, DatabasePartitionBase> p_Sources, TextWriter p_Log)
        {
            if (!EngineInterfaceRegistry.IsSupported<IEffectLights>(m_Mounter.GetEngineType()))
                return;

            var s_Reader = EngineInterfaceRegistry.Create<IEffectLights>(m_Mounter.GetEngineType());
            foreach (var (s_Name, s_Effect) in p_Converted)
            {
                var s_Lights = s_Reader.Of(p_Sources[s_Name]);
                foreach (var s_Light in s_Lights)
                    p_Conversion.Light(s_Effect, s_Light);
                if (s_Lights.Count > 0)
                    p_Log.WriteLine($"LIGHT {s_Name}: {s_Lights.Count} light(s)");
            }
        }

        /// <summary>
        /// Gives each converted world part or other prefab whose source has collision boxes an undrawn object with all of them. The physics
        /// resources of these objects.
        /// </summary>
        private List<(string Name, byte[] Data, byte[]? Meta)> PlaceCollisionBoxes(PartitionConversion p_Conversion, List<(string Name, DatabasePartitionBase Partition)> p_Converted,
            IReadOnlyDictionary<string, DatabasePartitionBase> p_Sources, IEnumerable<DatabasePartitionBase> p_Earlier, TextWriter p_Log)
        {
            var s_Resources = new List<(string, byte[], byte[]?)>();
            if (!EngineInterfaceRegistry.IsSupported<ICollisionBoxes>(m_Mounter.GetEngineType()) || !EngineInterfaceRegistry.IsSupported<IHavokObjectModel>(m_Sb.EngineType))
                return s_Resources;

            var s_Reader = EngineInterfaceRegistry.Create<ICollisionBoxes>(m_Mounter.GetEngineType());
            var s_Level = p_Converted.Select(p_C => p_C.Partition).Concat(p_Earlier).ToList();
            foreach (var (s_Name, s_Part) in p_Converted.ToList())
            {
                var s_Boxes = s_Reader.Of(p_Sources[s_Name]);
                if (s_Boxes.Count == 0)
                    continue;

                var s_New = $"{s_Part.Name}_collisionboxes".ToLowerInvariant();
                if (p_Conversion.PlaceCollision(s_Part, s_Level, s_New, PartitionConversion.Derived(s_Part.PartitionGuid, "CollisionBoxes")) is not var (s_Object, s_Physics))
                {
                    p_Log.WriteLine($"COLLISION {s_Name}: {s_Boxes.Count} box(es) left out: {(s_Part.PrimaryInstance?.GetType().Name ?? "it")} holds no objects, or the level has no mesh an object of them could have");
                    continue;
                }

                var s_Model = EngineInterfaceRegistry.Create<IHavokObjectModel>(m_Sb.EngineType);
                var (s_Min, s_Max) = Bounds(s_Boxes);
                var s_Data = s_Model.Write(s_Boxes.Select(Shape).ToList(), s_Min, s_Max);
                s_Resources.Add((s_Physics.ToLowerInvariant(), s_Data, s_Model.Meta(s_Data)));
                p_Converted.Add((s_New, s_Object));
                p_Log.WriteLine($"COLLISION {s_Name}: {s_Boxes.Count} box(es) in {s_New}");
            }

            return s_Resources;
        }

        /// <summary>Gives each converted world part or other prefab whose source has water the target's, which is only its physics. The physics resources of it.</summary>
        private List<(string Name, byte[] Data, byte[]? Meta)> PlaceWater(PartitionConversion p_Conversion, List<(string Name, DatabasePartitionBase Partition)> p_Converted,
            IReadOnlyDictionary<string, DatabasePartitionBase> p_Sources, TextWriter p_Log)
        {
            var s_Resources = new List<(string, byte[], byte[]?)>();
            if (!EngineInterfaceRegistry.IsSupported<IWaterSurfaces>(m_Mounter.GetEngineType()) || !EngineInterfaceRegistry.IsSupported<IHavokObjectModel>(m_Sb.EngineType))
                return s_Resources;

            var s_Reader = EngineInterfaceRegistry.Create<IWaterSurfaces>(m_Mounter.GetEngineType());
            foreach (var (s_Name, s_Part) in p_Converted)
            {
                foreach (var (i, s_Water) in (p_Sources.TryGetValue(s_Name, out var s_Source) ? s_Reader.Of(s_Source) : []).Index())
                {
                    var s_Physics = $"{s_Part.Name}_water_{i}".ToLowerInvariant();
                    if (m_Sb.ConvertedMaterials is not { } s_Mapping || !p_Conversion.PlaceWater(s_Part, s_Physics))
                    {
                        p_Log.WriteLine($"WATER {s_Name} without physics: {(m_Sb.ConvertedMaterials == null ? "no material grid is built" : "it holds no objects")}");
                        continue;
                    }

                    var s_Material = s_Mapping.TryMap(s_Water.Material, out var s_Mapped, out _) ? s_Mapped : s_Mapping.DefaultPacked;
                    var s_Model = EngineInterfaceRegistry.Create<IHavokObjectModel>(m_Sb.EngineType);
                    var s_Data = s_Model.WriteWater(s_Water.Min, s_Water.Max, s_Material);
                    s_Resources.Add((s_Physics, s_Data, s_Model.Meta(s_Data)));
                    p_Log.WriteLine($"WATER {s_Physics} from {s_Water.Min} to {s_Water.Max}, material 0x{s_Water.Material:X8} -> 0x{s_Material:X8}");
                }
            }

            return s_Resources;
        }

        private static (System.Numerics.Vector3 Min, System.Numerics.Vector3 Max) Bounds(IReadOnlyList<CollisionBox> p_Boxes)
        {
            var (s_Min, s_Max) = (new System.Numerics.Vector3(float.MaxValue), new System.Numerics.Vector3(float.MinValue));
            foreach (var s_Box in p_Boxes)
            {
                var s_Reach = System.Numerics.Vector3.Abs(s_Box.Right) * s_Box.HalfExtents.X + System.Numerics.Vector3.Abs(s_Box.Up) * s_Box.HalfExtents.Y
                    + System.Numerics.Vector3.Abs(s_Box.Forward) * s_Box.HalfExtents.Z;
                s_Min = System.Numerics.Vector3.Min(s_Min, s_Box.Centre - s_Reach);
                s_Max = System.Numerics.Vector3.Max(s_Max, s_Box.Centre + s_Reach);
            }
            return (s_Min, s_Max);
        }

        /// <summary>The box as Havok has one: rounded by its radius, which its extents leave room for.</summary>
        private static hkpCollisionShape Shape(CollisionBox p_Box)
        {
            const float c_Radius = 0.03f;
            var s_Radius = MathF.Min(c_Radius, MathF.Min(p_Box.HalfExtents.X, MathF.Min(p_Box.HalfExtents.Y, p_Box.HalfExtents.Z)) / 2);
            // A box is the same mirrored, and Havok only turns it.
            var s_Forward = System.Numerics.Vector3.Cross(p_Box.Right, p_Box.Up);
            return new hkpCollisionShape
            {
                Kind = "box",
                Radius = s_Radius,
                HalfExtents = p_Box.HalfExtents - new System.Numerics.Vector3(s_Radius),
                Placement = new hkpPlacement(p_Box.Right, p_Box.Up, s_Forward, p_Box.Centre),
            };
        }

        /// <summary>
        /// Points references at the partition the game has under the name of the one they are to, where that is another
        /// with a GUID of its own: one of the superbundle's shared bundle, which the game loads first and then skips a
        /// later one of the name, or one of the target's own that this bundle takes in the converted one's place. A
        /// reference to the GUID of the one left out is null: a material without its shader is not drawn.
        /// </summary>
        /// <param name="p_TargetOwn">The target's own partitions this bundle takes, by name.</param>
        private void PointAtLoaded(List<(string Name, DatabasePartitionBase Partition)> p_Converted, IEnumerable<string> p_TargetOwn, TextWriter p_Log)
        {
            var s_Game = m_Target;
            var s_TargetReader = m_Sb.Partitions.Reader;
            var s_Held = new Dictionary<string, IObjectVariant>(StringComparer.OrdinalIgnoreCase);
            foreach (var s_Name in p_TargetOwn)
                if (s_Game != null && s_Game.TryGetPartition(s_Name.ToLowerInvariant(), out var s_Taken))
                    s_Held[s_Name] = s_Taken.FirstVariant;
            if (m_Sb.SharedConversionBundle is { } s_Shared && m_Sb.GetBuiltBundle(s_Shared) is { } s_Bundle)
                foreach (var (s_Name, s_Object) in s_Bundle.Partitions)
                    s_Held[s_Name] = s_Object as IObjectVariant ?? new BundlePartitionVariant(s_Object, s_Shared);
            var s_Own = p_Converted.ToDictionary(p_C => p_C.Partition.PartitionGuid, p_C => p_C.Partition.Name);
            var s_Others = new Dictionary<GUID, (string Name, DatabasePartitionBase Loaded, DataContainerId? Primary)?>();

            (string Name, DatabasePartitionBase Loaded, DataContainerId? Primary)? Other(GUID p_Guid)
            {
                if (s_Others.TryGetValue(p_Guid, out var s_Known))
                    return s_Known;

                DatabasePartitionBase? s_Referenced = null;
                if (!s_Own.TryGetValue(p_Guid, out var s_Name) && s_Game != null && s_Game.TryGetPartitionByGuid(p_Guid, out s_Name, out var s_Partition))
                    s_Referenced = s_TargetReader.FromPartitionObject(s_Name, s_Partition.FirstVariant);
                else if (s_Name != null)
                    s_Referenced = p_Converted.First(p_C => p_C.Partition.PartitionGuid == p_Guid).Partition;

                if (s_Name == null || !s_Held.TryGetValue(s_Name, out var s_Object))
                    return s_Others[p_Guid] = null;

                var s_Loaded = s_TargetReader.FromPartitionObject(s_Name, s_Object);
                return s_Others[p_Guid] = s_Loaded.PartitionGuid == p_Guid ? null
                    : (s_Name, s_Loaded, s_Referenced?.PartitionGuid == p_Guid ? s_Referenced.PrimaryInstance.InstanceId : null);
            }

            var s_Counts = new SortedDictionary<string, (int Pointed, int Left)>(StringComparer.Ordinal);
            foreach (var (_, s_Partition) in p_Converted)
            foreach (var s_Ref in PartitionReferences.Of(s_Partition).Where(p_R => p_R.PartitionGuid != s_Partition.PartitionGuid))
            {
                if (Other(s_Ref.PartitionGuid) is not var (s_Name, s_Loaded, s_Primary))
                    continue;

                var s_Id = s_Loaded.Instances.Any(p_I => Equals(p_I.InstanceId, s_Ref.InstanceId)) ? s_Ref.InstanceId
                    : s_Primary == null || Equals(s_Primary, s_Ref.InstanceId) ? s_Loaded.PrimaryInstance.InstanceId
                    : null;
                var (s_Pointed, s_Left) = s_Counts.GetValueOrDefault(s_Name);
                s_Counts[s_Name] = s_Id == null ? (s_Pointed, s_Left + 1) : (s_Pointed + 1, s_Left);
                if (s_Id != null)
                    s_Ref.SetValue(s_Loaded.PartitionGuid, s_Id);
            }

            foreach (var (s_Name, (s_Pointed, s_Left)) in s_Counts)
                p_Log.WriteLine($"POINTED {s_Pointed} reference(s) to {s_Name} at the one loaded under its name" + (s_Left > 0 ? $"; {s_Left} to an instance it has not got" : ""));
        }

        /// <summary>The scale a physics resource of the source places each of its instances in, by the instance's first part.</summary>
        /// <param name="p_Target">Its moved name in lower case; without the parts taken out of it, the others are numbered as it ships.</param>
        private IReadOnlyDictionary<int, float>? PartScales(string p_Resource, string p_Target, TextWriter p_Log)
        {
            if (!m_Mounter.TryGetResource(p_Resource, out var s_Resource))
                return null;

            var s_Scales = new Dictionary<int, float>();
            foreach (var s_Instance in Shapes(EngineInterfaceRegistry.Create<IHavokConverter>(m_Mounter.GetEngineType()), s_Resource.FirstVariant.ReadAll(), p_Target)
                         .Select(p_S => p_S.Instance).OfType<hkpShapeInstance>().Distinct())
            {
                var s_Scale = s_Instance.Placement.Scale;
                if (MathF.Max(MathF.Abs(s_Scale.X - s_Scale.Y), MathF.Abs(s_Scale.X - s_Scale.Z)) > 1e-3f * MathF.Abs(s_Scale.X))
                    p_Log.WriteLine($"SCALE {p_Resource}: part {s_Instance.FirstPart} is scaled by {s_Scale}, drawn by its first as a group's scale is one number");
                s_Scales[s_Instance.FirstPart] = s_Scale.X;
            }
            return s_Scales;
        }

        /// <summary>The shapes of a physics resource of the source, without those of the parts taken out of it.</summary>
        private List<hkpCollisionShape> Shapes(IHavokConverter p_Havok, byte[] p_Resource, string p_Target)
        {
            var s_Shapes = p_Havok.ReadCollision(p_Resource).Shapes;
            return m_PartsTaken.TryGetValue(p_Target, out var s_Taken) ? hkpShapeInstance.Without(s_Shapes, s_Taken) : s_Shapes;
        }

        /// <summary>Has what reads the shapes keep the resource and not the closure.</summary>
        private static Func<List<hkpCollisionShape>> SourceShapes(IEngineMounter p_Mounter, IResourceObject p_Resource, IReadOnlyList<(int First, int Count)>? p_Taken) => () =>
        {
            var s_Shapes = EngineInterfaceRegistry.Create<IHavokConverter>(p_Mounter.GetEngineType()).ReadCollision(p_Resource.ReadAll()).Shapes;
            return p_Taken == null ? s_Shapes : hkpShapeInstance.Without(s_Shapes, p_Taken);
        };

        /// <summary>The bounds of a mesh of the source.</summary>
        private (System.Numerics.Vector3 Min, System.Numerics.Vector3 Max)? MeshBounds(string p_Resource)
        {
            if (!m_Mounter.TryGetResource(p_Resource, out var s_Resource) || !EngineInterfaceRegistry.IsSupported<IMeshSetCodec>(m_Mounter.GetEngineType()))
                return null;

            var s_Model = EngineInterfaceRegistry.Create<IMeshSetCodec>(m_Mounter.GetEngineType()).Decode(MeshSetPayload.Read(s_Resource.FirstVariant));
            return (s_Model.BoundsMin, s_Model.BoundsMax);
        }

        /// <summary>Where a physics resource of the source places each of its instances, by the instance's first part.</summary>
        /// <remarks>An object that has one shape to run into and another to shoot at is two instances of the same parts in the same place.</remarks>
        private IReadOnlyDictionary<int, PartPlacement>? PartPlacements(string p_Resource)
        {
            if (!m_Mounter.TryGetResource(p_Resource, out var s_Resource))
                return null;

            return EngineInterfaceRegistry.Create<IHavokConverter>(m_Mounter.GetEngineType()).ReadCollision(s_Resource.FirstVariant.ReadAll()).Shapes
                .Select(p_S => p_S.Instance).OfType<hkpShapeInstance>().DistinctBy(p_I => p_I.FirstPart).ToDictionary(p_I => p_I.FirstPart, p_I =>
                {
                    var (s_At, s_Scale) = (p_I.Placement, p_I.Placement.Scale);
                    return new PartPlacement(s_At.Column0 / s_Scale.X, s_At.Column1 / s_Scale.Y, s_At.Column2 / s_Scale.Z, s_At.Translation,
                        new[] { s_Scale.X, s_Scale.Y, s_Scale.Z }.MaxBy(p_S => MathF.Abs(p_S - 1)));
                });
        }

        /// <summary>
        /// Adds each resource among the resources whose type is converted, in the bundle's engine and
        /// under its moved name, with the chunks it streams from. How many it added.
        /// </summary>
        private int AddResources(IEnumerable<string> p_Resources, List<string> p_Unresolved, TextWriter p_Log)
        {
            var s_Added = 0;
            var s_Left = new SortedDictionary<string, int>(StringComparer.Ordinal);

            var s_Names = p_Resources.Order(StringComparer.OrdinalIgnoreCase).ToList();
            var s_Adds = new Action[s_Names.Count];
            Parallel.For(0, s_Names.Count, i => s_Adds[i] = Converted(s_Names[i]));

            foreach (var s_Add in s_Adds)
                s_Add();

            p_Log.WriteLine($"Resources not converted yet: {string.Join(", ", s_Left.Select(p_L => $"{p_L.Value} {p_L.Key}"))}");
            return s_Added;

            // Converts a resource, and returns what adds it to the bundle: many are converted at a time, and added in the order of their names.
            Action Converted(string p_Name)
            {
                if (!m_Mounter.TryGetResource(p_Name, out var s_Resource))
                    return () => { };

                var s_Variant = s_Resource.FirstVariant;
                var s_Type = s_Variant.GetResourceType();
                var s_Target = Moved(p_Name);
                var s_Log = new StringWriter();
                try
                {
                    if (m_Converters.Terrain(s_Variant, s_Target.ToLowerInvariant(), s_Log) is { } s_Terrain)
                        return () => AddTerrain(p_Name, s_Type, s_Terrain, s_Log);

                    if (m_Converters.Light(s_Type, s_Variant, s_Target.ToLowerInvariant()) is { } s_Light)
                        return () => AddLight(p_Name, s_Target, s_Light);

                    if (m_Converters.Convert(s_Type, p_Name, s_Target.ToLowerInvariant(), s_Variant, s_Log) is not var (s_Data, s_Meta, s_Chunks))
                    {
                        return () =>
                        {
                            s_Left[s_Type.ToString()] = s_Left.GetValueOrDefault(s_Type.ToString()) + 1;
                            m_Sb.UnconvertedResources[s_Resource.OriginalName] = s_Type;
                        };
                    }

                    var s_New = new ReplacedResource(s_Variant, s_Data, s_Target, s_Meta);
                    var s_Scaled = m_Scaled[s_Target.ToLowerInvariant()]
                        .Select(p_S => (p_S.Name, p_S.Scale, Physics: m_Converters.PhysicsAt(p_S.Scale, s_Target.ToLowerInvariant(), s_Variant))).ToList();
                    return () =>
                    {
                        p_Log.Write(s_Log);
                        m_Context.AddResource(s_Target, s_New);
                        foreach (var (s_Id, s_Chunk) in s_Chunks)
                            m_Context.AddChunk(s_Id, s_Chunk);
                        p_Log.WriteLine(s_Target == p_Name ? $"RES {p_Name}" : $"RES {s_Target} <- {p_Name}");

                        foreach (var (s_ScaledName, s_Scale, s_Physics) in s_Scaled)
                        {
                            m_Context.AddGeneratedResource(s_ScaledName.ToLowerInvariant(), s_Physics.Data, s_Type, s_Physics.Meta);
                            p_Log.WriteLine($"RES {s_ScaledName.ToLowerInvariant()} <- {p_Name} at a scale of {s_Scale}");
                        }

                        ++s_Added;
                    };
                }
                catch (Exception s_Ex) when (s_Ex is NotSupportedException or InvalidDataException or ArgumentException or KeyNotFoundException)
                {
                    return () =>
                    {
                        p_Log.Write(s_Log);
                        p_Unresolved.Add($"resource {p_Name} not converted: {s_Ex.Message}");
                    };
                }
            }

            void AddTerrain(string p_Name, ResourceType p_Type, IReadOnlyList<ConvertedTerrainResource> p_Terrain, StringWriter p_TerrainLog)
            {
                p_Log.Write(p_TerrainLog);
                if (p_Terrain.Count == 0)
                    s_Left[p_Type.ToString()] = s_Left.GetValueOrDefault(p_Type.ToString()) + 1;

                foreach (var s_Converted in p_Terrain)
                {
                    if (s_Converted.Type == ResourceType.TerrainStreamingTree)
                        m_HeightTrees.Add(p_Name);
                    m_Context.AddGeneratedResource(s_Converted.Name, s_Converted.Data, s_Converted.Type, null);
                    foreach (var (s_Id, s_Chunk) in s_Converted.Chunks ?? [])
                        m_Context.AddChunk(s_Id, new MemoryChunk(s_Chunk, null, (int)Frostbite.Utils.HashQuick(s_Converted.Name)));
                    p_Log.WriteLine($"RES {s_Converted.Name} ({s_Converted.Type}) <- {p_Name}");
                    ++s_Added;
                }
            }

            void AddLight(string p_Name, string p_Target, IReadOnlyList<ConvertedEnlightenResource> p_Light)
            {
                foreach (var s_Converted in p_Light)
                    m_Context.AddGeneratedResource(s_Converted.Name, s_Converted.Data, s_Converted.Type, s_Converted.Meta);

                var s_Systems = p_Light.Count(p_L => p_L.Type == ResourceType.EnlightenSystem);
                p_Log.WriteLine($"RES {p_Target} with {p_Light.Count - 1 - s_Systems} probe set(s){(s_Systems == 0 ? "" : $" and {s_Systems} system(s) solved live")} <- {p_Name}");
                s_Added += p_Light.Count;
            }
        }

        /// <summary>
        /// A resource in the bundle's engine: physics built again in its Havok from the shapes,
        /// destruction converted class by class, meshes and textures fitted to its codecs, animation
        /// banks in its layouts and controllers. Each comes
        /// with the chunks it streams from, under their ids, whose meta names the moved resource.
        /// Each engine's codecs and converters are created when a resource first needs them.
        /// </summary>
        private sealed class ResourceConverters
        {
            private readonly ConvertedClosure m_Closure;
            private readonly EngineType m_Source;
            private readonly EngineType m_Target;
            private readonly ConcurrentDictionary<ResourceType, bool> m_Converts = new();

            /// <summary>MeshSets fitted to the target for shader matching, by source name, each kept until it is written.</summary>
            private readonly ConcurrentDictionary<string, MeshSetModel> m_FittedMeshes = new(StringComparer.OrdinalIgnoreCase);

            private IHavokConverter? m_Havok;
            private IHavokDestructionConverter? m_Destruction;
            private IHavokObjectModel? m_Model;
            private IHavokMaterials? m_Materials;
            private IMeshSetCodec? m_MeshFrom;
            private IMeshSetCodec? m_MeshTo;
            private ITextureCodec? m_TextureFrom;
            private ITextureCodec? m_TextureTo;
            private IChunkMetaWriter? m_ChunkMeta;
            private IAnimationBankImporter? m_AnimationFrom;
            private IImportedAnimationBankWriter? m_AnimationTo;
            private ITerrainConverter? m_Terrain;

            public ResourceConverters(ConvertedClosure p_Closure, EngineType p_Source, EngineType p_Target)
            {
                m_Closure = p_Closure;
                m_Source = p_Source;
                m_Target = p_Target;
            }

            private IHavokConverter Havok => m_Havok ??= EngineInterfaceRegistry.Create<IHavokConverter>(m_Source);
            private IHavokDestructionConverter Destruction => m_Destruction ??= EngineInterfaceRegistry.Create<IHavokDestructionConverter>(m_Source);
            private IHavokObjectModel Model => m_Model ??= EngineInterfaceRegistry.Create<IHavokObjectModel>(m_Target);
            private IHavokMaterials Materials => m_Materials ??= EngineInterfaceRegistry.Create<IHavokMaterials>(m_Target);
            private IMeshSetCodec MeshFrom => m_MeshFrom ??= EngineInterfaceRegistry.Create<IMeshSetCodec>(m_Source);
            private IMeshSetCodec MeshTo => m_MeshTo ??= EngineInterfaceRegistry.Create<IMeshSetCodec>(m_Target);
            private ITextureCodec TextureFrom => m_TextureFrom ??= EngineInterfaceRegistry.Create<ITextureCodec>(m_Source);
            private ITextureCodec TextureTo => m_TextureTo ??= EngineInterfaceRegistry.Create<ITextureCodec>(m_Target);
            private IChunkMetaWriter ChunkMeta => m_ChunkMeta ??= EngineInterfaceRegistry.Create<IChunkMetaWriter>(m_Target);
            private IAnimationBankImporter AnimationFrom => m_AnimationFrom ??= EngineInterfaceRegistry.Create<IAnimationBankImporter>(m_Source);
            private IImportedAnimationBankWriter AnimationTo => m_AnimationTo ??= EngineInterfaceRegistry.Create<IImportedAnimationBankWriter>(m_Target);

            /// <summary>
            /// Whether a resource of the type ships in the target under its moved name, which <see cref="Convert"/> gives it:
            /// the source engine reads it and the target engine writes it.
            /// </summary>
            public bool Converts(ResourceType p_Type)
            {
                if (!m_Converts.TryGetValue(p_Type, out var s_Converts))
                    m_Converts[p_Type] = s_Converts = p_Type switch
                    {
                        ResourceType.HavokPhysicsData => EngineInterfaceRegistry.IsSupported<IHavokConverter>(m_Source) && WritesPhysics(),
                        ResourceType.HavokDestructionPhysicsData => EngineInterfaceRegistry.IsSupported<IHavokDestructionConverter>(m_Source)
                            && Destruction.SupportsTarget(m_Target) && WritesPhysics(),
                        ResourceType.MeshSet => EngineInterfaceRegistry.IsSupported<IMeshSetCodec>(m_Source)
                            && EngineInterfaceRegistry.IsSupported<IMeshSetCodec>(m_Target) && EngineInterfaceRegistry.IsSupported<IChunkMetaWriter>(m_Target),
                        ResourceType.DxTexture => EngineInterfaceRegistry.IsSupported<ITextureCodec>(m_Source)
                            && EngineInterfaceRegistry.IsSupported<ITextureCodec>(m_Target) && EngineInterfaceRegistry.IsSupported<IChunkMetaWriter>(m_Target),
                        ResourceType.OccluderMesh or ResourceType.AnimTrackData => ResourceTypeProviders.ByType<IResourceStructs>(m_Target, p_P => p_P.Types).ContainsKey(p_Type),
                        ResourceType.AssetBank => EngineInterfaceRegistry.IsSupported<IAnimationBankImporter>(m_Source)
                            && EngineInterfaceRegistry.IsSupported<IImportedAnimationBankWriter>(m_Target),
                        _ => false,
                    };

                return s_Converts;
            }

            private bool WritesPhysics() =>
                EngineInterfaceRegistry.IsSupported<IHavokObjectModel>(m_Target) && EngineInterfaceRegistry.IsSupported<IHavokMaterials>(m_Target);

            /// <summary>The MeshSet fitted to the target's codec, kept for <see cref="Convert"/> to write.</summary>
            public MeshSetModel FitMesh(string p_Name, IResourceVariant p_Variant, TextWriter p_Log) =>
                m_FittedMeshes[p_Name] = Fitted(p_Name, p_Variant, p_Log);

            /// <summary>The MeshSet decoded and fitted to the target's codec, with the LODs and vertex usages the target has no room for logged.</summary>
            private MeshSetModel Fitted(string p_Name, IResourceVariant p_Variant, TextWriter p_Log)
            {
                if (!p_Variant.TryGetMeta(out var s_Meta))
                    throw new InvalidDataException("a MeshSet without meta");

                var s_Model = MeshFrom.Decode(new MeshSetPayload(p_Variant.ReadAll(), s_Meta));
                var s_Fitted = MeshSetConversion.ToEngine(s_Model, MeshTo, out var s_Dropped);
                if (s_Dropped.Count > 0)
                    p_Log.WriteLine($"DROPPED {p_Name}: {string.Join(", ", s_Dropped)}");

                return s_Fitted;
            }

            /// <summary>
            /// The resources a terrain resource becomes in the target's engine, which may be of other
            /// types and names (Frostbite 2 keeps its terrain resource where this engine keeps its visual
            /// terrain); null for a resource that is not terrain or a source without a terrain converter.
            /// </summary>
            public IReadOnlyList<ConvertedTerrainResource>? Terrain(IResourceVariant p_Variant, string p_Target, TextWriter p_Log) =>
                p_Variant.GetResourceType() is ResourceType.TerrainStreamingTree or ResourceType.VisualTerrain
                    or ResourceType.TerrainLayerCombinations or ResourceType.TerrainDecals && EngineInterfaceRegistry.IsSupported<ITerrainConverter>(m_Source)
                    ? (m_Terrain ??= EngineInterfaceRegistry.Create<ITerrainConverter>(m_Source)).Convert(p_Variant, p_Target, m_Closure.m_Mounter, m_Target, Material, p_Log)
                    : null;

            /// <summary>The resources a level's indirect light becomes in the target's engine; null for another resource, or with neither live radiosity nor the light of its probes.</summary>
            public IReadOnlyList<ConvertedEnlightenResource>? Light(ResourceType p_Type, IResourceVariant p_Variant, string p_Target) =>
                p_Type is ResourceType.EnlightenDatabase or ResourceType.EnlightenStaticDatabase or ResourceType.EnlightenShaderDatabase
                && m_Closure.m_Sb is var s_Sb && ConvertsLight(m_Source, s_Sb)
                    ? EngineInterfaceRegistry.Create<IEnlightenConverter>(m_Source)
                        .Convert(p_Type, p_Variant.ReadAll(), p_Target, s_Sb.LightProbes, m_Target, s_Sb.Lightmaps, s_Sb.LiveRadiosity,
                            s_Sb.LitPlacements.Where(p_P => s_Sb.LightmappedMeshes.Contains(p_P.Partition)).Select(Placed))
                    : null;

            private static PlacedMesh Placed(MeshPlacement p_Placement)
            {
                var m = p_Placement.Transform;
                return new PlacedMesh(((DataContainerId.Guid)p_Placement.Mesh).Id.Id, [m.M11, m.M12, m.M13, m.M21, m.M22, m.M23, m.M31, m.M32, m.M33, m.M41, m.M42, m.M43]);
            }

            /// <summary>The resource's payload, meta and chunks in the target's engine; null for a type not converted yet.</summary>
            /// <param name="p_Target">The moved name, in lower case as bundles keep it.</param>
            public (byte[] Data, byte[]? Meta, IReadOnlyList<(GUID Id, IChunkObject Chunk)> Chunks)? Convert(ResourceType p_Type, string p_Name, string p_Target, IResourceVariant p_Variant, TextWriter p_Log)
            {
                if (!Converts(p_Type))
                    return null;

                switch (p_Type)
                {
                    case ResourceType.HavokPhysicsData:
                        return Physics(Rewritten(p_Target, p_Variant, null));
                    case ResourceType.HavokDestructionPhysicsData:
                    {
                        var s_Data = Destruction.Convert(p_Variant.ReadAll(), m_Target, out var s_Dropped, m_Closure.m_PartLists.Contains(p_Target));
                        if (s_Dropped.Count > 0)
                            p_Log.WriteLine($"DROPPED {p_Target}: {string.Join(", ", s_Dropped.Select(p_D => $"{p_D.Value} {p_D.Key}"))}");
                        return Physics(s_Data);
                    }
                    case ResourceType.MeshSet:
                        return Mesh(p_Name, p_Target, p_Variant, p_Log);
                    case ResourceType.DxTexture:
                        return Texture(p_Name, p_Target, p_Variant);
                    case ResourceType.AssetBank:
                        return (AnimationTo.Write(AnimationFrom.Import(p_Variant.ReadAll()), p_Log), null, []);
                    case ResourceType.OccluderMesh or ResourceType.AnimTrackData:
                        return AsItIs(p_Type, p_Variant);
                    default:
                        return null;
                }
            }

            /// <summary>A physics resource whose object is placed at a scale, as the target needs it for that scale: its shapes and its hinge at the scale.</summary>
            public (byte[] Data, byte[]? Meta) PhysicsAt(float p_Scale, string p_Target, IResourceVariant p_Variant)
            {
                var (s_Data, s_Meta, _) = Physics(Model.WithScale(Rewritten(p_Target, p_Variant, p_Scale), p_Scale));
                return (s_Data, s_Meta);
            }

            private byte[] Rewritten(string p_Target, IResourceVariant p_Variant, float? p_Scale)
            {
                var s_Data = p_Variant.ReadAll();
                if (m_Closure.m_PartsTaken.TryGetValue(p_Target, out var s_Taken))
                    s_Data = Model.WithoutParts(s_Data, s_Taken);
                var s_Shapes = m_Closure.Shapes(Havok, s_Data, p_Target);
                if (m_Closure.m_Ladders.Contains(p_Target) && s_Shapes.Exists(p_S => p_S.Kind != "mesh"))
                    s_Shapes.RemoveAll(p_S => p_S.Kind == "mesh");
                var s_Hinge = Hinge(p_Target);
                if (p_Scale is { } s_Scale)
                    (s_Shapes, s_Hinge) = (hkpCollisionShape.Scaled(s_Shapes, s_Scale), s_Hinge == null ? null : s_Hinge with { Pivot = s_Hinge.Pivot * s_Scale });
                return Model.Rewrite(s_Data, s_Shapes, s_Hinge, m_Closure.m_PartLists.Contains(p_Target));
            }

            /// <summary>A resource the target lays out alike, as it is with its meta: the target reads and writes it back unchanged.</summary>
            private (byte[], byte[]?, IReadOnlyList<(GUID, IChunkObject)>) AsItIs(ResourceType p_Type, IResourceVariant p_Variant)
            {
                var s_Data = p_Variant.ReadAll();
                p_Variant.TryGetMeta(out var s_Meta);
                if (!ResourceTypeProviders.ByType<IResourceStructs>(m_Target, p_P => p_P.Types).TryGetValue(p_Type, out var s_Structs)
                    || !s_Structs.RoundTrip(p_Type, s_Data, s_Meta).AsSpan().SequenceEqual(s_Data))
                    throw new NotSupportedException($"the target does not read this {p_Type} as it is");

                return (s_Data, null, []);
            }

            /// <summary>What a physics resource's object hangs on, if it does.</summary>
            private hkpHinge? Hinge(string p_Target) => m_Closure.m_Hinges.TryGetValue(p_Target, out var s_Hinge)
                ? new hkpHinge(s_Hinge.Pivot, s_Hinge.Axis, s_Hinge.Up,
                    s_Hinge.Limits is var (s_Min, s_Max) ? (float.DegreesToRadians(s_Min), float.DegreesToRadians(s_Max)) : null, s_Hinge.Friction)
                : null;

            /// <summary>A packed material as the target's pair, the default's where it does not map, or as it is without a mapping.</summary>
            private uint Material(uint p_Packed) =>
                m_Closure.m_Sb.ConvertedMaterials is not { } s_Mapping ? p_Packed
                : s_Mapping.TryMap(p_Packed, out var s_Mapped, out _) ? s_Mapped
                : s_Mapping.DefaultPacked;

            /// <summary>Physics with the header's packed materials as the target's pairs, the default's where one does not map.</summary>
            private (byte[], byte[]?, IReadOnlyList<(GUID, IChunkObject)>) Physics(byte[] p_Written)
            {
                if (m_Closure.m_Sb.ConvertedMaterials is { } s_Mapping)
                {
                    var s_Default = s_Mapping.DefaultPacked;
                    p_Written = Materials.WithMaterialFlagsAndIndices(p_Written,
                        p_Packed => s_Mapping.TryMap(p_Packed, out var s_Mapped, out _) ? s_Mapped : s_Default);
                }

                return (p_Written, Model.Meta(p_Written), []);
            }

            /// <summary>
            /// The MeshSet fitted to the target and renamed with its LODs, the subsets the closure
            /// gave a layout repacked to it; the kept LODs' chunks as they are, the repacked ones' written again.
            /// The model fitted for shader matching is used and released, or the MeshSet is fitted here.
            /// </summary>
            private (byte[], byte[]?, IReadOnlyList<(GUID, IChunkObject)>) Mesh(string p_Name, string p_Target, IResourceVariant p_Variant, TextWriter p_Log)
            {
                if (!m_FittedMeshes.TryRemove(p_Name, out var s_Model))
                    s_Model = Fitted(p_Name, p_Variant, p_Log);

                var s_Fitted = MeshSetConversion.Renamed(s_Model, m_Closure.Moved);
                var s_Repacked = new Dictionary<GUID, byte[]>();
                if (m_Closure.m_Layouts.TryGetValue(p_Name, out var s_Layouts))
                    s_Fitted = Repacked(p_Target, s_Fitted, s_Layouts, s_Repacked, p_Log);
                if (m_Closure.m_Sb.ScatteredMeshes.ContainsKey(p_Name.ToLowerInvariant()))
                    s_Fitted = MeshSetConversion.StreamInstanced(s_Fitted);

                var s_Written = MeshTo.Encode(s_Fitted);
                var s_Chunks = s_Fitted.Lods.Where(p_L => p_L.ChunkId != GUID.Empty).Select(p_L => p_L.ChunkId).Distinct()
                    .Select(p_Id => (p_Id, Chunk(p_Id, s_Repacked.GetValueOrDefault(p_Id), p_Target))).ToList();
                return (s_Written.Data, s_Written.Meta, s_Chunks);
            }

            /// <summary>
            /// The MeshSet with each subset that has a layout repacked to it, and the chunks of the LODs repacked, by id;
            /// usages a layout has that the source lacks are logged, as they are written as zero.
            /// </summary>
            private MeshSetModel Repacked(string p_Target, MeshSetModel p_Model, Dictionary<(int Lod, int Subset), VertexLayout> p_Layouts, Dictionary<GUID, byte[]> p_Chunks,
                TextWriter p_Log)
            {
                var s_Lods = p_Model.Lods.ToList();
                for (var l = 0; l < s_Lods.Count; ++l)
                {
                    var s_Lod = s_Lods[l];
                    if (s_Lod.ChunkId == GUID.Empty || p_Chunks.ContainsKey(s_Lod.ChunkId)
                        || !Enumerable.Range(0, s_Lod.Subsets.Count).Any(i => p_Layouts.ContainsKey((l, i)))
                        || s_Lod.Subsets.Any(p_S => VertexLayout.OneStream(p_S) == null))
                        continue;

                    var s_Layouts = s_Lod.Subsets.Select((p_S, i) => p_Layouts.TryGetValue((l, i), out var s_Layout) ? s_Layout : VertexLayout.Of(p_S)).ToList();
                    var s_Chunk = MountedTextures.WholeChunk(m_Closure.m_Mounter, s_Lod.ChunkId).ReadAll();
                    (s_Lods[l], p_Chunks[s_Lod.ChunkId]) = VertexRepacking.Repack(s_Lod, s_Chunk, s_Layouts, out var s_Missing);
                    if (s_Missing.Count > 0)
                        p_Log.WriteLine($"ZEROED {p_Target} LOD {l}: the source has no {string.Join(", ", s_Missing)}");
                }

                return VertexRepacking.RepackEmbedded(p_Model with { Lods = s_Lods }, p_Layouts);
            }

            /// <summary>
            /// The texture in the target's formats and streaming groups under the moved name, its chunk
            /// written again where the format changes and as it is otherwise.
            /// </summary>
            private (byte[], byte[]?, IReadOnlyList<(GUID, IChunkObject)>) Texture(string p_Name, string p_Target, IResourceVariant p_Variant)
            {
                // Streaming groups are the target game's, so a texture of a group it lacks gets the nearest it has.
                var (_, s_Fitted) = MountedTextures.Fit(m_Closure.m_Mounter, p_Name, p_Variant.ReadAll(), TextureFrom, TextureTo,
                    m_Closure.m_Sb.TextureGroups.Value, m_Closure.m_Sb.LargestTexture);
                if (s_Fitted.ChunkId == GUID.Empty)
                {
                    var s_Whole = TextureTo.Encode(s_Fitted, p_Target);
                    return (s_Whole.Header, s_Whole.Meta, []);
                }

                // The engine takes a chunk for compressed by its id alone. The source leaves some large ones uncompressed.
                var s_Source = s_Fitted.ChunkId;
                if (!s_Source.HasCompressionFlag())
                {
                    s_Fitted.ChunkId = new GUID(s_Source.ToString());
                    s_Fitted.ChunkId.SetCompressionFlag(true);
                }

                var s_Written = TextureTo.Encode(s_Fitted, p_Target);
                return (s_Written.Header, s_Written.Meta, [(s_Fitted.ChunkId, MountedTextures.Chunk(m_Target, s_Fitted,
                    s_Written.Chunk.Length > 0 ? new SpooledBytes(s_Written.Chunk) : Spooled(MountedTextures.WholeChunk(m_Closure.m_Mounter, s_Source)), p_Target))]);
            }

            /// <summary>
            /// The chunk of a mesh, from the source or as given, with meta naming the resource it belongs to by its moved name.
            /// </summary>
            private IChunkObject Chunk(GUID p_Id, byte[]? p_Data, string p_Resource)
            {
                var s_Hash = (int)Frostbite.Utils.HashQuick(p_Resource);
                return new MemoryChunk(p_Data != null ? new SpooledBytes(p_Data) : Spooled(MountedTextures.WholeChunk(m_Closure.m_Mounter, p_Id)), ChunkMeta.Create(s_Hash, null), s_Hash);
            }

            private static SpooledBytes Spooled(IReadableObject p_Object)
            {
                using var s_Reader = p_Object.GetReader();
                return new SpooledBytes(s_Reader, s_Reader.Length);
            }
        }

        /// <summary>
        /// The mapping of the source's materials to the target's, made once per superbundle from the
        /// grid of the level the closure is in and the target game mounted beside the source; none
        /// where either is missing or the source has no rules to name its materials.
        /// </summary>
        private MaterialMapping? Materials(ConversionRules p_Rules, IEnumerable<string> p_Roots, TextWriter p_Log)
        {
            if (m_Sb.ConvertedMaterials != null || p_Rules.MaterialKeywords.Count == 0)
                return m_Sb.ConvertedMaterials;

            var s_TargetMounter = m_Target;
            var s_Level = p_Roots.Select(p_R => p_R.Split('/')).Where(p_P => p_P.Length > 3).Select(p_P => string.Join('/', p_P.Take(3)) + '/').FirstOrDefault();
            var s_GridName = s_Level == null ? null : m_Mounter.GetPartitions().Keys
                .Where(p_N => p_N.StartsWith(s_Level, StringComparison.OrdinalIgnoreCase) && p_N.Contains("materialgrid", StringComparison.OrdinalIgnoreCase)).Min(StringComparer.Ordinal);
            if (s_TargetMounter == null || s_GridName == null || !m_Mounter.TryGetPartition(s_GridName, out var s_Grid))
            {
                p_Log.WriteLine("Materials are not mapped: mount the target game beside the source, with the level's material grid.");
                return null;
            }

            var s_TargetReader = m_Sb.Partitions.Reader;
            DatabasePartitionBase? Source(string p_Name) => m_Mounter.TryGetPartition(p_Name, out var s_P) ? m_Reader.FromPartitionObject(p_Name, s_P.FirstVariant) : null;
            DatabasePartitionBase? Target(string p_Name) => s_TargetMounter.TryGetPartition(p_Name, out var s_P) ? s_TargetReader.FromPartitionObject(p_Name, s_P.FirstVariant) : null;

            m_Sb.ConvertedMaterials = new MaterialMapping(
                EngineInterfaceRegistry.Create<IMaterialGridRules>(m_Mounter.GetEngineType()), Source, m_Reader.FromPartitionObject(s_GridName, s_Grid.FirstVariant),
                p_Guid => m_Mounter.TryGetPartitionByGuid(p_Guid, out var s_Name, out _) ? s_Name : null,
                EngineInterfaceRegistry.Create<IMaterialGridRules>(m_Sb.EngineType), Target, p_Rules.MaterialKeywords, p_Rules.MaterialProperties);
            p_Log.WriteLine($"Materials mapped from {s_GridName} by its rows' assets.");
            return m_Sb.ConvertedMaterials;
        }

        /// <summary>
        /// Gives each converted sub-world that has no RegistryContainer the one its source's network
        /// registry makes, over the objects the bundle has. Where the source has none, as nothing in it is
        /// networked, it gets one all the same: the target's engine reads every sub-world's.
        /// </summary>
        private void AddRegistries(PartitionConversion p_Conversion, List<(string Name, DatabasePartitionBase Partition)> p_Converted, TextWriter p_Log)
        {
            var s_Target = EngineInterfaceRegistry.Create<IEbxTypeLibrary>(m_Sb.EngineType);
            var s_ConvertedInstances = p_Converted.ToDictionary(p_C => p_C.Partition.PartitionGuid,
                p_C => p_C.Partition.Instances.Select(p_I => p_I.InstanceId).ToHashSet());

            bool Kept(CtrRefBase p_Ref) =>
                p_Conversion.ShippedPartitions?.Contains(p_Ref.PartitionGuid) == true
                && p_Conversion.SourceInstance(p_Ref) is { } s_Instance && p_Conversion.Converts(s_Instance.GetType())
                && (!s_ConvertedInstances.TryGetValue(p_Ref.PartitionGuid, out var s_Ids)
                    || s_Ids.Contains(new DataContainerId.Guid(PartitionConversion.InstanceGuid(p_Ref.PartitionGuid, p_Ref.InstanceId))));

            if (p_Conversion.Rules.NetworkRegistrySuffix is not { } s_Suffix)
                return;

            for (var i = 0; i < p_Converted.Count; ++i)
            {
                var (s_Name, s_Partition) = p_Converted[i];
                if (!NetworkRegistries.Lacks(s_Partition))
                    continue;

                var s_Source = m_Mounter.TryGetPartition(s_Name + s_Suffix, out var s_Registry) ? m_Reader.FromPartitionObject(s_Name + s_Suffix, s_Registry.FirstVariant) : null;
                p_Converted[i] = (s_Name, NetworkRegistries.WithRegistry(s_Target, s_Partition, s_Source, p_R => p_Conversion.SourceInstance(p_R)?.GetType(), Kept, p_Conversion.Report, out var s_Registered));
                var s_Networked = AddNetworkedEntities(p_Converted[i].Partition, p_Converted);
                p_Log.WriteLine($"REG {s_Name}: {s_Registered} object(s) from {(s_Source == null ? "no registry" : s_Name + s_Suffix)}; the target's rules add {s_Networked}");
            }
        }

        /// <summary>
        /// Lists in the sub-world's registry what the target's rules list over the converted
        /// partitions that the source's registry does not name. What it added, by list.
        /// </summary>
        private string AddNetworkedEntities(DatabasePartitionBase p_SubWorld, List<(string Name, DatabasePartitionBase Partition)> p_Converted)
        {
            var s_Engine = m_Sb.EngineType;
            if (!EngineInterfaceRegistry.IsSupported<IRegistryRules>(s_Engine)
                || p_SubWorld.Instances.FirstOrDefault(p_I => p_I.GetType().Name == NetworkedObjects.ContainerType) is not { } s_Container)
                return "none";

            var s_Added = NetworkedObjects.Add(s_Container, NetworkedObjects.Of(EngineInterfaceRegistry.Create<IRegistryRules>(s_Engine),
                p_Converted.Select(p_C => p_C.Partition).ToList(), m_Sb.ConvertedPartitions.Values, NetworkedObjects.Loaded(m_Sb, p_Converted.Select(p_C => p_C.Partition))));
            return s_Added.Count == 0 ? "none" : string.Join(", ", s_Added.Select(p_A => $"{p_A.Value} {p_A.Key}"));
        }

        /// <summary>
        /// Excludes each reference to a sub-world the closure skips by prefix: the game would otherwise
        /// load its bundle, which is named as its sub-world is, and this superbundle does not have.
        /// </summary>
        private void ExcludeSkippedSubWorlds(List<(string Name, DatabasePartitionBase Partition)> p_Converted, TextWriter p_Log)
        {
            var s_Skipped = m_SkipPrefixes.Select(Moved).ToList();
            foreach (var (s_Name, s_Partition) in p_Converted)
            {
                foreach (var s_Instance in s_Partition.Instances.Where(p_I => p_I.GetType().Name == "SubWorldReferenceObjectData"))
                {
                    var s_Type = s_Instance.GetType();
                    if (s_Type.GetProperty("BundleName")?.GetValue(s_Instance) is not string { Length: > 0 } s_Bundle)
                        continue;

                    if (!s_Skipped.Any(p_P => s_Bundle.StartsWith(p_P, StringComparison.OrdinalIgnoreCase)))
                    {
                        if (s_Type.GetProperty("IsWin32SubLevel")?.GetValue(s_Instance) is true && s_Type.GetProperty("Excluded")?.GetValue(s_Instance) is not true)
                            m_Sb.LoadedSubWorlds.Add(s_Bundle);
                        continue;
                    }

                    // Excluded alone still has the game load an autoloaded sub-world's bundle.
                    s_Type.GetProperty("Excluded")!.SetValue(s_Instance, true);
                    s_Type.GetProperty("AutoLoad")!.SetValue(s_Instance, false);
                    p_Log.WriteLine($"EXCLUDED sub-world {s_Bundle} in {s_Name}");
                }
            }
        }

        /// <summary>The fields an object is nothing without: a reference object's blueprint, a terrain's asset, a mesh's, a radiosity's data, an animation's set, an effect's emitter or a movie (the engine starts either unchecked).</summary>
        private static readonly string[] s_EssentialAssets = ["Blueprint", "TerrainAsset", "Mesh", "EnlightenData", "AnimationSet", "Sound", "Emitter", "Movie"];

        /// <summary>
        /// Assets whose data is in a resource only some engines convert, with whether a source engine
        /// does: an animation set's clips are in an ANT bank. Where it does not, the asset is left out
        /// with what refers to it. The Enlighten databases are converted only with the light they are to hold, or to be solved live.
        /// </summary>
        private static readonly Dictionary<string, Func<EngineType, SbBuildingContext, bool>> s_ResourceAssets = new()
        {
            ["AntAnimationSetAsset"] = (p_Source, _) => EngineInterfaceRegistry.IsSupported<IAnimationBankImporter>(p_Source),
            ["EnlightenDataAsset"] = ConvertsLight,
            ["StaticEnlightenData"] = ConvertsLight,
        };

        private static bool ConvertsLight(EngineType p_Source, SbBuildingContext p_Sb) =>
            (p_Sb.LiveRadiosity || p_Sb.LightProbes != null) && EngineInterfaceRegistry.IsSupported<IEnlightenConverter>(p_Source);

        /// <summary>
        /// Takes each object whose essential asset the closure left out, a vehicle spawn without its
        /// vehicle say, out of every list that names it, directly (a world's objects, connections) or
        /// in an element (a static model group's members): the game creates every listed object,
        /// excluded or not, and would use what it has not got.
        /// </summary>
        private static void DropEmptyReferences(List<(string Name, DatabasePartitionBase Partition)> p_Converted, TextWriter p_Log)
        {
            static bool Empty(DataContainerBase p_Instance) =>
                s_EssentialAssets.Any(p_F => p_Instance.GetType().GetProperty(p_F)?.GetValue(p_Instance) is CtrRefBase { } s_Asset && s_Asset.IsNull())
                && p_Instance.GetType().GetProperty("BundleName")?.GetValue(p_Instance) is not string { Length: > 0 };

            Drop(p_Converted, p_Converted.SelectMany(p_C => p_C.Partition.Instances.Where(Empty)
                    .Select(p_I => (Key: UnlinkedObjects.Key(p_C.Partition.PartitionGuid, p_I.InstanceId), Type: p_I.GetType().Name)))
                .ToDictionary(p_E => p_E.Key, p_E => p_E.Type), "its asset", p_Log);
        }

        /// <summary>
        /// Leaves out what the level has switched off as it starts, as ruins are in the place of what stands until it falls,
        /// and has that stand for good. The logic between them is not converted whole, and the target builds what it is not
        /// told about.
        /// </summary>
        /// <param name="p_Members">Whether to go through what was placed out of the static model groups, or the rest.</param>
        private void LeaveOutSwitchedOff(PartitionConversion p_Conversion, List<(string Name, DatabasePartitionBase Partition)> p_Converted, IEnumerable<string> p_Roots, bool p_Members, TextWriter p_Log)
        {
            if (!EngineInterfaceRegistry.IsSupported<ISwitchedOff>(m_Mounter.GetEngineType()) || !EngineInterfaceRegistry.IsSupported<ILevelReader>(m_Mounter.GetEngineType()))
                return;

            m_Sb.SwitchedOff ??= SwitchedOff(p_Conversion.SourcePartitions!, p_Roots);
            if (m_Sb.SwitchedOff == null)
                return;

            // A group's members are objects only once they are placed singly.
            static string Key(PlacedObject p_Object) => UnlinkedObjects.Key(p_Object.Partition, p_Object.Target);
            var s_Placed = p_Converted.SelectMany(p_C => p_C.Partition.Instances.Select(p_I => UnlinkedObjects.Key(p_C.Partition.PartitionGuid, p_I.InstanceId))).ToHashSet();
            var s_Off = m_Sb.SwitchedOff.Off.Where(p_O => p_O.Member != null == p_Members && s_Placed.Contains(Key(p_O))).ToList();
            foreach (var s_Object in s_Off.GroupBy(p_O => p_O.What))
                p_Log.WriteLine($"LEFT OUT {s_Object.Count()} {s_Object.Key}: switched off as the level starts");
            Drop(p_Converted, s_Off.ToDictionary(Key, p_O => p_O.What), "being switched on", p_Log);

            var s_Stays = m_Sb.SwitchedOff.Replaced.Where(p_O => p_O.Member != null == p_Members && s_Placed.Contains(Key(p_O))).ToList();
            var s_Replaced = s_Stays.Select(Key).ToHashSet();
            foreach (var s_Instance in p_Converted.SelectMany(p_C => p_C.Partition.Instances))
            {
                if (s_Instance.GetType().GetProperty("PropertyConnections")?.GetValue(s_Instance) is not IList s_Connections)
                    continue;

                for (var i = s_Connections.Count - 1; i >= 0; --i)
                {
                    var s_Type = s_Connections[i]!.GetType();
                    if (s_Type.GetProperty("Target")!.GetValue(s_Connections[i]) is CtrRefBase s_Target && !s_Target.IsNull() && s_Replaced.Contains(UnlinkedObjects.Key(s_Target.PartitionGuid, s_Target.InstanceId))
                        && s_Type.GetProperty("TargetFieldId")!.GetValue(s_Connections[i]) is int s_Field && m_Sb.SwitchedOff.Fields.Contains(s_Field))
                        s_Connections.RemoveAt(i);
                }
            }

            foreach (var s_Object in s_Stays.GroupBy(p_O => p_O.What))
                p_Log.WriteLine($"STAYS {s_Object.Count()} {s_Object.Key}: what would take its place is left out");
        }

        /// <summary>What the level the closure is in has switched off; null where it is in no level's folder.</summary>
        private SwitchedObjects? SwitchedOff(Func<GUID, DatabasePartitionBase?> p_Open, IEnumerable<string> p_Roots)
        {
            DatabasePartitionBase? Open(string p_Name) => m_Mounter.TryGetPartition(p_Name, out var s_Mounted) ? m_Reader.FromPartitionObject(p_Name, s_Mounted.FirstVariant) : null;

            var s_Levels = EngineInterfaceRegistry.Create<ILevelReader>(m_Mounter.GetEngineType());
            var s_Folders = p_Roots.Select(p_R => p_R[..(p_R.LastIndexOf('/') + 1)]).Distinct().ToList();
            var s_Level = m_Mounter.GetPartitions().Keys.Where(p_N => s_Folders.Contains(p_N[..(p_N.LastIndexOf('/') + 1)], StringComparer.OrdinalIgnoreCase)).Order(StringComparer.Ordinal)
                .Select(Open).FirstOrDefault(p_P => p_P != null && s_Levels.Outline(p_P) != null);
            return s_Level == null ? null : EngineInterfaceRegistry.Create<ISwitchedOff>(m_Mounter.GetEngineType()).Of(s_Level, p_Open, Open);
        }

        /// <summary>Takes objects out of every list that names them.</summary>
        /// <param name="p_Objects">Their types, by <see cref="UnlinkedObjects.Key"/>.</param>
        private static void Drop(List<(string Name, DatabasePartitionBase Partition)> p_Converted, Dictionary<string, string> p_Objects, string p_Without, TextWriter p_Log)
        {
            if (p_Objects.Count == 0)
                return;

            string? EmptyNamed(object? p_Value) => p_Value switch
            {
                CtrRefBase s_Ref when !s_Ref.IsNull() => p_Objects.GetValueOrDefault(UnlinkedObjects.Key(s_Ref.PartitionGuid, s_Ref.InstanceId)),
                EbxSerializable s_Element and not DataContainerBase => s_Element.GetType().GetProperties()
                    .Where(p_P => typeof(CtrRefBase).IsAssignableFrom(p_P.PropertyType))
                    .Select(p_P => EmptyNamed(p_P.GetValue(s_Element))).FirstOrDefault(p_T => p_T != null),
                _ => null,
            };

            var s_Dropped = new SortedDictionary<string, int>(StringComparer.Ordinal);
            foreach (var s_Instance in p_Converted.SelectMany(p_C => p_C.Partition.Instances))
            {
                foreach (var s_Property in s_Instance.GetType().GetProperties())
                {
                    if (s_Property.GetIndexParameters().Length > 0 || s_Property.GetValue(s_Instance) is not IList s_List)
                        continue;

                    for (var i = s_List.Count - 1; i >= 0; --i)
                    {
                        if (EmptyNamed(s_List[i]) is not { } s_Type)
                            continue;

                        s_List.RemoveAt(i);
                        var s_What = $"{s_Type} in {s_Instance.GetType().Name}.{s_Property.Name}";
                        s_Dropped[s_What] = s_Dropped.GetValueOrDefault(s_What) + 1;
                    }
                }
            }

            foreach (var (s_What, s_Count) in s_Dropped)
                p_Log.WriteLine($"DROPPED {s_Count} {s_What} without {p_Without}");
        }

        /// <summary>
        /// Reports each converted reference into a partition whose conversion failed: that partition counted as shipped
        /// while the partitions were converted, so the reference is left to a partition the bundle does not have.
        /// </summary>
        private static void ReportDangling(List<(string Name, DatabasePartitionBase Partition)> p_Converted, IReadOnlyDictionary<GUID, string> p_Failed, List<string> p_Unresolved)
        {
            if (p_Failed.Count == 0)
                return;

            IEnumerable<CtrRefBase> References(object? p_Value) => p_Value switch
            {
                CtrRefBase s_Ref => [s_Ref],
                byte[] => [],
                IList s_List => s_List.Cast<object?>().SelectMany(References),
                EbxSerializable s_Element and not DataContainerBase => Fields(s_Element),
                _ => [],
            };

            IEnumerable<CtrRefBase> Fields(object p_Object) => p_Object.GetType().GetProperties()
                .Where(p_P => p_P.GetIndexParameters().Length == 0)
                .SelectMany(p_P => References(p_P.GetValue(p_Object)));

            foreach (var (s_Name, s_Partition) in p_Converted)
            {
                var s_Dangling = s_Partition.Instances.SelectMany(Fields)
                    .Where(p_R => !p_R.IsNull() && p_Failed.ContainsKey(p_R.PartitionGuid))
                    .GroupBy(p_R => p_Failed[p_R.PartitionGuid]);
                foreach (var s_Group in s_Dangling)
                    p_Unresolved.Add($"partition {s_Name} refers {s_Group.Count()} time(s) to {s_Group.Key}, which was not converted");
            }
        }

        /// <summary>
        /// Lets go of each reference to an instance its own partition has not got, which could not be written: one was
        /// taken out of a converted partition with something still naming it.
        /// </summary>
        private static void DropDangling(List<(string Name, DatabasePartitionBase Partition)> p_Converted, IReadOnlyDictionary<string, DatabasePartitionBase> p_Sources, TextWriter p_Log)
        {
            foreach (var (s_Name, s_Partition) in p_Converted)
            {
                var s_Has = s_Partition.Instances.Select(p_I => p_I.InstanceId).ToHashSet();
                bool Dangles(CtrRefBase p_Ref) => !p_Ref.IsNull() && p_Ref.PartitionGuid == s_Partition.PartitionGuid && !s_Has.Contains(p_Ref.InstanceId);
                foreach (var s_Instance in s_Partition.Instances)
                foreach (var s_Property in s_Instance.GetType().GetProperties().Where(p_P => p_P.GetIndexParameters().Length == 0))
                {
                    var s_Value = s_Property.GetValue(s_Instance);
                    var s_Dangling = PartitionConversion.ReferencesIn(s_Value is DataContainerBase or byte[] ? null : s_Value).Where(Dangles).ToList();
                    if (s_Dangling.Count == 0)
                        continue;

                    foreach (var s_Id in s_Dangling.Select(p_R => p_R.InstanceId).Distinct())
                    {
                        var s_Was = p_Sources.GetValueOrDefault(s_Name)?.Instances.FirstOrDefault(p_I => new DataContainerId.Guid(PartitionConversion.InstanceGuid(s_Partition.PartitionGuid, p_I.InstanceId)).Equals(s_Id));
                        p_Log.WriteLine($"DANGLING {s_Name}: {s_Instance.GetType().Name}.{s_Property.Name} named a {s_Was?.GetType().Name ?? "?"} that is taken out of it");
                    }

                    if (s_Value is IList s_List && s_List.Count > 0 && s_List[0] is CtrRefBase)
                    {
                        for (var i = s_List.Count - 1; i >= 0; --i)
                            if (Dangles((CtrRefBase)s_List[i]!))
                                s_List.RemoveAt(i);
                    }
                    else
                    {
                        foreach (var s_Ref in s_Dangling)
                            s_Ref.SetValue(GUID.Empty, new DataContainerId.Guid(GUID.Empty));
                    }
                }
            }
        }

        /// <summary>
        /// Points each converted mesh material at a target shader for the same kind of mesh like its
        /// own, by the parameters their materials set, or at the most used diffuse shader where none
        /// is alike; also a target shader of the source's own that draws fewer subsets than a stand-in.
        /// The target shaders it points them at, by partition name.
        /// </summary>
        private IReadOnlyList<string> RebindShaders(List<(string Name, DatabasePartitionBase Partition)> p_Converted, TextWriter p_Log)
        {
            if (m_Target is not { } s_Game)
            {
                p_Log.WriteLine("Shaders are not rebound: mount the target game beside the source.");
                return [];
            }

            var s_Bindings = EngineInterfaceRegistry.Create<IShaderBindings>(m_Sb.EngineType);
            var s_Pools = m_Sb.ShaderStandIns ??= MountedShaders.ByMesh(s_Game, m_Sb.Partitions.Reader, s_Bindings);

            var s_Used = new MaterialShaders();
            var s_UsedBy = new Dictionary<string, MaterialShaders> { [MountedShaders.c_Skinned] = new(), [MountedShaders.c_Composite] = new() };
            foreach (var (_, s_Partition) in p_Converted)
            {
                s_Used.Add(s_Bindings, s_Partition);
                if (s_UsedBy.TryGetValue(s_Partition.PrimaryInstance.GetType().Name, out var s_Kind))
                    s_Kind.Add(s_Bindings, s_Partition);
            }

            // A variation an earlier bundle has is drawn on this one's meshes too.
            var s_Here = p_Converted.Select(p_C => p_C.Partition.PartitionGuid).ToHashSet();
            var s_Varying = p_Converted.SelectMany(p_C => s_Bindings.MaterialVariations(p_C.Partition)).Select(p_V => p_V.Variation.Partition).Where(p_G => !s_Here.Contains(p_G)).ToHashSet();
            foreach (var s_Partition in m_Sb.ConvertedPartitions.Values.Where(p_P => s_Varying.Contains(p_P.PartitionGuid)))
                s_Used.Add(s_Bindings, s_Partition);

            // A shader stands in by one the target draws the same kind of mesh with, as only those
            // have the skinned or composite permutations; by any mesh's where none is alike.
            var s_Skinned = s_UsedBy[MountedShaders.c_Skinned].ByShader();
            var s_Composite = s_UsedBy[MountedShaders.c_Composite].ByShader();
            string Kind(InstanceRef p_Shader) => s_Skinned.ContainsKey(p_Shader) ? MountedShaders.c_Skinned
                : s_Composite.ContainsKey(p_Shader) ? MountedShaders.c_Composite : MountedShaders.c_Rigid;

            var s_To = EngineInterfaceRegistry.Create<IMeshSetCodec>(m_Sb.EngineType);
            var s_GameIndex = ShaderDatabaseIndex.Get(s_Game);
            var s_SourceIndex = ShaderDatabaseIndex.Get(m_Mounter);
            var s_Declarations = new SolutionLayouts(() => s_GameIndex.Declarations,
                p_Shader => s_Game.TryGetPartitionByGuid(p_Shader.Partition, out var s_Name, out _) ? s_GameIndex.Builder.GetShaderKey(s_Name) : null, s_To);
            var s_AllSubsets = ConvertedSubsets(p_Converted, s_Bindings, s_To, p_Log).ToList();

            // The stand-in an earlier bundle translated a shader onto, from any pool.
            ShaderStandIn? Translated(InstanceRef p_Shader, ShaderParameters p_Parameters)
            {
                var s_Moved = Moved(Name(m_Mounter, p_Shader)).ToLowerInvariant();
                if (m_Sb.TranslatedShaders.FirstOrDefault(p_T => p_T.Shader.Name == s_Moved) is not { Shader: { } s_Translation })
                    return null;

                foreach (var s_Pool in s_Pools.Values)
                foreach (var s_Candidate in s_Pool.Shaders)
                {
                    if (s_GameIndex.Builder.GetShaderKey(Name(s_Game, s_Candidate)) == s_Translation.TemplateKey)
                        return s_Pool.Of(s_Candidate, p_Parameters);
                }

                return null;
            }

            // Decals, flares and screen effects draw with shaders no mesh material names, which nothing can stand in for.
            var s_Meshless = p_Converted.SelectMany(p_C => s_Bindings.MeshlessShaders(p_C.Partition)).Except(s_Used.ByShader().Keys).ToHashSet();
            var s_Carried = m_Sb.TranslateShaders ? CarryShaders(s_Used.ByShader().Keys, s_Meshless, s_AllSubsets, s_To, s_Game, p_Log) : [];
            var s_GBuffers = m_Sb.TranslateShaders && GBufferShaders.Supports(m_Mounter, s_Game)
                ? new GBufferShaders(m_Mounter, s_Game, m_Move is var (s_MoveFrom, _) ? s_MoveFrom : null) : null;

            var s_SourceVolumes = s_SourceIndex.Volumes;
            var s_Candidates = new ShaderCandidates(s_Declarations, s_To, s_AllSubsets, s_Used.ByShader(), s_Pools[""], p_Shader => s_Pools[Kind(p_Shader)],
                p_Shader => s_Game.TryGetPartitionByGuid(p_Shader.Partition, out _, out _),
                s_Pools[""].Where(p_S => s_GameIndex.Volumes.Contains(s_GameIndex.Builder.GetShaderKey(Name(s_Game, p_S)))),
                p_Shader => s_SourceVolumes.Contains(s_SourceIndex.Builder.GetShaderKey(Name(m_Mounter, p_Shader))),
                Translated, s_Carried,
                s_GBuffers == null ? null : (InstanceRef p_Shader, InstanceRef p_StandIn) => s_GBuffers.Translates(Name(m_Mounter, p_Shader), Name(s_Game, p_StandIn)),
                m_Layouts);
            var s_Choices = ShaderSelection.Choose(s_Candidates);
            LogChoices(s_Choices, s_Carried, s_Game, p_Log);

            foreach (var (s_Mesh, s_Layouts) in s_Choices.Layouts)
            {
                if (!m_Layouts.TryGetValue(s_Mesh, out var s_Known))
                    m_Layouts[s_Mesh] = s_Known = new Dictionary<(int, int), VertexLayout>();
                foreach (var (s_Subset, s_Layout) in s_Layouts)
                    s_Known[s_Subset] = s_Layout;
            }

            if (SharesConversions)
            {
                foreach (var s_Mesh in s_Choices.Written.GroupBy(p_S => p_S.Mesh))
                    m_Sb.ConvertedMeshSubsets.TryAdd(s_Mesh.Key, s_Mesh.DistinctBy(p_S => (p_S.Lod, p_S.Index)).ToList());
            }

            foreach (var s_Drawn in s_Choices.Written.GroupBy(p_S => p_S.Shader))
            {
                var s_Shader = Moved(Name(m_Mounter, s_Drawn.Key)).ToLowerInvariant();
                if (!m_Sb.DeclarationsByShader.TryGetValue(s_Shader, out var s_Its))
                    m_Sb.DeclarationsByShader[s_Shader] = s_Its = new();
                s_Its.UnionWith(s_Drawn.Select(p_S => p_S.Declaration));
                foreach (var s_Subset in s_Drawn.Where(p_S => p_S.Instancing != null))
                {
                    if (VertexLayout.OneStream(s_Subset.Subset) is { } s_Own)
                        s_Its.UnionWith(s_Declarations.InstancedDeclarations(s_Own));
                }

                m_Sb.UsedDeclarations.UnionWith(s_Its);
            }

            // A translated shader keeps its own shader and parameters: it draws with its stand-in's solutions, so
            // its subsets were repacked like the stand-in's above, but its materials are not pointed at it.
            // So does a transparent one an opaque shader would stand in for: without solutions it is not drawn.
            var (s_Translated, s_Undrawn) = m_Sb.TranslateShaders
                ? TranslateShaders(s_Choices.Picks, s_Choices.Alike, s_Game, s_GBuffers, p_Log)
                : ([], []);
            // A mesh with a lightmap is drawn by lightmapped solutions only, so what each of its subsets is drawn as, in
            // each variation, has to have one for its layout, but for those only shadows and depth are drawn with. A mesh an earlier bundle converted loses its lightmap when
            // a variation of this one has none.
            bool Lightmapped(ConvertedSubset p_Subset) => s_GBuffers != null && s_Choices.Picks.TryGetValue(p_Subset.Shader, out var s_Pick)
                && s_GBuffers.TargetKey(Name(s_Game, s_Pick.Shader)) is var s_Key && m_Sb.LightmappedTemplates.Contains(s_Key)
                && s_GameIndex.Declarations.DrawsLightmapped(s_Key, p_Subset.Declaration, p_Subset.Skinning);
            var s_Guids = p_Converted.ToDictionary(p_C => p_C.Name, p_C => p_C.Partition.PartitionGuid);
            foreach (var s_Mesh in s_Choices.Written.Where(p_S => !p_S.DepthOnly).GroupBy(p_S => p_S.Mesh))
            {
                if (!s_Guids.TryGetValue(s_Mesh.Key, out var s_Guid) && m_Sb.ConvertedPartitions.TryGetValue(s_Mesh.Key, out var s_Earlier))
                    s_Guid = s_Earlier.PartitionGuid;
                if (s_Guid == null)
                    continue;

                if (s_Mesh.All(Lightmapped))
                {
                    if (!m_Sb.UnlightmappedMeshes.Contains(s_Guid) && s_Mesh.Any(p_S => !p_S.Variation))
                        m_Sb.LightmappedMeshes.Add(s_Guid);
                }
                else if (m_Sb.UnlightmappedMeshes.Add(s_Guid) && m_Sb.LightmappedTemplates.Count > 0)
                {
                    m_Sb.LightmappedMeshes.Remove(s_Guid);
                    p_Log.WriteLine($"NO LIGHTMAP {s_Mesh.Key}: {s_Mesh.Count(p_S => !Lightmapped(p_S))}/{s_Mesh.Count()} subset(s) have no lightmapped solution for their layout");
                }
            }

            DrawPlain(p_Converted, s_Bindings, s_Choices, s_Carried, s_Undrawn, p_Log);
            var s_StandingIn = s_Choices.Picks.Where(p_P => !s_Translated.Contains(p_P.Key) && !s_Undrawn.Contains(p_P.Key)).ToDictionary(p_P => p_P.Key, p_P => p_P.Value);

            var s_Dropped = p_Converted.Sum(p_C => s_Bindings.Rebind(p_C.Partition, s_StandingIn).Count);
            p_Log.WriteLine($"Shaders: {s_StandingIn.Count} stood in for, {s_Translated.Count} translated, {s_Undrawn.Count} transparent ones not drawn, {s_Choices.Plainly} of them by the most used diffuse shader, {s_Choices.Owned} of the target's own for drawing more; " +
                $"{s_Skinned.Count} used by skinned meshes, {s_Composite.Count} by composite ones; {s_Dropped} parameter(s) the stand-ins do not take dropped.");
            // Nothing looks into the shader databases one by one until the next bundle is converted.
            s_GameIndex.Builder.Release();
            s_SourceIndex.Builder.Release();
            return s_StandingIn.Values.Select(p_S => s_Game.TryGetPartitionByGuid(p_S.Shader.Partition, out var s_Name, out _) ? s_Name : null)
                .OfType<string>().Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        /// <summary>
        /// Has what a material variation would not draw, but the mesh's own material does, drawn with that: a cable that
        /// snow lies on in the source is drawn without the snow rather than not at all.
        /// </summary>
        private void DrawPlain(List<(string Name, DatabasePartitionBase Partition)> p_Converted, IShaderBindings p_Bindings, ShaderChoices p_Choices,
            IReadOnlySet<InstanceRef> p_Carried, IReadOnlySet<InstanceRef> p_Undrawn, TextWriter p_Log)
        {
            var s_Skipped = p_Choices.Undrawn.Select(p_U => (p_U.Subset.Mesh, p_U.Subset.Lod, p_U.Subset.Index, p_U.Subset.Shader)).ToHashSet();
            bool Draws(ConvertedSubset p_Subset) => !p_Undrawn.Contains(p_Subset.Shader) && !s_Skipped.Contains((p_Subset.Mesh, p_Subset.Lod, p_Subset.Index, p_Subset.Shader))
                && (!p_Carried.Contains(p_Subset.Shader) || DrawsCarried(m_Sb.CarriedStates[Moved(Name(m_Mounter, p_Subset.Shader)).ToLowerInvariant()], p_Subset));

            var s_Drawn = p_Choices.Written.Where(p_S => !p_S.DepthOnly).ToLookup(p_S => (p_S.Mesh, (int)p_S.Subset.MaterialIndex));
            var s_Plain = new HashSet<(string Mesh, int Material, InstanceRef Shader)>();
            foreach (var s_Material in s_Drawn.Where(p_M => p_M.Any(p_S => !p_S.Variation) && p_M.Where(p_S => !p_S.Variation).All(Draws)))
                s_Plain.UnionWith(s_Material.Where(p_S => p_S.Variation).GroupBy(p_S => p_S.Shader).Where(p_V => !p_V.Any(Draws)).Select(p_V => (s_Material.Key.Mesh, s_Material.Key.Item2, p_V.Key)));
            if (s_Plain.Count == 0)
                return;

            var s_ByGuid = p_Converted.Concat(m_Sb.ConvertedPartitions.Select(p_P => (p_P.Key, p_P.Value))).DistinctBy(p_P => p_P.Item2.PartitionGuid).ToDictionary(p_P => p_P.Item2.PartitionGuid);
            foreach (var (_, s_Partition) in p_Converted)
            {
                p_Bindings.DrawPlain(s_Partition, (p_Mesh, p_Material, p_Variation) =>
                {
                    if (!s_ByGuid.TryGetValue(p_Mesh.Partition, out var s_Mesh) || !s_ByGuid.TryGetValue(p_Variation.Partition, out var s_Variation)
                        || p_Bindings.VariationShader(s_Variation.Item2, p_Variation) is not { } s_Shader || !s_Plain.Contains((s_Mesh.Item1, p_Material, s_Shader)))
                        return false;

                    p_Log.WriteLine($"PLAIN {s_Mesh.Item1} material {p_Material}: drawn as without {Name(m_Mounter, s_Shader)}, which would not draw it");
                    return true;
                });
            }
        }

        /// <summary>Writes what the shader selection chose and why subsets are left undrawn.</summary>
        private void LogChoices(ShaderChoices p_Choices, IReadOnlySet<InstanceRef> p_Carried, IEngineMounter p_Game, TextWriter p_Log)
        {
            foreach (var (s_Shader, s_StandIn, s_Reached, s_Count) in p_Choices.Volumes)
                p_Log.WriteLine($"VOLUME {Name(m_Mounter, s_Shader)}: {Name(p_Game, s_StandIn.Shader)} reaches {s_Reached}/{s_Count} subset(s)");
            foreach (var (s_Shader, s_Onto, s_Instead) in p_Choices.Translatable)
                p_Log.WriteLine($"TRANSLATABLE {Name(m_Mounter, s_Shader)}: onto {Name(p_Game, s_Onto.Shader)}, not onto {Name(p_Game, s_Instead.Shader)}");
            foreach (var (s_Shader, s_Pick, s_Drawn, s_Count) in p_Choices.FirstPicks.OrderBy(p_P => Name(m_Mounter, p_P.Shader), StringComparer.Ordinal))
                p_Log.WriteLine($"STANDIN {Name(m_Mounter, s_Shader)} -> {Name(p_Game, s_Pick.Shader)} (alike {s_Pick.Similarity:0.00}, " +
                    $"draws {s_Drawn}/{s_Count} subset(s) as they are)");

            foreach (var (s_Subset, s_Shader) in p_Choices.Unfitted)
                p_Log.WriteLine($"UNDRAWN {s_Subset.Mesh} LOD {s_Subset.Lod} subset {s_Subset.Index}: {Name(p_Game, s_Shader)} has no solution for " +
                    $"{s_Subset.Declaration:X8} with skinning {s_Subset.Skinning?.ToString() ?? "any"}, " +
                    (s_Subset.Repackable ? "nor for a layout to repack it to" : "and it is not repackable"));
            p_Log.WriteLine($"Shaders: of {p_Choices.All} converted mesh subset(s), their shader has a solution for {p_Choices.AsAlike} with the most alike stand-ins, {p_Choices.AsPicked} as picked, " +
                $"and {p_Choices.Drawn} with {p_Choices.Repacked} repacked to a layout it has one for.");

            foreach (var (s_Shader, s_Was, s_WasDrawn, s_Now, s_NowDrawn, s_Count) in p_Choices.Repicks)
                p_Log.WriteLine($"RESTANDIN {Name(m_Mounter, s_Shader)}: {Name(p_Game, s_Was)} draws {s_WasDrawn}/{s_Count} subset(s) as written, " +
                    $"{Name(p_Game, s_Now)} {s_NowDrawn}");

            // Another shader's material may have had the mesh repacked for it.
            foreach (var s_Subset in p_Choices.Written.Where(p_S => p_Carried.Contains(p_S.Shader)
                         && !DrawsCarried(m_Sb.CarriedStates[Moved(Name(m_Mounter, p_S.Shader)).ToLowerInvariant()], p_S)))
                p_Log.WriteLine($"UNDRAWN{(s_Subset.Variation ? " VARIATION" : "")} {s_Subset.Mesh} LOD {s_Subset.Lod} subset {s_Subset.Index}: " +
                    $"{Name(m_Mounter, s_Subset.Shader)}, carried over, has no solution for {s_Subset.Declaration:X8}");
            foreach (var (s_Subset, s_Shaders) in p_Choices.Refitted)
                p_Log.WriteLine($"REFITTED {s_Subset.Mesh} LOD {s_Subset.Lod} subset {s_Subset.Index}: to a layout the {s_Shaders} shader(s) it is drawn with share");
            foreach (var (s_Subset, s_Shader) in p_Choices.Undrawn)
                p_Log.WriteLine($"UNDRAWN{(s_Subset.Variation ? " VARIATION" : "")} {s_Subset.Mesh} LOD {s_Subset.Lod} subset {s_Subset.Index}: {Name(p_Game, s_Shader)} has no solution for " +
                    $"{s_Subset.Declaration:X8} with skinning {s_Subset.Skinning?.ToString() ?? "any"}");

            p_Log.WriteLine($"Shaders: {p_Choices.Repicked} stand-in(s) picked again for the subsets as written.");
            p_Log.WriteLine($"Shaders: {p_Choices.VariationDrawn} of {p_Choices.VariationAll} subset(s) as material variations draw them have a solution.");
        }

        /// <summary>Whether one of a carried shader's states draws the subset; an instanced one's declaration has the instances' stream beside the subset's.</summary>
        private static bool DrawsCarried(IReadOnlySet<CarriedState> p_States, ConvertedSubset p_Subset) => p_Subset.Instancing is { } s_Instancing
            ? p_States.Any(p_S => p_S.Instancing == s_Instancing)
            : p_States.Any(p_S => p_S.Declaration == p_Subset.Declaration && (p_Subset.Skinning == null || p_S.Skinning == p_Subset.Skinning));

        /// <summary>
        /// Carries over whole the source's shaders that do not write the g-buffer: glass, ice, blowing snow, decals, flares. Such a
        /// shader writes what is on the screen itself, so its own vertex and pixel shaders draw its meshes, in the
        /// layout they have, with the values both engines give them. So does one that only draws what the terrain
        /// scatters: both engines draw that alike too, and no other shader has solutions for it. Those carried over.
        /// </summary>
        /// <param name="p_Shaders">The shaders of meshes.</param>
        /// <param name="p_Meshless">Those of what has no mesh, carried over whatever they write.</param>
        private HashSet<InstanceRef> CarryShaders(IEnumerable<InstanceRef> p_Shaders, IReadOnlySet<InstanceRef> p_Meshless, IReadOnlyList<ConvertedSubset> p_Subsets, IMeshSetCodec p_To, IEngineMounter p_Game, TextWriter p_Log)
        {
            const string c_RenderPath = "ShaderRenderPath_Dx11";
            // One takes hundreds of megabytes while it is read.
            const int c_DatabasesAtOnce = 4;
            var s_Carried = new HashSet<InstanceRef>();
            if (!EngineInterfaceRegistry.IsSupported<IShaderDatabaseConverter>(m_Mounter.GetEngineType()))
                return s_Carried;

            var s_Index = ShaderDatabaseIndex.Get(m_Mounter);
            var s_Converter = EngineInterfaceRegistry.Create<IShaderDatabaseConverter>(m_Mounter.GetEngineType());
            var s_SourceLevel = m_Move is var (s_MoveFrom, _) ? s_MoveFrom.ToLowerInvariant() : null;
            // The source level's own databases first: they hold the shaders as this level draws them.
            var s_Databases = s_Index.Databases.OrderBy(p_D => s_SourceLevel != null && p_D.Name.StartsWith(s_SourceLevel, StringComparison.Ordinal) ? 0 : 1).ToList();
            var s_Wanted = p_Shaders.Concat(p_Meshless).Where(p_S => !p_Game.TryGetPartitionByGuid(p_S.Partition, out _, out _))
                .Select(p_S => (Shader: p_S, SourceName: Name(m_Mounter, p_S))).Select(p_S => (p_S.Shader, p_S.SourceName, Name: Moved(p_S.SourceName).ToLowerInvariant())).ToList();
            bool IsScattered(ConvertedSubset p_Subset) => m_Sb.ScatteredMeshes.ContainsKey(p_Subset.Mesh.ToLowerInvariant());
            var s_Scattering = new HashSet<InstanceRef>();
            foreach (var s_Used in p_Subsets.GroupBy(p_S => p_S.Shader).Where(p_G => p_G.Any(IsScattered)))
            {
                if (s_Used.All(IsScattered))
                    s_Scattering.Add(s_Used.Key);
                else
                    p_Log.WriteLine($"NOT SCATTERED {Name(m_Mounter, s_Used.Key)}: it also draws {s_Used.First(p_S => !IsScattered(p_S)).Mesh}, which the terrain does not scatter");
            }

            var s_Groups = s_Wanted.Where(p_S => !m_Sb.CarriedStates.ContainsKey(p_S.Name))
                .GroupBy(p_S => s_Databases.FindIndex(p_D => p_D.Keys.Contains(s_Index.Builder.GetShaderKey(p_S.SourceName)))).Where(p_G => p_G.Key >= 0).ToList()
                .AsParallel().AsOrdered().WithDegreeOfParallelism(c_DatabasesAtOnce)
                .Select(p_G => (Database: s_Databases[p_G.Key], Shaders: p_G.Where(p_S =>
                {
                    var s_Pixels = s_Index.Builder.GetPixelShaders(s_Databases[p_G.Key].Data, s_Index.Builder.GetShaderKey(p_S.SourceName)).Where(p_P => p_P.RenderPath == c_RenderPath).ToList();
                    return s_Pixels.Count > 0 && (s_Scattering.Contains(p_S.Shader) || p_Meshless.Contains(p_S.Shader) || !s_Pixels.Any(s_Converter.WritesGBuffer));
                }).ToList())).Where(p_G => p_G.Shaders.Count > 0).ToList();
            if (s_Groups.Count > 0)
                m_Sb.Reflection ??= new(FindReflection(p_Log));

            var s_Results = s_Groups.AsParallel().AsOrdered().WithDegreeOfParallelism(c_DatabasesAtOnce).Select(p_G =>
            {
                var s_Log = new StringWriter();
                var s_Result = EngineInterfaceRegistry.Create<IShaderDatabaseConverter>(m_Mounter.GetEngineType()).ConvertWhole(p_G.Database.Data,
                    p_G.Shaders.Select(p_S => new CarriedShader(p_S.Name, s_Index.Builder.GetShaderKey(p_S.SourceName), s_Scattering.Contains(p_S.Shader))).ToList(),
                    m_Sb.Reflection!.Value?.Reflection, m_Sb.EngineType, Moved, s_Log);
                return (p_G.Database, p_G.Shaders, s_Result, s_Log);
            });
            foreach (var (s_Database, s_Shaders, s_Result, s_Log) in s_Results)
            {
                p_Log.Write(s_Log);
                var s_Drawing = new List<(string SourceName, string Name)>();
                foreach (var s_Shader in s_Shaders)
                {
                    if (!s_Result.States.TryGetValue(s_Shader.Name, out var s_States))
                    {
                        p_Log.WriteLine($"NOT CARRIED {s_Shader.SourceName}: none of its solutions is drawn in the target");
                        continue;
                    }

                    m_Sb.CarriedStates[s_Shader.Name] = s_States;
                    if (s_Scattering.Contains(s_Shader.Shader))
                        m_Sb.ScatteringShaders.Add(s_Shader.Name);
                    s_Drawing.Add((s_Shader.SourceName, s_Shader.Name));
                    p_Log.WriteLine($"CARRIED {s_Shader.SourceName}: its own shaders, in {s_States.Count} state(s)");
                }

                foreach (var (s_Hash, s_Declaration) in s_Result.Declarations)
                    m_Sb.CarriedDeclarations.TryAdd(s_Hash, s_Declaration);
                if (s_Drawing.Count > 0)
                    m_Sb.CarriedShaders.Add(new(s_Database.Name, m_Mounter, m_Move, s_Drawing, s_Result.Database));
            }

            var s_Drawn = p_Subsets.Where(p_S => !IsScattered(p_S)).Select(p_S => p_S.Shader).ToHashSet();
            s_Carried.UnionWith(DrawnCarried(s_Wanted.Select(p_S => (p_S.Shader, p_S.Name)), m_Sb.CarriedStates.Keys, m_Sb.ScatteringShaders, s_Drawn));

            // A subset in a layout its shader has no solution for is repacked to the closest it has one for.
            var s_Names = s_Wanted.ToDictionary(p_S => p_S.Shader, p_S => p_S.Name);
            foreach (var s_Subset in p_Subsets.Where(p_S => !p_S.Variation && p_S.Repackable && (p_S.Instancing == null || s_Scattering.Contains(p_S.Shader)) && s_Carried.Contains(p_S.Shader)))
            {
                var s_States = m_Sb.CarriedStates[s_Names[s_Subset.Shader]];
                var s_Instanced = s_Subset.Instancing != null;
                if (!s_Instanced && DrawsCarried(s_States, s_Subset) || VertexLayout.OneStream(s_Subset.Subset) is not { } s_Own)
                    continue;

                var s_Layouts = s_States.Where(p_S => s_Instanced ? p_S.Instancing == s_Subset.Instancing : s_Subset.Skinning == null || p_S.Skinning == s_Subset.Skinning).Select(p_S => p_S.Declaration).Distinct().Order()
                    .Select(p_D => p_To.ReadDeclaration(m_Sb.CarriedDeclarations[p_D]) is var (s_Elements, s_Streams)
                        ? s_Instanced ? VertexLayout.PerVertexOfInstanced(s_Elements, s_Streams) : VertexLayout.OneStream(s_Elements, s_Streams) : null)
                    .OfType<VertexLayout>().ToList();
                if (s_Instanced && s_Layouts.Contains(s_Own))
                    continue;
                if (VertexLayoutChoice.Closest(s_Own, s_Layouts) is not { } s_Layout)
                    continue;

                if (!m_Layouts.TryGetValue(s_Subset.Mesh, out var s_Mesh))
                    m_Layouts[s_Subset.Mesh] = s_Mesh = new Dictionary<(int, int), VertexLayout>();
                s_Mesh[(s_Subset.Lod, s_Subset.Index)] = s_Layout;
                p_Log.WriteLine($"REPACKED {s_Subset.Mesh} LOD {s_Subset.Lod} subset {s_Subset.Index} for {s_Names[s_Subset.Shader]}: " +
                    $"{string.Join(" ", s_Own.Elements.Select(p_E => p_E.Usage))} to {string.Join(" ", s_Layout.Elements.Select(p_E => p_E.Usage))}");
            }

            // The terrain scatters a mesh only where each of its subsets has solutions, as written, for every method it is drawn with.
            foreach (var s_Mesh in p_Subsets.Where(p_S => !p_S.Variation && IsScattered(p_S)).GroupBy(p_S => p_S.Mesh))
            {
                bool Draws(ConvertedSubset p_Subset, int p_Method) => s_Scattering.Contains(p_Subset.Shader) && s_Carried.Contains(p_Subset.Shader) &&
                    (m_Layouts.GetValueOrDefault(p_Subset.Mesh)?.GetValueOrDefault((p_Subset.Lod, p_Subset.Index)) ?? VertexLayout.OneStream(p_Subset.Subset)) is { } s_Written &&
                    m_Sb.CarriedStates[s_Names[p_Subset.Shader]].Any(p_S => p_S.Instancing == p_Method &&
                        p_To.ReadDeclaration(m_Sb.CarriedDeclarations[p_S.Declaration]) is var (s_Elements, s_Streams) &&
                        s_Written.Equals(VertexLayout.PerVertexOfInstanced(s_Elements, s_Streams)));

                var s_Undrawn = m_Sb.ScatteredMeshes[s_Mesh.Key.ToLowerInvariant()].Where(p_M => !s_Mesh.All(p_S => Draws(p_S, p_M))).Order().ToList();
                if (s_Undrawn.Count == 0)
                    m_Sb.DrawnScatteredMeshes.Add(Moved(s_Mesh.Key).ToLowerInvariant());
                else
                    p_Log.WriteLine($"NOT SCATTERED {s_Mesh.Key}: no solutions for instancing method(s) {string.Join(", ", s_Undrawn)}");
            }

            return s_Carried;
        }

        /// <summary>
        /// The shaders of a bundle that are drawn as carried over. One carried over for what the terrain scatters has no
        /// solutions for other meshes: a bundle that has such, as one after it can, is given a translation of it as well.
        /// </summary>
        /// <param name="p_Carried">The names of those carried over, by any bundle.</param>
        /// <param name="p_Scattering">The names of those of them that are only for what the terrain scatters.</param>
        /// <param name="p_Drawn">The shaders of the bundle's meshes that the terrain does not scatter.</param>
        internal static IEnumerable<InstanceRef> DrawnCarried(IEnumerable<(InstanceRef Shader, string Name)> p_Shaders, IReadOnlyCollection<string> p_Carried,
            IReadOnlySet<string> p_Scattering, IReadOnlySet<InstanceRef> p_Drawn) =>
            p_Shaders.Where(p_S => p_Carried.Contains(p_S.Name) && !(p_Scattering.Contains(p_S.Name) && p_Drawn.Contains(p_S.Shader))).Select(p_S => p_S.Shader);

        /// <summary>
        /// The reflection the source level's skies give its shaders: the cube most of them name, with that sky's
        /// scale and ambient. Null where the level has none.
        /// </summary>
        private (SceneReflection Reflection, string SourceTexture)? FindReflection(TextWriter p_Log)
        {
            if (m_Move is not var (s_Level, _) || !EngineInterfaceRegistry.IsSupported<ITextureCodec>(m_Mounter.GetEngineType()))
                return null;

            var s_Skies = m_Mounter.GetPartitions().Where(p_P => p_P.Key.StartsWith(s_Level, StringComparison.OrdinalIgnoreCase)).OrderBy(p_P => p_P.Key, StringComparer.Ordinal).ToList()
                .AsParallel().AsOrdered().SelectMany(p_P => PartitionCache.Parse(m_Reader, p_P.Key, p_P.Value.FirstVariant).Instances.Where(p_I => p_I.GetType().Name == "SkyComponentData"));
            var s_Found = new List<(string Texture, float Scale, float Ambient)>();
            foreach (var s_Instance in s_Skies)
            {
                var s_Type = s_Instance.GetType();
                if (s_Type.GetProperty("CustomEnvmapTexture")?.GetValue(s_Instance) is CtrRefBase s_Texture &&
                    m_Mounter.TryGetPartitionByGuid(s_Texture.PartitionGuid, out var s_TextureName, out _) &&
                    s_Type.GetProperty("CustomEnvmapScale")?.GetValue(s_Instance) is float s_Scale &&
                    s_Type.GetProperty("CustomEnvmapAmbient")?.GetValue(s_Instance) is float s_Ambient)
                    s_Found.Add((s_TextureName, s_Scale, s_Ambient));
            }

            if (s_Found.GroupBy(p_F => p_F).OrderByDescending(p_G => p_G.Count()).FirstOrDefault()?.Key is not { } s_Reflection ||
                !m_Mounter.TryGetResource(s_Reflection.Texture.ToLowerInvariant(), out var s_Resource))
            {
                p_Log.WriteLine("REFLECTION none: no sky of the level names one");
                return null;
            }

            var s_Image = EngineInterfaceRegistry.Create<ITextureCodec>(m_Mounter.GetEngineType())
                .Decode(s_Reflection.Texture, s_Resource.FirstVariant.ReadAll(), []);
            p_Log.WriteLine($"REFLECTION {s_Reflection.Texture}: {s_Image.Kind}, {s_Image.MipCount} mip(s), scale {s_Reflection.Scale}, ambient {s_Reflection.Ambient}, named by {s_Found.Count} sky(s)");
            return (new SceneReflection(Moved(s_Reflection.Texture).ToLowerInvariant(), s_Image.MipCount, s_Reflection.Scale, s_Reflection.Ambient), s_Reflection.Texture);
        }

        /// <summary>
        /// Translates each stood-in source shader's g-buffer pixel shader onto every g-buffer solution of its
        /// stand-in (the render path the translator speaks, DX11) and records those with any solution translated
        /// for add_translated_shaders. A solution whose translation would lose its lightmap keeps the stand-in's.
        /// The source shaders translated, and those that draw transparent but whose stand-in is opaque: a sheet of
        /// blowing snow would be a solid wall.
        /// </summary>
        private (HashSet<InstanceRef> Translated, HashSet<InstanceRef> Undrawn) TranslateShaders(IReadOnlyDictionary<InstanceRef, ShaderStandIn> p_Picks, IReadOnlyDictionary<InstanceRef, InstanceRef> p_Alike,
            IEngineMounter p_Game, GBufferShaders? p_GBuffers, TextWriter p_Log)
        {
            var s_Translated = new HashSet<InstanceRef>();
            var s_Undrawn = new HashSet<InstanceRef>();
            if (p_GBuffers == null)
            {
                p_Log.WriteLine("Shaders are not translated: their solutions are not read for these engines.");
                return (s_Translated, s_Undrawn);
            }

            var s_Jobs = new List<ShaderTranslation.Job>();
            var s_Plans = new List<(InstanceRef Shader, string Database, string Name, uint Key, int SourceSolution, uint TemplateKey, List<(int Solution, int Job)> Targets, ShaderSolutionPixel Source)>();
            foreach (var (s_Shader, s_StandIn) in p_Picks)
            {
                // A stand-in for the target's own shader draws more of its subsets; there is nothing to translate.
                if (p_Alike.TryGetValue(s_Shader, out var s_Alike) && s_Alike == s_Shader)
                    continue;

                var s_Name = Name(m_Mounter, s_Shader);
                var s_Key = p_GBuffers.SourceKey(s_Name);
                var s_TemplateKey = p_GBuffers.TargetKey(Name(p_Game, s_StandIn.Shader));

                // A translated shader keeps its name, so the database holds one entry for it, drawn with one
                // stand-in's solutions: an earlier bundle's translation serves this one when it is onto the
                // stand-in this bundle's meshes were fitted to. Onto another, those meshes may have a layout it
                // has no solution for, and are not drawn; they keep their stand-in.
                var s_Moved = Moved(s_Name).ToLowerInvariant();
                // Translated onto this stand-in by an earlier bundle: that entry draws this bundle's meshes too. Onto
                // another, this bundle's meshes are fitted to theirs, and its translation adds that stand-in's
                // solutions to the shader's entry (add_translated_shaders merges them by state).
                if (m_Sb.TranslatedShaders.Any(p_T => p_T.Shader.Name == s_Moved && p_T.Shader.TemplateKey == s_TemplateKey))
                {
                    s_Translated.Add(s_Shader);
                    continue;
                }
                if (p_GBuffers.Source(s_Key) is not var (s_Database, s_Sources) ||
                    p_GBuffers.Target(s_TemplateKey) is not var (_, s_Templates) || s_Templates.Count == 0)
                    continue;
                if (s_Sources.Count == 0)
                {
                    p_Log.WriteLine($"NOT DRAWN {s_Name}: it is transparent, its stand-in {Name(p_Game, s_StandIn.Shader)} is not");
                    s_Undrawn.Add(s_Shader);
                    continue;
                }

                var s_Source = p_GBuffers.Pick(s_Key, s_TemplateKey);
                if (s_Source != s_Sources[0])
                    p_Log.WriteLine($"SOLUTION {s_Name}: translated from its solution {s_Source.Index}, as the first has a lightmap or does not translate");

                var s_Targets = new List<(int, int)>();
                foreach (var s_Template in s_Templates)
                {
                    s_Targets.Add((s_Template.Index, s_Jobs.Count));
                    s_Jobs.Add(new ShaderTranslation.Job(s_Source, s_Template));
                }

                s_Plans.Add((s_Shader, s_Database, s_Name, s_Key, s_Source.Index, s_TemplateKey, s_Targets, s_Source));
            }

            var s_Lightmapped = m_Sb.Lightmaps == null && !m_Sb.LiveRadiosity ? null : p_GBuffers.Lightmapped(s_Plans.Select(p_P => p_P.TemplateKey).ToHashSet());
            m_Sb.LightmappedTemplates.UnionWith(s_Lightmapped?.Keys ?? []);
            var s_LightmapJobs = s_Plans.ToDictionary(p_P => p_P.Shader, p_P => (s_Lightmapped?.GetValueOrDefault(p_P.TemplateKey) ?? []).Select(p_T =>
            {
                s_Jobs.Add(new ShaderTranslation.Job(p_P.Source, p_T));
                return s_Jobs.Count - 1;
            }).ToList());

            var s_Results = ShaderTranslation.Run(p_GBuffers.Converter, s_Jobs, p_Log);
            foreach (var s_Plan in s_Plans)
            {
                var s_Pixels = new Dictionary<int, TranslatedPixelShader>();
                foreach (var (s_Solution, s_Job) in s_Plan.Targets)
                {
                    if (s_Results[s_Job] is { } s_Result)
                        s_Pixels[s_Solution] = s_Result;
                }

                p_Log.WriteLine(s_Pixels.Count == 0
                    ? $"STANDIN KEPT {s_Plan.Name}: none of its stand-in's {s_Plan.Targets.Count} g-buffer solution(s) translated"
                    : $"TRANSLATED {s_Plan.Name}: {s_Pixels.Count} of its stand-in's {s_Plan.Targets.Count} g-buffer solution(s)" +
                      (s_Pixels.Values.First().Passed is { Count: > 0 } s_Passed
                          ? $", passing it {string.Join(" ", s_Passed.SelectMany(p_P => p_P.Values).OfType<VertexValue>().Select(p_V => p_V.Usage).Distinct())}" : ""));
                if (s_Pixels.Count == 0)
                    continue;

                s_Translated.Add(s_Plan.Shader);
                m_Sb.TranslatedShaders.Add((s_Plan.Database, m_Mounter, s_Plan.Name, m_Move,
                    new TranslatedShader(Moved(s_Plan.Name).ToLowerInvariant(), s_Plan.Key, s_Plan.SourceSolution, s_Plan.TemplateKey, GBufferShaders.RenderPath, s_Pixels,
                        s_Lightmapped == null ? null : s_LightmapJobs[s_Plan.Shader].Where(p_J => s_Results[p_J] != null)
                            .Select(p_J => (s_Jobs[p_J].Target.Bytecode, s_Results[p_J]!)).ToList())));
            }

            return (s_Translated, s_Undrawn);
        }

        /// <summary>The name of the partition of an instance, or its GUID where the game has none.</summary>
        private static string Name(IEngineMounter p_Game, InstanceRef p_Ref) =>
            p_Game.TryGetPartitionByGuid(p_Ref.Partition, out var s_Name, out _) ? s_Name : p_Ref.Partition.ToString();

        private const int c_InstancingEdgeModel = 2, c_InstancingWorldTransform = 4;

        /// <summary>
        /// The subsets of the converted mesh assets' MeshSets whose material has a shader, each MeshSet fitted to the
        /// target once and kept for writing.
        /// </summary>
        private IEnumerable<ConvertedSubset> ConvertedSubsets(List<(string Name, DatabasePartitionBase Partition)> p_Converted, IShaderBindings p_Bindings, IMeshSetCodec p_To,
            TextWriter p_Log)
        {
            // A mesh variation draws a material's subsets with its material variation's shader: they are its subsets too.
            var s_ByGuid = new Dictionary<GUID, DatabasePartitionBase>();
            foreach (var (_, s_Partition) in p_Converted)
                s_ByGuid.TryAdd(s_Partition.PartitionGuid, s_Partition);
            foreach (var s_Partition in m_Sb.ConvertedPartitions.Values)
                s_ByGuid.TryAdd(s_Partition.PartitionGuid, s_Partition);
            var s_Variations = new Dictionary<GUID, List<(InstanceRef Material, InstanceRef Shader)>>();
            foreach (var (_, s_Partition) in p_Converted)
            foreach (var (s_Mesh, s_Material, s_Variation) in p_Bindings.MaterialVariations(s_Partition))
            {
                if (!s_ByGuid.TryGetValue(s_Variation.Partition, out var s_VariationPartition) ||
                    p_Bindings.VariationShader(s_VariationPartition, s_Variation) is not { } s_VariationShader)
                    continue;

                if (!s_Variations.TryGetValue(s_Mesh.Partition, out var s_List))
                    s_Variations[s_Mesh.Partition] = s_List = new List<(InstanceRef, InstanceRef)>();
                if (!s_List.Contains((s_Material, s_VariationShader)))
                    s_List.Add((s_Material, s_VariationShader));
            }

            var s_Scattered = m_Sb.ScatteredMeshes;
            var s_Surfaces = EngineInterfaceRegistry.Create<ISurfaceCodec>(m_Sb.EngineType);
            var s_EdgeModels = p_Converted.SelectMany(p_C => p_Bindings.EdgeModelMeshes(p_C.Partition)).Select(p_M => p_M.Partition).ToHashSet();
            foreach (var (s_Name, s_Partition) in p_Converted)
            {
                var s_Shaders = p_Bindings.MeshShaders(s_Partition);
                var s_MeshMaterials = p_Bindings.MeshMaterials(s_Partition);
                var s_Varied = s_Variations.GetValueOrDefault(s_Partition.PartitionGuid);
                if (s_Shaders.Count == 0 || !m_Mounter.TryGetResource(s_Name, out var s_Resource)
                    || s_Resource.FirstVariant.GetResourceType() != ResourceType.MeshSet)
                    continue;

                MeshSetModel s_Model;
                try
                {
                    s_Model = m_Converters.FitMesh(s_Name, s_Resource.FirstVariant, p_Log);
                }
                catch (Exception s_Ex) when (s_Ex is InvalidDataException or NotSupportedException)
                {
                    continue;
                }

                for (var l = 0; l < s_Model.Lods.Count; ++l)
                {
                    var s_Lod = s_Model.Lods[l];
                    for (var i = 0; i < s_Lod.Subsets.Count; ++i)
                    {
                        var s_Subset = s_Lod.Subsets[i];
                        var s_Skinning = s_Surfaces.SkinningMethod(s_Model, s_Subset);
                        var s_Repackable = s_Lod.Subsets.All(p_S => VertexLayout.OneStream(p_S) != null);
                        int? s_Instancing = s_Scattered.TryGetValue(s_Name.ToLowerInvariant(), out var s_Methods) ? s_Methods.Min() : s_EdgeModels.Contains(s_Partition.PartitionGuid) ? c_InstancingEdgeModel
                            : m_Sb.ThrownMeshes.Contains(s_Name) ? c_InstancingWorldTransform : null;
                        if (s_Subset.MaterialIndex < s_Shaders.Count && s_Shaders[(int)s_Subset.MaterialIndex] is { } s_Shader)
                            yield return new ConvertedSubset(s_Name, l, i, s_Shader, s_Subset, p_To.DeclarationHash(s_Subset), s_Repackable, s_Skinning,
                                Instancing: s_Instancing, DepthOnly: MeshGeometry.IsDepthOnly(s_Lod, i));

                        if (s_Varied == null || s_Subset.MaterialIndex >= s_MeshMaterials.Count)
                            continue;

                        foreach (var (s_Material, s_VariationShader) in s_Varied)
                        {
                            if (s_Material.Equals(s_MeshMaterials[(int)s_Subset.MaterialIndex]))
                                // Its layout is the one its own material's shader draws it with.
                                yield return new ConvertedSubset(s_Name, l, i, s_VariationShader, s_Subset, p_To.DeclarationHash(s_Subset), false, s_Skinning, true, s_Instancing, MeshGeometry.IsDepthOnly(s_Lod, i));
                        }
                    }
                }
            }

            // A mesh the shared bundle wrote is not written again: its variations here draw its subsets as written there.
            foreach (var (s_Name, s_Partition) in m_Sb.ConvertedPartitions)
            {
                if (!s_Variations.TryGetValue(s_Partition.PartitionGuid, out var s_Varied) || !m_Sb.ConvertedMeshSubsets.TryGetValue(s_Name, out var s_Written))
                    continue;

                var s_MeshMaterials = p_Bindings.MeshMaterials(s_Partition);
                foreach (var s_Subset in s_Written)
                foreach (var (s_Material, s_VariationShader) in s_Varied)
                {
                    if (s_Subset.Subset.MaterialIndex < s_MeshMaterials.Count && s_Material.Equals(s_MeshMaterials[(int)s_Subset.Subset.MaterialIndex]))
                        yield return s_Subset with { Shader = s_VariationShader, Repackable = false, Variation = true };
                }
            }
        }

        /// <summary>
        /// The GUID of a source partition the target game has itself, under the same name and GUID,
        /// so references to it hold in the target; none where the target has no such partition.
        /// </summary>
        private GUID? TargetOwn(string p_Name)
        {
            if (m_Target is not { } s_Game || !s_Game.TryGetPartition(p_Name, out var s_Target) || !m_Mounter.TryGetPartition(p_Name, out var s_Source))
                return null;

            var s_SourceGuid = m_Reader.FromPartitionObject(p_Name, s_Source.FirstVariant).PartitionGuid;
            var s_TargetGuid = m_Sb.Partitions.Reader.FromPartitionObject(p_Name, s_Target.FirstVariant).PartitionGuid;
            return s_SourceGuid == s_TargetGuid ? s_SourceGuid : null;
        }

        /// <summary>
        /// The name the target game has a source partition under, where that is another: what is found by its name, as a
        /// shader's solutions are, would not be found under the source's.
        /// </summary>
        private string? RenamedInTarget(string p_Name, GUID p_Guid) =>
            m_Target is { } s_Game && s_Game.TryGetPartitionByGuid(p_Guid, out var s_Known, out _) && !string.Equals(s_Known, p_Name, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(s_Known, Moved(p_Name), StringComparison.OrdinalIgnoreCase) ? s_Known.ToLowerInvariant() : null;

        /// <summary>Adds partitions of the target game, with their closure, that the converted content refers to.</summary>
        private void AddTargetPartitions(IReadOnlyList<string> p_Names, TextWriter p_Log)
        {
            if (p_Names.Count == 0 || m_Sb.Target is not var (s_Id, _)
                || PartitionClosure.Create(m_Context, s_Id, [], TextWriter.Null) is not { } s_Closure)
                return;

            s_Closure.AddAll(p_Names, p_Log);
        }

        /// <summary>Whether the bundle is the superbundle's shared conversion bundle, whose converted content the later ones reference.</summary>
        private bool SharesConversions => string.Equals(m_Sb.SharedConversionBundle, m_Context.BundleName, StringComparison.OrdinalIgnoreCase);

        /// <summary>The string with a leading name to move put under its new name. A name without a slash at its end is a whole one: what only begins like it stays.</summary>
        private string Moved(string p_String) => Moved(p_String, MoreMoves.Prepend(m_Move ?? ("", "")));

        internal static string Moved(string p_String, IEnumerable<(string From, string To)> p_Moves) =>
            p_Moves.Where(p_M => p_M.From.Length > 0 && p_String.StartsWith(p_M.From, StringComparison.OrdinalIgnoreCase)
                    && (p_M.From[^1] == '/' || p_String.Length == p_M.From.Length || p_String[p_M.From.Length] == '/'))
                .OrderByDescending(p_M => p_M.From.Length).FirstOrDefault() is { From: not null } s_Move ? s_Move.To + p_String[s_Move.From.Length..] : p_String;
    }
}
