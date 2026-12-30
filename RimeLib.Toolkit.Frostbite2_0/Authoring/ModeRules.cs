using Rime.Serialization.Types;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Shared;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <remarks>
/// This part has what ready-made objects change in the game's own data. Each change is an edit for MapEditor: a target, the path
/// of a field and its new value.
/// </remarks>
public partial class LevelModes
{
    public IReadOnlyDictionary<string, List<object>> NewRules(DatabasePartitionBase p_Level, IReadOnlyList<ReadyObject> p_Ready,
        Func<string, DatabasePartitionBase> p_Open)
    {
        var s_Edits = new Dictionary<string, List<object>>();
        var s_Rules = p_Ready.Where(p_Object => p_Object.Type is "border" or "score" or "station").ToList();
        foreach (var s_Mode in s_Rules.SelectMany(p_Object => p_Object.Modes).Distinct())
        {
            var s_List = ForMode(s_Edits, s_Mode);
            var s_Objects = s_Rules.Where(p_Object => p_Object.Modes.Contains(s_Mode)).ToList();
            if (s_Objects.Any(p_Object => p_Object.Type == "station"))
                StationSettings(s_List, p_Open(c_Setups + "full_rush_level_v3"), Stations(s_Objects, IsSquad(s_Mode)));

            var s_Borders = s_Objects.Where(p_Object => p_Object.Type == "border").ToList();
            Height(s_List, p_Level, s_Borders);
            foreach (var s_Score in s_Objects.Where(p_Object => p_Object.Type == "score"))
            {
                Kills(s_List, s_Mode, s_Score, p_Open);

                // The flags of the map use this prefab of the game. The ready-made ones have a copy.
                if (IsProtected(s_Score) && s_Mode.StartsWith("Conquest", StringComparison.Ordinal))
                    OwnSpawnProtection(s_List, s_Score, p_Open(c_Components + "capturepointprefabflagpole"));
            }

            var s_Logic = IsRush(s_Mode) ? c_Components + "base_rush"
                : IsDeathmatch(s_Mode) || s_Mode == "GunMaster0" ? "gameplay/gamemodes/deathmatch"
                : s_Mode == "CaptureTheFlag0" ? "xp5/gameplay/gamemodes/sng_2teams"
                : "gameplay/gamemodes/conquest";
            foreach (var s_Border in s_Borders)
                OwnReturnTime(s_List, s_Border, p_Open(s_Logic));
        }

        return s_Edits;
    }

    public IReadOnlyDictionary<string, List<object>> Rules(LevelWorldRequest p_Request, IEngineMounter p_Mounter, IPartitionConverter p_Reader,
        Func<double[][], AssetReference> p_Picture)
    {
        var s_Parts = new Dictionary<GUID, DatabasePartitionBase>();
        DatabasePartitionBase Read(string p_Name)
        {
            var s_Key = p_Name.ToLowerInvariant();
            if (!p_Mounter.TryGetPartition(s_Key, out var s_Asset))
                throw new BuildException(BuildError.InvalidInput, $"The game has no '{p_Name}'.", Field: "world.rules");

            var s_Part = p_Reader.FromPartitionObject(s_Key, s_Asset.FirstVariant);
            s_Parts[s_Part.PartitionGuid] = s_Part;
            return s_Part;
        }

        DatabasePartitionBase Part(ICtrRef<object> p_Ref)
        {
            if (s_Parts.TryGetValue(p_Ref.PartitionGuid, out var s_Part))
                return s_Part;

            if (!p_Mounter.TryGetPartitionByGuid(p_Ref.PartitionGuid, out var s_Name, out _))
                throw new BuildException(BuildError.InvalidInput, $"The game has no partition {p_Ref.PartitionGuid}.", Field: "world.rules");

            return Read(s_Name);
        }

        DataContainerBase? Find(ICtrRef<object> p_Ref) => p_Ref.IsNull() ? null : Part(p_Ref).FindInstance(p_Ref.InstanceId);

        var s_Level = Read(p_Request.LevelName!);
        var s_Rules = p_Request.Rules ?? [];
        var s_Result = new Dictionary<string, List<object>>();
        foreach (var s_Mode in s_Rules.SelectMany(p_Object => p_Object.Modes).Append(p_Request.OpenMode!).Distinct())
        {
            var s_List = ForMode(s_Result, s_Mode);
            var s_Score = s_Rules.LastOrDefault(p_Object => p_Object.Type == "score" && p_Object.Modes.Contains(s_Mode));
            if (s_Score != null)
                Kills(s_List, s_Mode, s_Score, Read);

            var s_Borders = s_Rules.Where(p_Object => p_Object.Type == "border" && p_Object.Modes.Contains(s_Mode)).ToList();
            Height(s_List, s_Level, s_Borders);

            // Only the open mode gets flags and bases.
            var s_Placed = s_Mode == p_Request.OpenMode ? p_Request.Mode?.ReadyObjects ?? [] : [];
            var s_Flags = s_Placed.Where(p_Object => p_Object.Type == "flag").ToList();
            var s_Bases = s_Placed.Where(p_Object => p_Object.Type == "base").ToList();

            if (IsRush(s_Mode))
            {
                foreach (var s_Base in s_Bases)
                    s_Base.Rush = new RushSettings();
            }

            var s_Cameras = s_Rules.Where(p_Object => IsDeploymentCamera(p_Object) && p_Object.Modes.Contains(s_Mode)).ToList();
            var s_Stations = Stations(s_Placed, IsSquad(s_Mode));
            var s_Views = new DeploymentViews(s_List, s_Mode, s_Cameras, Part);
            var s_Protected = new HashSet<GUID>();
            var s_Worlds = new List<DatabasePartitionBase>();
            AddSubWorlds(s_Level, s_Mode, s_Worlds, Read);
            foreach (var s_World in s_Worlds)
            {
                var s_Data = (ISubWorldData)s_World.PrimaryInstance;
                if (s_Score != null)
                    Tickets(s_List, s_Mode, s_Score, s_World, s_Data, Read);

                if (IsProtected(s_Score))
                    SpawnProtection(s_List, s_Score, s_World, Part, s_Protected);

                if (s_Cameras.Count > 0)
                    s_Views.Apply(s_World, s_Data);

                if (s_Stations.Count > 0)
                    RushStations(s_List, s_World, s_Data, IsSquad(s_Mode), s_Stations, s_Bases, s_Borders, Part, p_Picture);

                if (s_Flags.Count > 0)
                    CountFlags(s_List, s_World, s_Data, s_Flags);

                if (s_Borders.Count > 0 || s_Bases.Count > 0)
                    Areas(s_List, s_Borders, s_Bases, s_Data, Part, Find, p_Picture);

                foreach (var s_Base in s_Bases.Where(p_Object => p_Object.Rush != null))
                    RushBase(s_List, s_World, s_Data, s_Base, s_Placed, Find, Part);
            }
        }

        return s_Result;
    }

    static bool IsRush(string p_Mode) => p_Mode.Contains("Rush", StringComparison.OrdinalIgnoreCase);

    static bool IsDeathmatch(string p_Mode) => p_Mode.Contains("DeathMatch", StringComparison.OrdinalIgnoreCase);

    static bool IsSquad(string p_Mode) => p_Mode.StartsWith("Squad", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Finds the sub-worlds that a level loads only in some game modes, this one among them. A level can also name some that
    /// the game does not have on PC.
    /// </summary>
    static void AddSubWorlds(DatabasePartitionBase p_World, string p_Mode, List<DatabasePartitionBase> p_Worlds,
        Func<string, DatabasePartitionBase> p_Read)
    {
        foreach (var s_Reference in p_World.Instances.OfType<ISubWorldReferenceObjectData>())
        {
            if (!s_Reference.IsWin32SubLevel || s_Reference.InclusionSettings.IsNull() ||
                p_World.FindInstance(s_Reference.InclusionSettings.InstanceId) is not ISubWorldInclusionSettings s_Settings)
                continue;

            if (!s_Settings.Settings.Any(p_Setting => p_World.FindInstance(p_Setting.InstanceId) is ISubWorldInclusionSetting s_Setting &&
                s_Setting.EnabledOptions.Contains(p_Mode, StringComparer.OrdinalIgnoreCase)))
                continue;

            var s_Child = p_Read(s_Reference.BundleName);
            p_Worlds.Add(s_Child);
            AddSubWorlds(s_Child, p_Mode, p_Worlds, p_Read);
        }
    }

    static List<object> ForMode(Dictionary<string, List<object>> p_Edits, string p_Mode)
    {
        var s_Key = p_Mode.ToLowerInvariant();
        if (!p_Edits.TryGetValue(s_Key, out var s_List))
            p_Edits.Add(s_Key, s_List = []);

        return s_List;
    }

    /// <summary>The prefab of the ready-made objects. MapEditor puts in the reference to it.</summary>
    static readonly object s_ReadyPrefab = new { @object = "ready", mode = true };

    static object Ref(DatabasePartitionBase p_Part, IDataContainer p_Data) =>
        new { partition = new Guid(p_Part.PartitionGuid.Id), instance = ((DataContainerBase)p_Data).InstanceId.ToString() };

    static object Ref(ICtrRef<object> p_Ref) => new { partition = new Guid(p_Ref.PartitionGuid.Id), instance = p_Ref.InstanceId.ToString() };

    static void Set(List<object> p_Edits, object p_Target, object[] p_Path, object p_Value) =>
        p_Edits.Add(new { label = "Ready-made object", op = "set", target = p_Target, path = p_Path, value = p_Value });

    /// <summary>Adds an element to an array of a sub-world.</summary>
    /// <param name="p_Fields">Each field of the element as an object with a value.</param>
    static void Add(List<object> p_Edits, object p_Target, object[] p_Path, string p_Type, object p_Fields) =>
        p_Edits.Add(new { label = "Ready-made object", op = "add", target = p_Target, path = p_Path, element = new { type = p_Type, fields = p_Fields } });

    /// <summary>A level has one flight height, so the lowest of its borders counts. 0 keeps the one of the level.</summary>
    static void Height(List<object> p_Edits, DatabasePartitionBase p_Level, IEnumerable<ReadyObject> p_Borders)
    {
        var s_Height = p_Borders.Select(p_Border => p_Border.Number("height")).Where(p_Height => p_Height > 0).DefaultIfEmpty().Min();
        if (s_Height > 0)
            Set(p_Edits, Ref(p_Level, (IDataContainer)p_Level.PrimaryInstance), ["maxVehicleHeight"], s_Height);
    }

    static void Kills(List<object> p_Edits, string p_Mode, ReadyObject p_Score, Func<string, DatabasePartitionBase> p_Open)
    {
        if (!IsDeathmatch(p_Mode))
            return;

        var s_Squad = IsSquad(p_Mode);
        var s_Part = p_Open(c_Setups + (s_Squad ? "full_squaddeathmatch_novehicles" : "full_teamdeathmatch"));
        foreach (var s_Counter in s_Part.Instances.OfType<IKillCounterEntityData>())
            Set(p_Edits, Ref(s_Part, s_Counter), ["maxKillCount"], p_Score.Whole(s_Squad ? "kills2" : "kills"));
    }

    /// <summary>Sets the tickets in a sub-world of the mode.</summary>
    static void Tickets(List<object> p_Edits, string p_Mode, ReadyObject p_Score, DatabasePartitionBase p_World, ISubWorldData p_Data,
        Func<string, DatabasePartitionBase> p_Open)
    {
        if (p_Mode.Contains("Conquest", StringComparison.OrdinalIgnoreCase))
        {
            Value(p_Edits, p_World, p_Data, c_TicketsTeam1, "Int32 " + p_Score.Whole("us"));
            Value(p_Edits, p_World, p_Data, c_TicketsTeam2, "Int32 " + p_Score.Whole("ru"));
        }
        else if (IsRush(p_Mode))
        {
            var s_Lives = p_Score.Whole(IsSquad(p_Mode) ? "lives2" : "lives");
            if (Value(p_Edits, p_World, p_Data, c_TicketsAttackers, "Int32 " + s_Lives))
                return;

            // Some maps of the game, such as Grand Bazaar, have a prefab for Rush without that field.
            var s_Part = p_Open("gameplay/gamemodes/rush");
            foreach (var s_Counter in s_Part.Instances.OfType<ILifeCounterEntityData>().Where(p_Counter => p_Counter.Attacker))
                Set(p_Edits, Ref(s_Part, s_Counter), ["startingLifeCount"], s_Lives);
        }
    }

    /// <summary>Makes the level's own flags count as much as they do together with the ready-made ones.</summary>
    static void CountFlags(List<object> p_Edits, DatabasePartitionBase p_World, ISubWorldData p_Data, List<ReadyObject> p_Flags)
    {
        var s_Field = Id("AreaValue");
        var s_Count = p_Data.PropertyConnections.Count(p_Link => p_Link.TargetFieldId == s_Field);
        if (s_Count == 0)
            return;

        foreach (var s_Flag in p_Flags)
            s_Flag.StockFlags += s_Count;

        Value(p_Edits, p_World, p_Data, s_Field, "Int32 " + AreaValue(s_Count + p_Flags.Count));
    }

    /// <summary>Gives a field of the mode's prefabs a value.</summary>
    /// <param name="p_Instance">The place of the only prefab that gets it, or null for all of them.</param>
    /// <returns>Whether the sub-world sets that field.</returns>
    static bool Value(List<object> p_Edits, DatabasePartitionBase p_World, ISubWorldData p_Data, int p_Field,
        string p_Value, DataContainerId? p_Instance = null)
    {
        var s_Target = Ref(p_World, p_Data);
        var s_Input = p_Instance == null ? p_Field : Id($"{p_Instance}/{p_Field}");
        var s_Added = false;
        for (var i = 0; i < p_Data.PropertyConnections.Count; i++)
        {
            var s_Wire = p_Data.PropertyConnections[i];
            if (s_Wire.TargetFieldId != p_Field || p_Instance != null && !s_Wire.Target.InstanceId.Equals(p_Instance))
                continue;

            // Some levels give both teams one field. Give each side a field of its own.
            Set(p_Edits, s_Target, ["propertyConnections", i + 1, "sourceFieldId"], s_Input);
            if (s_Added)
                continue;

            s_Added = true;
            Input(p_Edits, s_Target, s_Input, p_Value);
        }

        return s_Added;
    }

    /// <summary>Gives a sub-world or prefab a field with a value.</summary>
    static void Input(List<object> p_Edits, object p_Target, int p_Input, string p_Value)
    {
        Add(p_Edits, p_Target, ["descriptor", "fields"], "DataField", new
        {
            id = new { value = p_Input },
            value = new { value = p_Value },
            accessType = new { value = (int)FieldAccessType.FieldAccessType_Target },
        });
    }

    static bool Matches(ReadyObject p_Object, ICombatAreaTriggerEntityData p_Area) =>
        p_Object.Text("team") == "any" || !p_Area.IsTeamSpecific || Team(p_Object) == p_Area.Team;

    /// <summary>Gives the combat areas of a sub-world the corners of the borders, and the bases what they need to know of them.</summary>
    static void Areas(List<object> p_Edits, List<ReadyObject> p_Borders, List<ReadyObject> p_Bases, ISubWorldData p_World,
        Func<ICtrRef<object>, DatabasePartitionBase> p_Partition, Func<ICtrRef<object>, DataContainerBase?> p_Find, Func<double[][], AssetReference> p_Picture)
    {
        foreach (var s_Link in p_World.LinkConnections)
        {
            if (!s_AreaLinks.TryGetValue(s_Link.SourceFieldId, out var s_Area) || p_Find(s_Link.Target) is not IVolumeVectorShapeData s_Shape)
                continue;

            var s_Border = BorderOf(p_Borders, s_Area);
            var s_Corners = s_Border == null
                ? s_Shape.Points.Select(p_Point => new double[] { p_Point.x, p_Point.z }).ToArray()
                : Corners(s_Border);

            if (s_Border != null)
            {
                var s_Y = s_Shape.Points[0].y;
                Set(p_Edits, Ref(s_Link.Target), ["points"], s_Corners.Select(p_Point => new { x = p_Point[0], y = s_Y, z = p_Point[1] }).ToList());

                foreach (var s_End in p_World.LinkConnections.Where(p_End => p_End.Source.InstanceId == s_Link.Source.InstanceId &&
                    p_End.SourceFieldId == s_Area.Picture && p_Find(p_End.Target) is IUICombatAreaEntityData))
                {
                    var s_Asset = p_Picture(s_Corners);
                    Set(p_Edits, Ref(s_End.Target), ["asset"], new { partition = s_Asset.Partition, instance = s_Asset.Instance });
                }

                if (p_Find(s_Link.Source) is IReferenceObjectData s_Logic && !s_Logic.Blueprint.IsNull())
                    ReturnTime(p_Edits, s_Border, p_Partition(s_Logic.Blueprint), p_Partition);
            }

            foreach (var s_Base in p_Bases.Where(p_Object => p_Object.Is("enemies") && IsInStage(p_Object, s_Area.Stage)))
                if (s_Area.Team != Team(s_Base))
                    s_Base.OpponentArea = s_Corners;
        }
    }

    static void OwnReturnTime(List<object> p_Edits, ReadyObject p_Border, DatabasePartitionBase p_Part)
    {
        foreach (var s_Area in p_Part.Instances.OfType<ICombatAreaTriggerEntityData>())
            if (Matches(p_Border, s_Area))
                Set(p_Edits, Ref(p_Part, s_Area), ["timeToReturn"], p_Border.Whole("time"));
    }

    /// <summary>Sets the time in the logic of a mode and in the prefabs that it refers to.</summary>
    static void ReturnTime(List<object> p_Edits, ReadyObject p_Border, DatabasePartitionBase p_Part,
        Func<ICtrRef<object>, DatabasePartitionBase> p_Partition)
    {
        OwnReturnTime(p_Edits, p_Border, p_Part);

        foreach (var s_Reference in p_Part.Instances.OfType<IReferenceObjectData>())
        {
            if (s_Reference.Blueprint.IsNull())
                continue;

            var s_Logic = p_Partition(s_Reference.Blueprint);
            if (s_Logic.Instances.OfType<ICombatAreaTriggerEntityData>().Any())
                ReturnTime(p_Edits, p_Border, s_Logic, p_Partition);
        }
    }

    /// <summary>Links a base to the spawner of its stage, and its protection to what tells that the stage is played.</summary>
    static void RushBase(List<object> p_Edits, DatabasePartitionBase p_Part, ISubWorldData p_World, ReadyObject p_Base,
        IReadOnlyList<ReadyObject> p_Objects, Func<ICtrRef<object>, DataContainerBase?> p_Find,
        Func<ICtrRef<object>, DatabasePartitionBase> p_Partition)
    {
        if (p_Base.Rush!.HasSpawner)
            return;

        var s_Field = ActiveField(p_Base);
        var s_FieldOfTeam = Team(p_Base) == TeamId.Team1 ? c_AttackerEnabled : c_DefenderEnabled;
        var s_Fields = p_World.PropertyConnections.Where(p_Link => p_Link.SourceFieldId == s_Field);
        var s_Gates = s_Fields
            .Where(p_Link => p_Link.TargetFieldId == Id("In") || p_Link.TargetFieldId == Id("In1"))
            .Select(p_Link => p_Link.Target.InstanceId).ToHashSet();
        var s_Links = p_World.PropertyConnections.Where(p_Link => s_Gates.Contains(p_Link.Source.InstanceId) &&
            (p_Link.TargetFieldId == Id("Enabled") || p_Link.TargetFieldId == s_FieldOfTeam));

        // Some stages connect the active field directly. Others switch on vehicles as well as a spawner.
        var s_Wire = s_Fields.FirstOrDefault(p_Link => p_Link.TargetFieldId == s_FieldOfTeam) ??
            s_Links.FirstOrDefault(p_Link => p_Link.TargetFieldId == s_FieldOfTeam ||
                p_Find(p_Link.Target) is ICharacterSpawnReferenceObjectData);
        if (s_Wire == null)
            return;

        p_Base.Rush.HasSpawner = true;
        var s_Spawner = s_Wire.Target;
        var s_SpawnLinks = s_BaseSpawns;
        if (s_Wire.TargetFieldId == s_FieldOfTeam)
        {
            s_SpawnLinks = Team(p_Base) == TeamId.Team1 ? c_AttackerSpawns : c_DefenderSpawns;
            if (IsProtected(p_Base))
            {
                var s_Reference = (IReferenceObjectData)p_Find(s_Spawner)!;
                var s_Source = p_Partition(s_Reference.Blueprint);
                p_Base.Rush.Spawner = ((IPrefabBlueprint)s_Source.PrimaryInstance).Name;
                Set(p_Edits, Ref(s_Spawner), ["blueprint"], new
                {
                    partition = AssetIds.For(p_Base.Id, "stage spawner"),
                    instance = s_Reference.Blueprint.InstanceId.ToString(),
                });
            }
        }
        else if (IsProtected(p_Base))
            ProtectedSpawn(p_Edits, p_Base, Ref(s_Spawner));

        var s_Owner = Ref(p_Part, p_World);
        var s_Vehicles = VehiclesOf(p_Objects, p_Base.Id).Select(p_Object => (From: Id("Vehicles"), To: p_Object.Id));
        foreach (var (s_From, s_To) in s_Vehicles.Prepend((s_SpawnLinks, p_Base.Id)))
            WireLink(p_Edits, s_Owner, Ref(s_Spawner), s_From, s_ReadyPrefab, Id(s_To));

        if (p_Base.Is("enemies"))
            Wire(p_Edits, s_Owner, Ref(s_Wire.Source), s_Wire.SourceFieldId, s_ReadyPrefab, Id(p_Base.Id + " active"));
    }
}
