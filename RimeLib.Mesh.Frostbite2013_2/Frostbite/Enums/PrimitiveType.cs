namespace RimeLib.Mesh.Frostbite2013_2;

// Hand-written (PLAN_MULTIGAME.md, phase 5): Frostbite 2013.2's resource data stores this enum's values, so
// it keeps the engine's numbering, which the games' EBX enums and the shared enum don't promise.
// ResourceEnumsTest checks it against BF4's schema.
public enum PrimitiveType : int
{
    PrimitiveType_PointList = 0,
    PrimitiveType_LineList = 1,
    PrimitiveType_LineStrip = 2,
    PrimitiveType_TriangleList = 3,
    PrimitiveType_TriangleStrip = 5,
    PrimitiveType_QuadList = 7,
    PrimitiveType_RectList = 8,
}
