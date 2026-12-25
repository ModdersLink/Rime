using System.Linq;
using System.Numerics;
using RimeLib.Toolkit.Authoring;
using Xunit;

namespace RimeLib.Tests.Building;

public class LevelSurfacesTest
{
    private const float c_Ground = 10, c_Deck = 12, c_Net = 13, c_Roof = 20, c_Flag = 14;

    /// <summary>A bridge of 4 by 4 m, a net above it and a roof above the flag.</summary>
    private static LevelSurfaces Create()
    {
        ImportedModel Plate(string p_Name, bool p_IsNet)
        {
            Vector3[] s_Corners = [new(-1, 0, -1), new(1, 0, -1), new(1, 0, 1), new(-1, 0, 1)];
            return new ImportedModel(p_Name, [new ImportedMaterial(p_Name, null, null, Vector3.One, p_IsNet, true)],
                [[new ImportedSubset(0, s_Corners, s_Corners, s_Corners.Select(_ => Vector2.Zero).ToArray(), [0, 1, 2, 0, 2, 3])]], [], []);
        }

        ImportedPlacement At(int p_Model, float p_Height) => new($"{p_Model} {p_Height}", p_Model, Matrix4x4.CreateScale(2) * Matrix4x4.CreateTranslation(100, p_Height, 50));
        return new LevelSurfaces([Plate("plate", false), Plate("net", true)], [At(0, c_Roof), At(1, c_Net), At(0, c_Deck)], (_, _) => c_Ground);
    }

    [Theory]
    [InlineData(101.5, c_Flag, c_Deck)]
    [InlineData(101.5, c_Deck - 0.01, c_Deck)]
    [InlineData(103, c_Flag, c_Ground)]
    public void AFlagStandsOnTheBridgeAndNotInTheAirOrTheWater(double p_X, double p_Point, double p_Height) => Assert.Equal(p_Height, Create().Below(p_X, p_Point, 50), 1e-3);

    [Fact]
    public void ANetHidesNothingAndAFloorDoes()
    {
        Vector3 At(float p_Height) => new(101.5f, p_Height, 50);
        Assert.Null(Create().Between(At(c_Deck + 0.1f), At(c_Roof - 0.1f)));
        Assert.Equal("plate", Create().Between(At(c_Deck + 0.1f), At(c_Roof + 0.1f))?.Name);
    }
}
