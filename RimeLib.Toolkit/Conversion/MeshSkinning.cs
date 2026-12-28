using RimeLib.Mesh.Sets;
using RimeLib.Shader.Authoring;

namespace RimeLib.Toolkit.Conversion;

public static class MeshSkinning
{
    /// <summary>
    /// The skinning method (fb::ShaderSkinningMethod) MeshRenderer draws a subset of the mesh with; null for a skinned
    /// one whose bones per vertex have none.
    /// </summary>
    public static int? SkinningMethod(this ISurfaceCodec p_Surfaces, MeshSetModel p_Mesh, MeshSubsetModel p_Subset) => (p_Mesh.Kind, p_Subset.BonesPerVertex) switch
    {
        (MeshKind.Rigid, _) => p_Surfaces.SkinningMethod(SubsetSkinning.None),
        (MeshKind.Composite, _) => p_Surfaces.SkinningMethod(p_Mesh.Flags.HasFlag(MeshFlags.MovablePartsEnable) ? SubsetSkinning.Bones1 : SubsetSkinning.StaticParts),
        (_, 1) => p_Surfaces.SkinningMethod(SubsetSkinning.Bones1),
        (_, 2) => p_Surfaces.SkinningMethod(SubsetSkinning.Bones2),
        (_, 4) => p_Surfaces.SkinningMethod(SubsetSkinning.Bones4),
        _ => null,
    };
}
