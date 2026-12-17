namespace RimeLib.Shader.Frostbite2_0;

// Hand-written (PLAN_MULTIGAME.md, phase 5): Frostbite 2.0's resource data stores this enum's values, so
// it keeps the engine's numbering, which the games' EBX enums and the shared enum don't promise.
// ResourceEnumsTest checks it against BF3's schema.
public enum RenderDepthMode : int
{
    RenderDepthMode_Disabled = 0,
    RenderDepthMode_ReadOnly = 1,
    RenderDepthMode_ReadAndWrite = 2,
    RenderDepthMode_WriteOnly = 3
}
