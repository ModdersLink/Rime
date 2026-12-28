using System.Globalization;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization.Shared;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <summary>
/// Battlefield 3's game modes. The game's prefabs hold their logic, teams, score, UI and voices. A mode of a map is a sub-world
/// that gives these prefabs their settings and links them to spawns and areas of the map.
/// </summary>
public class LevelModes : ILevelModes
{
    private static readonly IContainerTypeResolver s_Types = GameTypes.Default(EngineType.Frostbite2_0);

    const string c_Components = "gameplay/level_setups/components/";
    const string c_Setups = "gameplay/level_setups/complete_setup/";

    // The links and fields of the prefabs. Those written as numbers have no known name.
    static readonly int s_CombatArea = Id("CombatAreaGeometry");
    static readonly int s_CombatAreaPicture = Id("VisualRepresentation");
    static readonly int s_BaseSpawns = Id("AlternativeSpawnPoints");
    const int c_FriendZones = 698556373;
    static readonly int s_SpawnLink = Id("Spawn");

    static readonly (int Spawn, int Spawns)[] s_TwoTeams = [(-1778952511, -1404628591), (63923224, -890967278)];

    static readonly Dictionary<string, (Func<double, double, LevelModeSetup> Start, Action<Map, LevelModeSetup> Build)> s_Modes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ConquestLarge0"] = ((p_Width, p_Length) => LevelModeSetup.WithFlags(p_Width, p_Length, 5, 300), (p_Map, p_Setup) => Conquest(p_Map, p_Setup, "conquestteamslarge")),
        ["ConquestSmall0"] = ((p_Width, p_Length) => LevelModeSetup.WithFlags(p_Width, p_Length, 3, 250), (p_Map, p_Setup) => Conquest(p_Map, p_Setup, "conquestteamssmall")),
        ["TeamDeathMatch0"] = (LevelModeSetup.WithZones, (p_Map, p_Setup) => Deathmatch(p_Map, p_Setup, "full_teamdeathmatch", -953859148, s_TwoTeams)),
        ["GunMaster0"] = (LevelModeSetup.WithZones, (p_Map, p_Setup) => Deathmatch(p_Map, p_Setup, "full_gunmaster", -953859148, s_TwoTeams)),
        ["SquadDeathMatch0"] = (LevelModeSetup.WithZones, (p_Map, p_Setup) => Deathmatch(p_Map, p_Setup, "full_squaddeathmatch_novehicles", 2102295583,
            [(-784098885, -1404628591), (-627497996, -890967278), (-280716104, 465180179), (-1268468718, 1475647380)])),
        ["RushLarge0"] = ((p_Width, p_Length) => LevelModeSetup.WithStages(p_Width, p_Length, 4, 75), (p_Map, p_Setup) => Rush(p_Map, p_Setup, false)),
        ["SquadRush0"] = ((p_Width, p_Length) => LevelModeSetup.WithStages(p_Width, p_Length, 2, 20), (p_Map, p_Setup) => Rush(p_Map, p_Setup, true)),
    };

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public LevelMode Build(string p_Map, string p_World, string p_Mode, double p_Width, double p_Length, double p_Ground, AssetReference p_AreaPicture, Func<string, DatabasePartitionBase> p_Open)
    {
        if (!s_Modes.TryGetValue(p_Mode, out var s_Mode))
            throw new BuildException(BuildError.InvalidInput, $"There is no game mode '{p_Mode}' for a new map. There are {string.Join(", ", s_Modes.Keys)}.", Field: "modes");

        var s_Setup = s_Mode.Start(System.Math.Min(p_Width, p_Length), System.Math.Max(p_Width, p_Length));
        if (p_Width > p_Length)
            s_Setup.Turn();

        var s_Map = new Map(p_Map, p_World, p_Mode, p_Ground, p_AreaPicture, p_Open);
        s_Mode.Build(s_Map, s_Setup);

        return s_Map.Finish();
    }

    static void Conquest(Map p_Map, LevelModeSetup p_Setup, string p_Teams)
    {
        const int c_AreaTeam1 = -1793770131;
        const int c_AreaTeam2 = -1793770130;
        const int c_PictureTeam1 = 768077347;
        const int c_PictureTeam2 = 768077344;
        const int c_TicketsTeam1 = 998329935;
        const int c_TicketsTeam2 = 998329932;

        // The name of a flag for each team, a text of the game. Its icon and the minimap show the text.
        const int c_FlagNameTeam1 = -1917953749;
        const int c_FlagNameTeam2 = -1917953752;

        // By flag, the cameras through which each team sees it on the spawn screen.
        int[][] s_Cameras =
        [
            [-859046986, -1620870938], [418496624, -964378725], [-264291758, 1771456954], [1603853985, -1582430560],
            [-820471404, -1904173158], [-820471404, -1904173158], [-820471404, -1904173158],
        ];

        var (s_Bases, s_Flags) = (p_Setup.Bases, p_Setup.Flags);
        var s_Logic = p_Map.Prefab("logic", "gameplay/gamemodes/conquest");
        p_Map.Prefab("teams", c_Components + p_Teams);
        p_Map.Area("area us", p_Setup.Area, s_Logic, c_AreaTeam1, c_PictureTeam1);
        p_Map.Area("area ru", p_Setup.Area, s_Logic, c_AreaTeam2, c_PictureTeam2);
        p_Map.Set(s_Logic, c_TicketsTeam1, p_Setup.Tickets);
        p_Map.Set(s_Logic, c_TicketsTeam2, p_Setup.Tickets);

        for (var i = 0; i < s_Bases.Length; i++)
        {
            p_Map.Group(i == 0 ? "base us" : "base ru", s_Bases[i].At, p_Group =>
            {
                var s_Base = p_Group.Prefab("base", c_Components + (i == 0 ? "capturepointprefab_hq_us_xp" : "capturepointprefab_hq_ru_xp"));
                p_Group.Set(s_Base, -1904173158, Map.Overview());
                p_Group.Spawns("spawn", s_Bases[i].Spawns, (s_Base, s_BaseSpawns));
            });
        }

        // A team that holds more than half of the flags makes the other lose tickets, which starts above 100.
        var s_Value = 100 / (s_Flags.Length / 2 + 1) + 1;
        for (var i = 0; i < s_Flags.Length; i++)
        {
            var s_Letter = (char)('A' + i);
            p_Map.Group($"flag {s_Letter}", s_Flags[i].At, p_Group =>
            {
                var s_Flag = p_Group.Prefab("flag", c_Components + "capturepointprefab_" + char.ToLowerInvariant(s_Letter));
                p_Group.Set(s_Flag, Id("AreaValue"), s_Value);
                p_Group.Set(s_Flag, Id("CaptureRadius"), (float)s_Flags[i].Radius);
                p_Group.Set(s_Flag, Id("LocationTextSid"), s_Letter.ToString());
                p_Group.Set(s_Flag, c_FlagNameTeam1, $"ID_H_US_{s_Letter}");
                p_Group.Set(s_Flag, c_FlagNameTeam2, $"ID_H_RU_{s_Letter}");
                foreach (var s_Camera in s_Cameras[i])
                    p_Group.Set(s_Flag, s_Camera, Map.Overview());
                p_Group.Spawns("spawn", s_Flags[i].Spawns, (s_Flag, 1751730141), (s_Flag, 1879290430));
            });
        }
    }

    /// <param name="p_Teams">By team, the field of its first spawn and the link to all of them.</param>
    static void Deathmatch(Map p_Map, LevelModeSetup p_Setup, string p_Prefab, int p_Camera, (int Spawn, int Spawns)[] p_Teams)
    {
        var s_Zones = p_Setup.Zones;
        var s_Logic = p_Map.Prefab("logic", c_Setups + p_Prefab);
        p_Map.Area("area", p_Setup.Area, s_Logic, s_CombatArea, s_CombatAreaPicture);
        p_Map.Set(s_Logic, p_Camera, p_Map.At([0, 0, 0], Map.Overview()));

        for (var i = 0; i < p_Teams.Length; i++)
            p_Map.Set(s_Logic, p_Teams[i].Spawn, p_Map.At(s_Zones[i].Spawns[0]));

        for (var i = 0; i < s_Zones.Length; i++)
        {
            p_Map.Link(s_Logic, c_FriendZones, p_Map.Shape($"zone {i + 1}", s_Zones[i].Corners));
            p_Map.Spawns($"zone {i + 1} spawn", s_Zones[i].Spawns, [..p_Teams.Select(p_Team => (s_Logic, p_Team.Spawns))]);
        }
    }

    static void Rush(Map p_Map, LevelModeSetup p_Setup, bool p_Squad)
    {
        (int StationA, int StationB, int AttackerArea, int AttackerPicture, int DefenderArea, int DefenderPicture, int AttackersActive, int DefendersActive)[] s_Steps =
        [
            (899162963, -1873377488, -364345660, -469454969, 214003652, 1157769991, 1362204031, 1378385663),
            (135508460, 1300424208, -216942297, -469454972, 77721383, 1157769988, 1362204028, 1378385660),
            (2103255131, 389154932, -1223928058, -469454971, -1508233082, 1157769989, 1362204029, 1378385661),
            (-1084077342, 595758028, -363018399, -469454974, -79647519, 1157769986, 1362204026, 1378385658),
            (297423601, -584385859, 1955227456, -469454973, -737120704, 1157769987, 1362204027, 1378385659),
        ];

        // Steps that are not played leave their stations where the prefab is.
        const double c_Below = 50;

        var s_Stages = p_Setup.Stages;
        var s_Logic = p_Map.Prefab("logic", c_Setups + "full_rush_level_v3", [0, 0, 0], -c_Below);
        p_Map.Set(s_Logic, Id("BaseCount"), s_Stages.Length);
        p_Map.Set(s_Logic, 1037616691, p_Setup.Tickets);
        p_Map.Set(s_Logic, -1787899064, p_Squad ? 5f : 2.5f);

        if (p_Squad)
            p_Map.Feed(p_Map.Add("squad rush", s_Types.CreateEmpty<IBoolEntityData>(p_New => { p_New.Realm = Realm.Realm_ClientAndServer; p_New.DefaultValue = true; })), Id("Value"), s_Logic, 842789575);

        for (var i = 0; i < s_Stages.Length; i++)
        {
            var (s_Stage, s_Step, s_Name) = (s_Stages[i], s_Steps[i], $"stage {i + 1}");
            foreach (var (s_Letter, s_Field, s_Place) in new[] { ("A", s_Step.StationA, s_Stage.Stations[0]), ("B", s_Step.StationB, s_Stage.Stations[1]) })
                p_Map.Set(s_Logic, s_Field, Map.Place(s_Place, c_Below), p_Map.Group($"{s_Name} station {s_Letter}", s_Place, _ => { }));

            p_Map.Area(s_Name + " attackers area", p_Setup.Area, s_Logic, s_Step.AttackerArea, s_Step.AttackerPicture);
            p_Map.Area(s_Name + " defenders area", p_Setup.Area, s_Logic, s_Step.DefenderArea, s_Step.DefenderPicture);

            RushSpawner(p_Map, s_Logic, s_Name + " attackers", s_Stage.Attackers, s_Step.AttackersActive, -1672568064, -477309074);
            RushSpawner(p_Map, s_Logic, s_Name + " defenders", s_Stage.Defenders, s_Step.DefendersActive, -1923891201, 667688558);
        }
    }

    static void RushSpawner(Map p_Map, ICtrRef<IDataContainer> p_Logic, string p_Name, double[][] p_Spawns, int p_IsActive, int p_Active, int p_Links)
    {
        var s_Spawner = p_Map.Prefab(p_Name, c_Setups + "rush_mainspawner_for_v3_prefab", p_Spawns[0]);
        var s_Active = p_Map.Add(p_Name + " active", s_Types.CreateEmpty<ISyncedBoolEntityData>());
        p_Map.Feed(p_Logic, p_IsActive, s_Active, Id("In"));
        p_Map.Feed(s_Active, Id("Out"), s_Spawner, p_Active);

        foreach (var s_Camera in new[] { 505337988, -1444155747 })
            p_Map.Set(s_Spawner, s_Camera, Map.Overview());
        foreach (var s_Marker in new[] { 1044685312, 1850230188 })
            p_Map.Set(s_Spawner, s_Marker, Map.Place([0, 0, 0], 2));

        p_Map.Spawns(p_Name + " spawn", p_Spawns, (s_Spawner, p_Links));
    }

    static int Id(string p_Name) => unchecked((int)RimeLib.Frostbite.Utils.HashQuick(p_Name));

    /// <summary>
    /// The sub-world of a mode, or a prefab in it, while it is filled. The prefabs exist for the editor, which shows and moves
    /// the objects that place one.
    /// </summary>
    sealed class Map
    {
        readonly string m_Map, m_World, m_Mode, m_Path;
        readonly double[] m_Origin;
        readonly double m_Ground;
        readonly AssetReference m_AreaPicture;
        readonly Func<string, DatabasePartitionBase> m_Open;
        readonly SortedSet<string> m_Prefabs;
        readonly List<DatabasePartitionBase> m_Own;

        readonly ISpatialPrefabBlueprint m_Blueprint;
        readonly IInterfaceDescriptorData m_Interface;
        readonly GUID m_Partition, m_Objects;
        readonly Dictionary<DataContainerId, IGameObjectData> m_Added = new();

        // The reference of the world part is the first object of the sub-world.
        int IndexOffset => m_Blueprint is ISubWorldData ? 1 : 0;

        public Map(string p_Map, string p_World, string p_Mode, double p_Ground, AssetReference p_AreaPicture, Func<string, DatabasePartitionBase> p_Open)
        {
            (m_Map, m_World, m_Mode, m_Path, m_Origin, m_Ground, m_AreaPicture, m_Open) = (p_Map, p_World, p_Mode, "", [0, 0, 0], p_Ground, p_AreaPicture, p_Open);
            (m_Prefabs, m_Own) = (new(StringComparer.Ordinal), []);
            m_Blueprint = Named("world", s_Types.CreateEmpty<ISubWorldData>(p_New =>
            {
                p_New.Name = p_World;
                p_New.NeedNetworkId = true;
                p_New.IsWin32SubLevel = true;
                p_New.IsXenonSubLevel = true;
                p_New.IsPs3SubLevel = true;
            }));
            m_Interface = Named("interface", s_Types.CreateEmpty<IInterfaceDescriptorData>());
            (m_Partition, m_Objects) = (Key("world partition"), Key("objects partition"));
        }

        Map(Map p_Parent, string p_Name, double[] p_Origin)
        {
            (m_Map, m_World, m_Mode, m_Origin, m_Ground, m_AreaPicture, m_Open) = (p_Parent.m_Map, p_Parent.m_World, p_Parent.m_Mode, p_Origin, 0, p_Parent.m_AreaPicture, p_Parent.m_Open);
            (m_Prefabs, m_Own) = (p_Parent.m_Prefabs, p_Parent.m_Own);
            m_Path = p_Parent.m_Path + p_Name + "/";
            m_Blueprint = Named("prefab", s_Types.CreateEmpty<ISpatialPrefabBlueprint>(p_New => p_New.Name = $"{m_World}/{m_Path.TrimEnd('/').Replace(' ', '_').Replace('/', '_')}"));
            m_Interface = Named("interface", s_Types.CreateEmpty<IInterfaceDescriptorData>());
            m_Partition = m_Objects = Key("partition");
        }

        GUID Key(string p_Name) => AssetIds.For(m_Map, $"{m_Mode}/{m_Path}{p_Name}");

        T Named<T>(string p_Name, T p_Instance) where T : class
        {
            ((DataContainerBase)(object)p_Instance).InstanceId = new DataContainerId.Guid(Key(p_Name));
            return p_Instance;
        }

        /// <summary>Places a prefab of the map. What <paramref name="p_Fill"/> adds has places on the map as everything else.</summary>
        public ICtrRef<IDataContainer> Group(string p_Name, double[] p_At, Action<Map> p_Fill)
        {
            var s_Group = new Map(this, p_Name, p_At);
            p_Fill(s_Group);

            s_Group.m_Blueprint.Descriptor = new SharedRef<IInterfaceDescriptorData>(s_Group.m_Partition, ((DataContainerBase)s_Group.m_Interface).InstanceId);
            s_Group.m_Blueprint.Objects.AddRange(s_Group.m_Added.Keys.Select(p_Id => new SharedRef<IGameObjectData>(s_Group.m_Objects, p_Id)));
            var s_Partition = Partition(s_Group.m_Partition, s_Group.m_Blueprint, [(DataContainerBase)s_Group.m_Interface, ..s_Group.m_Added.Values.Cast<DataContainerBase>()]);
            m_Own.Add(s_Partition);

            return Reference(p_Name, s_Partition, At(p_At));
        }

        public ICtrRef<IDataContainer> Add(string p_Name, IGameObjectData p_Object)
        {
            Named(p_Name, p_Object);
            p_Object.IndexInBlueprint = (ushort)(IndexOffset + m_Added.Count);
            p_Object.IsEventConnectionTarget = (sbyte)Realm.Realm_None;
            p_Object.IsPropertyConnectionTarget = (sbyte)Realm.Realm_None;
            m_Added.Add(((DataContainerBase)p_Object).InstanceId, p_Object);

            return new SharedRef<IDataContainer>(m_Objects, ((DataContainerBase)p_Object).InstanceId);
        }

        public ICtrRef<IDataContainer> Prefab(string p_Name, string p_Prefab) => Prefab(p_Name, p_Prefab, m_Origin);

        public ICtrRef<IDataContainer> Prefab(string p_Name, string p_Prefab, double[] p_At, double p_Up = 0)
        {
            m_Prefabs.Add(p_Prefab);
            var s_Transform = At(p_At);
            s_Transform.trans.y += (float)p_Up;

            return Reference(p_Name, m_Open(p_Prefab), s_Transform);
        }

        ICtrRef<IDataContainer> Reference(string p_Name, DatabasePartitionBase p_Prefab, ILinearTransform p_Transform)
        {
            var s_Blueprint = (IBlueprint)p_Prefab.PrimaryInstance;
            m_Blueprint.NeedNetworkId |= s_Blueprint.NeedNetworkId;

            var s_Object = s_Blueprint is ILogicPrefabBlueprint ? s_Types.CreateEmpty<ILogicReferenceObjectData>() : s_Types.CreateEmpty<IReferenceObjectData>();
            s_Object.Blueprint = new SharedRef<IBlueprint>(p_Prefab.PartitionGuid, ((DataContainerBase)s_Blueprint).InstanceId);
            s_Object.BlueprintTransform = p_Transform;
            s_Object.StreamRealm = StreamRealm.StreamRealm_None;
            s_Object.CastSunShadowEnable = true;

            return Add(p_Name, s_Object);
        }

        public ICtrRef<IDataContainer> Shape(string p_Name, double[][] p_Corners) => Add(p_Name, s_Types.CreateEmpty<IVolumeVectorShapeData>(p_New =>
        {
            p_New.Points = [..p_Corners.Select(p_Corner => new Vec3 { x = (float)p_Corner[0], y = (float)m_Ground, z = (float)p_Corner[1] })];
            p_New.Normals = [..p_Corners.Select(_ => new Vec3 { y = 1 })];
            p_New.IsClosed = true;
        }));

        /// <summary>A combat area, and what shows it on the minimap.</summary>
        /// <param name="p_Field">The link of the mode's prefab to the shape.</param>
        /// <param name="p_Picture">Its link to what shows the shape.</param>
        public void Area(string p_Name, double[][] p_Corners, ICtrRef<IDataContainer> p_Logic, int p_Field, int p_Picture)
        {
            Link(p_Logic, p_Field, Shape(p_Name, p_Corners));
            Link(p_Logic, p_Picture, Add(p_Name + " picture", s_Types.CreateEmpty<IUICombatAreaEntityData>(p_New => p_New.Asset = AssetIds.Reference<IUICombatAreaAsset>(m_AreaPicture))));
        }

        /// <remarks>
        /// The game cannot use a spawn that is linked and not there, so an editor that takes one away has to disable it in its
        /// prefab. Because of that no two spawns share one.
        /// </remarks>
        public void Spawns(string p_Name, double[][] p_Spawns, params (ICtrRef<IDataContainer> From, int Field)[] p_Links)
        {
            for (var i = 0; i < p_Spawns.Length; i++)
            {
                var s_Spawn = Group($"{p_Name} {i + 1}", p_Spawns[i], p_Group =>
                {
                    var s_Entity = p_Group.Add("entity", s_Types.CreateEmpty<IAlternateSpawnEntityData>(p_New => { p_New.Transform = Place([0, 0, 0], 0); p_New.Priority = 1; p_New.Enabled = true; }));
                    // The server looks for the entity bus of a spawn, and drops one without an entity or a connection.
                    p_Group.m_Blueprint.AlwaysCreateEntityBusServer = true;
                    p_Group.m_Blueprint.InterfaceHasConnections = true;
                    p_Group.m_Interface.InputLinks.Add(s_Types.CreateEmpty<IDynamicLink>(p_New => p_New.Id = s_SpawnLink));
                    p_Group.Link(p_Group.Self, s_SpawnLink, s_Entity);
                });

                foreach (var (s_From, s_Field) in p_Links)
                    Link(s_From, s_Field, s_Spawn, s_SpawnLink);
            }
        }

        ICtrRef<IDataContainer> Self => new SharedRef<IDataContainer>(m_Partition, ((DataContainerBase)m_Interface).InstanceId);

        /// <param name="p_ToField">A link that the interface of <paramref name="p_To"/> takes, 0 for the object itself.</param>
        public void Link(ICtrRef<IDataContainer> p_From, int p_Field, ICtrRef<IDataContainer> p_To, int p_ToField = 0)
        {
            m_Blueprint.LinkConnections.Add(s_Types.CreateEmpty<ILinkConnection>(p_New =>
            {
                p_New.Source = p_From;
                p_New.Target = p_To;
                p_New.SourceFieldId = p_Field;
                p_New.TargetFieldId = p_ToField;
            }));
            m_Added[p_To.InstanceId].IsEventConnectionTarget = (sbyte)Realm.Realm_ClientAndServer;
        }

        public void Feed(ICtrRef<IDataContainer> p_From, int p_FromField, ICtrRef<IDataContainer> p_To, int p_ToField)
        {
            m_Blueprint.PropertyConnections.Add(s_Types.CreateEmpty<IPropertyConnection>(p_New =>
            {
                p_New.Source = p_From;
                p_New.Target = p_To;
                p_New.SourceFieldId = p_FromField;
                p_New.TargetFieldId = p_ToField;
            }));
            m_Added[p_To.InstanceId].IsPropertyConnectionTarget = (sbyte)Realm.Realm_ClientAndServer;
        }

        /// <summary>Gives a prefab a fixed value by a field of the interface.</summary>
        /// <param name="p_Object">
        /// The object that shows the value's place in an editor. The id of the field is the hash of its GUID, so an editor that
        /// moves the object finds the value.
        /// </param>
        public void Set(ICtrRef<IDataContainer> p_To, int p_Field, object p_Value, ICtrRef<IDataContainer>? p_Object = null)
        {
            var s_Id = Id(p_Object?.InstanceId.ToString() ?? $"{p_To.InstanceId}/{p_Field}");
            m_Interface.Fields.Add(s_Types.CreateEmpty<IDataField>(p_New =>
            {
                p_New.Id = s_Id;
                p_New.AccessType = FieldAccessType.FieldAccessType_Target;
                p_New.Value = p_Value switch
                {
                    int s_Int => "Int32 " + s_Int.ToString(CultureInfo.InvariantCulture),
                    float s_Float => "Float32 " + s_Float.ToString(CultureInfo.InvariantCulture),
                    string s_Text => $"CString \"{s_Text}\"",
                    LinearTransform s_Transform => LevelComposer.Format(s_Transform),
                    _ => throw new ArgumentOutOfRangeException(nameof(p_Value)),
                };
            }));
            Feed(Self, s_Id, p_To, p_Field);
        }

        public LevelMode Finish()
        {
            var s_Part = Named("part", s_Types.CreateEmpty<IWorldPartData>(p_New => { p_New.Name = m_World + "/Objects"; p_New.Enabled = true; }));
            s_Part.Objects.AddRange(m_Added.Keys.Select(p_Id => new SharedRef<IGameObjectData>(m_Objects, p_Id)));
            var s_Reference = Named("part reference", s_Types.CreateEmpty<IWorldPartReferenceObjectData>(p_New =>
            {
                p_New.Blueprint = new SharedRef<IBlueprint>(m_Objects, ((DataContainerBase)s_Part).InstanceId);
                p_New.BlueprintTransform = Place([0, 0, 0], 0);
                p_New.IsEventConnectionTarget = (sbyte)Realm.Realm_None;
                p_New.IsPropertyConnectionTarget = (sbyte)Realm.Realm_None;
                p_New.StreamRealm = StreamRealm.StreamRealm_None;
                p_New.CastSunShadowEnable = true;
            }));

            m_Blueprint.Descriptor = new SharedRef<IInterfaceDescriptorData>(m_Partition, ((DataContainerBase)m_Interface).InstanceId);
            m_Blueprint.Objects.Add(new SharedRef<IGameObjectData>(m_Partition, ((DataContainerBase)s_Reference).InstanceId));

            return new LevelMode(
                Partition(m_Partition, m_Blueprint, (DataContainerBase)m_Interface, (DataContainerBase)s_Reference),
                Partition(m_Objects, s_Part, [..m_Added.Values.Cast<DataContainerBase>()]),
                m_Own,
                [..m_Prefabs]);
        }

        static DatabasePartitionBase Partition(GUID p_Id, IAsset p_Primary, params DataContainerBase[] p_Others) =>
            new EbxTypeLibrary().CreatePartition(p_Primary.Name.ToLowerInvariant(), p_Id, ((DataContainerId.Guid)((DataContainerBase)p_Primary).InstanceId).Id, [(DataContainerBase)p_Primary, ..p_Others]);

        /// <summary>The transform of a place on the ground of the map, relative to this prefab.</summary>
        public LinearTransform At(double[] p_Place)
        {
            var (s_Sin, s_Cos) = System.Math.SinCos(m_Origin[2] * System.Math.PI / 180);
            var (s_X, s_Z) = (p_Place[0] - m_Origin[0], p_Place[1] - m_Origin[1]);

            return Place([s_X * s_Cos - s_Z * s_Sin, s_X * s_Sin + s_Z * s_Cos, p_Place[2] - m_Origin[2]], m_Ground);
        }

        /// <summary>A transform that is relative to a place on the ground, on the map.</summary>
        public LinearTransform At(double[] p_Place, ILinearTransform p_Local) => LevelComposer.ToWorld(p_Local, At(p_Place));

        /// <summary>A camera behind and above a place, which it looks at along its back.</summary>
        public static LinearTransform Overview()
        {
            var (s_Sin, s_Cos) = MathF.SinCos(35 * MathF.PI / 180);
            return new LinearTransform
            {
                right = new Vec3 { x = -1 },
                up = new Vec3 { y = s_Cos, z = s_Sin },
                forward = new Vec3 { y = s_Sin, z = -s_Cos },
                trans = new Vec3 { y = 70 * s_Sin, z = -70 * s_Cos },
            };
        }

        public static LinearTransform Place(double[] p_Place, double p_Height)
        {
            var (s_Sin, s_Cos) = System.Math.SinCos(p_Place[2] * System.Math.PI / 180);
            return new LinearTransform
            {
                right = new Vec3 { x = (float)s_Cos, z = (float)-s_Sin },
                up = new Vec3 { y = 1 },
                forward = new Vec3 { x = (float)s_Sin, z = (float)s_Cos },
                trans = new Vec3 { x = (float)p_Place[0], y = (float)p_Height, z = (float)p_Place[1] },
            };
        }
    }
}
