using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Text;

namespace RimeLib.Terrain.Frostbite1_5;

/// <summary>A tile of a Frostbite 1.5 terrain: a square of heights. The last row and column belong to the next tile.</summary>
public sealed class Heightfield
{
    private const int c_HeaderSize = 0x31;

    public Heightfield(byte[] p_Data)
    {
        float Float(int p_Offset) => BinaryPrimitives.ReadSingleLittleEndian(p_Data.AsSpan(p_Offset));
        (MinX, MinY, MinZ) = (Float(0), Float(4), Float(8));
        (MaxX, MaxY, MaxZ) = (Float(12), Float(16), Float(20));
        Side = BinaryPrimitives.ReadInt32LittleEndian(p_Data.AsSpan(24));
        if (Side is < 2 or > 32768 || p_Data.Length < c_HeaderSize + 2L * Side * Side || !(MaxX > MinX) || !(MaxZ > MinZ))
            throw new InvalidDataException($"A heightfield of {Side} samples a side in {p_Data.Length} bytes.");
        Samples = MemoryMarshal.Cast<byte, ushort>(p_Data.AsSpan(c_HeaderSize, 2 * Side * Side)).ToArray();
    }

    public float MinX { get; }
    public float MinY { get; }
    public float MinZ { get; }
    public float MaxX { get; }
    public float MaxY { get; }
    public float MaxZ { get; }

    /// <summary>Samples of a side.</summary>
    public int Side { get; }

    public double Spacing => (MaxX - (double)MinX) / Side;

    /// <summary>Rows of z with x varying fastest; 0 is <see cref="MinY"/> and 65535 <see cref="MaxY"/>.</summary>
    public ushort[] Samples { get; }

    public bool Covers(double p_X, double p_Z) => p_X >= MinX && p_X <= MaxX && p_Z >= MinZ && p_Z <= MaxZ;

    /// <summary>The height at a place, the nearest of the tile's when it is outside.</summary>
    public double HeightAt(double p_X, double p_Z)
    {
        var s_X = System.Math.Clamp((p_X - MinX) / Spacing, 0, Side - 1);
        var s_Z = System.Math.Clamp((p_Z - MinZ) / Spacing, 0, Side - 1);
        var s_Column = System.Math.Min((int)s_X, Side - 2);
        var s_Row = System.Math.Min((int)s_Z, Side - 2);
        var (u, v) = (s_X - s_Column, s_Z - s_Row);
        double At(int p_Column, int p_Row) => Samples[(s_Row + p_Row) * Side + s_Column + p_Column];
        var (a, b, c, d) = (At(0, 0), At(1, 0), At(0, 1), At(1, 1));
        // The two triangles of a cell share the edge from its first to its last corner.
        var s_Sample = u >= v ? a + (b - a) * u + (d - b) * v : a + (c - a) * v + (d - c) * u;
        return MinY + s_Sample / ushort.MaxValue * (MaxY - (double)MinY);
    }
}

/// <summary>The physics material of each cell of a terrain's main tile.</summary>
public sealed class MaterialMap
{
    private const int c_BlockWidth = 512;
    private const int c_BlockHeight = 256;

    public MaterialMap(byte[] p_Data)
    {
        Side = BinaryPrimitives.ReadInt32LittleEndian(p_Data);
        var s_Count = BinaryPrimitives.ReadUInt16LittleEndian(p_Data.AsSpan(4));
        if (Side < c_BlockWidth || Side % c_BlockWidth != 0 || s_Count != Side / c_BlockWidth * (Side / c_BlockHeight))
            throw new InvalidDataException($"A material map of {Side} cells a side with {s_Count} blocks.");

        Cells = new byte[Side * Side];
        var s_Position = 6;
        for (var i = 0; i < s_Count; i++)
        {
            var s_Size = BinaryPrimitives.ReadInt32LittleEndian(p_Data.AsSpan(s_Position));
            var s_Packed = p_Data.AsSpan(s_Position + 4, s_Size);
            var s_Rows = p_Data.AsSpan(s_Position + 4 + s_Size, 2 * c_BlockHeight);
            s_Position += 4 + s_Size + s_Rows.Length;
            var s_First = i / (Side / c_BlockWidth) * c_BlockHeight * Side + i % (Side / c_BlockWidth) * c_BlockWidth;
            for (var s_Row = 0; s_Row < c_BlockHeight; s_Row++)
            {
                var s_Length = BinaryPrimitives.ReadUInt16LittleEndian(s_Rows[(2 * s_Row)..]);
                ReadRow(s_Packed[..s_Length], Cells.AsSpan(s_First + s_Row * Side, c_BlockWidth));
                s_Packed = s_Packed[s_Length..];
            }
        }

        var s_Names = p_Data.AsSpan(s_Position + 4, BinaryPrimitives.ReadInt32LittleEndian(p_Data.AsSpan(s_Position)));
        Names = Encoding.Latin1.GetString(s_Names).TrimEnd('\0').Split('\0');
    }

    /// <summary>Cells of a side.</summary>
    public int Side { get; }

    /// <summary>Indices into <see cref="Names"/>, rows of z with x varying fastest.</summary>
    public byte[] Cells { get; }

    public IReadOnlyList<string> Names { get; }

    /// <summary>Two cells a byte. A byte given twice is followed by how many more times it is repeated.</summary>
    private static void ReadRow(ReadOnlySpan<byte> p_Packed, Span<byte> p_Cells)
    {
        var s_Cell = 0;
        for (var i = 0; i < p_Packed.Length; i++)
        {
            var s_Value = p_Packed[i];
            var s_Repeat = 1;
            if (i + 2 < p_Packed.Length && p_Packed[i + 1] == s_Value)
            {
                s_Repeat += p_Packed[i + 2];
                i += 2;
            }

            for (; s_Repeat > 0; s_Repeat--)
            {
                p_Cells[s_Cell++] = (byte)(s_Value & 15);
                p_Cells[s_Cell++] = (byte)(s_Value >> 4);
            }
        }

        if (s_Cell != p_Cells.Length)
            throw new InvalidDataException($"A row of the material map has {s_Cell} cells.");
    }
}
