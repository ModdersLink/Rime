namespace RimeLib.Shader.Frostbite2_0;

// Hand-written (PLAN_MULTIGAME.md, phase 5): Frostbite 2.0's resource data stores this enum's values, so
// it keeps the engine's numbering, which the games' EBX enums and the shared enum don't promise.
// ResourceEnumsTest checks it against BF3's schema.
public enum ShaderSkinningMethod : int
{
    ShaderSkinningMethod_None = 0,
    ShaderSkinningMethod_Linear1Bone = 1,
    ShaderSkinningMethod_Linear2Bone = 2,
    ShaderSkinningMethod_Linear4Bone = 4,
    ShaderSkinningMethod_Linear8Bone = 8,
    ShaderSkinningMethod_Null = 9,
    ShaderSkinningMethod_DualQuaternion4Bone = 10
}
