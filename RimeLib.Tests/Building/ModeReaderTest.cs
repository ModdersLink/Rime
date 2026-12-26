using System.Collections.Generic;
using System.Linq;
using RimeLib.Serialization.Frostbite1_5;
using RimeLib.Tests.Frostbite1_5;
using RimeLib.Toolkit;
using RimeLib.Toolkit.Authoring;
using RimeLib.Toolkit.Frostbite1_5;
using Xunit;

namespace RimeLib.Tests.Building;

public class ModeReaderTest
{
    private static readonly double[][] s_Square = [[0, 0], [10, 0], [10, 10], [0, 10]];

    [Fact]
    public void KeepsAnAreaOfOnePartAsItIs()
    {
        double[][] s_Bent = [[0, 0], [10, 0], [2, 2], [0, 10]];

        Assert.Same(s_Bent, ModeReader.Around([s_Bent]));
        Assert.Throws<BuildException>(() => ModeReader.Around([]));
    }

    [Fact]
    public void GoesAroundAllPartsOfAnArea()
    {
        double[][] s_Other = [[20, 0], [30, 0], [30, 10], [20, 5]];

        var s_Around = ModeReader.Around([s_Square, s_Other]);

        Assert.Equal([(0, 0), (30, 0), (30, 10), (0, 10)], s_Around.Select(p_C => (p_C[0], p_C[1])));
    }

    [Fact]
    public void TurnsTheAreasOfTheStagesWithTheMap()
    {
        var s_Setup = new LevelModeSetup { Area = [[1, 2]], Stages = [new LevelModeStage { AttackerAreas = [[[1, 2]]], DefenderAreas = [[[3, 4]]] }] };

        s_Setup.Turn();

        Assert.Equal([2, -1], s_Setup.Stages[0].AttackerAreas[0][0]);
        Assert.Equal([4, -3], s_Setup.Stages[0].DefenderAreas[0][0]);
    }

    [Fact]
    public void TakesAwaySpawnsOutsideTheAreaOfTheirTeam()
    {
        double[][] s_Base = [[10, 0], [20, 0], [20, 10], [10, 10]];
        double[] s_Middle = [5, 5, 0], s_AtBase = [15, 5, 0], s_Outside = [30, 5, 0];
        var s_Setup = new LevelModeSetup
        {
            Area = [[0, 0], [20, 0], [20, 10], [0, 10]],
            Bases =
            [
                new LevelModeBase { Spawns = [s_Middle, s_Outside], Areas = [s_Square] },
                new LevelModeBase { Spawns = [s_Middle, s_AtBase], Areas = [s_Square, s_Base] },
            ],
            Flags = [new LevelModeBase { Spawns = [s_Middle, s_AtBase] }, new LevelModeBase { Spawns = [s_AtBase] }],
        };

        var s_Notes = s_Setup.TakeAwaySpawnsOutside().ToList();

        Assert.Equal([s_Middle], s_Setup.Bases[0].Spawns);
        Assert.Equal([s_Middle, s_AtBase], s_Setup.Bases[1].Spawns);
        // The first team may not go to the base of the other.
        Assert.Equal([s_Middle], s_Setup.Flags[0].Spawns);
        // A flag without spawns would be of no use.
        Assert.Equal([s_AtBase], s_Setup.Flags[1].Spawns);
        Assert.Equal(3, s_Notes.Count);
        Assert.StartsWith("Warning", s_Notes[2]);
    }

    [Theory]
    [InlineData("mines", "OnEnter", "DamageArea", true)]
    // The attackers have to wait for the next crates: a filter of teams hurts them, and the trigger only ends that.
    [InlineData("filter", "OnImpulse", "DamageArea", false)]
    [InlineData("mines", "OnDisabled", "Disable", false)]
    public void OnlyATriggerThatHurtsAllMakesADeathArea(string p_From, string p_Name, string p_Does, bool p_Hurts) =>
        Assert.Equal(p_Hurts, ModeReader.HurtsAll(new ModeReader.Event(p_From, p_Name, "area", p_Does), new HashSet<string> { "mines" }));

    [Fact]
    public void ABoxIsAsLongAsItsExtents()
    {
        var s_File = new DbxTest.Writer();
        s_File.Open("partition", ("guid", "P"), ("primaryInstance", "A"));
        s_File.Open("instance", ("guid", "A"), ("type", "Entity.AabbGeometryEntityData"));
        // 4, 2 and 8 metres.
        s_File.Numbers("field", [0x40, 0x80, 0, 0, 0x40, 0, 0, 0, 0x41, 0, 0, 0], 4, ("name", "Extents"));
        s_File.Close();
        s_File.Close();

        var s_Area = ModeReader.Box(new DbxPartition("levels/a", s_File.ToArray()).Primary, 10, 100)!;

        Assert.Equal([(-2, -4), (2, -4), (2, 4), (-2, 4)], s_Area.Corners.Select(p_C => (p_C[0], p_C[1])));
        Assert.Equal((-1, 1, 10, 100), (s_Area.Bottom, s_Area.Top, s_Area.Seconds, s_Area.Damage));
        Assert.True(s_Area.Has(1.9, 0.9, 3.9));
        Assert.False(s_Area.Has(1.9, 1.1, 3.9));
        Assert.False(s_Area.Has(2.1, 0, 0));
    }

    [Fact]
    public void ChecksEachStageAgainstItsOwnAreas()
    {
        double[] s_In = [5, 5, 0], s_Out = [15, 5, 0];
        var s_Setup = new LevelModeSetup
        {
            Area = [[0, 0], [20, 0], [20, 10], [0, 10]],
            Stages = [new LevelModeStage { Attackers = [s_In, s_Out], Defenders = [s_In, s_Out], AttackerAreas = [s_Square] }],
        };

        Assert.Single(s_Setup.TakeAwaySpawnsOutside());
        Assert.Equal([s_In], s_Setup.Stages[0].Attackers);
        Assert.Equal([s_In, s_Out], s_Setup.Stages[0].Defenders);
    }
}
