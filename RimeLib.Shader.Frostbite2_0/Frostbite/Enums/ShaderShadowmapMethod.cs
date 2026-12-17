namespace RimeLib.Shader.Frostbite2_0;

// Hand-written (PLAN_MULTIGAME.md, phase 5): Frostbite 2.0's resource data stores this enum's values, so
// it keeps the engine's numbering, which the games' EBX enums and the shared enum don't promise.
// ResourceEnumsTest checks it against BF3's schema.
public enum ShaderShadowmapMethod : int
{
    ShaderShadowmapMethod_None = 0,
    ShaderShadowmapMethod_Single = 1,
    ShaderShadowmapMethod_SingleDiscard = 2,
    ShaderShadowmapMethod_CascadedBox3 = 3,
    ShaderShadowmapMethod_CascadedBox4 = 4
}
