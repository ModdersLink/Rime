using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Terrain.Frostbite2_0;
using RimeLib.Terrain.Frostbite2013_2.Frostbite;
using Xunit;
using Target = RimeLib.Terrain.Frostbite2_0.Frostbite.VisualTerrain;
using Venice = Rime.Serialization.Venice;

namespace RimeLib.Tests.Terrain;

/// <summary>Frostbite 2013.2's mesh scattering, as Frostbite 2's visual terrain takes it.</summary>
public class MeshScatteringConverterTest
{
    private sealed class Resource(byte[] p_Data, ResourceType p_Type) : IResourceObject
    {
        public ResourceType GetResourceType() => p_Type;
        public ResourceRef GetId(string? p_Name = null) => default!;
        public long GetSize() => p_Data.Length;
        public RimeReader GetReader() => new(new MemoryStream(p_Data, false));

        public bool TryGetMeta([NotNullWhen(true)] out byte[]? p_Meta)
        {
            p_Meta = null;
            return false;
        }
    }

    private static MeshScatteringType Type(string p_Mesh, byte p_DataMode = 0) => new()
    {
        MeshName = p_Mesh,
        Density = [1, 2, 3, 4],
        Enabled = [true, true, true, true],
        SpawnLevelCounts = [4, 3, 2, 1],
        CastShadowsEnable = [false, false, true, true],
        ShadowViewDistance = [15, 20, 25, 30],
        RotateTowardsSlopeWeight = 0.9f,
        FirstSpawnLevel = 8,
        TextureAtlasSizeX = 1,
        TextureAtlasSizeY = 1,
        InstanceDataMode = p_DataMode,
    };

    private static MeshScatteringMaskScaleMethod Method(byte[] p_Masked, byte[] p_Output, byte p_Level) => new()
    {
        MaskedTerrainLayerIndices = p_Masked,
        OutputLayerOrder = p_Output,
        ShaderName = "from/" + string.Join('_', p_Masked.Select(p_L => p_L + (p_Output.Contains(p_L) ? "MS" : "M"))),
        Level = p_Level,
    };

    private static Target.VisualTerrain Convert(MeshScatteringType[] p_Types, bool p_Scattering = true)
    {
        var s_Visual = new VisualTerrain
        {
            MeshScatteringScaleFactors = [1, 1.2f, 1.5f, 2],
            MeshScatteringInstancePoolSize = 1000,
            MeshScatteringInstanceDrawBufferSize = 2000,
            Layers = [new VisualTerrainLayer(), new VisualTerrainLayer { ScatteringTypes = p_Types }],
        };
        var s_Draw = new TerrainLayerCombinationDraw
        {
            TerrainLayerIndices = [0, 1],
            MeshScatteringMaskScaleLevelEnd = 10,
            MeshScatteringMaskScaleDrawMethods = [Method([1], [1], 8)],
        };
        var s_Combinations = new TerrainLayerCombinations { DefaultSurfaceShaderName = "default", DestructionMaskEnable = true, Draws = [s_Draw] };
        Assert.True(s_Visual.Serialize(out var s_VisualData));
        Assert.True(s_Combinations.Serialize(out var s_CombinationData));

        var s_Reader = new RimeLib.Terrain.Frostbite2013_2.VisualTerrainReader();
        Assert.True(s_Reader.ReadVisualTerrain(new Resource(s_VisualData, ResourceType.VisualTerrain), null!, out var s_VisualInfo));
        Assert.True(s_Reader.ReadLayerCombinations(new Resource(s_CombinationData, ResourceType.TerrainLayerCombinations), out var s_CombinationInfo));

        return TemplateVisualTerrain.FromSource(s_VisualInfo!, s_CombinationInfo!, "tree", "decals", "surface", p_Name => p_Name.Replace("from/", "to/"),
            false, p_Scattering, TextWriter.Null);
    }

    [Fact]
    public void TakesTheHighQualityLevelOfEachValue()
    {
        var s_Terrain = Convert([Type("from/rock")]);
        var s_Type = Assert.Single(s_Terrain.Layers[1].ScatteringTypes);

        Assert.Equal("to/rock", s_Type.MeshName);
        Assert.Equal(3, s_Type.Density);
        Assert.True(s_Type.LockDensity);
        Assert.Equal((8, 2), (s_Type.FirstSpawnLevel, s_Type.SpawnLevelCount));
        Assert.True(s_Type.CastShadowsEnable);
        Assert.Equal(25, s_Type.ShadowViewDistance);
        Assert.Equal(0.9f, s_Type.RotateTowardSlopeWeight);
        Assert.Equal(1500u, s_Terrain.MeshScatteringInstancePoolSize);
        Assert.Equal(3000u, s_Terrain.MeshScatteringInstanceDrawBufferSize);
        Assert.Empty(s_Terrain.Layers[0].ScatteringTypes);
    }

    [Fact]
    public void LeavesOutWhatDoesNotGrowAtThatLevel()
    {
        var s_Disabled = Type("disabled");
        s_Disabled.Enabled = [true, true, false, true];
        var s_Sparse = Type("sparse");
        s_Sparse.Density = [1, 1, 0, 1];
        var s_Levels = Type("levels");
        s_Levels.SpawnLevelCounts = [1, 1, 0, 1];

        Assert.Equal("kept", Assert.Single(Convert([s_Disabled, s_Sparse, s_Levels, Type("kept")]).Layers[1].ScatteringTypes).MeshName);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(4, 0)]
    [InlineData(5, 0)]
    public void GivesTheInstanceDataTheTargetHas(byte p_Mode, sbyte p_Expected) =>
        Assert.Equal(p_Expected, Convert([Type("grass", p_Mode)]).Layers[1].ScatteringTypes[0].InstanceType);

    [Fact]
    public void KeepsTheMaskScaleMethodsUnderTheirMovedNames()
    {
        var s_Draw = Assert.Single(Convert([Type("rock")]).TerrainLayerCombinationDraws);
        var s_Method = Assert.Single(s_Draw.MeshScatteringMaskScaleDrawMethods);

        Assert.Equal(10, s_Draw.MeshScatteringMaskScaleLevelEnd);
        Assert.Equal("to/1MS", s_Method.ShaderName);
        Assert.Equal([1], s_Method.MaskedTerrainLayerIndices);
        Assert.Equal([1], s_Method.OutputLayerOrder);
        Assert.Equal(8, s_Method.Level);
        Assert.True(s_Method.DestructionMaskEnable);
    }

    /// <summary>Against fb::ShaderInstancingMethod, which has those by place and scale one lower in Frostbite 2 than in Frostbite 2013.2.</summary>
    [Theory]
    [InlineData(false, 0, Venice.ShaderInstancingMethod.ShaderInstancingMethod_ObjectTransform4x3Half)]
    [InlineData(false, 1, Venice.ShaderInstancingMethod.ShaderInstancingMethod_ObjectTransform4x3InstanceData4x1Half)]
    [InlineData(true, 0, Venice.ShaderInstancingMethod.ShaderInstancingMethod_ObjectTranslationScaleHalf)]
    [InlineData(true, 2, Venice.ShaderInstancingMethod.ShaderInstancingMethod_ObjectTranslationScaleHalfInstanceData4x2Half)]
    public void DrawsATypesInstancesWithTheTargetsMethod(bool p_Billboard, int p_InstanceType, Venice.ShaderInstancingMethod p_Method)
    {
        var s_Type = new Target.MeshScatteringType { BillboardingGpuAccelleration = p_Billboard, InstanceType = (sbyte)p_InstanceType };

        Assert.Equal((int)p_Method, TemplateVisualTerrain.Instancing(s_Type));
    }

    [Fact]
    public void LeavesOutMeshesTheBundleDoesNotHave()
    {
        var s_Terrain = Convert([Type("from/rock_Mesh"), Type("from/grass_Mesh")]);

        Assert.Equal(["to/grass_Mesh"], TemplateVisualTerrain.LeaveOutMissingMeshes(s_Terrain, ["To/Rock_mesh"]));
        Assert.Equal("to/rock_Mesh", Assert.Single(s_Terrain.Layers[1].ScatteringTypes).MeshName);
    }

    [Fact]
    public void LeavesScatteringOutUnlessAsked()
    {
        var s_Terrain = Convert([Type("rock")], false);

        Assert.All(s_Terrain.Layers, p_L => Assert.Empty(p_L.ScatteringTypes));
        Assert.Equal(1000u, s_Terrain.MeshScatteringInstancePoolSize);
        var s_Draw = Assert.Single(s_Terrain.TerrainLayerCombinationDraws);
        Assert.Empty(s_Draw.MeshScatteringMaskScaleDrawMethods);
        Assert.Equal(0, s_Draw.MeshScatteringMaskScaleLevelEnd);
    }

    [Fact]
    public void ASmallerLayerSetMasksOnlyLayersItHas()
    {
        Target.TerrainLayerCombinationDraw[] s_Draws =
        [
            new() { TerrainLayerIndices = [0, 1, 3], MeshScatteringMaskScaleLevelEnd = 11, MeshScatteringMaskScaleDrawMethods = [Method([3], [3], 10)] },
            new()
            {
                TerrainLayerIndices = [0, 1, 3, 4],
                MeshScatteringMaskScaleLevelEnd = 11,
                MeshScatteringMaskScaleDrawMethods = [Method([4], [4], 8), Method([3, 4], [3, 4], 9), Method([3, 4], [3], 10)],
            },
        ];

        var (s_Both, s_BothEnd) = TemplateVisualTerrain.MaskScaleMethods(s_Draws, [3, 4]);
        Assert.Equal(["from/4MS", "from/3MS_4MS", "from/3MS_4M"], s_Both.Select(p_M => p_M.ShaderName));
        Assert.Equal([8, 9, 10], s_Both.Select(p_M => (int)p_M.Level));
        Assert.Equal(11, s_BothEnd);

        var (s_Four, s_FourEnd) = TemplateVisualTerrain.MaskScaleMethods(s_Draws, [0, 4]);
        Assert.Equal("from/4MS", Assert.Single(s_Four).ShaderName);
        Assert.Equal(9, s_FourEnd);

        var (s_Three, _) = TemplateVisualTerrain.MaskScaleMethods(s_Draws, [1, 3]);
        Assert.Equal((10, "from/3MS"), (Assert.Single(s_Three).Level, s_Three[0].ShaderName));
        Assert.Empty(TemplateVisualTerrain.MaskScaleMethods(s_Draws, [0, 1]).Methods);
    }
}
