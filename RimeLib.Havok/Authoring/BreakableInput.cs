using System.Numerics;
using RimeLib.Content.Frostbite;

namespace RimeLib.Havok.Authoring;

/// <summary>
/// One piece of a connected breakable model. Positions are flat vertex triples and Indices its triangles, as the mesh
/// receives them. A part that no collider names gets a box fitted to the vertices its triangles use. Fixed is the
/// effective support flag after the editor's overrides. Material is the physical material as the resource stores it.
/// </summary>
public sealed record BreakablePart(string Id, bool Fixed, float[] Positions, int[] Indices, uint Material);

/// <summary>An undirected support link between two parts, by part id.</summary>
public sealed record SupportConnection(string A, string B);

/// <summary>
/// Name is the asset name. Parts are in document order: part i is physics child i, composite mesh part i and part
/// component i. Colliders are the asset's colliders, in document order. BoneCount is the asset's bone count, which
/// must be zero because no writer has a skinned breakable.
/// </summary>
public sealed record BreakableInput(string Name, IReadOnlyList<BreakablePart> Parts, IReadOnlyList<Collider> Colliders,
    IReadOnlyList<SupportConnection> Connections, int BoneCount = 0)
{
    /// <summary>
    /// The model a writer builds. Throws InvalidDataException naming the part, collider or connection for invalid input
    /// and NotSupportedException for a skinned model or a collider on a bone.
    /// </summary>
    public BreakableModel Prepare()
    {
        if (BoneCount > 0)
            throw new NotSupportedException(
                $"{Name} has {BoneCount} bones and support connections. A skinned or animated breakable model is not supported. Remove the connections or the armature.");

        var s_Index = new Dictionary<string, int>();
        foreach (var s_Part in Parts)
        {
            if (!s_Index.TryAdd(s_Part.Id, s_Index.Count))
                throw new InvalidDataException($"Part {s_Part.Id} appears twice.");
        }

        foreach (var s_Collider in Colliders)
        {
            if (s_Collider.Bone != null)
                throw new NotSupportedException(
                    $"The collision shape on {s_Collider.Part} follows bone {s_Collider.Bone}. A breakable part cannot follow a bone.");

            if (!s_Index.ContainsKey(s_Collider.Part))
                throw new InvalidDataException($"A collision shape refers to missing part {s_Collider.Part}.");
        }

        if (Connections.Count == 0)
            throw new InvalidDataException("A breakable model needs at least one support connection.");

        var s_Connections = new List<(int A, int B)>();
        for (var i = 0; i < Connections.Count; ++i)
        {
            var s_Edge = Connections[i];
            foreach (var s_End in new[] { s_Edge.A, s_Edge.B })
            {
                if (s_End == null || !s_Index.ContainsKey(s_End))
                    throw new InvalidDataException($"Support connection {i} refers to missing part {s_End ?? "(none)"}.");
            }

            if (s_Edge.A == s_Edge.B)
                throw new InvalidDataException($"Support connection {i} connects part {s_Edge.A} to itself. Connect two different support pieces.");

            s_Connections.Add((s_Index[s_Edge.A], s_Index[s_Edge.B]));
        }

        var s_Parts = Parts.Select(p_Part =>
        {
            var s_Colliders = Colliders.Where(p_C => p_C.Part == p_Part.Id).ToList();
            if (s_Colliders.Count == 0)
                s_Colliders.Add(Fit(p_Part));

            return new BreakableModelPart(p_Part.Id, p_Part.Fixed, p_Part.Material, s_Colliders,
                s_Colliders.Select(Collider.Box).Aggregate((p_A, p_B) => p_A.Union(p_B)));
        }).ToList();

        return new BreakableModel(Name, s_Parts, s_Connections);
    }

    /// <summary>A box around the vertices the part's triangles use.</summary>
    private static Collider Fit(BreakablePart p_Part)
    {
        if (p_Part.Positions.Length % 3 != 0 || p_Part.Indices.Length % 3 != 0 ||
            p_Part.Indices.Any(p_I => p_I < 0 || p_I >= p_Part.Positions.Length / 3))
            throw new InvalidDataException($"Invalid vertex or triangle array on {p_Part.Id}.");

        if (p_Part.Indices.Length == 0)
            throw new InvalidDataException($"Part {p_Part.Id} has no triangles to fit a collision box to. Give it a collider or geometry.");

        var s_Min = new Vector3(float.MaxValue);
        var s_Max = new Vector3(float.MinValue);
        foreach (var s_Index in p_Part.Indices)
        {
            var s_Vertex = new Vector3(p_Part.Positions.AsSpan(s_Index * 3, 3));
            s_Min = Vector3.Min(s_Min, s_Vertex);
            s_Max = Vector3.Max(s_Max, s_Vertex);
        }

        return new Collider(p_Part.Id, [s_Min.X, s_Min.Y, s_Min.Z], [s_Max.X, s_Max.Y, s_Max.Z]);
    }
}

/// <summary>One part of a <see cref="BreakableModel"/>: its colliders, or the fitted box, and the box around them.</summary>
public sealed record BreakableModelPart(string Id, bool Fixed, uint Material, IReadOnlyList<Collider> Colliders, Collider.Bounds Bounds);

/// <summary>
/// A connected breakable model as <see cref="BreakableInput.Prepare"/> checked it. Part i is physics child i. Connections
/// hold part indices.
/// </summary>
public sealed record BreakableModel(string Name, IReadOnlyList<BreakableModelPart> Parts, IReadOnlyList<(int A, int B)> Connections);

/// <summary>
/// ResourceName is what the physics asset and the bundle call the resource. Part i of the input is physics part i.
/// Fixed[i] is the support flag written for part i, which the part component's Fixed and Collapsable follow.
/// </summary>
public sealed record BreakableBuild(string ResourceName, ResourceType Type, byte[] Data, byte[] Meta, IReadOnlyList<string> Parts,
    IReadOnlyList<bool> Fixed, BreakableReadback Readback);

/// <summary>
/// One child of the main compound as read back. Keys are those of its key map row. FirstKey and KeyCount are its flag
/// properties. Displays are the part indices of its graphics shape. Leaves are its own physics in child space.
/// </summary>
public sealed record BreakableChildReadback(uint UserData, bool Fixed, uint FirstKey, uint KeyCount, IReadOnlyList<uint> Keys,
    IReadOnlyList<ushort> Displays, bool Fracture, IReadOnlyList<hkpCollisionShape> Leaves);

/// <summary>A support connection as read back, with A and B as child indices.</summary>
public sealed record BreakableConnectionReadback(int A, int B, Vector3 Pivot, Vector3 Normal, float Area);

/// <summary>
/// A breakable physics resource as read back from the 32-bit packfile. The 64-bit packfile must read back the same
/// or Build throws. PartCount is the header's count, one more than the children. TreeKeys are the terminals of the
/// whole shape's tree. ShapeKeyDepth is the main rigid body's number of shape keys in contact point properties.
/// </summary>
public sealed record BreakableReadback(int PartCount, IReadOnlyList<(Vector3 Min, Vector3 Max)> PartBounds,
    IReadOnlyList<byte> MaterialIndices, IReadOnlyList<uint> MaterialWords, IReadOnlyList<BreakableChildReadback> Children,
    IReadOnlyList<BreakableConnectionReadback> Connections, IReadOnlyList<uint> TreeKeys, int ShapeKeyDepth);

public interface IBreakableBuilder : IEngineInterface
{
    /// <summary>
    /// Writes a connected breakable model: one main body, one child per part, the given support connections. Throws
    /// InvalidDataException naming the part or collider for input past this writer's limits.
    /// </summary>
    BreakableBuild Build(BreakableModel p_Model);
}
