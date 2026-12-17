namespace RimeLib.Mesh.Frostbite2013_2;

// Hand-written (PLAN_MULTIGAME.md, phase 5): Frostbite 2013.2's resource data stores this enum's values, so
// it keeps the engine's numbering, which the games' EBX enums and the shared enum don't promise.
// ResourceEnumsTest checks it against BF4's schema.
public enum MeshSubsetCategory : int
{
    MeshSubsetCategory_Opaque = 0,
    MeshSubsetCategory_Transparent = 1,
    MeshSubsetCategory_TransparentDecal = 2,
    MeshSubsetCategory_ZOnly = 3,
    MeshSubsetCategoryCount = 4,
}
