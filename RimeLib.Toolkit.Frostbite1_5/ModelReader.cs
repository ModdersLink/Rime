using System.Numerics;
using System.Text.RegularExpressions;
using RimeLib.Content.Frostbite;
using RimeLib.Havok;
using RimeLib.Havok.Frostbite1_5;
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
/// The models the blueprints of a Frostbite 1.5 level place, as they stand before anything is destroyed: the parts that only a
/// damaged model shows are left out.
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

        var s_Hidden = HiddenParts(p_Blueprint);
        var s_Set = new MeshSetFile(s_Data, s_Kind);
        var s_Materials = new List<ImportedMaterial>();
        var s_Lods = new List<IReadOnlyList<ImportedSubset>>();
        for (var i = 0; i < s_Set.Lods.Count; i++)
        {
            if (p_Content.Resource(MeshSetFile.DataName(p_Mesh, i)) is not var (s_LodData, _))
                break;

            var s_Subsets = ReadLod(p_Mesh, s_Set.Lods[i], new MeshDataFile(s_LodData), p_ShaderSet, s_Hidden, s_Materials);
            if (s_Subsets.Count == 0)
                break;
            s_Lods.Add(s_Subsets);
        }

        return s_Lods.Count == 0 ? null : new ImportedModel(p_Name, s_Materials, s_Lods, p_Group == null ? Collision(p_Physics, s_Hidden) : Collision(p_Group, s_Hidden));
    }

    private static MeshSetKind? Kind(ResourceType p_Type) => p_Type switch
    {
        ResourceType.RigidMeshSet => MeshSetKind.Rigid,
        ResourceType.CompositeMeshSet => MeshSetKind.Composite,
        ResourceType.SkinnedMeshSet => MeshSetKind.Skinned,
        ResourceType.TreeMeshSet => MeshSetKind.Tree,
        _ => null,
    };

    private List<ImportedSubset> ReadLod(string p_Mesh, MeshSetLod p_Lod, MeshDataFile p_Data, string? p_ShaderSet, HashSet<string> p_Hidden, List<ImportedMaterial> p_Materials)
    {
        var s_Variation = p_Lod.Variations.FirstOrDefault(p_V => p_ShaderSet != null && p_V.Id.EndsWith("/" + p_ShaderSet, StringComparison.OrdinalIgnoreCase)) ??
                          p_Lod.Variations.FirstOrDefault();
        var s_IsHidden = p_Lod.Parts.Select(p_Part => p_Hidden.Contains(PartName(p_Part.Name))).ToArray();
        var s_Result = new List<ImportedSubset>();

        for (var i = 0; i < p_Data.Subsets.Count; i++)
        {
            var s_Subset = p_Data.Subsets[i];
            if (s_Subset.TriangleCount == 0 || s_Subset.VertexCount == 0 || s_Subset.Name.Contains(c_DepthOnly, StringComparison.OrdinalIgnoreCase))
                continue;

            var s_Shader = s_Variation != null && i < s_Variation.Shaders.Count ? s_Variation.Shaders[i] : s_Subset.Name;
            var s_Passes = p_Shaders.Passes($"{p_Mesh}/{s_Shader}").ToList();
            if (p_MaterialReader.Read(s_Shader, s_Passes) is not var (s_Material, s_TexCoords))
                continue;

            var s_Layout = s_Passes.Select(p_Pass => p_Pass.Layout).FirstOrDefault(p_L => p_L?.Stride == s_Subset.Stride);
            var s_Geometry = p_Data.Read(s_Subset, s_Layout == null ? null : Layout(s_Layout));
            if (s_Geometry.TexCoordSets.Count == 0)
                continue;

            var s_Index = p_Materials.FindIndex(p_M => p_M == s_Material);
            if (s_Index < 0)
            {
                s_Index = p_Materials.Count;
                p_Materials.Add(s_Material);
            }

            if (Place(s_Geometry, p_Lod.Parts, s_IsHidden, s_Index, System.Math.Max(0, TexCoordSet(s_Layout, s_TexCoords.Offset)), s_TexCoords.Transform) is { } s_Placed)
                s_Result.Add(s_Placed);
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

    private static List<(int Offset, bool IsHalf)> TexCoordSets(GeometryLayout p_Layout)
    {
        const byte c_Half2 = 6, c_Float2 = 2;
        return p_Layout.Elements.Where(p_E => p_E is { Usage: GeometryElement.Generic, Format: c_Half2 or c_Float2 }).Select(p_E => ((int)p_E.Offset, p_E.Format == c_Half2)).ToList();
    }

    /// <summary>Which set of texture coordinates is at the offset. An element may hold two of them.</summary>
    private static int TexCoordSet(GeometryLayout? p_Layout, int p_Offset) => p_Layout == null ? 0 : TexCoordSets(p_Layout).FindIndex(p_Set => p_Set.Offset == p_Offset);

    /// <summary>The triangles that are not of a hidden part, each vertex put where its part has it.</summary>
    private static ImportedSubset? Place(MeshSubsetGeometry p_Geometry, IReadOnlyList<MeshSetPart> p_Parts, bool[] p_IsHidden, int p_Material, int p_Set, Matrix3x2 p_TexCoords)
    {
        int Part(int p_Vertex) => p_Geometry.Parts is { } s_Parts && s_Parts[p_Vertex] < p_Parts.Count ? s_Parts[p_Vertex] : -1;

        var s_Vertices = new Dictionary<int, int>();
        var s_Indices = new List<int>();
        for (var i = 0; i < p_Geometry.Indices.Length; i += 3)
        {
            var s_Corners = p_Geometry.Indices.AsSpan(i, 3);
            if (Part(s_Corners[0]) is >= 0 and var s_First && p_IsHidden[s_First])
                continue;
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
            var s_Transform = Part(s_From) is >= 0 and var s_Part ? p_Parts[s_Part].Transform : Matrix4x4.Identity;
            s_Positions[s_To] = Vector3.Transform(p_Geometry.Positions[s_From], s_Transform);
            if (p_Geometry.Normals is { } s_Source)
                s_Normals[s_To] = Vector3.TransformNormal(s_Source[s_From], s_Transform);
        }

        Repair(s_Positions, s_Normals, s_Indices);
        const float c_Far = 1000;
        var s_Values = p_Geometry.TexCoordSets[System.Math.Min(p_Set, p_Geometry.TexCoordSets.Count - 1)];
        // Some meshes were exported without the set that their shader reads.
        if (p_Geometry.TexCoords is { } s_Spread && s_Values.Any(p_V => MathF.Abs(p_V.X) + MathF.Abs(p_V.Y) is not < c_Far))
            s_Values = s_Spread;
        var s_TexCoords = new Vector2[s_Vertices.Count];
        foreach (var (s_From, s_To) in s_Vertices)
            s_TexCoords[s_To] = float.IsFinite(s_Values[s_From].X + s_Values[s_From].Y) ? Vector2.Transform(s_Values[s_From], p_TexCoords) : Vector2.Zero;

        return new ImportedSubset(p_Material, s_Positions, s_Normals, s_TexCoords, s_Indices.ToArray());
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
    private List<hkpCollisionShape> Collision(DbxInstance? p_Physics, HashSet<string> p_Hidden)
    {
        var s_Asset = p_Content.Follow(p_Physics, "Asset");
        if (s_Asset == null || p_Content.Resource(s_Asset.Text("Name")) is not (var s_Data, ResourceType.HavokPhysicsData))
            return [];

        var s_File = new PhysicsFile(s_Data);
        var s_Hashes = p_Hidden.Select(p_Name => RimeLib.Frostbite.Utils.HashQuick(p_Name)).ToHashSet();
        return s_File.Bodies.Where(p_Body => p_Body.Name == PhysicsFile.Hull).SelectMany(p_Body => p_Body.Shapes)
            .Where(p_Shape => p_Shape.Part >= s_File.PartHashes.Count || !s_Hashes.Contains(s_File.PartHashes[p_Shape.Part]))
            .Select(p_Shape => p_Shape.Shape).ToList();
    }

    private static List<hkpCollisionShape> Collision(GroupBody p_Group, HashSet<string> p_Hidden)
    {
        var s_Hashes = p_Hidden.Select(p_Name => RimeLib.Frostbite.Utils.HashQuick(p_Name)).ToHashSet();
        return p_Group.Body.Shapes.Where(p_Shape => p_Shape.Part < p_Group.PartCount && !s_Hashes.Contains(p_Group.File.PartHashes[p_Group.FirstPart + p_Shape.Part]))
            .Select(p_Shape => p_Shape.Shape).ToList();
    }

    /// <summary>The names of the part meshes that the blueprint shows only when a part has less than its full health.</summary>
    private HashSet<string> HiddenParts(DbxInstance? p_Blueprint)
    {
        var (s_Intact, s_Damaged) = (new HashSet<string>(StringComparer.OrdinalIgnoreCase), new HashSet<string>(StringComparer.OrdinalIgnoreCase));
        foreach (var s_Part in p_Blueprint?.Partition.Instances.Where(p_I => p_I.Type == "PartComponentData") ?? [])
        {
            var s_States = p_Content.FollowAll(s_Part, "HealthStates").OrderByDescending(p_State => p_State.Float("Health")).Select(p_State => p_State.Text("MeshName").ToLowerInvariant()).ToList();
            s_Intact.UnionWith(s_States.Take(1));
            s_Damaged.UnionWith(s_States.Skip(1));
        }

        s_Damaged.ExceptWith(s_Intact);
        s_Damaged.Remove("");
        return s_Damaged;
    }

    private static string PartName(string p_Name) => PartPath.Replace(p_Name, "").ToLowerInvariant();
}
