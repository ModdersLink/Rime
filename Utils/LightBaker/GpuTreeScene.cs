using System.Numerics;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <summary>For cards without ray tracing: a tree for each mesh and one over the placements in normal memory, for the shader walk.glsl.</summary>
public sealed class GpuTreeScene : IGpuScene
{
    // As in walk.glsl
    private readonly record struct Triangle(Vector3 A, Vector3 B, Vector3 C, int Number);

    private readonly record struct Placement(Vector4 Row0, Vector4 Row1, Vector4 Row2, uint Root, uint IsPlain, int Number);

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private readonly record struct Trees(ulong Nodes, ulong Triangles, ulong Placements, uint Root);

    private readonly Gpu m_Gpu;
    private readonly GpuBuffer m_Nodes;
    private readonly GpuBuffer m_Triangles;
    private readonly GpuBuffer m_Placements;
    private readonly GpuBuffer m_Tree;
    /// <summary>The most levels on the way to a triangle.</summary>
    private readonly uint m_Depth;

    public GpuBuffer Vertices => default;
    public GpuBuffer Indices => default;
    public GpuBuffer TriangleMaterials { get; }
    public GpuBuffer Walls { get; }
    public ulong Tree => m_Tree.Address;

    public GpuTreeScene(Gpu p_Gpu, Scene p_Scene)
    {
        m_Gpu = p_Gpu;

        using var s_Builder = new TreeBuilder();
        var s_Walls = new PlacementWalls(p_Scene);
        var s_Triangles = new List<Triangle>();
        var s_Placements = new List<Placement>();
        var s_Boxes = new List<(Vector3 Low, Vector3 High)>();
        var s_PlacementNumber = 0;
        var s_MeshDepth = 0;

        foreach (var s_Mesh in p_Scene.Meshes)
        {
            Triangle[] s_OfMesh = [.. s_Mesh.Indices.Chunk(3).Select((p_Corners, i) =>
                new Triangle(s_Mesh.Vertices[p_Corners[0]], s_Mesh.Vertices[p_Corners[1]], s_Mesh.Vertices[p_Corners[2]], s_Triangles.Count + i))];
            var s_TriangleBoxes = Array.ConvertAll(s_OfMesh, t => (Vector3.Min(t.A, Vector3.Min(t.B, t.C)), Vector3.Max(t.A, Vector3.Max(t.B, t.C))));
            var (s_Root, s_Order, s_Depth) = s_Builder.Build(s_TriangleBoxes, s_Triangles.Count, 4);
            s_Triangles.AddRange(s_Order.Select(i => s_OfMesh[(int)i]));
            s_MeshDepth = Math.Max(s_MeshDepth, s_Depth);

            var s_IsPlain = s_Mesh.Materials.Distinct().All(p_Material => p_Scene.Materials[p_Material].IsPlain);
            var (s_Low, s_High) = (s_Mesh.Vertices.DefaultIfEmpty().Aggregate(Vector3.Min), s_Mesh.Vertices.DefaultIfEmpty().Aggregate(Vector3.Max));

            foreach (var s_Matrix in s_Mesh.Placements)
            {
                var s_Number = s_PlacementNumber++;
                var s_CanChange = s_Walls.CanChange(s_Number);
                if (!s_CanChange && p_Scene.Hidden.Contains(s_Number))
                    continue;

                Matrix4x4.Invert(s_Matrix, out var s_Inverse);
                var s_ToObject = Matrix4x4.Transpose(s_Inverse);
                s_Placements.Add(new Placement(s_ToObject.X, s_ToObject.Y, s_ToObject.Z, s_Root, s_IsPlain && !s_CanChange ? 1u : 0, s_Number));

                // The box around the turned box, a little larger for the rounding
                var s_Middle = Vector3.Transform((s_Low + s_High) / 2, s_Matrix);
                var s_Half = (s_High - s_Low) / 2;
                var s_Size = Vector3.Abs(s_Matrix.X.AsVector3()) * s_Half.X + Vector3.Abs(s_Matrix.Y.AsVector3()) * s_Half.Y + Vector3.Abs(s_Matrix.Z.AsVector3()) * s_Half.Z;
                s_Size += (Vector3.Abs(s_Middle) + s_Size) * 1e-6f;
                s_Boxes.Add((s_Middle - s_Size, s_Middle + s_Size));
            }
        }

        var (s_TopRoot, s_TopOrder, s_TopDepth) = s_Builder.Build([.. s_Boxes], 0, 1);
        m_Depth = (uint)Math.Max(1, s_MeshDepth + s_TopDepth);

        m_Nodes = p_Gpu.Upload<TreeNode>(CollectionsMarshal.AsSpan(s_Builder.Nodes));
        m_Triangles = p_Gpu.Upload<Triangle>(CollectionsMarshal.AsSpan(s_Triangles));
        m_Placements = p_Gpu.Upload<Placement>(s_TopOrder.ConvertAll(i => s_Placements[(int)i]).ToArray());
        m_Tree = p_Gpu.Upload<Trees>([new Trees(m_Nodes.Address, m_Triangles.Address, m_Placements.Address, s_TopRoot)]);
        TriangleMaterials = p_Gpu.Upload<int>([.. p_Scene.Meshes.SelectMany(p_Mesh => p_Mesh.Materials)]);
        Walls = p_Gpu.Upload<int>(s_Walls.Numbers);
    }

    public GpuShader LoadShader(string p_Name, uint p_Mode) => m_Gpu.LoadShader($"{p_Name}-walk.spv", p_Mode, m_Depth);

    public void Dispose()
    {
        foreach (var s_Buffer in new[] { TriangleMaterials, Walls, m_Nodes, m_Triangles, m_Placements, m_Tree })
            m_Gpu.Destroy(s_Buffer);
    }
}
