namespace RimeLib.Shader.Frostbite2_0;

// Hand-written (PLAN_MULTIGAME.md, phase 5): Frostbite 2.0's resource data stores this enum's values, so
// it keeps the engine's numbering, which the games' EBX enums and the shared enum don't promise.
// ResourceEnumsTest checks it against BF3's schema.
public enum ShaderDepthBiasGroup : int
{
    ShaderDepthBiasGroup_Default = 0,
    ShaderDepthBiasGroup_Decal = 1,
    ShaderDepthBiasGroup_EmitterOcclusion = 2,
    ShaderDepthBiasGroup_EdgeModel = 3,
    ShaderDepthBiasGroup_TerrainDecal = 4,
    ShaderDepthBiasGroup_TerrainDecalZPass = 5,
    ShaderDepthBiasGroup_Shadow16Bit = 6,
    ShaderDepthBiasGroup_Shadow24Bit = 7,
    ShaderDepthBiasGroup_ZPass = 8,
    ShaderDepthBiasGroup_Emissive = 9,
    ShaderDepthBiasGroupCount = 10
}
