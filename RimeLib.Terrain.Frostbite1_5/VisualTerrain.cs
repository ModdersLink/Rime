using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;

namespace RimeLib.Terrain.Frostbite1_5;

/// <summary>A corner of a decal on the ground. Three more values follow its opacity, which are the same or not set.</summary>
[StructLayout(LayoutKind.Sequential, Size = 28)]
public readonly record struct GroundDecalVertex(Vector3 Position, Vector2 TexCoord, Half Opacity);

/// <summary>Triangles that lie on the ground and are drawn with one shader: a piece of a road, or marks.</summary>
public sealed record GroundDecal(string Shader, GroundDecalVertex[] Vertices, int[] Indices);

/// <summary>The layers that some cells of the ground are drawn with.</summary>
/// <param name="Shader">Its name ends with those of its layers.</param>
/// <param name="LayerCount">How many layers it has.</param>
/// <param name="MaskCount">How many of them are drawn by a mask.</param>
/// <param name="Growth">What grows on those of its layers on which something grows, without a list for the others.</param>
public sealed record GroundCombination(string Shader, int LayerCount, int MaskCount, IReadOnlyList<IReadOnlyList<GroundGrowth>> Growth);

/// <summary>A mesh that is spread over a layer.</summary>
/// <param name="Density">How many there are on a square metre.</param>
/// <param name="MinMask">The least of the layer's mask that it is on.</param>
/// <param name="ColorShader">What paints the picture that its own shader takes the colour of the ground from. Empty when it takes none.</param>
public sealed record GroundGrowth(string Mesh, float Density, float MinMask, float MaxMask, Vector2 MinScale, Vector2 MaxScale, string ColorShader);

/// <summary>The cells of a square of the ground.</summary>
/// <param name="Side">Cells of a side. They go along x first, from the least z on.</param>
/// <param name="Combinations">The combination of each cell.</param>
/// <param name="Masks">Four for each cell: the numbers of the tiles of the atlas with the masks of its layers.</param>
/// <param name="CellsPerMask">For each of these how many cells a side of that tile covers.</param>
/// <param name="Atlas">The resource with the masks.</param>
public sealed record GroundTile(Vector3 Min, Vector3 Max, int Pitch, int Border, int Columns, int Side, byte[] Combinations, ushort[] Masks, byte[] CellsPerMask, string Heightfield, string Atlas);

/// <summary>The masks of the layers, a byte a texel, in tiles that have a border.</summary>
public sealed class GroundAtlas
{
    private const int c_HeaderSize = 92;

    private readonly byte[] m_Data;
    private readonly int m_Width;

    public GroundAtlas(byte[] p_Data)
    {
        m_Data = p_Data;
        m_Width = BinaryPrimitives.ReadInt32LittleEndian(p_Data.AsSpan(16));
        var s_Height = BinaryPrimitives.ReadInt32LittleEndian(p_Data.AsSpan(20));
        if (m_Width <= 0 || s_Height <= 0 || p_Data.Length < c_HeaderSize + (long)m_Width * s_Height)
            throw new InvalidDataException($"An atlas of {m_Width} x {s_Height} masks in {p_Data.Length} bytes.");
    }

    /// <summary>A texel of a tile without its border, which is that of its neighbours.</summary>
    public byte At(GroundTile p_Ground, int p_Tile, int p_X, int p_Z) =>
        m_Data[c_HeaderSize + (p_Tile / p_Ground.Columns * p_Ground.Pitch + p_Ground.Border + p_Z) * m_Width + p_Tile % p_Ground.Columns * p_Ground.Pitch + p_Ground.Border + p_X];
}

/// <summary>How the ground of a level looks: its layers, where they are, and its decals.</summary>
public sealed class VisualTerrain
{
    private const int c_VertexSize = 28;
    private const int c_BoundsSize = 24;

    /// <summary>What follows the names of a mesh that grows on the ground.</summary>
    private const int c_ScatterSize = 50;

    private static readonly byte[] s_Folder = "Terrains/"u8.ToArray();
    private static readonly byte[] s_Combination = "PatchMaskShaders"u8.ToArray();

    private readonly byte[] m_Data;
    private int m_Position;

    public VisualTerrain(byte[] p_Data)
    {
        m_Data = p_Data;
        m_Position = 4;
        // A terrain can have no decals at all.
        SkipEmpty();
        while (IsDecals())
            ReadDecals();

        Combinations = Enumerable.Range(0, Integer()).Select(_ => ReadCombination()).ToList();
        Tiles = Enumerable.Range(0, Integer()).Select(_ => ReadTile()).ToList();
        if (m_Position != m_Data.Length)
            throw new InvalidDataException($"A terrain of {m_Data.Length} bytes ends at {m_Position}.");
    }

    public List<GroundDecal> Decals { get; } = [];
    public IReadOnlyList<GroundCombination> Combinations { get; }
    public IReadOnlyList<GroundTile> Tiles { get; }

    /// <summary>The combinations also start with their count and a name.</summary>
    private bool IsDecals()
    {
        var s_Next = m_Data.AsSpan(m_Position + 4);
        return s_Next.StartsWith(s_Folder) && s_Next[..s_Next.IndexOf((byte)0)].IndexOf(s_Combination) < 0;
    }

    private void ReadDecals()
    {
        var s_Records = Enumerable.Range(0, Integer()).Select(_ =>
        {
            var s_Shader = Text();
            Text();
            Text();
            var (s_First, s_Triangles) = (Integer(), Integer());
            m_Position += c_BoundsSize + 4;
            return (Shader: s_Shader, First: s_First, Count: 3 * s_Triangles);
        }).ToList();

        var (s_VertexCount, s_VertexBytes, s_IndexCount) = (Integer(), Integer(), Integer());
        if (s_VertexBytes != s_VertexCount * c_VertexSize)
            throw new InvalidDataException($"{s_VertexCount} vertices of decals take {s_VertexBytes} bytes.");
        var s_Vertices = MemoryMarshal.Cast<byte, GroundDecalVertex>(Bytes(s_VertexBytes));
        var s_Indices = MemoryMarshal.Cast<byte, int>(Bytes(4 * s_IndexCount));

        foreach (var (s_Shader, s_First, s_Count) in s_Records)
        {
            var s_Used = s_Indices.Slice(s_First, s_Count).ToArray();
            if (s_Used.Length == 0)
                continue;

            var s_Kept = s_Used.Distinct().Order().ToArray();
            Decals.Add(new GroundDecal(s_Shader, Pick(s_Vertices, s_Kept), s_Used.Select(p_I => Array.BinarySearch(s_Kept, p_I)).ToArray()));
        }

        SkipEmpty();
    }

    private void SkipEmpty()
    {
        while (BinaryPrimitives.ReadInt32LittleEndian(m_Data.AsSpan(m_Position)) == 0)
            m_Position += 4;
    }

    private static GroundDecalVertex[] Pick(ReadOnlySpan<GroundDecalVertex> p_Vertices, int[] p_Indices)
    {
        var s_Picked = new GroundDecalVertex[p_Indices.Length];
        for (var i = 0; i < p_Indices.Length; i++)
            s_Picked[i] = p_Vertices[p_Indices[i]];
        return s_Picked;
    }

    private GroundCombination ReadCombination()
    {
        var s_Shader = Text();
        Text();
        var (s_Layers, s_Masks) = (Integer(), Integer());
        var s_Growth = Enumerable.Range(0, Integer()).Select(_ => (IReadOnlyList<GroundGrowth>)Enumerable.Range(0, Integer())
            .Select(_ => ReadGrowth()).ToArray()).ToArray();
        return new GroundCombination(s_Shader, s_Layers, s_Masks, s_Growth);
    }

    private GroundGrowth ReadGrowth()
    {
        // The name of its variation follows that of the mesh, and then that of the shader for its colours.
        var s_Mesh = Text();
        Text();
        var s_Colors = Text();
        // The second value is how far it may be from its place, and after the scales come those of the mask, the wind and how far it is seen.
        var s_Values = MemoryMarshal.Cast<byte, float>(Bytes(c_ScatterSize)[..32]);
        return new GroundGrowth(s_Mesh, s_Values[0], s_Values[2], s_Values[3], new Vector2(s_Values[4], s_Values[5]), new Vector2(s_Values[6], s_Values[7]), s_Colors);
    }

    private GroundTile ReadTile()
    {
        var s_Bounds = MemoryMarshal.Cast<byte, Vector3>(Bytes(c_BoundsSize)).ToArray();
        var (s_Pitch, s_Border, s_Columns, _, s_Side) = (Integer(), Integer(), Integer(), Integer(), Integer());
        var s_Masks = MemoryMarshal.Cast<byte, ushort>(Bytes(8 * s_Side * s_Side)).ToArray();
        var s_Scale = Bytes(4 * s_Side * s_Side).ToArray();
        if (Integer() != s_Side)
            throw new InvalidDataException("The cells of the ground have two sizes.");

        return new GroundTile(s_Bounds[0], s_Bounds[1], s_Pitch, s_Border, s_Columns, s_Side, Bytes(s_Side * s_Side).ToArray(), s_Masks, s_Scale, Text(), Text());
    }

    private ReadOnlySpan<byte> Bytes(int p_Count)
    {
        m_Position += p_Count;
        return m_Data.AsSpan(m_Position - p_Count, p_Count);
    }

    private int Integer() => BinaryPrimitives.ReadInt32LittleEndian(Bytes(4));

    private string Text()
    {
        var s_Text = Encoding.Latin1.GetString(Bytes(m_Data.AsSpan(m_Position).IndexOf((byte)0)));
        m_Position++;
        return s_Text;
    }
}
