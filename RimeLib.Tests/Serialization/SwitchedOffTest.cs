using System;
using System.Collections.Generic;
using System.Linq;
using fb.Core;
using fb.Entity;
using fb.GameShared;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2013_2;
using Xunit;
using FbUtils = RimeLib.Frostbite.Utils;
using Partition = RimeLib.Serialization.Frostbite2013_2.Ebx.DatabasePartition;

namespace RimeLib.Tests.Serialization;

public class SwitchedOffTest
{
    private readonly Dictionary<GUID, DatabasePartitionBase> m_Partitions = new();
    private readonly DatabasePartitionBase m_Level;

    public SwitchedOffTest()
    {
        m_Level = Add("levels/a/a", new LevelData());
        Add("objects/tower", new ObjectBlueprint(), new StaticModelEntityData());
    }

    private Partition Add(string p_Name, Blueprint p_Blueprint, params DataContainer[] p_Others)
    {
        var s_Partition = new Partition { Name = p_Name, PartitionGuid = new GUID(Guid.NewGuid()), PrimaryInstanceGuid = new GUID(Guid.NewGuid()) };
        p_Blueprint.InstanceId = new DataContainerId.Guid(s_Partition.PrimaryInstanceGuid);
        s_Partition.AddInstance(p_Blueprint);
        foreach (var s_Other in p_Others)
            Place(s_Partition, s_Other);
        return (Partition)(m_Partitions[s_Partition.PartitionGuid] = s_Partition);
    }

    private static T Place<T>(DatabasePartitionBase p_Partition, T p_Instance) where T : DataContainer
    {
        p_Instance.InstanceId = new DataContainerId.Index(p_Partition.Instances.Count());
        p_Partition.AddInstance(p_Instance);
        return p_Instance;
    }

    private ReferenceObjectData Refer(DatabasePartitionBase p_In, string p_To, ReferenceObjectData? p_Reference = null)
    {
        var s_To = Named(p_To)!;
        var s_Reference = Place(p_In, p_Reference ?? new ReferenceObjectData());
        s_Reference.Blueprint = new CtrRef<Blueprint>(s_To.PartitionGuid, s_To.PrimaryInstance.InstanceId);
        return s_Reference;
    }

    private DatabasePartitionBase? Named(string p_Name) => m_Partitions.Values.FirstOrDefault(p_P => p_P.Name == p_Name);

    private static void Connect(DatabasePartitionBase p_Partition, DataContainer p_From, object p_Field, DataContainer p_To, object p_ToField)
    {
        int Id(object p_Value) => p_Value is string s_Name ? (int)FbUtils.HashQuick(s_Name) : (int)p_Value;
        ((Blueprint)p_Partition.PrimaryInstance).PropertyConnections.Add(new PropertyConnection
        {
            Source = new(p_Partition.PartitionGuid, p_From.InstanceId), SourceFieldId = Id(p_Field), Target = new(p_Partition.PartitionGuid, p_To.InstanceId), TargetFieldId = Id(p_ToField),
        });
    }

    private SwitchedObjects Switched() => new SwitchedOff().Of(m_Level, p_G => m_Partitions.GetValueOrDefault(p_G), Named);

    private List<DataContainerId> Off() => Switched().Off.Select(p_O => p_O.Reference).ToList();

    [Fact]
    public void FollowsASwitchAndWhatTurnsItAround()
    {
        var s_Switch = Place(m_Level, new SyncedBoolEntityData());
        var s_Not = Place(m_Level, new NotEntityData());
        var (s_Ruin, s_Tower, s_Always) = (Refer(m_Level, "objects/tower"), Refer(m_Level, "objects/tower"), Refer(m_Level, "objects/tower"));
        Connect(m_Level, s_Switch, "Out", s_Ruin, "Enabled");
        Connect(m_Level, s_Switch, "Out", s_Not, "In");
        Connect(m_Level, s_Not, "Out", s_Tower, "Enabled");

        Connect(m_Level, Place(m_Level, new SyncedBoolEntityData { In = true }), "Out", s_Always, "Enabled");

        Assert.Equal([s_Ruin.InstanceId], Off());
        Assert.Equal([s_Tower.InstanceId], Switched().Replaced.Select(p_O => p_O.Reference));
    }

    [Fact]
    public void TakesTheFirstFrameOfASequenceThatWaits()
    {
        BoolPropertyTrackData Track(int p_Id, bool p_First) => Place(m_Level, new BoolPropertyTrackData { Id = p_Id, Times = [0, 30000], Values = [p_First, !p_First] });

        var s_Fall = Place(m_Level, new SyncedSequenceEntityData { AutoPlayFirstFrame = true });
        var s_Blinks = Place(m_Level, new SequenceEntityData { AutoPlayFirstFrame = true, AutoStart = true });
        var (s_RuinTrack, s_TowerTrack) = (Track(1, false), Track(2, true));
        s_Fall.PropertyTracks.AddRef(new CtrRefBase(m_Level.PartitionGuid, s_RuinTrack.InstanceId));
        s_Fall.PropertyTracks.AddRef(new CtrRefBase(m_Level.PartitionGuid, s_TowerTrack.InstanceId));
        s_Blinks.PropertyTracks.AddRef(new CtrRefBase(m_Level.PartitionGuid, s_RuinTrack.InstanceId));
        var (s_Ruin, s_Tower, s_Sign) = (Refer(m_Level, "objects/tower"), Refer(m_Level, "objects/tower"), Refer(m_Level, "objects/tower"));
        Connect(m_Level, s_Fall, 1, s_Ruin, "Enabled");
        Connect(m_Level, s_Fall, 2, s_Tower, "Enabled");
        Connect(m_Level, s_Blinks, 1, s_Sign, "Enabled");

        Assert.Equal([s_Ruin.InstanceId], Off());
    }

    [Fact]
    public void GoesThroughTheInterfaceOfAWorld()
    {
        var s_Interface = new InterfaceDescriptorData();
        var s_World = Add("levels/a/ruins", new SubWorldData(), s_Interface);
        var s_Ruin = Refer(s_World, "objects/tower");
        Connect(s_World, s_Interface, 7, s_Ruin, "Enabled");
        var s_Loads = Place(m_Level, new SubWorldReferenceObjectData { BundleName = "Levels/A/Ruins" });
        Connect(m_Level, Place(m_Level, new SyncedBoolEntityData()), "Out", s_Loads, 7);

        Assert.Equal([s_Ruin.InstanceId], Off());
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void TakesTheInputThatAHubPassesOn(int p_Selected, bool p_IsOff)
    {
        var s_Hub = Place(m_Level, new BoolHubEntityData());
        var s_Synced = Place(m_Level, new SyncedIntEntityData());
        Connect(m_Level, Place(m_Level, new IntEntityData { DefaultValue = p_Selected }), "Value", s_Synced, "In");
        Connect(m_Level, s_Synced, "Out", s_Hub, "InputSelect");
        Connect(m_Level, Place(m_Level, new SyncedBoolEntityData()), "Out", s_Hub, "In0");
        Connect(m_Level, Place(m_Level, new SyncedBoolEntityData { In = true }), "Out", s_Hub, "In1");
        Connect(m_Level, s_Hub, "Out", Refer(m_Level, "objects/tower"), "Enabled");

        Assert.Equal(p_IsOff ? 1 : 0, Off().Count);
    }

    [Fact]
    public void LooksAtAllInputsOfAHubThatNothingTellsWhichToTake()
    {
        var (s_Same, s_Differs) = (Place(m_Level, new BoolHubEntityData()), Place(m_Level, new BoolHubEntityData()));
        var s_Unknown = Place(m_Level, new CompareBoolEntityData());
        var (s_Off, s_On) = (Place(m_Level, new SyncedBoolEntityData()), Place(m_Level, new SyncedBoolEntityData { In = true }));
        foreach (var (s_Hub, s_Second) in new[] { (s_Same, s_Off), (s_Differs, s_On) })
        {
            Connect(m_Level, s_Unknown, "Out", s_Hub, "InputSelect");
            Connect(m_Level, s_Off, "Out", s_Hub, "In0");
            Connect(m_Level, s_Second, "Out", s_Hub, "In1");
        }

        var (s_Ruin, s_Tower) = (Refer(m_Level, "objects/tower"), Refer(m_Level, "objects/tower"));
        Connect(m_Level, s_Same, "Out", s_Ruin, "Enabled");
        Connect(m_Level, s_Differs, "Out", s_Tower, "Enabled");

        Assert.Equal([s_Ruin.InstanceId], Off());
    }

    [Fact]
    public void GoesIntoThePrefabThatGivesTheValue()
    {
        var s_Interface = new InterfaceDescriptorData();
        var s_Prefab = Add("prefabs/collapse", new PrefabBlueprint(), s_Interface);
        Connect(s_Prefab, Place(s_Prefab, new SyncedBoolEntityData()), "Out", s_Interface, 7);
        // What comes in under a number goes out under another.
        var s_Not = Place(s_Prefab, new NotEntityData());
        Connect(s_Prefab, s_Interface, 8, s_Not, "In");
        Connect(s_Prefab, s_Not, "Out", s_Interface, 9);

        var s_Collapse = Refer(m_Level, "prefabs/collapse");
        Connect(m_Level, Place(m_Level, new SyncedBoolEntityData()), "Out", s_Collapse, 8);
        var (s_Ruin, s_Tower) = (Refer(m_Level, "objects/tower"), Refer(m_Level, "objects/tower"));
        Connect(m_Level, s_Collapse, 7, s_Ruin, "Enabled");
        Connect(m_Level, s_Collapse, 9, s_Tower, "Enabled");

        Assert.Equal([s_Ruin.InstanceId], Off());
    }

    [Fact]
    public void KeepsWhatIsOnInOneOfThePlacesOfAPrefab()
    {
        var s_Interface = new InterfaceDescriptorData();
        var s_Prefab = Add("prefabs/door", new PrefabBlueprint(), s_Interface);
        Connect(s_Prefab, s_Interface, 7, Refer(s_Prefab, "objects/tower"), "Enabled");
        Connect(m_Level, Place(m_Level, new SyncedBoolEntityData()), "Out", Refer(m_Level, "prefabs/door"), 7);
        Connect(m_Level, Place(m_Level, new SyncedBoolEntityData { In = true }), "Out", Refer(m_Level, "prefabs/door"), 7);

        Assert.Empty(Off());
    }

    [Fact]
    public void LeavesWhatHasNoModelAlone()
    {
        Add("effects/fire", new ObjectBlueprint());
        Connect(m_Level, Place(m_Level, new SyncedBoolEntityData()), "Out", Refer(m_Level, "effects/fire"), "Enabled");

        Assert.Empty(Off());
    }
}
