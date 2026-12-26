using System;
using System.Collections.Generic;

namespace RimeLib.Serialization.Conversion;

/// <summary>The surface shaders an engine's mesh materials use, and pointing them at others.</summary>
public interface IShaderBindings : IEngineInterface
{
    /// <summary>Each mesh material of the partition that sets its shader inline.</summary>
    IEnumerable<MaterialBinding> Materials(DatabasePartitionBase p_Partition);

    /// <summary>The texture parameters the partition's mesh variation database entries set, per mesh material.</summary>
    IEnumerable<(InstanceRef Material, IEnumerable<string> Textures)> VariationTextures(DatabasePartitionBase p_Partition);

    /// <summary>
    /// The shader of each material of the partition's mesh asset, in the order its mesh's subsets
    /// index them: none for a material without one, and none at all for a partition without a mesh asset.
    /// </summary>
    IReadOnlyList<InstanceRef?> MeshShaders(DatabasePartitionBase p_Partition);

    /// <summary>The name a shader of the partition has, which the engine finds its solutions by. It need not be the partition's.</summary>
    string? ShaderName(DatabasePartitionBase p_Partition, InstanceRef p_Shader);

    /// <summary>The materials of the partition's mesh asset, in the order its mesh's subsets index them.</summary>
    IReadOnlyList<InstanceRef> MeshMaterials(DatabasePartitionBase p_Partition);

    /// <summary>The meshes the partition has laid along the edges of what breaks, drawn instanced by the breakable object.</summary>
    IEnumerable<InstanceRef> EdgeModelMeshes(DatabasePartitionBase p_Partition);

    /// <summary>The shaders the partition draws with no mesh: its decals', lens flares', sun flares' and screen effects'.</summary>
    IEnumerable<InstanceRef> MeshlessShaders(DatabasePartitionBase p_Partition);

    /// <summary>
    /// The material variations the partition's mesh variation database entries set: the mesh, its material and the
    /// variation of it, whose shader the mesh's subsets of that material draw with in the variation.
    /// </summary>
    IEnumerable<(InstanceRef Mesh, InstanceRef Material, InstanceRef Variation)> MaterialVariations(DatabasePartitionBase p_Partition);

    /// <summary>
    /// Has the partition's mesh variation database entries draw a material as the mesh's plain entry does, where that is in the
    /// partition too, instead of with a material variation.
    /// </summary>
    /// <param name="p_Plain">Whether to, by the mesh, the index of its material and the material variation.</param>
    /// <returns>How many materials it changed.</returns>
    int DrawPlain(DatabasePartitionBase p_Partition, Func<InstanceRef, int, InstanceRef, bool> p_Plain);

    /// <summary>The shader of a material variation of the partition, if it is one with a shader.</summary>
    InstanceRef? VariationShader(DatabasePartitionBase p_Partition, InstanceRef p_Variation);

    /// <summary>
    /// Points each mesh material whose shader has a stand-in at it, dropping the parameters the
    /// stand-in does not take, and returns the dropped parameters' names.
    /// </summary>
    IReadOnlyList<string> Rebind(DatabasePartitionBase p_Partition, IReadOnlyDictionary<InstanceRef, ShaderStandIn> p_StandIns);
}
