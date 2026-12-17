namespace RimeLib.Shader.Frostbite2_0;

// Hand-written (PLAN_MULTIGAME.md, phase 5): Frostbite 2.0's resource data stores this enum's values, so
// it keeps the engine's numbering, which the games' EBX enums and the shared enum don't promise.
// ResourceEnumsTest checks it against BF3's schema.
public enum ShaderRenderPath : int
{
    ShaderRenderPath_Dx10 = 0,
    ShaderRenderPath_Dx10Plus = 1,
    ShaderRenderPath_Dx10_1 = 2,
    ShaderRenderPath_Dx11 = 3,
    ShaderRenderPath_Xenon = 4,
    ShaderRenderPath_Ps3 = 5,
    ShaderRenderPath_Gl = 6,
    ShaderRenderPathCount = 7
}
