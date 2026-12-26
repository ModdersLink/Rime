using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Mesh.Sets;
using RimeLib.Serialization;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Whether a level's bundles have what the game takes from them without a look at whether it is there: what is
    /// networked in the registries, the resource of every asset, and a material for every subset of every mesh.
    /// The level's own bundle is loaded with each of its sub-worlds', which do not see each other's content. Also whether
    /// each of them is loaded at all, and the level has a sky and a sun.
    /// </summary>
    internal sealed class LevelCheck
    {
        /// <summary>A bundle of the level: its partitions, and its resources by name in lower case with their data and meta.</summary>
        public sealed record Bundle(string Name, IReadOnlyList<DatabasePartitionBase> Partitions, IReadOnlyDictionary<string, Func<(byte[] Data, byte[]? Meta)>> Resources)
        {
            /// <summary>The names of those resources that are textures.</summary>
            public IReadOnlySet<string> Textures { get; init; } = new HashSet<string>();
        }

        /// <summary>
        /// The assets whose data is a resource of their name, by the type they derive from. An effect does without a
        /// texture, but an object's physics and its mesh are taken from the resource as they are.
        /// </summary>
        private static readonly string[] s_ResourceAssets = ["MeshAsset", "HavokAsset"];

        private readonly IEngineMounter m_Game;
        private readonly IPartitionConverter m_Reader;
        private readonly IRegistryRules m_Registry;
        private readonly IMeshVariationRules m_Variations;
        private readonly IMeshSetCodec m_Meshes;
        private readonly Dictionary<GUID, DatabasePartitionBase?> m_GamePartitions = new();
        private readonly Dictionary<string, int> m_Highest = new();

        public LevelCheck(IEngineMounter p_Game, IPartitionConverter p_Reader)
        {
            (m_Game, m_Reader) = (p_Game, p_Reader);
            m_Registry = EngineInterfaceRegistry.Create<IRegistryRules>(p_Game.GetEngineType());
            m_Variations = EngineInterfaceRegistry.Create<IMeshVariationRules>(p_Game.GetEngineType());
            m_Meshes = EngineInterfaceRegistry.Create<IMeshSetCodec>(p_Game.GetEngineType());
        }

        /// <summary>What is wrong with the bundles, a line for each fault.</summary>
        public IEnumerable<string> Faults(Bundle p_Level, IEnumerable<Bundle> p_SubWorlds) =>
            FaultsOf(p_Level, null).Concat(p_SubWorlds.SelectMany(p_B => FaultsOf(p_B, p_Level)));

        /// <summary>The bundles no sub-world loads, and the level without a look of its own: one with sky and sun that is there from the start.</summary>
        public static List<string> WorldFaults(Bundle p_Level, IReadOnlyList<Bundle> p_SubWorlds)
        {
            static string World(string p_Bundle) => p_Bundle[(p_Bundle.IndexOf('/') + 1)..];
            static IEnumerable<DataContainerBase> References(Bundle p_Bundle, string p_Type) => p_Bundle.Partitions.SelectMany(p_P => p_P.Instances).OfType<DataContainerBase>()
                .Where(p_I => p_I.GetType().Name == p_Type && Value(p_I, "Excluded") is not true);

            // Those the level leads to by references, and only by such as load them on their own.
            List<Bundle> Reached(bool p_AtStart)
            {
                var s_Reached = new List<Bundle> { p_Level };
                for (var i = 0; i < s_Reached.Count; ++i)
                {
                    var s_Within = References(s_Reached[i], "SubWorldReferenceObjectData").Where(p_R => Value(p_R, "IsWin32SubLevel") is true && (!p_AtStart || Value(p_R, "AutoLoad") is true))
                        .Select(p_R => Value(p_R, "BundleName") as string).ToHashSet(StringComparer.OrdinalIgnoreCase);
                    s_Reached.AddRange(p_SubWorlds.Where(p_B => s_Within.Contains(World(p_B.Name)) && !s_Reached.Contains(p_B)).ToList());
                }

                return s_Reached;
            }

            var s_Faults = p_SubWorlds.Except(Reached(false)).Select(p_B => $"{p_B.Name}: WORLD nothing loads it").ToList();
            var s_Loaded = Reached(true);
            var s_Partitions = s_Loaded.SelectMany(p_B => p_B.Partitions).DistinctBy(p_P => p_P.PartitionGuid).ToDictionary(p_P => p_P.PartitionGuid);
            DataContainerBase? Resolve(CtrRefBase? p_Ref) => p_Ref?.IsNull() == false ? s_Partitions.GetValueOrDefault(p_Ref.PartitionGuid)?.FindInstance(p_Ref.InstanceId) : null;

            // What logic fades in or switches on shows only then.
            var s_Driven = new[] { "Visibility", "Enabled" }.Select(p_F => unchecked((int)RimeLib.Frostbite.Utils.HashQuick(p_F))).ToHashSet();
            var s_ByLogic = s_Partitions.Values.SelectMany(p_P => p_P.Instances).SelectMany(p_I => Value(p_I, "PropertyConnections") is IEnumerable s_List ? s_List.Cast<object>() : [])
                .Where(p_C => Value(p_C, "TargetFieldId") is int s_Field && s_Driven.Contains(s_Field)).Select(p_C => NetworkedObjects.Key((CtrRefBase)Value(p_C, "Target")!)).ToHashSet();
            var s_Looks = s_Loaded.SelectMany(p_B => References(p_B, "VisualEnvironmentReferenceObjectData"))
                .Where(p_R => !s_ByLogic.Contains(NetworkedObjects.Key(new CtrRefBase(p_R.Partition!.PartitionGuid, p_R.InstanceId))))
                .Select(p_R => Resolve(Value(p_R, "Blueprint") as CtrRefBase)).Select(p_B => p_B == null ? null : Resolve(Value(p_B, "Object") as CtrRefBase)).OfType<DataContainerBase>()
                .Select(p_E => (Value(p_E, "Components") as IEnumerable)?.Cast<CtrRefBase>().Select(p_C => Resolve(p_C)?.GetType().Name).ToHashSet() ?? []);
            if (!s_Looks.Any(p_L => p_L.Contains("SkyComponentData") && p_L.Contains("OutdoorLightComponentData")))
                s_Faults.Add($"{p_Level.Name}: LOOK no visual environment with a sky and a sun is there from the start");
            return s_Faults;
        }

        private static object? Value(object p_Object, string p_Property) => p_Object.GetType().GetProperty(p_Property)?.GetValue(p_Object);

        private List<string> FaultsOf(Bundle p_Bundle, Bundle? p_Level)
        {
            var s_Loaded = new Dictionary<GUID, DatabasePartitionBase>();
            foreach (var s_Partition in p_Bundle.Partitions.Concat(p_Level?.Partitions ?? []))
                s_Loaded.TryAdd(s_Partition.PartitionGuid, s_Partition);

            DataContainerBase? Resolve(CtrRefBase p_Ref) => p_Ref.IsNull() ? null : (s_Loaded.GetValueOrDefault(p_Ref.PartitionGuid) ?? InGame(p_Ref.PartitionGuid))?.FindInstance(p_Ref.InstanceId);
            string Name(CtrRefBase p_Ref) => $"{Resolve(p_Ref)?.GetType().Name} {(s_Loaded.GetValueOrDefault(p_Ref.PartitionGuid) ?? InGame(p_Ref.PartitionGuid))?.Name ?? p_Ref.PartitionGuid.ToString()}/{p_Ref.InstanceId}";

            var s_Faults = new List<string>();
            var s_Placed = Placed(p_Bundle, Resolve, out var s_Drawn);
            CheckRegistries(p_Bundle, p_Level, s_Placed, Resolve, Name, s_Faults);
            CheckResources(p_Bundle, p_Level, s_Faults);
            CheckLods(p_Bundle, s_Loaded, s_Faults);
            CheckMeshes(p_Bundle, p_Level, s_Drawn, Resolve, s_Faults);
            return s_Faults.ConvertAll(p_F => $"{p_Bundle.Name}: {p_F}");
        }

        private DatabasePartitionBase? InGame(GUID p_Guid)
        {
            if (!m_GamePartitions.TryGetValue(p_Guid, out var s_Partition))
                m_GamePartitions[p_Guid] = s_Partition = m_Game.TryGetPartitionByGuid(p_Guid, out var s_Name, out var s_Mounted) ? m_Reader.FromPartitionObject(s_Name, s_Mounted.FirstVariant) : null;
            return s_Partition;
        }

        private static DataContainerBase? Container(DatabasePartitionBase p_Partition) =>
            p_Partition.Instances.FirstOrDefault(p_I => p_I?.GetType().Name == NetworkedObjects.ContainerType);

        /// <summary>The keys of what the bundle's worlds reach, and each mesh of it with the variations it is drawn with.</summary>
        private HashSet<string> Placed(Bundle p_Bundle, Func<CtrRefBase, DataContainerBase?> p_Resolve, out HashSet<(string Mesh, uint Variation)> p_Drawn)
        {
            var s_Seen = new HashSet<(string, uint)>();
            var s_Queue = new Queue<(CtrRefBase Ref, uint Variation)>();
            var s_Meshes = new HashSet<(string, uint)>();

            void Reach(CtrRefBase p_Ref, uint p_Variation)
            {
                if (!p_Ref.IsNull() && s_Seen.Add((NetworkedObjects.Key(p_Ref), p_Variation)))
                    s_Queue.Enqueue((p_Ref, p_Variation));
            }

            foreach (var s_World in p_Bundle.Partitions.Where(p_P => Container(p_P) != null))
                Reach(new CtrRefBase(s_World.PartitionGuid, s_World.PrimaryInstance.InstanceId), 0);

            while (s_Queue.TryDequeue(out var s_Next))
            {
                if (p_Resolve(s_Next.Ref) is not { } s_Instance || s_Instance.GetType().Name == NetworkedObjects.ContainerType || m_Registry.IsDescriptionOnly(s_Instance))
                    continue;
                if (m_Variations.IsMesh(s_Instance))
                {
                    s_Meshes.Add((NetworkedObjects.Key(s_Next.Ref), s_Next.Variation));
                    continue;
                }
                if (m_Variations.UsesMeshesUnvaried(s_Instance))
                    continue;

                var s_Placements = m_Variations.GetPlacements(s_Instance, p_Resolve).ToList();
                foreach (var (s_Target, s_Own) in s_Placements)
                    Reach(s_Target, s_Own == 0 ? s_Next.Variation : s_Own);
                if (s_Placements.Count > 0)
                    continue;
                foreach (var (_, s_Ref) in Commands.Game.AnalyzeRegistryCommand.References(s_Instance, "", 0))
                    Reach(s_Ref, s_Next.Variation);
            }

            p_Drawn = s_Meshes;
            return s_Seen.Select(p_S => p_S.Item1).ToHashSet();
        }

        private void CheckRegistries(Bundle p_Bundle, Bundle? p_Level, HashSet<string> p_Placed, Func<CtrRefBase, DataContainerBase?> p_Resolve, Func<CtrRefBase, string> p_Name, List<string> p_Faults)
        {
            var s_Listed = new HashSet<string>();
            foreach (var s_Container in p_Bundle.Partitions.Concat(p_Level?.Partitions ?? []).Select(Container).OfType<DataContainerBase>())
            {
                foreach (var (s_List, s_Entries) in NetworkedObjects.Lists(s_Container))
                {
                    for (var i = 0; i < s_Entries.Count; ++i)
                    {
                        if (s_Entries[i] is not CtrRefBase s_Entry || s_Entry.IsNull() || p_Resolve(s_Entry) == null)
                            p_Faults.Add($"REGISTRY {s_List}[{i}] of {s_Container.Partition?.Name} is nothing that is there");
                        else
                            s_Listed.Add($"{s_List} {NetworkedObjects.Key(s_Entry)}");
                    }
                }
            }

            foreach (var (s_List, s_Entry) in NetworkedObjects.Of(m_Registry, p_Bundle.Partitions, p_Level?.Partitions ?? [], p_Resolve, p_P => InGame(p_P.PartitionGuid) == null))
            {
                if (p_Placed.Contains(NetworkedObjects.Key(s_Entry)) && !SpawnsEffect(p_Resolve(s_Entry), p_Resolve) && s_Listed.Add($"{s_List} {NetworkedObjects.Key(s_Entry)}"))
                    p_Faults.Add($"NETWORK {p_Name(s_Entry)} is in no {s_List}: the server would send it without an id");
            }
        }

        /// <summary>Whether an object is the place of an effect, which each client plays by itself: the game's own breakable objects have thousands, and no registry lists one.</summary>
        private static bool SpawnsEffect(DataContainerBase? p_Object, Func<CtrRefBase, DataContainerBase?> p_Resolve) =>
            p_Object?.GetType().GetProperty("Blueprint")?.GetValue(p_Object) is CtrRefBase s_Blueprint && p_Resolve(s_Blueprint)?.GetType().Name == "EffectBlueprint";

        private void CheckResources(Bundle p_Bundle, Bundle? p_Level, List<string> p_Faults)
        {
            foreach (var s_Asset in p_Bundle.Partitions.SelectMany(p_P => p_P.Instances).OfType<DataContainerBase>())
            {
                if (!s_ResourceAssets.Any(p_T => Derives(s_Asset.GetType(), p_T)) || NameOf(s_Asset) is not { Length: > 0 } s_Name)
                    continue;

                if (!p_Bundle.Resources.ContainsKey(s_Name) && p_Level?.Resources.ContainsKey(s_Name) != true)
                    p_Faults.Add($"RESOURCE {s_Asset.GetType().Name} {s_Name}: neither this bundle nor the level's has its data{(m_Game.TryGetResource(s_Name, out var s_Found) ? $", the game does ({s_Found.FirstVariant.GetContainedBundle()})" : "")}");
            }
        }

        /// <summary>The game copies the LOD group of every mesh it loads: one that is null, or in no bundle loaded with the mesh, crashes it.</summary>
        private static void CheckLods(Bundle p_Bundle, IReadOnlyDictionary<GUID, DatabasePartitionBase> p_Loaded, List<string> p_Faults)
        {
            foreach (var s_Mesh in p_Bundle.Partitions.SelectMany(p_P => p_P.Instances).OfType<DataContainerBase>().Where(p_I => Derives(p_I.GetType(), "MeshAsset")))
            {
                if (Value(s_Mesh, "LodGroup") is CtrRefBase s_Group && (s_Group.IsNull() || p_Loaded.GetValueOrDefault(s_Group.PartitionGuid)?.FindInstance(s_Group.InstanceId) == null))
                    p_Faults.Add($"MESH {NameOf(s_Mesh)} without its LodGroup{(s_Group.IsNull() ? "" : $": no bundle loaded with it has {s_Group.PartitionGuid}")}");
            }
        }

        private static bool Derives(Type? p_Type, string p_Base) => p_Type != null && (p_Type.Name == p_Base || Derives(p_Type.BaseType, p_Base));

        /// <summary>
        /// Meshes against their variations: the game takes a subset's shader from the list of the variation it is drawn with,
        /// at the subset's material, however long the list is. It draws with the plain list where it has none for the
        /// variation, and a redirect stands for the plain list of the same database.
        /// </summary>
        private void CheckMeshes(Bundle p_Bundle, Bundle? p_Level, HashSet<(string Mesh, uint Variation)> p_Drawn, Func<CtrRefBase, DataContainerBase?> p_Resolve, List<string> p_Faults)
        {
            var s_Entries = new Dictionary<string, List<(uint Variation, int Materials, string Database)>>();
            foreach (var s_Database in p_Bundle.Partitions.Concat(p_Level?.Partitions ?? []))
            {
                var s_Plain = new HashSet<string>();
                void Add(CtrRefBase p_Mesh, uint p_Variation, int p_Materials)
                {
                    if (!s_Entries.TryGetValue(NetworkedObjects.Key(p_Mesh), out var s_Of))
                        s_Entries[NetworkedObjects.Key(p_Mesh)] = s_Of = [];
                    s_Of.Add((p_Variation, p_Materials, s_Database.Name));
                }

                foreach (var (s_Mesh, s_Variation, s_Entry) in m_Variations.ReadEntries(s_Database))
                {
                    Add(s_Mesh, s_Variation, m_Variations.GetMaterials(s_Entry).Count);
                    if (s_Variation == 0)
                        s_Plain.Add(NetworkedObjects.Key(s_Mesh));
                }
                foreach (var (s_Mesh, s_Variation) in m_Variations.ReadRedirects(s_Database))
                {
                    Add(s_Mesh, s_Variation, int.MaxValue);
                    if (!s_Plain.Contains(NetworkedObjects.Key(s_Mesh)))
                        p_Faults.Add($"VARIATION {NameOf(p_Resolve(s_Mesh))} has variation {s_Variation:x8} redirected in {s_Database.Name}, which has no plain entry for it");
                }
            }

            foreach (var s_Mesh in p_Bundle.Partitions.SelectMany(p_P => p_P.Instances).Where(p_I => p_I != null && p_I.Partition != null && m_Variations.IsMesh(p_I)))
            {
                var s_Name = NameOf(s_Mesh);
                if (Highest(s_Name, p_Bundle, p_Level) is not { } s_Highest)
                    continue;

                if (s_Mesh.GetType().GetProperty("Materials")?.GetValue(s_Mesh) is System.Collections.ICollection s_Materials && s_Materials.Count <= s_Highest)
                    p_Faults.Add($"MATERIAL {s_Name} has a subset of material {s_Highest}, but {s_Materials.Count} material(s)");
                foreach (var (s_Variation, s_Count, s_Database) in s_Entries.GetValueOrDefault(NetworkedObjects.Key(new CtrRefBase(s_Mesh.Partition!.PartitionGuid, s_Mesh.InstanceId))) ?? [])
                {
                    if (s_Count <= s_Highest)
                        p_Faults.Add($"MATERIAL {s_Name} has a subset of material {s_Highest}, but variation {s_Variation:x8} of {s_Database} has {s_Count}");
                }
            }

            foreach (var (s_Key, s_Variation) in p_Drawn.Order())
            {
                if (s_Entries.TryGetValue(s_Key, out var s_Of) && s_Of.Exists(p_E => p_E.Variation == s_Variation || p_E.Variation == 0))
                    continue;

                var s_Ref = new CtrRefBase(new GUID(s_Key[..s_Key.IndexOf('/')]), new DataContainerId.Guid(new GUID(s_Key[(s_Key.IndexOf('/') + 1)..])));
                p_Faults.Add($"VARIATION {NameOf(p_Resolve(s_Ref))} is drawn with variation {s_Variation:x8}, " + (s_Of == null ? "and has no entry" : $"and has {string.Join(" ", s_Of.Select(p_E => p_E.Variation.ToString("x8")).Distinct())}"));
            }
        }

        private static string NameOf(DataContainerBase? p_Asset) => (p_Asset?.GetType().GetProperty("Name")?.GetValue(p_Asset) as string ?? "").ToLowerInvariant();

        private int? Highest(string p_Name, Bundle p_Bundle, Bundle? p_Level)
        {
            if (!p_Bundle.Resources.TryGetValue(p_Name, out var s_Resource) && p_Level?.Resources.TryGetValue(p_Name, out s_Resource) != true)
                return null;
            if (m_Highest.TryGetValue(p_Name, out var s_Known))
                return s_Known;

            var (s_Data, s_Meta) = s_Resource!();
            if (s_Meta == null)
                return null;
            return m_Highest[p_Name] = m_Meshes.Decode(new MeshSetPayload(s_Data, s_Meta)).Lods.SelectMany(p_L => p_L.Subsets).Select(p_S => (int)p_S.MaterialIndex).DefaultIfEmpty(-1).Max();
        }
    }
}
