namespace RimeLib.Mesh.Frostbite2013_2;

// Hand-written (PLAN_MULTIGAME.md, phase 5): Frostbite 2013.2's resource data stores this enum's values, so
// it keeps the engine's numbering, which the games' EBX enums and the shared enum don't promise.
// ResourceEnumsTest checks it against BF4's schema.
public enum IndexBufferFormat : int
{
    IndexBufferFormat_16Bit = 0,
    IndexBufferFormat_32Bit = 1,
}
