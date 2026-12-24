using System.Buffers.Binary;
using System.Numerics;

namespace RimeLib.Mesh.Frostbite1_5;

/// <param name="Name">The LOD and the name of the subset, e.g. lod0|Wall.</param>
/// <param name="Offset">Where its vertices start in the vertex buffer.</param>
/// <param name="Palette">The parts a composite mesh's subset draws, or the bones of a skinned one's.</param>
public sealed record MeshDataSubset(string Name, int TriangleCount, int VertexCount, int FirstIndex, int Offset, int Stride, IReadOnlyList<ushort> Palette);

/// <summary>Where a vertex has what. An offset of -1 is one it does not have.</summary>
public sealed record MeshVertexLayout(bool HalfPositions, int Normal, int Part, IReadOnlyList<(int Offset, bool IsHalf)> TexCoords);

/// <summary>The geometry of a subset. The texture coordinates are of the first set that is not degenerate.</summary>
/// <param name="TexCoordSets">All the sets of the layout, in its order.</param>
/// <param name="Parts">Each vertex's part, none for a mesh without.</param>
public sealed record MeshSubsetGeometry(Vector3[] Positions, Vector3[]? Normals, Vector2[]? TexCoords, IReadOnlyList<Vector2[]> TexCoordSets, byte[]? Parts, int[] Indices);

/// <summary>
/// The vertices and triangles of one LOD of a Frostbite 1.5 mesh set. The vertex layout is not in the file: a shader database has
/// it, and where the caller has none it is found from the values.
/// </summary>
public sealed class MeshDataFile
{
    private const int c_MaxTail = 1 << 20;

    private readonly byte[] m_Data;
    private readonly int m_Vertices;
    private readonly int m_Indices;
    private readonly int m_IndexSize;

    public MeshDataFile(byte[] p_Data)
    {
        m_Data = p_Data;
        var s_Reader = new ByteReader(p_Data);
        Kind = (MeshSetKind)s_Reader.Int32();
        s_Reader.Skip(2);
        var s_Subsets = new MeshDataSubset[s_Reader.Byte()];
        for (var i = 0; i < s_Subsets.Length; i++)
        {
            var s_Name = s_Reader.Text();
            var (s_Triangles, s_VertexCount, s_First, s_Offset) = (s_Reader.Int32(), s_Reader.Int32(), s_Reader.Int32(), s_Reader.Int32());
            var s_Stride = s_Reader.Byte();
            s_Reader.Skip(3);
            var s_Palette = new ushort[s_Reader.UInt16()];
            for (var j = 0; j < s_Palette.Length; j++)
                s_Palette[j] = s_Reader.UInt16();
            s_Subsets[i] = new(s_Name, s_Triangles, s_VertexCount, s_First, s_Offset, s_Stride, s_Palette);
        }

        Subsets = s_Subsets;

        // What is between the subsets and the sizes of the buffers is not known, but the buffers end the file.
        for (var i = s_Reader.Position; i + 12 <= p_Data.Length && i < s_Reader.Position + c_MaxTail; i++)
        {
            int Field(int p_Index) => BinaryPrimitives.ReadInt32LittleEndian(p_Data.AsSpan(i + 4 * p_Index));
            if (Field(2) is 0 or 1 && Field(0) >= 0 && Field(1) >= 0 && i + 12L + Field(0) + Field(1) == p_Data.Length)
            {
                m_Vertices = i + 12;
                m_Indices = m_Vertices + Field(0);
                m_IndexSize = Field(2) == 0 ? 2 : 4;
                return;
            }
        }

        throw new InvalidDataException("The mesh data has no vertex and index buffers.");
    }

    public MeshSetKind Kind { get; }
    public IReadOnlyList<MeshDataSubset> Subsets { get; }

    /// <param name="p_Layout">The layout of the vertices, found from their values when there is none.</param>
    public MeshSubsetGeometry Read(MeshDataSubset p_Subset, MeshVertexLayout? p_Layout = null)
    {
        var s_Indices = new int[3 * p_Subset.TriangleCount];
        for (var i = 0; i < s_Indices.Length; i++)
        {
            var s_At = m_Indices + (p_Subset.FirstIndex + i) * m_IndexSize;
            s_Indices[i] = m_IndexSize == 2 ? U16(s_At) : BinaryPrimitives.ReadInt32LittleEndian(m_Data.AsSpan(s_At));
        }

        // Some subsets count from their first vertex, some from the first of the LOD.
        var s_First = s_Indices.Length > 0 && s_Indices.Max() >= p_Subset.VertexCount ? s_Indices.Min() : 0;
        if (s_Indices.Length > 0 && s_Indices.Max() - s_First >= p_Subset.VertexCount)
            throw new InvalidDataException($"The indices of {p_Subset.Name} are of more vertices than it has.");
        for (var i = 0; i < s_Indices.Length; i++)
            s_Indices[i] -= s_First;

        var s_Start = m_Vertices + p_Subset.Offset + s_First * p_Subset.Stride;
        var s_Layout = p_Layout ?? FindLayout(p_Subset, s_Start);
        var s_Positions = new Vector3[p_Subset.VertexCount];
        for (var i = 0; i < s_Positions.Length; i++)
            s_Positions[i] = s_Layout.HalfPositions ? Half3(s_Start + i * p_Subset.Stride) : Float3(s_Start + i * p_Subset.Stride);

        Vector3[]? s_Normals = null;
        if (s_Layout.Normal >= 0)
        {
            s_Normals = new Vector3[s_Positions.Length];
            for (var i = 0; i < s_Normals.Length; i++)
                s_Normals[i] = Half3(s_Start + i * p_Subset.Stride + s_Layout.Normal);
        }

        byte[]? s_Parts = null;
        if (Kind is MeshSetKind.Composite or MeshSetKind.Tree && p_Subset.Palette.Count > 0)
        {
            s_Parts = new byte[s_Positions.Length];
            for (var i = 0; i < s_Parts.Length; i++)
                s_Parts[i] = p_Subset.Palette.Count > 1 && s_Layout.Part >= 0 ? m_Data[s_Start + i * p_Subset.Stride + s_Layout.Part] : (byte)p_Subset.Palette[0];
        }

        var s_Sets = s_Layout.TexCoords.Select(p_Set => ReadTexCoords(p_Subset, s_Start + p_Set.Offset, p_Set.IsHalf)).ToArray();
        return new(s_Positions, s_Normals, s_Sets.FirstOrDefault(p_Set => Spreads(p_Set, s_Positions, s_Indices)), s_Sets, s_Parts, s_Indices);
    }

    private Vector2[] ReadTexCoords(MeshDataSubset p_Subset, int p_First, bool p_IsHalf)
    {
        var s_Values = new Vector2[p_Subset.VertexCount];
        for (var i = 0; i < s_Values.Length; i++)
        {
            var s_At = p_First + i * p_Subset.Stride;
            s_Values[i] = p_IsHalf ? new(Half(s_At), Half(s_At + 2)) : new(Float(s_At), Float(s_At + 4));
        }

        return s_Values;
    }

    /// <summary>Whether the texture coordinates spread the triangles over a texture.</summary>
    private static bool Spreads(Vector2[] p_Values, Vector3[] p_Positions, int[] p_Indices)
    {
        var (s_Faces, s_Spread) = (0, 0);
        for (var i = 0; i < p_Indices.Length; i += 3)
        {
            var (a, b, c) = (p_Indices[i], p_Indices[i + 1], p_Indices[i + 2]);
            if (Vector3.Cross(p_Positions[b] - p_Positions[a], p_Positions[c] - p_Positions[a]).LengthSquared() < 1e-18f)
                continue;
            s_Faces++;
            var (s_U, s_V) = (p_Values[b] - p_Values[a], p_Values[c] - p_Values[a]);
            if (MathF.Abs(s_U.X * s_V.Y - s_U.Y * s_V.X) >= 1e-9f)
                s_Spread++;
        }

        return s_Spread > 0 && s_Spread * 100 >= s_Faces;
    }

    private MeshVertexLayout FindLayout(MeshDataSubset p_Subset, int p_Start)
    {
        var s_Rows = Enumerable.Range(0, p_Subset.VertexCount).Where(i => i % System.Math.Max(1, p_Subset.VertexCount / 1024) == 0)
            .Select(i => p_Start + i * p_Subset.Stride).ToArray();
        bool Most(Func<int, bool> p_Test) => s_Rows.Count(p_Test) >= 0.9 * s_Rows.Length;
        bool IsOne(int p_At) => MathF.Abs(Half(p_At)) == 1;

        var s_HalfPositions = Most(p_Row => IsOne(p_Row + 6));
        var s_Claimed = new bool[p_Subset.Stride];
        s_Claimed.AsSpan(0, s_HalfPositions ? 8 : 12).Fill(true);
        if (Kind == MeshSetKind.Skinned)
            s_Claimed.AsSpan(s_HalfPositions ? 8 : 12, 8).Fill(true);

        // The normal is the first of up to three unit vectors.
        var s_Normal = -1;
        for (var i = s_HalfPositions ? 8 : 12; i + 8 <= p_Subset.Stride; i += s_Claimed[i] ? 8 : 4)
        {
            var s_Offset = i;
            if (s_Claimed[i] || !Most(p_Row => IsOne(p_Row + s_Offset + 6) && MathF.Abs(Half3(p_Row + s_Offset).LengthSquared() - 1) < 0.03f))
                continue;
            if (s_Normal < 0)
                s_Normal = i;
            s_Claimed.AsSpan(i, 8).Fill(true);
        }

        var s_Part = -1;
        if (Kind is MeshSetKind.Composite or MeshSetKind.Tree && p_Subset.Palette.Count > 1)
        {
            var s_Most = 1;
            for (var i = 0; i + 4 <= p_Subset.Stride; i += 4)
            {
                if (s_Claimed[i])
                    continue;
                var s_Offset = i;
                var s_All = s_Rows.All(p_Row => m_Data[p_Row + s_Offset] == m_Data[p_Row + s_Offset + 1] && m_Data[p_Row + s_Offset] == m_Data[p_Row + s_Offset + 3] &&
                    p_Subset.Palette.Contains(m_Data[p_Row + s_Offset]));
                var s_Distinct = s_All ? s_Rows.Select(p_Row => m_Data[p_Row + s_Offset]).Distinct().Count() : 0;
                if (s_Distinct > s_Most)
                    (s_Most, s_Part) = (s_Distinct, i);
            }

            if (s_Part >= 0)
                s_Claimed.AsSpan(s_Part, 4).Fill(true);
        }

        var s_TexCoords = new List<(int, bool)>();
        for (var i = 0; i + 4 <= p_Subset.Stride; i += 4)
        {
            var s_Offset = i;
            if (!s_Claimed[i] && s_Rows.All(p_Row => MathF.Abs(Half(p_Row + s_Offset)) <= 4096 && MathF.Abs(Half(p_Row + s_Offset + 2)) <= 4096))
                s_TexCoords.Add((i, true));
        }

        return new(s_HalfPositions, s_Normal, s_Part, s_TexCoords);
    }

    private ushort U16(int p_At) => BinaryPrimitives.ReadUInt16LittleEndian(m_Data.AsSpan(p_At));
    private float Half(int p_At) => (float)BitConverter.UInt16BitsToHalf(U16(p_At));
    private float Float(int p_At) => BinaryPrimitives.ReadSingleLittleEndian(m_Data.AsSpan(p_At));
    private Vector3 Half3(int p_At) => new(Half(p_At), Half(p_At + 2), Half(p_At + 4));
    private Vector3 Float3(int p_At) => new(Float(p_At), Float(p_At + 4), Float(p_At + 8));
}
