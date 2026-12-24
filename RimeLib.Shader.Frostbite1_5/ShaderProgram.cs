using System.Buffers.Binary;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Text;

namespace RimeLib.Shader.Frostbite1_5;

/// <summary>What a shader's constant table says of one of its constants.</summary>
/// <param name="Set">2: float registers, 3: samplers.</param>
public sealed record ShaderConstant(string Name, int Set, int Register, int Count)
{
    public const int Floats = 2;
    public const int Samplers = 3;
}

/// <summary>An input or output of a shader by its Direct3D 9 usage, e.g. 5 for a texture coordinate.</summary>
public readonly record struct ShaderSemantic(int Usage, int Index)
{
    public const int TexCoord = 5;
}

/// <summary>
/// A Direct3D 9 shader of model 3, run on the processor for one vertex or pixel at a time. Loops are not supported, and a
/// register addressed by another reads as if that one were zero: the first bone of a palette.
/// </summary>
public sealed class ShaderProgram
{
    private const uint c_CommentToken = 0xFFFE;
    private const uint c_EndToken = 0xFFFF;
    private const uint c_ConstantTable = 0x42415443; // CTAB
    private const int c_RegisterCount = 32;

    private enum Op
    {
        Nop = 0, Mov = 1, Add = 2, Sub = 3, Mad = 4, Mul = 5, Rcp = 6, Rsq = 7, Dp3 = 8, Dp4 = 9, Min = 10, Max = 11, Slt = 12, Sge = 13,
        Exp = 14, Log = 15, Lrp = 18, Frc = 19, Dcl = 31, Pow = 32, Crs = 33, Abs = 35, Nrm = 36, SinCos = 37, If = 40, Ifc = 41, Else = 42,
        EndIf = 43, Mova = 46, DefB = 47, DefI = 48, TexKill = 65, TexLd = 66, Def = 81, Cmp = 88, Dp2Add = 90, Dsx = 91, Dsy = 92,
        TexLdd = 93, TexLdl = 95,
    }

    private enum Register
    {
        Temp = 0, Input = 1, Const = 2, Address = 3, RasterOut = 4, AttributeOut = 5, Output = 6, ConstInt = 7, ColorOut = 8, DepthOut = 9,
        Sampler = 10, ConstBool = 14, Misc = 17,
    }

    private readonly record struct Source(Register Type, int Index, Vector128<int> Swizzle, int Modifier);

    private readonly record struct Instruction(Op Op, int Control, Register Type, int Index, Vector128<int> Mask, bool Saturate, Source A, Source B, Source C, int Jump);

    private readonly List<Instruction> m_Instructions = [];
    private readonly Dictionary<int, Vector4> m_Literals = [];
    private readonly Dictionary<int, ShaderSemantic> m_Inputs = [];
    private readonly Dictionary<int, ShaderSemantic> m_Outputs = [];

    public ShaderProgram(ReadOnlySpan<byte> p_Code)
    {
        IsPixelShader = p_Code[2] == 0xFF;
        Constants = ReadConstants(p_Code);
        ReadInstructions(p_Code);
    }

    public bool IsPixelShader { get; }
    public IReadOnlyList<ShaderConstant> Constants { get; }

    /// <summary>What the input registers hold.</summary>
    public IReadOnlyDictionary<int, ShaderSemantic> Inputs => m_Inputs;

    /// <summary>What the output registers of a vertex shader hold.</summary>
    public IReadOnlyDictionary<int, ShaderSemantic> Outputs => m_Outputs;

    /// <param name="Register">The number of the sampler.</param>
    public delegate Vector4 SampleTexture(int p_Sampler, Vector4 p_TexCoord);

    /// <summary>The registers of a run, which the next one of the same thread takes again.</summary>
    public sealed class State
    {
        public readonly Vector4[] Inputs = new Vector4[c_RegisterCount];
        public readonly Vector4[] Outputs = new Vector4[c_RegisterCount];
        public readonly Vector4[] Constants = new Vector4[256];
        internal readonly Vector4[] Temps = new Vector4[c_RegisterCount];

        /// <summary>Whether the pixel shader gave the pixel up.</summary>
        public bool IsKilled { get; internal set; }
    }

    /// <summary>A state with the literals of the shader in its constants.</summary>
    public State CreateState()
    {
        var s_State = new State();
        foreach (var (s_Register, s_Value) in m_Literals)
            s_State.Constants[s_Register] = s_Value;
        return s_State;
    }

    public void Run(State p_State, SampleTexture p_Sample)
    {
        p_State.IsKilled = false;
        for (var i = 0; i < m_Instructions.Count; i++)
        {
            var s_Instruction = m_Instructions[i];
            var a = Read(p_State, s_Instruction.A);
            var b = Read(p_State, s_Instruction.B);
            var c = Read(p_State, s_Instruction.C);
            Vector4 s_Value;
            switch (s_Instruction.Op)
            {
                case Op.If:
                    // Only the engine sets the boolean registers, and none is set here.
                    i = s_Instruction.Jump;
                    continue;
                case Op.Ifc:
                    if (!Compare(s_Instruction.Control, a.X, b.X))
                        i = s_Instruction.Jump;
                    continue;
                case Op.Else:
                    i = s_Instruction.Jump;
                    continue;
                case Op.EndIf:
                    continue;
                case Op.TexKill:
                    var s_Killer = p_State.Temps[s_Instruction.Index];
                    p_State.IsKilled |= s_Killer.X < 0 || s_Killer.Y < 0 || s_Killer.Z < 0;
                    continue;
                case Op.Mov or Op.Mova: s_Value = a; break;
                case Op.Add: s_Value = a + b; break;
                case Op.Sub: s_Value = a - b; break;
                case Op.Mad: s_Value = a * b + c; break;
                case Op.Mul: s_Value = a * b; break;
                case Op.Rcp: s_Value = new Vector4(a.X == 0 ? float.MaxValue : 1 / a.X); break;
                case Op.Rsq: s_Value = new Vector4(a.X == 0 ? float.MaxValue : 1 / MathF.Sqrt(MathF.Abs(a.X))); break;
                case Op.Dp3: s_Value = new Vector4(Dot3(a, b)); break;
                case Op.Dp4: s_Value = new Vector4(Vector4.Dot(a, b)); break;
                case Op.Min: s_Value = Vector4.Min(a, b); break;
                case Op.Max: s_Value = Vector4.Max(a, b); break;
                case Op.Slt: s_Value = Select(a, b, p_Less: true); break;
                case Op.Sge: s_Value = Select(a, b, p_Less: false); break;
                case Op.Exp: s_Value = new Vector4(MathF.Pow(2, a.X)); break;
                case Op.Log: s_Value = new Vector4(a.X == 0 ? -float.MaxValue : MathF.Log2(MathF.Abs(a.X))); break;
                case Op.Lrp: s_Value = a * (b - c) + c; break;
                case Op.Frc: s_Value = a - new Vector4(MathF.Floor(a.X), MathF.Floor(a.Y), MathF.Floor(a.Z), MathF.Floor(a.W)); break;
                case Op.Pow: s_Value = new Vector4(MathF.Pow(MathF.Abs(a.X), b.X)); break;
                case Op.Crs: s_Value = new Vector4(Vector3.Cross(new Vector3(a.X, a.Y, a.Z), new Vector3(b.X, b.Y, b.Z)), 0); break;
                case Op.Abs: s_Value = Vector4.Abs(a); break;
                case Op.Nrm: s_Value = Dot3(a, a) is > 0 and var s_Square ? a / MathF.Sqrt(s_Square) : a; break;
                case Op.SinCos: s_Value = new Vector4(MathF.Cos(a.X), MathF.Sin(a.X), 0, 0); break;
                case Op.Cmp:
                    s_Value = new Vector4(a.X >= 0 ? b.X : c.X, a.Y >= 0 ? b.Y : c.Y, a.Z >= 0 ? b.Z : c.Z, a.W >= 0 ? b.W : c.W);
                    break;
                case Op.Dp2Add: s_Value = new Vector4(a.X * b.X + a.Y * b.Y + c.X); break;
                case Op.Dsx or Op.Dsy: s_Value = Vector4.Zero; break;
                case Op.TexLd or Op.TexLdd or Op.TexLdl:
                    // A projected coordinate, by the control bits of a plain read.
                    var s_TexCoord = s_Instruction is { Op: Op.TexLd, Control: 1 } && a.W != 0 ? a / a.W : a;
                    s_Value = Vector128.Shuffle(p_Sample(s_Instruction.B.Index, s_TexCoord).AsVector128(), s_Instruction.B.Swizzle).AsVector4();
                    break;
                default: throw new NotSupportedException($"The shader has the instruction {s_Instruction.Op}.");
            }

            if (s_Instruction.Saturate)
                s_Value = Vector4.Clamp(s_Value, Vector4.Zero, Vector4.One);
            var s_File = s_Instruction.Type switch
            {
                Register.Temp => p_State.Temps,
                Register.Output or Register.ColorOut => p_State.Outputs,
                _ => null,
            };
            if (s_File != null)
                s_File[s_Instruction.Index] = Vector128.ConditionalSelect(s_Instruction.Mask, s_Value.AsVector128().AsInt32(), s_File[s_Instruction.Index].AsVector128().AsInt32()).AsSingle().AsVector4();
        }
    }

    private static float Dot3(Vector4 p_A, Vector4 p_B) => p_A.X * p_B.X + p_A.Y * p_B.Y + p_A.Z * p_B.Z;

    private static Vector4 Select(Vector4 p_A, Vector4 p_B, bool p_Less)
    {
        float One(float a, float b) => a < b == p_Less ? 1 : 0;
        return new Vector4(One(p_A.X, p_B.X), One(p_A.Y, p_B.Y), One(p_A.Z, p_B.Z), One(p_A.W, p_B.W));
    }

    private static bool Compare(int p_Control, float p_A, float p_B) => p_Control switch
    {
        1 => p_A > p_B,
        2 => p_A == p_B,
        3 => p_A >= p_B,
        4 => p_A < p_B,
        5 => p_A != p_B,
        6 => p_A <= p_B,
        _ => throw new NotSupportedException($"The shader has the comparison {p_Control}."),
    };

    private static Vector4 Read(State p_State, Source p_Source)
    {
        var s_Value = p_Source.Type switch
        {
            Register.Temp => p_State.Temps[p_Source.Index],
            Register.Input => p_State.Inputs[p_Source.Index],
            Register.Const => p_State.Constants[p_Source.Index],
            // Seen from the front.
            Register.Misc => Vector4.One,
            _ => Vector4.Zero,
        };

        s_Value = Vector128.Shuffle(s_Value.AsVector128(), p_Source.Swizzle).AsVector4();
        return p_Source.Modifier switch
        {
            0 => s_Value,
            1 => -s_Value,
            11 => Vector4.Abs(s_Value),
            12 => -Vector4.Abs(s_Value),
            _ => throw new NotSupportedException($"The shader has the source modifier {p_Source.Modifier}."),
        };
    }

    private static uint U32(ReadOnlySpan<byte> p_Data, int p_Offset) => BinaryPrimitives.ReadUInt32LittleEndian(p_Data[p_Offset..]);

    private void ReadInstructions(ReadOnlySpan<byte> p_Code)
    {
        for (var s_At = 4; s_At < p_Code.Length;)
        {
            var s_Token = U32(p_Code, s_At);
            s_At += 4;
            if ((s_Token & 0xFFFF) == c_EndToken)
                break;
            if ((s_Token & 0xFFFF) == c_CommentToken)
            {
                s_At += 4 * (int)(s_Token >> 16);
                continue;
            }

            var s_Operands = p_Code.Slice(s_At, 4 * (int)(s_Token >> 24 & 0xF));
            s_At += s_Operands.Length;
            if ((s_Token & 1 << 28) != 0)
                throw new NotSupportedException("The shader has a predicated instruction.");
            ReadInstruction((Op)(s_Token & 0xFFFF), (int)(s_Token >> 16 & 0xFF), s_Operands);
        }

        FindJumps();
    }

    private void ReadInstruction(Op p_Op, int p_Control, ReadOnlySpan<byte> p_Operands)
    {
        if (p_Op is Op.Nop or Op.DefB or Op.DefI)
            return;

        var s_At = 0;
        if (p_Op == Op.Dcl)
        {
            var s_Usage = U32(p_Operands, 0);
            var (s_Type, s_Index) = RegisterOf(U32(p_Operands, 4));
            var s_Semantic = new ShaderSemantic((int)(s_Usage & 0x1F), (int)(s_Usage >> 16 & 0xF));
            if (s_Type == Register.Input)
                m_Inputs[s_Index] = s_Semantic;
            else if (s_Type == Register.Output)
                m_Outputs[s_Index] = s_Semantic;
            return;
        }

        if (p_Op == Op.Def)
        {
            m_Literals[RegisterOf(U32(p_Operands, 0)).Index] = new Vector4(BinaryPrimitives.ReadSingleLittleEndian(p_Operands[4..]),
                BinaryPrimitives.ReadSingleLittleEndian(p_Operands[8..]), BinaryPrimitives.ReadSingleLittleEndian(p_Operands[12..]),
                BinaryPrimitives.ReadSingleLittleEndian(p_Operands[16..]));
            return;
        }

        var (s_TargetType, s_TargetIndex, s_Mask, s_Saturate) = (Register.Misc, 0, Vector128<int>.Zero, false);
        if (p_Op is not (Op.If or Op.Ifc or Op.Else or Op.EndIf))
        {
            var s_Token = U32(p_Operands, 0);
            s_At = 4;
            (s_TargetType, s_TargetIndex) = RegisterOf(s_Token);
            var s_Bits = s_Token >> 16;
            s_Mask = Vector128.Create(-(int)(s_Bits & 1), -(int)(s_Bits >> 1 & 1), -(int)(s_Bits >> 2 & 1), -(int)(s_Bits >> 3 & 1));
            s_Saturate = (s_Token >> 20 & 1) != 0;
            if ((s_Token >> 24 & 0xF) != 0)
                throw new NotSupportedException("The shader shifts a result.");
        }

        Span<Source> s_Sources = stackalloc Source[4];
        for (var i = 0; s_At < p_Operands.Length && i < s_Sources.Length; i++)
        {
            var s_Token = U32(p_Operands, s_At);
            var (s_Type, s_Index) = RegisterOf(s_Token);
            var s_Swizzle = (int)(s_Token >> 16 & 0xFF);
            s_Sources[i] = new Source(s_Type, s_Index, Vector128.Create(s_Swizzle & 3, s_Swizzle >> 2 & 3, s_Swizzle >> 4 & 3, s_Swizzle >> 6 & 3), (int)(s_Token >> 24 & 0xF));
            // A relative address has a token of its own.
            s_At += (s_Token & 1 << 13) != 0 ? 8 : 4;
        }

        m_Instructions.Add(new Instruction(p_Op, p_Control, s_TargetType, s_TargetIndex, s_Mask, s_Saturate, s_Sources[0], s_Sources[1], s_Sources[2], 0));
    }

    private static (Register Type, int Index) RegisterOf(uint p_Token) => ((Register)(p_Token >> 28 & 7 | p_Token >> 8 & 0x18), (int)(p_Token & 0x7FF));

    /// <summary>Tells each branch where it goes on when it is not taken.</summary>
    private void FindJumps()
    {
        var s_Open = new Stack<int>();
        for (var i = 0; i < m_Instructions.Count; i++)
        {
            if (m_Instructions[i].Op is Op.Else or Op.EndIf)
            {
                var s_From = s_Open.Pop();
                m_Instructions[s_From] = m_Instructions[s_From] with { Jump = i };
            }

            if (m_Instructions[i].Op is Op.If or Op.Ifc or Op.Else)
                s_Open.Push(i);
        }
    }

    /// <summary>The constant table that the compiler left in the shader.</summary>
    private static List<ShaderConstant> ReadConstants(ReadOnlySpan<byte> p_Code)
    {
        var s_Result = new List<ShaderConstant>();
        for (var s_At = 4; s_At + 8 <= p_Code.Length;)
        {
            var s_Token = U32(p_Code, s_At);
            if ((s_Token & 0xFFFF) != c_CommentToken)
                break;
            var s_Comment = p_Code.Slice(s_At + 4, 4 * (int)(s_Token >> 16));
            s_At += 4 + s_Comment.Length;
            if (U32(s_Comment, 0) != c_ConstantTable)
                continue;

            var s_Table = s_Comment[4..];
            var s_Constants = s_Table[(int)U32(s_Table, 16)..];
            for (var i = 0; i < U32(s_Table, 12); i++)
            {
                var s_Constant = s_Constants.Slice(20 * i, 20);
                var s_Name = s_Table[(int)U32(s_Constant, 0)..];
                s_Result.Add(new ShaderConstant(Encoding.Latin1.GetString(s_Name[..s_Name.IndexOf((byte)0)]), BinaryPrimitives.ReadUInt16LittleEndian(s_Constant[4..]),
                    BinaryPrimitives.ReadUInt16LittleEndian(s_Constant[6..]), BinaryPrimitives.ReadUInt16LittleEndian(s_Constant[8..])));
            }
        }

        return s_Result;
    }
}
