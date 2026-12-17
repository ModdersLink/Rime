namespace RimeLib.Shader.Frostbite2_0;

// Hand-written (PLAN_MULTIGAME.md, phase 5): Frostbite 2.0's resource data stores this enum's values, so
// it keeps the engine's numbering, which the games' EBX enums and the shared enum don't promise.
// ResourceEnumsTest checks it against BF3's schema.
public enum TextureType : int
{
    TextureType_2d = 0,
    TextureType_Cube = 1,
    TextureType_3d = 2,
    TextureType_2dArray = 3,
    TextureType_1dArray = 4,
    TextureType_1d = 5
}
