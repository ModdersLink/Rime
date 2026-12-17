namespace RimeLib.Shader.Frostbite2_0;

// Hand-written (PLAN_MULTIGAME.md, phase 5): Frostbite 2.0's resource data stores this enum's values, so
// it keeps the engine's numbering, which the games' EBX enums and the shared enum don't promise.
// ResourceEnumsTest checks it against BF3's schema.
public enum ShaderStageType : int
{
    ShaderStageType_Vertex = 0,
    ShaderStageType_Pixel = 1,
    ShaderStageType_Hull = 2,
    ShaderStageType_Domain = 3,
    ShaderStageType_Geometry = 4,
    ShaderStageType_Compute = 5,
    ShaderStageTypeCount = 6
}
