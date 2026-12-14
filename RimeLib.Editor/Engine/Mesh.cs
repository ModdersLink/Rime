using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;

namespace RimeLib.Editor.Engine;

/// <summary>
/// A vertex as the GPU reads it. A zero normal means "unlit" (used by lines). <see cref="TexCoord"/> is
/// where its material's textures are sampled; zero for meshes without textures.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public readonly record struct Vertex(Vector3 Position, Vector3 Normal, Vector3 Color, Vector2 TexCoord)
{
    public Vertex(Vector3 p_Position, Vector3 p_Normal, Vector3 p_Color) : this(p_Position, p_Normal, p_Color, Vector2.Zero)
    {
    }
}

/// <summary>
/// A range of a mesh's indices drawn with one material: a subset of a game mesh. A null material is drawn
/// in the vertices' colour in every render mode.
/// </summary>
public sealed record MeshPart(int FirstIndex, int IndexCount, MeshMaterial? Material);

/// <summary>
/// A mesh drawn with a transform, outside of a scene (such as a gizmo part).
/// </summary>
public readonly record struct MeshInstance(Mesh Mesh, Matrix4x4 Transform);

public enum MeshTopology
{
    Triangles,
    Lines,
}

/// <summary>
/// Immutable CPU-side geometry. Renderers upload it once and cache it by reference, so build a new
/// mesh to change geometry.
/// </summary>
public sealed class Mesh
{
    public Mesh(Vertex[] p_Vertices, uint[] p_Indices, MeshTopology p_Topology = MeshTopology.Triangles, IReadOnlyList<MeshPart>? p_Parts = null)
    {
        Vertices = p_Vertices;
        Indices = p_Indices;
        Topology = p_Topology;
        Bounds = BoundingBox.FromVertices(p_Vertices);
        Parts = p_Parts ?? [new MeshPart(0, p_Indices.Length, null)];
    }

    public Vertex[] Vertices { get; }
    public uint[] Indices { get; }
    public MeshTopology Topology { get; }
    public BoundingBox Bounds { get; }

    /// <summary>The index ranges and their materials; one part without a material unless given.</summary>
    public IReadOnlyList<MeshPart> Parts { get; }

    /// <summary>Whether a part has textures to show in the Flat and Textured render modes.</summary>
    public bool HasMaterials => Parts.Any(p_Part => p_Part.Material is not null);

    /// <summary>
    /// A cube centred on the origin with flat-shaded faces.
    /// </summary>
    public static Mesh CreateCube(float p_Size, Vector3 p_Color)
    {
        // Each face: its normal and two axes spanning it, chosen so that U x V = Normal.
        ReadOnlySpan<(Vector3 Normal, Vector3 U, Vector3 V)> s_Faces =
        [
            (Vector3.UnitX, -Vector3.UnitZ, Vector3.UnitY),
            (-Vector3.UnitX, Vector3.UnitZ, Vector3.UnitY),
            (Vector3.UnitY, Vector3.UnitX, -Vector3.UnitZ),
            (-Vector3.UnitY, Vector3.UnitX, Vector3.UnitZ),
            (Vector3.UnitZ, Vector3.UnitX, Vector3.UnitY),
            (-Vector3.UnitZ, -Vector3.UnitX, Vector3.UnitY),
        ];

        var s_Half = p_Size * 0.5f;
        var s_Vertices = new Vertex[s_Faces.Length * 4];
        var s_Indices = new uint[s_Faces.Length * 6];

        for (var i = 0; i < s_Faces.Length; i++)
        {
            var (s_Normal, s_U, s_V) = s_Faces[i];
            var s_Centre = s_Normal * s_Half;
            var s_First = (uint)(i * 4);

            s_Vertices[s_First + 0] = new Vertex(s_Centre + (-s_U - s_V) * s_Half, s_Normal, p_Color);
            s_Vertices[s_First + 1] = new Vertex(s_Centre + (s_U - s_V) * s_Half, s_Normal, p_Color);
            s_Vertices[s_First + 2] = new Vertex(s_Centre + (s_U + s_V) * s_Half, s_Normal, p_Color);
            s_Vertices[s_First + 3] = new Vertex(s_Centre + (-s_U + s_V) * s_Half, s_Normal, p_Color);

            ReadOnlySpan<uint> s_Quad = [s_First, s_First + 1, s_First + 2, s_First, s_First + 2, s_First + 3];
            s_Quad.CopyTo(s_Indices.AsSpan(i * 6));
        }

        return new Mesh(s_Vertices, s_Indices);
    }

    /// <summary>
    /// A line grid on the XZ plane, with the X axis drawn red and the Z axis drawn blue.
    /// </summary>
    public static Mesh CreateGrid(int p_HalfLineCount, float p_Spacing)
    {
        var s_LineColor = new Vector3(0.35f);
        var s_XAxisColor = new Vector3(0.9f, 0.25f, 0.25f);
        var s_ZAxisColor = new Vector3(0.2f, 0.4f, 0.9f);
        var s_Extent = p_HalfLineCount * p_Spacing;

        var s_Vertices = new Vertex[(p_HalfLineCount * 2 + 1) * 4];
        var s_Next = 0;
        for (var i = -p_HalfLineCount; i <= p_HalfLineCount; i++)
        {
            var s_Offset = i * p_Spacing;
            var s_AlongZ = i == 0 ? s_ZAxisColor : s_LineColor;
            var s_AlongX = i == 0 ? s_XAxisColor : s_LineColor;

            s_Vertices[s_Next++] = new Vertex(new Vector3(s_Offset, 0, -s_Extent), Vector3.Zero, s_AlongZ);
            s_Vertices[s_Next++] = new Vertex(new Vector3(s_Offset, 0, s_Extent), Vector3.Zero, s_AlongZ);
            s_Vertices[s_Next++] = new Vertex(new Vector3(-s_Extent, 0, s_Offset), Vector3.Zero, s_AlongX);
            s_Vertices[s_Next++] = new Vertex(new Vector3(s_Extent, 0, s_Offset), Vector3.Zero, s_AlongX);
        }

        var s_Indices = new uint[s_Vertices.Length];
        for (var i = 0; i < s_Indices.Length; i++)
            s_Indices[i] = (uint)i;

        return new Mesh(s_Vertices, s_Indices, MeshTopology.Lines);
    }
}
