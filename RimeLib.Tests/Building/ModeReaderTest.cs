using System.Linq;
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
