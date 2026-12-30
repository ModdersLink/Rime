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

/// <remarks>This part places the ready-made objects of a project, in a mode of a new map and in a level of the game.</remarks>
public partial class LevelModes
{
    public IReadOnlyList<DatabasePartitionBase> Prefab(string p_Bundle, IReadOnlyList<ReadyObject> p_Objects, Func<string, DatabasePartitionBase> p_Open)
    {
        // Only an area shows the picture on the minimap, and these have none.
        var s_NoPicture = new AssetReference("", Guid.Empty, Guid.Empty);
        var s_Map = new Map(p_Bundle, p_Bundle, "ready", 0, _ => s_NoPicture, p_Open)
        {
            Ready = p_Objects,
            FlagCount = Flags(p_Objects) + p_Objects.Max(p_Object => p_Object.StockFlags),
        };
        s_Map.Group("ready", [0, 0, 0], p_Group =>
        {
            p_Group.IsRush = p_Objects.Any(p_Object => p_Object.Rush != null);
            PlaceObjects(p_Group);

            foreach (var s_Station in p_Objects.Where(p_Object => p_Object.Type == "station"))
                p_Group.StationInputs(s_Station);

            foreach (var s_Base in p_Objects.Where(p_Object => p_Object.Type == "base"))
            {
                if (s_Base.Rush?.Spawner != null)
                    p_Group.ProtectedRushSpawner(s_Base);

                if (s_Base.Rush?.Area != null)
                    p_Group.AddedRushBase(s_Base);
                else if (s_Base.Rush != null)
                    p_Group.RushBase(s_Base);

                if (s_Base.OpponentArea != null)
                    p_Group.Protect(s_Base, s_Base.OpponentArea, null);
            }

            p_Group.Connections();
        });

        return s_Map.Own;
    }

    static void PlaceObjects(Map p_Map)
    {
        foreach (var s_Object in p_Map.Ready)
        {
            switch (s_Object.Type)
            {
                case "flag":
                    Flag(p_Map, s_Object);
                    break;
                case "base" when !p_Map.IsRush && !p_Map.IsCaptureTheFlag:
                    Base(p_Map, s_Object.Id, Team(s_Object) == TeamId.Team1, s_Object.Place, p_Map.SpawnPlaces(s_Object.Id), s_Object);
                    break;

                // A flag or base brings what belongs to it.
                case "spawn" when s_Object.Parent == null && !p_Map.HasSpawnLinks:
                    Spawn(p_Map, s_Object);
                    break;
                case "vehicle" or "gun" when s_Object.Parent == null:
                    Vehicle(p_Map, s_Object);
                    break;

                case "ladder":
                    p_Map.Prefab(s_Object.Id, s_Object.Asset!, s_Object.Place);
                    break;
                case "sound":
                    Sound(p_Map, s_Object);
                    break;
                case "fire":
                    Fire(p_Map, s_Object);
                    break;
                case "lamp":
                    Lamp(p_Map, s_Object);
                    break;
                case "trigger":
                    p_Map.Trigger(s_Object);
                    break;
                case "damage":
                    p_Map.Damage(s_Object);
                    break;
                case "switch":
                    p_Map.Switch(s_Object);
                    break;
                case "door":
                    p_Map.Door(s_Object);
                    break;
                case "camera":
                    p_Map.Camera(s_Object);
                    break;
                case "target":
                    p_Map.Target(s_Object);
                    break;
                case "explosive":
                    p_Map.Explosive(s_Object);
                    break;
                case "pickup":
                    p_Map.Pickup(s_Object);
                    break;
                case "zone":
                    p_Map.Zone(s_Object);
                    break;
                case "fog":
                    p_Map.Fog(s_Object);
                    break;
            }
        }
    }

    static int Flags(IReadOnlyList<ReadyObject> p_Objects) => p_Objects.Count(p_Object => p_Object.Type == "flag");

    static TeamId Team(ReadyObject p_Object) => p_Object.Text("team") switch
    {
        "us" => TeamId.Team1,
        "ru" => TeamId.Team2,
        _ => TeamId.TeamNeutral,
    };

    static TeamId Opponent(ReadyObject p_Base) => Team(p_Base) == TeamId.Team1 ? TeamId.Team2 : TeamId.Team1;

    /// <param name="p_Stage">Of Rush. Other modes have none.</param>
    static bool IsInStage(ReadyObject p_Object, int? p_Stage) => p_Stage == null || Stage(p_Object) == p_Stage;

    static int Stage(ReadyObject p_Object) => int.Parse(p_Object.Text("stage"), CultureInfo.InvariantCulture);

    /// <summary>The field of the Rush prefab that is on while the stage of a base is played.</summary>
    static int ActiveField(ReadyObject p_Base)
    {
        var s_Step = s_Steps[Stage(p_Base) - 1];
        return Team(p_Base) == TeamId.Team1 ? s_Step.AttackersActive : s_Step.DefendersActive;
    }

    static void Flag(Map p_Map, ReadyObject p_Object)
    {
        p_Map.Group(p_Object.Id, p_Object.Place, p_Group =>
        {
            var s_Letter = p_Object.Text("letter")[0];
            var s_Value = (int)System.Math.Round(p_Object.Number("value") * AreaValue(p_Map.FlagCount));
            var s_Flag = p_Group.CustomFlag(s_Letter, p_Object);
            FlagSettings(p_Group, s_Flag, s_Letter, s_Value, (float)p_Object.Number("radius"));
            Vehicles(p_Group, p_Object.Id, s_Flag);
            p_Group.OutputOf(p_Object, "taken", s_Flag, "OnCaptured");
            p_Group.OutputOf(p_Object, "lost", s_Flag, "OnLost");

            if (p_Map.HasInput(p_Object))
            {
                var s_Enabled = p_Group.Add("enabled", s_Types.CreateEmpty<ISyncedBoolEntityData>(p_New => p_New.In = true));
                p_Group.ActionOf(p_Object, "on", s_Enabled, "SetTrue");
                p_Group.ActionOf(p_Object, "off", s_Enabled, "SetFalse");
                p_Group.Feed(s_Enabled, Id("Out"), s_Flag, Id("Enabled"));
            }

            p_Group.Set(s_Flag, Id("InitialOwnerTeam"), (int)Team(p_Object));

            if (p_Object.Text("shape") == "corners" && p_Object.Points is { Length: >= 3 } s_Corners)
            {
                // The group is turned and moved, and a shape has its corners in the space of the group.
                var s_Points = s_Corners.Select(p_Corner => p_Group.At([p_Corner.X, p_Corner.Z, 0, p_Object.Y]).trans);
                var s_Shape = p_Group.Shape("area", [..s_Points.Select(p_Point => new double[] { p_Point.x, p_Point.z })]);
                p_Group.Link(s_Flag, Id("Geometry"), s_Shape);
            }

            foreach (var s_Spawn in p_Map.SpawnsOf(p_Object.Id))
            {
                var s_Team = Team(s_Spawn);
                var s_Links = new List<(ICtrRef<IDataContainer>, int)>();
                if (s_Team != TeamId.Team2)
                    s_Links.Add((s_Flag, c_FlagSpawnsTeam1));
                if (s_Team != TeamId.Team1)
                    s_Links.Add((s_Flag, c_FlagSpawnsTeam2));

                p_Group.Spawns(s_Spawn.Id, [s_Spawn.Place], [..s_Links], s_Team);
            }
        });
    }

    static void Spawn(Map p_Map, ReadyObject p_Object)
    {
        p_Map.Add(p_Object.Id, s_Types.CreateEmpty<IAlternateSpawnEntityData>(p_New =>
        {
            p_New.Transform = p_Map.At(p_Object.Place);
            p_New.Enabled = p_Object.Is("enabled");
            p_New.Priority = 1;
            p_New.Team = Team(p_Object);
        }));
    }

    static ICtrRef<IDataContainer> Vehicle(Map p_Map, ReadyObject p_Object)
    {
        var s_Vehicle = LevelWorld.VehicleSpawn();
        s_Vehicle.Team = Team(p_Object);
        s_Vehicle.LockedTeam = s_Vehicle.Team != TeamId.TeamNeutral;
        s_Vehicle.BlueprintTransform = p_Map.At(p_Object.Place);
        s_Vehicle.Blueprint = p_Map.AssetOf<IBlueprint>(p_Object);
        s_Vehicle.SpawnDelay = (float)p_Object.Number("delay");
        s_Vehicle.InitialSpawnDelay = (float)p_Object.Number("first");

        if (p_Object.Type == "vehicle")
        {
            s_Vehicle.MaxCount = p_Object.Whole("round");
            s_Vehicle.MaxCountSimultaneously = p_Object.Whole("same");
            s_Vehicle.TimeUntilAbandoned = (float)p_Object.Number("empty");
            s_Vehicle.KeepAliveRadius = (float)p_Object.Number("near");
            s_Vehicle.SpawnProtectionRadius = (float)p_Object.Number("enemy");
        }

        var s_Spawner = p_Map.Add(p_Object.Id, s_Vehicle);
        p_Map.OutputOf(p_Object, "entered", s_Spawner, "OnPlayerEnter");
        p_Map.ActionOf(p_Object, "spawn", s_Spawner, "Spawn");
        p_Map.EnableActions(p_Object, s_Spawner);

        return s_Spawner;
    }

    /// <summary>The vehicles and guns of a flag or base.</summary>
    static IEnumerable<ReadyObject> VehiclesOf(IEnumerable<ReadyObject> p_Objects, string p_Parent) =>
        p_Objects.Where(p_Object => p_Object.Parent == p_Parent && p_Object.Type is "vehicle" or "gun");

    /// <summary>Places them and links them to the flag or base.</summary>
    static void Vehicles(Map p_Map, string p_Parent, ICtrRef<IDataContainer> p_Owner)
    {
        foreach (var s_Object in VehiclesOf(p_Map.Ready, p_Parent))
            p_Map.Link(p_Owner, Id("Vehicles"), Vehicle(p_Map, s_Object));
    }

    static void Sound(Map p_Map, ReadyObject p_Object)
    {
        var s_Sound = p_Map.Add(p_Object.Id, s_Types.CreateEmpty<ISoundEntityData>(p_New =>
        {
            p_New.Transform = p_Map.At(p_Object.Place);
            p_New.PlayOnCreation = p_Object.Is("auto");
            p_New.Sound = p_Map.AssetOf<ISoundAsset>(p_Object);
        }));

        if (p_Map.HasInput(p_Object))
            p_Map.Sync(p_Object, p_Object.Is("auto"), "start", "stop", s_Sound, "Start", "Stop");
    }

    static void Fire(Map p_Map, ReadyObject p_Object)
    {
        var s_Transform = p_Map.At(p_Object.Place);
        var s_Effect = p_Map.Add(p_Object.Id, s_Types.CreateEmpty<IEffectReferenceObjectData>(p_New =>
        {
            p_New.BlueprintTransform = s_Transform;
            p_New.AutoStart = p_Object.Is("auto");
            p_New.Blueprint = p_Map.AssetOf<IBlueprint>(p_Object);
        }));

        var s_State = p_Map.HasInput(p_Object)
            ? p_Map.Sync(p_Object, p_Object.Is("auto"), "start", "stop", s_Effect, "Start", "Stop")
            : null;

        // Smoke and sand do not burn.
        if (!p_Object.Is("hurts") || p_Object.Text("effect") is not ("fire" or "area"))
            return;

        var s_Damage = p_Map.Add(p_Object.Id + " damage", s_Types.CreateEmpty<IDamageAreaTriggerEntityData>(p_New =>
        {
            p_New.Transform = s_Transform;
            p_New.Enabled = p_Object.Is("auto");
            p_New.DamageCharacters = true;
            p_New.DamagePerSecond = 20;
            p_New.DamageTime = 2;
        }));
        var s_Box = p_Map.Add(p_Object.Id + " box", s_Types.CreateEmpty<IOBBData>(p_New =>
        {
            p_New.Transform = s_Transform;
            p_New.HalfExtents = new Vec3 { x = 2, y = 2, z = 2 };
        }));
        p_Map.Link(s_Damage, Id("Geometry"), s_Box);
        p_Map.StartDamage(p_Object, s_Damage, 2, p_Object.Is("auto"));

        if (s_State != null)
        {
            p_Map.Connect(new Output(s_State, Id("OnTrue")), s_Damage, Id("Enable"));
            p_Map.Connect(new Output(s_State, Id("OnFalse")), s_Damage, Id("Disable"));
        }
    }

    static void Lamp(Map p_Map, ReadyObject p_Object)
    {
        ILocalLightEntityData s_Light = s_Types.CreateEmpty<IPointLightEntityData>();
        if (p_Object.Text("kind") == "spot")
        {
            var s_Angle = (float)p_Object.Number("angle");
            s_Light = s_Types.CreateEmpty<ISpotLightEntityData>(p_New =>
            {
                p_New.ConeInnerAngle = s_Angle / 2;
                p_New.ConeOuterAngle = s_Angle;
                p_New.FrustumFov = s_Angle;
                p_New.FrustumAspect = 1;
                p_New.CastShadowsEnable = p_Object.Is("shadow");
            });
        }

        var s_Color = p_Object.Numbers("color");
        s_Light.Transform = p_Map.At(p_Object.Place);
        s_Light.Color = new Vec3 { x = (float)s_Color[0], y = (float)s_Color[1], z = (float)s_Color[2] };
        s_Light.Intensity = (float)p_Object.Number("bright");
        s_Light.Radius = (float)p_Object.Number("radius");
        s_Light.Visible = p_Object.Is("enabled");
        s_Light.SpecularEnable = true;

        var s_Lamp = p_Map.Add(p_Object.Id, s_Light);
        if (p_Map.HasInput(p_Object))
            p_Map.Sync(p_Object, p_Object.Is("enabled"), "on", "off", s_Lamp, "Enable", "Disable");
    }

    /// <summary>The last border for a combat area. One for a team also counts for an area of all teams.</summary>
    static ReadyObject? BorderOf(IEnumerable<ReadyObject> p_Objects, AreaLink p_Area) => p_Objects.LastOrDefault(p_Object =>
        p_Object.Type == "border" && IsInStage(p_Object, p_Area.Stage) &&
        (p_Object.Text("team") == "any" || p_Area.Team == TeamId.TeamNeutral || Team(p_Object) == p_Area.Team));

    static double[][] Corners(ReadyObject p_Object) => [..p_Object.Points!.Select(p_Corner => new[] { p_Corner.X, p_Corner.Z })];

    sealed partial class Map
    {
        /// <summary>The ready-made objects of the mode. A prefab of the map has all of them too.</summary>
        public IReadOnlyList<ReadyObject> Ready { get; init; } = [];

        /// <summary>The flags of the mode, those of the map and the ready-made ones.</summary>
        public int FlagCount { get; set; }

        /// <summary>Whether the logic of the mode has links to all spawns, as in Deathmatch.</summary>
        public bool HasSpawnLinks { get; set; }

        /// <summary>Whether the mode has stages, whose spawners use the spawns of the bases.</summary>
        public bool IsRush { get; set; }

        /// <summary>Whether the mode has a flag in each base, which uses the spawns and vehicles of the ready-made one.</summary>
        public bool IsCaptureTheFlag { get; set; }

        /// <summary>
        /// Gives the spawns of a base an input link, and each vehicle and gun one. The level's own spawner of the stage uses
        /// them through these.
        /// </summary>
        public void RushBase(ReadyObject p_Base)
        {
            var s_Field = Id(p_Base.Id);
            m_Blueprint.InterfaceHasConnections = true;
            m_Blueprint.AlwaysCreateEntityBusServer = true;
            m_Interface.InputLinks.Add(s_Types.CreateEmpty<IDynamicLink>(p_New => p_New.Id = s_Field));
            Spawns(p_Base.Id, SpawnPlaces(p_Base.Id), [(Self, s_Field)], Team(p_Base));

            foreach (var s_Object in VehiclesOf(Ready, p_Base.Id))
            {
                var s_Link = Id(s_Object.Id);
                m_Interface.InputLinks.Add(s_Types.CreateEmpty<IDynamicLink>(p_New => p_New.Id = s_Link));
                Link(Self, s_Link, Vehicle(this, s_Object));
            }
        }

        /// <summary>Gives a stage that the level does not have the area, the spawner and the view of one team.</summary>
        public void AddedRushBase(ReadyObject p_Base)
        {
            m_Blueprint.InterfaceHasConnections = true;
            m_Blueprint.AlwaysCreateEntityBusServer = true;
            StageArea(p_Base);

            var s_Active = Add(p_Base.Id + " gate", s_Types.CreateEmpty<ISyncedBoolEntityData>());
            Feed(Self, StageInput(p_Base), s_Active, Id("In"));

            var s_Name = Team(p_Base) == TeamId.Team1 ? "AttackerSpawn" : "DefenderSpawn";
            StageSpawner(p_Base, s_Name, s_Active);
            StageView(p_Base, s_Name, s_Active);

            if (p_Base.Rush!.NeedsIcon)
            {
                Feed(s_Active, Id("Out"), DeploymentIcon(p_Base, TeamId.Team1, UIHudIcon.UIHudIcon_FriendlyBase), Id("Enabled"));
                Feed(s_Active, Id("Out"), DeploymentIcon(p_Base, TeamId.Team2, UIHudIcon.UIHudIcon_EnemyBase), Id("Enabled"));
            }
        }

        void StageArea(ReadyObject p_Base)
        {
            var (s_Link, s_Corners, s_Picture) = p_Base.Rush!.Area!.Value;
            var s_PictureLink = s_AreaLinks[s_Link].Picture;
            m_Interface.InputLinks.Add(s_Types.CreateEmpty<IDynamicLink>(p_New => p_New.Id = s_Link));
            m_Interface.InputLinks.Add(s_Types.CreateEmpty<IDynamicLink>(p_New => p_New.Id = s_PictureLink));

            Link(Self, s_Link, Shape(p_Base.Id + " area", s_Corners));
            Link(Self, s_PictureLink, Add(p_Base.Id + " picture",
                s_Types.CreateEmpty<IUICombatAreaEntityData>(p_New => p_New.Asset = AssetIds.Reference<IUICombatAreaAsset>(s_Picture))));
        }

        /// <summary>The field that tells whether the stage of a base is played. Its gate and its protection use the same one.</summary>
        int StageInput(ReadyObject p_Base)
        {
            var s_Field = Id(p_Base.Id + " active");
            if (m_Interface.Fields.All(p_Field => p_Field.Id != s_Field))
                m_Interface.Fields.Add(s_Types.CreateEmpty<IDataField>(p_New =>
                {
                    p_New.Id = s_Field;
                    p_New.AccessType = FieldAccessType.FieldAccessType_Target;
                    p_New.Value = "Boolean False";
                }));

            return s_Field;
        }

        /// <param name="p_Name">The name that its camera has too.</param>
        void StageSpawner(ReadyObject p_Base, string p_Name, ICtrRef<IDataContainer> p_Active)
        {
            var s_Places = SpawnPlaces(p_Base.Id);
            if (s_Places.Length == 0)
                throw new BuildException(BuildError.InvalidInput, $"Add spawns to {p_Base.Name}.", Field: "world.readyObjects");

            var s_Team = Team(p_Base);
            var s_Source = s_Types.CreateEmpty<ICharacterSpawnReferenceObjectData>(p_New =>
            {
                p_New.Team = s_Team;
                p_New.LockedTeam = true;
                p_New.BlueprintTransform = At(p_Base.Place);
                p_New.LocationNameSid = p_Name;
                p_New.LocationTextSid = s_Team == TeamId.Team1 ? "Attacker deployment" : "Defender Deployment";
                p_New.ClearBangersOnSpawn = true;
                p_New.OnlySendEventForHumanPlayers = true;
                p_New.TryToSpawnOutOfSight = true;
                p_New.AffectMinimapPosition = true;
            });
            if (ProtectionFor(p_Base) is { } s_Protection)
                ProtectSpawn(s_Source, s_Protection);

            var s_Spawner = Add(p_Base.Id + " spawn", s_Source);
            Feed(p_Active, Id("Out"), s_Spawner, Id("Enabled"));
            Spawns(p_Base.Id, s_Places, [(s_Spawner, s_BaseSpawns)], s_Team);
            Vehicles(this, p_Base.Id, s_Spawner);
        }

        void StageView(ReadyObject p_Base, string p_Name, ICtrRef<IDataContainer> p_Active)
        {
            var s_Side = p_Base.Text("team");
            var s_View = s_Types.CreateEmpty<ICameraEntityData>(p_New =>
            {
                p_New.NameId = p_Name;
                p_New.Transform = Deployment(s_Side, p_Base.Place);
                p_New.Priority = 2;
            });
            SetAngle(s_View, s_Side);

            var s_Camera = Add(p_Base.Id + " view", s_View);
            Feed(p_Active, Id("Out"), s_Camera, Id("Enabled"));

            var s_Shown = Id(p_Base.Id + " view");
            m_Interface.OutputEvents.Add(s_Types.CreateEmpty<IDynamicEvent>(p_New => p_New.Id = s_Shown));
            Connect(new Output(s_Camera, Id("OnTakeControl")), Self, s_Shown, EventConnectionTargetType.EventConnectionTargetType_Client);
        }

        ICtrRef<IDataContainer> DeploymentIcon(ReadyObject p_Base, TeamId p_Viewer, UIHudIcon p_Icon)
        {
            var s_At = At(p_Base.Place);
            s_At.trans.y += c_IconHeight;

            return Add($"{p_Base.Id} icon {p_Viewer}", s_Types.CreateEmpty<IMapMarkerEntityData>(p_New =>
            {
                p_New.Transform = s_At;
                p_New.Sid = "ID_H_OBJ_UI_RUSH_ATTACKER_DEPLOYMENT";
                p_New.HudIcon = p_Icon;
                p_New.IsVisible = true;
                p_New.VisibleForTeam = p_Viewer;
                p_New.OwnerTeam = TeamId.Team1;
                p_New.HideRadius = 50;
                p_New.IsFocusPoint = true;
                p_New.FocusPointRadius = 80;
            }));
        }

        /// <summary>Keeps the enemy out of a base with a combat area of its own, which has a hole around the base.</summary>
        /// <param name="p_Corners">The enemy's combat area.</param>
        /// <param name="p_Logic">The prefab of Rush that knows the stage. Without it a field of the interface has to tell it.</param>
        public void Protect(ReadyObject p_Base, double[][] p_Corners, ICtrRef<IDataContainer>? p_Logic)
        {
            var s_Name = p_Base.Id + " protection";
            var s_Area = Add(s_Name, s_Types.CreateEmpty<ICombatAreaTriggerEntityData>(p_New =>
            {
                p_New.Transform = At(p_Base.Place);
                p_New.Team = Opponent(p_Base);
                p_New.IsTeamSpecific = true;
                p_New.Enabled = !IsRush;
                p_New.TimeToReturn = (uint)p_Base.Whole("time");
                p_New.SpawnHeight = 50;
                p_New.MaxRandomSpawnHeight = 100;
                p_New.IsAiAllowedOutside = true;
            }));

            // Geometry links are a union. Each edge of the base keeps the part outside it, then passes the rest on.
            var s_Radius = p_Base.Number("radius");
            var s_Inside = p_Corners;
            const int c_Sides = 16;
            for (var i = 0; i < c_Sides && s_Inside.Length >= 3; i++)
            {
                var (s_Sin, s_Cos) = System.Math.SinCos(i * 2 * System.Math.PI / c_Sides);
                var s_Edge = p_Base.X * s_Cos + p_Base.Z * s_Sin + s_Radius;
                var s_Outside = Clip(s_Inside, s_Cos, s_Sin, s_Edge);
                if (s_Outside.Length >= 3)
                    Link(s_Area, Id("Geometry"), Shape($"{s_Name} {i}", s_Outside));

                s_Inside = Clip(s_Inside, -s_Cos, -s_Sin, -s_Edge);
            }

            if (IsRush)
            {
                var s_Active = Add(s_Name + " active", s_Types.CreateEmpty<IBoolToEventEntityData>(p_New =>
                {
                    p_New.Realm = Realm.Realm_Server;
                    p_New.InitalEvent = true;
                }));
                if (p_Logic != null)
                    Feed(p_Logic, ActiveField(p_Base), s_Active, Id("Value"));
                else
                    Feed(Self, StageInput(p_Base), s_Active, Id("Value"));

                m_Added[s_Area.InstanceId].IsEventConnectionTarget = (sbyte)Realm.Realm_ClientAndServer;
                foreach (var (s_Output, s_Input) in new[] { ("OnTrue", "Enable"), ("OnFalse", "Disable") })
                {
                    m_Blueprint.EventConnections.Add(Event(new Output(s_Active, Id(s_Output)), s_Area, Id(s_Input),
                        EventConnectionTargetType.EventConnectionTargetType_NetworkedClientAndServer));
                }
            }
        }

        /// <summary>The part of a shape on the side of a line that X and Z point to.</summary>
        /// <param name="p_Edge">How far the line is from the middle of the map in that direction.</param>
        static double[][] Clip(double[][] p_Shape, double p_X, double p_Z, double p_Edge)
        {
            var s_Points = new List<double[]>();
            for (var i = 0; i < p_Shape.Length; i++)
            {
                var s_A = p_Shape[i];
                var s_B = p_Shape[(i + 1) % p_Shape.Length];
                var s_From = s_A[0] * p_X + s_A[1] * p_Z - p_Edge;
                var s_To = s_B[0] * p_X + s_B[1] * p_Z - p_Edge;
                if (s_From >= 0)
                    s_Points.Add(s_A);

                if (s_From * s_To < 0)
                {
                    var s_Fraction = s_From / (s_From - s_To);
                    s_Points.Add([s_A[0] + (s_B[0] - s_A[0]) * s_Fraction, s_A[1] + (s_B[1] - s_A[1]) * s_Fraction]);
                }
            }

            return [..s_Points];
        }

        public IReadOnlyList<DatabasePartitionBase> Own => m_Own;

        /// <summary>A setting of the score rule, or the value of a new map without that rule.</summary>
        public int Score(string p_Key, int p_Start) =>
            Ready.FirstOrDefault(p_Object => p_Object.Type == "score")?.Whole(p_Key) ?? p_Start;

        /// <summary>The spawns of a flag or base, or without one those that have none.</summary>
        public IEnumerable<ReadyObject> SpawnsOf(string? p_Parent) =>
            Ready.Where(p_Object => p_Object.Type == "spawn" && p_Object.Parent == p_Parent && p_Object.Is("enabled"));

        public double[][] SpawnPlaces(string p_Parent) => [..SpawnsOf(p_Parent).Select(p_Spawn => p_Spawn.Place)];

        /// <summary>Places a flag of its own, with the settings that the prefabs of the game do not take from outside.</summary>
        public ICtrRef<IDataContainer> CustomFlag(char p_Letter, ReadyObject p_Object)
        {
            // The letter prefab refers to one common pole. Changing the pole itself would change the flags of the game.
            var s_Pole = m_Open(c_Components + "capturepointprefabflagpole");
            if (ProtectionFor(p_Object) is { } s_Protection)
                ProtectSpawns(s_Pole, s_Protection);

            var s_Capture = s_Pole.Instances.OfType<ICapturePointEntityData>().Single();
            s_Capture.TimeToGetControl = p_Object.Whole("take");
            s_Capture.TimeToLoseControl = p_Object.Whole("lose");
            s_Capture.MinNrToTakeControl = p_Object.Whole("need");
            s_Capture.MaxCaptureMultiplier = p_Object.Whole("count");
            s_Capture.AddedMultiplierPerPlayer = (float)p_Object.Number("extra") / 100;
            s_Capture.DisableIfEnemyInside = !p_Object.Is("empty");
            s_Capture.HideRadius = (float)p_Object.Number("icon");

            // From the pole outwards, a copy of each prefab that refers to the copy before it.
            var s_Original = s_Pole;
            var s_Copy = Copied("pole", s_Pole);
            foreach (var (s_Key, s_Name) in new[] { ("logic", "capturepointprefab_generic_xp"), ("letter", LetterPrefab(p_Letter)) })
            {
                var s_Outer = m_Open(c_Components + s_Name);
                var s_Reference = UseCopy(s_Outer, s_Original, s_Copy);

                s_Original = s_Outer;
                if (s_Key == "letter")
                {
                    PassLost(s_Outer, s_Reference);
                    FlagAngles(s_Outer);
                }

                s_Copy = Copied(s_Key, s_Outer);
            }

            return Reference("flag", s_Copy, At(m_Origin));
        }

        /// <summary>Makes a prefab refer to the copy of another one.</summary>
        /// <returns>The object that refers to it.</returns>
        static IReferenceObjectData UseCopy(DatabasePartitionBase p_Outer, DatabasePartitionBase p_Original, DatabasePartitionBase p_Copy)
        {
            var s_Reference = p_Outer.Instances.OfType<IReferenceObjectData>().Single(p_Reference => p_Reference.Blueprint.PartitionGuid == p_Original.PartitionGuid);
            s_Reference.Blueprint = new SharedRef<IBlueprint>(p_Copy.PartitionGuid, p_Copy.PrimaryInstance.InstanceId);

            return s_Reference;
        }

        /// <summary>Some letter prefabs pass on when the flag is taken, but not when it is lost.</summary>
        static void PassLost(DatabasePartitionBase p_Letter, IReferenceObjectData p_Flag)
        {
            var s_Interface = p_Letter.Instances.OfType<IInterfaceDescriptorData>().Single();
            if (s_Interface.OutputEvents.Any(p_Event => p_Event.Id == Id("OnLost")))
                return;

            var s_Source = new SharedRef<IDataContainer>(p_Letter.PartitionGuid, ((DataContainerBase)p_Flag).InstanceId);
            var s_Self = new SharedRef<IDataContainer>(p_Letter.PartitionGuid, ((DataContainerBase)s_Interface).InstanceId);

            s_Interface.OutputEvents.Add(s_Types.CreateEmpty<IDynamicEvent>(p_New => p_New.Id = Id("OnLost")));
            ((IPrefabBlueprint)p_Letter.PrimaryInstance).EventConnections.Add(Event(new Output(s_Source, Id("OnLost")), s_Self, Id("OnLost")));
        }

        DatabasePartitionBase Copied(string p_Key, DatabasePartitionBase p_Prefab)
        {
            var s_Copy = NewLevel.Moved(Key(p_Key), $"{m_Blueprint.Name}_flag_{p_Key}", p_Prefab);
            m_Own.Add(s_Copy);

            return s_Copy;
        }

        public ICtrRef<T> AssetOf<T>(ReadyObject p_Object) where T : class
        {
            var s_Asset = Open(p_Object.Asset!);

            return new SharedRef<T>(s_Asset.PartitionGuid, s_Asset.PrimaryInstance.InstanceId);
        }

        DatabasePartitionBase Open(string p_Name)
        {
            m_Prefabs.Add(p_Name);

            return m_Open(p_Name);
        }
    }
}
