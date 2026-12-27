using System.Numerics;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <summary>For cards without ray tracing: a tree for each mesh and one over the placements in normal memory, for the shader walk.glsl.</summary>
public sealed class GpuTreeScene : IGpuScene
{
    // As in walk.glsl
    private readonly record struct Triangle(Vector3 A, Vector3 B, Vector3 C, int Number);

    private readonly record struct CardPlacement(Vector4 Row0, Vector4 Row1, Vector4 Row2, uint Root, uint NeedsCheck, int Number);

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private readonly record struct Trees(ulong Nodes, ulong Triangles, ulong Placements, uint Root);

    private readonly Gpu m_Gpu;
    private readonly GpuBuffer m_Nodes;
    private readonly GpuBuffer m_Triangles;
    private readonly GpuBuffer m_Placements;
    private readonly GpuBuffer m_Tree;
    /// <summary>The most levels on the way to a triangle.</summary>
    private readonly uint m_Depth;

    public ulong Tree => m_Tree.Address;

    public GpuTreeScene(Gpu p_Gpu, Scene p_Scene, Placement[] p_Placements)
    {
        m_Gpu = p_Gpu;

        using var s_Builder = new TreeBuilder();
        var s_Triangles = new List<Triangle>();
        var s_Meshes = new List<(uint Root, Vector3 Middle, Vector3 Half)>();
        var s_MeshDepth = 0;

        foreach (var s_Mesh in p_Scene.Meshes)
        {
            Triangle[] s_OfMesh = [.. s_Mesh.Indices.Chunk(3).Select((p_Corners, i) =>
                new Triangle(s_Mesh.Vertices[p_Corners[0]], s_Mesh.Vertices[p_Corners[1]], s_Mesh.Vertices[p_Corners[2]], s_Triangles.Count + i))];
            var s_TriangleBoxes = Array.ConvertAll(s_OfMesh, t => (Vector3.Min(t.A, Vector3.Min(t.B, t.C)), Vector3.Max(t.A, Vector3.Max(t.B, t.C))));
            var (s_Root, s_Order, s_Depth) = s_Builder.Build(s_TriangleBoxes, s_Triangles.Count, 4);
            s_Triangles.AddRange(s_Order.Select(i => s_OfMesh[(int)i]));
            s_MeshDepth = Math.Max(s_MeshDepth, s_Depth);

            var (s_Low, s_High) = (s_Mesh.Vertices.DefaultIfEmpty().Aggregate(Vector3.Min), s_Mesh.Vertices.DefaultIfEmpty().Aggregate(Vector3.Max));
            s_Meshes.Add((s_Root, (s_Low + s_High) / 2, (s_High - s_Low) / 2));
        }

        var s_Placements = new List<CardPlacement>();
        var s_Boxes = new List<(Vector3 Low, Vector3 High)>();
        foreach (var (i, s_Placement) in p_Placements.Index().Where(p_Placement => !p_Placement.Item.IsAbsent))
        {
            var s_Matrix = s_Placement.Matrix;
            var s_Mesh = s_Meshes[s_Placement.Mesh];
            Matrix4x4.Invert(s_Matrix, out var s_Inverse);
            var s_ToObject = Matrix4x4.Transpose(s_Inverse);
            s_Placements.Add(new CardPlacement(s_ToObject.X, s_ToObject.Y, s_ToObject.Z, s_Mesh.Root, s_Placement.NeedsCheck ? 1u : 0, i));

            // The box around the turned box, a little larger for the rounding
            var s_Middle = Vector3.Transform(s_Mesh.Middle, s_Matrix);
            var s_Size = Vector3.Abs(s_Matrix.X.AsVector3()) * s_Mesh.Half.X + Vector3.Abs(s_Matrix.Y.AsVector3()) * s_Mesh.Half.Y + Vector3.Abs(s_Matrix.Z.AsVector3()) * s_Mesh.Half.Z;
            s_Size += (Vector3.Abs(s_Middle) + s_Size) * 1e-6f;
            s_Boxes.Add((s_Middle - s_Size, s_Middle + s_Size));
        }

        var (s_TopRoot, s_TopOrder, s_TopDepth) = s_Builder.Build([.. s_Boxes], 0, 1);
        m_Depth = (uint)Math.Max(1, s_MeshDepth + s_TopDepth);

        m_Nodes = p_Gpu.Upload<TreeNode>(CollectionsMarshal.AsSpan(s_Builder.Nodes));
        m_Triangles = p_Gpu.Upload<Triangle>(CollectionsMarshal.AsSpan(s_Triangles));
        m_Placements = p_Gpu.Upload<CardPlacement>(s_TopOrder.ConvertAll(i => s_Placements[(int)i]).ToArray());
        m_Tree = p_Gpu.Upload<Trees>([new Trees(m_Nodes.Address, m_Triangles.Address, m_Placements.Address, s_TopRoot)]);
    }

    public GpuShader LoadShader(string p_Name, uint p_Mode) => m_Gpu.LoadShader($"{p_Name}-walk.spv", p_Mode, m_Depth);

    public void Dispose()
    {
        foreach (var s_Buffer in new[] { m_Nodes, m_Triangles, m_Placements, m_Tree })
            m_Gpu.Destroy(s_Buffer);
    }
}
