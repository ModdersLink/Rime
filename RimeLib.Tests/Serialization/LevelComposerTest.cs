using System.Collections.Generic;
using Rime.Serialization.Types;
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
    [InlineData("CString \"Mess Hall\"", "CString \"Mess Hall\"")]
    [InlineData("Float32 15", "Float32 15")]
    public void SpellsOutATextTheGameDoesNotHave(string p_Value, string p_Expected) => Assert.Equal(p_Expected, LevelComposer.Spelled(p_Value));

    /// <summary>An L: the corner cut out of it is outside, at any height.</summary>
    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(1, 9, true)]
    [InlineData(9, 9, false)]
    [InlineData(-1, 1, false)]
    public void KnowsWhatAShapeHolds(float p_X, float p_Z, bool p_Inside)
    {
        var s_Shape = new Rime.Serialization.Venice.VolumeVectorShapeData();
        foreach (var (s_X, s_Z) in new[] { (0, 0), (10, 0), (10, 5), (5, 5), (5, 10), (0, 10) })
            s_Shape.Points.Add(new Rime.Serialization.Venice.Vec3 { x = s_X, z = s_Z });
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

    /// <summary>A setup of the source game says where the target's own goes, whose class does not take the source's values.</summary>
    [Fact]
    public void PlacesASetupWhereAnotherGameHasIt()
    {
        var s_Theirs = new Rime.Serialization.Warsaw.ReferenceObjectData();
        s_Theirs.BlueprintTransform.right.x = -1;
        s_Theirs.BlueprintTransform.trans = new Rime.Serialization.Warsaw.Vec3 { x = 1, y = 2, z = 3 };
        IReferenceObjectData s_Ours = new Rime.Serialization.Venice.ReferenceObjectData();
        s_Ours.BlueprintTransform = LevelComposer.Placement(s_Theirs);
        s_Ours.BlueprintTransform.trans.y += 5;

        Assert.Equal((-1, 1, 7, 3), (s_Ours.BlueprintTransform.right.x, s_Ours.BlueprintTransform.trans.x, s_Ours.BlueprintTransform.trans.y, s_Ours.BlueprintTransform.trans.z));
        Assert.Equal(2, s_Theirs.BlueprintTransform.trans.y);
    }

    private static DatabasePartitionBase Partition(string p_Name)
    {
        var s_Id = new GUID(System.Guid.NewGuid());
        return new EbxTypeLibrary().CreatePartition(p_Name, new GUID(System.Guid.NewGuid()), s_Id, [new Rime.Serialization.Venice.SubWorldData { InstanceId = new DataContainerId.Guid(s_Id) }]);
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
