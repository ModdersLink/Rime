using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using fb;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>
/// A mode of flags and bases composed from the mode's own blueprint: the game's levels that place it show how it is wired to
/// the flags, bases and the rest, which they do alike; what is on the map and the vehicles' places come from the source.
/// </summary>
public partial class LevelComposer
{
    public ComposedMode? PlanGameMode(IEngineMounter p_Game, IReadOnlyList<ModeWorld> p_Worlds, IEngineMounter p_SourceGame, DatabasePartitionBase p_Source, string p_Mode, TextWriter p_Log) =>
        new Composition(p_Game, p_SourceGame, p_Log).Plan(p_Worlds, p_Source, p_Mode, null) is { } s_Plan
            ? new ComposedMode(s_Plan.Mode.Blueprint, s_Plan.Worlds[0].From, s_Plan.Content, s_Plan.VehicleWorlds)
            : null;

    public DatabasePartitionBase ComposeGameMode(string p_Name, IEngineMounter p_Game, string p_Blueprint, IReadOnlyList<ModeWorld> p_Worlds, IEngineMounter p_SourceGame, DatabasePartitionBase p_Source,
        string p_Mode, IReadOnlyList<DatabasePartitionBase> p_Parts, Func<string, float?> p_Lowest, TextWriter p_Log)
    {
        var s_Composition = new Composition(p_Game, p_SourceGame, p_Log);
        return s_Composition.Build(p_Name, s_Composition.Plan(p_Worlds, p_Source, p_Mode, p_Blueprint)
            ?? throw new InvalidDataException($"No level of the game shows how '{p_Blueprint}' is wired to as many flags and bases as '{p_Mode}' has."), p_Parts, p_Lowest);
    }

    /// <summary>What a setup is in its mode: its blueprint and which of the alike it is, a flag by its letter's texts, a base by its team.</summary>
    private readonly record struct Role(string Blueprint, string Which);

    /// <summary>A game's sub-world with what its layers hold.</summary>
    private sealed record World(ModeWorld From, SubWorldData Data, Dictionary<string, (GUID Partition, DataContainerBase Object)> Objects, Dictionary<string, (Role Role, ReferenceObjectData Object)> Setups, Dictionary<int, string> Values);

    /// <summary>A vehicle the game's levels spawn: its last name, its kind by the icon it has on the map and how often each team has it.</summary>
    internal sealed record Vehicle(string Partition, string Name, string Kind)
    {
        public Dictionary<TeamId, int> Teams { get; } = new();

        /// <summary>A spawn of it to copy, and whether a level places it rather than a prefab.</summary>
        public (CtrRefBase Ref, bool Placed) Spawn { get; set; }

        /// <summary>The worlds that have it.</summary>
        public HashSet<ModeWorld> Worlds { get; } = new(ReferenceEqualityComparer.Instance);
    }

    /// <summary>The vehicle to take a source's place: the same one by name, or the one of its kind the team has the most; null when it has none.</summary>
    internal static Vehicle? Choose(List<Vehicle> p_Ours, List<(string Name, string Kind)> p_Theirs, TeamId p_Team)
    {
        bool Same(Vehicle p_Vehicle) => p_Theirs.Exists(p_T => p_T.Name.Equals(p_Vehicle.Name, StringComparison.OrdinalIgnoreCase));
        // The games may count one among different kinds: a missile launcher is a tank in one of them.
        var s_Kind = p_Ours.Where(Same).GroupBy(p_V => p_V.Kind).OrderByDescending(p_G => p_G.Count()).ThenBy(p_G => p_G.Key, StringComparer.Ordinal).FirstOrDefault()?.Key ?? p_Theirs[0].Kind;
        int Uses(Vehicle p_Vehicle) => p_Team == TeamId.TeamNeutral ? p_Vehicle.Teams.Values.Sum() : p_Vehicle.Teams.GetValueOrDefault(p_Team);
        var s_OfKind = p_Ours.Where(p_V => p_V.Kind == s_Kind).ToList();
        return s_OfKind.Where(p_V => Uses(p_V) > 0).DefaultIfEmpty(s_OfKind.Find(p_V => p_V.Teams.ContainsKey(TeamId.TeamNeutral)))
            .OrderByDescending(p_V => p_V != null && Same(p_V)).ThenByDescending(p_V => p_V == null ? 0 : Uses(p_V)).ThenBy(p_V => p_V?.Name, StringComparer.Ordinal).FirstOrDefault();
    }

    /// <summary>The fewest worlds that have all the vehicles between them, by taking the one with the most of those left.</summary>
    internal static List<ModeWorld> Cover(List<Vehicle> p_Vehicles, ModeWorld p_First)
    {
        var s_Left = p_Vehicles.Where(p_V => !p_V.Worlds.Contains(p_First)).ToList();
        var s_Worlds = new List<ModeWorld>();
        while (s_Left.Count > 0)
        {
            var s_Next = s_Left.SelectMany(p_V => p_V.Worlds).Distinct().OrderByDescending(p_W => s_Left.Count(p_V => p_V.Worlds.Contains(p_W))).ThenBy(p_W => p_W.World.Name, StringComparer.Ordinal).First();
            s_Worlds.Add(s_Next);
            s_Left.RemoveAll(p_V => p_V.Worlds.Contains(s_Next));
        }
        return s_Worlds;
    }

    /// <summary>Where a vehicle spawns: at the source's object, for a team, linked from setups by field.</summary>
    private sealed record VehiclePlace(string Key, Vehicle Vehicle, TeamId Team, LinearTransform At, List<(Role Role, int Field)> Links);

    private sealed record ModePlan(Role Mode, List<(Role Role, Placed? Source)> Setups, List<World> Worlds, List<VehiclePlace> Vehicles, HashSet<string> Spawners, List<ModeWorld> VehicleWorlds, List<string> Content,
        DatabasePartitionBase SourceMode, Dictionary<int, List<CtrRefBase>> Outer, List<Placed> Placed);

    private sealed class Composition(IEngineMounter p_Game, IEngineMounter p_SourceGame, TextWriter p_Log)
    {
        private readonly Dictionary<(bool, GUID), DatabasePartitionBase?> m_Open = new();
        private readonly Dictionary<(string, int), string> m_Constants = new();

        private DatabasePartitionBase? Open(IEngineMounter p_From, GUID p_Partition)
        {
            if (!m_Open.TryGetValue((p_From == p_Game, p_Partition), out var s_Partition))
                m_Open[(p_From == p_Game, p_Partition)] = s_Partition = p_From.TryGetPartitionByGuid(p_Partition, out var s_Name, out _) ? Parse(p_From, s_Name) : null;
            return s_Partition;
        }

        private readonly Dictionary<string, DatabasePartitionBase> m_Prefabs = new();

        private DatabasePartitionBase Prefab(string p_Name)
        {
            if (!m_Prefabs.TryGetValue(p_Name, out var s_Prefab))
                m_Prefabs[p_Name] = s_Prefab = Parse(p_Game, p_Name) ?? throw new InvalidDataException($"There is no '{p_Name}'.");
            return s_Prefab;
        }

        /// <summary>A layer, parsed afresh and not kept: there are too many.</summary>
        private DatabasePartitionBase? Layer(CtrRefBase p_Ref) => p_Game.TryGetPartitionByGuid(p_Ref.PartitionGuid, out var s_Name, out _) ? Parse(p_Game, s_Name) : null;

        private static bool IsMap(string p_Partition) => p_Partition.StartsWith("levels/", StringComparison.OrdinalIgnoreCase);

        /// <summary>Reads what each sub-world places. What places nothing by a mode's blueprint is left out.</summary>
        private List<World> Read(IEnumerable<ModeWorld> p_Worlds, ref string? p_Mode)
        {
            var s_Read = new List<(ModeWorld From, SubWorldData Data, Dictionary<string, (GUID, DataContainerBase)> Objects, Dictionary<string, (string Blueprint, ReferenceObjectData Object)> Setups)>();
            foreach (var s_From in p_Worlds)
            {
                if (s_From.World.PrimaryInstance is not SubWorldData s_Data)
                    continue;

                var (s_Objects, s_Setups) = (new Dictionary<string, (GUID, DataContainerBase)>(), new Dictionary<string, (string, ReferenceObjectData)>());
                foreach (var s_Layer in s_From.World.Instances.OfType<WorldPartReferenceObjectData>().Where(p_R => !p_R.Blueprint.IsNull()).Select(p_R => Layer(p_R.Blueprint)).OfType<DatabasePartitionBase>().Prepend(s_From.World))
                foreach (var s_Instance in s_Layer.Instances)
                {
                    var s_Key = Key(s_Layer.PartitionGuid, s_Instance.InstanceId);
                    s_Objects[s_Key] = (s_Layer.PartitionGuid, s_Instance);
                    if (s_Instance is ReferenceObjectData s_Setup and not SpawnReferenceObjectData and not WorldPartReferenceObjectData and not SubWorldReferenceObjectData && !s_Setup.Blueprint.IsNull()
                        && p_Game.TryGetPartitionByGuid(s_Setup.Blueprint.PartitionGuid, out var s_Of, out _) && !IsMap(s_Of) && Open(p_Game, s_Setup.Blueprint.PartitionGuid) is { PrimaryInstance: PrefabBlueprint })
                        s_Setups[s_Key] = (s_Of.ToLowerInvariant(), s_Setup);
                }
                s_Read.Add((s_From, s_Data, s_Objects, s_Setups));
            }

            // The mode's own is the one that tells the most others what they are, in the most levels.
            p_Mode ??= s_Read.Where(p_R => p_R.From.Same).SelectMany(p_R => p_R.Data.PropertyConnections.Where(p_C => p_R.Setups.ContainsKey(Key(p_C.Source)) && p_R.Setups.ContainsKey(Key(p_C.Target)))
                    .GroupBy(p_C => Key(p_C.Source)).Where(p_G => p_G.Select(p_C => Key(p_C.Target)).Distinct().Count() > 1).Select(p_G => p_R.Setups[p_G.Key].Blueprint).Distinct())
                .GroupBy(p_B => p_B).OrderByDescending(p_G => p_G.Count()).ThenBy(p_G => p_G.Key, StringComparer.Ordinal).FirstOrDefault()?.Key;
            if (p_Mode is not { } s_Mode)
                return [];

            var s_Worlds = new List<World>();
            var s_Prefab = Prefab(s_Mode);
            foreach (var (s_From, s_Data, s_Objects, s_Setups) in s_Read)
            {
                if (s_Setups.FirstOrDefault(p_S => p_S.Value.Blueprint == s_Mode).Key is not { } s_ModeKey)
                    continue;

                var s_Told = s_Setups.ToDictionary(p_S => p_S.Key, p_S => string.Join("|", s_Data.PropertyConnections.Where(p_C => Key(p_C.Source) == s_ModeKey && Key(p_C.Target) == p_S.Key)
                    .OrderBy(p_C => p_C.TargetFieldId).Select(p_C => Told(s_Prefab, p_C.SourceFieldId))));
                // The levels do not all tell a base the other's team, so it goes by which of the two it is.
                var s_Teams = s_Setups.Where(p_S => s_Told[p_S.Key].Contains(nameof(TeamId), StringComparison.Ordinal)).GroupBy(p_S => p_S.Value.Blueprint)
                    .SelectMany(p_G => p_G.OrderBy(p_S => s_Told[p_S.Key], StringComparer.Ordinal).Select((p_S, i) => (p_S.Key, Which: $"{nameof(TeamId)} {i + 1}"))).ToDictionary(p_S => p_S.Key, p_S => p_S.Which);
                s_Worlds.Add(new World(s_From, s_Data, s_Objects,
                    s_Setups.ToDictionary(p_S => p_S.Key, p_S => (new Role(p_S.Value.Blueprint, s_Teams.GetValueOrDefault(p_S.Key) ?? s_Told[p_S.Key]), p_S.Value.Object)), InterfaceValues(s_From.World)));
            }
            return s_Worlds;
        }

        private string Told(DatabasePartitionBase p_Prefab, int p_Field)
        {
            if (!m_Constants.TryGetValue((p_Prefab.Name, p_Field), out var s_Value))
                m_Constants[(p_Prefab.Name, p_Field)] = s_Value = Constant(p_Prefab, p_Field);
            return s_Value;
        }

        private static IEnumerable<InterfaceDescriptorData> Interfaces(DatabasePartitionBase p_Prefab) => p_Prefab.Instances.OfType<InterfaceDescriptorData>();

        private HashSet<int> LinksOf(string p_Blueprint) => Interfaces(Prefab(p_Blueprint)).SelectMany(p_I => p_I.OutputLinks).Select(p_L => p_L.Id).ToHashSet();

        private static bool IsBase(Role p_Role) => p_Role.Which.StartsWith(nameof(TeamId), StringComparison.Ordinal);

        /// <summary>Which of the game's setups the mode has, and what of the source each takes the place of; null when no level shows that.</summary>
        public ModePlan? Plan(IReadOnlyList<ModeWorld> p_Worlds, DatabasePartitionBase p_Source, string p_Mode, string? p_Blueprint)
        {
            var s_All = Read(p_Worlds, ref p_Blueprint);
            if (s_All.Count == 0 || Parse(p_SourceGame, p_Mode.ToLowerInvariant()) is not { } s_SourceMode || SourceLinks(p_Source, p_Mode) is not { } s_Outer)
                return null;

            var s_Placed = PlacedSetups(p_SourceGame, s_SourceMode, s_Outer);
            var s_Kinds = s_Placed.SelectMany(p_P => p_P.Links.Keys).GroupBy(p_F => p_F).Where(p_G => p_G.Count() > 1).Select(p_G => p_G.Key).ToHashSet();
            var s_Alike = s_Placed.Where(p_P => p_P.Links.Keys.Any(s_Kinds.Contains)).Select(p_P => (Setup: p_P, Team: TeamOf(p_SourceGame, p_P.Blueprint))).ToList();
            var s_Flags = s_Alike.Where(p_P => p_P.Team.Length == 0).Select(p_P => p_P.Setup).OrderBy(p_P => p_P.Blueprint, StringComparer.Ordinal).ToList();
            var s_Bases = s_Alike.Where(p_P => p_P.Team.Length > 0).OrderBy(p_P => p_P.Team, StringComparer.Ordinal).Select(p_P => p_P.Setup).ToList();
            if (s_Flags.Count == 0 || s_Bases.Count == 0)
                return null;

            var s_Same = s_All.Where(p_W => p_W.From.Same).ToList();
            List<Role> Find(List<World> p_In, List<Placed> p_For, Func<Role, bool> p_Is)
            {
                // By what all of them link: a flag may be without vehicles or an area of its own.
                var s_Common = p_For.Select(p_P => p_P.Links.Keys.AsEnumerable()).Aggregate((p_A, p_B) => p_A.Intersect(p_B)).ToList();
                var s_Found = p_In.SelectMany(p_W => p_W.Setups.Values.Select(p_S => p_S.Role).Where(p_R => p_R.Which.Length > 0 && p_Is(p_R)).Distinct()).GroupBy(p_R => p_R.Blueprint)
                    .Where(p_G => p_G.Distinct().Count() >= p_For.Count && s_Common.TrueForAll(LinksOf(p_G.Key).Contains))
                    .OrderByDescending(p_G => p_In.Count(p_W => p_W.Setups.Values.Any(p_S => p_S.Role.Blueprint == p_G.Key))).ThenBy(p_G => p_G.Key, StringComparer.Ordinal).FirstOrDefault();
                return s_Found == null ? [] : s_Found.Distinct().OrderBy(p_R => p_R.Which, StringComparer.Ordinal).Take(p_For.Count).ToList();
            }

            bool Has(World p_World, Role p_Role) => p_World.Setups.Values.Any(p_S => p_S.Role.Blueprint == p_Role.Blueprint);
            var s_FlagRoles = Find(s_Same, s_Flags, p_R => !IsBase(p_R));
            if (s_FlagRoles.Count == 0)
                return null;
            s_Same = s_Same.Where(p_W => Has(p_W, s_FlagRoles[0])).ToList();
            var s_BaseRoles = Find(s_Same, s_Bases, IsBase);
            if (s_BaseRoles.Count == 0)
                return null;
            s_Same = s_Same.Where(p_W => Has(p_W, s_BaseRoles[0])).ToList();

            // What else most of them have, such as the teams and voices; a vehicle's belongs to the map.
            var s_Mode = new Role(p_Blueprint!, "");
            var s_Rest = s_Same.SelectMany(p_W => p_W.Setups.Values.Select(p_S => p_S.Role).Where(p_R => p_R.Which.Length == 0 && p_R != s_Mode).Distinct()).GroupBy(p_R => p_R)
                .Where(p_G => p_G.Count() * 2 > s_Same.Count && !Prefab(p_G.Key.Blueprint).Instances.OfType<VehicleSpawnReferenceObjectData>().Any()).Select(p_G => p_G.Key).OrderBy(p_R => p_R.Blueprint, StringComparer.Ordinal).ToList();
            var s_Setups = new List<(Role, Placed?)> { (s_Mode, null) };
            s_Setups.AddRange(s_BaseRoles.Zip(s_Bases, (p_R, p_P) => (p_R, (Placed?)p_P)));
            s_Setups.AddRange(s_FlagRoles.Zip(s_Flags, (p_R, p_P) => (p_R, (Placed?)p_P)));
            s_Setups.AddRange(s_Rest.Select(p_R => (p_R, (Placed?)null)));

            var s_Vehicles = Vehicles(s_All, s_SourceMode, s_Outer, s_Placed, s_Mode, s_BaseRoles.Zip(s_Bases).ToList(), s_FlagRoles.Zip(s_Flags).ToList(), out var s_Spawners);
            var s_Used = s_Vehicles.Select(p_V => p_V.Vehicle).Distinct().ToList();
            return new ModePlan(s_Mode, s_Setups, s_Same, s_Vehicles, s_Spawners, Cover(s_Used, s_Same[0].From),
                s_Setups.Select(p_S => p_S.Item1.Blueprint).Concat(s_Used.Select(p_V => p_V.Partition)).Distinct().Order(StringComparer.Ordinal).ToList(), s_SourceMode, s_Outer, s_Placed);
        }

        /// <summary>The game's vehicle for each the source spawns: the same one, or the one of its kind the team has the most.</summary>
        private List<VehiclePlace> Vehicles(List<World> p_Worlds, DatabasePartitionBase p_SourceMode, Dictionary<int, List<CtrRefBase>> p_Outer, List<Placed> p_Placed, Role p_Mode,
            List<(Role Role, Placed Source)> p_Bases, List<(Role Role, Placed Source)> p_Flags, out HashSet<string> p_Spawners)
        {
            p_Spawners = new HashSet<string>();
            var s_Ours = Spawned(p_Worlds);
            var s_Kinds = s_Ours.Select(p_V => p_V.Kind).ToHashSet();
            var s_Layers = p_Outer.Values.Concat(p_Placed.SelectMany(p_P => p_P.Links.Values)).SelectMany(p_T => p_T).Select(p_R => p_R.PartitionGuid)
                .Concat(Items(p_SourceMode.PrimaryInstance, "Objects").OfType<CtrRefBase>().Select(p_O => LevelComposer.Find(p_SourceGame, p_SourceMode, p_O)).OfType<DataContainerBase>()
                    .Where(p_O => p_O.GetType().Name == nameof(WorldPartReferenceObjectData)).Select(p_O => ((CtrRefBase)Field(p_O, "Blueprint")!).PartitionGuid)).Distinct();
            var s_Linked = p_Placed.SelectMany(p_P => p_P.Links.SelectMany(p_L => p_L.Value.Select(p_T => (Target: Key(Normalized(p_T)), Setup: p_P, Field: p_L.Key)))).ToLookup(p_L => p_L.Target);
            // The mode's own setup links those that fly.
            var s_Mode = LinksOf(p_Mode.Blueprint);

            var s_Places = new List<VehiclePlace>();
            foreach (var s_Layer in s_Layers.Select(p_G => Open(p_SourceGame, p_G)).OfType<DatabasePartitionBase>())
            foreach (var s_Object in s_Layer.Instances.Where(p_I => p_I.GetType().Name == nameof(ReferenceObjectData)))
            {
                if (Field(s_Object, "Blueprint") is not CtrRefBase s_Blueprint || s_Blueprint.IsNull() || Theirs(s_Blueprint.PartitionGuid, 0) is not { Count: > 0 } s_Theirs)
                    continue;

                // A missile steered by its gunner is a vehicle as well, of a kind nothing spawns.
                if (s_Theirs.Where(p_V => s_Kinds.Contains(p_V.Kind)).ToList() is { Count: > 0 } s_Spawnable)
                    s_Theirs = s_Spawnable;
                var s_Key = Key(s_Layer.PartitionGuid, s_Object.InstanceId);
                p_Spawners.Add(s_Key);
                var s_Links = s_Linked[s_Key].ToList();
                List<(Role Role, int Field)> Links(IEnumerable<(Role Role, Placed Source)> p_Setups) => p_Setups.SelectMany(p_S => s_Links.Where(p_L => p_L.Setup == p_S.Source && LinksOf(p_S.Role.Blueprint).Contains(p_L.Field))
                    .Select(p_L => (p_S.Role, p_L.Field))).Distinct().ToList();
                var s_FlagLinks = Links(p_Flags);
                var s_ByTeam = p_Bases.Select((p_B, i) => (Team: (TeamId)(i + 1), Links: Links([p_B]).Concat(s_FlagLinks).ToList())).Where(p_T => p_T.Links.Count > 0).ToList();
                // What nothing owns is anyone's.
                foreach (var (s_Team, s_Own) in s_ByTeam.Count > 0 ? s_ByTeam : [(TeamId.TeamNeutral, [])])
                {
                    if (Choose(s_Ours, s_Theirs, s_Team) is not { } s_Vehicle)
                    {
                        p_Log.WriteLine($"VEHICLE no {string.Join("/", s_Theirs.Select(p_V => p_V.Name).Distinct())} ({s_Theirs[0].Kind}) for {s_Team}: left out");
                        continue;
                    }

                    s_Own.AddRange(s_Links.Where(p_L => s_Mode.Contains(p_L.Field) && !p_Bases.Exists(p_B => p_B.Source == p_L.Setup) && !p_Flags.Exists(p_F => p_F.Source == p_L.Setup)).Select(p_L => (p_Mode, p_L.Field)).Distinct());
                    s_Places.Add(new VehiclePlace($"{s_Key}/{s_Team}", s_Vehicle, s_Team, Transform(Field(s_Object, "BlueprintTransform")!), s_Own));
                }
            }
            return s_Places;
        }

        /// <summary>The vehicles the mode's levels spawn, by themselves or by a prefab.</summary>
        private List<Vehicle> Spawned(List<World> p_Worlds)
        {
            var s_Vehicles = new Dictionary<GUID, Vehicle?>();
            void Add(VehicleSpawnReferenceObjectData p_Spawn, GUID p_Partition, bool p_Placed, ModeWorld p_World)
            {
                if (p_Spawn.Blueprint.IsNull())
                    return;
                if (!s_Vehicles.TryGetValue(p_Spawn.Blueprint.PartitionGuid, out var s_Vehicle))
                    s_Vehicles[p_Spawn.Blueprint.PartitionGuid] = s_Vehicle = Open(p_Game, p_Spawn.Blueprint.PartitionGuid) is { } s_Partition && KindOf(s_Partition) is { } s_Kind
                        ? new Vehicle(s_Partition.Name.ToLowerInvariant(), Last(s_Partition.Name), s_Kind) : null;
                if (s_Vehicle == null)
                    return;
                if (s_Vehicle.Teams.Count == 0 || p_Placed && !s_Vehicle.Spawn.Placed)
                    s_Vehicle.Spawn = (new CtrRef<DataContainer>(p_Partition, p_Spawn.InstanceId), p_Placed);
                s_Vehicle.Worlds.Add(p_World);
                s_Vehicle.Teams[p_Spawn.Team] = s_Vehicle.Teams.GetValueOrDefault(p_Spawn.Team) + 1;
            }

            foreach (var s_World in p_Worlds)
            {
                foreach (var (s_Partition, s_Object) in s_World.Objects.Values)
                {
                    if (s_Object is VehicleSpawnReferenceObjectData s_Spawn)
                        Add(s_Spawn, s_Partition, true, s_World.From);
                }
                foreach (var s_Prefab in s_World.Setups.Values.Select(p_S => Prefab(p_S.Role.Blueprint)))
                foreach (var s_Spawn in s_Prefab.Instances.OfType<VehicleSpawnReferenceObjectData>())
                    Add(s_Spawn, s_Prefab.PartitionGuid, false, s_World.From);
            }
            return s_Vehicles.Values.OfType<Vehicle>().ToList();
        }

        private readonly Dictionary<GUID, List<(string Name, string Kind)>> m_Theirs = new();

        /// <summary>The vehicles a source's prefab spawns, one a faction: it loads each from a bundle of its own.</summary>
        private List<(string Name, string Kind)> Theirs(GUID p_Prefab, int p_Depth)
        {
            if (m_Theirs.TryGetValue(p_Prefab, out var s_Known))
                return s_Known;

            var s_Found = m_Theirs[p_Prefab] = [];
            if (Open(p_SourceGame, p_Prefab) is not { } s_Partition || !s_Partition.PrimaryInstance.GetType().Name.EndsWith(nameof(PrefabBlueprint), StringComparison.Ordinal))
                return s_Found;

            foreach (var s_Instance in s_Partition.Instances)
            {
                if (Field(s_Instance, "Collection") is CtrRefBase s_Collection && !s_Collection.IsNull() && LevelComposer.Find(p_SourceGame, s_Partition, s_Collection) is { } s_Bundles)
                    s_Found.AddRange(Items(s_Bundles, "Bundles").SelectMany(p_B => InBundle((string)Field(p_B, "Name")!)));
                else if (p_Depth < 2 && s_Instance.GetType().Name == nameof(ReferenceObjectData) && Field(s_Instance, "Blueprint") is CtrRefBase s_Inner && !s_Inner.IsNull())
                    s_Found.AddRange(Theirs(s_Inner.PartitionGuid, p_Depth + 1));
            }
            return s_Found;
        }

        private readonly Dictionary<string, List<(string, string)>> m_InBundle = new(StringComparer.OrdinalIgnoreCase);

        private List<(string Name, string Kind)> InBundle(string p_Bundle)
        {
            if (m_InBundle.TryGetValue(p_Bundle, out var s_Known))
                return s_Known;

            // A mesh or texture has a resource of its name.
            var s_Found = m_InBundle[p_Bundle] = [];
            foreach (var s_Name in p_SourceGame.GetPartitionsInBundle("win32/" + p_Bundle.ToLowerInvariant()).Where(p_N => !p_SourceGame.TryGetResource(p_N, out _)).Order(StringComparer.Ordinal))
            {
                if (Parse(p_SourceGame, s_Name) is { } s_Partition && KindOf(s_Partition) is { } s_Kind)
                    s_Found.Add((Last(s_Name), s_Kind));
            }
            return s_Found;
        }

        /// <summary>A vehicle's icon on the map; null for what is no vehicle.</summary>
        private static string? KindOf(DatabasePartitionBase p_Partition) => p_Partition.Instances.FirstOrDefault(p_I => p_I.GetType().Name == nameof(VehicleEntityData)) is { } s_Vehicle
            && Field(s_Vehicle, "HudData") is { } s_Hud ? Field(s_Hud, "MinimapIcon")?.ToString() : null;

        private static string Last(string p_Name) => p_Name[(p_Name.LastIndexOf('/') + 1)..].ToLowerInvariant();

        /// <summary>How far a vehicle reaches below its origin. The source has its places on the ground, and a helicopter's origin is in its middle: put there, it would spawn in the ground and break.</summary>
        private float Below(Vehicle p_Vehicle, Func<string, float?> p_Lowest) =>
            Parse(p_Game, p_Vehicle.Partition)?.Instances.OfType<VehicleEntityData>().FirstOrDefault() is { } s_Data && !s_Data.Mesh.IsNull() && Open(p_Game, s_Data.Mesh.PartitionGuid) is { } s_Mesh
                ? System.Math.Max(0, -(p_Lowest(s_Mesh.Name.ToLowerInvariant()) ?? 0)) : 0;

        public DatabasePartitionBase Build(string p_Name, ModePlan p_Plan, IReadOnlyList<DatabasePartitionBase> p_Parts, Func<string, float?> p_Lowest)
        {
            var s_PartitionGuid = PartitionConversion.Derived(Prefab(p_Plan.Mode.Blueprint).PartitionGuid, p_Name);
            GUID NewGuid(string p_Key) => PartitionConversion.Derived(s_PartitionGuid, p_Key);
            CtrRef<T> Local<T>(DataContainerBase p_Instance) where T : DataContainer => new(s_PartitionGuid, p_Instance.InstanceId);

            var s_World = new SubWorldData { Name = p_Name, InstanceId = new DataContainerId.Guid(NewGuid("world")), IsWin32SubLevel = true, NeedNetworkId = true };
            var s_Interface = new InterfaceDescriptorData { InstanceId = new DataContainerId.Guid(NewGuid("interface")) };
            s_World.Descriptor = Local<InterfaceDescriptorData>(s_Interface);

            // The setups, each as the first level that has it does but for its place.
            var s_Setups = new Dictionary<Role, ReferenceObjectData>();
            foreach (var (s_Role, s_Source) in p_Plan.Setups)
            {
                var s_Setup = p_Plan.Worlds.SelectMany(p_W => p_W.Setups.Values).First(p_S => p_S.Role == s_Role).Object;
                s_Setup.InstanceId = new DataContainerId.Guid(NewGuid($"setup/{s_Role.Blueprint}/{s_Role.Which}"));
                s_Setups[s_Role] = s_Setup;
                p_Log.WriteLine($"SETUP {s_Role.Blueprint} ({s_Role.Which}){(s_Source == null ? "" : $" is the source's {s_Source.Blueprint}")}");
            }

            // How they are wired: what most of the levels that have both do.
            var s_Wired = p_Plan.Worlds.Select(p_W => (World: p_W, Roles: p_W.Setups.Where(p_S => s_Setups.ContainsKey(p_S.Value.Role)).ToDictionary(p_S => p_S.Key, p_S => p_S.Value.Role))).ToList();
            List<T> Usual<T>(Func<World, Dictionary<string, Role>, IEnumerable<((Role From, int FromField, Role To, int ToField) Wire, T Connection)>> p_Of) => s_Wired
                .SelectMany(p_W => p_Of(p_W.World, p_W.Roles).DistinctBy(p_C => p_C.Wire)).GroupBy(p_C => p_C.Wire)
                .Where(p_G => p_G.Count() * 2 > s_Wired.Count(p_W => p_W.Roles.ContainsValue(p_G.Key.From) && p_W.Roles.ContainsValue(p_G.Key.To)))
                .OrderBy(p_G => (p_G.Key.From.ToString(), p_G.Key.FromField, p_G.Key.To.ToString(), p_G.Key.ToField)).Select(p_G => p_G.First().Connection).ToList();
            s_World.PropertyConnections = Usual((p_World, p_Roles) => p_World.Data.PropertyConnections.Where(p_C => p_Roles.ContainsKey(Key(p_C.Source)) && p_Roles.ContainsKey(Key(p_C.Target)))
                .Select(p_C => ((p_Roles[Key(p_C.Source)], p_C.SourceFieldId, p_Roles[Key(p_C.Target)], p_C.TargetFieldId), new PropertyConnection
                {
                    Source = Local<DataContainer>(s_Setups[p_Roles[Key(p_C.Source)]]), Target = Local<DataContainer>(s_Setups[p_Roles[Key(p_C.Target)]]), SourceFieldId = p_C.SourceFieldId, TargetFieldId = p_C.TargetFieldId,
                })));
            s_World.EventConnections = Usual((p_World, p_Roles) => p_World.Data.EventConnections.Where(p_C => p_Roles.ContainsKey(Key(p_C.Source)) && p_Roles.ContainsKey(Key(p_C.Target)))
                .Select(p_C => ((p_Roles[Key(p_C.Source)], p_C.SourceEvent.Id, p_Roles[Key(p_C.Target)], p_C.TargetEvent.Id), new EventConnection
                {
                    Source = Local<DataContainer>(s_Setups[p_Roles[Key(p_C.Source)]]), Target = Local<DataContainer>(s_Setups[p_Roles[Key(p_C.Target)]]),
                    SourceEvent = p_C.SourceEvent, TargetEvent = p_C.TargetEvent, TargetType = p_C.TargetType,
                })));

            var s_PartObjects = p_Parts.SelectMany(p_P => p_P.Instances.Select(p_I => (Key: Key(p_P.PartitionGuid, p_I.InstanceId), Instance: p_I))).ToDictionary(p_O => p_O.Key, p_O => p_O.Instance);
            // The source's own spawners are none here: the vehicles take their place.
            List<DataContainerBase> Converted(IEnumerable<CtrRefBase> p_Refs) => p_Refs.Where(p_R => !p_Plan.Spawners.Contains(Key(Normalized(p_R)))).Select(p_R => s_PartObjects.GetValueOrDefault(Key(Normalized(p_R)))).OfType<DataContainerBase>().Distinct().ToList();

            var s_Linked = new List<DataContainerBase>();
            void Link(Role p_Role, int p_Field, IReadOnlyCollection<DataContainerBase> p_Targets)
            {
                p_Log.WriteLine($"LINK {p_Role.Blueprint} ({p_Role.Which}) {p_Field}: {p_Targets.Count} object(s)");
                s_World.LinkConnections.AddRange(p_Targets.Select(p_T => new LinkConnection
                    { Source = Local<DataContainer>(s_Setups[p_Role]), Target = new CtrRef<DataContainer>(Part(p_Parts, p_T).PartitionGuid, p_T.InstanceId), SourceFieldId = p_Field }));
                s_Linked.AddRange(p_Targets);
            }
            foreach (var (s_Role, s_Source) in p_Plan.Setups.Where(p_S => p_S.Source != null))
            foreach (var (s_Field, s_Targets) in s_Source!.Links.Where(p_L => LinksOf(s_Role.Blueprint).Contains(p_L.Key)).OrderBy(p_L => p_L.Key))
                Link(s_Role, s_Field, Converted(s_Targets));

            // The areas the mode has for each team, which no flag links: each keeps the other's base out.
            var s_Owned = p_Plan.Placed.SelectMany(p_P => p_P.Links.Values.SelectMany(p_L => p_L)).Select(p_R => Key(Normalized(p_R))).ToHashSet();
            var s_Areas = Converted(p_Plan.Outer.Values.SelectMany(p_T => p_T).Where(p_T => !s_Owned.Contains(Key(Normalized(p_T))))).OfType<VolumeVectorShapeData>().ToList();
            var s_Bases = p_Plan.Setups.Where(p_S => IsBase(p_S.Role)).ToList();
            foreach (var s_Field in p_Plan.Worlds.SelectMany(p_W => p_W.Data.LinkConnections.Where(p_L => p_W.Setups.GetValueOrDefault(Key(p_L.Source)).Role == p_Plan.Mode)
                             .Select(p_L => (p_L.SourceFieldId, Shape: p_W.Objects.GetValueOrDefault(Key(p_L.Target)).Object as VolumeVectorShapeData)).Where(p_L => p_L.Shape != null)
                             .Select(p_L => (p_L.SourceFieldId, Out: p_W.Setups.Values.Where(p_S => s_Bases.Exists(p_B => p_B.Role == p_S.Role) && !Holds(p_L.Shape!, p_S.Object.BlueprintTransform.trans)).Select(p_S => p_S.Role).ToList())))
                         .Where(p_L => p_L.Out.Count == 1).GroupBy(p_L => p_L.SourceFieldId).OrderBy(p_G => p_G.Key))
            {
                var s_Out = s_Field.GroupBy(p_L => p_L.Out[0]).OrderByDescending(p_G => p_G.Count()).First().Key;
                if (s_Areas.Find(p_S => !Holds(p_S, s_Bases.Find(p_B => p_B.Role == s_Out).Source!.Frame.trans)) is { } s_Area)
                    Link(p_Plan.Mode, s_Field.Key, [s_Area]);
            }

            // Only now, as the areas go by where the levels have them.
            foreach (var (s_Role, s_Source) in p_Plan.Setups)
                s_Setups[s_Role].BlueprintTransform = s_Source?.Frame ?? Identity();
            Feed(p_Plan, s_World, s_Interface, s_Setups, s_Wired.Select(p_W => (p_W.World, p_W.Roles)).ToList(), Local<DataContainer>);

            var s_Vehicles = new List<ReferenceObjectData>();
            foreach (var s_Place in p_Plan.Vehicles)
            {
                var (s_Ref, s_ByLevel) = s_Place.Vehicle.Spawn;
                var s_Spawn = (VehicleSpawnReferenceObjectData)LevelComposer.Find(p_Game, Prefab(p_Plan.Mode.Blueprint), s_Ref)!;
                s_Spawn.InstanceId = new DataContainerId.Guid(NewGuid($"vehicle/{s_Place.Key}"));
                (s_Spawn.BlueprintTransform, s_Spawn.Team, s_Spawn.ObjectVariation, s_Spawn.Excluded) = (s_Place.At, s_Place.Team, new CtrRef<ObjectVariation>(), false);
                (s_Spawn.Enabled, s_Spawn.AutoSpawn, s_Spawn.InitialAutoSpawn, s_Spawn.MaxCount, s_Spawn.MaxCountSimultaneously) = (true, true, true, 0, 1);
                var s_Below = Below(s_Place.Vehicle, p_Lowest);
                s_Spawn.BlueprintTransform.trans.y += s_Below;
                // The spawns for both teams are at the same place of a flag: each is only its own team's.
                s_Spawn.LockedTeam = s_Place.Links.Count > 0;
                // A prefab has a point of its own to spawn in the vehicle by.
                s_Spawn.UseAsSpawnPoint |= !s_ByLevel;
                s_Vehicles.Add(s_Spawn);
                s_World.LinkConnections.AddRange(s_Place.Links.Select(p_L => new LinkConnection { Source = Local<DataContainer>(s_Setups[p_L.Role]), Target = Local<DataContainer>(s_Spawn), SourceFieldId = p_L.Field }));
                p_Log.WriteLine($"VEHICLE {s_Place.Vehicle.Partition} for {s_Place.Team} at ({s_Place.At.trans.x:0}, {s_Place.At.trans.y:0}, {s_Place.At.trans.z:0}) raised by {s_Below:0.00}, linked from {(s_Place.Links.Count == 0 ? "nothing" : string.Join(", ", s_Place.Links.Select(p_L => $"{Last(p_L.Role.Blueprint)} {p_L.Role.Which}")))}");
            }

            // Each is copied from a level that may connect it to less: what is marked as no target is not found by what targets it.
            var s_Reached = s_World.LinkConnections.Select(p_L => (CtrRefBase)p_L.Target).Concat(s_World.EventConnections.Select(p_C => (CtrRefBase)p_C.Target)).Select(Key).ToHashSet();
            var s_Fed = s_World.PropertyConnections.Select(p_C => Key(p_C.Target)).ToHashSet();
            foreach (var s_Object in s_Setups.Values.Concat(s_Vehicles))
            {
                var s_Key = Key(s_PartitionGuid, s_Object.InstanceId);
                if (s_Reached.Contains(s_Key) && s_Object.IsEventConnectionTarget == (sbyte)Realm.Realm_None)
                    s_Object.IsEventConnectionTarget = (sbyte)Realm.Realm_ClientAndServer;
                if (s_Fed.Contains(s_Key) && s_Object.IsPropertyConnectionTarget == (sbyte)Realm.Realm_None)
                    s_Object.IsPropertyConnectionTarget = (sbyte)Realm.Realm_ClientAndServer;
            }

            // A world part reference per partition of linked objects, so the sub-world creates them.
            var s_Objects = s_Linked.Select(p_O => Part(p_Parts, p_O)).Distinct().Select(p_P => (ReferenceObjectData)new WorldPartReferenceObjectData
            {
                InstanceId = new DataContainerId.Guid(NewGuid($"part/{p_P.Name}")), Blueprint = new CtrRef<Blueprint>(p_P.PartitionGuid, p_P.PrimaryInstance.InstanceId), BlueprintTransform = Identity(),
                CastSunShadowEnable = true, IsEventConnectionTarget = 3, IsPropertyConnectionTarget = 3,
            }).Concat(s_Setups.Values).Concat(s_Vehicles).ToList();
            for (var i = 0; i < s_Objects.Count; ++i)
                s_Objects[i].IndexInBlueprint = (ushort)i;
            s_World.Objects.AddRange(s_Objects.Select(Local<GameObjectData>));

            return new EbxTypeLibrary().CreatePartition(p_Name.ToLowerInvariant(), s_PartitionGuid, NewGuid("world"), [s_World, s_Interface, .. s_Objects]);
        }

        /// <summary>What the sub-world's interface gives the setups: the source's value for the same field, a camera's place, or what most levels give.</summary>
        private void Feed(ModePlan p_Plan, SubWorldData p_World, InterfaceDescriptorData p_Interface, Dictionary<Role, ReferenceObjectData> p_Setups, List<(World World, Dictionary<string, Role> Roles)> p_Wired,
            Func<DataContainerBase, CtrRef<DataContainer>> p_Local)
        {
            var s_ModeValues = InterfaceValues(p_Plan.SourceMode);
            var s_ModeInterface = InterfaceRef(p_Plan.SourceMode.PrimaryInstance);
            foreach (var (s_Role, s_Source) in p_Plan.Setups)
            {
                var s_Prefab = Prefab(s_Role.Blueprint);
                var s_Given = s_Source == null || s_ModeInterface == null ? new Dictionary<int, string>() : Items(p_Plan.SourceMode.PrimaryInstance, "PropertyConnections")
                    .Where(p_C => SameRef((CtrRefBase)Field(p_C, "Source")!, s_ModeInterface) && Key(Normalized((CtrRefBase)Field(p_C, "Target")!)) == Key(Normalized(RefTo(p_SourceGame, p_Plan.SourceMode, s_Source.Setup))))
                    .Select(p_C => (Field: (int)Field(p_C, "TargetFieldId")!, Value: s_ModeValues.GetValueOrDefault((int)Field(p_C, "SourceFieldId")!))).Where(p_C => p_C.Value != null)
                    .DistinctBy(p_C => p_C.Field).ToDictionary(p_C => p_C.Field, p_C => p_C.Value!);
                var s_Levels = p_Wired.Where(p_W => p_W.Roles.ContainsValue(s_Role)).ToList();
                var s_Usual = s_Levels.SelectMany(p_W => p_W.World.Data.PropertyConnections.Where(p_C => SameRef(p_C.Source, p_W.World.Data.Descriptor) && p_W.Roles.TryGetValue(Key(p_C.Target), out var s_To) && s_To == s_Role)
                        .Select(p_C => (p_C.TargetFieldId, Value: p_W.World.Values.GetValueOrDefault(p_C.SourceFieldId) ?? "")).DistinctBy(p_C => p_C.TargetFieldId))
                    .GroupBy(p_C => p_C.TargetFieldId).Where(p_G => p_G.Count() * 2 > s_Levels.Count).ToDictionary(p_G => p_G.Key, p_G => p_G.GroupBy(p_C => p_C.Value).OrderByDescending(p_V => p_V.Count()).First().Key);

                // The cameras a player looks through who is to spawn there, one a team.
                var s_Cameras = Fed(p_Game, s_Prefab).Where(p_F => p_F.Object is CameraEntityData).Select(p_F => (int)Field(p_F.Connection, "SourceFieldId")!).Where(s_Usual.ContainsKey).Distinct().Order().ToList();
                var s_Views = s_Source == null ? [] : CamerasOf(p_SourceGame, p_Plan.SourceMode, s_Source.Setup);
                var s_Takes = Interfaces(s_Prefab).SelectMany(p_I => p_I.Fields).Select(p_F => p_F.Id).ToHashSet();
                foreach (var s_Field in s_Usual.Keys.Union(s_Given.Keys.Where(s_Takes.Contains)).Order())
                {
                    var s_Value = s_Given.GetValueOrDefault(s_Field) is { } s_Own ? Spelled(s_Own) : s_Usual.GetValueOrDefault(s_Field) ?? "";
                    if (s_Usual.GetValueOrDefault(s_Field)?.StartsWith("LinearTransform", StringComparison.Ordinal) == true)
                        s_Value = Format(s_Cameras.IndexOf(s_Field) is >= 0 and var s_At && s_Views.Count > 0 ? ToLocal(s_Views[s_At % s_Views.Count], s_Source!.Frame) : Identity());
                    if (s_Value.Length == 0)
                        continue;

                    var s_Id = unchecked((int)RimeLib.Frostbite.Utils.HashQuick($"{s_Role.Blueprint}/{s_Role.Which}/{s_Field}"));
                    p_Interface.Fields.Add(new DataField { Id = s_Id, Value = s_Value, AccessType = FieldAccessType.FieldAccessType_Target });
                    p_World.PropertyConnections.Add(new PropertyConnection { Source = p_Local(p_Interface), Target = p_Local(p_Setups[s_Role]), SourceFieldId = s_Id, TargetFieldId = s_Field });
                    p_Log.WriteLine($"FIELD {s_Field} of {s_Role.Blueprint} ({s_Role.Which}): '{s_Value}'");
                }
            }
        }
    }
}
