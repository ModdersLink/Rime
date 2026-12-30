using Rime.Serialization.Types;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>
/// A mode of flags and bases composed from the mode's own blueprint: the game's levels that place it show how it is wired to
/// the flags, bases and the rest, which they do alike; what is on the map and the vehicles' places come from the source.
/// </summary>
public partial class LevelComposer
{
    public ComposedMode? PlanGameMode(IEngineMounter p_Game, IReadOnlyList<ModeWorld> p_Worlds, IEngineMounter p_SourceGame, DatabasePartitionBase p_Source, string p_Mode, TextWriter p_Log) =>
        new Composition(this, p_Game, p_SourceGame, p_Log).Plan(p_Worlds, p_Source, p_Mode, null) is { } s_Plan
            ? new ComposedMode(s_Plan.Mode.Blueprint, s_Plan.Worlds[0].From, s_Plan.Content, s_Plan.VehicleWorlds)
            : null;

    public DatabasePartitionBase ComposeGameMode(string p_Name, IEngineMounter p_Game, string p_Blueprint, IReadOnlyList<ModeWorld> p_Worlds, IEngineMounter p_SourceGame, DatabasePartitionBase p_Source,
        string p_Mode, IReadOnlyList<DatabasePartitionBase> p_Parts, Func<string, float?> p_Lowest, IReadOnlyDictionary<string, float> p_Raise, TextWriter p_Log)
    {
        var s_Composition = new Composition(this, p_Game, p_SourceGame, p_Log);
        return s_Composition.Build(p_Name, s_Composition.Plan(p_Worlds, p_Source, p_Mode, p_Blueprint)
            ?? throw new InvalidDataException($"No level of the game shows how '{p_Blueprint}' is wired to as many flags and bases as '{p_Mode}' has."), p_Parts, p_Lowest, p_Raise);
    }

    /// <summary>What a setup is in its mode: its blueprint and which of the alike it is, a flag by its letter's texts, a base by its team.</summary>
    private readonly record struct Role(string Blueprint, string Which);

    /// <summary>A game's sub-world with what its layers hold.</summary>
    private sealed record World(ModeWorld From, ISubWorldData Data, Dictionary<string, (GUID Partition, DataContainerBase Object)> Objects, Dictionary<string, (Role Role, IReferenceObjectData Object)> Setups, Dictionary<int, string> Values);

    /// <summary>A vehicle the game's levels spawn: its last name, its kind by the icon it has on the map, what players read as its name and how often each team has it.</summary>
    internal sealed record Vehicle(string Partition, string Name, string Kind, string Text = "")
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
    private sealed record VehiclePlace(string Key, Vehicle Vehicle, TeamId Team, ILinearTransform At, List<(Role Role, int Field)> Links);

    private sealed record ModePlan(Role Mode, List<(Role Role, Placed? Source)> Setups, List<World> Worlds, List<VehiclePlace> Vehicles, HashSet<string> Spawners, List<ModeWorld> VehicleWorlds, List<string> Content,
        DatabasePartitionBase SourceMode, Dictionary<int, List<CtrRefBase>> Outer, List<Placed> Placed);

    private sealed class Composition(LevelComposer p_Composer, IEngineMounter p_Game, IEngineMounter p_SourceGame, TextWriter p_Log)
    {
        private IContainerTypeResolver Types => p_Composer.Types;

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
            var s_Read = new List<(ModeWorld From, ISubWorldData Data, Dictionary<string, (GUID, DataContainerBase)> Objects, Dictionary<string, (string Blueprint, IReferenceObjectData Object)> Setups)>();
            foreach (var s_From in p_Worlds)
            {
                if (s_From.World.PrimaryInstance is not ISubWorldData s_Data)
                    continue;

                var (s_Objects, s_Setups) = (new Dictionary<string, (GUID, DataContainerBase)>(), new Dictionary<string, (string, IReferenceObjectData)>());
                foreach (var s_Layer in s_From.World.Instances.OfType<IWorldPartReferenceObjectData>().Where(p_R => !p_R.Blueprint.IsNull()).Select(p_R => Layer((CtrRefBase)p_R.Blueprint)).OfType<DatabasePartitionBase>().Prepend(s_From.World))
                foreach (var s_Instance in s_Layer.Instances)
                {
                    var s_Key = Key(s_Layer.PartitionGuid, s_Instance.InstanceId);
                    s_Objects[s_Key] = (s_Layer.PartitionGuid, s_Instance);
                    if (s_Instance is IReferenceObjectData s_Setup and not ISpawnReferenceObjectData and not IWorldPartReferenceObjectData and not ISubWorldReferenceObjectData && !s_Setup.Blueprint.IsNull()
                        && p_Game.TryGetPartitionByGuid(s_Setup.Blueprint.PartitionGuid, out var s_Of, out _) && !IsMap(s_Of) && Open(p_Game, s_Setup.Blueprint.PartitionGuid) is { PrimaryInstance: IPrefabBlueprint })
                        s_Setups[s_Key] = (s_Of.ToLowerInvariant(), s_Setup);
                }
                s_Read.Add((s_From, s_Data, s_Objects, s_Setups));
            }

            // The mode's own is the one that tells the most others what they are, in the most levels.
            p_Mode ??= s_Read.Where(p_R => p_R.From.Same).SelectMany(p_R => p_R.Data.PropertyConnections.Where(p_C => p_R.Setups.ContainsKey(Key((CtrRefBase)p_C.Source)) && p_R.Setups.ContainsKey(Key((CtrRefBase)p_C.Target)))
                    .GroupBy(p_C => Key((CtrRefBase)p_C.Source)).Where(p_G => p_G.Select(p_C => Key((CtrRefBase)p_C.Target)).Distinct().Count() > 1).Select(p_G => p_R.Setups[p_G.Key].Blueprint).Distinct())
                .GroupBy(p_B => p_B).OrderByDescending(p_G => p_G.Count()).ThenBy(p_G => p_G.Key, StringComparer.Ordinal).FirstOrDefault()?.Key;
            if (p_Mode is not { } s_Mode)
                return [];

            var s_Worlds = new List<World>();
            var s_Prefab = Prefab(s_Mode);
            foreach (var (s_From, s_Data, s_Objects, s_Setups) in s_Read)
            {
                if (s_Setups.FirstOrDefault(p_S => p_S.Value.Blueprint == s_Mode).Key is not { } s_ModeKey)
                    continue;

                var s_Told = s_Setups.ToDictionary(p_S => p_S.Key, p_S => string.Join("|", s_Data.PropertyConnections.Where(p_C => Key((CtrRefBase)p_C.Source) == s_ModeKey && Key((CtrRefBase)p_C.Target) == p_S.Key)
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

        private static IEnumerable<IInterfaceDescriptorData> Interfaces(DatabasePartitionBase p_Prefab) => p_Prefab.Instances.OfType<IInterfaceDescriptorData>();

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
                .Where(p_G => p_G.Count() * 2 > s_Same.Count && !Prefab(p_G.Key.Blueprint).Instances.OfType<IVehicleSpawnReferenceObjectData>().Any()).Select(p_G => p_G.Key).OrderBy(p_R => p_R.Blueprint, StringComparer.Ordinal).ToList();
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
                    .Where(p_O => p_O.GetType().Name == "WorldPartReferenceObjectData").Select(p_O => ((CtrRefBase)Field(p_O, "Blueprint")!).PartitionGuid)).Distinct();
            var s_Linked = p_Placed.SelectMany(p_P => p_P.Links.SelectMany(p_L => p_L.Value.Select(p_T => (Target: Key(Normalized(p_T)), Setup: p_P, Field: p_L.Key)))).ToLookup(p_L => p_L.Target);
            // The mode's own setup links those that fly.
            var s_Mode = LinksOf(p_Mode.Blueprint);

            var s_Places = new List<VehiclePlace>();
            foreach (var s_Layer in s_Layers.Select(p_G => Open(p_SourceGame, p_G)).OfType<DatabasePartitionBase>())
            foreach (var s_Object in s_Layer.Instances.Where(p_I => p_I.GetType().Name == "ReferenceObjectData"))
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
                    s_Places.Add(new VehiclePlace($"{s_Key}/{s_Team}", s_Vehicle, s_Team, (ILinearTransform)Field(s_Object, "BlueprintTransform")!, s_Own));
                }
            }
            return s_Places;
        }

        /// <summary>The vehicles the mode's levels spawn, by themselves or by a prefab.</summary>
        private List<Vehicle> Spawned(List<World> p_Worlds)
        {
            var s_Vehicles = new Dictionary<GUID, Vehicle?>();
            void Add(IVehicleSpawnReferenceObjectData p_Spawn, GUID p_Partition, bool p_Placed, ModeWorld p_World)
            {
                if (p_Spawn.Blueprint.IsNull())
                    return;
                if (!s_Vehicles.TryGetValue(p_Spawn.Blueprint.PartitionGuid, out var s_Vehicle))
                    s_Vehicles[p_Spawn.Blueprint.PartitionGuid] = s_Vehicle = Open(p_Game, p_Spawn.Blueprint.PartitionGuid) is { } s_Partition && KindOf(s_Partition) is { } s_Kind
                        ? new Vehicle(s_Partition.Name.ToLowerInvariant(), Last(s_Partition.Name), s_Kind, TextOf(s_Partition) ?? Last(s_Partition.Name).Replace('_', ' ').ToUpperInvariant()) : null;
                if (s_Vehicle == null)
                    return;
                if (s_Vehicle.Teams.Count == 0 || p_Placed && !s_Vehicle.Spawn.Placed)
                    s_Vehicle.Spawn = (new SharedRef<IDataContainer>(p_Partition, ((DataContainerBase)p_Spawn).InstanceId), p_Placed);
                s_Vehicle.Worlds.Add(p_World);
                s_Vehicle.Teams[p_Spawn.Team] = s_Vehicle.Teams.GetValueOrDefault(p_Spawn.Team) + 1;
            }

            foreach (var s_World in p_Worlds)
            {
                foreach (var (s_Partition, s_Object) in s_World.Objects.Values)
                {
                    if (s_Object is IVehicleSpawnReferenceObjectData s_Spawn)
                        Add(s_Spawn, s_Partition, true, s_World.From);
                }
                foreach (var s_Prefab in s_World.Setups.Values.Select(p_S => Prefab(p_S.Role.Blueprint)))
                foreach (var s_Spawn in s_Prefab.Instances.OfType<IVehicleSpawnReferenceObjectData>())
                    Add(s_Spawn, s_Prefab.PartitionGuid, false, s_World.From);
            }
            return s_Vehicles.Values.OfType<Vehicle>().ToList();
        }

        private Dictionary<uint, string>? m_Texts;

        /// <summary>What the game's menus call a vehicle, by the id it has there; null for one they do not know.</summary>
        private string? TextOf(DatabasePartitionBase p_Vehicle)
        {
            // The descriptions are beside the menus' other settings, not in a folder with their pictures.
            m_Texts ??= p_Game.GetPartitions().Keys.Where(p_N => p_N.StartsWith("ui/", StringComparison.OrdinalIgnoreCase) && p_N.IndexOf('/', 3) < 0).Order(StringComparer.Ordinal)
                .SelectMany(p_N => Parse(p_Game, p_N)?.Instances.OfType<IUIVehicleDescription>() ?? []).SelectMany(p_D => p_D.ItemIds.Select(p_I => (Id: p_I, p_D.Name)))
                .Where(p_D => p_D.Name.Length > 0).DistinctBy(p_D => p_D.Id).ToDictionary(p_D => p_D.Id, p_D => p_D.Name);
            return p_Vehicle.Instances.OfType<IVehicleEntityData>().Select(p_V => m_Texts.GetValueOrDefault(p_V.HudData.VehicleItemHash)).FirstOrDefault(p_T => p_T != null);
        }

        /// <summary>
        /// The point a player deploys into a vehicle by, as the game's own spawners have it: the team's as long as the vehicle
        /// is by its spawn with a free seat. The vehicle itself has no team, so anyone may take it.
        /// </summary>
        private (IAndEntityData Free, ICharacterSpawnReferenceObjectData Point) Deploy(VehiclePlace p_Place, string p_Camera, ILinearTransform p_At, Func<string, GUID> p_NewGuid) =>
        (
            Types.CreateEmpty<IAndEntityData>(p_New =>
            {
                ((DataContainerBase)p_New).InstanceId = new DataContainerId.Guid(p_NewGuid($"free/{p_Place.Key}"));
                p_New.Realm = Realm.Realm_Server;
                p_New.IsEventConnectionTarget = (sbyte)Realm.Realm_None;
                p_New.IsPropertyConnectionTarget = (sbyte)Realm.Realm_ClientAndServer;
            }),
            Types.CreateEmpty<ICharacterSpawnReferenceObjectData>(p_New =>
            {
                ((DataContainerBase)p_New).InstanceId = new DataContainerId.Guid(p_NewGuid($"deploy/{p_Place.Key}"));
                p_New.BlueprintTransform = p_At;
                p_New.AirdropTransform = Identity();
                p_New.ControllableInput = Identity();
                p_New.ControllableTransform = Identity();
                p_New.IsEventConnectionTarget = (sbyte)Realm.Realm_None;
                p_New.IsPropertyConnectionTarget = (sbyte)Realm.Realm_ClientAndServer;
                p_New.StreamRealm = StreamRealm.StreamRealm_None;
                p_New.CastSunShadowEnable = true;
                p_New.LocationNameSid = p_Camera;
                p_New.LocationTextSid = p_Place.Vehicle.Text;
                p_New.Team = p_Place.Team;
                p_New.SpawnProtectionFriendlyKilledCount = 3;
                p_New.SpawnProtectionFriendlyKilledTime = 30;
                p_New.ClearBangersOnSpawn = true;
                p_New.TryToSpawnOutOfSight = true;
                p_New.ReturnControlOnIdle = true;
                p_New.OnlySendEventForHumanPlayers = true;
                p_New.Enabled = false;
                p_New.PlayerType = PlayerSpawnType.PlayerSpawnType_HumanPlayer;
                p_New.HumanTargetPreference = -1;
                p_New.MinimapIcon = UIHudIcon.UIHudIcon_Blank;
                p_New.AllowFallbackOnNextAvailabeVehicleEntry = true;
                p_New.AffectMinimapPosition = true;
                p_New.IsTarget = true;
                p_New.IsDynamicSpawn = true;
            })
        );

        /// <summary>The view of a vehicle from behind and above, as wide off as the game's own spawners have it.</summary>
        internal static LinearTransform Behind(ILinearTransform p_At)
        {
            Vec3 Turned(IVec3 p_V) => new()
            {
                x = p_At.right.x * p_V.x + p_At.up.x * p_V.y + p_At.forward.x * p_V.z,
                y = p_At.right.y * p_V.x + p_At.up.y * p_V.y + p_At.forward.y * p_V.z,
                z = p_At.right.z * p_V.x + p_At.up.z * p_V.y + p_At.forward.z * p_V.z,
            };
            // A camera looks along its back: from there down at the vehicle.
            var (s_Sin, s_Cos) = MathF.SinCos(c_CameraPitch);
            var s_Off = Turned(new Vec3 { y = c_CameraAway * s_Sin, z = -c_CameraAway * s_Cos });
            return new LinearTransform
            {
                right = Turned(new Vec3 { x = -1 }), up = Turned(new Vec3 { y = s_Cos, z = s_Sin }), forward = Turned(new Vec3 { y = s_Sin, z = -s_Cos }),
                trans = new Vec3 { x = p_At.trans.x + s_Off.x, y = p_At.trans.y + s_Off.y, z = p_At.trans.z + s_Off.z },
            };
        }

        /// <summary>How far a vehicle's camera is from it, in metres, and how steeply it looks down, in radians.</summary>
        private const float c_CameraAway = 14.5f, c_CameraPitch = 0.38f;

        /// <summary>
        /// The cameras the menu shows the vehicles by. It finds one by the name its point has, and the screen, dark until
        /// then, comes up as a camera takes over, as it does for the game's own.
        /// </summary>
        private List<IGameObjectData> Cameras(IEnumerable<(string Name, ILinearTransform At)> p_Vehicles, ISubWorldData p_World, Func<string, GUID> p_NewGuid, Func<DataContainerBase, ICtrRef<IDataContainer>> p_Local)
        {
            T Made<T>(T p_Object, string p_What, Realm p_Events) where T : IGameObjectData
            {
                ((DataContainerBase)(object)p_Object).InstanceId = new DataContainerId.Guid(p_NewGuid($"camera/{p_What}"));
                (p_Object.IsEventConnectionTarget, p_Object.IsPropertyConnectionTarget) = ((sbyte)p_Events, (sbyte)Realm.Realm_None);
                return p_Object;
            }
            void Connect(IGameObjectData p_From, string p_Event, IGameObjectData p_To, string p_Does) => p_World.EventConnections.Add(Types.CreateEmpty<IEventConnection>(p_New =>
            {
                p_New.Source = p_Local((DataContainerBase)p_From);
                p_New.Target = p_Local((DataContainerBase)p_To);
                p_New.SourceEvent = Types.CreateEmpty<IEventSpec>(p_EventSpec => p_EventSpec.Id = Name(p_Event));
                p_New.TargetEvent = Types.CreateEmpty<IEventSpec>(p_EventSpec => p_EventSpec.Id = Name(p_Does));
                p_New.TargetType = EventConnectionTargetType.EventConnectionTargetType_Client;
            }));

            var s_Cut = Made(Types.CreateEmpty<IFadeEntityData>(p_New => p_New.FadeScreen = true), "cut", Realm.Realm_Client);
            var s_Show = Made(Types.CreateEmpty<IFadeEntityData>(p_New => { p_New.FadeScreen = true; p_New.FadeTime = 0.25f; }), "show", Realm.Realm_Client);
            var s_Menu = Made(Types.CreateEmpty<IFadeEntityData>(p_New =>
            {
                p_New.FadeUI = true;
                p_New.FadeRumble = true;
                p_New.FadeAudio = true;
                p_New.FadeMovie = true;
                p_New.FadeTime = 0.5f;
            }), "menu", Realm.Realm_Client);
            var s_Once = Made(Types.CreateEmpty<IEventGateEntityData>(p_New => { p_New.Realm = Realm.Realm_Client; p_New.Default = true; }), "once", Realm.Realm_Client);
            Connect(s_Cut, "OnDone", s_Show, "FadeIn");
            Connect(s_Once, "Out", s_Menu, "FadeIn");
            Connect(s_Menu, "OnDone", s_Once, "Close");
            var s_Made = new List<IGameObjectData> { s_Cut, s_Show, s_Menu, s_Once };
            foreach (var (s_Name, s_At) in p_Vehicles)
            {
                var s_Camera = Made(Types.CreateEmpty<ICameraEntityData>(p_New =>
                {
                    p_New.NameId = s_Name;
                    p_New.Transform = Behind(s_At);
                    p_New.Priority = 1;
                    p_New.Enabled = true;
                }), s_Name, Realm.Realm_None);
                Connect(s_Camera, "OnTakeControl", s_Cut, "FadeOut");
                Connect(s_Camera, "OnTakeControl", s_Once, "In");
                s_Made.Add(s_Camera);
            }
            return s_Made;
        }

        private readonly Dictionary<GUID, List<(string Name, string Kind)>> m_Theirs = new();

        /// <summary>The vehicles a source's prefab spawns, one a faction: it loads each from a bundle of its own.</summary>
        private List<(string Name, string Kind)> Theirs(GUID p_Prefab, int p_Depth)
        {
            if (m_Theirs.TryGetValue(p_Prefab, out var s_Known))
                return s_Known;

            var s_Found = m_Theirs[p_Prefab] = [];
            if (Open(p_SourceGame, p_Prefab) is not { } s_Partition || !s_Partition.PrimaryInstance.GetType().Name.EndsWith("PrefabBlueprint", StringComparison.Ordinal))
                return s_Found;

            foreach (var s_Instance in s_Partition.Instances)
            {
                if (Field(s_Instance, "Collection") is CtrRefBase s_Collection && !s_Collection.IsNull() && LevelComposer.Find(p_SourceGame, s_Partition, s_Collection) is { } s_Bundles)
                    s_Found.AddRange(Items(s_Bundles, "Bundles").SelectMany(p_B => InBundle((string)Field(p_B, "Name")!)));
                else if (p_Depth < 2 && s_Instance.GetType().Name == "ReferenceObjectData" && Field(s_Instance, "Blueprint") is CtrRefBase s_Inner && !s_Inner.IsNull())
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
        private static string? KindOf(DatabasePartitionBase p_Partition) => p_Partition.Instances.FirstOrDefault(p_I => p_I.GetType().Name == "VehicleEntityData") is { } s_Vehicle
            && Field(s_Vehicle, "HudData") is { } s_Hud ? Field(s_Hud, "MinimapIcon")?.ToString() : null;

        private static string Last(string p_Name) => p_Name[(p_Name.LastIndexOf('/') + 1)..].ToLowerInvariant();

        /// <summary>Where a source's sequence takes a setup: its last place, after how many seconds, and the event of the mode's interface that starts it.</summary>
        private sealed record Move(Vec3 To, float Seconds, int Event);

        private static int Name(string p_Name) => unchecked((int)RimeLib.Frostbite.Utils.HashQuick(p_Name));

        /// <summary>The sequence that moves a setup of the source, which feeds its place, maybe over the network; null for a setup that stays.</summary>
        private Move? MoveOf(DatabasePartitionBase p_Mode, Placed p_Setup)
        {
            var s_World = p_Mode.PrimaryInstance;
            var s_Interface = InterfaceRef(s_World);
            // What feeds a field of an object, and the field it comes from.
            (CtrRefBase Ref, DataContainerBase Object, int Field)? Feeder(CtrRefBase p_Target, string p_Field) => Items(s_World, "PropertyConnections")
                .Where(p_C => (int)Field(p_C, "TargetFieldId")! == Name(p_Field) && SameRef((CtrRefBase)Field(p_C, "Target")!, p_Target))
                .Select(p_C => (Ref: (CtrRefBase)Field(p_C, "Source")!, Field: (int)Field(p_C, "SourceFieldId")!)).Where(p_F => s_Interface == null || !SameRef(p_F.Ref, s_Interface))
                .Select(p_F => ((CtrRefBase, DataContainerBase, int)?)(LevelComposer.Find(p_SourceGame, p_Mode, p_F.Ref) is { } s_Object ? (p_F.Ref, s_Object, p_F.Field) : null)).FirstOrDefault(p_F => p_F != null);

            var s_From = Feeder(RefTo(p_SourceGame, p_Mode, p_Setup.Setup), "BlueprintTransform");
            if (s_From?.Object.GetType().Name is "SyncedTransformEntityData" or "TransformEntityData")
                s_From = Feeder(s_From.Value.Ref, "In");
            if (s_From is not { } s_Sequence || s_Sequence.Object.GetType().Name != "SequenceEntityData" || Open(p_SourceGame, s_Sequence.Ref.PartitionGuid) is not { } s_Partition)
                return null;

            var s_Tracks = Items(s_Sequence.Object, "PropertyTracks").Select(p_T => LevelComposer.Find(p_SourceGame, s_Partition, (CtrRefBase)p_T)).OfType<DataContainerBase>()
                .Where(p_T => Field(p_T, "TransformPart") != null && (int)Field(p_T, "Id")! == s_Sequence.Field).ToList();
            float? Last(string p_Part) => s_Tracks.Find(p_T => Field(p_T, "TransformPart")!.ToString() == "TransformPart_" + p_Part) is { } s_Track ? LastKey(s_Track) : null;
            if (Last("TranslationX") is not { } s_X || Last("TranslationY") is not { } s_Y || Last("TranslationZ") is not { } s_Z || Trigger(p_Mode, s_Sequence.Ref, Name("Start"), 0) is not { } s_Event)
                return null;

            return new Move(new Vec3 { x = s_X, y = s_Y, z = s_Z }, Convert.ToSingle(Field(s_Sequence.Object, "SequenceLength")) / 1000, s_Event);
        }

        /// <summary>The value a track ends with: its keys are a run of its resource's, each a time, a value and the tangents.</summary>
        private float? LastKey(DataContainerBase p_Track)
        {
            const int c_KeySize = 24;
            var s_Last = (Convert.ToInt32(Field(p_Track, "KeyStartIndex")) + Convert.ToInt32(Field(p_Track, "KeyCount")) - 1) * c_KeySize;
            if (Field(p_Track, "Resource") is not ResourceRef s_Ref || !p_SourceGame.TryGetResource(s_Ref, out var s_Resource))
                return null;
            var s_Data = s_Resource.FirstVariant.ReadAll();
            return s_Last >= 0 && s_Last + c_KeySize <= s_Data.Length ? BitConverter.ToSingle(s_Data, s_Last + 4) : null;
        }

        /// <summary>The event of the mode's interface that sends an object an event, by itself or by turning a switch.</summary>
        private int? Trigger(DatabasePartitionBase p_Mode, CtrRefBase p_Target, int p_Event, int p_Depth)
        {
            if (p_Depth > 4)
                return null;

            var s_Interface = InterfaceRef(p_Mode.PrimaryInstance);
            foreach (var s_Connection in Items(p_Mode.PrimaryInstance, "EventConnections").Where(p_C => EventOf(p_C, "TargetEvent") == p_Event && SameRef((CtrRefBase)Field(p_C, "Target")!, p_Target)))
            {
                var (s_Source, s_Event) = ((CtrRefBase)Field(s_Connection, "Source")!, EventOf(s_Connection, "SourceEvent"));
                if (s_Interface != null && SameRef(s_Source, s_Interface))
                    return s_Event;
                if (LevelComposer.Find(p_SourceGame, p_Mode, s_Source)?.GetType().Name is "SyncedBoolEntityData" or "BoolEntityData"
                    && (s_Event == Name("OnTrue") ? "SetTrue" : s_Event == Name("OnFalse") ? "SetFalse" : null) is { } s_Turn && Trigger(p_Mode, s_Source, Name(s_Turn), p_Depth + 1) is { } s_First)
                    return s_First;
            }
            return null;
        }

        /// <summary>
        /// Gives a flag the source moves a second one where it ends up: this engine's flags stay where they are created, but
        /// come and go as they are enabled. The first goes when the move starts, the second comes, no one's, when it is over.
        /// </summary>
        private List<IGameObjectData> Follow(ModePlan p_Plan, ISubWorldData p_World, IInterfaceDescriptorData p_Interface, Dictionary<Role, IReferenceObjectData> p_Setups,
            Func<CtrRefBase, DataContainerBase?> p_Linked, Func<string, GUID> p_NewGuid, Func<DataContainerBase, ICtrRef<IDataContainer>> p_Local)
        {
            var s_Added = new List<IGameObjectData>();
            foreach (var (s_Role, s_Source) in p_Plan.Setups)
            {
                if (s_Source == null || IsBase(s_Role) || MoveOf(p_Plan.SourceMode, s_Source) is not { } s_Move)
                    continue;

                var s_Key = $"{s_Role.Blueprint}/{s_Role.Which}";
                var s_First = p_Setups[s_Role];
                var s_At = s_First.BlueprintTransform;
                var s_Second = Types.CreateEmpty<IReferenceObjectData>(p_New =>
                {
                    ((DataContainerBase)p_New).InstanceId = new DataContainerId.Guid(p_NewGuid($"moved/{s_Key}"));
                    p_New.Blueprint = s_First.Blueprint;
                    p_New.ObjectVariation = s_First.ObjectVariation;
                    p_New.StreamRealm = s_First.StreamRealm;
                    p_New.CastSunShadowEnable = s_First.CastSunShadowEnable;
                    p_New.IsEventConnectionTarget = s_First.IsEventConnectionTarget;
                    p_New.IsPropertyConnectionTarget = s_First.IsPropertyConnectionTarget;
                    p_New.BlueprintTransform = new LinearTransform { right = s_At.right, up = s_At.up, forward = s_At.forward, trans = s_Move.To };
                });

                var s_Ours = p_Local((DataContainerBase)s_First);
                ICtrRef<IDataContainer> Moved(ICtrRef<IDataContainer> p_Ref) => SameRef((CtrRefBase)p_Ref, (CtrRefBase)s_Ours) ? p_Local((DataContainerBase)s_Second) : p_Ref;
                bool Joins(CtrRefBase p_From, CtrRefBase p_To) => SameRef(p_From, (CtrRefBase)s_Ours) || SameRef(p_To, (CtrRefBase)s_Ours);
                static float Far(IVec3 p_A, IVec3 p_B) => (p_A.x - p_B.x) * (p_A.x - p_B.x) + (p_A.y - p_B.y) * (p_A.y - p_B.y) + (p_A.z - p_B.z) * (p_A.z - p_B.z);
                // Where players spawn at the first place may be gone with it.
                bool Reaches(ILinkConnection p_Link) => p_Linked((CtrRefBase)p_Link.Target) is not IAlternateSpawnEntityData s_Spawn || Far(s_Spawn.Transform.trans, s_Move.To) < Far(s_Spawn.Transform.trans, s_At.trans);
                p_World.PropertyConnections.AddRange(p_World.PropertyConnections.Where(p_C => Joins((CtrRefBase)p_C.Source, (CtrRefBase)p_C.Target)).Select(p_C => Types.CreateEmpty<IPropertyConnection>(p_New =>
                {
                    p_New.Source = Moved(p_C.Source);
                    p_New.Target = Moved(p_C.Target);
                    p_New.SourceFieldId = p_C.SourceFieldId;
                    p_New.TargetFieldId = p_C.TargetFieldId;
                })).ToList());
                p_World.EventConnections.AddRange(p_World.EventConnections.Where(p_C => Joins((CtrRefBase)p_C.Source, (CtrRefBase)p_C.Target)).Select(p_C => Types.CreateEmpty<IEventConnection>(p_New =>
                {
                    p_New.Source = Moved(p_C.Source);
                    p_New.Target = Moved(p_C.Target);
                    p_New.SourceEvent = p_C.SourceEvent;
                    p_New.TargetEvent = p_C.TargetEvent;
                    p_New.TargetType = p_C.TargetType;
                })).ToList());
                p_World.LinkConnections.AddRange(p_World.LinkConnections.Where(p_L => Joins((CtrRefBase)p_L.Source, (CtrRefBase)p_L.Target) && Reaches(p_L)).Select(p_L => Types.CreateEmpty<ILinkConnection>(p_New =>
                {
                    p_New.Source = Moved(p_L.Source);
                    p_New.Target = Moved(p_L.Target);
                    p_New.SourceFieldId = p_L.SourceFieldId;
                    p_New.TargetFieldId = p_L.TargetFieldId;
                })).ToList());

                ISyncedBoolEntityData Switch(string p_Name, IReferenceObjectData p_Of, bool p_On)
                {
                    var s_Switch = Types.CreateEmpty<ISyncedBoolEntityData>(p_New =>
                    {
                        ((DataContainerBase)p_New).InstanceId = new DataContainerId.Guid(p_NewGuid($"{p_Name}/{s_Key}"));
                        p_New.In = p_On;
                        p_New.IsEventConnectionTarget = (sbyte)Realm.Realm_Server;
                        p_New.IsPropertyConnectionTarget = (sbyte)Realm.Realm_None;
                    });
                    p_World.PropertyConnections.Add(Types.CreateEmpty<IPropertyConnection>(p_New =>
                    {
                        p_New.Source = p_Local((DataContainerBase)s_Switch);
                        p_New.Target = p_Local((DataContainerBase)p_Of);
                        p_New.SourceFieldId = Name("Out");
                        p_New.TargetFieldId = Name("Enabled");
                    }));
                    return s_Switch;
                }
                void Send(DataContainerBase p_From, int p_Event, DataContainerBase p_To, string p_As) => p_World.EventConnections.Add(Types.CreateEmpty<IEventConnection>(p_New =>
                {
                    p_New.Source = p_Local(p_From);
                    p_New.Target = p_Local(p_To);
                    p_New.SourceEvent = Types.CreateEmpty<IEventSpec>(p_EventSpec => p_EventSpec.Id = p_Event);
                    p_New.TargetEvent = Types.CreateEmpty<IEventSpec>(p_EventSpec => p_EventSpec.Id = Name(p_As));
                    p_New.TargetType = EventConnectionTargetType.EventConnectionTargetType_Server;
                }));

                var (s_Before, s_After) = (Switch("before", s_First, true), Switch("after", s_Second, false));
                var s_Delay = Types.CreateEmpty<IDelayEntityData>(p_New =>
                {
                    ((DataContainerBase)p_New).InstanceId = new DataContainerId.Guid(p_NewGuid($"delay/{s_Key}"));
                    p_New.Delay = s_Move.Seconds;
                    p_New.Realm = Realm.Realm_Server;
                    p_New.RunOnce = true;
                    p_New.IsEventConnectionTarget = (sbyte)Realm.Realm_Server;
                    p_New.IsPropertyConnectionTarget = (sbyte)Realm.Realm_None;
                });
                Send((DataContainerBase)p_Interface, s_Move.Event, (DataContainerBase)s_Before, "SetFalse");
                Send((DataContainerBase)p_Interface, s_Move.Event, (DataContainerBase)s_Delay, "In");
                Send((DataContainerBase)s_Delay, Name("Out"), (DataContainerBase)s_After, "SetTrue");
                // Without this the engine does not pass the level's events on to the interface.
                p_World.InterfaceHasConnections = true;
                if (p_Interface.InputEvents.All(p_E => p_E.Id != s_Move.Event))
                    p_Interface.InputEvents.Add(Types.CreateEmpty<IDynamicEvent>(p_New => p_New.Id = s_Move.Event));
                s_Added.AddRange([s_Second, s_Before, s_After, s_Delay]);
                p_Log.WriteLine($"MOVED {s_Key} to ({s_Move.To.x:0}, {s_Move.To.y:0}, {s_Move.To.z:0}) {s_Move.Seconds:0.#} s after event {s_Move.Event}");
            }
            return s_Added;
        }

        /// <summary>How far a vehicle reaches below its origin. The source has its places on the ground, and a helicopter's origin is in its middle: put there, it would spawn in the ground and break.</summary>
        private float Below(Vehicle p_Vehicle, Func<string, float?> p_Lowest) =>
            Parse(p_Game, p_Vehicle.Partition)?.Instances.OfType<IVehicleEntityData>().FirstOrDefault() is { } s_Data && !s_Data.Mesh.IsNull() && Open(p_Game, s_Data.Mesh.PartitionGuid) is { } s_Mesh
                ? System.Math.Max(0, -(p_Lowest(s_Mesh.Name.ToLowerInvariant()) ?? 0)) : 0;

        public DatabasePartitionBase Build(string p_Name, ModePlan p_Plan, IReadOnlyList<DatabasePartitionBase> p_Parts, Func<string, float?> p_Lowest, IReadOnlyDictionary<string, float> p_Raise)
        {
            var s_PartitionGuid = PartitionConversion.Derived(Prefab(p_Plan.Mode.Blueprint).PartitionGuid, p_Name);
            GUID NewGuid(string p_Key) => PartitionConversion.Derived(s_PartitionGuid, p_Key);
            SharedRef<T> Local<T>(DataContainerBase p_Instance) where T : class => new(s_PartitionGuid, p_Instance.InstanceId);

            var s_World = Types.CreateEmpty<ISubWorldData>(p_New =>
            {
                p_New.Name = p_Name;
                ((DataContainerBase)p_New).InstanceId = new DataContainerId.Guid(NewGuid("world"));
                p_New.IsWin32SubLevel = true;
                p_New.NeedNetworkId = true;
            });
            var s_Interface = Types.CreateEmpty<IInterfaceDescriptorData>(p_New => ((DataContainerBase)p_New).InstanceId = new DataContainerId.Guid(NewGuid("interface")));
            s_World.Descriptor = Local<IInterfaceDescriptorData>((DataContainerBase)s_Interface);

            // The setups, each as the first level that has it does but for its place.
            var s_Setups = new Dictionary<Role, IReferenceObjectData>();
            foreach (var (s_Role, s_Source) in p_Plan.Setups)
            {
                var s_Setup = p_Plan.Worlds.SelectMany(p_W => p_W.Setups.Values).First(p_S => p_S.Role == s_Role).Object;
                ((DataContainerBase)s_Setup).InstanceId = new DataContainerId.Guid(NewGuid($"setup/{s_Role.Blueprint}/{s_Role.Which}"));
                s_Setups[s_Role] = s_Setup;
                p_Log.WriteLine($"SETUP {s_Role.Blueprint} ({s_Role.Which}){(s_Source == null ? "" : $" is the source's {s_Source.Blueprint}")}");
            }

            // How they are wired: what most of the levels that have both do.
            var s_Wired = p_Plan.Worlds.Select(p_W => (World: p_W, Roles: p_W.Setups.Where(p_S => s_Setups.ContainsKey(p_S.Value.Role)).ToDictionary(p_S => p_S.Key, p_S => p_S.Value.Role))).ToList();
            List<T> Usual<T>(Func<World, Dictionary<string, Role>, IEnumerable<((Role From, int FromField, Role To, int ToField) Wire, T Connection)>> p_Of) => s_Wired
                .SelectMany(p_W => p_Of(p_W.World, p_W.Roles).DistinctBy(p_C => p_C.Wire)).GroupBy(p_C => p_C.Wire)
                .Where(p_G => p_G.Count() * 2 > s_Wired.Count(p_W => p_W.Roles.ContainsValue(p_G.Key.From) && p_W.Roles.ContainsValue(p_G.Key.To)))
                .OrderBy(p_G => p_G.Key.From.ToString(), StringComparer.Ordinal).ThenBy(p_G => p_G.Key.FromField)
                .ThenBy(p_G => p_G.Key.To.ToString(), StringComparer.Ordinal).ThenBy(p_G => p_G.Key.ToField).Select(p_G => p_G.First().Connection).ToList();
            s_World.PropertyConnections = Usual((p_World, p_Roles) => p_World.Data.PropertyConnections.Where(p_C => p_Roles.ContainsKey(Key((CtrRefBase)p_C.Source)) && p_Roles.ContainsKey(Key((CtrRefBase)p_C.Target)))
                .Select(p_C => ((p_Roles[Key((CtrRefBase)p_C.Source)], p_C.SourceFieldId, p_Roles[Key((CtrRefBase)p_C.Target)], p_C.TargetFieldId), Types.CreateEmpty<IPropertyConnection>(p_New =>
                {
                    p_New.Source = Local<IDataContainer>((DataContainerBase)s_Setups[p_Roles[Key((CtrRefBase)p_C.Source)]]);
                    p_New.Target = Local<IDataContainer>((DataContainerBase)s_Setups[p_Roles[Key((CtrRefBase)p_C.Target)]]);
                    p_New.SourceFieldId = p_C.SourceFieldId;
                    p_New.TargetFieldId = p_C.TargetFieldId;
                }))));
            s_World.EventConnections = Usual((p_World, p_Roles) => p_World.Data.EventConnections.Where(p_C => p_Roles.ContainsKey(Key((CtrRefBase)p_C.Source)) && p_Roles.ContainsKey(Key((CtrRefBase)p_C.Target)))
                .Select(p_C => ((p_Roles[Key((CtrRefBase)p_C.Source)], p_C.SourceEvent.Id, p_Roles[Key((CtrRefBase)p_C.Target)], p_C.TargetEvent.Id), Types.CreateEmpty<IEventConnection>(p_New =>
                {
                    p_New.Source = Local<IDataContainer>((DataContainerBase)s_Setups[p_Roles[Key((CtrRefBase)p_C.Source)]]);
                    p_New.Target = Local<IDataContainer>((DataContainerBase)s_Setups[p_Roles[Key((CtrRefBase)p_C.Target)]]);
                    p_New.SourceEvent = p_C.SourceEvent;
                    p_New.TargetEvent = p_C.TargetEvent;
                    p_New.TargetType = p_C.TargetType;
                }))));

            var s_PartObjects = p_Parts.SelectMany(p_P => p_P.Instances.Select(p_I => (Key: Key(p_P.PartitionGuid, p_I.InstanceId), Instance: p_I))).ToDictionary(p_O => p_O.Key, p_O => p_O.Instance);
            // The source's own spawners are none here: the vehicles take their place.
            List<DataContainerBase> Converted(IEnumerable<CtrRefBase> p_Refs) => p_Refs.Where(p_R => !p_Plan.Spawners.Contains(Key(Normalized(p_R)))).Select(p_R => s_PartObjects.GetValueOrDefault(Key(Normalized(p_R)))).OfType<DataContainerBase>().Distinct().ToList();

            var s_Linked = new List<DataContainerBase>();
            void Link(Role p_Role, int p_Field, IReadOnlyCollection<DataContainerBase> p_Targets)
            {
                p_Log.WriteLine($"LINK {p_Role.Blueprint} ({p_Role.Which}) {p_Field}: {p_Targets.Count} object(s)");
                s_World.LinkConnections.AddRange(p_Targets.Select(p_T => Types.CreateEmpty<ILinkConnection>(p_New => { p_New.Source = Local<IDataContainer>((DataContainerBase)s_Setups[p_Role]); p_New.Target = new SharedRef<IDataContainer>(Part(p_Parts, p_T).PartitionGuid, p_T.InstanceId); p_New.SourceFieldId = p_Field; })));
                s_Linked.AddRange(p_Targets);
            }
            foreach (var (s_Role, s_Source) in p_Plan.Setups.Where(p_S => p_S.Source != null))
            foreach (var (s_Field, s_Targets) in s_Source!.Links.Where(p_L => LinksOf(s_Role.Blueprint).Contains(p_L.Key)).OrderBy(p_L => p_L.Key))
                Link(s_Role, s_Field, Converted(s_Targets));

            // The areas the mode has for each team, which no flag links: each keeps the other's base out.
            var s_Owned = p_Plan.Placed.SelectMany(p_P => p_P.Links.Values.SelectMany(p_L => p_L)).Select(p_R => Key(Normalized(p_R))).ToHashSet();
            var s_Areas = Converted(p_Plan.Outer.Values.SelectMany(p_T => p_T).Where(p_T => !s_Owned.Contains(Key(Normalized(p_T))))).OfType<IVolumeVectorShapeData>().ToList();
            var s_Bases = p_Plan.Setups.Where(p_S => IsBase(p_S.Role)).ToList();
            foreach (var s_Field in p_Plan.Worlds.SelectMany(p_W => p_W.Data.LinkConnections.Where(p_L => p_W.Setups.GetValueOrDefault(Key((CtrRefBase)p_L.Source)).Role == p_Plan.Mode)
                             .Select(p_L => (p_L.SourceFieldId, Shape: p_W.Objects.GetValueOrDefault(Key((CtrRefBase)p_L.Target)).Object as IVolumeVectorShapeData)).Where(p_L => p_L.Shape != null)
                             .Select(p_L => (p_L.SourceFieldId, Out: p_W.Setups.Values.Where(p_S => s_Bases.Exists(p_B => p_B.Role == p_S.Role) && !Holds(p_L.Shape!, p_S.Object.BlueprintTransform.trans)).Select(p_S => p_S.Role).ToList())))
                         .Where(p_L => p_L.Out.Count == 1).GroupBy(p_L => p_L.SourceFieldId).OrderBy(p_G => p_G.Key))
            {
                var s_Out = s_Field.GroupBy(p_L => p_L.Out[0]).OrderByDescending(p_G => p_G.Count()).First().Key;
                if (s_Areas.Find(p_S => !Holds(p_S, s_Bases.Find(p_B => p_B.Role == s_Out).Source!.Frame.trans)) is { } s_Area)
                    Link(p_Plan.Mode, s_Field.Key, [(DataContainerBase)s_Area]);
            }

            // Only now, as the areas go by where the levels have them.
            foreach (var (s_Role, s_Source) in p_Plan.Setups)
                s_Setups[s_Role].BlueprintTransform = s_Source?.Frame ?? Identity();
            foreach (var (s_Flag, s_By) in p_Raise)
            {
                // A flag is told by its letter's texts.
                var s_Raised = s_Setups.Where(p_S => p_S.Key.Which.Split('|').All(p_T => p_T.EndsWith($"_{s_Flag}\"", StringComparison.OrdinalIgnoreCase))).Select(p_S => p_S.Value).ToList();
                if (s_Raised.Count != 1)
                    throw new InvalidDataException($"The mode has no flag '{s_Flag}' to raise.");
                s_Raised[0].BlueprintTransform.trans.y += s_By;
                p_Log.WriteLine($"RAISED flag {s_Flag} by {s_By:0.00}");
            }
            Feed(p_Plan, s_World, s_Interface, s_Setups, s_Wired.Select(p_W => (p_W.World, p_W.Roles)).ToList(), Local<IDataContainer>);

            var (s_Vehicles, s_Deploys, s_Views) = (new List<IReferenceObjectData>(), new List<IGameObjectData>(), new List<(string Name, ILinearTransform At)>());
            foreach (var s_Place in p_Plan.Vehicles)
            {
                var s_Ref = s_Place.Vehicle.Spawn.Ref;
                var s_Spawn = (IVehicleSpawnReferenceObjectData)LevelComposer.Find(p_Game, Prefab(p_Plan.Mode.Blueprint), s_Ref)!;
                ((DataContainerBase)s_Spawn).InstanceId = new DataContainerId.Guid(NewGuid($"vehicle/{s_Place.Key}"));
                (s_Spawn.BlueprintTransform, s_Spawn.Team, s_Spawn.ObjectVariation, s_Spawn.Excluded) = (s_Place.At, s_Place.Team, new SharedRef<IObjectVariation>(), false);
                (s_Spawn.Enabled, s_Spawn.AutoSpawn, s_Spawn.InitialAutoSpawn, s_Spawn.MaxCount, s_Spawn.MaxCountSimultaneously) = (true, true, true, 0, 1);
                var s_Below = Below(s_Place.Vehicle, p_Lowest);
                s_Spawn.BlueprintTransform.trans.y += s_Below;
                // The spawns for both teams are at the same place of a flag: each is only its own team's.
                s_Spawn.LockedTeam = s_Place.Links.Count > 0;
                // A team's own the other could not take.
                s_Spawn.SetTeamOnSpawn = false;
                s_Spawn.UseAsSpawnPoint = s_Place.Team == TeamId.TeamNeutral;
                s_Vehicles.Add(s_Spawn);
                if (s_Place.Team != TeamId.TeamNeutral)
                {
                    var s_Camera = $"_{s_Place.Vehicle.Name}{s_Views.Count}";
                    s_Views.Add((s_Camera, s_Spawn.BlueprintTransform));
                    var (s_Free, s_Point) = Deploy(s_Place, s_Camera, s_Spawn.BlueprintTransform, NewGuid);
                    s_Deploys.AddRange([s_Free, s_Point]);
                    s_World.LinkConnections.Add(Types.CreateEmpty<ILinkConnection>(p_New => { p_New.Source = Local<IDataContainer>((DataContainerBase)s_Point); p_New.Target = Local<IDataContainer>((DataContainerBase)s_Spawn); p_New.SourceFieldId = Name("Vehicle"); }));
                    void Set(DataContainerBase p_From, string p_Out, DataContainerBase p_To, string p_In) => s_World.PropertyConnections.Add(Types.CreateEmpty<IPropertyConnection>(p_New =>
                    {
                        p_New.Source = Local<IDataContainer>(p_From);
                        p_New.Target = Local<IDataContainer>(p_To);
                        p_New.SourceFieldId = Name(p_Out);
                        p_New.TargetFieldId = Name(p_In);
                    }));
                    Set((DataContainerBase)s_Spawn, "VehicleIsNear", (DataContainerBase)s_Free, "In1");
                    Set((DataContainerBase)s_Spawn, "HaveAvailableSeat", (DataContainerBase)s_Free, "In2");
                    Set((DataContainerBase)s_Free, "Out", (DataContainerBase)s_Point, "Enabled");
                    p_Log.WriteLine($"DEPLOY into {s_Place.Vehicle.Name} of {s_Place.Team}: '{s_Point.LocationTextSid}'");
                }
                s_World.LinkConnections.AddRange(s_Place.Links.Select(p_L => Types.CreateEmpty<ILinkConnection>(p_New => { p_New.Source = Local<IDataContainer>((DataContainerBase)s_Setups[p_L.Role]); p_New.Target = Local<IDataContainer>((DataContainerBase)s_Spawn); p_New.SourceFieldId = p_L.Field; })));
                p_Log.WriteLine($"VEHICLE {s_Place.Vehicle.Partition} for {s_Place.Team} at ({s_Place.At.trans.x:0}, {s_Place.At.trans.y:0}, {s_Place.At.trans.z:0}) raised by {s_Below:0.00}, linked from {(s_Place.Links.Count == 0 ? "nothing" : string.Join(", ", s_Place.Links.Select(p_L => $"{Last(p_L.Role.Blueprint)} {p_L.Role.Which}")))}");
            }

            if (s_Views.Count > 0)
                s_Deploys.AddRange(Cameras(s_Views, s_World, NewGuid, Local<IDataContainer>));

            // Each is copied from a level that may connect it to less: what is marked as no target is not found by what targets it.
            var s_Reached = s_World.LinkConnections.Select(p_L => (CtrRefBase)p_L.Target).Concat(s_World.EventConnections.Select(p_C => (CtrRefBase)p_C.Target)).Select(Key).ToHashSet();
            var s_Fed = s_World.PropertyConnections.Select(p_C => Key((CtrRefBase)p_C.Target)).ToHashSet();
            foreach (var s_Object in s_Setups.Values.Concat(s_Vehicles))
            {
                var s_Key = Key(s_PartitionGuid, ((DataContainerBase)s_Object).InstanceId);
                if (s_Reached.Contains(s_Key) && s_Object.IsEventConnectionTarget == (sbyte)Realm.Realm_None)
                    s_Object.IsEventConnectionTarget = (sbyte)Realm.Realm_ClientAndServer;
                if (s_Fed.Contains(s_Key) && s_Object.IsPropertyConnectionTarget == (sbyte)Realm.Realm_None)
                    s_Object.IsPropertyConnectionTarget = (sbyte)Realm.Realm_ClientAndServer;
            }

            var s_Moved = Follow(p_Plan, s_World, s_Interface, s_Setups, p_R => s_PartObjects.GetValueOrDefault(Key(Normalized(p_R))), NewGuid, Local<IDataContainer>);

            // A world part reference per partition of linked objects, so the sub-world creates them.
            var s_Objects = s_Linked.Select(p_O => Part(p_Parts, p_O)).Distinct().Select(p_P => (IGameObjectData)Types.CreateEmpty<IWorldPartReferenceObjectData>(p_New =>
            {
                ((DataContainerBase)p_New).InstanceId = new DataContainerId.Guid(NewGuid($"part/{p_P.Name}"));
                p_New.Blueprint = new SharedRef<IBlueprint>(p_P.PartitionGuid, p_P.PrimaryInstance.InstanceId);
                p_New.BlueprintTransform = Identity();
                p_New.CastSunShadowEnable = true;
                p_New.IsEventConnectionTarget = 3;
                p_New.IsPropertyConnectionTarget = 3;
            })).Concat(s_Setups.Values).Concat(s_Vehicles).Concat(s_Deploys).Concat(s_Moved).ToList();
            for (var i = 0; i < s_Objects.Count; ++i)
                s_Objects[i].IndexInBlueprint = (ushort)i;
            s_World.Objects.AddRange(s_Objects.Select(p_O => Local<IGameObjectData>((DataContainerBase)p_O)));

            return p_Composer.Library.CreatePartition(p_Name.ToLowerInvariant(), s_PartitionGuid, NewGuid("world"), [(DataContainerBase)s_World, (DataContainerBase)s_Interface, .. s_Objects.Cast<DataContainerBase>()]);
        }

        /// <summary>The text an object of the source's logic holds, as an interface would give it; null for any other object.</summary>
        private string? TextOf(CtrRefBase p_Ref) => Open(p_SourceGame, p_Ref.PartitionGuid) is { } s_Partition && LevelComposer.Find(p_SourceGame, s_Partition, p_Ref) is { } s_Text
            && s_Text.GetType().Name == "StringEntityData" && Field(s_Text, "DefaultString") is string { Length: > 0 } s_Value ? $"CString \"{s_Value}\"" : null;

        /// <summary>What the sub-world's interface gives the setups: the source's value for the same field, a camera's place, or what most levels give.</summary>
        private void Feed(ModePlan p_Plan, ISubWorldData p_World, IInterfaceDescriptorData p_Interface, Dictionary<Role, IReferenceObjectData> p_Setups, List<(World World, Dictionary<string, Role> Roles)> p_Wired,
            Func<DataContainerBase, ICtrRef<IDataContainer>> p_Local)
        {
            var s_ModeValues = InterfaceValues(p_Plan.SourceMode);
            var s_ModeInterface = InterfaceRef(p_Plan.SourceMode.PrimaryInstance);
            foreach (var (s_Role, s_Source) in p_Plan.Setups)
            {
                var s_Prefab = Prefab(s_Role.Blueprint);
                var s_Given = s_Source == null || s_ModeInterface == null ? new Dictionary<int, string>() : Items(p_Plan.SourceMode.PrimaryInstance, "PropertyConnections")
                    .Where(p_C => Key(Normalized((CtrRefBase)Field(p_C, "Target")!)) == Key(Normalized(RefTo(p_SourceGame, p_Plan.SourceMode, s_Source.Setup))))
                    .Select(p_C => (Field: (int)Field(p_C, "TargetFieldId")!, Own: !SameRef((CtrRefBase)Field(p_C, "Source")!, s_ModeInterface), Connection: p_C))
                    .Select(p_C => (p_C.Field, p_C.Own, Value: p_C.Own ? TextOf((CtrRefBase)Field(p_C.Connection, "Source")!) : s_ModeValues.GetValueOrDefault((int)Field(p_C.Connection, "SourceFieldId")!))).Where(p_C => p_C.Value != null)
                    // A flag may be named by its interface and by a text of the mode's logic, which is the one players see.
                    .OrderByDescending(p_C => p_C.Own).DistinctBy(p_C => p_C.Field).ToDictionary(p_C => p_C.Field, p_C => p_C.Value!);
                var s_Levels = p_Wired.Where(p_W => p_W.Roles.ContainsValue(s_Role)).ToList();
                var s_Usual = s_Levels.SelectMany(p_W => p_W.World.Data.PropertyConnections.Where(p_C => SameRef((CtrRefBase)p_C.Source, (CtrRefBase)p_W.World.Data.Descriptor) && p_W.Roles.TryGetValue(Key((CtrRefBase)p_C.Target), out var s_To) && s_To == s_Role)
                        .Select(p_C => (p_C.TargetFieldId, Value: p_W.World.Values.GetValueOrDefault(p_C.SourceFieldId) ?? "")).DistinctBy(p_C => p_C.TargetFieldId))
                    .GroupBy(p_C => p_C.TargetFieldId).Where(p_G => p_G.Count() * 2 > s_Levels.Count).ToDictionary(p_G => p_G.Key, p_G => p_G.GroupBy(p_C => p_C.Value).OrderByDescending(p_V => p_V.Count()).First().Key);

                // The cameras a player looks through who is to spawn there, one a team.
                var s_Cameras = Fed(p_Game, s_Prefab).Where(p_F => p_F.Object is ICameraEntityData).Select(p_F => (int)Field(p_F.Connection, "SourceFieldId")!).Where(s_Usual.ContainsKey).Distinct().Order().ToList();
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
                    p_Interface.Fields.Add(Types.CreateEmpty<IDataField>(p_New => { p_New.Id = s_Id; p_New.Value = s_Value; p_New.AccessType = FieldAccessType.FieldAccessType_Target; }));
                    p_World.PropertyConnections.Add(Types.CreateEmpty<IPropertyConnection>(p_New =>
                    {
                        p_New.Source = p_Local((DataContainerBase)p_Interface);
                        p_New.Target = p_Local((DataContainerBase)p_Setups[s_Role]);
                        p_New.SourceFieldId = s_Id;
                        p_New.TargetFieldId = s_Field;
                    }));
                    p_Log.WriteLine($"FIELD {s_Field} of {s_Role.Blueprint} ({s_Role.Which}): '{s_Value}'");
                }
            }
        }
    }
}
