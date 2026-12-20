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

    /// <summary>One mesh per opaque subset of the first LOD. None when the MeshSet has no LOD or that LOD's data is not mounted.</summary>
    public static List<MeshBuilder<VertexPosition, VertexTexture1>> Meshes(MeshSetModel p_Model, IEngineMounter p_Mounter)
    {
        if (p_Model.Lods.Count == 0)
            return [];

        var s_Lod = p_Model.Lods[0];
        var (s_Lods, _) = MeshGeometry.Decode(p_Model with { Lods = [s_Lod] }, _ => MeshBuffers.LodData(p_Mounter, p_Model, 0));
        if (s_Lods[0].IsMissing)
            return [];

        return s_Lod.CategorySubsetIndices[0].Select(i => Subset($"Opaque_{s_Lod.ShortName}_Lod0", s_Lods[0].Subsets[i])).ToList();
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
