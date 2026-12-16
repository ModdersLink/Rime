using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Terrain.Frostbite2013_2.Frostbite;
using Frostbite2MaskScaleMethod = RimeLib.Terrain.Frostbite2_0.Frostbite.VisualTerrain.MeshScatteringMaskScaleMethod;
using Frostbite2ScatteringType = RimeLib.Terrain.Frostbite2_0.Frostbite.VisualTerrain.MeshScatteringType;

namespace RimeLib.Terrain.Frostbite2013_2;

/// <summary>
/// This engine's mesh scattering as Frostbite 2's: the meshes growing on each terrain layer, and the draws that
/// render where they grow. Where this engine keeps a value per quality level, the high level's is taken.
/// </summary>
public static class MeshScatteringConverter
{
    /// <summary>The quality level taken of what is kept per level: low, medium, high, ultra.</summary>
    private const int c_Quality = 2;

    /// <summary>The scattering types of a layer that grow at the quality level taken, or none when the whole layer grows nothing.</summary>
    public static Frostbite2ScatteringType[] Types(VisualTerrainLayer p_Layer, int p_Index, Func<string, string> p_Name, TextWriter p_Log)
    {
        var s_Types = new List<Frostbite2ScatteringType>();
        foreach (var s_Type in p_Layer.ScatteringTypes)
        {
            // The target divides by what the levels add up to, and its fixup reads the mesh unchecked.
            if (!s_Type.Enabled[c_Quality] || s_Type.Density[c_Quality] <= 0 || s_Type.SpawnLevelCounts[c_Quality] == 0 || s_Type.MeshName.Length == 0)
            {
                p_Log.WriteLine($"SCATTER: layer {p_Index} '{s_Type.MeshName}' does not grow at the quality level taken.");
                continue;
            }

            var s_Converted = Type(s_Type, p_Name);
            var s_Lost = Lost(s_Type);
            p_Log.WriteLine($"SCATTER: layer {p_Index} '{s_Converted.MeshName}', {s_Converted.Density} per m2 at level(s) {s_Converted.FirstSpawnLevel}-{s_Converted.FirstSpawnLevel + s_Converted.SpawnLevelCount - 1}" +
                (s_Lost.Length > 0 ? "; not carried: " + s_Lost : ""));
            s_Types.Add(s_Converted);
        }

        return s_Types.ToArray();
    }

    /// <summary>
    /// The target's mask scale method: which masks its shader reads, in the order it was built for, and the layers it
    /// writes out. The destruction mask flag is the resource's here.
    /// </summary>
    public static Frostbite2MaskScaleMethod MaskScale(RimeLib.Terrain.Frostbite2_0.Frostbite.VisualTerrain.MeshScatteringMaskScaleMethod p_Method,
        bool p_DestructionMask, Func<string, string> p_Name) => new()
    {
        MaskedTerrainLayerIndices = p_Method.MaskedTerrainLayerIndices,
        OutputLayerOrder = p_Method.OutputLayerOrder,
        ShaderName = p_Name(p_Method.ShaderName),
        DestructionMaskEnable = p_DestructionMask,
        Level = p_Method.Level,
    };

    /// <summary>
    /// The method the target draws a type's instances with: by a transform, or for a mesh the vertex shader turns to the
    /// camera by a place and scale, each with a value after it for the terrain's normal and one for its colour.
    /// </summary>
    public static int Instancing(Frostbite2ScatteringType p_Type) => (p_Type.BillboardingGpuAccelleration ? 5 : 1) + p_Type.InstanceType;

    /// <summary>A buffer size of the visual terrain at the quality level taken: the target has no factor of its own for it.</summary>
    public static uint Scaled(uint p_Size, VisualTerrain p_Terrain) =>
        (uint)MathF.Ceiling(p_Size * MathF.Max(1, p_Terrain.MeshScatteringScaleFactors[c_Quality]));

    private static Frostbite2ScatteringType Type(MeshScatteringType p_Type, Func<string, string> p_Name) => new()
    {
        MeshName = p_Name(p_Type.MeshName),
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
        // None, the terrain's normal, its normal and colour; the target has neither atlas tiles nor wind per instance.
        InstanceType = p_Type.InstanceDataMode switch { 1 or 2 => 1, 3 => 2, _ => 0 },
        GroundClampBoundingBoxEnable = p_Type.GroundClampBoundingBoxEnable,
    };

    private static string Lost(MeshScatteringType p_Type) => string.Join(", ", new[]
    {
        p_Type.TextureAtlasSizeX * p_Type.TextureAtlasSizeY > 1 ? $"a random tile of its {p_Type.TextureAtlasSizeX}x{p_Type.TextureAtlasSizeY} texture atlas" : null,
        p_Type.InstanceDataMode is 4 or 5 ? "the wind of each instance" : null,
    }.OfType<string>());
}
