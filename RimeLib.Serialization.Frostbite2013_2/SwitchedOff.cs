using System;
using System.Collections.Generic;
using System.Linq;
using fb.Core;
using fb.Entity;
using fb.GameShared;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using FbUtils = RimeLib.Frostbite.Utils;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// Follows the Enabled of each reference with a model back to what sets it as a Frostbite 2013.2 level starts: a switch, a
/// sequence that shows its first frame, or logic between them and it, through the interfaces of the prefabs and worlds on
/// the way, into them and out of them. What cannot be told, or differs between the places a prefab is used in, counts as on.
/// </summary>
public class SwitchedOff : ISwitchedOff
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public SwitchedObjects Of(DatabasePartitionBase p_Level, Func<GUID, DatabasePartitionBase?> p_Open, Func<string, DatabasePartitionBase?> p_OpenName) =>
        new Level(p_Level, p_Open, p_OpenName).Switched();

    private readonly record struct Pin(GUID Partition, DataContainerId Instance, int Field);

    private sealed class Level
    {
        private static readonly int s_Enabled = Id("Enabled");
        private static readonly int s_Visible = Id("Visible");
        private static readonly int s_In = Id("In");
        private static readonly int s_Out = Id("Out");
        private static readonly int s_Value = Id("Value");
        private static readonly int s_InputSelect = Id("InputSelect");
        private static readonly int[] s_HubInputs = Enumerable.Range(0, 32).Select(p_I => Id($"In{p_I}")).ToArray();

        private readonly Dictionary<GUID, DatabasePartitionBase> m_Partitions = new();

        /// <summary>What sets a field, by the field.</summary>
        private readonly Dictionary<Pin, List<Pin>> m_Sources = new();

        /// <summary>The references to a blueprint, by its partition.</summary>
        private readonly Dictionary<GUID, List<(GUID Partition, ReferenceObjectData Reference)>> m_Users = new();

        /// <summary>The partition of the blueprint that a reference places.</summary>
        private readonly Dictionary<(GUID, DataContainerId), GUID> m_Placed = new();
        private readonly Dictionary<GUID, bool> m_HasModel = new();
        private readonly Func<GUID, DatabasePartitionBase?> m_Open;
        private readonly Dictionary<GUID, bool> m_WorldsOff = new();

        /// <summary>The switches and sequences asked for a value since it was cleared.</summary>
        private readonly HashSet<(GUID, DataContainerId)> m_Asked = new();

        public Level(DatabasePartitionBase p_Level, Func<GUID, DatabasePartitionBase?> p_Open, Func<string, DatabasePartitionBase?> p_OpenName)
        {
            m_Open = p_Open;
            var s_Next = new Queue<DatabasePartitionBase>([p_Level]);
            while (s_Next.TryDequeue(out var s_Partition))
            {
                if (s_Partition.PrimaryInstance is not (PrefabBlueprint or ObjectBlueprint) || !m_Partitions.TryAdd(s_Partition.PartitionGuid, s_Partition))
                    continue;

                foreach (var s_Connection in ((Blueprint)s_Partition.PrimaryInstance).PropertyConnections.Where(p_C => !p_C.Source.IsNull() && !p_C.Target.IsNull()))
                {
                    var s_Target = new Pin(s_Connection.Target.PartitionGuid, s_Connection.Target.InstanceId, s_Connection.TargetFieldId);
                    if (!m_Sources.TryGetValue(s_Target, out var s_Sources))
                        m_Sources[s_Target] = s_Sources = [];
                    s_Sources.Add(new Pin(s_Connection.Source.PartitionGuid, s_Connection.Source.InstanceId, s_Connection.SourceFieldId));
                }

                foreach (var s_Reference in s_Partition.Instances.OfType<ReferenceObjectData>().Where(p_R => !p_R.Excluded))
                {
                    var s_World = (s_Reference as SubWorldReferenceObjectData)?.BundleName;
                    var s_Placed = !string.IsNullOrEmpty(s_World) ? p_OpenName(s_World.ToLowerInvariant()) : s_Reference.Blueprint.IsNull() ? null
                        : m_Partitions.GetValueOrDefault(s_Reference.Blueprint.PartitionGuid) ?? p_Open(s_Reference.Blueprint.PartitionGuid);
                    if (s_Placed == null)
                        continue;

                    if (!m_Users.TryGetValue(s_Placed.PartitionGuid, out var s_Users))
                        m_Users[s_Placed.PartitionGuid] = s_Users = [];
                    s_Users.Add((s_Partition.PartitionGuid, s_Reference));
                    m_Placed[(s_Partition.PartitionGuid, s_Reference.InstanceId)] = s_Placed.PartitionGuid;
                    s_Next.Enqueue(s_Placed);
                }
            }
        }

        public SwitchedObjects Switched()
        {
            var s_Off = new List<PlacedObject>();
            var s_On = new List<(PlacedObject Object, List<(GUID, DataContainerId)> Switches)>();
            var s_Switches = new HashSet<(GUID, DataContainerId)>();
            void Add(PlacedObject p_Object, bool p_WorldIsOff)
            {
                m_Asked.Clear();
                var s_Value = Input(new Pin(p_Object.Partition, p_Object.Reference, p_Object.Member?.Field ?? s_Enabled), null, []);
                if (p_WorldIsOff || s_Value == false)
                {
                    s_Off.Add(p_Object);
                    s_Switches.UnionWith(m_Asked);
                }
                else if (s_Value == true)
                {
                    s_On.Add((p_Object, m_Asked.ToList()));
                }
            }

            foreach (var (s_Blueprint, s_Users) in m_Users)
            {
                // A world is left out by what it places.
                if (m_Partitions.TryGetValue(s_Blueprint, out var s_Placed) && !IsWorld(s_Placed) && HasModel(s_Blueprint))
                    s_Users.ForEach(p_U => Add(new PlacedObject(p_U.Partition, p_U.Reference.InstanceId, s_Placed.Name), WorldIsOff(p_U.Partition)));
            }

            var s_Members = new GroupMembers();
            foreach (var s_Field in m_Sources.Keys)
            {
                if (m_Partitions.GetValueOrDefault(s_Field.Partition)?.FindInstance(s_Field.Instance) is StaticModelGroupEntityData s_Group
                    && s_Members.Of(s_Field.Field) is { Field: { } s_Of } s_Member && s_Of == s_Enabled && s_Member.Member < s_Group.MemberDatas.Count)
                    Add(new PlacedObject(s_Field.Partition, s_Field.Instance, m_Open(s_Group.MemberDatas[s_Member.Member].MemberType.PartitionGuid)?.Name ?? "a group's member") { Member = (s_Member.Member, s_Member.Instance, s_Field.Field) }, false);
            }

            return new SwitchedObjects(Ordered(s_Off), Ordered(s_On.Where(p_O => p_O.Switches.Exists(s_Switches.Contains)).Select(p_O => p_O.Object)), new HashSet<int> { s_Enabled, s_Visible });

            static List<PlacedObject> Ordered(IEnumerable<PlacedObject> p_Objects) => p_Objects.OrderBy(p_O => p_O.What, StringComparer.Ordinal).ToList();
        }

        private static bool IsWorld(DatabasePartitionBase p_Partition) => p_Partition.PrimaryInstance is WorldData or SubWorldData or WorldPartData;

        /// <summary>Whether a reference is switched off, or the world it is in is.</summary>
        private bool IsOff(GUID p_Partition, ReferenceObjectData p_Reference) =>
            Input(new Pin(p_Partition, p_Reference.InstanceId, s_Enabled), null, []) == false
            || WorldIsOff(p_Partition);

        private bool WorldIsOff(GUID p_World)
        {
            if (m_WorldsOff.TryGetValue(p_World, out var s_Off))
                return s_Off;
            // A world can refer to the one that loads it.
            m_WorldsOff[p_World] = false;
            return m_WorldsOff[p_World] = IsWorld(m_Partitions[p_World]) && m_Users.TryGetValue(p_World, out var s_Users) && s_Users.All(p_U => IsOff(p_U.Partition, p_U.Reference));
        }

        private bool HasModel(GUID p_Blueprint)
        {
            if (m_HasModel.TryGetValue(p_Blueprint, out var s_Has))
                return s_Has;
            m_HasModel[p_Blueprint] = false;
            return m_HasModel[p_Blueprint] = m_Partitions.TryGetValue(p_Blueprint, out var s_Partition)
                && (s_Partition.Instances.Any(p_I => p_I is StaticModelEntityData)
                    || s_Partition.Instances.OfType<ReferenceObjectData>().Any(p_R => !p_R.Blueprint.IsNull() && HasModel(p_R.Blueprint.PartitionGuid)));
        }

        /// <summary>What a field is at the start, <paramref name="p_Own"/> where nothing sets it; null where that cannot be told.</summary>
        private bool? Input(Pin p_Field, bool? p_Own, HashSet<Pin> p_Seen)
        {
            if (!m_Sources.TryGetValue(p_Field, out var s_Sources))
                return p_Own;
            return p_Seen.Add(p_Field) ? Same(s_Sources.Select(p_S => Output(p_S, [.. p_Seen]))) : null;
        }

        /// <summary>The same for a whole number: what a constant or a synced number gives, through interfaces.</summary>
        private int? Number(Pin p_Field, int? p_Own, HashSet<Pin> p_Seen)
        {
            if (!m_Sources.TryGetValue(p_Field, out var s_Sources))
                return p_Own;
            return p_Seen.Add(p_Field) ? Same(s_Sources.Select(p_S => NumberOut(p_S, [.. p_Seen]))) : null;
        }

        private int? NumberOut(Pin p_Source, HashSet<Pin> p_Seen)
        {
            var s_Object = m_Partitions.GetValueOrDefault(p_Source.Partition)?.FindInstance(p_Source.Instance);
            return s_Object switch
            {
                IntEntityData s_Int when p_Source.Field == s_Value => s_Int.DefaultValue,
                SyncedIntEntityData s_Int when p_Source.Field == s_Out => Number(p_Source with { Field = s_In }, s_Int.In, p_Seen),
                InterfaceDescriptorData s_Interface => FromUsers(p_Source, p_U => Number(p_U, int.TryParse(Own(s_Interface, p_Source.Field), out var s_Own) ? s_Own : null, [.. p_Seen])),
                ReferenceObjectData => Inside(p_Source) is { } s_Inside ? Number(s_Inside, null, p_Seen) : null,
                _ => null,
            };
        }

        /// <summary>The value an interface gives a field that no user of it sets.</summary>
        private static string? Own(InterfaceDescriptorData p_Interface, int p_Field) => p_Interface.Fields.FirstOrDefault(p_F => p_F.Id == p_Field)?.Value.Split(' ').Last();

        /// <summary>What the users of a blueprint give a field of its interface, where they agree.</summary>
        private T? FromUsers<T>(Pin p_Field, Func<Pin, T?> p_Value) where T : struct =>
            m_Users.TryGetValue(p_Field.Partition, out var s_Users) ? Same(s_Users.Select(p_U => p_Value(new Pin(p_U.Partition, p_U.Reference.InstanceId, p_Field.Field)))) : null;

        /// <summary>The field of its blueprint's interface that a reference passes out.</summary>
        private Pin? Inside(Pin p_Field) =>
            m_Placed.TryGetValue((p_Field.Partition, p_Field.Instance), out var s_Blueprint)
            && m_Partitions.TryGetValue(s_Blueprint, out var s_Placed)
            && s_Placed.Instances.OfType<InterfaceDescriptorData>().FirstOrDefault() is { } s_Interface
                ? new Pin(s_Blueprint, s_Interface.InstanceId, p_Field.Field)
                : null;

        private static T? Same<T>(IEnumerable<T?> p_Values) where T : struct
        {
            var s_Values = p_Values.Distinct().ToList();
            return s_Values.Count == 1 ? s_Values[0] : null;
        }

        private bool? Output(Pin p_Source, HashSet<Pin> p_Seen)
        {
            if (!m_Partitions.TryGetValue(p_Source.Partition, out var s_Partition))
                return null;

            bool? In(string p_Name, bool? p_Own) => Input(p_Source with { Field = Id(p_Name) }, p_Own, p_Seen);

            var s_Object = s_Partition.FindInstance(p_Source.Instance);
            if (s_Object is SyncedBoolEntityData or BoolEntityData or SequenceEntityData)
                m_Asked.Add((p_Source.Partition, p_Source.Instance));

            switch (s_Object)
            {
                case SyncedBoolEntityData s_Switch when p_Source.Field == s_Out:
                    return Input(p_Source with { Field = s_In }, s_Switch.In, p_Seen);
                case BoolEntityData s_Bool:
                    return s_Bool.DefaultValue;
                case NotEntityData s_Not when p_Source.Field == s_Out:
                    return !Input(p_Source with { Field = s_In }, s_Not.In, p_Seen);
                case AndEntityData s_And when p_Source.Field == s_Out:
                {
                    var s_Inputs = Inputs(s_And.InputCount).ToList();
                    return s_Inputs.Contains(false) ? false : s_Inputs.Contains(null) ? null : true;
                }
                case OrEntityData s_Or when p_Source.Field == s_Out:
                {
                    var s_Inputs = Inputs(s_Or.InputCount).ToList();
                    return s_Inputs.Contains(true) ? true : s_Inputs.Contains(null) ? null : false;
                }
                case BoolHubEntityData s_Hub when p_Source.Field == s_Out:
                {
                    if (Number(p_Source with { Field = s_InputSelect }, s_Hub.InputSelect, [.. p_Seen]) is { } s_Selected)
                        return s_Selected >= 0 && s_Selected < s_HubInputs.Length ? Input(p_Source with { Field = s_HubInputs[s_Selected] }, null, p_Seen) : null;
                    // Whichever it passes on.
                    return Same(s_HubInputs.Select(p_I => p_Source with { Field = p_I }).Where(m_Sources.ContainsKey).Select(p_I => Input(p_I, null, [.. p_Seen])));
                }
                case ReferenceObjectData:
                    return Inside(p_Source) is { } s_Inside ? Input(s_Inside, null, p_Seen) : null;
                case SequenceEntityData s_Sequence:
                    return FirstFrame(s_Partition, s_Sequence, p_Source.Field);
                case InterfaceDescriptorData s_Interface:
                    return FromUsers(p_Source, p_U => Input(p_U, bool.TryParse(Own(s_Interface, p_Source.Field), out var s_Own) ? s_Own : null, [.. p_Seen]));
                default:
                    return null;
            }

            IEnumerable<bool?> Inputs(uint p_Count) => Enumerable.Range(1, (int)p_Count).Select(p_I => In($"In{p_I}", null));
        }

        /// <summary>What a sequence that waits sets a field to until it plays; one that plays by itself does not keep anything off.</summary>
        private static bool? FirstFrame(DatabasePartitionBase p_Partition, SequenceEntityData p_Sequence, int p_Field)
        {
            var s_Track = p_Sequence.PropertyTracks.Where(p_T => !p_T.IsNull()).Select(p_T => p_Partition.FindInstance(p_T.InstanceId)).OfType<BoolPropertyTrackData>().FirstOrDefault(p_T => p_T.Id == p_Field);
            if (s_Track == null || s_Track.Values.Count == 0 || s_Track.Values.Count != s_Track.Times.Count)
                return null;
            if (p_Sequence.AutoStart || !p_Sequence.AutoPlayFirstFrame)
                return Same(s_Track.Values.Select(p_V => (bool?)p_V));

            var s_Key = s_Track.Times.FindLastIndex(p_T => p_T <= p_Sequence.SequenceStartTime);
            return s_Track.Values[System.Math.Max(s_Key, 0)];
        }

        private static int Id(string p_Name) => (int)FbUtils.HashQuick(p_Name);
    }
}
