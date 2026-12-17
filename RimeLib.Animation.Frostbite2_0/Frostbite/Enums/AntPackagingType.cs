namespace RimeLib.Animation.Frostbite2_0;

// Hand-written (PLAN_MULTIGAME.md, phase 5): Frostbite 2.0's resource data stores this enum's values, so
// it keeps the engine's numbering, which the games' EBX enums and the shared enum don't promise.
// ResourceEnumsTest checks it against BF3's schema.
public enum AntPackagingType : int
{
    AntPackagingType_Static = 0,
    AntPackagingType_Chunk = 1,
    AntPackagingType_Bundle = 2,
    AntPackagingType_AnimationSet = 3
}
