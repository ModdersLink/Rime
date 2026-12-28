using System.Buffers.Binary;
using System.Numerics;
using System.Text;

namespace RimeLib.Havok.Frostbite1_5;

/// <summary>
/// The objects of a 32-bit Havok 5.5 packfile. It has no description of its classes: an object is known by the name of its
/// class, and a pointer by an entry in the fixup tables.
/// </summary>
internal sealed class Packfile
{
    private static ReadOnlySpan<byte> Magic => [0x57, 0xE0, 0xE0, 0x57, 0x10, 0xC0, 0xC0, 0x10];
    private static ReadOnlySpan<byte> Layout => [4, 1, 0, 1];

    private const int c_HeaderSize = 64;
    private const int c_SectionSize = 48;

    private readonly byte[] m_File;
    private readonly int m_Data;
    private readonly Dictionary<int, int> m_Pointers = [];
    private readonly SortedDictionary<int, string> m_Classes = [];

    public Packfile(byte[] p_Resource)
    {
        m_File = p_Resource;
        Start = p_Resource.AsSpan().IndexOf(Magic);
        if (Start < 0 || !p_Resource.AsSpan(Start + 16, 4).SequenceEqual(Layout))
            throw new InvalidDataException("The resource has no 32-bit Havok packfile.");

        int Section(int p_Section, int p_Field) => Raw(Start + c_HeaderSize + c_SectionSize * p_Section + 20 + 4 * p_Field);
        var s_Contents = Raw(Start + 24);
        var s_Names = -1;
        for (var i = 0; i < Raw(Start + 20); i++)
        {
            if (Text(p_Resource.AsSpan(Start + c_HeaderSize + c_SectionSize * i, 20)) == "__classnames__")
                s_Names = Start + Section(i, 0);
        }

        if (s_Names < 0)
            throw new InvalidDataException("The Havok packfile names no classes.");

        m_Data = Start + Section(s_Contents, 0);
        var (s_Local, s_Global, s_Virtual, s_End) = (Section(s_Contents, 1), Section(s_Contents, 2), Section(s_Contents, 3), Section(s_Contents, 4));
        foreach (var s_At in Rows(s_Local, s_Global, 8))
            m_Pointers[Raw(s_At)] = Raw(s_At + 4);
        foreach (var s_At in Rows(s_Global, s_Virtual, 12))
            m_Pointers[Raw(s_At)] = Raw(s_At + 8);
        foreach (var s_At in Rows(s_Virtual, s_End, 12))
            m_Classes[Raw(s_At)] = Text(p_Resource.AsSpan(s_Names + Raw(s_At + 8)));
    }

    /// <summary>Where the packfile starts in the resource.</summary>
    public int Start { get; }

    public IEnumerable<int> Objects(string p_Class) => m_Classes.Where(p_Object => p_Object.Value == p_Class).Select(p_Object => p_Object.Key);
    public string Class(int p_Object) => m_Classes.GetValueOrDefault(p_Object, "");

    public int? Pointer(int p_Offset) => m_Pointers.TryGetValue(p_Offset, out var s_Target) ? s_Target : null;
    public int Target(int p_Offset) => Pointer(p_Offset) ?? throw new InvalidDataException($"The Havok packfile has no pointer at {p_Offset:x}.");

    /// <summary>Where each element of an array starts.</summary>
    public IEnumerable<int> Array(int p_Offset, int p_Stride)
    {
        var s_Count = Int32(p_Offset + 4);
        var s_First = s_Count > 0 ? Target(p_Offset) : 0;
        return Enumerable.Range(0, s_Count).Select(i => s_First + i * p_Stride);
    }

    public int Int32(int p_Offset) => Raw(m_Data + p_Offset);
    public ushort UInt16(int p_Offset) => BinaryPrimitives.ReadUInt16LittleEndian(m_File.AsSpan(m_Data + p_Offset));
    public float Float(int p_Offset) => BitConverter.Int32BitsToSingle(Int32(p_Offset));
    public Vector3 Vector(int p_Offset) => new(Float(p_Offset), Float(p_Offset + 4), Float(p_Offset + 8));
    public Vector4 Vector4(int p_Offset) => new(Vector(p_Offset), Float(p_Offset + 12));
    public string Text(int p_Offset) => Text(m_File.AsSpan(m_Data + p_Offset));

    private int Raw(int p_Position) => BinaryPrimitives.ReadInt32LittleEndian(m_File.AsSpan(p_Position));

    private IEnumerable<int> Rows(int p_From, int p_To, int p_Size)
    {
        // The tables are padded with ones.
        for (var i = m_Data + p_From; i + p_Size <= m_Data + p_To && Raw(i) != -1; i += p_Size)
            yield return i;
    }

    private static string Text(ReadOnlySpan<byte> p_Data) => Encoding.Latin1.GetString(p_Data[..p_Data.IndexOf((byte)0)]);
}
