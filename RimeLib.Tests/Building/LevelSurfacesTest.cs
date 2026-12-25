using System.Linq;
using System.Numerics;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Authoring;
using Xunit;

namespace RimeLib.Tests.Building;

public class LevelSurfacesTest
{
    private const float c_Ground = 10, c_Deck = 12, c_Net = 13, c_Roof = 20, c_Flag = 14, c_Plank = 11;

    /// <summary>
    /// A bridge of 4 by 4 m, a net above it and a roof above the flag. The materials of the net and the bridge can have holes, but
    /// the bridge has none. Next to it is one of two planks with a gap of 0.2 m between them.
    /// </summary>
    private static LevelSurfaces Create()
    {
        ImportedModel Plate(string p_Name, bool p_IsCut)
        {
            Vector3[] s_Corners = [new(-1, 0, -1), new(1, 0, -1), new(1, 0, 1), new(-1, 0, 1)];
            return new ImportedModel(p_Name, [new ImportedMaterial(p_Name, p_Name, null, Vector3.One, p_IsCut, true)],
                [[new ImportedSubset(0, s_Corners, s_Corners, s_Corners.Select(_ => Vector2.Zero).ToArray(), [0, 1, 2, 0, 2, 3])]], [], []);
        }

        ImportedPlacement At(int p_Model, float p_Height) => new($"{p_Model} {p_Height}", p_Model, Matrix4x4.CreateScale(2) * Matrix4x4.CreateTranslation(100, p_Height, 50));
        TextureImage Texture(string p_Name) => new()
        {
            Kind = TextureKind.Texture2D, Format = TexturePixelFormat.Argb8888, Width = 4, Height = 4, MipCount = 1,
            Data = Enumerable.Range(0, 64).Select(i => (byte)(i % 4 == 3 && p_Name == "net" && i % 8 == 3 ? 0 : 255)).ToArray(),
        };

        ImportedPlacement Plank(float p_X) => new($"plank {p_X}", 0, Matrix4x4.CreateScale(0.5f) * Matrix4x4.CreateTranslation(p_X, c_Plank, 50));
        return new LevelSurfaces([Plate("plate", false), Plate("net", true), Plate("bridge", true)], [At(0, c_Roof), At(1, c_Net), At(2, c_Deck), Plank(109.4f), Plank(110.6f)], (_, _) => c_Ground, Texture);
    }

    [Theory]
    [InlineData(101.5, c_Flag, c_Deck)]
    [InlineData(101.5, c_Deck - 0.01, c_Deck)]
    [InlineData(103, c_Flag, c_Ground)]
    public void AFlagStandsOnTheBridgeAndNotInTheAirOrTheWater(double p_X, double p_Point, double p_Height) => Assert.Equal(p_Height, Create().Below(p_X, p_Point, 50), 1e-3);

    [Fact]
    public void AStationOverAGapStandsOnThePlanks()
    {
        Assert.Equal(c_Ground, Create().Below(110, c_Plank, 50), 1e-3);
        Assert.Equal(c_Plank, Create().Floor(110, c_Plank, 50, LevelSurfaces.Station), 1e-3);
    }

    [Fact]
    public void ANetHidesNothingAndAFloorDoes()
    {
        Vector3 At(float p_Height) => new(101.5f, p_Height, 50);
        Assert.Null(Create().Between(At(c_Deck + 0.1f), At(c_Roof - 0.1f)));
        Assert.Equal("plate", Create().Between(At(c_Deck + 0.1f), At(c_Roof + 0.1f))?.Name);
    }
}
