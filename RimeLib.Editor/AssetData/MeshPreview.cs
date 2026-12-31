using System.Numerics;
using RimeLib.Editor.Engine;
using RimeLib.Mesh.Sets;

namespace RimeLib.Editor.AssetData;

/// <summary>How the mesh viewer colours a mesh.</summary>
public enum MeshColorMode
{
    /// <summary>Plain grey, shaded.</summary>
    Grey,

    /// <summary>A distinct colour per subset, shaded.</summary>
    PerSubset,
}

/// <summary>The geometry the viewer draws for one subset: shaded, wireframe and normals.</summary>
public sealed record SubsetPreview(int Index, Engine.Mesh? Shaded, Engine.Mesh? Wireframe, Engine.Mesh? Normals);

/// <summary>
/// Turns a <see cref="MeshLodData"/> into meshes the editor's renderer draws: each subset shaded, as
/// a wireframe and as normal lines, plus the LOD's bounds. Triangle lists and strips are drawn;
/// other primitives are skipped. Subsets without normals get smooth normals computed from their triangles.
/// </summary>
public static class MeshPreview
{
    private static readonly Vector3 s_Grey = new(0.7f);
    private static readonly Vector3 s_WireColor = new(0.05f, 0.05f, 0.05f);
    private static readonly Vector3 s_NormalColor = new(0.3f, 0.6f, 1f);
    private static readonly Vector3 s_BoundsColor = new(1f, 0.8f, 0.2f);

    public static IReadOnlyList<SubsetPreview> Build(MeshLodData p_Lod, MeshColorMode p_Colors, float p_NormalLength)
    {
        var s_Previews = new List<SubsetPreview>();
        for (var i = 0; i < p_Lod.Subsets.Count; ++i)
        {
            var s_Subset = p_Lod.Subsets[i];
            var s_Triangles = Triangles(s_Subset);
            var s_Positions = s_Subset.Positions;
            if (s_Triangles.Length == 0 || s_Positions.Length == 0)
            {
                s_Previews.Add(new SubsetPreview(i, null, null, null));
                continue;
            }

            var s_Normals = s_Subset.Normals ?? SmoothNormals(s_Positions, s_Triangles);
            var s_Color = p_Colors == MeshColorMode.PerSubset ? SubsetColor(i) : s_Grey;

            var s_Vertices = new Vertex[s_Positions.Length];
            for (var v = 0; v < s_Vertices.Length; ++v)
                s_Vertices[v] = new Vertex(s_Positions[v], SafeNormal(s_Normals[v]), s_Color);

            s_Previews.Add(new SubsetPreview(i,
                new Engine.Mesh(s_Vertices, s_Triangles),
                Wireframe(s_Positions, s_Triangles),
                NormalLines(s_Positions, s_Normals, p_NormalLength)));
        }

        return s_Previews;
    }

    /// <summary>
    /// A LOD as one shaded triangle mesh in <paramref name="p_Color"/>: its subsets merged, so a level draws
    /// each mesh with one instanced draw. Each subset stays a <see cref="MeshPart"/> with its texture
    /// coordinates and, when <paramref name="p_Material"/> gives one, its material (by the subset's material
    /// index), for the render modes that show textures. Depth-only subsets (shadow copies of the others) are
    /// left out unless there's nothing else. Null when it has no triangles.
    /// </summary>
    public static Engine.Mesh? Combined(MeshLodData p_Lod, Vector3 p_Color, Func<int, MeshMaterial?>? p_Material = null)
    {
        var s_Vertices = new List<Vertex>();
        var s_Indices = new List<uint>();
        var s_Parts = new List<MeshPart>();
        var s_Drawn = p_Lod.Subsets.Any(p_S => !p_S.IsDepthOnly) ? p_Lod.Subsets.Where(p_S => !p_S.IsDepthOnly) : p_Lod.Subsets;
        foreach (var s_Subset in s_Drawn)
        {
            var s_Triangles = Triangles(s_Subset);
            var s_Positions = s_Subset.Positions;
            if (s_Triangles.Length == 0 || s_Positions.Length == 0)
                continue;

            var s_Normals = s_Subset.Normals ?? SmoothNormals(s_Positions, s_Triangles);
            var s_TexCoords = s_Subset.TexCoords(0);
            var s_Base = (uint)s_Vertices.Count;
            for (var v = 0; v < s_Positions.Length; ++v)
            {
                var s_TexCoord = s_TexCoords is not null && v < s_TexCoords.Length ? s_TexCoords[v] : Vector2.Zero;
                s_Vertices.Add(new Vertex(s_Positions[v], SafeNormal(s_Normals[v]), p_Color, s_TexCoord));
            }

            // Without texture coordinates a texture would show one texel: leave such subsets grey.
            var s_Material = s_TexCoords is null ? null : p_Material?.Invoke((int)s_Subset.MaterialIndex);
            var s_First = s_Indices.Count;
            foreach (var s_Index in s_Triangles)
                s_Indices.Add(s_Base + s_Index);

            // Neighbouring subsets with the same material draw as one part.
            if (s_Parts.Count > 0 && s_Parts[^1].Material == s_Material && s_Parts[^1].FirstIndex + s_Parts[^1].IndexCount == s_First)
                s_Parts[^1] = s_Parts[^1] with { IndexCount = s_Parts[^1].IndexCount + s_Triangles.Length };
            else
                s_Parts.Add(new MeshPart(s_First, s_Triangles.Length, s_Material));
        }

        return s_Indices.Count == 0 ? null : new Engine.Mesh(s_Vertices.ToArray(), s_Indices.ToArray(), MeshTopology.Triangles, s_Parts);
    }

    /// <summary>The twelve edges of a box, as lines.</summary>
    public static Engine.Mesh Box(Vector3 p_Min, Vector3 p_Max)
    {
        var s_Corners = new Vector3[8];
        for (var i = 0; i < 8; ++i)
            s_Corners[i] = new Vector3((i & 1) == 0 ? p_Min.X : p_Max.X, (i & 2) == 0 ? p_Min.Y : p_Max.Y, (i & 4) == 0 ? p_Min.Z : p_Max.Z);

        uint[] s_Edges = [0, 1, 2, 3, 4, 5, 6, 7, 0, 2, 1, 3, 4, 6, 5, 7, 0, 4, 1, 5, 2, 6, 3, 7];
        return new Engine.Mesh(s_Corners.Select(p_C => new Vertex(p_C, Vector3.Zero, s_BoundsColor)).ToArray(), s_Edges, MeshTopology.Lines);
    }

    /// <summary>The bounds of a LOD's decoded positions; none when it has none.</summary>
    public static (Vector3 Min, Vector3 Max)? Bounds(MeshLodData p_Lod)
    {
        var s_Min = new Vector3(float.MaxValue);
        var s_Max = new Vector3(float.MinValue);
        var s_Any = false;
        foreach (var s_Position in p_Lod.Subsets.SelectMany(p_S => p_S.Positions))
        {
            s_Min = Vector3.Min(s_Min, s_Position);
            s_Max = Vector3.Max(s_Max, s_Position);
            s_Any = true;
        }

        return s_Any ? (s_Min, s_Max) : null;
    }

    /// <summary>A distinct, stable colour per subset (golden-ratio hues).</summary>
    public static Vector3 SubsetColor(int p_Index)
    {
        var s_Hue = (p_Index * 0.618034f + 0.1f) % 1f;
        return HsvToRgb(s_Hue, 0.55f, 0.9f);
    }

    /// <summary>The subset's triangles as a list, with indices that are in range; strips are unrolled.</summary>
    public static uint[] Triangles(MeshSubsetData p_Subset)
    {
        var s_Indices = p_Subset.Indices;
        var s_Count = (uint)p_Subset.VertexCount;
        var s_List = new List<uint>(s_Indices.Length);

        void Add(uint p_A, uint p_B, uint p_C)
        {
            // Strips use repeated indices for degenerate joins; out-of-range indices are skipped.
            if (p_A == p_B || p_B == p_C || p_A == p_C || p_A >= s_Count || p_B >= s_Count || p_C >= s_Count)
                return;
            s_List.Add(p_A);
            s_List.Add(p_B);
            s_List.Add(p_C);
        }

        switch (p_Subset.Primitive)
        {
            case MeshPrimitive.TriangleList:
            case MeshPrimitive.TrianglePatch:
                for (var i = 0; i + 2 < s_Indices.Length; i += 3)
                    Add(s_Indices[i], s_Indices[i + 1], s_Indices[i + 2]);
                break;
            case MeshPrimitive.TriangleStrip:
                for (var i = 0; i + 2 < s_Indices.Length; ++i)
                {
                    if (i % 2 == 0)
                        Add(s_Indices[i], s_Indices[i + 1], s_Indices[i + 2]);
                    else
                        Add(s_Indices[i + 1], s_Indices[i], s_Indices[i + 2]);
                }
                break;
        }

        return s_List.ToArray();
    }

    /// <summary>Area-weighted vertex normals from the triangles.</summary>
    public static Vector3[] SmoothNormals(Vector3[] p_Positions, uint[] p_Triangles)
    {
        var s_Normals = new Vector3[p_Positions.Length];
        for (var i = 0; i + 2 < p_Triangles.Length; i += 3)
        {
            var (s_A, s_B, s_C) = (p_Triangles[i], p_Triangles[i + 1], p_Triangles[i + 2]);
            var s_Face = Vector3.Cross(p_Positions[s_B] - p_Positions[s_A], p_Positions[s_C] - p_Positions[s_A]);
            s_Normals[s_A] += s_Face;
            s_Normals[s_B] += s_Face;
            s_Normals[s_C] += s_Face;
        }

        for (var i = 0; i < s_Normals.Length; ++i)
            s_Normals[i] = SafeNormal(s_Normals[i]);
        return s_Normals;
    }

    /// <summary>Each triangle edge once, as lines.</summary>
    private static Engine.Mesh Wireframe(Vector3[] p_Positions, uint[] p_Triangles)
    {
        var s_Seen = new HashSet<ulong>();
        var s_Lines = new List<uint>();

        void Edge(uint p_A, uint p_B)
        {
            var s_Key = p_A < p_B ? ((ulong)p_A << 32) | p_B : ((ulong)p_B << 32) | p_A;
            if (!s_Seen.Add(s_Key))
                return;
            s_Lines.Add(p_A);
            s_Lines.Add(p_B);
        }

        for (var i = 0; i + 2 < p_Triangles.Length; i += 3)
        {
            Edge(p_Triangles[i], p_Triangles[i + 1]);
            Edge(p_Triangles[i + 1], p_Triangles[i + 2]);
            Edge(p_Triangles[i + 2], p_Triangles[i]);
        }

        var s_Vertices = p_Positions.Select(p_P => new Vertex(p_P, Vector3.Zero, s_WireColor)).ToArray();
        return new Engine.Mesh(s_Vertices, s_Lines.ToArray(), MeshTopology.Lines);
    }

    /// <summary>A short line from each vertex along its normal.</summary>
    private static Engine.Mesh NormalLines(Vector3[] p_Positions, Vector3[] p_Normals, float p_Length)
    {
        var s_Vertices = new Vertex[p_Positions.Length * 2];
        var s_Indices = new uint[s_Vertices.Length];
        for (var v = 0; v < p_Positions.Length; ++v)
        {
            s_Vertices[v * 2] = new Vertex(p_Positions[v], Vector3.Zero, s_NormalColor);
            s_Vertices[v * 2 + 1] = new Vertex(p_Positions[v] + SafeNormal(p_Normals[v]) * p_Length, Vector3.Zero, s_NormalColor);
            s_Indices[v * 2] = (uint)(v * 2);
            s_Indices[v * 2 + 1] = (uint)(v * 2 + 1);
        }

        return new Engine.Mesh(s_Vertices, s_Indices, MeshTopology.Lines);
    }

    /// <summary>A unit normal; a zero one would draw the triangle unlit, so it points up instead.</summary>
    private static Vector3 SafeNormal(Vector3 p_Normal)
    {
        var s_Length = p_Normal.Length();
        return s_Length > 1e-6f && float.IsFinite(s_Length) ? p_Normal / s_Length : Vector3.UnitY;
    }

    private static Vector3 HsvToRgb(float p_H, float p_S, float p_V)
    {
        var s_Sector = p_H * 6f;
        var s_Fraction = s_Sector - MathF.Floor(s_Sector);
        var (s_P, s_Q, s_T) = (p_V * (1 - p_S), p_V * (1 - p_S * s_Fraction), p_V * (1 - p_S * (1 - s_Fraction)));
        return ((int)s_Sector % 6) switch
        {
            0 => new Vector3(p_V, s_T, s_P),
            1 => new Vector3(s_Q, p_V, s_P),
            2 => new Vector3(s_P, p_V, s_T),
            3 => new Vector3(s_P, s_Q, p_V),
            4 => new Vector3(s_T, s_P, p_V),
            _ => new Vector3(p_V, s_P, s_Q),
        };
    }
}
