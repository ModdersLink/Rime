namespace RimeLib.Shader.Frostbite2_0;

// Hand-written (PLAN_MULTIGAME.md, phase 5): Frostbite 2.0's resource data stores this enum's values, so
// it keeps the engine's numbering, which the games' EBX enums and the shared enum don't promise.
// ResourceEnumsTest checks it against BF3's schema.
public enum ShaderInstancingMethod : int
{
    ShaderInstancingMethod_None = 0,
    ShaderInstancingMethod_ObjectTransform4x3Half = 1,
    ShaderInstancingMethod_ObjectTransform4x3InstanceData4x1Half = 2,
    ShaderInstancingMethod_ObjectTransform4x3InstanceData4x2Half = 3,
    ShaderInstancingMethod_WorldTransform4x3Float = 4,
    ShaderInstancingMethod_ObjectTranslationScaleHalf = 5,
    ShaderInstancingMethod_ObjectTranslationScaleHalfInstanceData4x1Half = 6,
    ShaderInstancingMethod_ObjectTranslationScaleHalfInstanceData4x2Half = 7,
    ShaderInstancingMethod_VertexAnimation = 8,
    ShaderInstancingMethod_DxBuffer = 9,
    ShaderInstancingMethodCount = 10
}
