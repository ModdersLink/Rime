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
