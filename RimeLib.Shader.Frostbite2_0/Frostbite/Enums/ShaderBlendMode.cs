namespace RimeLib.Shader.Frostbite2_0;

// Hand-written (PLAN_MULTIGAME.md, phase 5): Frostbite 2.0's resource data stores this enum's values, so
// it keeps the engine's numbering, which the games' EBX enums and the shared enum don't promise.
// ResourceEnumsTest checks it against BF3's schema.
public enum ShaderBlendMode : int
{
    ShaderBlendMode_Lerp = 0,
    ShaderBlendMode_Additive = 1,
    ShaderBlendMode_Multiply = 2,
    ShaderBlendMode_LerpPremultiplied = 3,
    ShaderBlendMode_DecalLerpNoSpec = 4,
    ShaderBlendMode_DecalLerpNormal = 5,
    ShaderBlendMode_DecalLerpNormalMultiplyDiffuse = 6,
    ShaderBlendMode_DecalLerpDiffuse = 7,
    ShaderBlendMode_DecalLerpDiffuseNoSpec = 8
}
