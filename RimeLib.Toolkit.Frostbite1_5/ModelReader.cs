using System.Numerics;
using System.Text.RegularExpressions;
using RimeLib.Content.Frostbite;
using RimeLib.Havok;
using RimeLib.Havok.Frostbite1_5;
using RimeLib.Math;
using RimeLib.Mesh.Frostbite1_5;
using RimeLib.Serialization.Frostbite1_5;
using RimeLib.Shader.Frostbite1_5;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>The collision of a member of a model group, which is with the group's.</summary>
/// <param name="FirstPart">The number of the first part of the first instance of the member.</param>
/// <param name="PartCount">The parts of an instance. A body may have shapes of more, e.g. of the leaves of a tree, which nothing collides with.</param>
public sealed record GroupBody(PhysicsFile File, PhysicsBody Body, int FirstPart, int PartCount);

/// <summary>
/// The models the blueprints of a Frostbite 1.5 level place, with the pieces that only a damaged one shows.
/// </summary>
public sealed partial class ModelReader(GameContent p_Content, ShaderDatabase p_Shaders, MaterialReader p_MaterialReader)
{
    /// <summary>Subsets that only fill the depth buffer. The target derives its own from the ones that are seen.</summary>
    private const string c_DepthOnly = "zonly";

    /// <summary>The path of the scene that a part comes from, up to its LOD.</summary>
    [GeneratedRegex(@"^.*lod\d+\||^.*\|", RegexOptions.IgnoreCase)]
    private static partial Regex PartPath { get; }

    /// <param name="p_Mesh">The mesh's partition, which has the name of its mesh set.</param>
    /// <param name="p_ShaderSet">The shaders to draw the mesh with instead of its own, by the id of their asset.</param>
    /// <returns>None when the mesh is not in the game or nothing of it is seen.</returns>
    public ImportedModel? Read(string p_Name, DbxInstance? p_Blueprint, string p_Mesh, string? p_ShaderSet, DbxInstance? p_Physics, GroupBody? p_Group)
    {
        if (p_Content.Resource(p_Mesh) is not var (s_Data, s_Type) || Kind(s_Type) is not { } s_Kind)
            return null;

        var s_Asset = p_Content.Follow(p_Physics, "Asset");
        var s_Pieces = new ModelPieces(p_Content, p_Blueprint, s_Asset);
        var s_Set = new MeshSetFile(s_Data, s_Kind);
        var s_Materials = new List<ImportedMaterial>();
        var s_Lods = new List<IReadOnlyList<ImportedSubset>>();
        var s_HasShadow = false;
        for (var i = 0; i < s_Set.Lods.Count; i++)
        {
            if (p_Content.Resource(MeshSetFile.DataName(p_Mesh, i)) is not var (s_LodData, _))
                break;

            // Palms have a last LOD of a bare trunk with a few cards, which only throws the shadow. The one before is seen at any distance.
            var s_File = new MeshDataFile(s_LodData);
            if (i == 0)
                s_HasShadow = HasShadow(s_Set.Lods[i], s_File, p_ShaderSet);
            else if (!s_HasShadow && HasShadow(s_Set.Lods[i], s_File, p_ShaderSet))
                break;

            var s_Subsets = ReadLod(p_Mesh, i, s_Set.Lods[i], s_File, p_ShaderSet, s_Pieces, s_Materials);
            if (s_Subsets.Count == 0)
                break;
            s_Lods.Add(s_Subsets);
        }

        if (s_Lods.Count == 0)
            return null;
        var s_Collision = p_Group == null ? Collision(s_Asset, s_Pieces) : Collision(p_Group, s_Pieces);
        return new ImportedModel(p_Name, s_Materials, s_Lods, s_Collision, s_Pieces.Pieces, s_Pieces.Destruction);
    }

    private static MeshSetKind? Kind(ResourceType p_Type) => p_Type switch
    {
        ResourceType.RigidMeshSet => MeshSetKind.Rigid,
        ResourceType.CompositeMeshSet => MeshSetKind.Composite,
        ResourceType.SkinnedMeshSet => MeshSetKind.Skinned,
        ResourceType.TreeMeshSet => MeshSetKind.Tree,
        _ => null,
    };

    private static MeshVariation? Variation(MeshSetLod p_Lod, string? p_ShaderSet) =>
        p_Lod.Variations.FirstOrDefault(p_V => p_ShaderSet != null && p_V.Id.EndsWith("/" + p_ShaderSet, StringComparison.OrdinalIgnoreCase)) ?? p_Lod.Variations.FirstOrDefault();

    private static string Shader(MeshVariation? p_Variation, MeshDataSubset p_Subset, int p_Index) =>
        p_Variation != null && p_Index < p_Variation.Shaders.Count ? p_Variation.Shaders[p_Index] : p_Subset.Name;

    private static bool IsDrawn(MeshDataSubset p_Subset) =>
        p_Subset.TriangleCount > 0 && p_Subset.VertexCount > 0 && !p_Subset.Name.Contains(c_DepthOnly, StringComparison.OrdinalIgnoreCase);

    /// <summary>Whether a LOD has cards that throw the shadow in place of what is seen.</summary>
    private static bool HasShadow(MeshSetLod p_Lod, MeshDataFile p_Data, string? p_ShaderSet) =>
        p_Data.Subsets.Index().Any(p_S => IsDrawn(p_S.Item) && MaterialReader.IsShadow(Shader(Variation(p_Lod, p_ShaderSet), p_S.Item, p_S.Index)));

    private List<ImportedSubset> ReadLod(string p_Mesh, int p_Index, MeshSetLod p_Lod, MeshDataFile p_Data, string? p_ShaderSet, ModelPieces p_Pieces, List<ImportedMaterial> p_Materials)
    {
        var s_Variation = Variation(p_Lod, p_ShaderSet);
        var s_Result = new List<ImportedSubset>();

        for (var i = 0; i < p_Data.Subsets.Count; i++)
        {
            var s_Subset = p_Data.Subsets[i];
            if (!IsDrawn(s_Subset))
                continue;

            var s_Shader = Shader(s_Variation, s_Subset, i);
            var s_Passes = p_Shaders.Passes($"{p_Mesh}/{s_Shader}").ToList();
            var s_Layout = s_Passes.Select(p_Pass => p_Pass.Layout).FirstOrDefault(p_L => p_L?.Stride == s_Subset.Stride);
            var s_Geometry = p_Data.Read(s_Subset, s_Layout == null ? null : Layout(s_Layout));
            var s_Surface = s_Layout == null ? null : new SurfaceGeometry(s_Geometry.Positions,
                TexCoordSets(s_Layout).Zip(s_Geometry.TexCoordSets, (p_Set, p_Values) => (p_Set.Offset, p_Set.IsHalf, p_Values)).ToList(), s_Geometry.Indices, p_Index);
            if (p_MaterialReader.Read(s_Shader, s_Passes, s_Surface) is not var (s_Material, s_TexCoords, s_Cover) || s_Geometry.TexCoordSets.Count == 0)
                continue;

            var s_Index = p_Materials.FindIndex(p_M => p_M == s_Material);
            if (s_Index < 0)
            {
                s_Index = p_Materials.Count;
                p_Materials.Add(s_Material);
            }

            s_Result.AddRange(Place(s_Geometry, p_Lod.Parts, p_Pieces, s_Index, TexCoords(s_Geometry, s_Layout, s_TexCoords),
                s_Cover is { } s_Map ? TexCoords(s_Geometry, s_Layout, s_Map) : null));
        }

        return s_Result;
    }

    private static MeshVertexLayout Layout(GeometryLayout p_Layout)
    {
        const byte c_Half4 = 8, c_Half3 = 7, c_Bytes = 12, c_BoneIndices = 2;
        int Offset(Func<GeometryElement, bool> p_Test) => p_Layout.Elements.Where(p_Test).Select(p_E => (int)p_E.Offset).DefaultIfEmpty(-1).First();

        return new MeshVertexLayout(
            p_Layout.Elements.Any(p_E => p_E is { Usage: GeometryElement.Position, Format: c_Half3 or c_Half4 }),
            Offset(p_E => p_E is { Usage: GeometryElement.Normal, Format: c_Half3 or c_Half4 }),
            Offset(p_E => p_E is { Usage: c_BoneIndices, Format: c_Bytes }),
            TexCoordSets(p_Layout));
    }

    /// <summary>Each pair of numbers for the shaders. Those of four, which mostly say how light the vertex is, come last as two pairs.</summary>
    internal static List<(int Offset, bool IsHalf)> TexCoordSets(GeometryLayout p_Layout)
    {
        const byte c_Half2 = 6, c_Half4 = 8, c_Float2 = 2;
        const int c_PairSize = 4;
        IEnumerable<GeometryElement> Generic(params byte[] p_Formats) => p_Layout.Elements.Where(p_E => p_E.Usage == GeometryElement.Generic && p_Formats.Contains(p_E.Format));
        return Generic(c_Half2, c_Float2).Select(p_E => ((int)p_E.Offset, p_E.Format == c_Half2))
            .Concat(Generic(c_Half4).SelectMany(p_E => new[] { ((int)p_E.Offset, true), (p_E.Offset + c_PairSize, true) })).ToList();
    }

    /// <summary>The texture coordinates of all vertices for a texture.</summary>
    private static Vector2[] TexCoords(MeshSubsetGeometry p_Geometry, GeometryLayout? p_Layout, TexCoordMap p_Map)
    {
        const float c_Far = 1000;
        var s_Values = p_Geometry.TexCoordSets[System.Math.Clamp(TexCoordSet(p_Layout, p_Map.Offset), 0, p_Geometry.TexCoordSets.Count - 1)];
        // Some meshes were exported without the set that their shader reads.
        if (p_Geometry.TexCoords is { } s_Spread && s_Values.Any(p_V => MathF.Abs(p_V.X) + MathF.Abs(p_V.Y) is not < c_Far))
            s_Values = s_Spread;
        return s_Values.Select(p_V => float.IsFinite(p_V.X + p_V.Y) ? StableMath.Transform(p_V, p_Map.Transform) : Vector2.Zero).ToArray();
    }

    /// <summary>Which set of texture coordinates is at the offset. An element may hold two of them.</summary>
    private static int TexCoordSet(GeometryLayout? p_Layout, int p_Offset) => p_Layout == null ? 0 : TexCoordSets(p_Layout).FindIndex(p_Set => p_Set.Offset == p_Offset);

    private static int Part(MeshSubsetGeometry p_Geometry, IReadOnlyList<MeshSetPart> p_Parts, int p_Vertex) =>
        p_Geometry.Parts is { } s_Parts && s_Parts[p_Vertex] < p_Parts.Count ? s_Parts[p_Vertex] : -1;

    /// <summary>The triangles of each piece, each vertex put where its part has it.</summary>
    private static IEnumerable<ImportedSubset> Place(MeshSubsetGeometry p_Geometry, IReadOnlyList<MeshSetPart> p_Parts, ModelPieces p_Pieces, int p_Material, Vector2[] p_TexCoords, Vector2[]? p_Cover)
    {
        var s_Pieces = p_Parts.Select(p_Part => p_Pieces.Of(PartName(p_Part.Name))).ToArray();
        return Enumerable.Range(0, p_Geometry.Indices.Length / 3)
            .GroupBy(p_I => Part(p_Geometry, p_Parts, p_Geometry.Indices[3 * p_I]) is >= 0 and var s_Part ? s_Pieces[s_Part] : p_Pieces.Of((string?)null))
            .Select(p_Piece => Place(p_Geometry, p_Parts, p_Piece.ToList(), p_Material, p_TexCoords, p_Cover) is { } s_Subset ? s_Subset with { Piece = p_Piece.Key } : null).OfType<ImportedSubset>();
    }

    private static ImportedSubset? Place(MeshSubsetGeometry p_Geometry, IReadOnlyList<MeshSetPart> p_Parts, List<int> p_Triangles, int p_Material, Vector2[] p_TexCoords, Vector2[]? p_Cover)
    {
        var s_Vertices = new Dictionary<int, int>();
        var s_Indices = new List<int>();
        foreach (var i in p_Triangles)
        {
            var s_Corners = p_Geometry.Indices.AsSpan(3 * i, 3);
            var (a, b, c) = (p_Geometry.Positions[s_Corners[0]], p_Geometry.Positions[s_Corners[1]], p_Geometry.Positions[s_Corners[2]]);
            if (Vector3.Cross(b - a, c - a).LengthSquared() == 0)
                continue;

            foreach (var s_Corner in s_Corners)
            {
                if (!s_Vertices.TryGetValue(s_Corner, out var s_Vertex))
                    s_Vertices.Add(s_Corner, s_Vertex = s_Vertices.Count);
                s_Indices.Add(s_Vertex);
            }
        }

        if (s_Indices.Count == 0)
            return null;

        var s_Positions = new Vector3[s_Vertices.Count];
        var s_Normals = new Vector3[s_Vertices.Count];
        foreach (var (s_From, s_To) in s_Vertices)
        {
            var s_Transform = Part(p_Geometry, p_Parts, s_From) is >= 0 and var s_Part ? p_Parts[s_Part].Transform : Matrix4x4.Identity;
            s_Positions[s_To] = StableMath.Transform(p_Geometry.Positions[s_From], s_Transform);
            if (p_Geometry.Normals is { } s_Source)
                s_Normals[s_To] = StableMath.TransformNormal(s_Source[s_From], s_Transform);
        }

        Repair(s_Positions, s_Normals, s_Indices);
        Vector2[] Taken(Vector2[] p_Values)
        {
            var s_Result = new Vector2[s_Vertices.Count];
            foreach (var (s_From, s_To) in s_Vertices)
                s_Result[s_To] = p_Values[s_From];
            return s_Result;
        }

        return new ImportedSubset(p_Material, s_Positions, s_Normals, Taken(p_TexCoords), s_Indices.ToArray(), Cover: p_Cover == null ? null : Taken(p_Cover));
    }

    /// <summary>Gives every vertex a unit normal, those without one that of their triangles.</summary>
    private static void Repair(Vector3[] p_Positions, Vector3[] p_Normals, List<int> p_Indices)
    {
        const float c_Short = 1e-4f;
        var s_Sums = new Lazy<Vector3[]>(() =>
        {
            var s_Result = new Vector3[p_Positions.Length];
            for (var i = 0; i < p_Indices.Count; i += 3)
            {
                var (a, b, c) = (p_Indices[i], p_Indices[i + 1], p_Indices[i + 2]);
                var s_Normal = Vector3.Cross(p_Positions[b] - p_Positions[a], p_Positions[c] - p_Positions[a]);
                (s_Result[a], s_Result[b], s_Result[c]) = (s_Result[a] + s_Normal, s_Result[b] + s_Normal, s_Result[c] + s_Normal);
            }

            return s_Result;
        });

        for (var i = 0; i < p_Normals.Length; i++)
        {
            if (!(p_Normals[i].LengthSquared() > c_Short))
                p_Normals[i] = s_Sums.Value[i].LengthSquared() > 0 ? s_Sums.Value[i] : Vector3.UnitY;
            p_Normals[i] = Vector3.Normalize(p_Normals[i]);
        }
    }

    /// <summary>The shapes of the body that the world collides with.</summary>
    private List<hkpCollisionShape> Collision(DbxInstance? p_Asset, ModelPieces p_Pieces)
    {
        if (p_Asset == null || p_Content.Resource(p_Asset.Text("Name")) is not (var s_Data, ResourceType.HavokPhysicsData))
            return [];

        var s_File = new PhysicsFile(s_Data);
        return s_File.Bodies.Where(p_Body => p_Body.Name == PhysicsFile.Hull).SelectMany(p_Body => p_Body.Shapes)
            .Select(p_Shape => Shape(s_File, p_Shape, p_Shape.Part < s_File.PartHashes.Count ? s_File.PartHashes[p_Shape.Part] : null, p_Pieces)).ToList();
    }

    private static List<hkpCollisionShape> Collision(GroupBody p_Group, ModelPieces p_Pieces) => p_Group.Body.Shapes.Where(p_Shape => p_Shape.Part < p_Group.PartCount)
        .Select(p_Shape => Shape(p_Group.File, p_Shape, p_Group.File.PartHashes[p_Group.FirstPart + p_Shape.Part], p_Pieces)).ToList();

    private static hkpCollisionShape Shape(PhysicsFile p_File, PhysicsShape p_Shape, uint? p_Part, ModelPieces p_Pieces)
    {
        p_Shape.Shape.UserData = (uint)p_Pieces.Of(p_Part);
        p_Shape.Shape.Material = (uint)(p_Shape.Material >= 0 && p_Shape.Material < p_File.Materials.Count ? Surfaces.Of(p_File.Materials[p_Shape.Material]) ?? SurfaceKind.Unknown : SurfaceKind.Unknown);
        return p_Shape.Shape;
    }

    private static string PartName(string p_Name) => PartPath.Replace(p_Name, "").ToLowerInvariant();
}
