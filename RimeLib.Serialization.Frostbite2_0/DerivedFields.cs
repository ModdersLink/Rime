using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;
using fb;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace RimeLib.Serialization.Frostbite2_0;

public class DerivedFields : IDerivedFields
{
    private const string c_RuntimeComponentCount = "GameEntityData.RuntimeComponentCount";
    private const string c_IndexInBlueprint = "GameObjectData.IndexInBlueprint";
    private const string c_TemplateName = "EmitterTemplateData.Name";
    private const string c_NameHash = "SoundDataAsset.NameHash";
    private const string c_MeshNameHash = "MeshAsset.NameHash";
    private const string c_ScaleIndex = "GroupHavokAsset.ExternalAssetScaleIndex";
    private const string c_ScaledAssets = "PhysicsEntityData.ScaledAssets";
    private const string c_PartsInLists = "PhysicsEntityData.EncapsulatePartsInLists";
    private const string c_ConstrainedObject = "PhysicsConstraintData.ConstrainedObject";
    private const string c_MeshEntityType = "StaticModelGroupMemberData.MeshEntityType";
    private const string c_InstanceScale = "StaticModelGroupMemberData.InstanceScale";
    private const string c_Normals = "VectorShapeData.Normals";
    private const string c_HubInputs = "BoolHubEntityData.InputCount";
    private const string c_MaxNetworkedBuses = "LevelData.MaxEntityBusNetworkCount";
    private const ushort c_NoIndex = ushort.MaxValue;

    /// <summary>
    /// How many placed objects of a level can have a network id: what 14 bits number, less the 512 the game adds. Its own
    /// levels have around 3,000 for what they place, which is not known before all of a level's bundles are converted. A
    /// server that runs out kicks its players, and with 0 all share one id.
    /// </summary>
    private const uint c_NetworkedBuses = (1 << 14) - 1 - 512;

    /// <summary>The ids of a hub's inputs, by their number.</summary>
    private static readonly int[] s_HubInputs = Enumerable.Range(0, 32).Select(p_I => (int)Frostbite.Utils.HashQuick($"In{p_I}")).ToArray();

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public IReadOnlySet<string> Fields { get; } = new HashSet<string> { c_MaxNetworkedBuses, c_BonePositions, c_RuntimeComponentCount, c_IndexInBlueprint, c_TemplateName, c_NameHash, c_MeshNameHash, c_ScaleIndex, c_ScaledAssets, c_PartsInLists, c_ConstrainedObject, c_MeshEntityType, c_InstanceScale, c_Normals, c_HubInputs };

    /// <summary>Where a tree's bones are, which their transforms say too: the game counts the bones by these.</summary>
    private const string c_BonePositions = $"{nameof(VegetationTreeEntityData)}.{nameof(VegetationTreeEntityData.BasePoseTranslations)}";

    /// <summary>Whether the game has a setting, named by its settings' class, with or without the "Settings", and its field.</summary>
    internal static bool HasSetting(string p_Name)
    {
        if (p_Name.Split('.') is not [var s_Class, var s_Field])
            return false;

        return s_SettingsClasses.Value.TryGetValue(s_Class, out var s_Type)
            && s_Type.GetProperty(s_Field, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase) != null;
    }

    private static readonly Lazy<Dictionary<string, Type>> s_SettingsClasses = new(() =>
    {
        const string c_Settings = "Settings";
        var s_Classes = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);
        foreach (var s_Type in typeof(SettingEntityData).Assembly.GetTypes().Where(p_T => p_T.IsClass && p_T.Name.EndsWith(c_Settings, StringComparison.Ordinal)))
        {
            s_Classes.TryAdd(s_Type.Name, s_Type);
            s_Classes.TryAdd(s_Type.Name[..^c_Settings.Length], s_Type);
        }

        return s_Classes;
    });

    /// <summary>How long before its first key a synced sequence begins, in milliseconds.</summary>
    private const int c_LeadIn = 500;

    /// <summary>
    /// A client plays a synced sequence by its own clock against the server's start time. Where its clock is a few
    /// milliseconds behind, the sequence is before its beginning, which BF3 takes for its end: it finishes on its first frame
    /// and an elevator's doors stay as they were. Beginning earlier, it holds its first keys until the time is there.
    /// One with an event at its very beginning is left, as the game fires none it begins before.
    /// </summary>
    private static void LeadIn(DatabasePartitionBase p_Partition)
    {
        foreach (var s_Sequence in p_Partition.Instances.OfType<SyncedSequenceEntityData>())
            if (s_Sequence is { SequenceStartTime: 0, Looping: false, PlayInReverse: false } && s_Sequence.Events.All(p_E => p_E.Time > 0))
                s_Sequence.SequenceStartTime = -c_LeadIn;
    }

    /// <summary>
    /// What is connected to a placed object goes to its blueprint's interface where it has one, and BF3 drops what that does
    /// not name. BF4 switches such an object on and off all the same, so the interface passes the switch on to the model.
    /// </summary>
    private static void TakeSwitch(DatabasePartitionBase p_Partition)
    {
        var s_Enabled = (int)Frostbite.Utils.HashQuick("Enabled");
        foreach (var s_Blueprint in p_Partition.Instances.OfType<ObjectBlueprint>())
        {
            if (Find(p_Partition, s_Blueprint.Descriptor) is not InterfaceDescriptorData s_Interface || Find(p_Partition, s_Blueprint.Object) is not StaticModelEntityData { Enabled: true } s_Model
                || s_Interface.Fields.Exists(p_F => p_F.Id == s_Enabled)
                || s_Blueprint.PropertyConnections.Exists(p_C => p_C.TargetFieldId == s_Enabled && ReferenceEquals(Find(p_Partition, p_C.Target), s_Model)))
                continue;

            s_Interface.Fields.Add(new DataField { Id = s_Enabled, Value = "Boolean True", AccessType = FieldAccessType.FieldAccessType_Target });
            s_Blueprint.PropertyConnections.Add(new PropertyConnection
            {
                Source = new CtrRef<DataContainer>(p_Partition.PartitionGuid, s_Interface.InstanceId), Target = new CtrRef<DataContainer>(p_Partition.PartitionGuid, s_Model.InstanceId),
                SourceFieldId = s_Enabled, TargetFieldId = s_Enabled,
            });
            s_Model.IsPropertyConnectionTarget = (sbyte)Realm.Realm_ClientAndServer;
        }
    }

    /// <summary>
    /// A door that rests where the last of two synced sequences left it. BF3 tells of a sequence only those who are there while
    /// it plays, so who joins later has the door where that sequence begins. As BF3's own trains do, the server says where it is.
    /// </summary>
    private static void SyncDoors(DatabasePartitionBase p_Partition)
    {
        if (p_Partition is not DatabasePartition { PrimaryInstance: PrefabBlueprint s_Prefab } s_World)
            return;

        var (s_In, s_Out) = ((int)Frostbite.Utils.HashQuick("In"), (int)Frostbite.Utils.HashQuick("Out"));
        int[] s_Transforms = [(int)Frostbite.Utils.HashQuick("Transform"), (int)Frostbite.Utils.HashQuick("BlueprintTransform")];
        foreach (var s_Selector in p_Partition.Instances.OfType<TransformSelectorEntityData>().ToList())
        {
            if (!s_Prefab.PropertyConnections.Exists(p_C => ReferenceEquals(Find(p_Partition, p_C.Target), s_Selector) && Find(p_Partition, p_C.Source) is SyncedSequenceEntityData))
                continue;

            var s_Moved = s_Prefab.PropertyConnections.FindAll(p_C => p_C.SourceFieldId == s_Out && s_Transforms.Contains(p_C.TargetFieldId)
                && ReferenceEquals(Find(p_Partition, p_C.Source), s_Selector) && Find(p_Partition, p_C.Target) is ReferenceObjectData);
            if (s_Moved.Count == 0)
                continue;

            var s_Synced = Place(s_World, s_Prefab, $"{nameof(SyncDoors)}/{s_Selector.InstanceId}", new SyncedTransformEntityData
            {
                In = s_Selector.Selection ? s_Selector.In2 : s_Selector.In1,
                Interpolate = true,
                IsPropertyConnectionTarget = (sbyte)Realm.Realm_Server,
            });
            s_Prefab.PropertyConnections.Add(new PropertyConnection { Source = s_Moved[0].Source, Target = s_Synced, SourceFieldId = s_Out, TargetFieldId = s_In });
            foreach (var s_Connection in s_Moved)
                s_Connection.Source = s_Synced;
        }
    }

    /// <summary>
    /// BF4's trigger says how many players are in it, which an automatic door opens by. BF3's says only who comes and who
    /// goes, so a number counts them.
    /// </summary>
    private static void CountPlayersInside(DatabasePartitionBase p_Partition)
    {
        if (p_Partition is not DatabasePartition { PrimaryInstance: PrefabBlueprint s_Prefab } s_World)
            return;

        var s_Inside = (int)Frostbite.Utils.HashQuick("NumPlayersInside");
        foreach (var s_Trigger in p_Partition.Instances.OfType<AreaTriggerEntityData>().ToList())
        {
            var s_Told = s_Prefab.PropertyConnections.FindAll(p_C => p_C.SourceFieldId == s_Inside && ReferenceEquals(Find(p_Partition, p_C.Source), s_Trigger));
            if (s_Told.Count == 0)
                continue;

            var s_Source = s_Told[0].Source;
            var s_Count = Place(s_World, s_Prefab, $"{nameof(CountPlayersInside)}/{s_Trigger.InstanceId}", new IntEntityData
            {
                Realm = Realm.Realm_Server,
                IncDecValue = 1,
                IsEventConnectionTarget = (sbyte)Realm.Realm_Server,
                IsPropertyConnectionTarget = (sbyte)Realm.Realm_None,
            });
            foreach (var (s_Event, s_Step) in new[] { ("OnEnter", "Increment"), ("OnLeave", "Decrement") })
                s_Prefab.EventConnections.Add(new EventConnection
                {
                    Source = s_Source, Target = s_Count, TargetType = EventConnectionTargetType.EventConnectionTargetType_Server,
                    SourceEvent = new EventSpec { Id = (int)Frostbite.Utils.HashQuick(s_Event) }, TargetEvent = new EventSpec { Id = (int)Frostbite.Utils.HashQuick(s_Step) },
                });
            s_Trigger.TriggerOnLeaveOnDeath = true;
            foreach (var s_Connection in s_Told)
                (s_Connection.Source, s_Connection.SourceFieldId) = (s_Count, (int)Frostbite.Utils.HashQuick("Value"));
        }
    }

    /// <summary>Puts an object of the rules' own into a prefab, under an id that stays the same with every conversion.</summary>
    private static CtrRef<DataContainer> Place(DatabasePartition p_World, PrefabBlueprint p_Prefab, string p_Key, GameObjectData p_Object)
    {
        var s_Id = PartitionConversion.Derived(p_World.PartitionGuid, p_Key);
        p_Object.InstanceId = new DataContainerId.Guid(s_Id);
        p_Object.Partition = p_World;
        p_World.InstanceMap[s_Id] = p_Object;
        p_Prefab.Objects.Add(new CtrRef<GameObjectData>(p_World.PartitionGuid, s_Id));
        return new CtrRef<DataContainer>(p_World.PartitionGuid, p_Object.InstanceId);
    }

    /// <summary>
    /// BF3's objects know no event to go to their last health state, as BF4 has a lowered barrier post do, whose collision
    /// goes with it. They know the one to the next state, which is the last of an object with two.
    /// </summary>
    private static void NameEvents(DatabasePartitionBase p_Partition)
    {
        var (s_Last, s_Next) = ((int)Frostbite.Utils.HashQuick("MoveToLastHealthState"), (int)Frostbite.Utils.HashQuick("MoveToNextHealthState"));
        var s_Sent = p_Partition.Instances.OfType<EntityBusData>().SelectMany(p_B => p_B.EventConnections).SelectMany(p_C => new[] { p_C.SourceEvent, p_C.TargetEvent });
        var s_Taken = p_Partition.Instances.OfType<InterfaceDescriptorData>().SelectMany(p_I => p_I.InputEvents.Concat(p_I.OutputEvents)).Select(p_E => (Id: p_E.Id, Set: (Action<int>)(p_V => p_E.Id = p_V)));
        foreach (var s_Event in s_Sent.Where(p_E => p_E.Id == s_Last))
            s_Event.Id = s_Next;
        foreach (var (s_Id, s_Set) in s_Taken.ToList())
            if (s_Id == s_Last)
                s_Set(s_Next);
    }

    /// <summary>
    /// A layer has no bus of its own in BF3: its objects are on that of the world that references it, which reads the world's
    /// connections and never the layer's. So the world takes them, as the one that starts a looping movie again at its end.
    /// </summary>
    private static void RaiseConnections(IReadOnlyCollection<DatabasePartitionBase> p_Partitions)
    {
        var s_Layers = p_Partitions.Where(p_P => p_P.PrimaryInstance is WorldPartData).ToDictionary(p_P => p_P.PartitionGuid, p_P => (WorldPartData)p_P.PrimaryInstance!);
        foreach (var s_World in p_Partitions.Where(p_P => p_P.PrimaryInstance is SubWorldData))
        {
            var s_Data = (SubWorldData)s_World.PrimaryInstance!;
            foreach (var s_Reference in s_World.Instances.OfType<WorldPartReferenceObjectData>().OrderBy(p_R => p_R.IndexInBlueprint))
            {
                if (!s_Layers.Remove(s_Reference.Blueprint.PartitionGuid, out var s_Layer))
                    continue;

                s_Data.PropertyConnections.AddRange(s_Layer.PropertyConnections);
                s_Data.EventConnections.AddRange(s_Layer.EventConnections);
                s_Data.LinkConnections.AddRange(s_Layer.LinkConnections);
                s_Layer.PropertyConnections.Clear();
                s_Layer.EventConnections.Clear();
                s_Layer.LinkConnections.Clear();
            }
        }
    }

    /// <summary>
    /// A prefab that gives a property out just as it takes it in, as a sliding door does its switch for the frame around it: BF3
    /// passes nothing from an interface to itself, so what takes it from the prefab takes it from where the prefab does.
    /// </summary>
    private static void PassThrough(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<CtrRefBase, DataContainerBase?> p_Find)
    {
        foreach (var s_World in p_Partitions.Select(p_P => p_P.PrimaryInstance).OfType<PrefabBlueprint>())
        {
            foreach (var s_Connection in s_World.PropertyConnections)
            {
                if (p_Find(s_Connection.Source) is not ReferenceObjectData s_Placed || p_Find(s_Placed.Blueprint) is not PrefabBlueprint s_Prefab || s_Prefab.Descriptor.IsNull())
                    continue;

                var s_Interface = p_Find(s_Prefab.Descriptor);
                var s_Through = s_Prefab.PropertyConnections.Find(p_C => p_C.TargetFieldId == s_Connection.SourceFieldId && ReferenceEquals(p_Find(p_C.Target), s_Interface) && ReferenceEquals(p_Find(p_C.Source), s_Interface));
                if (s_Through != null && s_World.PropertyConnections.Find(p_C => p_C.TargetFieldId == s_Through.SourceFieldId && ReferenceEquals(p_Find(p_C.Target), s_Placed)) is { } s_Fed)
                    (s_Connection.Source, s_Connection.SourceFieldId) = (s_Fed.Source, s_Fed.SourceFieldId);
            }
        }
    }

    /// <summary>The rank from which on a placed environment is one logic shows, above all a level ranks itself.</summary>
    private const int c_ShownByLogic = 10000000;

    /// <summary>
    /// An environment a level's synced sequence fades in is what the whole level looks like from then on, as the haze a fallen
    /// tower leaves. It goes over the level's own look but under those of the areas in it, or an underground station filled with it.
    /// </summary>
    private static void RankEnvironments(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<CtrRefBase, DataContainerBase?> p_Find)
    {
        var s_Visibility = (int)RimeLib.Frostbite.Utils.HashQuick("Visibility");
        var s_Shown = p_Partitions.Select(p_P => p_P.PrimaryInstance).OfType<PrefabBlueprint>().SelectMany(p_W => p_W.PropertyConnections)
            .Where(p_C => p_C.TargetFieldId == s_Visibility)
            .Select(p_C => (Environment: p_Find(p_C.Target) as VisualEnvironmentReferenceObjectData, ByLevel: p_Find(p_C.Source) is SyncedSequenceEntityData))
            .Where(p_S => p_S.Environment != null).ToList();
        var s_Areas = s_Shown.Where(p_S => !p_S.ByLevel && p_S.Environment!.Priority < c_ShownByLogic).Select(p_S => p_S.Environment!.Priority).ToList();
        if (s_Areas.Count == 0)
            return;

        foreach (var (s_Environment, _) in s_Shown.Where(p_S => p_S.ByLevel && p_S.Environment!.Priority >= c_ShownByLogic))
            s_Environment!.Priority = s_Areas.Min() - 1;
    }

    /// <summary>
    /// BF3 measures the distance to one area, the first an object is linked to, where BF4 takes the nearest of all: a look for
    /// ten rooms would only be in one. So each area has an object of its own, and what took the value takes the largest.
    /// </summary>
    private static void MeasureEachArea(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<CtrRefBase, DataContainerBase?> p_Find, ConversionReport p_Report)
    {
        var (s_Geometry, s_Out) = ((int)Frostbite.Utils.HashQuick("Geometry"), (int)Frostbite.Utils.HashQuick("Out"));
        var s_Partitions = p_Partitions.OfType<DatabasePartition>().ToDictionary(p_P => p_P.PartitionGuid);
        var s_Grown = new HashSet<DatabasePartition>();
        foreach (var s_World in p_Partitions.Select(p_P => p_P.PrimaryInstance).OfType<PrefabBlueprint>())
        {
            var s_Measured = s_World.LinkConnections.Where(p_L => p_L.SourceFieldId == s_Geometry && p_Find(p_L.Source) is AreaProximityEntityData)
                .GroupBy(p_L => (AreaProximityEntityData)p_Find(p_L.Source)!, ReferenceEqualityComparer.Instance).Where(p_G => p_G.Count() > 1).ToList();
            foreach (var s_Links in s_Measured)
            {
                var s_First = (AreaProximityEntityData)s_Links.Key!;
                var s_Source = s_Links.First().Source;
                if (!s_Partitions.TryGetValue(s_Source.PartitionGuid, out var s_Partition) || s_Partition.PrimaryInstance is not PrefabBlueprint s_Holder)
                {
                    ConversionReport.Count(p_Report.Underived, $"{nameof(AreaProximityEntityData)}: linked to several areas from outside its bundle, measures the first");
                    continue;
                }

                var s_Key = $"{nameof(MeasureEachArea)}/{s_First.InstanceId}";
                var s_Taking = s_World.PropertyConnections.FindAll(p_C => p_C.SourceFieldId == s_Out && ReferenceEquals(p_Find(p_C.Source), s_First));
                var s_Told = s_World.EventConnections.FindAll(p_C => ReferenceEquals(p_Find(p_C.Target), s_First));
                var s_Fed = s_World.PropertyConnections.FindAll(p_C => ReferenceEquals(p_Find(p_C.Target), s_First));
                var s_Largest = Place(s_Partition, s_Holder, s_Key, new MathOpEntityData
                {
                    Realm = s_First.Realm,
                    Operators = Enumerable.Repeat(MathOp.MathOp_Max, s_Links.Count() - 1).ToList(),
                    IsEventConnectionTarget = (sbyte)Realm.Realm_None,
                    IsPropertyConnectionTarget = (sbyte)s_First.Realm,
                });
                foreach (var s_Connection in s_Taking)
                    s_Connection.Source = s_Largest;

                foreach (var (s_Link, s_Index) in s_Links.Select((p_L, p_I) => (p_L, p_I)).ToList())
                {
                    if (s_Index > 0)
                    {
                        s_Link.Source = Place(s_Partition, s_Holder, $"{s_Key}/{s_Index}", new AreaProximityEntityData
                        {
                            Realm = s_First.Realm,
                            ProximityDistance = s_First.ProximityDistance,
                            UpdatePass = s_First.UpdatePass,
                            AutoStart = s_First.AutoStart,
                            IsEventConnectionTarget = s_First.IsEventConnectionTarget,
                            IsPropertyConnectionTarget = s_First.IsPropertyConnectionTarget,
                        });
                        s_World.EventConnections.AddRange(s_Told.Select(p_C => new EventConnection
                        {
                            Source = p_C.Source, SourceEvent = p_C.SourceEvent, Target = s_Link.Source, TargetEvent = p_C.TargetEvent, TargetType = p_C.TargetType,
                        }));
                        s_World.PropertyConnections.AddRange(s_Fed.Select(p_C => new PropertyConnection
                        {
                            Source = p_C.Source, SourceFieldId = p_C.SourceFieldId, Target = s_Link.Source, TargetFieldId = p_C.TargetFieldId,
                        }));
                    }

                    s_World.PropertyConnections.Add(new PropertyConnection
                    {
                        Source = s_Link.Source, SourceFieldId = s_Out, Target = s_Largest, TargetFieldId = (int)Frostbite.Utils.HashQuick($"In{s_Index}"),
                    });
                }

                s_Grown.Add(s_Partition);
            }
        }

        // A layer's objects are numbered with the world it is in, after this.
        foreach (var s_Partition in s_Grown.Where(p_P => p_P.PrimaryInstance is not WorldPartData))
            NumberObjects(s_Partition, 0);
    }

    /// <summary>
    /// The game reads the settings a SettingEntity names without checking it has them, so one it lacks goes and the
    /// entity gives that value as off.
    /// </summary>
    private static void LeaveOutSettings(DatabasePartitionBase p_Partition, ConversionReport p_Report)
    {
        foreach (var s_Entity in p_Partition.Instances.OfType<SettingEntityData>())
        {
            s_Entity.BoolSettingName = Known(s_Entity.BoolSettingName);
            s_Entity.IntSettingName = Known(s_Entity.IntSettingName);
            s_Entity.FloatSettingName = Known(s_Entity.FloatSettingName);
        }

        string Known(string p_Name)
        {
            if (string.IsNullOrEmpty(p_Name) || HasSetting(p_Name))
                return p_Name;

            ConversionReport.Count(p_Report.Underived, $"SettingEntityData: the setting {p_Name}, which the game has not, read as off");
            return string.Empty;
        }
    }

    /// <summary>
    /// How far the game may move a bone to straighten a tree, for how much it is bent: the most a tree of its own has is
    /// 13.9. From about 45 a bend grows with every step, and the crown is drawn as strands to a bone far away.
    /// </summary>
    private const float c_SteadyBend = 14;

    /// <summary>
    /// Softens a tree BF3 can't hold still. It straightens a bone by its length and stiffness and by those of the next, in
    /// steps of 15 ms, so long bones that are stiff overshoot. What the wind does is less by as much, for the same sway.
    /// </summary>
    private static void Steady(VegetationTreeEntityData p_Tree)
    {
        var s_Parents = p_Tree.Hierarchy;
        var s_Count = System.Math.Min(s_Parents.Count, p_Tree.BasePoseTranslations.Count);
        var s_Children = Enumerable.Range(0, s_Count).ToLookup(p_I => s_Parents[p_I]);

        // A bone is as long as the way to the only one after it.
        float Length(int p_Bone)
        {
            var s_At = p_Tree.BasePoseTranslations[s_Children[p_Bone].Count() == 1 ? s_Children[p_Bone].First() : p_Bone];
            return MathF.Sqrt(s_At.x * s_At.x + s_At.y * s_At.y + s_At.z * s_At.z);
        }

        float Stiffness(int p_Bone) =>
            p_Bone <= p_Tree.StemBoneCount ? (1 - (1 - p_Tree.StemStiffnessSpread) * p_Bone / System.Math.Max(p_Tree.StemBoneCount, 1)) * p_Tree.StemStiffness
            : s_Parents[p_Bone] <= p_Tree.StemBoneCount ? p_Tree.BranchStiffness
            : p_Tree.BranchStiffnessL2;

        // Bones after a fork or a joint that breaks are held by the one before, and don't bend by themselves.
        var s_Bend = Enumerable.Range(1, System.Math.Max(s_Count - 1, 0))
            .Where(p_I => s_Children[p_I].Count() == 1 && Length(p_I) >= p_Tree.BreakableJointThreshold)
            .Select(p_I => (Bone: p_I, Next: s_Children[p_I].First()))
            .Select(p_B => 0.015f * 200 * 0.015f * Length(p_B.Bone) * Stiffness(p_B.Bone) * Length(p_B.Next) * Stiffness(p_B.Next))
            .DefaultIfEmpty().Max();
        if (s_Bend <= c_SteadyBend)
            return;

        var s_Softer = MathF.Sqrt(c_SteadyBend / s_Bend);
        p_Tree.StemStiffness *= s_Softer;
        p_Tree.BranchStiffness *= s_Softer;
        p_Tree.BranchStiffnessL2 *= s_Softer;
        p_Tree.WindStem *= s_Softer;
        p_Tree.WindBranch *= s_Softer;
        p_Tree.WindBranchL2 *= s_Softer;
    }

    public void Derive(DatabasePartitionBase p_Partition, ConversionReport p_Report)
    {
        ListLinkedObjects(p_Partition);
        HoldParts(p_Partition, p_Report);
        PlaySoundsFirst(p_Partition);
        LeaveOutSettings(p_Partition, p_Report);
        LeadIn(p_Partition);
        NameEvents(p_Partition);
        TakeSwitch(p_Partition);
        SyncDoors(p_Partition);
        CountPlayersInside(p_Partition);
        foreach (var s_Level in p_Partition.Instances.OfType<LevelData>())
            s_Level.MaxEntityBusNetworkCount = c_NetworkedBuses;

        foreach (var s_Tree in p_Partition.Instances.OfType<VegetationTreeEntityData>())
        {
            s_Tree.BasePoseTranslations.Clear();
            s_Tree.BasePoseTranslations.AddRange(s_Tree.BasePoseTransforms.Select(p_T => new Vec3 { x = p_T.trans.x, y = p_T.trans.y, z = p_T.trans.z }));
            Steady(s_Tree);
        }

        NumberObjects(p_Partition, 0);
        Name(p_Partition);
        EmitterSpin.Settle(p_Partition.Instances.OfType<EmitterTemplateData>(), p_Ref => Find(p_Partition, p_Ref));

        // The game reads every mesh variation entry's mesh and each of its materials, so an entry
        // missing one the closure left out goes.
        bool Missing(CtrRef<MeshVariationDatabaseEntry> p_Entry) =>
            Find(p_Partition, p_Entry) is MeshVariationDatabaseEntry s_Entry
            && (s_Entry.Mesh.IsNull() || s_Entry.Materials.Any(p_M => p_M.Material.IsNull()));

        // A redirect takes the materials of its mesh's plain entry in the same database, which the
        // game reads without checking it is there.
        foreach (var s_Database in p_Partition.Instances.OfType<MeshVariationDatabase>())
        {
            s_Database.Entries.RemoveAll(Missing);
            var s_Plain = s_Database.Entries.Select(p_E => Find(p_Partition, p_E)).OfType<MeshVariationDatabaseEntry>()
                .Where(p_E => p_E.VariationAssetNameHash == 0).Select(p_E => (p_E.Mesh.PartitionGuid, p_E.Mesh.InstanceId)).ToHashSet();
            s_Database.RedirectEntries.RemoveAll(p_R => Missing(p_R)
                || Find(p_Partition, p_R) is MeshVariationDatabaseEntry s_Redirect && !s_Plain.Contains((s_Redirect.Mesh.PartitionGuid, s_Redirect.Mesh.InstanceId)));
        }

        // An asset's resource is made at a scale, which a source that scales its collision as it is placed does not name.
        foreach (var s_Asset in p_Partition.Instances.OfType<HavokAsset>().Where(p_A => p_A.Scale == 0))
            s_Asset.Scale = 1;

        // An object's physics keeps its assets by scale, the unscaled one first; only a static model
        // group's own physics refers to its group asset directly.
        var s_GroupPhysics = p_Partition.Instances.OfType<StaticModelGroupEntityData>()
            .Select(p_G => Find(p_Partition, p_G.PhysicsData)).ToHashSet();
        foreach (var s_Physics in p_Partition.Instances.OfType<PhysicsEntityData>())
        {
            if (s_GroupPhysics.Contains(s_Physics) || s_Physics.ScaledAssets.Count > 0 || s_Physics.Asset.IsNull())
                continue;

            s_Physics.ScaledAssets.Add(new CtrRef<HavokAsset>(s_Physics.Asset.PartitionGuid, s_Physics.Asset.InstanceId));
            s_Physics.Asset = new CtrRef<HavokAsset>();
        }

        // A debris cluster's parts are bodies of their own, which the game makes from the part's place in
        // the resource's list; BF3 has no cluster whose physics moves its parts instead.
        foreach (var s_Physics in p_Partition.Instances.OfType<DebrisClusterData>().Select(p_C => Find(p_Partition, p_C.PhysicsData)).OfType<PhysicsEntityData>())
        {
            s_Physics.EncapsulatePartsInLists = true;
            s_Physics.MovableParts = false;
        }

        // A constraint names the object it constrains; where it has none, a link from it to an object
        // says which, and is the constraint's field rather than a connection.
        foreach (var s_Bus in p_Partition.Instances.OfType<DataBusData>())
        {
            var s_Named = s_Bus.LinkConnections.Where(p_Link =>
                Find(p_Partition, p_Link.Source) is PhysicsConstraintData { ConstrainedObject: var s_Object } && s_Object.IsNull()
                && Find(p_Partition, p_Link.Target) is ReferenceObjectData).ToList();
            foreach (var s_Link in s_Named)
            {
                ((PhysicsConstraintData)Find(p_Partition, s_Link.Source)!).ConstrainedObject =
                    new CtrRef<ReferenceObjectData>(s_Link.Target.PartitionGuid, s_Link.Target.InstanceId);
                s_Bus.LinkConnections.Remove(s_Link);
            }
        }

        // BF3 offers an interaction only where a ray from the eye to its point meets nothing, the object it is the
        // handle of included (isEntityOccluded); BF4's points lie inside those, like a gate's in its lock.
        foreach (var s_Interaction in p_Partition.Instances.OfType<GameInteractionEntityData>())
            s_Interaction.TestIfOccluded = false;

        // A hub reads as many of its inputs In0, In1... as it is told to; the source's has no count.
        var s_Inputs = p_Partition.Instances.OfType<DataBusData>().SelectMany(p_B => p_B.PropertyConnections)
            .Select(p_C => (Hub: Find(p_Partition, p_C.Target) as BoolHubEntityData, Input: System.Array.IndexOf(s_HubInputs, p_C.TargetFieldId)))
            .Where(p_C => p_C.Hub != null && p_C.Input >= 0);
        foreach (var s_Hub in s_Inputs.GroupBy(p_C => p_C.Hub!).Where(p_H => p_H.Key.InputCount == 0))
            s_Hub.Key.InputCount = s_Hub.Max(p_C => p_C.Input) + 1;

        // The game finds a graph's public parameters and events by binary search.
        foreach (var s_Graph in p_Partition.Instances.OfType<AudioGraphData>())
        {
            SortByHash(s_Graph.PublicParameters, p_Partition, p_P => (p_P as AudioGraphParameter)?.NameHash);
            SortByHash(s_Graph.PublicEvents, p_Partition, p_E => (p_E as AudioGraphEvent)?.NameHash);
            SortByHash(s_Graph.PublicAssetParameters, p_Partition, p_P => (p_P as AudioGraphAssetParameter)?.NameHash);
        }

        // A shape has a normal per point, up for the flat areas a level's shapes are.
        foreach (var s_Shape in p_Partition.Instances.OfType<VectorShapeData>().Where(p_S => p_S.Normals.Count != p_S.Points.Count))
            s_Shape.Normals = s_Shape.Points.Select(_ => new Vec3 { y = 1 }).ToList();

        // One scale index per external asset, the unscaled one where the source gives none.
        foreach (var s_Group in p_Partition.Instances.OfType<GroupHavokAsset>())
            while (s_Group.ExternalAssetScaleIndex.Count < s_Group.ExternalAssets.Count)
                s_Group.ExternalAssetScaleIndex.Add(0);

        foreach (var s_Entity in p_Partition.Instances.OfType<GameEntityData>())
        {
            // A component in another partition would have to be counted with its own; the value converted is kept.
            if (ComponentCount(s_Entity.Components, p_Partition) is not { } s_Count)
                ConversionReport.Count(p_Report.Underived, $"{c_RuntimeComponentCount}: a component in another partition");
            else if (s_Count > sbyte.MaxValue)
                ConversionReport.Count(p_Report.Underived, $"{c_RuntimeComponentCount}: more than {sbyte.MaxValue} components");
            else
                s_Entity.RuntimeComponentCount = (sbyte)s_Count;
        }
    }

    /// <summary>
    /// BF3 initialises a blueprint's objects in their order. A sequence that starts by itself sends its events when it is
    /// initialised, so one before a sound that plays on creation starts that sound first, and the sound's own start then
    /// makes a second one over it (SoundEntity::onInit), which nothing releases: Locker's spinning fans kept theirs past
    /// the level, and the level's unload crashed on it. Such a sound goes before the first sequence that starts by itself.
    /// </summary>
    private static void PlaySoundsFirst(DatabasePartitionBase p_Partition)
    {
        if (p_Partition.PrimaryInstance is not PrefabBlueprint s_Prefab)
            return;

        var s_First = s_Prefab.Objects.FindIndex(p_O => Find(p_Partition, p_O) is SequenceEntityData { AutoStart: true });
        if (s_First < 0)
            return;

        var s_Late = s_Prefab.Objects.Skip(s_First).Where(p_O => Find(p_Partition, p_O) is SoundEntityData { PlayOnCreation: true }).ToList();
        foreach (var s_Sound in s_Late)
            s_Prefab.Objects.Remove(s_Sound);
        s_Prefab.Objects.InsertRange(s_First, s_Late);
    }

    /// <summary>
    /// BF3's dynamic models hold their part in Part and have no components: all 211 of its own, with a runtime component
    /// count of 0. Frostbite 2013 has no Part, so its part comes as a component. ClientDynamicModelEntity deletes no
    /// components, so each one the game made kept its entity bus after the level went, and the level's data bus table with
    /// it, which crashed the next level's load. The part goes into Part. A light, on its own or in the part as a hung lamp has
    /// it, stays as the model's only kind of component: a newer VU deletes those with the model, where BF3 itself would
    /// still crash. The rest goes.
    /// </summary>
    private static void HoldParts(DatabasePartitionBase p_Partition, ConversionReport p_Report)
    {
        foreach (var s_Model in p_Partition.Instances.OfType<DynamicModelEntityData>().Where(p_M => p_M.Components.Count > 0))
        {
            var s_Part = s_Model.Components.FirstOrDefault(p_C => Find(p_Partition, p_C) is PartComponentData);
            if (s_Part != null && s_Model.Part.IsNull())
                s_Model.Part.SetValue(s_Part);
            else if (s_Part != null)
                ConversionReport.Count(p_Report.Underived, "DynamicModelEntityData.Components: a part beside the one in Part, left out");

            var s_Lights = s_Model.Components.Where(p_C => Find(p_Partition, p_C) is LightComponentData).ToList();
            foreach (var s_Left in s_Model.Components.Where(p_C => !ReferenceEquals(p_C, s_Part) && !s_Lights.Contains(p_C)))
                ConversionReport.Count(p_Report.Underived, $"DynamicModelEntityData.Components: a {Find(p_Partition, s_Left)?.GetType().Name ?? "component"}, which a dynamic model never has, left out");
            if (s_Model.Part.IsNull() ? false : Find(p_Partition, s_Model.Part) is PartComponentData { Components.Count: > 0 } s_Held)
            {
                foreach (var s_Light in s_Held.Components.Where(p_C => Find(p_Partition, p_C) is LightComponentData))
                {
                    var s_Data = (LightComponentData)Find(p_Partition, s_Light)!;
                    s_Data.Transform = LevelComposer.ToWorld(s_Data.Transform, s_Held.Transform);
                    s_Lights.Add(s_Light);
                }
                foreach (var s_Under in s_Held.Components.Where(p_C => !s_Lights.Contains(p_C)))
                    ConversionReport.Count(p_Report.Underived, $"PartComponentData.Components: a {Find(p_Partition, s_Under)?.GetType().Name ?? "component"} in a dynamic model's part, which the game never makes, left out");
                s_Held.Components.Clear();
            }

            s_Model.Components.Clear();
            foreach (var s_Light in s_Lights)
                s_Model.Components.Add(s_Light);
        }
    }

    /// <summary>
    /// Gives each part with one state a second, gone, and a network id for it. The server destroys every static part near
    /// a breaking one, but its clients hear only of states with an id (ServerStaticModelGroupMember::damagePart).
    /// </summary>
    public void LetGo(DatabasePartitionBase p_Partition, ConversionReport p_Report)
    {
        var s_Into = (DatabasePartition)p_Partition;
        foreach (var s_Model in p_Partition.Instances.OfType<StaticModelEntityData>().ToList())
        {
            var s_Parts = s_Model.Components.Select(p_C => Find(p_Partition, p_C)).OfType<PartComponentData>().ToList();
            if (s_Parts.Count != s_Model.NetworkInfo.PartNetworkIdRanges.Count || s_Model.NetworkInfo.ChildNetworkInfos.Count > 0)
            {
                ConversionReport.Count(p_Report.Underived, "StaticModelEntityData.NetworkInfo: an object to let go whose parts are not its network ids'");
                continue;
            }

            var s_Next = 0u;
            for (var i = 0; i < s_Parts.Count; ++i)
            {
                var s_States = s_Parts[i].HealthStates;
                if (s_States.Count == 1 && Find(p_Partition, s_States[0]) is HealthStateData s_Whole)
                {
                    var s_Guid = PartitionConversion.Derived(s_Into.PartitionGuid, $"HealthStateData/gone/{s_Parts[i].InstanceId}");
                    s_Into.InstanceMap[s_Guid] = new HealthStateData { InstanceId = new DataContainerId.Guid(s_Guid), PartIndex = uint.MaxValue, PhysicsEnabled = true, CopyDamageToBanger = true };
                    s_States.Add(new CtrRef<HealthStateData>(s_Into.PartitionGuid, s_Guid));
                    s_Whole.Health = c_Unbreakable;
                }

                var s_Ids = (uint)System.Math.Max(s_States.Count - 1, 0);
                s_Model.NetworkInfo.PartNetworkIdRanges[i] = s_Ids == 0 ? new IndexRange { First = uint.MaxValue, Last = uint.MaxValue } : new IndexRange { First = s_Next, Last = s_Next + s_Ids - 1 };
                s_Next += s_Ids;
            }

            s_Model.NetworkInfo.NetworkIdCount = s_Next;
        }
    }

    public IReadOnlyList<DatabasePartitionBase> Hanging(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier,
        Func<string, IReadOnlyDictionary<int, PartPlacement>?> p_Placements, Func<string, (System.Numerics.Vector3 Min, System.Numerics.Vector3 Max)?> p_Bounds)
    {
        var s_Find = Finder(p_Partitions, p_Earlier);
        return HangingObjects.Find(p_Partitions, p_R => s_Find(p_R), p_Placements, p_Bounds);
    }

    public IReadOnlyList<MeshPlacement> LitPlacements(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier,
        Func<string, IReadOnlyDictionary<int, PartPlacement>?> p_Placements)
    {
        var s_Find = Finder(p_Partitions, p_Earlier);
        return Frostbite2_0.LitPlacements.Find(p_Partitions, p_Earlier, p_R => s_Find(p_R), p_Placements);
    }

    public LevelCollision Collision(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier)
    {
        var s_Find = Finder(p_Partitions, p_Earlier);
        return PlacedCollision.Find(p_Partitions, p_R => s_Find(p_R));
    }

    /// <summary>A health no weapon takes, but the engine's own destruction (FLT_MAX) does.</summary>
    private const float c_Unbreakable = 1e9f;

    /// <summary>
    /// Gives each static model group a network id per state its members' types have (<see cref="LetGo"/> adds some),
    /// member by member.
    /// </summary>
    private static void MemberNetworkIds(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier)
    {
        var Find = Finder(p_Partitions, p_Earlier);
        foreach (var s_Group in p_Partitions.SelectMany(p_P => p_P.Instances).OfType<StaticModelGroupEntityData>())
        {
            var s_Changed = false;
            foreach (var s_Member in s_Group.MemberDatas)
            {
                if (Find(s_Member.MemberType) is not StaticModelEntityData { NetworkInfo: var s_Info } || s_Info.NetworkIdCount + s_Info.ChildNetworkIdCount <= s_Member.NetworkIdCountPerInstance)
                    continue;

                s_Member.NetworkIdCountPerInstance = s_Info.NetworkIdCount + s_Info.ChildNetworkIdCount;
                s_Changed = true;
            }

            if (!s_Changed)
                continue;

            var s_Next = 0u;
            foreach (var s_Member in s_Group.MemberDatas.Where(p_M => p_M.NetworkIdCountPerInstance > 0))
            {
                var s_Ids = s_Member.NetworkIdCountPerInstance * s_Member.InstanceCount;
                s_Member.NetworkIdRange = new IndexRange { First = s_Next, Last = s_Next + s_Ids - 1 };
                s_Next += s_Ids;
            }

            s_Group.NetworkIdCount = s_Next;
        }
    }

    /// <summary>
    /// Numbers the objects of each level's or sub-world's layers after its own, layer by layer in the
    /// order it references them.
    /// </summary>
    public void DeriveAcross(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier,
        Func<string, IReadOnlyDictionary<int, float>?> p_PartScales, ConversionReport p_Report)
    {
        var s_Find = Finder(p_Partitions, p_Earlier);
        RaiseConnections(p_Partitions);
        PassThrough(p_Partitions, s_Find);
        RankEnvironments(p_Partitions, s_Find);
        MeasureEachArea(p_Partitions, s_Find, p_Report);
        MemberMeshes(p_Partitions, p_Earlier, p_Report);
        MemberNetworkIds(p_Partitions, p_Earlier);
        MemberScales(p_Partitions, p_PartScales, p_Report);

        var s_Partitions = p_Partitions.ToDictionary(p_P => p_P.PartitionGuid);
        var s_Numbered = new HashSet<GUID>();
        foreach (var s_World in p_Partitions.Where(p_P => p_P.PrimaryInstance is SubWorldData))
        {
            var s_Next = s_World.Instances.OfType<GameObjectData>().Count(p_O => p_O.IndexInBlueprint != c_NoIndex);
            foreach (var s_Layer in s_World.Instances.OfType<WorldPartReferenceObjectData>().OrderBy(p_R => p_R.IndexInBlueprint))
            {
                if (!s_Partitions.TryGetValue(s_Layer.Blueprint.PartitionGuid, out var s_Part) || s_Part.PrimaryInstance is not WorldPartData)
                    continue;

                s_Next += NumberObjects(s_Part, s_Next);
                s_Numbered.Add(s_Part.PartitionGuid);
            }
        }

        foreach (var s_Part in p_Partitions.Where(p_P => p_P.PrimaryInstance is WorldPartData && !s_Numbered.Contains(p_P.PartitionGuid)))
            ConversionReport.Count(p_Report.Underived, $"{c_IndexInBlueprint}: a world part no level converted with it references, numbered from 0");
    }

    /// <summary>How far from another a scale is still that one, for the collision made at it.</summary>
    private const float c_CollisionScaleTolerance = 0.01f;

    /// <summary>
    /// BF3 scales no collision: a static model takes, of its physics' assets, the one whose scale is nearest the length of
    /// its transform's first axis, and Frostbite 2013's one asset, scaled as it is placed, would stay at its full size.
    /// Siege's invisible boxes, placed at a tenth, were walls a hundred metres long.
    /// </summary>
    public IReadOnlyList<ScaledPhysics> ScaleAssets(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier,
        Func<string, bool> p_CanScale, ConversionReport p_Report)
    {
        var Find = Finder(p_Partitions, p_Earlier);
        var s_Placed = p_Partitions.SelectMany(p_P => p_P.Instances.OfType<ReferenceObjectData>().Where(p_R => !p_R.Blueprint.IsNull())
                .Select(p_R => (Parent: p_P.PartitionGuid, Child: p_R.Blueprint.PartitionGuid, Scale: ToVector(p_R.BlueprintTransform.right).Length())))
            .Where(p_R => p_R.Scale > 0).Distinct().ToLookup(p_R => p_R.Child);

        // A prefab placed at a scale scales what is in it, too.
        var s_Known = new Dictionary<GUID, HashSet<float>>();
        IReadOnlySet<float> Scales(GUID p_Partition)
        {
            if (s_Known.TryGetValue(p_Partition, out var s_Scales))
                return s_Scales;

            s_Known[p_Partition] = s_Scales = [];
            foreach (var s_Place in s_Placed[p_Partition])
                foreach (var s_Outer in Scales(s_Place.Parent).ToList())
                    s_Scales.Add(MathF.Round(s_Outer * s_Place.Scale, 3));
            if (s_Scales.Count == 0)
                s_Scales.Add(1);
            return s_Scales;
        }

        var s_Added = new Dictionary<string, ScaledPhysics>(StringComparer.OrdinalIgnoreCase);
        var s_Partitions = p_Partitions.ToDictionary(p_P => p_P.PartitionGuid);
        foreach (var s_Object in s_Placed.Select(p_G => p_G.Key))
        {
            var s_Wanted = Scales(s_Object).Where(p_S => MathF.Abs(p_S - 1) > c_CollisionScaleTolerance).Order().ToList();
            if (s_Wanted.Count == 0 || (s_Partitions.GetValueOrDefault(s_Object) ?? p_Earlier(s_Object)) is not { } s_Partition)
                continue;

            foreach (var s_Physics in s_Partition.Instances.OfType<StaticModelEntityData>().Select(p_M => Find(p_M.PhysicsData)).OfType<PhysicsEntityData>().Distinct().ToList())
            {
                var s_Assets = s_Physics.ScaledAssets.Select(p_A => Find(p_A)).OfType<HavokAsset>().ToList();
                if (s_Assets.Count == 0)
                    continue;

                foreach (var s_Scale in s_Wanted)
                {
                    if (s_Assets.Any(p_A => MathF.Abs(p_A.Scale - s_Scale) <= c_CollisionScaleTolerance * s_Scale))
                        continue;

                    // One of an earlier bundle is written; one that breaks is of parts the game takes from elsewhere.
                    var s_Source = s_Assets[0];
                    if (!s_Partitions.ContainsKey(s_Object) || s_Partition is not DatabasePartition s_Own
                        || !ReferenceEquals(s_Own.FindInstance(s_Physics.InstanceId), s_Physics) || !p_CanScale(s_Source.Name))
                    {
                        ConversionReport.Count(p_Report.Underived, $"HavokAsset.Scale: {s_Source.Name} is placed at {s_Scale}, and runs into things at its own size");
                        continue;
                    }

                    var s_Name = $"{s_Source.Name}_Scale{s_Scale.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)}";
                    var s_Id = PartitionConversion.Derived(s_Own.PartitionGuid, $"{nameof(ScaleAssets)}/{s_Name}");
                    var s_Asset = new HavokAsset { InstanceId = new DataContainerId.Guid(s_Id), Name = s_Name, Scale = s_Scale };
                    s_Own.InstanceMap[s_Id] = s_Asset;
                    s_Physics.ScaledAssets.Add(new CtrRef<HavokAsset>(s_Own.PartitionGuid, s_Id));
                    s_Assets.Add(s_Asset);
                    s_Added.TryAdd(s_Name, new ScaledPhysics(s_Source.Name, s_Name, s_Scale));
                }
            }
        }

        return s_Added.Values.ToList();
    }

    /// <summary>
    /// BF3 makes the object a constraint names a second time and no constraint of it: what hangs an
    /// object on the world is in its physics resource, as the build took it from its rigid body. So
    /// the hinge goes there and leaves the partition, and the object stays where it is placed.
    /// </summary>
    public IReadOnlyList<WorldHinge> TakeHinges(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier,
        ConversionReport p_Report)
    {
        var Find = Finder(p_Partitions, p_Earlier);
        var s_Hinges = new Dictionary<string, WorldHinge>(StringComparer.OrdinalIgnoreCase);
        var s_Hung = new Dictionary<GUID, int>();
        foreach (var s_Partition in p_Partitions.OfType<DatabasePartition>())
        {
            var s_Took = false;
            foreach (var s_Hinge in s_Partition.InstanceMap.Values.OfType<PhysicsHingeConstraintData>().ToList())
            {
                if (Find(s_Hinge.ConstrainedObject) is not ReferenceObjectData s_Placed
                    || Find(s_Placed.Blueprint) is not ObjectBlueprint s_Blueprint
                    || Find(s_Blueprint.Object) is not GamePhysicsEntityData s_Entity
                    || Find(s_Entity.PhysicsData) is not PhysicsEntityData s_Physics
                    || s_Physics.ScaledAssets.Select(p_A => Find(p_A)).OfType<HavokAsset>().ToList() is not { Count: > 0 } s_Assets)
                {
                    ConversionReport.Count(p_Report.Underived, "PhysicsHingeConstraintData: an object whose physics is not converted with it, left without its hinge");
                    continue;
                }

                var s_At = s_Placed.BlueprintTransform;
                Vector3 Local(Vector3 p_Value) => new(Along(p_Value, s_At.right), Along(p_Value, s_At.up), Along(p_Value, s_At.forward));
                foreach (var s_Asset in s_Assets)
                {
                    var s_Taken = new WorldHinge(s_Asset.Name, Local(ToVector(s_Hinge.Transform.trans) - ToVector(s_At.trans)),
                        Vector3.Normalize(Local(ToVector(s_Hinge.Transform.right))), Vector3.Normalize(Local(ToVector(s_Hinge.Transform.up))),
                        s_Hinge.HasLimits ? (s_Hinge.MinAngle, s_Hinge.MaxAngle) : null, s_Hinge.AngularFriction);
                    if (!s_Hinges.TryAdd(s_Asset.Name, s_Taken) && !s_Hinges[s_Asset.Name].HangsAs(s_Taken))
                        ConversionReport.Count(p_Report.Underived, $"PhysicsHingeConstraintData: {s_Asset.Name} hangs on different hinges, and on the first of them everywhere");
                }

                bool Names(CtrRefBase p_Ref) => !p_Ref.IsNull() && ReferenceEquals(Find(p_Ref), s_Hinge);
                s_Hung[s_Placed.Blueprint.PartitionGuid] = s_Hung.GetValueOrDefault(s_Placed.Blueprint.PartitionGuid) + 1;
                foreach (var s_Prefab in s_Partition.InstanceMap.Values.OfType<PrefabBlueprint>())
                    s_Prefab.Objects.RemoveAll(Names);
                // A lamp or a ceiling's tile that breaks is spawned with its hinge.
                foreach (var s_State in s_Partition.InstanceMap.Values.OfType<HealthStateData>())
                    s_State.Objects.RemoveAll(Names);
                foreach (var s_Bus in s_Partition.InstanceMap.Values.OfType<DataBusData>())
                {
                    var s_Lost = s_Bus.PropertyConnections.RemoveAll(p_C => Names(p_C.Source) || Names(p_C.Target))
                        + s_Bus.LinkConnections.RemoveAll(p_C => Names(p_C.Source) || Names(p_C.Target))
                        + ((s_Bus as EntityBusData)?.EventConnections.RemoveAll(p_C => Names(p_C.Source) || Names(p_C.Target)) ?? 0);
                    for (var i = 0; i < s_Lost; ++i)
                        ConversionReport.Count(p_Report.Underived, "PhysicsHingeConstraintData: a connection to a hinge, which nothing reaches in a physics resource");
                }
                foreach (var s_Id in s_Partition.InstanceMap.Where(p_I => ReferenceEquals(p_I.Value, s_Hinge)).Select(p_I => p_I.Key).ToList())
                    s_Partition.InstanceMap.Remove(s_Id);
                s_Took = true;
            }

            // The hinge had a number among the blueprint's objects, and BF3 numbers them without a gap: a hung lamp's
            // prefab kept objects 1 and 2 of two, and the game kept those objects' entity buses after the level went,
            // which crashed the next level's load. A world part gets its numbers across the level after this.
            if (s_Took)
                NumberObjects(s_Partition, 0);
        }

        // The physics resource is the object's wherever it is placed, so it hangs there too.
        foreach (var s_Other in p_Partitions.SelectMany(p_P => p_P.Instances).OfType<ReferenceObjectData>().GroupBy(p_R => p_R.Blueprint.PartitionGuid))
            if (s_Hung.TryGetValue(s_Other.Key, out var s_Count) && s_Other.Count() > s_Count)
                ConversionReport.Count(p_Report.Underived, "PhysicsHingeConstraintData: an object also placed without a hinge, which hangs on it there too");

        return [.. s_Hinges.Values];
    }

    /// <remarks>
    /// ClientStaticModelGroupMember and ServerStaticModelGroupMember fire no event, the single entity's part does
    /// (ClientPartComponent::onDestruction). A member cannot stay without its shapes: the game counts their parts to the
    /// instance before them (GroupPhysicsEntity::initPartInfos).
    /// </remarks>
    public IReadOnlyDictionary<string, IReadOnlyList<PartSpan>> PlaceMembers(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier,
        Func<int, GroupMember?> p_Members, Func<string, IReadOnlyDictionary<int, PartPlacement>?> p_Placements, Action<string> p_Log)
    {
        var s_Find = Finder(p_Partitions, p_Earlier);
        var s_Taken = new Dictionary<string, IReadOnlyList<PartSpan>>(StringComparer.OrdinalIgnoreCase);
        var s_Enabled = (int)Frostbite.Utils.HashQuick("Enabled");
        var s_Variations = p_Partitions.SelectMany(p_P => p_P.Instances.OfType<ObjectVariation>().Select(p_V => (p_V.NameHash, p_P.PartitionGuid, p_V.InstanceId)))
            .GroupBy(p_V => p_V.NameHash).ToDictionary(p_G => p_G.Key, p_G => p_G.First());

        foreach (var s_Partition in p_Partitions.OfType<DatabasePartition>())
        {
            if (s_Partition.PrimaryInstance is not PrefabBlueprint s_World)
                continue;

            foreach (var s_Group in s_Partition.InstanceMap.Values.OfType<StaticModelGroupEntityData>().ToList())
            {
                bool OfGroup(CtrRefBase p_Ref) => p_Ref.PartitionGuid == s_Partition.PartitionGuid && p_Ref.InstanceId.Equals(s_Group.InstanceId);
                var s_Onto = s_World.EventConnections.Count(p_C => OfGroup(p_C.Target) && !OfGroup(p_C.Source));
                if (s_Onto > 0)
                    p_Log($"{s_Partition.Name}: {s_Onto} event(s) from outside into a group's members, which take none");

                var s_From = s_World.EventConnections.Where(p_C => OfGroup(p_C.Source)).ToList();
                var s_Switches = s_World.PropertyConnections.Where(p_C => OfGroup(p_C.Target) && !OfGroup(p_C.Source))
                    .Select(p_C => (Connection: p_C, Target: p_Members(p_C.TargetFieldId))).Where(p_S => p_S.Target?.Field == s_Enabled).ToLookup(p_S => p_S.Target!.Member);
                if (s_From.Count == 0 && s_Switches.Count == 0)
                    continue;

                var s_Within = s_From.Count(p_C => OfGroup(p_C.Target));
                if (s_Within > 0)
                    p_Log($"{s_Partition.Name}: {s_Within} event(s) from a group's member to another left, which only breaking things in the group would fire");

                var s_Physics = s_Find(s_Group.PhysicsData) is PhysicsEntityData s_Body ? s_Find(s_Body.Asset) as HavokAsset : null;
                var s_Placements = s_Physics != null ? p_Placements(s_Physics.Name) : null;
                var s_Placed = new SortedDictionary<int, List<ReferenceObjectData>>();
                var s_OutBy = s_From.Where(p_C => !OfGroup(p_C.Target)).ToLookup(p_C => p_Members(p_C.SourceEvent.Id)?.Member);
                foreach (var s_Key in s_OutBy.Select(p_G => p_G.Key).Concat(s_Switches.Select(p_G => (int?)p_G.Key)).Distinct().Order().ToList())
                {
                    string? s_Problem;
                    if (s_Key is not { } s_Index || s_Index >= s_Group.MemberDatas.Count)
                        s_Problem = "an id of no member";
                    else if ((s_Problem = Place(s_Index, s_OutBy[s_Key].ToList())) == null)
                        continue;
                    if (s_OutBy[s_Key].Any())
                        p_Log($"{s_Partition.Name}: {s_OutBy[s_Key].Count()} event(s) of member {s_Key} of a group left, which fires none: {s_Problem}");
                    if (s_Key is { } s_Kept && s_Switches[s_Kept].Any())
                        p_Log($"{s_Partition.Name}: {s_Switches[s_Kept].Count()} switch(es) of member {s_Key} of a group left, which stays on: {s_Problem}");
                }

                if (s_Placed.Count == s_Group.MemberDatas.Count && s_Placed.Count > 0)
                {
                    s_World.Objects.RemoveAll(OfGroup);
                    s_World.EventConnections.RemoveAll(p_C => OfGroup(p_C.Source) || OfGroup(p_C.Target));
                    s_World.PropertyConnections.RemoveAll(p_C => OfGroup(p_C.Source) || OfGroup(p_C.Target));
                    s_World.LinkConnections.RemoveAll(p_C => OfGroup(p_C.Source) || OfGroup(p_C.Target));
                    foreach (var s_Id in s_Partition.InstanceMap.Where(p_I => ReferenceEquals(p_I.Value, s_Group)).Select(p_I => p_I.Key).ToList())
                        s_Partition.InstanceMap.Remove(s_Id);
                    p_Log($"{s_Partition.Name}: a group gone, as all its members are placed singly");
                }
                else if (s_Placed.Count > 0)
                    s_Taken[s_Physics!.Name] = Take(s_Group, s_Placed.Keys);

                string? Place(int p_Index, List<EventConnection> p_Out)
                {
                    var s_Member = s_Group.MemberDatas[p_Index];
                    if (s_Placements == null || s_Member.PhysicsPartCountPerInstance == 0 || s_Member.InstanceTransforms.Count > 0)
                        return "its physics does not place it";
                    var s_Rest = s_Group.MemberDatas.Where((p_M, p_I) => p_I != p_Index && !s_Placed.ContainsKey(p_I)).ToList();
                    if (s_Rest.Count > 0 && s_Rest.All(p_M => p_M.PhysicsPartCountPerInstance == 0))
                        return "the group would have no physics left";
                    if (s_Find(s_Member.MemberType) is not StaticModelEntityData s_Entity
                        || (p_Partitions.FirstOrDefault(p_P => p_P.PartitionGuid == s_Member.MemberType.PartitionGuid) ?? p_Earlier(s_Member.MemberType.PartitionGuid)) is not { } s_Own
                        || s_Own.Instances.OfType<ObjectBlueprint>().FirstOrDefault(p_B => p_B.Object.InstanceId.Equals(s_Entity.InstanceId)) is not { } s_Blueprint)
                        return "its blueprint is not converted";

                    var s_At = new List<(PartPlacement Placement, uint Variation)>();
                    for (var i = 0; i < s_Member.InstanceCount; ++i)
                    {
                        if (!s_Placements.TryGetValue((int)(s_Member.PhysicsPartRange.First + i * s_Member.PhysicsPartCountPerInstance), out var s_Instance))
                            return "its physics does not place it";
                        // A single object takes the physics asset of its scale, which only the group's own data would have.
                        if (MathF.Abs(s_Instance.Scale - 1) > c_ScaleTolerance)
                            return "it is scaled";
                        var s_Variation = s_Member.InstanceObjectVariation.ElementAtOrDefault(i);
                        if (s_Variation != 0 && !s_Variations.ContainsKey(s_Variation))
                            return $"its variation {s_Variation} is not converted";
                        s_At.Add((s_Instance, s_Variation));
                    }

                    // The same event a single object of the blueprint gives out for the one in the member.
                    IReadOnlyList<int> Given(GroupMember p_Source)
                    {
                        if (s_Blueprint.Descriptor.IsNull())
                            return p_Source.Component == null ? [p_Source.Event] : [];
                        if (p_Source.Component >= s_Entity.Components.Count)
                            return [];
                        CtrRefBase s_Giver = p_Source.Component is { } s_Component ? s_Entity.Components[s_Component] : s_Blueprint.Object;
                        return s_Giver.IsNull() ? [] : s_Blueprint.EventConnections.Where(p_C => p_C.SourceEvent.Id == p_Source.Event && p_C.Source.InstanceId.Equals(s_Giver.InstanceId)
                            && p_C.Target.InstanceId.Equals(s_Blueprint.Descriptor.InstanceId)).Select(p_C => p_C.TargetEvent.Id).ToList();
                    }

                    var s_Leads = p_Out.Select(p_C => (Connection: p_C, Source: p_Members(p_C.SourceEvent.Id)!)).Select(p_C => (p_C.Connection, p_C.Source, Events: Given(p_C.Source))).ToList();
                    if (s_Leads.FirstOrDefault(p_L => p_L.Events.Count == 0 || p_L.Source.Instance >= s_Member.InstanceCount) is { Connection: { } s_Lost })
                    {
                        if (!s_Switches[p_Index].Any())
                            return $"its blueprint does not give out event {s_Lost.SourceEvent.Id}";
                        s_Leads.RemoveAll(p_L => p_L.Events.Count == 0 || p_L.Source.Instance >= s_Member.InstanceCount);
                    }

                    var s_Objects = s_At.Select((p_A, p_I) =>
                    {
                        var s_Id = PartitionConversion.MemberGuid(s_Partition.PartitionGuid, s_Group.InstanceId, p_Index, p_I);
                        var s_Object = new ReferenceObjectData
                        {
                            InstanceId = new DataContainerId.Guid(s_Id),
                            BlueprintTransform = new LinearTransform { right = ToVec(p_A.Placement.Right), up = ToVec(p_A.Placement.Up), forward = ToVec(p_A.Placement.Forward), trans = ToVec(p_A.Placement.Translation) },
                            Blueprint = new CtrRef<Blueprint>(s_Own.PartitionGuid, s_Blueprint.InstanceId),
                            CastSunShadowEnable = p_I >= s_Member.InstanceCastSunShadow.Count || s_Member.InstanceCastSunShadow[p_I],
                            IndexInBlueprint = c_NoIndex,
                            IsEventConnectionTarget = 3,
                            IsPropertyConnectionTarget = 3,
                        };
                        if (p_A.Variation != 0)
                            s_Object.ObjectVariation.SetValue(s_Variations[p_A.Variation].PartitionGuid, s_Variations[p_A.Variation].InstanceId);
                        s_Partition.InstanceMap[s_Id] = s_Object;
                        s_World.Objects.Add(new CtrRef<GameObjectData>(s_Partition.PartitionGuid, s_Id));
                        return s_Object;
                    }).ToList();

                    // Two events of the source may be one of the object's: it leads to each target once.
                    var s_Led = new HashSet<(int, int, GUID, DataContainerId, int, EventConnectionTargetType)>();
                    foreach (var (s_Connection, s_Source, s_Events) in s_Leads)
                    {
                        s_World.EventConnections.Remove(s_Connection);
                        foreach (var s_Event in s_Events.Where(p_E => s_Led.Add((s_Source.Instance, p_E, s_Connection.Target.PartitionGuid, s_Connection.Target.InstanceId, s_Connection.TargetEvent.Id, s_Connection.TargetType))))
                            s_World.EventConnections.Add(new EventConnection
                            {
                                Source = new CtrRef<DataContainer>(s_Partition.PartitionGuid, s_Objects[s_Source.Instance].InstanceId),
                                Target = s_Connection.Target,
                                SourceEvent = new EventSpec { Id = s_Event },
                                TargetEvent = s_Connection.TargetEvent,
                                TargetType = s_Connection.TargetType,
                            });
                    }

                    var s_Switched = 0;
                    foreach (var (s_Connection, s_Target) in s_Switches[p_Index].Where(p_S => p_S.Target!.Instance < s_Objects.Count))
                    {
                        s_World.PropertyConnections.Remove(s_Connection);
                        s_World.PropertyConnections.Add(new PropertyConnection
                        {
                            Source = s_Connection.Source,
                            Target = new CtrRef<DataContainer>(s_Partition.PartitionGuid, s_Objects[s_Target!.Instance].InstanceId),
                            SourceFieldId = s_Connection.SourceFieldId,
                            TargetFieldId = s_Enabled,
                        });
                        s_Objects[s_Target.Instance].IsPropertyConnectionTarget = (sbyte)Realm.Realm_ClientAndServer;
                        ++s_Switched;
                    }

                    bool Into(CtrRefBase p_Target, int p_Id) => OfGroup(p_Target) && p_Members(p_Id)?.Member == p_Index;
                    var s_Into = s_World.EventConnections.RemoveAll(p_C => Into(p_C.Source, p_C.SourceEvent.Id) || Into(p_C.Target, p_C.TargetEvent.Id))
                        + s_World.PropertyConnections.RemoveAll(p_C => Into(p_C.Source, p_C.SourceFieldId) || Into(p_C.Target, p_C.TargetFieldId));
                    s_Placed[p_Index] = s_Objects;
                    p_Log($"{s_Partition.Name}: {s_Objects.Count} {s_Blueprint.Name} placed singly from member {p_Index} of a group, {s_Leads.Select(p_L => p_L.Source.Instance).Distinct().Count()} of them with {s_Led.Count} event connection(s), {s_Switched} switched on and off"
                        + (s_Into > 0 ? $"; {s_Into} connection(s) into the member let go" : ""));
                    return null;
                }
            }

            NumberObjects(s_Partition, 0);
        }

        return s_Taken;
    }

    /// <summary>Takes members out of a group: the parts and network ids of the ones after them move up. The parts taken.</summary>
    private static List<PartSpan> Take(StaticModelGroupEntityData p_Group, IReadOnlyCollection<int> p_Members)
    {
        var s_Out = p_Members.Select(p_I => p_Group.MemberDatas[p_I]).ToList();
        p_Group.MemberDatas.RemoveAll(s_Out.Contains);

        static uint Count(IndexRange p_Range) => p_Range.Last - p_Range.First + 1;
        static IndexRange Up(IndexRange p_Range, IEnumerable<IndexRange> p_Out)
        {
            var s_By = (uint)p_Out.Where(p_O => p_O.First < p_Range.First).Sum(p_O => Count(p_O));
            return new IndexRange { First = p_Range.First - s_By, Last = p_Range.Last - s_By };
        }

        var s_Parts = s_Out.Where(p_M => p_M.PhysicsPartCountPerInstance > 0).Select(p_M => p_M.PhysicsPartRange).ToList();
        var s_Ids = s_Out.Where(p_M => p_M.NetworkIdCountPerInstance > 0).Select(p_M => p_M.NetworkIdRange).ToList();
        foreach (var s_Member in p_Group.MemberDatas)
        {
            if (s_Member.PhysicsPartCountPerInstance > 0)
                s_Member.PhysicsPartRange = Up(s_Member.PhysicsPartRange, s_Parts);
            if (s_Member.NetworkIdCountPerInstance > 0)
                s_Member.NetworkIdRange = Up(s_Member.NetworkIdRange, s_Ids);
        }

        p_Group.NetworkIdCount -= (uint)s_Ids.Sum(p_R => Count(p_R));
        return s_Parts.Select(p_R => new PartSpan((int)p_R.First, (int)Count(p_R))).ToList();
    }

    public (DatabasePartitionBase Object, string Physics)? PlaceCollision(DatabasePartitionBase p_Prefab, IEnumerable<DatabasePartitionBase> p_Partitions, string p_Name, GUID p_Guid)
    {
        if (p_Prefab is not DatabasePartition { PrimaryInstance: PrefabBlueprint s_Part } s_World)
            return null;

        // Any will do: it is not drawn. One that hides what is behind it would still do that.
        if (p_Partitions.Where(p_P => p_P.PrimaryInstance is RigidMeshAsset { OccluderMeshEnable: false }).MinBy(p_P => p_P.Name, StringComparer.Ordinal) is not { } s_Mesh)
            return null;

        var s_Physics = p_Name + "_physics_win32";
        var s_Object = OwnObjects.Collision(p_Name, p_Guid, s_Physics, new CtrRef<MeshAsset>(s_Mesh.PartitionGuid, s_Mesh.PrimaryInstance.InstanceId));
        var s_Id = PartitionConversion.Derived(s_World.PartitionGuid, $"{nameof(PlaceCollision)}/{p_Guid}");
        s_World.InstanceMap[s_Id] = new ReferenceObjectData
        {
            InstanceId = new DataContainerId.Guid(s_Id),
            BlueprintTransform = new LinearTransform { right = new Vec3 { x = 1 }, up = new Vec3 { y = 1 }, forward = new Vec3 { z = 1 } },
            Blueprint = new CtrRef<Blueprint>(p_Guid, s_Object.PrimaryInstance.InstanceId),
            IndexInBlueprint = c_NoIndex,
            IsEventConnectionTarget = 3,
            IsPropertyConnectionTarget = 3,
        };
        s_Part.Objects.Add(new CtrRef<GameObjectData>(s_World.PartitionGuid, s_Id));
        // A prefab's objects are numbered without a gap; a world part gets its numbers across the level after this.
        if (s_Part is not WorldPartData)
            NumberObjects(s_World, 0);
        return (s_Object, s_Physics);
    }

    public bool PlaceWater(DatabasePartitionBase p_Prefab, string p_Physics)
    {
        if (p_Prefab is not DatabasePartition { PrimaryInstance: PrefabBlueprint s_Part } s_World)
            return false;

        // The engine finds the resource by the asset's name.
        var (s_Asset, s_Water) = (PartitionConversion.Derived(s_World.PartitionGuid, $"{nameof(WaterAsset)}/{p_Physics}"), PartitionConversion.Derived(s_World.PartitionGuid, $"{nameof(PlaceWater)}/{p_Physics}"));
        s_World.InstanceMap[s_Asset] = new WaterAsset { InstanceId = new DataContainerId.Guid(s_Asset), Name = p_Physics };
        s_World.InstanceMap[s_Water] = new WaterEntityData
        {
            InstanceId = new DataContainerId.Guid(s_Water),
            Transform = new LinearTransform { right = new Vec3 { x = 1 }, up = new Vec3 { y = 1 }, forward = new Vec3 { z = 1 } },
            Enabled = true,
            Asset = new CtrRef<WaterAsset>(s_World.PartitionGuid, s_Asset),
            IndexInBlueprint = c_NoIndex,
            IsEventConnectionTarget = 3,
            IsPropertyConnectionTarget = 3,
        };
        s_Part.Objects.Add(new CtrRef<GameObjectData>(s_World.PartitionGuid, s_Water));
        if (s_Part is not WorldPartData)
            NumberObjects(s_World, 0);
        return true;
    }

    public void Light(DatabasePartitionBase p_Effect, EffectLight p_Light)
    {
        var s_Effect = (DatabasePartition)p_Effect;
        var s_Id = PartitionConversion.InstanceGuid(p_Effect.PartitionGuid, p_Light.Instance);
        if (s_Effect.InstanceMap.GetValueOrDefault(s_Id) is EmitterEntityData s_Entity)
            s_Entity.Emitter = new CtrRef<EmitterAsset>(p_Effect.PartitionGuid, OwnObjects.Light(s_Effect, $"{p_Effect.Name}/light_{s_Id}", $"{nameof(Light)}/{s_Id}", p_Light).InstanceId);
    }

    public IReadOnlySet<string> PartListAssets(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier)
    {
        var Find = Finder(p_Partitions, p_Earlier);
        var s_Assets = p_Partitions.SelectMany(p_P => p_P.Instances).OfType<PhysicsEntityData>()
            .SelectMany(p_P => p_P.ScaledAssets.Select(p_A => (Asset: Find(p_A) as HavokAsset, p_P.EncapsulatePartsInLists)))
            .Where(p_A => p_A.Asset != null).ToLookup(p_A => p_A.EncapsulatePartsInLists, p_A => p_A.Asset!.Name);
        var s_InLists = s_Assets[true].ToHashSet(StringComparer.OrdinalIgnoreCase);

        // One resource cannot be both: a list of parts is not what another object's collision is made as.
        if (s_Assets[false].FirstOrDefault(s_InLists.Contains) is { } s_Shared)
            throw new System.IO.InvalidDataException($"{s_Shared} is the physics of a debris cluster and of another object.");
        return s_InLists;
    }

    /// <remarks>CharacterPhysicsEntity::snapToLadder; the game's own ladders have one box, a few centimetres deep.</remarks>
    public IReadOnlySet<string> LadderAssets(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier)
    {
        var Find = Finder(p_Partitions, p_Earlier);
        return p_Partitions.SelectMany(p_P => p_P.Instances).OfType<GamePhysicsEntityData>().Where(p_E => p_E.Components.Any(p_C => Find(p_C) is LadderComponentData))
            .Select(p_E => Find(p_E.PhysicsData)).OfType<PhysicsEntityData>().SelectMany(p_P => p_P.ScaledAssets.Select(p_A => Find(p_A))).OfType<HavokAsset>()
            .Select(p_A => p_A.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    private static Vector3 ToVector(Vec3 p_Value) => new(p_Value.x, p_Value.y, p_Value.z);

    private static Vec3 ToVec(Vector3 p_Value) => new() { x = p_Value.X, y = p_Value.Y, z = p_Value.Z };

    /// <summary>The coordinate of a vector along an axis that may be scaled.</summary>
    private static float Along(Vector3 p_Value, Vec3 p_Axis) => Vector3.Dot(p_Value, ToVector(p_Axis)) / ToVector(p_Axis).LengthSquared();

    /// <summary>
    /// Gives each static model group member the mesh entity it is drawn with, in the group's own
    /// partition: composite or rigid after the mesh of the member's type, which is all an engine that
    /// draws the member type itself sets.
    /// </summary>
    private static void MemberMeshes(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier, ConversionReport p_Report)
    {
        var Find = Finder(p_Partitions, p_Earlier);
        foreach (var s_Partition in p_Partitions.OfType<DatabasePartition>())
        {
            foreach (var s_Group in s_Partition.InstanceMap.Values.OfType<StaticModelGroupEntityData>().ToList())
            {
                for (var i = 0; i < s_Group.MemberDatas.Count; ++i)
                {
                    var s_Member = s_Group.MemberDatas[i];

                    // The game reads each member's type without a check, and the group's physics has the member's
                    // parts in any case, so a member can neither go without its type nor be left out alone.
                    if (s_Member.MemberType.IsNull())
                        throw new System.IO.InvalidDataException($"Member {i} of static model group {s_Group.InstanceId} in {s_Partition.Name} has no type: " +
                            "what it places is not converted. Convert it too, with an exception ('!') to the prefix that leaves it out.");
                    if (!s_Member.MeshEntityType.IsNull())
                        continue;

                    if (Find(s_Member.MemberType) is not StaticModelEntityData { Mesh: var s_Mesh } || s_Mesh.IsNull())
                    {
                        ConversionReport.Count(p_Report.Underived, $"{c_MeshEntityType}: a member whose type's mesh is not converted with it");
                        continue;
                    }

                    SpatialEntityData s_Entity = Find(s_Mesh) is CompositeMeshAsset
                        ? new CompositeMeshEntityData { Mesh = new CtrRef<CompositeMeshAsset>(s_Mesh.PartitionGuid, s_Mesh.InstanceId) }
                        : new RigidMeshEntityData { Mesh = new CtrRef<RigidMeshAsset>(s_Mesh.PartitionGuid, s_Mesh.InstanceId) };
                    var s_Guid = PartitionConversion.Derived(s_Partition.PartitionGuid, $"{c_MeshEntityType}/{s_Group.InstanceId}/{i}");
                    s_Entity.InstanceId = new DataContainerId.Guid(s_Guid);
                    s_Entity.Transform = new LinearTransform
                    {
                        right = new Vec3 { x = 1 },
                        up = new Vec3 { y = 1 },
                        forward = new Vec3 { z = 1 },
                    };
                    s_Entity.IndexInBlueprint = c_NoIndex;
                    s_Entity.IsEventConnectionTarget = 3;
                    s_Entity.IsPropertyConnectionTarget = 3;
                    s_Partition.InstanceMap[s_Guid] = s_Entity;
                    s_Member.MeshEntityType = new CtrRef<EntityData>(s_Partition.PartitionGuid, s_Guid);
                }
            }
        }
    }

    /// <summary>
    /// Gives each static model group member the scale of its instances, which the game multiplies
    /// the rigid placement it takes from the group's physics by. A source that scales them in the
    /// physics alone has none here, and one that places its instances itself needs none.
    /// </summary>
    private static void MemberScales(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<string, IReadOnlyDictionary<int, float>?> p_PartScales, ConversionReport p_Report)
    {
        foreach (var s_Partition in p_Partitions)
        {
            foreach (var s_Group in s_Partition.Instances.OfType<StaticModelGroupEntityData>())
            {
                if (Find(s_Partition, s_Group.PhysicsData) is not PhysicsEntityData s_Physics || Find(s_Partition, s_Physics.Asset) is not HavokAsset s_Asset
                    || p_PartScales(s_Asset.Name) is not { } s_Scales)
                    continue;

                foreach (var s_Member in s_Group.MemberDatas)
                {
                    if (s_Member.InstanceTransforms.Count > 0 || s_Member.InstanceScale.Count > 0 || s_Member.PhysicsPartCountPerInstance == 0)
                        continue;

                    var s_Instances = new List<float>();
                    for (var i = 0u; i < s_Member.InstanceCount; ++i)
                    {
                        if (!s_Scales.TryGetValue((int)(s_Member.PhysicsPartRange.First + i * s_Member.PhysicsPartCountPerInstance), out var s_Scale))
                        {
                            ConversionReport.Count(p_Report.Underived, $"{c_InstanceScale}: an instance the physics does not place");
                            s_Scale = 1;
                        }
                        s_Instances.Add(s_Scale);
                    }

                    if (s_Instances.Any(p_S => MathF.Abs(p_S - 1) > c_ScaleTolerance))
                        s_Member.InstanceScale = s_Instances;
                }
            }
        }
    }

    /// <summary>How far from one a scale is still rounding, as where the physics is built.</summary>
    private const float c_ScaleTolerance = 1e-4f;

    /// <summary>Finds what a reference points at among partitions converted together and, behind them, earlier ones.</summary>
    private static Func<CtrRefBase, DataContainerBase?> Finder(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier)
    {
        var s_Converted = p_Partitions.ToDictionary(p_P => p_P.PartitionGuid);
        return p_Ref => (s_Converted.GetValueOrDefault(p_Ref.PartitionGuid) ?? p_Earlier(p_Ref.PartitionGuid)) is { } s_Partition ? Find(s_Partition, p_Ref) : null;
    }

    /// <summary>The instance a reference points at in the partition, if it points into it.</summary>
    private static DataContainerBase? Find(DatabasePartitionBase p_Partition, CtrRefBase p_Ref) =>
        p_Ref.PartitionGuid == p_Partition.PartitionGuid ? p_Partition.FindInstance(p_Ref.InstanceId) : null;

    private static void SortByHash<T>(RefArray<T> p_List, DatabasePartitionBase p_Partition, Func<DataContainerBase?, uint?> p_Hash) where T : DataContainerBase
    {
        var s_Sorted = p_List.Where(p_R => p_Hash(Find(p_Partition, p_R)) != null).OrderBy(p_R => p_Hash(Find(p_Partition, p_R))).ToList();
        p_List.Clear();
        p_List.AddRange(s_Sorted);
    }

    /// <summary>
    /// Names an emitter's document and template after the partition, where they have no name, and
    /// sets each sound's name hash.
    /// </summary>
    private static void Name(DatabasePartitionBase p_Partition)
    {
        foreach (var s_Instance in p_Partition.Instances)
        {
            switch (s_Instance)
            {
                case EmitterDocument { Name.Length: 0 } s_Document:
                    s_Document.Name = p_Partition.Name;
                    break;
                case EmitterTemplateData { Name.Length: 0 } s_Template:
                    s_Template.Name = p_Partition.Name;
                    break;
            }
        }

        foreach (var s_Sound in p_Partition.Instances.OfType<SoundDataAsset>())
            s_Sound.NameHash = Frostbite.Utils.HashQuick(s_Sound.Name);

        // A mesh asset finds its MeshSet by the hash of its name in lower case.
        foreach (var s_Mesh in p_Partition.Instances.OfType<MeshAsset>())
            s_Mesh.NameHash = Frostbite.Utils.HashQuickLowerCase(s_Mesh.Name);
    }

    /// <summary>
    /// Lists in a world part the objects nothing in it refers to, which other blueprints link to (a
    /// mode's spawn points and areas): the game creates only listed objects.
    /// </summary>
    private static void ListLinkedObjects(DatabasePartitionBase p_Partition)
    {
        if (p_Partition.PrimaryInstance is not WorldPartData s_Part)
            return;

        var s_Referenced = p_Partition.Instances.Where(p_I => p_I != s_Part)
            .SelectMany(PartitionConversion.References)
            .Concat(s_Part.Objects)
            .Where(p_R => p_R.PartitionGuid == p_Partition.PartitionGuid)
            .Select(p_R => p_R.InstanceId)
            .ToHashSet();
        foreach (var s_Object in p_Partition.Instances.OfType<GameObjectData>().Where(p_O => !s_Referenced.Contains(p_O.InstanceId)))
            s_Part.Objects.Add(new CtrRef<GameObjectData>(p_Partition.PartitionGuid, s_Object.InstanceId));
    }

    /// <summary>
    /// Numbers a blueprint's objects and their components from <paramref name="p_First"/> in the
    /// order a walk through them first reaches them, returning how many; components of components,
    /// an effect's objects and objects the walk does not reach have no index.
    /// </summary>
    private static int NumberObjects(DatabasePartitionBase p_Partition, int p_First)
    {
        foreach (var s_Object in p_Partition.Instances.OfType<GameObjectData>())
            s_Object.IndexInBlueprint = c_NoIndex;

        IEnumerable<CtrRefBase> s_Roots = p_Partition.PrimaryInstance switch
        {
            PrefabBlueprint s_Prefab => s_Prefab.Objects,
            ObjectBlueprint s_Blueprint => [s_Blueprint.Object],
            _ => [],
        };

        var s_Next = p_First;
        var s_Reached = new HashSet<GameObjectData>(ReferenceEqualityComparer.Instance);
        foreach (var s_Root in s_Roots)
            Number(s_Root, null, 0);
        return s_Next - p_First;

        void Number(CtrRefBase p_Ref, GameObjectData? p_Parent, int p_Depth)
        {
            if (Find(p_Partition, p_Ref) is not GameObjectData s_Object || !s_Reached.Add(s_Object))
                return;

            if (p_Depth == 0 || (p_Depth == 1 && p_Parent is not EffectEntityData))
                s_Object.IndexInBlueprint = (ushort)s_Next++;

            foreach (var s_Component in Components(s_Object))
                Number(s_Component, s_Object, p_Depth + 1);
        }
    }

    private static IEnumerable<CtrRefBase> Components(GameObjectData p_Object) => p_Object switch
    {
        GameEntityData s_Entity => s_Entity.Components,
        EffectEntityData s_Effect => s_Effect.Components,
        ComponentData s_Component => s_Component.Components,
        _ => [],
    };

    /// <summary>
    /// The components among these objects and, through each, its own (an entity's components are
    /// its own), or none if one is in another partition. A null reference counts as a component,
    /// as one the build left out.
    /// </summary>
    private static int? ComponentCount(RefArray<GameObjectData> p_Objects, DatabasePartitionBase p_Partition)
    {
        var s_Count = 0;
        foreach (var s_Ref in p_Objects)
        {
            if (s_Ref.IsNull())
            {
                s_Count++;
                continue;
            }

            switch (Find(p_Partition, s_Ref))
            {
                case null:
                    return null;
                case ComponentData s_Component:
                    if (ComponentCount(s_Component.Components, p_Partition) is not { } s_Own)
                        return null;
                    s_Count += 1 + s_Own;
                    break;
            }
        }

        return s_Count;
    }
}
