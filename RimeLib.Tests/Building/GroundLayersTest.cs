using System.Collections.Generic;
using System.Linq;
using RimeLib.Terrain.Frostbite1_5;
using RimeLib.Toolkit.Authoring;
using RimeLib.Toolkit.Frostbite1_5;
using Xunit;

namespace RimeLib.Tests.Building;

/// <summary>The layers of the ground, as the levels of Bad Company 2 name them. A name is followed by the counts of its layers and masks.</summary>
public class GroundLayersTest
{
    [Theory]
    // The number of the level in either case, and a letter at the end.
    [InlineData("MP01_Grass_dest 2 0, Grass_P_dest 2 1, MP01_Grass_Grass_P_mp01_pavement_dest 4 2, MP01_Grass_mp01_Seafloor_mp01_pavement_dest 4 1, MP01_Grass_MP01_Cliff_P_mp01_Seafloor_dest 4 1",
        "MP01_Grass | Grass_P:0 | MP01_Grass Grass_P:0 MP01_pavement:1 | MP01_Grass MP01_Seafloor MP01_pavement:0 | MP01_Grass MP01_Cliff_P:0 MP01_Seafloor")]
    // Names without a number.
    [InlineData("Dunes_Destruction 2 0, Asphalt_Destruction 2 1, Dunes_Dark_Gravel_Destruction 3 1, Dunes_Asphalt_Dark_Gravel_Destruction 4 2",
        "Dunes | Asphalt:0 | Dunes Dark_Gravel:0 | Dunes Asphalt:0 Dark_Gravel:1")]
    // Alone a layer needs no mask, and the craters can be below another layer or have a mask themselves.
    [InlineData("MP12_Gravel 1 0, DLCMP004_Snow 1 0, DLCMP004_Snow_MP12_Gravel 2 1, MP12_Gravel_MP12_Destr 2 1, MP12_Gravel_MP12_Snow_Grass_MP12_Destr 3 2, DLCMP004_Snow_MP12_Destr_MP12_Gravel 3 1",
        "MP12_Gravel | DLCMP004_Snow | DLCMP004_Snow MP12_Gravel:0 | MP12_Gravel:0 | MP12_Gravel:0 MP12_Snow_Grass:1 | DLCMP004_Snow MP12_Gravel:0")]
    [InlineData("MP008_Snow 1 0, MP008_Snow_forest_m 2 1, MP008_Snow_dest_m_forest_m 3 2", "MP008_Snow | MP008_Snow forest_m:0 | MP008_Snow forest_m:1")]
    public void NamesAreSplitByTheCounts(string p_Names, string p_Expected)
    {
        var s_Layers = GroundLayers.Of(Combinations(p_Names));
        Assert.Equal(p_Expected, string.Join(" | ", s_Layers.Select(p_L => string.Join(' ', p_L.Select(p_N => p_N.Mask < 0 ? p_N.Name : $"{p_N.Name}:{p_N.Mask}")))));
    }

    [Fact]
    public void CountsThatContradictAreRefused()
    {
        var s_Error = Assert.Throws<BuildException>(() => GroundLayers.Of(Combinations("Dunes_Asphalt 3 1")));
        Assert.Equal(BuildError.Unsupported, s_Error.Error.Code);
    }

    [Theory]
    [InlineData(150, 20, 150, 20)]
    [InlineData(500, 20, 200, 20)]
    [InlineData(-900, -900, 100, 10)]
    public void TheGroundIsSeenFromTheAreaThatIsPlayedIn(double p_X, double p_Z, double p_ViewX, double p_ViewZ)
    {
        Assert.Equal((p_ViewX, p_ViewZ), GroundReader.Viewer([[100, 10], [200, 10], [200, 50], [100, 50]], p_X, p_Z));
    }

    private static List<GroundCombination> Combinations(string p_Names) =>
        p_Names.Split(", ").Select(p_N => p_N.Split(' ')).Select(p_N => new GroundCombination("Terrains/Yard/PatchMaskShaders/" + p_N[0], int.Parse(p_N[1]), int.Parse(p_N[2]), [])).ToList();
}
