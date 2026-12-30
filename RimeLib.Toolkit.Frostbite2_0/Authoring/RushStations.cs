using System.Globalization;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Shared;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <remarks>This part has the stations of Rush, and the stages that a level of the game does not have.</remarks>
public partial class LevelModes
{
    // The fields for the seconds that a player holds the key at a station.
    const int c_ArmTime = -1787899064;
    const int c_DefuseTime = 1576431478;

    // The fields and links of the prefab that has the spawns of a stage.
    const int c_AttackerEnabled = -1672568064;
    const int c_AttackerSpawns = -477309074;
    const int c_DefenderEnabled = -1923891201;
    const int c_DefenderSpawns = 667688558;

    /// <summary>The event of the logic that ends the black screen.</summary>
    const int c_FadeIn = 293085142;

    /// <summary>By stage, the fields of the older logic for the places of the icon that each team sees.</summary>
    static readonly int[][] s_DeploymentIcons =
    [
        [1044685312, 1850230188], [-892853806, 1819423344], [1807994641, 985376950], [1370286440, -1195932302], [-795976055, -2139001875],
    ];

    /// <summary>In meters above the place of a base.</summary>
    const float c_IconHeight = 2;

    /// <summary>By output of a station, the event of the game.</summary>
    static readonly Dictionary<string, string> s_StationEvents = new()
    {
        ["armed"] = "CrateArmed",
        ["defused"] = "CrateDisarmed",
        ["destroyed"] = "CrateDestroyed",
    };

    /// <summary>The stations by the field of the logic for their place.</summary>
    static Dictionary<int, ReadyObject> Stations(IEnumerable<ReadyObject> p_Ready, bool p_Squad)
    {
        var s_Stations = new Dictionary<int, ReadyObject>();
        foreach (var s_Station in p_Ready.Where(p_Object => p_Object.Type == "station"))
        {
            var s_Stage = Stage(s_Station);
            var s_Letter = s_Station.Text("letter");
            if (s_Stage < 1 || s_Stage > s_Steps.Length || s_Letter is not ("A" or "B") || p_Squad && s_Letter == "B")
                throw new BuildException(BuildError.InvalidInput, $"Choose a station of this mode for {s_Station.Name}.", Field: "world.readyObjects");

            var s_Step = s_Steps[s_Stage - 1];
            if (!s_Stations.TryAdd(s_Letter == "A" ? s_Step.StationA : s_Step.StationB, s_Station))
                throw new BuildException(BuildError.InvalidInput, $"Two stations use {s_Stage} {s_Letter}.", Field: "world.readyObjects");
        }

        return s_Stations;
    }

    /// <summary>Refuses a stage without all of its stations.</summary>
    static void CheckStage(Dictionary<int, ReadyObject> p_Stations, int p_Index, bool p_Squad)
    {
        var s_Step = s_Steps[p_Index];
        if (!p_Stations.ContainsKey(s_Step.StationA) || !p_Squad && !p_Stations.ContainsKey(s_Step.StationB))
            throw new BuildException(BuildError.InvalidInput, $"Complete the stations of stage {p_Index + 1}.", Field: "world.readyObjects");
    }

    /// <summary>The outputs of a station that have a connection, with the event that passes each of them on.</summary>
    static IEnumerable<(string Output, int Event)> ConnectedOutputs(ReadyObject p_Station) =>
        p_Station.Links.Select(p_Link => p_Link.Output).Distinct().Select(p_Output => (p_Output, Id(p_Station.Id + " " + p_Output)));

    /// <summary>
    /// Gives the stations their own times and outputs in the logic of Rush. It normally has just one pair of times for all
    /// stations.
    /// </summary>
    static void StationSettings(List<object> p_Edits, DatabasePartitionBase p_Part, Dictionary<int, ReadyObject> p_Stations)
    {
        var s_Logic = (IPrefabBlueprint)p_Part.PrimaryInstance;
        var s_Interface = (IInterfaceDescriptorData)p_Part.FindInstance(s_Logic.Descriptor.InstanceId)!;
        var s_Owner = Ref(p_Part, s_Logic);
        foreach (var (s_Field, s_Station) in p_Stations)
        {
            var s_Crate = s_Logic.PropertyConnections.Single(p_Link => p_Link.SourceFieldId == s_Field &&
                p_Link.TargetFieldId == Id("BlueprintTransform")).Target;
            var s_Excluded = s_Logic.PropertyConnections.Single(p_Link => p_Link.Target.InstanceId.Equals(s_Crate.InstanceId) &&
                p_Link.TargetFieldId == Id("Excluded"));
            StageValue(p_Edits, s_Owner, s_Interface, s_Excluded.SourceFieldId, "Boolean False");

            for (var i = 0; i < s_Logic.PropertyConnections.Count; i++)
            {
                var s_Link = s_Logic.PropertyConnections[i];
                if (!s_Link.Target.InstanceId.Equals(s_Crate.InstanceId))
                    continue;

                var s_Key = s_Link.TargetFieldId switch
                {
                    c_ArmTime => "arm",
                    c_DefuseTime => "defuse",
                    _ => null,
                };
                if (s_Key == null)
                    continue;

                var s_Input = Id($"{s_Field}/{s_Key}");
                Input(p_Edits, s_Owner, s_Input, "Float32 " + s_Station.Number(s_Key).ToString(CultureInfo.InvariantCulture));
                Set(p_Edits, s_Owner, ["propertyConnections", i + 1, "sourceFieldId"], s_Input);
            }

            foreach (var (s_Output, s_Event) in ConnectedOutputs(s_Station))
            {
                Add(p_Edits, s_Owner, ["descriptor", "outputEvents"], "DynamicEvent", new { id = new { value = s_Event } });
                WireEvent(p_Edits, s_Owner, Ref(s_Crate), Id(s_StationEvents[s_Output]), Ref(s_Logic.Descriptor), s_Event);
            }
        }
    }

    static void WireEvent(List<object> p_Edits, object p_Owner, object p_Source, int p_From, object p_Target, int p_To,
        EventConnectionTargetType p_Type = EventConnectionTargetType.EventConnectionTargetType_Server)
    {
        Add(p_Edits, p_Owner, ["eventConnections"], "EventConnection", new Dictionary<string, object>
        {
            ["source"] = new { value = p_Source },
            ["sourceEvent.id"] = new { value = p_From },
            ["target"] = new { value = p_Target },
            ["targetEvent.id"] = new { value = p_To },
            ["targetType"] = new { value = (int)p_Type },
        });
    }

    /// <summary>Connects the logic with the areas and bases of a stage that the level does not have.</summary>
    static void AddRushStage(List<object> p_Edits, object p_Owner, ISubWorldData p_World, object p_Logic, int p_Index,
        List<ReadyObject> p_Bases, List<ReadyObject> p_Borders, Func<double[][], AssetReference> p_Picture)
    {
        var s_Step = s_Steps[p_Index];
        foreach (var (s_Field, s_Other) in new[] { (s_Step.AttackerArea, s_Step.DefenderArea), (s_Step.DefenderArea, s_Step.AttackerArea) })
        {
            var s_Area = s_AreaLinks[s_Field];
            var s_Base = p_Bases.Find(p_Object => Team(p_Object) == s_Area.Team && Stage(p_Object) == s_Area.Stage) ?? throw Missing("base", s_Area);
            var s_Corners = AreaCorners(s_Area);
            s_Base.Rush!.Area = (s_Field, s_Corners, p_Picture(s_Corners));
            s_Base.Rush.HasSpawner = true;
            if (s_Base.Is("enemies"))
                s_Base.OpponentArea = AreaCorners(s_AreaLinks[s_Other]);

            // Some levels still have spawners of a stage that they do not play. Nothing switches them on now.
            var s_Active = ActiveField(s_Base);
            for (var i = 0; i < p_World.PropertyConnections.Count; i++)
            {
                if (p_World.PropertyConnections[i].SourceFieldId == s_Active)
                    Set(p_Edits, p_Owner, ["propertyConnections", i + 1, "targetFieldId"], 0);
            }

            Wire(p_Edits, p_Owner, p_Logic, s_Active, s_ReadyPrefab, Id(s_Base.Id + " active"));

            // The screen of a player who joins stays black until a camera of the spawn screen tells the logic.
            WireEvent(p_Edits, p_Owner, s_ReadyPrefab, Id(s_Base.Id + " view"), p_Logic, c_FadeIn,
                EventConnectionTargetType.EventConnectionTargetType_Client);

            WireLink(p_Edits, p_Owner, p_Logic, s_Field, s_ReadyPrefab, s_Field);
            WireLink(p_Edits, p_Owner, p_Logic, s_Area.Picture, s_ReadyPrefab, s_Area.Picture);
        }

        double[][] AreaCorners(AreaLink p_Area) => Corners(BorderOf(p_Borders, p_Area) ?? throw Missing("border", p_Area));

        static BuildException Missing(string p_Object, AreaLink p_Area) => new(BuildError.InvalidInput,
            $"Stage {p_Area.Stage} needs a {p_Object} for {(p_Area.Team == TeamId.Team1 ? "US" : "RU")}.", Field: "world.readyObjects");
    }

    /// <summary>
    /// The icon that shows where the attackers of an added stage spawn. The older logic of Rush has the icons of all stages, and the
    /// newer one leaves them to the spawner of each stage.
    /// </summary>
    static void DeploymentIcons(List<object> p_Edits, DatabasePartitionBase p_Part, ISubWorldData p_World, DatabasePartitionBase p_Layer,
        IReferenceObjectData p_Place, IPrefabBlueprint p_Logic, int p_Index, List<ReadyObject> p_Bases)
    {
        var s_Base = p_Bases.First(p_Object => ActiveField(p_Object) == s_Steps[p_Index].AttackersActive);
        foreach (var s_Field in s_DeploymentIcons[p_Index])
        {
            if (p_Logic.PropertyConnections.Any(p_Link => p_Link.SourceFieldId == s_Field))
                PlaceTransform(p_Edits, p_Part, p_World, p_Layer, p_Place, s_Field, Map.Place(s_Base.Place, s_Base.Y + c_IconHeight));
            else
                s_Base.Rush!.NeedsIcon = true;
        }
    }

    /// <summary>Rush reads the count and station positions from the original fields when it creates the stage.</summary>
    static void StageValue(List<object> p_Edits, object p_Owner, IInterfaceDescriptorData p_Interface, int p_Field, string p_Value)
    {
        var s_Old = p_Interface.Fields.Single(p_Current => p_Current.Id == p_Field);
        Set(p_Edits, p_Owner, ["descriptor", "fields", p_Interface.Fields.IndexOf(s_Old) + 1, "value"], p_Value);
    }

    /// <summary>
    /// Puts the stations into the Rush of a level of the game, and adds the stages that it does not have. A world can have other
    /// prefabs that use a stage number, but only the logic of Rush has the stations of all stages.
    /// </summary>
    static void RushStations(List<object> p_Edits, DatabasePartitionBase p_Part, ISubWorldData p_World, bool p_Squad,
        Dictionary<int, ReadyObject> p_Stations, List<ReadyObject> p_Bases, List<ReadyObject> p_Borders,
        Func<ICtrRef<object>, DatabasePartitionBase> p_Partition, Func<double[][], AssetReference> p_Picture)
    {
        foreach (var s_Link in p_World.PropertyConnections.Where(p_Link => p_Link.TargetFieldId == Id("BaseCount")))
        {
            var s_Layer = p_Partition(s_Link.Target);
            if (s_Layer.FindInstance(s_Link.Target.InstanceId) is not IReferenceObjectData s_Place)
                continue;

            var s_Prefab = p_Partition(s_Place.Blueprint);
            if (s_Prefab.PrimaryInstance is not IPrefabBlueprint s_Logic || !s_Steps.All(p_Step =>
                s_Logic.PropertyConnections.Any(p_Wire => p_Wire.SourceFieldId == p_Step.StationA)))
                continue;

            var s_Owner = Ref(p_Part, p_World);
            var s_Interface = (IInterfaceDescriptorData)p_Part.FindInstance(p_World.Descriptor.InstanceId)!;
            var s_Count = s_Interface.Fields.Single(p_Field => p_Field.Id == s_Link.SourceFieldId);
            var s_Stages = int.Parse(s_Count.Value.AsSpan("Int32 ".Length), CultureInfo.InvariantCulture);
            var s_Last = p_Stations.Values.Max(Stage);
            for (var i = s_Stages; i < s_Last; i++)
            {
                CheckStage(p_Stations, i, p_Squad);
                AddRushStage(p_Edits, s_Owner, p_World, Ref(s_Link.Target), i, p_Bases, p_Borders, p_Picture);
                DeploymentIcons(p_Edits, p_Part, p_World, s_Layer, s_Place, s_Logic, i, p_Bases);
            }

            if (s_Last > s_Stages)
                StageValue(p_Edits, s_Owner, s_Interface, s_Link.SourceFieldId, $"Int32 {s_Last}");

            StationSettings(p_Edits, s_Prefab, p_Stations);
            foreach (var (s_Field, s_Station) in p_Stations)
            {
                var s_At = Map.Place(s_Station.Place, s_Station.Y);
                var s_Position = p_World.PropertyConnections.FirstOrDefault(p_Wire => p_Wire.TargetFieldId == s_Field &&
                    p_Wire.Target.InstanceId.Equals(((DataContainerBase)s_Place).InstanceId));
                if (s_Position != null && p_World.PropertyConnections.Count(p_Wire => p_Wire.SourceFieldId == s_Position.SourceFieldId) == 1)
                {
                    var s_Local = LevelComposer.ToLocal(s_At, s_Place.BlueprintTransform);
                    StageValue(p_Edits, s_Owner, s_Interface, s_Position.SourceFieldId, LevelComposer.Format(s_Local));
                }
                else
                    PlaceTransform(p_Edits, p_Part, p_World, s_Layer, s_Place, s_Field, s_At);

                foreach (var (_, s_Event) in ConnectedOutputs(s_Station))
                    WireEvent(p_Edits, s_Owner, Ref(s_Link.Target), s_Event, s_ReadyPrefab, s_Event);
            }
        }
    }
}
