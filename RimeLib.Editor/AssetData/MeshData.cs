using System.Numerics;
using RimeLib.Mesh.Sets;

namespace RimeLib.Editor.AssetData;

/// <summary>
/// A MeshSet with its geometry decoded: every LOD, every subset, every vertex element the decoder
/// understands. <see cref="Source"/> keeps the engine-neutral file model it was decoded from, for
/// what the geometry doesn't hold (declarations, flags, ...).
/// </summary>
public sealed class MeshData : AssetData
{
    public MeshKind Kind { get; init; }

    public Vector3 BoundsMin { get; init; }
    public Vector3 BoundsMax { get; init; }

    public required IReadOnlyList<MeshLodData> Lods { get; init; }

    /// <summary>The model the geometry was decoded from.</summary>
    public required MeshSetModel Source { get; init; }
}

/// <summary>One LOD: its subsets and, for a skinned mesh, its bones.</summary>
public sealed class MeshLodData
{
    public required int Index { get; init; }
    public required string Name { get; init; }
    public required string ShortName { get; init; }

    /// <summary>A skinned LOD's bone ids, one per bone; <see cref="MeshSubsetData.BoneIndices"/> index into it.</summary>
    public uint[] Bones { get; init; } = [];

    /// <summary>The hashes of the bones' short names, one per bone.</summary>
    public uint[] BoneShortNames { get; init; } = [];

    public required IReadOnlyList<MeshSubsetData> Subsets { get; init; }

    /// <summary>The LOD's geometry couldn't be read (e.g. its chunk isn't mounted); its subsets are empty.</summary>
    public bool IsMissing { get; init; }
}

/// <summary>
/// One subset (drawn with one material): its vertices, by element, and its indices, which count
/// from the subset's first vertex.
/// </summary>
public sealed class MeshSubsetData
{
    public required string MaterialName { get; init; }
    public uint MaterialIndex { get; init; }

    /// <summary>
    /// Whether it's only drawn into depth (the z-only category: a shadow or occlusion copy of geometry another
    /// subset draws, usually positions only); a viewer drawing every subset would draw that geometry twice.
    /// </summary>
    public bool IsDepthOnly { get; init; }
    public MeshPrimitive Primitive { get; init; }
    public int VertexCount { get; init; }

    /// <summary>Every decoded vertex element as four floats per vertex (missing components are 0).</summary>
    public required IReadOnlyDictionary<VertexUsage, Vector4[]> Attributes { get; init; }

    public required uint[] Indices { get; init; }

    public Vector3[] Positions => Vector3s(VertexUsage.Pos) ?? [];

    public Vector3[]? Normals => Vector3s(VertexUsage.Normal);

    /// <summary>Tangents with the binormal sign in W, where the mesh has one.</summary>
    public Vector4[]? Tangents => Attributes.GetValueOrDefault(VertexUsage.Tangent);

    public Vector4[]? Colors => Attributes.GetValueOrDefault(VertexUsage.Color0);

    /// <summary>Texture coordinate set 0–7, if the subset has it.</summary>
    public Vector2[]? TexCoords(int p_Set) =>
        p_Set is < 0 or > 7 ? null : Attributes.GetValueOrDefault(VertexUsage.TexCoord0 + p_Set)?.Select(p_V => new Vector2(p_V.X, p_V.Y)).ToArray();

    /// <summary>Per vertex, four indices into the LOD's <see cref="MeshLodData.Bones"/>; none for a rigid mesh.</summary>
    public int[]? BoneIndices { get; init; }

    /// <summary>Per vertex, the weights of <see cref="BoneIndices"/>.</summary>
    public Vector4[]? BoneWeights => Attributes.GetValueOrDefault(VertexUsage.BoneWeights);

    private Vector3[]? Vector3s(VertexUsage p_Usage) =>
        Attributes.GetValueOrDefault(p_Usage)?.Select(p_V => new Vector3(p_V.X, p_V.Y, p_V.Z)).ToArray();
}
