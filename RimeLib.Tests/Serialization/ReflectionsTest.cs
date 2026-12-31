using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Shared;
using Xunit;
using Havana = Rime.Serialization.Havana;
using Venice = Rime.Serialization.Venice;

namespace RimeLib.Tests.Serialization;

/// <summary>Hardline's doors in Battlefield 3, played here by the events and properties the converted prefab connects.</summary>
public class ReflectionsTest
{
    private const float c_Closed = 0;
    private const float c_Open = 90;

    private readonly GUID m_Id = new(Guid.Parse("22222222-2222-3333-4444-666666666666"));
    private readonly Havana.SpatialPrefabBlueprint m_Prefab = new() { Name = "door" };
    private readonly RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition m_Source;

    public ReflectionsTest()
    {
        m_Prefab.InstanceId = new DataContainerId.Guid(m_Id);
        m_Source = new() { Name = "door", PartitionGuid = m_Id, PrimaryInstanceGuid = m_Id };
        m_Source.InstanceMap.Add(m_Prefab.InstanceId, m_Prefab);
    }

    private static int Hash(string p_Name) => (int)RimeLib.Frostbite.Utils.HashQuick(p_Name);

    private T Add<T>(T p_Object, bool p_Listed = true) where T : DataContainerBase
    {
        p_Object.InstanceId = new DataContainerId.Guid(PartitionConversion.Derived(m_Id, $"{m_Source.InstanceMap.Count}"));
        m_Source.InstanceMap.Add(p_Object.InstanceId, p_Object);
        if (p_Listed)
            m_Prefab.Objects.AddRef(new CtrRefBase(m_Id, p_Object.InstanceId));
        return p_Object;
    }

    private CtrRef<Havana.DataContainer> To(DataContainerBase p_Object) => new(m_Id, p_Object.InstanceId);

    private void Sets(DataContainerBase p_From, string p_Out, DataContainerBase p_To, string p_In) =>
        m_Prefab.PropertyConnections.Add(new Havana.PropertyConnection { Source = To(p_From), Target = To(p_To), SourceFieldId = Hash(p_Out), TargetFieldId = Hash(p_In) });

    private void Fires(DataContainerBase p_From, string p_Event, DataContainerBase p_To, string p_Does, Havana.EventConnectionTargetType p_Where = Havana.EventConnectionTargetType.EventConnectionTargetType_Server) =>
        m_Prefab.EventConnections.Add(new Havana.EventConnection { Source = To(p_From), Target = To(p_To), SourceEvent = new() { Id = Hash(p_Event) }, TargetEvent = new() { Id = Hash(p_Does) }, TargetType = p_Where });

    private Havana.ReflectedSequenceEntityData Sequence()
    {
        var s_Track = Add(new Havana.TransformPartPropertyTrackData { Id = Hash("Door") }, false);
        var s_Sequence = Add(new Havana.ReflectedSequenceEntityData { SequenceLength = 1000, Realm = Havana.Realm.Realm_ClientAndServer });
        s_Sequence.PropertyTracks.AddRef(new CtrRefBase(m_Id, s_Track.InstanceId));
        return s_Sequence;
    }

    private Venice.SpatialPrefabBlueprint Convert() =>
        (Venice.SpatialPrefabBlueprint)PartitionConversion.Between(EngineType.Frostbite2013_2, EngineType.Frostbite2_0).Convert(m_Source).PrimaryInstance;

    /// <summary>What the server does with the prefab: events at once, and what waits when the tick ends.</summary>
    private sealed class Server(Venice.SpatialPrefabBlueprint p_Prefab)
    {
        private readonly Dictionary<DataContainerId, bool> m_Values = [];
        private readonly List<Venice.DataContainer> m_Waiting = [];
        private readonly Dictionary<DataContainerId, float> m_At = [];

        public List<Venice.SequenceEntityData> Played { get; } = [];

        private Venice.DataContainer Find(DataContainerId p_Id) => p_Prefab.Partition!.Instances.OfType<Venice.DataContainer>().First(p_I => p_I.InstanceId.Equals(p_Id));

        public void Fire(DataContainerId p_From, string p_Event)
        {
            foreach (var s_Connection in p_Prefab.EventConnections.Where(p_C => p_C.Source.InstanceId.Equals(p_From) && p_C.SourceEvent.Id == Hash(p_Event)))
                Take(Find(s_Connection.Target.InstanceId), s_Connection.TargetEvent.Id);
        }

        private void Take(Venice.DataContainer p_Object, int p_Does)
        {
            var s_Value = m_Values.GetValueOrDefault(p_Object.InstanceId, p_Object is Venice.SyncedBoolEntityData { In: true } or Venice.BoolEntityData { DefaultValue: true });
            switch (p_Object)
            {
                case Venice.SyncedBoolEntityData or Venice.BoolEntityData:
                    var s_New = p_Does == Hash("Toggle") ? !s_Value : p_Does == Hash("SetTrue");
                    m_Values[p_Object.InstanceId] = s_New;
                    // A plain switch says nothing when it changes.
                    if (s_New != s_Value && p_Object is Venice.SyncedBoolEntityData)
                        Fire(p_Object.InstanceId, s_New ? "OnTrue" : "OnFalse");
                    break;
                case Venice.CompareBoolEntityData:
                    var s_By = Find(Last(p_Object.InstanceId, "Bool"));
                    Fire(p_Object.InstanceId, m_Values.GetValueOrDefault(s_By.InstanceId, s_By is Venice.SyncedBoolEntityData { In: true } or Venice.BoolEntityData { DefaultValue: true }) ? "OnTrue" : "OnFalse");
                    break;
                case Venice.DelayEntityData or Venice.SequenceEntityData:
                    m_Waiting.Add(p_Object);
                    break;
            }
        }

        public void Tick()
        {
            while (m_Waiting.Count > 0)
            {
                var s_Object = m_Waiting[0];
                m_Waiting.RemoveAt(0);
                if (s_Object is Venice.SequenceEntityData s_Sequence)
                {
                    Played.Add(s_Sequence);
                    m_At[s_Sequence.InstanceId] = s_Sequence.PlayInReverse ? c_Open : c_Closed;
                    Fire(s_Sequence.InstanceId, "OnStarted");
                    m_At[s_Sequence.InstanceId] = s_Sequence.PlayInReverse ? c_Closed : c_Open;
                }
                else
                    Fire(s_Object.InstanceId, "Out");
            }
        }

        /// <summary>Where the door is: of several connections to a field BF3 takes the last.</summary>
        public float Door(DataContainerId p_Object, string p_Field)
        {
            var s_Connection = p_Prefab.PropertyConnections.Last(p_C => p_C.Target.InstanceId.Equals(p_Object) && p_C.TargetFieldId == Hash(p_Field));
            return Find(s_Connection.Source.InstanceId) switch
            {
                Venice.SyncedTransformEntityData s_Synced => Door(s_Synced.InstanceId, "In"),
                Venice.TransformSelectorEntityData s_Selector => Door(s_Selector.InstanceId, m_Values.GetValueOrDefault(Last(s_Selector.InstanceId, "Selection")) ? "In2" : "In1"),
                var s_Sequence => m_At.GetValueOrDefault(s_Sequence.InstanceId, c_Closed),
            };
        }

        private DataContainerId Last(DataContainerId p_Object, string p_Field) =>
            p_Prefab.PropertyConnections.Last(p_C => p_C.Target.InstanceId.Equals(p_Object) && p_C.TargetFieldId == Hash(p_Field)).Source.InstanceId;
    }

    /// <summary>A door opens and closes again, also where the event that starts it comes before the switch's.</summary>
    [Theory]
    [InlineData(false, true)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(true, false)]
    public void OpensAndClosesADoor(bool p_StartsFirst, bool p_Synced)
    {
        var (s_Button, s_Switch, s_Sequence, s_Door) = (Add(new Havana.EventSplitterEntityData { Realm = Havana.Realm.Realm_Server }),
            Add<DataContainerBase>(p_Synced ? new Havana.SyncedBoolEntityData { In = true } : new Havana.BoolEntityData { DefaultValue = true, Realm = Havana.Realm.Realm_Server }), Sequence(), Add(new Havana.ReferenceObjectData()));
        if (p_StartsFirst)
            Fires(s_Button, "OnImpulse", s_Sequence, "Start");
        Fires(s_Button, "OnImpulse", s_Switch, "Toggle");
        if (!p_StartsFirst)
            Fires(s_Button, "OnImpulse", s_Sequence, "Start");
        Fires(s_Sequence, "OnFinished", s_Button, "Done", Havana.EventConnectionTargetType.EventConnectionTargetType_Client);
        Sets(s_Switch, p_Synced ? "Out" : "Value", s_Sequence, "IsPlayInReverse");
        Sets(s_Sequence, "Door", s_Door, "BlueprintTransform");

        var s_Prefab = Convert();
        var s_Server = new Server(s_Prefab);
        foreach (var (s_Reverse, s_At) in new[] { (false, c_Open), (true, c_Closed), (false, c_Open) })
        {
            s_Server.Fire(s_Button.InstanceId, "OnImpulse");
            s_Server.Tick();
            Assert.Equal(s_Reverse, s_Server.Played[^1].PlayInReverse);
            Assert.Equal(s_At, s_Server.Door(s_Door.InstanceId, "BlueprintTransform"));
        }

        Assert.Equal(3, s_Server.Played.Count);
        Assert.All(s_Server.Played, p_S => Assert.Equal((Venice.Realm.Realm_Server, 1000, 1), (p_S.Realm, p_S.SequenceLength, p_S.PropertyTracks.Count)));
        // All that works out where the door is does so on the server.
        Assert.All(s_Prefab.Partition!.Instances.OfType<Venice.GameObjectData>().Select(p_O => p_O.GetType().GetProperty("Realm")?.GetValue(p_O)).OfType<Venice.Realm>(), p_R => Assert.Equal(Venice.Realm.Realm_Server, p_R));
        // The clients have no such sequence any more, so the server tells them.
        Assert.All(s_Prefab.EventConnections.Where(p_C => p_C.TargetEvent.Id == Hash("Done")), p_C => Assert.Equal(Venice.EventConnectionTargetType.EventConnectionTargetType_NetworkedClient, p_C.TargetType));
        Assert.True(Assert.Single(s_Prefab.Partition!.Instances.OfType<Venice.SyncedTransformEntityData>()).Interpolate);
        Assert.All(s_Prefab.PropertyConnections, p_C => Assert.False(p_C.Source.IsNull() || p_C.Target.IsNull()));
        Assert.All(s_Prefab.EventConnections, p_C => Assert.False(p_C.Source.IsNull() || p_C.Target.IsNull()));
    }

    /// <summary>A door two sequences move is where the one that played last leaves it.</summary>
    [Fact]
    public void MovesADoorBySeveralSequences()
    {
        var (s_Button, s_Kick, s_Switch, s_Sequence, s_Kicked, s_Door) = (Add(new Havana.EventSplitterEntityData { Realm = Havana.Realm.Realm_Server }), Add(new Havana.EventSplitterEntityData { Realm = Havana.Realm.Realm_Server }), Add(new Havana.SyncedBoolEntityData { In = true }), Sequence(), Sequence(), Add(new Havana.ReferenceObjectData()));
        Fires(s_Button, "OnImpulse", s_Switch, "Toggle");
        Fires(s_Button, "OnImpulse", s_Sequence, "Start");
        Fires(s_Kick, "OnImpulse", s_Kicked, "Start");
        Sets(s_Switch, "Out", s_Sequence, "IsPlayInReverse");
        Sets(s_Sequence, "Door", s_Door, "BlueprintTransform");
        Sets(s_Kicked, "Door", s_Door, "BlueprintTransform");

        var s_Server = new Server(Convert());
        foreach (var (s_By, s_At) in new[] { (s_Button, c_Open), (s_Button, c_Closed), (s_Kick, c_Open), (s_Button, c_Open), (s_Button, c_Closed) })
        {
            s_Server.Fire(s_By.InstanceId, "OnImpulse");
            s_Server.Tick();
            Assert.Equal(s_At, s_Server.Door(s_Door.InstanceId, "BlueprintTransform"));
        }
    }

    /// <summary>Each switch of several becomes one, and the clients are told of a server's switch.</summary>
    [Fact]
    public void GivesEachSwitchAnObject()
    {
        var (s_Button, s_Several, s_Own, s_Cast, s_Used) = (Add(new Havana.EventSplitterEntityData { Realm = Havana.Realm.Realm_Server }), Add(new Havana.SyncedMultiBoolEntityData { NumInputs = 2, DefaultInValue1 = true }), Add(new Havana.BoolEntityData { DefaultValue = true }),
            Add(new Havana.PropertyRealmCastData { propType = Havana.PropertyType.PropertyType_Bool, InputRealm = Havana.Realm.Realm_Server, OutputRealm = Havana.Realm.Realm_ClientAndServer }), Add(new Havana.GameInteractionEntityData()));
        Fires(s_Button, "OnImpulse", s_Several, "SetFalse1");
        Fires(s_Several, "OnTrue0", s_Button, "Impulse");
        Sets(s_Several, "Out1", s_Used, "Highlighted");
        Sets(s_Own, "Value", s_Cast, "InBool");
        Sets(s_Cast, "OutBool", s_Used, "Enabled");

        var s_Prefab = Convert();
        var s_Switches = s_Prefab.Partition!.Instances.OfType<Venice.SyncedBoolEntityData>().ToDictionary(p_S => p_S.InstanceId);
        Assert.Equal(new[] { false, true, true }, s_Switches.Values.Select(p_S => p_S.In).Order());
        var (s_Second, s_First) = (Assert.Single(s_Prefab.EventConnections, p_C => p_C.TargetEvent.Id == Hash("SetFalse")), Assert.Single(s_Prefab.EventConnections, p_C => p_C.SourceEvent.Id == Hash("OnTrue")));
        Assert.True(s_Switches[s_Second.Target.InstanceId].In);
        Assert.False(s_Switches[s_First.Source.InstanceId].In);
        Assert.Equal(s_Second.Target.InstanceId, Assert.Single(s_Prefab.PropertyConnections, p_C => p_C.TargetFieldId == Hash("Highlighted")).Source.InstanceId);
        var s_Told = Assert.Single(s_Prefab.PropertyConnections, p_C => p_C.TargetFieldId == Hash("Enabled"));
        Assert.Equal(Hash("Out"), s_Told.SourceFieldId);
        Assert.Equal((s_Own.InstanceId, Hash("In")), Assert.Single(s_Prefab.PropertyConnections, p_C => p_C.Target.InstanceId.Equals(s_Told.Source.InstanceId)) is var s_Follows ? (s_Follows.Source.InstanceId, s_Follows.TargetFieldId) : default);
    }
}
