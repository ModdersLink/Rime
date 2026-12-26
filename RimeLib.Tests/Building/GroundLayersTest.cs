using System.Collections.Generic;
using System.Linq;
using System.Numerics;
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

    [Fact]
    public void PlantsGrowOnTheLayerThatIsWhereTheirListIs()
    {
        // The lists have no places for the layers without plants: by its place the only one of the last combination would be of the floor.
        var (s_Leaves, s_Cans) = (Grown("leaves"), Grown("cans"));
        string[][] s_Layers = [["Floor"], ["Floor", "Forest"], ["Floor", "Forest", "Trash"], ["Floor", "Rock", "Trash"]];
        GroundGrowth[][][] s_Lists = [[], [s_Leaves], [Grown("leaves"), s_Cans], [s_Cans]];
        var s_Growth = GroundLayers.Grown(s_Lists.Select(p_L => new GroundCombination("", 0, 0, p_L)).ToList(), s_Layers);
        Assert.Equal(["Forest", "Trash"], s_Growth.Keys.Order());
        Assert.Equal(s_Leaves, s_Growth["Forest"]);
        Assert.Equal(s_Cans, s_Growth["Trash"]);

        // On no layer that is known.
        Assert.Throws<BuildException>(() => GroundLayers.Grown([new GroundCombination("", 0, 0, [s_Leaves])], [[]]));

        static GroundGrowth[] Grown(string p_Mesh) => [new GroundGrowth(p_Mesh, 1, 0, 1, Vector2.One, Vector2.One, "")];
    }

    [Theory]
    [InlineData(150, 20, 150, 20)]
    [InlineData(500, 20, 200, 20)]
    [InlineData(-900, -900, 100, 10)]
    public void TheGroundIsSeenFromTheAreaThatIsPlayedIn(double p_X, double p_Z, double p_ViewX, double p_ViewZ)
    {
        Assert.Equal((p_ViewX + GroundReader.c_Steps, p_ViewZ), GroundReader.Viewer([[100, 10], [200, 10], [200, 50], [100, 50]], p_X, p_Z));
    }

    [Fact]
    public void AColourThatMostPlacesHaveComesFirst()
    {
        // Brown ground with some grass: a mean or a middle brightness would be of neither.
        var (s_Brown, s_Green) = (new Vector3(0.1f, 0.08f, 0.05f), new Vector3(0.05f, 0.12f, 0.02f));
        Assert.Equal([1, 2, 4, 0, 3], GroundReader.ByUsual([s_Green, s_Brown, s_Brown, s_Green, 1.1f * s_Brown]));
    }

    [Fact]
    public void ATileForGroundOfManyHuesIsLightAndDarkOnly()
    {
        var (s_Soil, s_Grass) = (new Vector3(0.2f, 0.12f, 0.08f), new Vector3(0.04f, 0.12f, 0.02f));
        Assert.Equal(0, ColorHue.Spread([s_Soil, 2 * s_Soil], s_Soil), 1e-5f);
        Assert.True(ColorHue.Spread([s_Grass], s_Soil) > 0.5f);

        Assert.Equal([s_Soil, s_Grass], GroundShader.Muted([s_Soil, s_Grass], 1));
        var s_Muted = GroundShader.Muted([s_Soil, s_Grass], 0);
        Assert.True(((s_Muted[0] + s_Muted[1]) / 2 - (s_Soil + s_Grass) / 2).Length() < 1e-5f);
        Assert.True(s_Muted[0].X > s_Muted[1].X);
        Assert.Equal(s_Muted[0].X / s_Muted[0].Y, s_Muted[1].X / s_Muted[1].Y, 1e-4f);
    }

    private static List<GroundCombination> Combinations(string p_Names) =>
        p_Names.Split(", ").Select(p_N => p_N.Split(' ')).Select(p_N => new GroundCombination("Terrains/Yard/PatchMaskShaders/" + p_N[0], int.Parse(p_N[1]), int.Parse(p_N[2]), [])).ToList();
}
