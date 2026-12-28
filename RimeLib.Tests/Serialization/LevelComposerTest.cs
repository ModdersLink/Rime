using System.Collections.Generic;
using fb;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2_0;
using Xunit;

namespace RimeLib.Tests.Serialization;

/// <summary>The small rules <see cref="LevelComposer"/> sets up a mode of flags by.</summary>
public class LevelComposerTest
{
    [Theory]
    [InlineData("CString \"ID_CAP_MESS_HALL\"", "CString \"MESS HALL\"")]
    [InlineData("CString \"ID_CAP_XP4_YARD_MESS_HALL\"", "CString \"MESS HALL\"")]
    [InlineData("CString \"ID_H_YARD_A\"", "CString \"DEPOT\"")]
    [InlineData("CString \"Mess Hall\"", "CString \"Mess Hall\"")]
    [InlineData("Float32 15", "Float32 15")]
    public void SpellsOutATextTheGameDoesNotHave(string p_Value, string p_Expected) => Assert.Equal(p_Expected, LevelComposer.Spelled(p_Value, p_Id => p_Id == "ID_H_YARD_A" ? "DEPOT" : null));

    /// <summary>The world around a mode names a flag for all its modes, which the mode's interface has no name for.</summary>
    [Fact]
    public void GivesAModeWhatItsWorldDoes()
    {
        static DatabasePartitionBase World(params DataContainer[] p_Instances)
        {
            foreach (var s_Instance in p_Instances)
                s_Instance.InstanceId = new DataContainerId.Guid(new GUID(System.Guid.NewGuid()));
            return new EbxTypeLibrary().CreatePartition("levels/yard/world", new GUID(System.Guid.NewGuid()), ((DataContainerId.Guid)p_Instances[0].InstanceId).Id, p_Instances);
        }
        static CtrRef<T> To<T>(DatabasePartitionBase p_Partition, DataContainer p_Instance) where T : DataContainer => new(p_Partition.PartitionGuid, p_Instance.InstanceId);

        var (s_Mode, s_Takes) = (new SubWorldData(), new InterfaceDescriptorData());
        s_Takes.Fields.AddRange([new DataField { Id = 1, Value = "" }, new DataField { Id = 2, Value = "Int32 5" }]);
        var s_ModeWorld = World(s_Mode, s_Takes);
        s_Mode.Descriptor = To<InterfaceDescriptorData>(s_ModeWorld, s_Takes);

        var (s_Around, s_Gives, s_Reference) = (new SubWorldData(), new InterfaceDescriptorData(), new SubWorldReferenceObjectData { BundleName = "Levels/Yard/Conquest" });
        s_Gives.Fields.Add(new DataField { Id = 7, Value = "CString \"ID_CAP_DISH\"" });
        var s_World = World(s_Around, s_Gives, s_Reference);
        s_Around.Descriptor = To<InterfaceDescriptorData>(s_World, s_Gives);
        s_Around.PropertyConnections.Add(new PropertyConnection { Source = To<DataContainer>(s_World, s_Gives), Target = To<DataContainer>(s_World, s_Reference), SourceFieldId = 7, TargetFieldId = 1 });

        LevelComposer.GiveValues(s_World, "levels/yard/conquest", s_ModeWorld);
        Assert.Equal(["CString \"ID_CAP_DISH\"", "Int32 5"], s_Takes.Fields.ConvertAll(p_F => p_F.Value));
    }

    /// <summary>An L: the corner cut out of it is outside, at any height.</summary>
    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(1, 9, true)]
    [InlineData(9, 9, false)]
    [InlineData(-1, 1, false)]
    public void KnowsWhatAShapeHolds(float p_X, float p_Z, bool p_Inside)
    {
        var s_Shape = new VolumeVectorShapeData();
        foreach (var (s_X, s_Z) in new[] { (0, 0), (10, 0), (10, 5), (5, 5), (5, 10), (0, 10) })
            s_Shape.Points.Add(new Vec3 { x = s_X, z = s_Z });
        Assert.Equal(p_Inside, LevelComposer.Holds(s_Shape, new Vec3 { x = p_X, y = 50, z = p_Z }));
    }

    private static LevelComposer.Vehicle Vehicle(string p_Name, string p_Kind, params (TeamId Team, int Times)[] p_Teams)
    {
        var s_Vehicle = new LevelComposer.Vehicle($"vehicles/{p_Name}/{p_Name}", p_Name, p_Kind);
        foreach (var (s_Team, s_Times) in p_Teams)
            s_Vehicle.Teams[s_Team] = s_Times;
        return s_Vehicle;
    }

    /// <summary>The same vehicle if the team has it, else the one of its kind the team has the most, else a neutral one or none.</summary>
    [Theory]
    [InlineData("tank_a", "Tank", TeamId.Team1, "tank_a")]
    [InlineData("tank_new", "Tank", TeamId.Team1, "tank_b")]
    [InlineData("tank_a", "Tank", TeamId.Team2, "tank_c")]
    // The source counts the launcher among the tanks, which this game does not.
    [InlineData("launcher", "Tank", TeamId.Team2, "launcher")]
    [InlineData("boat_new", "Boat", TeamId.Team1, "boat")]
    [InlineData("plane_new", "Plane", TeamId.Team1, null)]
    public void ChoosesTheVehicleForATeam(string p_Name, string p_Kind, TeamId p_Team, string? p_Expected)
    {
        List<LevelComposer.Vehicle> s_Ours =
        [
            Vehicle("tank_a", "Tank", (TeamId.Team1, 1)), Vehicle("tank_b", "Tank", (TeamId.Team1, 5)), Vehicle("tank_c", "Tank", (TeamId.Team2, 2)),
            Vehicle("launcher", "Launcher", (TeamId.Team1, 1), (TeamId.Team2, 1)), Vehicle("boat", "Boat", (TeamId.TeamNeutral, 1)),
        ];
        Assert.Equal(p_Expected, LevelComposer.Choose(s_Ours, [(p_Name, p_Kind)], p_Team)?.Name);
    }

    private static DatabasePartitionBase Partition(string p_Name)
    {
        var s_Id = new GUID(System.Guid.NewGuid());
        return new EbxTypeLibrary().CreatePartition(p_Name, new GUID(System.Guid.NewGuid()), s_Id, [new SubWorldData { InstanceId = new DataContainerId.Guid(s_Id) }]);
    }

    /// <summary>What the first world has is not looked for in others, and a world with two is taken before two with one each.</summary>
    [Fact]
    public void TakesTheFewestWorldsForTheVehicles()
    {
        ModeWorld World(string p_Name) => new($"levels/{p_Name}/{p_Name}", Partition(p_Name), true);
        var (s_First, s_One, s_Two) = (World("first"), World("a_one"), World("b_two"));
        LevelComposer.Vehicle In(string p_Name, params ModeWorld[] p_Worlds)
        {
            var s_Vehicle = Vehicle(p_Name, "Tank");
            s_Vehicle.Worlds.UnionWith(p_Worlds);
            return s_Vehicle;
        }

        Assert.Equal([s_Two], LevelComposer.Cover([In("x", s_First, s_One), In("y", s_One, s_Two), In("z", s_Two)], s_First));
    }
}
