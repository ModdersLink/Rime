using System.Buffers.Binary;
using System.Numerics;
using System.Text;

namespace RimeLib.Mesh.Frostbite1_5;

public enum MeshSetKind
{
    Rigid = 0,
    Skinned = 1,
    Composite = 2,
    Tree = 4,
}

/// <summary>A set of shaders the mesh can be drawn with, one per subset.</summary>
public sealed record MeshVariation(string Id, IReadOnlyList<string> Shaders);

/// <summary>A part of a composite mesh, which its geometry is placed by.</summary>
public sealed record MeshSetPart(string Name, Vector3 Min, Vector3 Max, Matrix4x4 Transform);

/// <param name="Variations">The first is the default.</param>
public sealed record MeshSetLod(IReadOnlyList<MeshVariation> Variations, IReadOnlyList<MeshSetPart> Parts, Vector3 Min, Vector3 Max);

/// <summary>
/// A Frostbite 1.5 mesh set: the LODs of a mesh, their parts and their shaders. The geometry of a LOD is a resource of its own
/// (<see cref="MeshDataFile"/>).
/// </summary>
public sealed class MeshSetFile
{
    private const int c_Version = 0x2A;
    private const int c_PartMaskSize = 24;

    public MeshSetFile(byte[] p_Data, MeshSetKind p_Kind)
    {
        Kind = p_Kind;
        var s_Reader = new ByteReader(p_Data);
        if (s_Reader.Int32() != c_Version || s_Reader.Byte() != 0)
            throw new InvalidDataException("not a mesh set");

        LodSettings = s_Reader.Text();
        var s_Lods = new MeshSetLod[s_Reader.Int32()];
        for (var i = 0; i < s_Lods.Length; i++)
            s_Lods[i] = ReadLod(s_Reader);
        if (!s_Reader.AtEnd)
            throw new InvalidDataException("The mesh set has bytes left over.");
        Lods = s_Lods;
    }

    public MeshSetKind Kind { get; }
    public string LodSettings { get; }
    public IReadOnlyList<MeshSetLod> Lods { get; }

    /// <summary>The name of the resource with a LOD's geometry.</summary>
    public static string DataName(string p_Set, int p_Lod) => $"{p_Set}_lod{p_Lod}_data";

    private MeshSetLod ReadLod(ByteReader p_Reader)
    {
        p_Reader.Byte();
        var s_Subsets = p_Reader.Byte();
        var s_Variations = new MeshVariation[p_Reader.Byte()];
        for (var i = 0; i < s_Variations.Length; i++)
            s_Variations[i] = new(p_Reader.Text(), Enumerable.Range(0, s_Subsets).Select(_ => p_Reader.Text()).ToArray());

        var (s_Min, s_Max) = (p_Reader.Vector(), p_Reader.Vector());
        p_Reader.Skip(8);

        if (Kind == MeshSetKind.Skinned)
        {
            p_Reader.Skip(8 * p_Reader.Int32());
            return new(s_Variations, [], s_Min, s_Max);
        }

        p_Reader.Byte();
        var s_Parts = Array.Empty<MeshSetPart>();
        if (Kind is MeshSetKind.Composite or MeshSetKind.Tree)
        {
            s_Parts = new MeshSetPart[p_Reader.Int32()];
            for (var i = 0; i < s_Parts.Length; i++)
            {
                p_Reader.Skip(4);
                var s_Name = p_Reader.Text();
                var (s_PartMin, s_PartMax) = (p_Reader.Vector(), p_Reader.Vector());
                var (x, y, z, t) = (p_Reader.Vector(), p_Reader.Vector(), p_Reader.Vector(), p_Reader.Vector());
                s_Parts[i] = new(s_Name, s_PartMin, s_PartMax, new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, t.X, t.Y, t.Z, 1));
            }

            p_Reader.Skip(c_PartMaskSize * s_Subsets);
        }

        if (Kind == MeshSetKind.Tree)
        {
            p_Reader.Text();
            p_Reader.Skip(4);
        }

        return new(s_Variations, s_Parts, s_Min, s_Max);
    }
}

/// <summary>Reads little-endian values one after another.</summary>
internal sealed class ByteReader(byte[] p_Data)
{
    public int Position { get; private set; }
    public bool AtEnd => Position == p_Data.Length;

    public void Skip(int p_Count) => Position = checked(Position + p_Count);
    public byte Byte() => p_Data[Position++];

    public ushort UInt16()
    {
        Position += 2;
        return BinaryPrimitives.ReadUInt16LittleEndian(p_Data.AsSpan(Position - 2));
    }

    public int Int32()
    {
        Position += 4;
        return BinaryPrimitives.ReadInt32LittleEndian(p_Data.AsSpan(Position - 4));
    }

    public Vector3 Vector() => new(BitConverter.Int32BitsToSingle(Int32()), BitConverter.Int32BitsToSingle(Int32()), BitConverter.Int32BitsToSingle(Int32()));

    public string Text()
    {
        var s_Rest = p_Data.AsSpan(Position);
        var s_Text = Encoding.Latin1.GetString(s_Rest[..s_Rest.IndexOf((byte)0)]);
        Position += s_Text.Length + 1;
        return s_Text;
    }
}
