using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Editor.AssetData;
using RimeLib.Editor.Engine;
using RimeLib.Mesh.Sets;
using Xunit;

namespace RimeLib.Tests.Editor;

public sealed class MeshPreviewTest
{
    // A unit quad on the XZ plane: two triangles.
    private static readonly Vector3[] s_Quad = [new(0, 0, 0), new(1, 0, 0), new(1, 0, 1), new(0, 0, 1)];

    private static MeshSubsetData Subset(MeshPrimitive p_Primitive, uint[] p_Indices, Vector3[]? p_Normals = null)
    {
        var s_Attributes = new Dictionary<VertexUsage, Vector4[]> { [VertexUsage.Pos] = s_Quad.Select(p_P => new Vector4(p_P, 0)).ToArray() };
        if (p_Normals is not null)
            s_Attributes[VertexUsage.Normal] = p_Normals.Select(p_N => new Vector4(p_N, 0)).ToArray();

        return new MeshSubsetData { MaterialName = "m", Primitive = p_Primitive, VertexCount = 4, Attributes = s_Attributes, Indices = p_Indices };
    }

    private static MeshLodData Lod(params MeshSubsetData[] p_Subsets) => new() { Index = 0, Name = "lod", ShortName = "lod", Subsets = p_Subsets };

    [Fact]
    public void Triangles_UnrollsStrips_AlternatingWinding()
    {
        var s_Triangles = MeshPreview.Triangles(Subset(MeshPrimitive.TriangleStrip, [0, 1, 3, 2]));

        Assert.Equal([0u, 1, 3, 3, 1, 2], s_Triangles);
    }

    [Fact]
    public void Triangles_SkipsDegenerateAndOutOfRange()
    {
        var s_Triangles = MeshPreview.Triangles(Subset(MeshPrimitive.TriangleList, [0, 1, 2, 2, 2, 3, 0, 1, 9]));

        Assert.Equal([0u, 1, 2], s_Triangles);
    }

    [Fact]
    public void Triangles_OtherPrimitivesAreNotDrawn() =>
        Assert.Empty(MeshPreview.Triangles(Subset(MeshPrimitive.LineList, [0, 1, 2, 3])));

    [Fact]
    public void SmoothNormals_FollowTheWinding()
    {
        // (p1 - p0) × (p2 - p0) = (1,0,0) × (1,0,1) = (0,-1,0): this winding faces down.
        var s_Normals = MeshPreview.SmoothNormals(s_Quad, [0, 1, 2, 0, 2, 3]);

        Assert.All(s_Normals, p_N => Assert.Equal(-Vector3.UnitY, p_N));
    }

    [Fact]
    public void Build_MakesShadedWireframeAndNormals_PerSubset()
    {
        var s_Previews = MeshPreview.Build(Lod(
            Subset(MeshPrimitive.TriangleList, [0, 1, 2, 0, 2, 3], [Vector3.UnitY, Vector3.UnitY, Vector3.UnitY, Vector3.UnitY]),
            Subset(MeshPrimitive.LineList, [0, 1])), MeshColorMode.PerSubset, 0.5f);

        var s_First = s_Previews[0];
        Assert.Equal(6, s_First.Shaded!.Indices.Length);
        Assert.Equal(MeshTopology.Lines, s_First.Wireframe!.Topology);
        Assert.Equal(10, s_First.Wireframe.Indices.Length); // 5 distinct edges: 4 sides + the diagonal
        Assert.Equal(new Vector3(0, 0.5f, 0), s_First.Normals!.Vertices[1].Position);
        Assert.Equal(MeshPreview.SubsetColor(0), s_First.Shaded.Vertices[0].Color);

        // Nothing drawable: no meshes, but the subset keeps its place.
        Assert.Equal(1, s_Previews[1].Index);
        Assert.Null(s_Previews[1].Shaded);
    }

    [Fact]
    public void Build_GreyMode_ComputesMissingNormals()
    {
        var s_Shaded = MeshPreview.Build(Lod(Subset(MeshPrimitive.TriangleList, [0, 2, 1])), MeshColorMode.Grey, 1).Single().Shaded!;

        Assert.Equal(Vector3.UnitY, s_Shaded.Vertices[0].Normal);
        Assert.Equal(new Vector3(0.7f), s_Shaded.Vertices[0].Color);
    }

    [Fact]
    public void Bounds_AndBox()
    {
        var s_Bounds = MeshPreview.Bounds(Lod(Subset(MeshPrimitive.TriangleList, [])))!.Value;
        Assert.Equal((Vector3.Zero, new Vector3(1, 0, 1)), s_Bounds);
        Assert.Null(MeshPreview.Bounds(Lod()));

        var s_Box = MeshPreview.Box(Vector3.Zero, Vector3.One);
        Assert.Equal(24, s_Box.Indices.Length);
        Assert.Equal(new BoundingBox(Vector3.Zero, Vector3.One), s_Box.Bounds);
    }

    [Fact]
    public void SubsetColors_AreStableAndDistinct()
    {
        Assert.Equal(MeshPreview.SubsetColor(3), MeshPreview.SubsetColor(3));
        Assert.Equal(8, Enumerable.Range(0, 8).Select(MeshPreview.SubsetColor).Distinct().Count());
    }
}
