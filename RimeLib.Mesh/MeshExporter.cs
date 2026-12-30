using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Content.Mounting;
using RimeLib.Mesh.Sets;
using SharpGLTF.Geometry;
using SharpGLTF.Geometry.VertexTypes;
using SharpGLTF.Materials;
using SharpGLTF.Scenes;
using ModelRoot = SharpGLTF.Schema2.ModelRoot;
using SharpGLTF.Transforms;

namespace RimeLib.Mesh;

/// <summary>
/// A joint of a glTF skin. <see cref="Bind"/> is its transform in the space of the mesh when the mesh is at rest and
/// <see cref="Pose"/> its transform relative to the parent joint. Parents come before their children.
/// </summary>
public sealed record SkinJoint(string Name, int Parent, Matrix4x4 Bind, AffineTransform Pose);

/// <summary>A skinned mesh. <see cref="Joints"/> gives the skin joint of each joint of the mesh's own skeleton.</summary>
public sealed record SkinnedMesh(string Name, MeshLodData Lod, IReadOnlyList<int> Joints);

/// <summary>Turns decoded MeshSet subsets into glTF meshes with a debug color per subset.</summary>
public static class MeshExporter
{
    public static ModelRoot ToModel(IEnumerable<MeshBuilder<VertexPosition, VertexTexture1>> p_Meshes)
    {
        var s_Scene = new SceneBuilder();
        foreach (var s_Mesh in p_Meshes)
            s_Scene.AddRigidMesh(s_Mesh, AffineTransform.Identity);

        return s_Scene.ToGltf2();
    }

    /// <summary>The meshes of the first LOD. None when the MeshSet has no LOD or that LOD's data is not mounted.</summary>
    public static List<MeshBuilder<VertexPosition, VertexTexture1>> Meshes(MeshSetModel p_Model, IEngineMounter p_Mounter) =>
        FirstLod(p_Model, p_Mounter) is { } s_Lod ? Meshes(s_Lod) : [];

    /// <summary>
    /// One mesh per subset that the game draws: opaque, transparent and decal ones. Depth-only subsets are left out,
    /// they repeat geometry of the others.
    /// </summary>
    public static List<MeshBuilder<VertexPosition, VertexTexture1>> Meshes(MeshLodData p_Lod) =>
        p_Lod.Subsets.Where(p_Subset => !p_Subset.IsDepthOnly)
            .Select(p_Subset => Subset($"{p_Lod.ShortName}_Lod{p_Lod.Index}_{p_Subset.MaterialName}", p_Subset)).ToList();

    /// <summary>The geometry of the first LOD. None when the MeshSet has no LOD or that LOD's data is not mounted.</summary>
    public static MeshLodData? FirstLod(MeshSetModel p_Model, IEngineMounter p_Mounter) => Lod(p_Model, p_Mounter, 0);

    /// <summary>The geometry of a LOD. None when the MeshSet has no LOD or that LOD's data is not mounted.</summary>
    public static MeshLodData? Lod(MeshSetModel p_Model, IEngineMounter p_Mounter, int p_Index)
    {
        if (p_Model.Lods.Count == 0)
            return null;

        var (s_Lods, _) = MeshGeometry.Decode(p_Model with { Lods = [p_Model.Lods[p_Index]] }, _ => MeshBuffers.LodData(p_Mounter, p_Model, p_Index));
        return s_Lods[0].IsMissing ? null : s_Lods[0];
    }

    /// <summary>Meshes on one skeleton, posed, with every subset that the game draws in its own mesh.</summary>
    public static ModelRoot ToSkinnedModel(IReadOnlyList<SkinJoint> p_Joints, IEnumerable<SkinnedMesh> p_Meshes)
    {
        var s_Scene = new SceneBuilder();
        var s_Nodes = new List<NodeBuilder>();

        foreach (var s_Joint in p_Joints)
        {
            var s_Node = s_Joint.Parent < 0 ? new NodeBuilder(s_Joint.Name) : s_Nodes[s_Joint.Parent].CreateNode(s_Joint.Name);
            s_Node.LocalTransform = s_Joint.Pose;
            s_Nodes.Add(s_Node);
        }

        var s_Skin = s_Nodes.Select((p_Node, i) =>
        {
            Matrix4x4.Invert(p_Joints[i].Bind, out var s_InverseBind);
            return (p_Node, s_InverseBind);
        }).ToArray();

        foreach (var s_Mesh in p_Meshes)
        {
            var s_Builder = new MeshBuilder<VertexPositionNormal, VertexTexture1, VertexJoints4>(s_Mesh.Name);

            foreach (var s_Subset in s_Mesh.Lod.Subsets.Where(p_Subset => !p_Subset.IsDepthOnly))
                AddSkinnedSubset(s_Builder, s_Mesh, s_Subset);

            s_Scene.AddSkinnedMesh(s_Builder, s_Skin);
        }

        return s_Scene.ToGltf2();
    }

    private static void AddSkinnedSubset(MeshBuilder<VertexPositionNormal, VertexTexture1, VertexJoints4> p_Builder, SkinnedMesh p_Mesh, MeshSubsetData p_Subset)
    {
        if (p_Subset.Primitive != MeshPrimitive.TriangleList)
            throw new NotSupportedException($"exporting {p_Subset.Primitive} subsets");

        if (p_Subset.BoneIndices is not { } s_Bones || p_Subset.BoneWeights is not { } s_Weights)
            throw new InvalidDataException($"{p_Mesh.Name} has a subset without bone weights: {p_Subset.MaterialName}");

        var s_Primitive = p_Builder.UsePrimitive(new MaterialBuilder(p_Subset.MaterialName).WithMetallicRoughnessShader());
        var s_Positions = p_Subset.Positions;
        var s_Normals = p_Subset.Normals;
        var s_TexCoords = p_Subset.TexCoords(0);

        VertexBuilder<VertexPositionNormal, VertexTexture1, VertexJoints4> Vertex(uint p_Index)
        {
            var i = (int)p_Index;
            var s_Influences = Enumerable.Range(0, 4)
                .Select(p_Slot => (Bone: s_Bones[i * 4 + p_Slot], Weight: s_Weights[i][p_Slot]))
                .Where(p_Influence => p_Influence.Weight > 0)
                .Select(p_Influence => (p_Mesh.Joints[p_Influence.Bone], p_Influence.Weight))
                .ToArray();

            return new(new VertexPositionNormal(s_Positions[i], s_Normals?[i] ?? Vector3.UnitY),
                new VertexTexture1(s_TexCoords?[i] ?? Vector2.Zero), new VertexJoints4(s_Influences));
        }

        for (var i = 0; i + 2 < p_Subset.Indices.Length; i += 3)
            s_Primitive.AddTriangle(Vertex(p_Subset.Indices[i]), Vertex(p_Subset.Indices[i + 1]), Vertex(p_Subset.Indices[i + 2]));
    }

    /// <summary>
    /// A composite mesh with a node for each of its parts that <paramref name="p_Places"/> has a place for, named part_ and the
    /// number of the part. The vertices of a part are in its own space.
    /// </summary>
    public static ModelRoot ToPartsModel(MeshLodData p_Lod, IReadOnlyDictionary<int, Matrix4x4> p_Places)
    {
        var s_Parts = new SortedDictionary<int, MeshBuilder<VertexPositionNormal, VertexTexture1>>();

        foreach (var s_Subset in p_Lod.Subsets.Where(p_Subset => !p_Subset.IsDepthOnly))
        {
            if (s_Subset.Primitive != MeshPrimitive.TriangleList)
                throw new NotSupportedException($"exporting {s_Subset.Primitive} subsets");

            if (s_Subset.BoneIndices is not { } s_Numbers)
                throw new InvalidDataException($"a subset without part numbers: {s_Subset.MaterialName}");

            var s_Material = new MaterialBuilder(s_Subset.MaterialName).WithMetallicRoughnessShader();
            var s_Positions = s_Subset.Positions;
            var s_Normals = s_Subset.Normals;
            var s_TexCoords = s_Subset.TexCoords(0);

            VertexBuilder<VertexPositionNormal, VertexTexture1, VertexEmpty> Vertex(uint i) =>
                new(new VertexPositionNormal(s_Positions[i], s_Normals?[i] ?? Vector3.UnitY), new VertexTexture1(s_TexCoords?[i] ?? Vector2.Zero));

            for (var i = 0; i + 2 < s_Subset.Indices.Length; i += 3)
            {
                var s_Number = s_Numbers[s_Subset.Indices[i] * 4];
                if (!p_Places.ContainsKey(s_Number))
                    continue;

                if (!s_Parts.TryGetValue(s_Number, out var s_Part))
                    s_Parts[s_Number] = s_Part = new MeshBuilder<VertexPositionNormal, VertexTexture1>($"part_{s_Number}");
                s_Part.UsePrimitive(s_Material).AddTriangle(Vertex(s_Subset.Indices[i]), Vertex(s_Subset.Indices[i + 1]), Vertex(s_Subset.Indices[i + 2]));
            }
        }

        var s_Scene = new SceneBuilder();
        foreach (var (s_Number, s_Part) in s_Parts)
            s_Scene.AddRigidMesh(s_Part, new NodeBuilder(s_Part.Name) { LocalTransform = p_Places[s_Number] });

        return s_Scene.ToGltf2();
    }

    /// <summary>
    /// The subset's triangles in index order, with positions and the first texture coordinates where
    /// it has them. A subset without positions has no triangles.
    /// </summary>
    private static MeshBuilder<VertexPosition, VertexTexture1> Subset(string p_Name, MeshSubsetData p_Subset)
    {
        if (p_Subset.Primitive != MeshPrimitive.TriangleList)
            throw new NotSupportedException($"exporting {p_Subset.Primitive} subsets");

        var s_Color = new Vector4(Random.Shared.NextSingle(), Random.Shared.NextSingle(), Random.Shared.NextSingle(), 1.0f);
        var s_Material = new MaterialBuilder(p_Subset.MaterialName)
            .WithMetallicRoughnessShader()
            .WithChannelParam(KnownChannel.BaseColor, KnownProperty.RGBA, s_Color);

        var s_Mesh = new MeshBuilder<VertexPosition, VertexTexture1>(p_Name);
        var s_Primitive = s_Mesh.UsePrimitive(s_Material);

        if (!p_Subset.Attributes.TryGetValue(VertexUsage.Pos, out var s_Positions))
            return s_Mesh;

        p_Subset.Attributes.TryGetValue(VertexUsage.TexCoord0, out var s_TexCoords);

        var s_Indices = p_Subset.Indices;
        for (var i = 0; i + 2 < s_Indices.Length; i += 3)
        {
            var s_First = Vertex(s_Positions, s_TexCoords, s_Indices[i]);
            var s_Second = Vertex(s_Positions, s_TexCoords, s_Indices[i + 1]);
            var s_Third = Vertex(s_Positions, s_TexCoords, s_Indices[i + 2]);
            s_Primitive.AddTriangle(s_First, s_Second, s_Third);
        }

        return s_Mesh;
    }

    private static (VertexPosition, VertexTexture1) Vertex(Vector4[] p_Positions, Vector4[]? p_TexCoords, uint p_Index)
    {
        if (p_Index >= p_Positions.Length)
            throw new InvalidDataException($"index {p_Index} of a subset with {p_Positions.Length} vertices");

        var s_Position = new VertexPosition(p_Positions[p_Index].X, p_Positions[p_Index].Y, p_Positions[p_Index].Z);
        var s_TexCoord = p_TexCoords is null
            ? default
            : new VertexTexture1(new Vector2(p_TexCoords[p_Index].X, p_TexCoords[p_Index].Y));
        return (s_Position, s_TexCoord);
    }
}
