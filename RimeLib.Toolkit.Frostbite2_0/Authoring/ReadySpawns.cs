using System.Diagnostics.CodeAnalysis;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Shared;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <remarks>This part has the spawn protection and the cameras of the spawn screen.</remarks>
public partial class LevelModes
{
    // The fields of the game's prefabs for the transform of a camera.
    const int c_BaseView = -1904173158;
    const int c_DefenderView = 505337988;
    const int c_AttackerView = -1444155747;
    const int c_TeamDeathmatchView = -953859148;
    const int c_SquadDeathmatchView = 2102295583;
    const int c_DominationView = 1448394917;

    // The fields for its name.
    const int c_BaseViewName = 5862152;
    const int c_USFlagBaseName = 1118964826;
    const int c_RUFlagBaseName = -463771815;

    // The fields of a flag for its name for each team, a text of the game. Its icon and the minimap show the text.
    const int c_FlagNameTeam1 = -1917953749;
    const int c_FlagNameTeam2 = -1917953752;

    // The fields of a sub-world for the names of both bases.
    const int c_USBaseViewName = -1927063530;
    const int c_RUBaseViewName = 2022973621;

    /// <summary>In place of a team, for a camera that both teams share.</summary>
    const string c_BothTeams = "both";

    /// <summary>The place of a camera, whose arrow points into the picture. A camera of the game looks along its back.</summary>
    static double[] ViewPlace(ReadyObject p_Object) => [p_Object.X, p_Object.Z, p_Object.Rot + 180, p_Object.Y];

    /// <summary>Whether it is the view of a team on the spawn screen.</summary>
    static bool IsDeploymentCamera(ReadyObject p_Object) => p_Object.Type == "camera" && p_Object.Text("use") != "link";

    /// <param name="p_Team">"us", "ru" or <see cref="c_BothTeams"/>.</param>
    static ReadyObject? CameraFor(IEnumerable<ReadyObject> p_Ready, string p_Team) =>
        p_Ready.LastOrDefault(p_Object => IsDeploymentCamera(p_Object) && (p_Team == c_BothTeams || p_Object.Text("use") == p_Team));

    /// <summary>The team of a camera in the prefab of a stage of Rush, which has one for each team, or null for all others.</summary>
    static string? RushTeam(ICameraEntityData p_Camera) => p_Camera.NameId switch
    {
        "AttackerSpawn" => "us",
        "DefenderSpawn" => "ru",
        _ => null,
    };

    static string TeamName(ICharacterSpawnReferenceObjectData p_Spawn) => p_Spawn.Team == TeamId.Team1 ? "us" : "ru";

    static bool IsProtected([NotNullWhen(true)] ReadyObject? p_Object) =>
        p_Object != null && p_Object.V.TryGetProperty("protect", out var s_Value) && s_Value.GetBoolean();

    static void OwnSpawnProtection(List<object> p_Edits, ReadyObject p_Score, DatabasePartitionBase p_Part)
    {
        foreach (var s_Spawn in p_Part.Instances.OfType<ICharacterSpawnReferenceObjectData>())
            ProtectedSpawn(p_Edits, p_Score, Ref(p_Part, s_Spawn));
    }

    static void ProtectedSpawn(List<object> p_Edits, ReadyObject p_Score, object p_Target)
    {
        Set(p_Edits, p_Target, ["spawnProtectionRadius"], p_Score.Number("enemy"));
        Set(p_Edits, p_Target, ["spawnProtectionFriendlyKilledCount"], p_Score.Whole("deaths"));
        Set(p_Edits, p_Target, ["spawnProtectionFriendlyKilledTime"], p_Score.Number("deathTime"));
        Set(p_Edits, p_Target, ["spawnProtectionCheckAllTeams"], p_Score.Is("allTeams"));
    }

    /// <summary>Sets the spawn protection in a sub-world of a mode and in the prefabs that it refers to.</summary>
    static void SpawnProtection(List<object> p_Edits, ReadyObject p_Score, DatabasePartitionBase p_Part,
        Func<ICtrRef<object>, DatabasePartitionBase> p_Partition, HashSet<GUID> p_Seen)
    {
        if (!p_Seen.Add(p_Part.PartitionGuid))
            return;

        OwnSpawnProtection(p_Edits, p_Score, p_Part);

        foreach (var s_Reference in p_Part.Instances.OfType<IReferenceObjectData>())
        {
            if (s_Reference.Blueprint.IsNull())
                continue;

            var s_Logic = p_Partition(s_Reference.Blueprint);
            if (s_Logic.PrimaryInstance is IPrefabBlueprint)
                SpawnProtection(p_Edits, p_Score, s_Logic, p_Partition, p_Seen);
        }
    }

    static void Wire(List<object> p_Edits, object p_Owner, object p_Source, int p_From, object p_Target, int p_To)
    {
        Add(p_Edits, p_Owner, ["propertyConnections"], "PropertyConnection", new
        {
            source = new { value = p_Source },
            sourceFieldId = new { value = p_From },
            target = new { value = p_Target },
            targetFieldId = new { value = p_To },
        });
    }

    static void WireLink(List<object> p_Edits, object p_Owner, object p_Source, int p_From, object p_Target, int p_To)
    {
        Add(p_Edits, p_Owner, ["linkConnections"], "LinkConnection", new
        {
            source = new { value = p_Source },
            sourceFieldId = new { value = p_From },
            target = new { value = p_Target },
            targetFieldId = new { value = p_To },
        });
    }

    /// <summary>Gives a transform to one place of a prefab, in the axes of the level.</summary>
    /// <param name="p_Field">The field of the prefab for it.</param>
    static void PlaceTransform(List<object> p_Edits, DatabasePartitionBase p_Part, ISubWorldData p_World, DatabasePartitionBase p_Layer,
        IReferenceObjectData p_Place, int p_Field, LinearTransform p_At)
    {
        var s_Value = LevelComposer.Format(LevelComposer.ToLocal(p_At, p_Place.BlueprintTransform));
        if (Value(p_Edits, p_Part, p_World, p_Field, s_Value, ((DataContainerBase)p_Place).InstanceId))
            return;

        // The sub-world does not give this field to each place. Jets and some stages of Rush are examples.
        var s_World = Ref(p_Part, p_World);
        var s_Input = Id($"{((DataContainerBase)p_Place).InstanceId}/{p_Field}");
        Input(p_Edits, s_World, s_Input, s_Value);
        Wire(p_Edits, s_World, Ref(p_World.Descriptor), s_Input, Ref(p_Layer, p_Place), p_Field);
    }

    /// <summary>
    /// Gives the deployment cameras in one game mode of a level the views of the ready-made ones. The spawn screen shows the
    /// camera whose NameId is the LocationNameSid of the selected spawn. Most prefabs take both from one field, so the camera
    /// has to stay, and the place of the prefab gets another view.
    /// </summary>
    sealed class DeploymentViews(List<object> p_Edits, string p_Mode, List<ReadyObject> p_Cameras,
        Func<ICtrRef<object>, DatabasePartitionBase> p_Partition)
    {
        // Several places share the camera of one prefab.
        readonly HashSet<DataContainerId> m_Seen = [];

        public void Apply(DatabasePartitionBase p_Part, ISubWorldData p_World)
        {
            foreach (var s_Reference in p_Part.Instances.OfType<IWorldPartReferenceObjectData>())
            {
                var s_Layer = p_Partition(s_Reference.Blueprint);
                LayerCameras(s_Layer, s_Reference.BlueprintTransform);

                foreach (var s_Place in s_Layer.Instances.OfType<IReferenceObjectData>())
                {
                    if (s_Place.Blueprint.IsNull())
                        continue;

                    var s_Prefab = p_Partition(s_Place.Blueprint);
                    if (s_Prefab.PrimaryInstance is not IPrefabBlueprint s_Blueprint)
                        continue;

                    if (p_Mode == "AirSuperiority0")
                        JetCamera(p_Part, p_World, s_Layer, s_Place, s_Prefab, s_Blueprint);
                    else
                        PrefabCameras(p_Part, p_World, s_Layer, s_Place, s_Prefab, s_Blueprint);
                }
            }
        }

        /// <summary>Wake Island has the spawns and cameras of its bases outside a prefab.</summary>
        void LayerCameras(DatabasePartitionBase p_Layer, ILinearTransform p_Frame)
        {
            foreach (var s_Camera in p_Layer.Instances.OfType<ICameraEntityData>())
            {
                if (!s_Camera.NameId.Contains("_HQ_", StringComparison.Ordinal))
                    continue;

                var s_Spawn = p_Layer.Instances.OfType<ICharacterSpawnReferenceObjectData>()
                    .First(p_Spawn => p_Spawn.LocationNameSid == s_Camera.NameId);
                if (CameraFor(p_Cameras, TeamName(s_Spawn)) is not { } s_View)
                    continue;

                var s_Local = LevelComposer.ToLocal(ViewTransform(s_View), p_Frame);
                Set(p_Edits, Ref(p_Layer, s_Camera), ["transform"], new
                {
                    left = Vector(s_Local.right),
                    up = Vector(s_Local.up),
                    forward = Vector(s_Local.forward),
                    trans = Vector(s_Local.trans),
                });
                Angle(Ref(p_Layer, s_Camera), s_View);
            }

            static object Vector(IVec3 p_Vector) => new { p_Vector.x, p_Vector.y, p_Vector.z };
        }

        void PrefabCameras(DatabasePartitionBase p_Part, ISubWorldData p_World, DatabasePartitionBase p_Layer,
            IReferenceObjectData p_Place, DatabasePartitionBase p_Prefab, IPrefabBlueprint p_Blueprint)
        {
            foreach (var s_Link in p_Blueprint.PropertyConnections)
            {
                if (s_Link.TargetFieldId != Id("Transform") || p_Prefab.FindInstance(s_Link.Target.InstanceId) is not ICameraEntityData s_Camera)
                    continue;

                if (TeamOf(p_World, p_Place, p_Prefab, p_Blueprint, s_Camera, s_Link.SourceFieldId) is not { } s_Team ||
                    CameraFor(p_Cameras, s_Team) is not { } s_View)
                    continue;

                PlaceTransform(p_Edits, p_Part, p_World, p_Layer, p_Place, s_Link.SourceFieldId, ViewTransform(s_View));
                if (m_Seen.Add(((DataContainerBase)s_Camera).InstanceId))
                    Angle(Ref(p_Prefab, s_Camera), s_View);
            }
        }

        /// <summary>The team that sees a camera when it deploys, or null for another camera, such as that of a flag.</summary>
        string? TeamOf(ISubWorldData p_World, IReferenceObjectData p_Place, DatabasePartitionBase p_Prefab, IPrefabBlueprint p_Blueprint,
            ICameraEntityData p_Camera, int p_View)
        {
            if (p_View is c_TeamDeathmatchView or c_SquadDeathmatchView or c_DominationView)
                return c_BothTeams;

            if (RushTeam(p_Camera) is { } s_RushTeam)
                return s_RushTeam;

            var s_Name = p_Blueprint.PropertyConnections.FirstOrDefault(p_Link =>
                p_Link.Target.InstanceId.Equals(((DataContainerBase)p_Camera).InstanceId) && p_Link.TargetFieldId == Id("NameId"));
            if (s_Name?.SourceFieldId is c_USFlagBaseName)
                return "us";
            if (s_Name?.SourceFieldId is c_RUFlagBaseName)
                return "ru";

            if (!p_Prefab.Instances.OfType<ICapturePointEntityData>().Any(p_Point => p_Point.CapturableType == CapturableType.CTUnableToChangeTeam))
                return null;

            var s_Spawn = p_Prefab.Instances.OfType<ICharacterSpawnReferenceObjectData>().FirstOrDefault()
                ?? throw new BuildException(BuildError.InvalidInput, $"No spawn for the camera of {p_Blueprint.Name} in {p_Mode}.", Field: "world.rules");
            if (s_Spawn.Team != TeamId.TeamNeutral)
                return TeamName(s_Spawn);

            // The oldest maps have one prefab for the bases of both teams. The sub-world gives each place the name of its team.
            var s_PlaceName = p_World.PropertyConnections.FirstOrDefault(p_Link =>
                p_Link.Target.InstanceId.Equals(((DataContainerBase)p_Place).InstanceId) && p_Link.TargetFieldId == c_BaseViewName);
            return s_PlaceName?.SourceFieldId switch
            {
                c_USBaseViewName => "us",
                c_RUBaseViewName => "ru",
                _ => throw new BuildException(BuildError.InvalidInput, $"No team for the camera of {p_Blueprint.Name} in {p_Mode}.", Field: "world.rules"),
            };
        }

        /// <summary>
        /// A jet of Air Superiority spawns with its team, and its prefab has a camera without a field for its transform. The
        /// prefab gets that field, because its places have other angles and heights.
        /// </summary>
        void JetCamera(DatabasePartitionBase p_Part, ISubWorldData p_World, DatabasePartitionBase p_Layer,
            IReferenceObjectData p_Place, DatabasePartitionBase p_Prefab, IPrefabBlueprint p_Blueprint)
        {
            if (p_Prefab.Instances.OfType<ICameraEntityData>().SingleOrDefault() is not { } s_Camera)
                return;

            var s_Spawn = p_Prefab.Instances.OfType<ICharacterSpawnReferenceObjectData>().Single();
            if (CameraFor(p_Cameras, TeamName(s_Spawn)) is not { } s_View)
                return;

            var s_Field = Id("DeployView");
            if (m_Seen.Add(((DataContainerBase)s_Camera).InstanceId))
            {
                var s_Owner = Ref(p_Prefab, p_Blueprint);
                Input(p_Edits, s_Owner, s_Field, LevelComposer.Format(s_Camera.Transform));
                Wire(p_Edits, s_Owner, Ref(p_Blueprint.Descriptor), s_Field, Ref(p_Prefab, s_Camera), Id("Transform"));
                Angle(Ref(p_Prefab, s_Camera), s_View);
            }

            PlaceTransform(p_Edits, p_Part, p_World, p_Layer, p_Place, s_Field, ViewTransform(s_View));
        }

        void Angle(object p_Camera, ReadyObject p_View) => Set(p_Edits, p_Camera, ["fov"], p_View.Number("fov"));

        static LinearTransform ViewTransform(ReadyObject p_View) => Map.Place(ViewPlace(p_View), p_View.Y);
    }

    sealed partial class Map
    {
        /// <summary>The view of a team on the spawn screen: that of its ready-made camera, or else one over the place.</summary>
        /// <param name="p_At">The middle of this prefab without it.</param>
        public LinearTransform Deployment(string p_Team, double[]? p_At = null)
        {
            if (CameraFor(Ready, p_Team) is { } s_View)
                return At(ViewPlace(s_View));

            return p_At == null ? Overview() : At(p_At, Overview());
        }

        /// <summary>Gives a camera the angle of the ready-made one of a team, if there is one.</summary>
        void SetAngle(ICameraEntityData p_Camera, string p_Team)
        {
            if (CameraFor(Ready, p_Team) is { } s_View)
                p_Camera.Fov = (float)s_View.Number("fov");
        }

        /// <summary>Each team sees a flag through a camera of its own, which has the name of the flag for that team.</summary>
        void FlagAngles(DatabasePartitionBase p_Letter)
        {
            var s_Blueprint = (IPrefabBlueprint)p_Letter.PrimaryInstance;
            foreach (var s_Link in s_Blueprint.PropertyConnections)
            {
                if (s_Link.TargetFieldId != Id("NameId") || p_Letter.FindInstance(s_Link.Target.InstanceId) is not ICameraEntityData s_Camera)
                    continue;

                SetAngle(s_Camera, s_Link.SourceFieldId == c_FlagNameTeam1 ? "us" : "ru");
            }
        }

        /// <summary>What has the spawn protection of a flag or base: itself, or else the score rule.</summary>
        ReadyObject? ProtectionFor(ReadyObject? p_Set) =>
            IsProtected(p_Set) ? p_Set : Ready.LastOrDefault(p_Object => p_Object.Type == "score" && IsProtected(p_Object));

        static void ProtectSpawns(DatabasePartitionBase p_Part, ReadyObject p_Protection)
        {
            foreach (var s_Spawn in p_Part.Instances.OfType<ICharacterSpawnReferenceObjectData>())
                ProtectSpawn(s_Spawn, p_Protection);
        }

        static void ProtectSpawn(ICharacterSpawnReferenceObjectData p_Spawn, ReadyObject p_Protection)
        {
            p_Spawn.SpawnProtectionRadius = (float)p_Protection.Number("enemy");
            p_Spawn.SpawnProtectionFriendlyKilledCount = (uint)p_Protection.Whole("deaths");
            p_Spawn.SpawnProtectionFriendlyKilledTime = (float)p_Protection.Number("deathTime");
            p_Spawn.SpawnProtectionCheckAllTeams = p_Protection.Is("allTeams");
        }

        /// <summary>Makes the copy of the level's spawner that has the spawn protection of a base.</summary>
        public void ProtectedRushSpawner(ReadyObject p_Base)
        {
            var s_Source = Open(p_Base.Rush!.Spawner!);
            ProtectSpawns(s_Source, p_Base);

            foreach (var s_Camera in s_Source.Instances.OfType<ICameraEntityData>())
            {
                if (RushTeam(s_Camera) is { } s_Team)
                    SetAngle(s_Camera, s_Team);
            }

            var s_Id = AssetIds.Reference(AssetIds.For(p_Base.Id, "stage spawner"));
            m_Own.Add(NewLevel.Moved(s_Id, $"{m_Blueprint.Name}_spawn_{p_Base.Id}", s_Source));
        }

        /// <summary>
        /// Places a prefab that has spawns and their cameras. Spawn protection and the angle of a camera have no field, so it
        /// is a copy when a ready-made object sets them.
        /// </summary>
        /// <param name="p_Team">The team of the prefab, or <see cref="c_BothTeams"/>.</param>
        /// <param name="p_Set">The base that uses it.</param>
        /// <param name="p_Spawner">The prefab inside it that has its spawner, if it does not have that itself.</param>
        public ICtrRef<IDataContainer> SpawnPrefab(string p_Name, string p_Asset, string p_Team, ReadyObject? p_Set = null, double[]? p_At = null,
            string? p_Spawner = null)
        {
            var s_Protection = ProtectionFor(p_Set);
            if (s_Protection == null && CameraFor(Ready, p_Team) == null)
                return Prefab(p_Name, p_Asset, p_At ?? m_Origin);

            var s_Source = Open(p_Asset);
            if (s_Protection != null && p_Spawner != null)
            {
                var s_Spawner = Open(p_Spawner);
                ProtectSpawns(s_Spawner, s_Protection);
                UseCopy(s_Source, s_Spawner, SpawnCopy(p_Name + " spawner", s_Spawner));
            }
            else if (s_Protection != null)
                ProtectSpawns(s_Source, s_Protection);

            foreach (var s_Camera in s_Source.Instances.OfType<ICameraEntityData>())
                SetAngle(s_Camera, RushTeam(s_Camera) ?? p_Team);

            return Reference(p_Name, SpawnCopy(p_Name, s_Source), At(p_At ?? m_Origin));
        }

        DatabasePartitionBase SpawnCopy(string p_Name, DatabasePartitionBase p_Prefab)
        {
            var s_Copy = NewLevel.Moved(Key(p_Name + " settings"), $"{m_Blueprint.Name}_spawn_{p_Name.Replace(' ', '_')}", p_Prefab);
            m_Own.Add(s_Copy);

            return s_Copy;
        }
    }
}
