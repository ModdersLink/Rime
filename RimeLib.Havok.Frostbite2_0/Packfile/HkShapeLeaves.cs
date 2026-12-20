using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Havok.Authoring;

namespace RimeLib.Havok.Frostbite2_0.Packfile;

/// <summary>
/// The collision leaves of the Havok 2010 object trees Rime writes: each convex shape with the placement its wrappers
/// give it, and each compressed mesh as one leaf. Game packfiles are read by HavokPhysicsData.GetShapes.
/// </summary>
public static class HkShapeLeaves
{
    /// <summary>Everything a leaf reads back with except where it lies in its packfile.</summary>
    public static string Describe(hkpCollisionShape p_Leaf) => string.Join(" ",
        p_Leaf.Kind, p_Leaf.Root, p_Leaf.UserData, p_Leaf.Material, p_Leaf.CollisionFilterInfo, p_Leaf.Radius, p_Leaf.CylinderRadius,
        p_Leaf.HalfExtents, p_Leaf.VertexA, p_Leaf.VertexB, p_Leaf.HasConnectivity,
        p_Leaf.Placement.Column0, p_Leaf.Placement.Column1, p_Leaf.Placement.Column2, p_Leaf.Placement.Translation,
        string.Join(",", p_Leaf.Vertices), string.Join(",", p_Leaf.Planes), string.Join(",", p_Leaf.Indices),
        string.Join(",", p_Leaf.Triangles));

    public static List<hkpCollisionShape> Leaves(HkRootLevelContainer p_Root)
    {
        var s_Container = p_Root.NamedVariants.Count == 1 && p_Root.NamedVariants[0].Variant is HavokPhysicsContainer s_Only
            ? s_Only
            : throw new NotSupportedException(
                $"A packfile with variants {string.Join(", ", p_Root.NamedVariants.Select(p_V => p_V.Name))} is not ordinary collision.");

        if (s_Container.Constraints.Count > 0)
            throw new NotSupportedException($"A physics container with {s_Container.Constraints.Count} constraints is not ordinary collision.");

        var s_Leaves = new List<hkpCollisionShape>();
        for (var s_Root = 0; s_Root < s_Container.Shapes.Count; ++s_Root)
            Visit(s_Container.Shapes[s_Root], hkpPlacement.Identity, 0, s_Root, s_Leaves);
        return s_Leaves;
    }

    private static Vector3 Xyz(Vector4 p_Value) => new(p_Value.X, p_Value.Y, p_Value.Z);

    public static void Visit(HkpShape p_Shape, hkpPlacement p_Placement, uint p_Filter, int p_Root, List<hkpCollisionShape> p_Leaves)
    {
        hkpCollisionShape Leaf(string p_Kind) => new()
        {
            Kind = p_Kind,
            Centre = p_Placement.Translation,
            Placement = p_Placement,
            Root = p_Root,
            UserData = (uint)p_Shape.UserData,
            CollisionFilterInfo = p_Filter,
            Radius = p_Shape is HkpConvexShape s_Convex ? s_Convex.Radius : 0,
        };

        switch (p_Shape)
        {
            case HkpMoppBvTreeShape s_Tree:
                Visit(s_Tree.Child ?? throw new InvalidDataException("A MOPP tree without a child."), p_Placement, p_Filter, p_Root, p_Leaves);
                return;

            case HkpListShape s_List:
                foreach (var s_Child in s_List.Children.Where(p_C => p_C.Shape != null))
                    Visit(s_Child.Shape!, p_Placement, s_Child.CollisionFilterInfo, p_Root, p_Leaves);
                return;

            case HkpConvexTranslateShape s_Translate:
                Visit(s_Translate.Child ?? throw new InvalidDataException("A translate shape without a child."),
                    p_Placement.Compose(hkpPlacement.FromTranslation(Xyz(s_Translate.Translation))), p_Filter, p_Root, p_Leaves);
                return;

            case HkpConvexTransformShape s_Transform:
                Visit(s_Transform.Child ?? throw new InvalidDataException("A transform shape without a child."),
                    p_Placement.Compose(new hkpPlacement(Xyz(s_Transform.Column0), Xyz(s_Transform.Column1), Xyz(s_Transform.Column2),
                        Xyz(s_Transform.Translation))), p_Filter, p_Root, p_Leaves);
                return;

            case HkpBoxShape s_Box:
            {
                var s_Leaf = Leaf("box");
                s_Leaf.HalfExtents = Xyz(s_Box.HalfExtents);
                p_Leaves.Add(s_Leaf);
                return;
            }

            case HkpSphereShape:
                p_Leaves.Add(Leaf("sphere"));
                return;

            case HkpCapsuleShape s_Capsule:
            {
                var s_Leaf = Leaf("capsule");
                s_Leaf.VertexA = Xyz(s_Capsule.VertexA);
                s_Leaf.VertexB = Xyz(s_Capsule.VertexB);
                p_Leaves.Add(s_Leaf);
                return;
            }

            case HkpCylinderShape s_Cylinder:
            {
                var s_Leaf = Leaf("cylinder");
                s_Leaf.CylinderRadius = s_Cylinder.CylinderRadius;
                s_Leaf.VertexA = Xyz(s_Cylinder.VertexA);
                s_Leaf.VertexB = Xyz(s_Cylinder.VertexB);
                p_Leaves.Add(s_Leaf);
                return;
            }

            case HkpConvexVerticesShape s_Hull:
            {
                var s_Leaf = Leaf("convex");
                s_Leaf.HasConnectivity = s_Hull.Connectivity != null;
                s_Leaf.Planes.AddRange(s_Hull.PlaneEquations);
                foreach (var s_Four in s_Hull.RotatedVertices)
                {
                    for (var i = 0; i < 4 && s_Leaf.Vertices.Count < s_Hull.VertexCount; ++i)
                        s_Leaf.Vertices.Add(new Vector3(s_Four.X[i], s_Four.Y[i], s_Four.Z[i]));
                }

                p_Leaves.Add(s_Leaf);
                return;
            }

            case HkpCompressedMeshShape s_Mesh:
                p_Leaves.Add(Mesh(s_Mesh, Leaf("mesh")));
                return;

            default:
                throw new NotSupportedException($"Collision readback does not cover {p_Shape.ClassName}.");
        }
    }

    /// <summary>
    /// A compressed mesh as one leaf: the big triangles first, over the big vertices, then each chunk's triangles over
    /// its own vertices, appended. Triangles holds each triangle's user data and material. Degenerate triangles are
    /// skipped as getNextKey skips them.
    /// </summary>
    private static hkpCollisionShape Mesh(HkpCompressedMeshShape p_Mesh, hkpCollisionShape p_Leaf)
    {
        if (p_Mesh.ConvexPieces.Count > 0 || p_Mesh.Transforms.Count > 0 || p_Mesh.BigTriangles.Any(p_T => p_T.TransformIndex != 0xFFFF) ||
            p_Mesh.Chunks.Any(p_C => p_C.TransformIndex != 0xFFFF || p_C.Reference != 0xFFFF))
            throw new NotSupportedException("Collision readback does not cover compressed mesh convex pieces, transforms or chunk references.");

        if (p_Mesh.NamedMaterials.Count > 0 || p_Mesh.DefaultCollisionFilterInfo != 0)
            throw new NotSupportedException("Collision readback does not cover compressed mesh named materials or a default filter other than 0.");

        if (p_Mesh.Chunks.Count > 0 && p_Mesh.MaterialType != 1)
            throw new NotSupportedException($"Collision readback covers chunk material type 1 only, not {p_Mesh.MaterialType}.");

        p_Leaf.Radius = p_Mesh.Radius;
        void Add(IReadOnlyList<int> p_Corners, int p_First, ulong p_UserData, uint p_Material)
        {
            var v = p_Leaf.Vertices;
            if (Collider.IsDegenerate(v[p_First + p_Corners[0]], v[p_First + p_Corners[1]], v[p_First + p_Corners[2]]))
                return;

            p_Leaf.Indices.AddRange(p_Corners.Select(p_C => p_First + p_C));
            p_Leaf.Triangles.Add(((uint)p_UserData, p_Material));
        }

        p_Leaf.Vertices.AddRange(p_Mesh.BigVertices.Select(Xyz));
        foreach (var s_Triangle in p_Mesh.BigTriangles)
            Add([s_Triangle.A, s_Triangle.B, s_Triangle.C], 0, s_Triangle.UserData, s_Triangle.Material);

        for (var i = 0; i < p_Mesh.Chunks.Count; ++i)
        {
            var s_Chunk = p_Mesh.Chunks[i];
            var s_First = p_Leaf.Vertices.Count;
            for (var v = 0; v + 2 < s_Chunk.Vertices.Count; v += 3)
                p_Leaf.Vertices.Add(Xyz(s_Chunk.Offset) + new Vector3(s_Chunk.Vertices[v], s_Chunk.Vertices[v + 1], s_Chunk.Vertices[v + 2]) * p_Mesh.Error);

            var s_Count = p_Leaf.Vertices.Count - s_First;
            for (var s_Index = NextIndex(s_Chunk, -1, out var s_Winding); s_Index != -1; s_Index = NextIndex(s_Chunk, s_Index, out s_Winding))
            {
                if (s_Index + 2 >= s_Chunk.Indices.Count || s_Index > p_Mesh.IndexMask)
                    throw new InvalidDataException($"Compressed mesh chunk {i} has a triangle at index {s_Index} past its {s_Chunk.Indices.Count} indices or key space.");

                // An odd step into a strip turns the triangle around, as getChildShape does.
                int[] s_Corners = s_Winding == 0
                    ? [s_Chunk.Indices[s_Index], s_Chunk.Indices[s_Index + 1], s_Chunk.Indices[s_Index + 2]]
                    : [s_Chunk.Indices[s_Index + 2], s_Chunk.Indices[s_Index + 1], s_Chunk.Indices[s_Index]];
                if (s_Corners.Any(p_C => p_C >= s_Count))
                    throw new InvalidDataException($"Compressed mesh chunk {i} indexes past its {s_Count} vertices.");

                Add(s_Corners, s_First, s_Chunk.UserData, s_Chunk.MaterialInfo);
            }
        }

        return p_Leaf;
    }

    /// <summary>
    /// Chunk::getNextIndex: the start of the triangle after <paramref name="p_Index"/>, or -1 after the last. Each strip
    /// of length L starts L - 2 triangles, odd steps into it wound the other way, and the indices after the strips are
    /// separate triangles of three.
    /// </summary>
    private static int NextIndex(HkpCompressedMeshShape.Chunk p_Chunk, int p_Index, out int p_Winding)
    {
        p_Winding = 0;
        if (p_Index < 0)
            return p_Chunk.Indices.Count > 0 ? 0 : -1;

        var s_Index = p_Index + 1;
        var s_Strip = 0;
        var s_Start = 0;
        var s_End = 0;
        var s_StripCount = p_Chunk.StripLengths.Count;
        if (s_StripCount > 0)
        {
            s_End = p_Chunk.StripLengths[0];
            while (s_Index >= s_End)
            {
                if (++s_Strip >= s_StripCount)
                    break;

                s_Start = s_End;
                s_End += p_Chunk.StripLengths[s_Strip];
            }
        }

        if (s_Strip >= s_StripCount)
        {
            while ((s_Index - s_End) % 3 != 0)
                ++s_Index;
        }
        else if (s_Index >= s_End - 2)
        {
            s_Index = s_End;
        }
        else
        {
            p_Winding = (s_Index - s_Start) & 1;
        }

        return s_Index >= p_Chunk.Indices.Count ? -1 : s_Index;
    }
}
