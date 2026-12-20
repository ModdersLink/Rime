using System.Linq;
using RimeLib.Terrain.Frostbite2013_2.Frostbite;
using RimeLib.Terrain.Resources;

namespace RimeLib.Terrain.Frostbite2013_2;

/// <summary>
/// This engine's visual terrain as another engine takes it: its settings and the meshes growing on each terrain layer.
/// Where this engine keeps a value per quality level, the high level's is taken.
/// </summary>
public static class MeshScatteringConverter
{
    /// <summary>The quality level taken of what is kept per level: low, medium, high, ultra.</summary>
    private const int c_Quality = 2;

    public static VisualTerrainConversion Conversion(VisualTerrain p_Terrain)
    {
        var s_Conversion = new VisualTerrainConversion
        {
            MeshScatteringCellFov = p_Terrain.MeshScatteringCellFov,
            MeshScatteringCellMaskSamplesPerSide = p_Terrain.MeshScatteringCellMaskSamplesPerSide,
            MeshScatteringInstancePoolSize = p_Terrain.MeshScatteringInstancePoolSize,
            MeshScatteringInstanceDrawBufferSize = p_Terrain.MeshScatteringInstanceDrawBufferSize,
            MeshScatteringScaleFactor = p_Terrain.MeshScatteringScaleFactors[c_Quality],
            ResourcePatchFov = p_Terrain.ResourcePatchFov,
            ResourceLodScale = p_Terrain.ResourceLodScale,
            ResourceTriangleSizeMin = p_Terrain.ResourceTriangleSizeMin,
            TextureDetailFalloffCurve = p_Terrain.TextureDetailFalloffCurve,
            TextureDetailFalloffDistance = p_Terrain.TextureDetailFalloffDistance,
            TextureDetailFalloffFactor = p_Terrain.TextureDetailFalloffFactor,
            TextureInvisibleDetailReductionFactor = p_Terrain.TextureInvisibleDetailReductionFactor,
            TextureOccludedDetailReductionFactor = p_Terrain.TextureOccludedDetailReductionFactor,
            LayerVirtualTexture = p_Terrain.Layers.Select((_, i) => i != p_Terrain.VirtualTextureDisableTerrainLayerIndex).ToList(),
        };

        for (var s_Layer = 0; s_Layer < p_Terrain.Layers.Length; ++s_Layer)
        {
            var s_Types = p_Terrain.Layers[s_Layer].ScatteringTypes;
            for (var s_Index = 0; s_Index < s_Types.Length; ++s_Index)
            {
                var s_Type = s_Types[s_Index];
                if (!s_Type.Enabled[c_Quality])
                {
                    s_Conversion.Warnings.Add($"Layer {s_Layer} '{s_Type.MeshName}' does not grow at the quality level taken.");
                    continue;
                }

                s_Conversion.Scattering.Add(Type(s_Type, s_Layer, s_Index));
                if (Lost(s_Type) is { Length: > 0 } s_Lost)
                    s_Conversion.Warnings.Add($"Layer {s_Layer} '{s_Type.MeshName}' does not carry {s_Lost}.");
            }
        }

        return s_Conversion;
    }

    private static VisualTerrainScattering Type(MeshScatteringType p_Type, int p_Layer, int p_Index) => new()
    {
        Layer = p_Layer,
        Index = p_Index,
        MeshName = p_Type.MeshName,
        VariationAssetNameHash = p_Type.VariationAssetNameHash,
        Density = p_Type.Density[c_Quality],
        // This engine has the quality in the density itself, the target scales one that is not locked.
        LockDensity = true,
        RandomPositionOffset = p_Type.RandomPositionOffset,
        MinMask = p_Type.MinMask,
        MaxMask = p_Type.MaxMask,
        MinScaleX = p_Type.MinScaleX,
        MinScaleY = p_Type.MinScaleY,
        MaxScaleX = p_Type.MaxScaleX,
        MaxScaleY = p_Type.MaxScaleY,
        MinMaskScaleFactorX = p_Type.MinMaskScaleFactorX,
        MinMaskScaleFactorY = p_Type.MinMaskScaleFactorY,
        ScaleRandomess = p_Type.ScaleRandomness,
        WindScale = p_Type.WindScale,
        FirstSpawnLevel = checked((sbyte)p_Type.FirstSpawnLevel),
        SpawnLevelCount = checked((sbyte)p_Type.SpawnLevelCounts[c_Quality]),
        RotationMode = checked((sbyte)p_Type.RotationMode),
        OrientationMode = checked((sbyte)p_Type.OrientationMode),
        RotateTowardSlopeWeight = p_Type.RotateTowardsSlopeWeight,
        CastShadowsEnable = p_Type.CastShadowsEnable[c_Quality],
        ShadowViewDistance = p_Type.ShadowViewDistance[c_Quality],
        // This engine only has billboards turned by the vertex shader.
        BillboardingEnable = p_Type.BillboardingEnable,
        BillboardingGpuAccelleration = p_Type.BillboardingEnable,
        // None, the terrain's normal, its normal and colour; neither atlas tiles nor wind per instance are carried.
        InstanceType = p_Type.InstanceDataMode switch { 1 or 2 => 1, 3 => 2, _ => 0 },
        GroundClampBoundingBoxEnable = p_Type.GroundClampBoundingBoxEnable,
    };

    private static string Lost(MeshScatteringType p_Type) => string.Join(", ", new[]
    {
        p_Type.TextureAtlasSizeX * p_Type.TextureAtlasSizeY > 1 ? $"a random tile of its {p_Type.TextureAtlasSizeX}x{p_Type.TextureAtlasSizeY} texture atlas" : null,
        p_Type.InstanceDataMode is 4 or 5 ? "the wind of each instance" : null,
    }.OfType<string>());
}
