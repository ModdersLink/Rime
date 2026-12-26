using System.Buffers.Binary;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;

namespace RimeLib.Shader.Frostbite1_5;

/// <param name="Format">1 to 4: that many floats; 5 to 8: that many halves; 12: four bytes; 15, 19: two shorts; 21: four shorts.</param>
/// <param name="Usage">0: none of the others, 1: position, 2: bone indices, 3: bone weights, 4: normal, 5: tangent, 6: binormal, 7: binormal sign.</param>
public readonly record struct GeometryElement(byte Format, byte Usage, byte Offset, byte Stream)
{
    public const byte Generic = 0;
    public const byte Position = 1;
    public const byte Normal = 4;
    public const byte Tangent = 5;
    public const byte Binormal = 6;
}

/// <summary>The vertex layout a mesh subset is drawn with.</summary>
public sealed record GeometryLayout(IReadOnlyList<GeometryElement> Elements, int Stride);

/// <param name="Offset">Where the element is in a vertex of its stream.</param>
/// <param name="Format">The Direct3D 9 declaration type: 0 to 3 that many floats and one more, 15 and 16 two and four halves.</param>
public readonly record struct DeclarationElement(int Stream, int Offset, int Format, ShaderSemantic Semantic);

/// <summary>One way a material is drawn: a pass with its shaders and the textures by the sampler registers that read them.</summary>
/// <param name="Fragment">The name of the shader fragment, which tells the passes apart.</param>
/// <param name="Declaration">Where the inputs of the vertex shader are in a vertex.</param>
/// <param name="Constants">The values that the material gives to constants of its pixel shader, by their registers.</param>
public sealed record MaterialPass(string Fragment, IReadOnlyDictionary<int, string> Textures, uint State, int AlphaReference, GeometryLayout? Layout,
    ShaderProgram VertexShader, IReadOnlyList<DeclarationElement> Declaration, ShaderProgram PixelShader, IReadOnlyDictionary<int, Vector4> Constants)
{
    public bool IsAlphaTested => (State & 0x10) != 0;
    public bool IsTwoSided => (State & 0x40) != 0;
    public bool IsBlended => (State & 0xFFFC00) != 0;

    /// <summary>Whether it only adds light to what is behind it, as flames and cones of light do.</summary>
    public bool IsAdditive => (State & 0xC00) == 0x800;

    /// <summary>Whether the light of the sun and the sky falls on it.</summary>
    public bool IsLit => PixelShader.Constants.Any(p_C => p_C.Name.StartsWith("outdoorLight", StringComparison.Ordinal));
}

/// <summary>
/// A Frostbite 1.5 Direct3D 9 shader database: every way each material of a level is drawn. A material is named by a mesh or
/// other asset and one of its surface shaders.
/// </summary>
public sealed class ShaderDatabase
{
    private const int c_TextureSize = 140;
    private const int c_ConstantSize = 56;
    private const int c_DynamicSize = 40;
    private const uint c_Version = 0x78;

    private readonly byte[] m_Data;
    private readonly List<(Dictionary<int, string> Textures, Dictionary<int, Vector4> Constants)> m_States = [];
    private readonly List<(Lazy<ShaderProgram> Program, DeclarationElement[] Declaration)> m_VertexShaders = [];
    private readonly List<Lazy<ShaderProgram>> m_PixelShaders = [];
    private readonly Dictionary<Guid, List<int>> m_Rows = [];
    private readonly List<(int VertexShader, int PixelShader, int PixelState, uint Flags, int Reference, Guid Fragment, Guid Geometry)> m_Solutions = [];
    private readonly Dictionary<Guid, GeometryLayout> m_Layouts = [];
    private readonly Dictionary<string, Guid> m_Materials = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<Guid, string> m_Fragments = [];
    private int m_Position;

    public ShaderDatabase(byte[] p_Data)
    {
        m_Data = p_Data;
        if (U32() != c_Version || U8() != 0)
            throw new InvalidDataException("not a Frostbite 1.5 shader database");

        ReadStates();
        for (var i = Count(); i > 0; i--)
            m_Position += 4 * BinaryPrimitives.ReadUInt16LittleEndian(m_Data.AsSpan(m_Position)) + 4;
        for (var i = Count(); i > 0; i--)
            Skip(4 * Count());

        ReadVertexShaders();
        ReadPixelShaders();
        ReadSolutions();
        for (var i = Count(); i > 0; i--)
        {
            var s_Id = Hash();
            m_Layouts[s_Id] = ReadLayout(m_Data.AsSpan(m_Position, 73));
            m_Position += 73;
        }

        foreach (var (s_Name, s_Id) in ReadNames())
            m_Materials[s_Name] = s_Id;
        foreach (var (s_Name, s_Id) in ReadNames())
            m_Fragments[s_Id] = s_Name;
        ReadNames();
        for (var i = Count(); i > 0; i--)
        {
            m_Position += 16;
            Skip(2 * Count());
        }

        if (m_Position != m_Data.Length)
            throw new InvalidDataException($"The shader database was read to {m_Position} of its {m_Data.Length} bytes.");
    }

    public IReadOnlyCollection<string> Materials => m_Materials.Keys;

    /// <summary>The ways the material is drawn, none when the database does not have it.</summary>
    public IEnumerable<MaterialPass> Passes(string p_Material)
    {
        if (!m_Materials.TryGetValue(p_Material, out var s_Id) || !m_Rows.TryGetValue(s_Id, out var s_Rows))
            yield break;

        foreach (var s_Row in s_Rows)
        {
            var s_Solution = m_Solutions[s_Row];
            var (s_Textures, s_Constants) = m_States[s_Solution.PixelState];
            var (s_VertexShader, s_Declaration) = m_VertexShaders[s_Solution.VertexShader];
            yield return new MaterialPass(m_Fragments.GetValueOrDefault(s_Solution.Fragment, ""), s_Textures, s_Solution.Flags, s_Solution.Reference,
                m_Layouts.GetValueOrDefault(s_Solution.Geometry), s_VertexShader.Value, s_Declaration, m_PixelShaders[s_Solution.PixelShader].Value, s_Constants);
        }
    }

    // The argument may move the position too, which an assignment to it would undo.
    private void Skip(int p_Count) => m_Position += p_Count;

    private byte U8() => m_Data[m_Position++];

    private uint U32()
    {
        m_Position += 4;
        return BinaryPrimitives.ReadUInt32LittleEndian(m_Data.AsSpan(m_Position - 4));
    }

    private int Count() => checked((int)U32());

    private Guid Hash()
    {
        m_Position += 16;
        return new Guid(m_Data.AsSpan(m_Position - 16, 16));
    }

    private static string Text(ReadOnlySpan<byte> p_Data)
    {
        var s_End = p_Data.IndexOf((byte)0);
        return Encoding.Latin1.GetString(s_End < 0 ? p_Data : p_Data[..s_End]);
    }

    private void ReadStates()
    {
        for (var i = Count(); i > 0; i--)
        {
            var s_Record = m_Data.AsSpan(m_Position);
            var s_Size = BinaryPrimitives.ReadInt32LittleEndian(s_Record);
            var s_First = BinaryPrimitives.ReadInt32LittleEndian(s_Record[8..]);
            var s_Constants = BinaryPrimitives.ReadInt32LittleEndian(s_Record[12..]);
            var s_Dynamic = BinaryPrimitives.ReadInt32LittleEndian(s_Record[16..]);
            var (s_TextureCount, s_ConstantCount, s_DynamicCount) = (s_Record[27], s_Record[28], s_Record[29]);
            if (s_Constants != s_First + c_TextureSize * s_TextureCount || s_Dynamic != s_Constants + c_ConstantSize * s_ConstantCount ||
                BinaryPrimitives.ReadInt32LittleEndian(s_Record[20..]) != s_Dynamic + c_DynamicSize * s_DynamicCount)
                throw new InvalidDataException($"The state at {m_Position} of the shader database has another layout.");

            var s_Textures = new Dictionary<int, string>();
            for (var j = 0; j < s_TextureCount; j++)
            {
                var s_Texture = s_Record.Slice(s_First + c_TextureSize * j, c_TextureSize);
                s_Textures.TryAdd(s_Texture[0], Text(s_Texture[4..]));
            }

            var s_Values = new Dictionary<int, Vector4>();
            for (var j = 0; j < s_ConstantCount; j++)
            {
                var s_Constant = s_Record.Slice(s_Constants + c_ConstantSize * j, c_ConstantSize);
                s_Values[s_Constant[36]] = new Vector4(MemoryMarshal.Cast<byte, float>(s_Constant[40..]));
            }

            m_States.Add((s_Textures, s_Values));
            m_Position += s_Size;
        }
    }

    private Lazy<ShaderProgram> ReadShader(byte p_Stage)
    {
        m_Position += 16;
        var s_Code = m_Data.AsMemory(m_Position + 5, Count() - 1);
        if (s_Code.Span[2] != p_Stage || s_Code.Span[3] != 0xFF)
            throw new InvalidDataException("The shader database is not one for Direct3D 9.");
        m_Position += 1 + s_Code.Length;
        return new Lazy<ShaderProgram>(() => new ShaderProgram(s_Code.Span));
    }

    private void ReadVertexShaders()
    {
        const int c_End = 0xFF;
        for (var i = Count(); i > 0; i--)
        {
            var s_Program = ReadShader(0xFE);
            m_Position += 12;
            var s_Elements = m_Data.AsMemory(m_Position + 4, 8 * Count());
            m_Position += s_Elements.Length;
            var s_Declaration = new List<DeclarationElement>();
            for (var s_Element = s_Elements.Span; s_Element.Length > 0 && s_Element[0] != c_End; s_Element = s_Element[8..])
                s_Declaration.Add(new DeclarationElement(s_Element[0], BinaryPrimitives.ReadUInt16LittleEndian(s_Element[2..]), s_Element[4], new ShaderSemantic(s_Element[6], s_Element[7])));
            m_VertexShaders.Add((s_Program, s_Declaration.ToArray()));
        }
    }

    private void ReadPixelShaders()
    {
        for (var i = Count(); i > 0; i--)
        {
            m_PixelShaders.Add(ReadShader(0xFF));
            m_Position += 12;
        }
    }

    private void ReadSolutions()
    {
        var s_Count = Count();
        var s_Solutions = m_Data.AsSpan(m_Position, 48 * s_Count);
        m_Position += s_Solutions.Length;
        if (Count() != s_Count)
            throw new InvalidDataException("The shader database has another number of keys than of solutions.");

        for (var i = 0; i < s_Count; i++)
        {
            var s_Solution = s_Solutions.Slice(48 * i, 48);
            var s_Material = Hash();
            var s_Fragment = Hash();
            var s_Geometry = Hash();
            m_Position += 40;
            m_Solutions.Add((BinaryPrimitives.ReadInt32LittleEndian(s_Solution[32..]), BinaryPrimitives.ReadInt32LittleEndian(s_Solution[36..]), BinaryPrimitives.ReadInt32LittleEndian(s_Solution[44..]),
                BinaryPrimitives.ReadUInt32LittleEndian(s_Solution[16..]), BinaryPrimitives.ReadInt32LittleEndian(s_Solution[20..]), s_Fragment, s_Geometry));
            if (!m_Rows.TryGetValue(s_Material, out var s_Rows))
                m_Rows[s_Material] = s_Rows = [];
            s_Rows.Add(i);
        }
    }

    private static GeometryLayout ReadLayout(ReadOnlySpan<byte> p_Record)
    {
        var s_Elements = new GeometryElement[p_Record[64]];
        for (var i = 0; i < s_Elements.Length; i++)
            s_Elements[i] = new(p_Record[4 * i], p_Record[4 * i + 1], p_Record[4 * i + 2], p_Record[4 * i + 3]);
        return new GeometryLayout(s_Elements, p_Record[69]);
    }

    private List<(string Name, Guid Id)> ReadNames()
    {
        var s_Names = new List<(string, Guid)>();
        for (var i = Count(); i > 0; i--)
        {
            var s_Name = Text(m_Data.AsSpan(m_Position));
            m_Position += s_Name.Length + 1;
            s_Names.Add((s_Name, Hash()));
        }

        return s_Names;
    }
}
