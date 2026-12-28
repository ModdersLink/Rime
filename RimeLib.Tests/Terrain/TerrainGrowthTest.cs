using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Terrain.Frostbite2_0;
using RimeLib.Terrain.Frostbite2_0.Frostbite.VisualTerrain;
using RimeLib.Terrain.Resources;
using Xunit;

namespace RimeLib.Tests.Terrain;

public class TerrainGrowthTest
{
    private static VisualTerrain Template() => new()
    {
        Layers =
        [
            new VisualTerrainLayer { ScatteringTypes = [Type("Grass_Mesh", 8, 2), Type("Rock_Mesh", 9, 1)] },
            new VisualTerrainLayer(),
            new VisualTerrainLayer { ScatteringTypes = [Type("Rock_Mesh", 7, 1)] },
        ],
        TerrainLayerCombinationDraws =
        [
            new TerrainLayerCombinationDraw { MeshScatteringMaskScaleLevelEnd = 10, MeshScatteringMaskScaleDrawMethods = [new MeshScatteringMaskScaleMethod { Level = 8 }] },
        ],
    };

    private static MeshScatteringType Type(string p_Mesh, sbyte p_Level, sbyte p_Count) => new() { MeshName = p_Mesh, Density = 5, FirstSpawnLevel = p_Level, SpawnLevelCount = p_Count, WindScale = 0.5f };

    private static Dictionary<int, IReadOnlyList<TerrainGrowth>> Grass(int p_Layer, string p_Mesh = "grass_mesh") => new() { [p_Layer] = [new TerrainGrowth(p_Mesh, 1, 0.5f, 1, 2, 3)] };

    [Fact]
    public void TakesTheLevelsOfTheLayerAndTheRestOfTheMesh()
    {
        var s_Visual = Template();

        TemplateVisualTerrain.Grow(s_Visual, Grass(2), -1);

        Assert.Empty(s_Visual.Layers[0].ScatteringTypes);
        var s_Type = Assert.Single(s_Visual.Layers[2].ScatteringTypes);
        Assert.Equal(("Grass_Mesh", 0.5f, 1f, 0.5f), (s_Type.MeshName, s_Type.WindScale, s_Type.Density, s_Type.MinMask));
        Assert.Equal((6, 1), (s_Type.FirstSpawnLevel, s_Type.SpawnLevelCount));
        var s_Draw = s_Visual.TerrainLayerCombinationDraws.Single();
        Assert.Equal((9, 7), (s_Draw.MeshScatteringMaskScaleLevelEnd, s_Draw.MeshScatteringMaskScaleDrawMethods[0].Level));
    }

    [Fact]
    public void LeavesALayerBareThatTheTemplateHasNoMasksFor()
    {
        var s_Visual = Template();

        TemplateVisualTerrain.Grow(s_Visual, Grass(1), 0);

        Assert.All(s_Visual.Layers, p_L => Assert.Empty(p_L.ScatteringTypes));
    }

    [Fact]
    public void DrawsAMeshOfAnotherLevelLikeOneOfTheTemplate()
    {
        var s_Visual = Template();

        TemplateVisualTerrain.Grow(s_Visual, new Dictionary<int, IReadOnlyList<TerrainGrowth>> { [0] = [new TerrainGrowth("blade_mesh", 1, 0.5f, 1, 2, 3) { Like = "grass_mesh" }] }, 0);

        var s_Type = Assert.Single(s_Visual.Layers[0].ScatteringTypes);
        Assert.Equal(("blade_mesh", 0.5f), (s_Type.MeshName, s_Type.WindScale));
    }

    [Fact]
    public void WritesNoMaskWhereItsLayersSpreadNothing()
    {
        var s_Visual = Template();
        s_Visual.TerrainLayerCombinationDraws[0].MeshScatteringMaskScaleDrawMethods =
        [
            new MeshScatteringMaskScaleMethod { Level = 6, OutputLayerOrder = [0], ShaderName = "a" },
            new MeshScatteringMaskScaleMethod { Level = 9, OutputLayerOrder = [0, 2], ShaderName = "b" },
        ];

        // The grass of the layer is in the levels 8 and 9.
        TemplateVisualTerrain.Grow(s_Visual, Grass(0), 0);

        Assert.Equal([(6, "a", 0), (8, "a", 1), (9, "b", 2)],
            s_Visual.TerrainLayerCombinationDraws[0].MeshScatteringMaskScaleDrawMethods.Select(p_M => ((int)p_M.Level, p_M.ShaderName, p_M.OutputLayerOrder.Length)));
    }

    [Fact]
    public void RefusesAMeshThatTheTemplateDoesNotSpread() =>
        Assert.Throws<InvalidDataException>(() => TemplateVisualTerrain.Grow(Template(), Grass(0, "fern_mesh"), 0));
}
