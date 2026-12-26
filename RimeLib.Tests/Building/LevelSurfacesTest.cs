using System.Linq;
using System.Numerics;
using RimeLib.Toolkit.Authoring;
using Xunit;

namespace RimeLib.Tests.Building;

public class LevelSurfacesTest
{
    private const float c_Ground = 10, c_Deck = 12, c_Net = 13, c_Roof = 20, c_Flag = 14, c_Plank = 11;

    /// <summary>
    /// A bridge of 4 by 4 m, a net above it and a roof above the flag. Next to it is one of two planks with a gap of 0.2 m
    /// between them.
    /// </summary>
    private static LevelSurfaces Create()
    {
        ImportedModel Plate(string p_Name, bool p_IsCut)
        {
            Vector3[] s_Corners = [new(-1, 0, -1), new(1, 0, -1), new(1, 0, 1), new(-1, 0, 1)];
            return new ImportedModel(p_Name, [new ImportedMaterial(p_Name, null, null, Vector3.One, p_IsCut, true)],
                [[new ImportedSubset(0, s_Corners, s_Corners, s_Corners.Select(_ => Vector2.Zero).ToArray(), [0, 1, 2, 0, 2, 3])]], [], []);
        }

        ImportedPlacement At(int p_Model, float p_Height) => new($"{p_Model} {p_Height}", p_Model, Matrix4x4.CreateScale(2) * Matrix4x4.CreateTranslation(100, p_Height, 50));
        ImportedPlacement Plank(float p_X) => new($"plank {p_X}", 0, Matrix4x4.CreateScale(0.5f) * Matrix4x4.CreateTranslation(p_X, c_Plank, 50));
        return new LevelSurfaces([Plate("plate", false), Plate("net", true)], [At(0, c_Roof), At(1, c_Net), At(0, c_Deck), Plank(109.4f), Plank(110.6f)], (_, _) => c_Ground);
    }

    [Theory]
    [InlineData(101.5, c_Flag, c_Deck)]
    [InlineData(101.5, c_Deck - 0.01, c_Deck)]
    [InlineData(103, c_Flag, c_Ground)]
    public void AFlagStandsOnTheBridgeAndNotInTheAirOrTheWater(double p_X, double p_Point, double p_Height) => Assert.Equal(p_Height, Create().Below(p_X, p_Point, 50), 1e-3);

    [Fact]
    public void AStationStandsOnAGrateAndOverAGapBetweenPlanks()
    {
        Assert.Equal(c_Ground, Create().Below(110, c_Plank, 50), 1e-3);
        Assert.Equal(c_Net, Create().Floor(100, c_Net, 50, LevelSurfaces.Station), 1e-3);
        Assert.Equal(c_Plank, Create().Floor(110, c_Plank, 50, LevelSurfaces.Station), 1e-3);
    }

    [Fact]
    public void ASpawnInTheAirIsPutOnTheGroundAwayFromSteepPlaces()
    {
        const double c_Sky = 90;
        // On the roof, whose edge is steep. Far from it, over the ground. On the bridge, and just above the ground.
        double[] s_AtEdge = [101.5, 50, 0, c_Sky], s_Free = [50, 50, 90, c_Sky], s_OnBridge = [100, 50, 0, c_Deck], s_Low = [50, 50, 0, c_Ground + 1];
        var s_Setup = new LevelModeSetup { Area = [[0, 0], [200, 0], [200, 200], [0, 200]], Stages = [new LevelModeStage { Attackers = [s_AtEdge, s_Free], Defenders = [s_OnBridge, s_Low] }] };

        Assert.Equal(["Put 2 of 2 spawns of the attackers at base 1 down, from up to 80 m in the air."], s_Setup.PutSpawnsDown(Create()));

        Assert.Equal([50, 50, 90, c_Ground], s_Free);
        Assert.Equal([100, 50, 0, c_Deck], s_OnBridge);
        Assert.Equal(c_Ground + 1, s_Low[3]);
        var s_FromEdge = double.Hypot(s_AtEdge[0] - 101.5, s_AtEdge[1] - 50);
        Assert.InRange(s_FromEdge, 1, 4.1);
        Assert.Contains(s_AtEdge[3], new double[] { c_Ground, c_Roof });
    }

    [Fact]
    public void ANetHidesNothingAndAFloorDoes()
    {
        Vector3 At(float p_Height) => new(101.5f, p_Height, 50);
        Assert.Null(Create().Between(At(c_Deck + 0.1f), At(c_Roof - 0.1f)));
        Assert.Equal("plate", Create().Between(At(c_Deck + 0.1f), At(c_Roof + 0.1f))?.Name);
    }
}
