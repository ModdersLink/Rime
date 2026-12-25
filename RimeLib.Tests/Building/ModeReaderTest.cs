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
}
