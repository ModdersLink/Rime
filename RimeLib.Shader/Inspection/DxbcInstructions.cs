using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace RimeLib.Shader.Inspection;

/// <summary>A chunk of a DXBC container and where its data starts and ends in the bytecode.</summary>
public sealed record DxbcChunk(string Tag, int Offset, int Size);

public enum OperandComponents
{
    None,
    Scalar,
    Mask,
    Swizzle,
    Select,
}

/// <summary>
/// An index of an operand: an immediate, a register that adds to it, or both. Relative is set when the index is read from
/// another register at run time.
/// </summary>
public sealed record OperandIndex(long Immediate, DxbcOperand? Relative);

/// <summary>
/// One operand as the tokens store it. Components lists the lanes as indices 0-3: the written lanes of a mask, the four
/// source lanes of a swizzle, or the one lane of a select. A scalar operand (one component, such as oMask) has lane 0. Values holds the raw 32-bit words of an immediate.
/// </summary>
public sealed record DxbcOperand(
    string Type,
    int TypeCode,
    IReadOnlyList<OperandIndex> Indices,
    OperandComponents Mode,
    IReadOnlyList<int> Components,
    bool Negate,
    bool Absolute,
    IReadOnlyList<uint>? Values)
{
    /// <summary>The register the operand names, for example r0 or cb1[2], with the indices but no components.</summary>
    public string Register => DxbcInstructions.FormatRegister(this);

    public bool IsRelative => Indices.Any(p_Index => p_Index.Relative != null);
}

/// <summary>
/// One instruction or declaration of a program: its index, where its tokens are in the bytecode, and how it decodes.
/// Controls holds the opcode-specific bits (11-23) of the opcode token. ResourceDimension and ReturnType come from the
/// extended opcode tokens, Offsets from the sample controls. Tokens holds what is not decoded as operands, for example
/// the extra words of a declaration.
/// </summary>
public sealed record DxbcInstruction(
    int Index,
    int Offset,
    int Length,
    int Opcode,
    string Name,
    bool IsDeclaration,
    int Controls,
    bool Saturate,
    bool? TestNonZero,
    int? Precise,
    string? ResourceDimension,
    IReadOnlyList<string>? ReturnType,
    IReadOnlyList<int>? Offsets,
    IReadOnlyList<DxbcOperand> Operands,
    IReadOnlyList<uint> Tokens,
    string Text);

/// <summary>
/// A program decoded token by token: its stage and model, the chunks of its container, and every instruction and
/// declaration with its byte range. Covered counts the bytes of the program chunk the instructions span together with the
/// version and length tokens, so it equals the chunk size when nothing was skipped.
/// </summary>
public sealed record DxbcProgram(
    string Stage,
    int MajorVersion,
    int MinorVersion,
    string Profile,
    IReadOnlyList<DxbcChunk> Chunks,
    DxbcChunk Program,
    IReadOnlyList<DxbcInstruction> Instructions,
    int Covered);

/// <summary>
/// Decodes the shader model 4 and 5 tokens of a DXBC program (SHDR or SHEX). Each instruction keeps its offset in the
/// whole bytecode, so a consumer can always point back at the original bytes.
/// </summary>
public static class DxbcInstructions
{
    const int c_CustomData = 0x35;

    static readonly string[] s_Opcodes =
    [
        "add", "and", "break", "breakc", "call", "callc", "case", "continue", "continuec", "cut", "default", "deriv_rtx", "deriv_rty",
        "discard", "div", "dp2", "dp3", "dp4", "else", "emit", "emitthencut", "endif", "endloop", "endswitch", "eq", "exp", "frc", "ftoi",
        "ftou", "ge", "iadd", "if", "ieq", "ige", "ilt", "imad", "imax", "imin", "imul", "ine", "ineg", "ishl", "ishr", "itof", "label",
        "ld", "ld_ms", "log", "loop", "lt", "mad", "min", "max", "customdata", "mov", "movc", "mul", "ne", "nop", "not", "or", "resinfo",
        "ret", "retc", "round_ne", "round_ni", "round_pi", "round_z", "rsq", "sample", "sample_c", "sample_c_lz", "sample_l", "sample_d",
        "sample_b", "sqrt", "switch", "sincos", "udiv", "ult", "uge", "umul", "umad", "umax", "umin", "ushr", "utof", "xor",
        "dcl_resource", "dcl_constantbuffer", "dcl_sampler", "dcl_indexrange", "dcl_outputtopology", "dcl_inputprimitive",
        "dcl_maxout", "dcl_input", "dcl_input_sgv", "dcl_input_siv", "dcl_input_ps", "dcl_input_ps_sgv", "dcl_input_ps_siv",
        "dcl_output", "dcl_output_sgv", "dcl_output_siv", "dcl_temps", "dcl_indexableTemp", "dcl_globalFlags", "reserved0", "lod",
        "gather4", "sample_pos", "sample_info", "reserved1", "hs_decls", "hs_control_point_phase", "hs_fork_phase", "hs_join_phase",
        "emit_stream", "cut_stream", "emitthencut_stream", "fcall", "bufinfo", "deriv_rtx_coarse", "deriv_rtx_fine",
        "deriv_rty_coarse", "deriv_rty_fine", "gather4_c", "gather4_po", "gather4_po_c", "rcp", "f32tof16", "f16tof32", "uaddc",
        "usubb", "countbits", "firstbit_hi", "firstbit_lo", "firstbit_shi", "ubfe", "ibfe", "bfi", "bfrev", "swapc", "dcl_stream",
        "dcl_function_body", "dcl_function_table", "dcl_interface", "dcl_input_control_point_count", "dcl_output_control_point_count",
        "dcl_tessellator_domain", "dcl_tessellator_partitioning", "dcl_tessellator_output_primitive", "dcl_hs_max_tessfactor",
        "dcl_hs_fork_phase_instance_count", "dcl_hs_join_phase_instance_count", "dcl_thread_group", "dcl_uav_typed", "dcl_uav_raw",
        "dcl_uav_structured", "dcl_tgsm_raw", "dcl_tgsm_structured", "dcl_resource_raw", "dcl_resource_structured", "ld_uav_typed",
        "store_uav_typed", "ld_raw", "store_raw", "ld_structured", "store_structured", "atomic_and", "atomic_or", "atomic_xor",
        "atomic_cmp_store", "atomic_iadd", "atomic_imax", "atomic_imin", "atomic_umax", "atomic_umin", "imm_atomic_alloc",
        "imm_atomic_consume", "imm_atomic_iadd", "imm_atomic_and", "imm_atomic_or", "imm_atomic_xor", "imm_atomic_exch",
        "imm_atomic_cmp_exch", "imm_atomic_imax", "imm_atomic_imin", "imm_atomic_umax", "imm_atomic_umin", "sync", "dadd", "dmax",
        "dmin", "dmul", "deq", "dge", "dlt", "dne", "dmov", "dmovc", "dtof", "ftod", "eval_snapped", "eval_sample_index",
        "eval_centroid", "dcl_gs_instance_count", "abort", "debug_break", "reserved2", "ddiv", "dfma", "drcp", "msad", "dtoi", "dtou",
        "itod", "utod",
    ];

    static readonly string[] s_OperandTypes =
    [
        "r", "v", "o", "x", "l", "d", "s", "t", "cb", "icb", "label", "vPrim", "oDepth", "null", "rasterizer", "oMask", "m", "fb", "ft",
        "fp", "fi", "fo", "vOutputControlPointID", "vForkInstanceID", "vJoinInstanceID", "vicp", "vocp", "vpc", "vDomain", "this", "u",
        "g", "vThreadID", "vThreadGroupID", "vThreadIDInGroup", "vCoverage", "vThreadIDInGroupFlattened", "vGSInstanceID", "oDepthGE",
        "oDepthLE", "vCycleCounter",
    ];

    static readonly string[] s_Dimensions =
    [
        "unknown", "buffer", "texture1d", "texture2d", "texture2dms", "texture3d", "texturecube", "texture1darray", "texture2darray",
        "texture2dmsarray", "texturecubearray", "raw_buffer", "structured_buffer",
    ];

    static readonly string[] s_ReturnTypes = ["", "unorm", "snorm", "sint", "uint", "float", "mixed", "double", "continued", "unused"];

    static readonly string[] s_Interpolation =
        ["", "constant", "linear", "linear centroid", "linear noperspective", "linear noperspective centroid", "linear sample", "linear noperspective sample"];

    static readonly string[] s_GlobalFlags =
    [
        "refactoringAllowed", "enableDoublePrecisionFloatOps", "forceEarlyDepthStencil", "enableRawAndStructuredBuffers", "skipOptimization",
        "enableMinimumPrecision", "enable11_1DoubleExtensions", "enable11_1ShaderExtensions",
    ];

    const string c_Lanes = "xyzw";

    /// <summary>The chunks of a DXBC container, with offsets of their data in the bytecode.</summary>
    public static IReadOnlyList<DxbcChunk> ReadChunks(byte[] p_Bytecode)
    {
        if (p_Bytecode.Length < 32 || Encoding.ASCII.GetString(p_Bytecode, 0, 4) != "DXBC")
            throw new InvalidDataException("Not a DXBC container.");

        var s_Count = BinaryPrimitives.ReadInt32LittleEndian(p_Bytecode.AsSpan(28));
        if (s_Count < 0 || 32 + 4L * s_Count > p_Bytecode.Length)
            throw new InvalidDataException($"The container claims {s_Count} chunks.");

        var s_Chunks = new List<DxbcChunk>();
        for (var i = 0; i < s_Count; i++)
        {
            var s_Header = BinaryPrimitives.ReadInt32LittleEndian(p_Bytecode.AsSpan(32 + 4 * i));
            if (s_Header < 0 || s_Header + 8L > p_Bytecode.Length)
                throw new InvalidDataException($"Chunk {i} starts outside the container.");

            var s_Size = BinaryPrimitives.ReadInt32LittleEndian(p_Bytecode.AsSpan(s_Header + 4));
            if (s_Size < 0 || s_Header + 8L + s_Size > p_Bytecode.Length)
                throw new InvalidDataException($"Chunk {i} ends outside the container.");

            s_Chunks.Add(new DxbcChunk(Encoding.ASCII.GetString(p_Bytecode, s_Header, 4), s_Header + 8, s_Size));
        }

        return s_Chunks;
    }

    /// <summary>Decodes the program chunk. Throws InvalidDataException at the first token that does not decode.</summary>
    public static DxbcProgram Read(byte[] p_Bytecode)
    {
        var s_Chunks = ReadChunks(p_Bytecode);
        var s_Program = s_Chunks.FirstOrDefault(p_Chunk => p_Chunk.Tag is "SHDR" or "SHEX")
            ?? throw new InvalidDataException("The bytecode has no SHDR or SHEX chunk.");

        var s_Tokens = new uint[s_Program.Size / 4];
        for (var i = 0; i < s_Tokens.Length; i++)
            s_Tokens[i] = BinaryPrimitives.ReadUInt32LittleEndian(p_Bytecode.AsSpan(s_Program.Offset + 4 * i));

        if (s_Tokens.Length < 2 || s_Tokens[1] > s_Tokens.Length)
            throw new InvalidDataException("The program is longer than its chunk.");

        var s_Stage = (s_Tokens[0] >> 16) switch
        {
            0 => "ps",
            1 => "vs",
            2 => "gs",
            3 => "hs",
            4 => "ds",
            5 => "cs",
            var s_Other => throw new InvalidDataException($"Unknown shader stage {s_Other}."),
        };
        var s_Major = (int)(s_Tokens[0] >> 4) & 0xf;
        var s_Minor = (int)s_Tokens[0] & 0xf;

        var s_Instructions = new List<DxbcInstruction>();
        var s_Position = 2;
        var s_End = (int)s_Tokens[1];
        while (s_Position < s_End)
        {
            var s_Instruction = Decode(s_Tokens, s_Position, s_End, s_Instructions.Count, s_Program.Offset);
            s_Instructions.Add(s_Instruction);
            s_Position += s_Instruction.Length / 4;
        }

        return new DxbcProgram(s_Stage, s_Major, s_Minor, $"{s_Stage}_{s_Major}_{s_Minor}", s_Chunks, s_Program, s_Instructions,
            8 + s_Instructions.Sum(p_Instruction => p_Instruction.Length));
    }

    /// <summary>The name of a decoded instruction's opcode, or opcode_N where the table has none.</summary>
    public static string OpcodeName(int p_Opcode) => p_Opcode < s_Opcodes.Length ? s_Opcodes[p_Opcode] : $"opcode_{p_Opcode}";

    /// <summary>The opcode with the given name, or -1.</summary>
    public static int OpcodeOf(string p_Name) => Array.IndexOf(s_Opcodes, p_Name);

    public static bool IsDeclaration(int p_Opcode) => p_Opcode is >= 0x58 and <= 0x6a or >= 0x8f and <= 0xa2 or 0xce;

    static DxbcInstruction Decode(uint[] p_Tokens, int p_Start, int p_End, int p_Index, int p_ChunkOffset)
    {
        var s_Token = p_Tokens[p_Start];
        var s_Opcode = (int)(s_Token & 0x7ff);
        var s_Length = s_Opcode == c_CustomData ? (int)p_Tokens[p_Start + 1] : (int)(s_Token >> 24) & 0x7f;
        if (s_Length == 0 || p_Start + s_Length > p_End)
            throw new InvalidDataException($"Instruction {p_Index} ({OpcodeName(s_Opcode)}) at token {p_Start} has length {s_Length}.");

        var s_Offset = p_ChunkOffset + 4 * p_Start;
        var s_Name = OpcodeName(s_Opcode);
        var s_Controls = (int)(s_Token >> 11) & 0x1fff;
        var s_Next = p_Start + 1;
        var s_InstructionEnd = p_Start + s_Length;

        if (s_Opcode == c_CustomData)
        {
            var s_Data = p_Tokens[(p_Start + 2)..s_InstructionEnd];
            var s_Class = (int)(s_Token >> 11);
            var s_Text = s_Class == 3
                ? "dcl_immediateConstantBuffer { " + string.Join(", ", s_Data.Select(FormatHex)) + " }"
                : $"customdata class {s_Class}, {s_Data.Length} words";
            return new DxbcInstruction(p_Index, s_Offset, 4 * s_Length, s_Opcode, s_Class == 3 ? "dcl_immediateConstantBuffer" : s_Name,
                true, s_Class, false, null, null, null, null, null, [], s_Data, s_Text);
        }

        string? s_Dimension = null;
        string[]? s_ReturnType = null;
        int[]? s_SampleOffsets = null;
        var s_Extended = (s_Token & 0x80000000) != 0;
        while (s_Extended)
        {
            var s_Word = p_Tokens[s_Next++];
            s_Extended = (s_Word & 0x80000000) != 0;
            switch (s_Word & 0x3f)
            {
                case 1:
                    s_SampleOffsets = [SignExtend4(s_Word >> 9), SignExtend4(s_Word >> 13), SignExtend4(s_Word >> 17)];
                    break;
                case 2:
                    s_Dimension = Dimension((int)(s_Word >> 6) & 0x1f);
                    break;
                case 3:
                    s_ReturnType = Enumerable.Range(0, 4).Select(i => ReturnType((int)(s_Word >> (6 + 4 * i)) & 0xf)).ToArray();
                    break;
                default:
                    throw new InvalidDataException($"Instruction {p_Index} has an unknown extended opcode token {s_Word:x8}.");
            }
        }

        var s_IsDeclaration = IsDeclaration(s_Opcode);
        var s_Operands = new List<DxbcOperand>();
        var s_Rest = Array.Empty<uint>();

        if (s_IsDeclaration)
        {
            // Declarations that carry no operand store only words; the rest store one operand first.
            if (s_Opcode is not (0x68 or 0x69 or 0x6a or 0x5c or 0x5d or 0x5e or 0x93 or 0x94 or 0x95 or 0x96 or 0x97 or 0x98 or 0x99 or 0x9a
                or 0x9b or 0xce or 0x91) && s_Next < s_InstructionEnd)
                s_Operands.Add(ReadOperand(p_Tokens, ref s_Next, s_InstructionEnd, p_Index));

            // dcl_indexrange, dcl_function_table and the like carry a second count or list after the operand.
            s_Rest = p_Tokens[s_Next..s_InstructionEnd];
        }
        else
        {
            while (s_Next < s_InstructionEnd)
                s_Operands.Add(ReadOperand(p_Tokens, ref s_Next, s_InstructionEnd, p_Index));
        }

        var s_Saturate = !s_IsDeclaration && (s_Token & 0x2000) != 0;
        bool? s_Test = s_Opcode is 3 or 5 or 8 or 13 or 31 or 63 ? (s_Token & 0x40000) != 0 : null;
        int? s_Precise = !s_IsDeclaration && (s_Token >> 19 & 0xf) != 0 ? (int)(s_Token >> 19) & 0xf : null;

        var s_Instruction = new DxbcInstruction(p_Index, s_Offset, 4 * s_Length, s_Opcode, s_Name, s_IsDeclaration, s_Controls, s_Saturate,
            s_Test, s_Precise, s_Dimension, s_ReturnType, s_SampleOffsets, s_Operands, s_Rest, "");
        return s_Instruction with { Text = Format(s_Instruction) };
    }

    /// <summary>
    /// The tokens of an instruction or declaration, written from its decoded fields: the inverse of decoding for every
    /// form the decoder keeps. Length comes from the operands, so a changed operand changes it.
    /// </summary>
    public static uint[] Encode(DxbcInstruction p_Instruction)
    {
        if (p_Instruction.Opcode == c_CustomData)
            return [(uint)c_CustomData | (uint)p_Instruction.Controls << 11, (uint)(2 + p_Instruction.Tokens.Count), ..p_Instruction.Tokens];

        var s_Extended = new List<uint>();
        if (p_Instruction.Offsets is { } s_Offsets)
            s_Extended.Add(1u | ((uint)s_Offsets[0] & 0xf) << 9 | ((uint)s_Offsets[1] & 0xf) << 13 | ((uint)s_Offsets[2] & 0xf) << 17);
        if (p_Instruction.ResourceDimension is { } s_Dimension)
            s_Extended.Add(2u | (uint)Array.IndexOf(s_Dimensions, s_Dimension) << 6);
        if (p_Instruction.ReturnType is { } s_ReturnType)
            s_Extended.Add(3u | (uint)Enumerable.Range(0, 4).Sum(i => Array.IndexOf(s_ReturnTypes, s_ReturnType[i]) << (6 + 4 * i)));
        for (var i = 0; i < s_Extended.Count - 1; i++)
            s_Extended[i] |= 0x80000000;

        var s_Body = new List<uint>(s_Extended);
        foreach (var s_Operand in p_Instruction.Operands)
            WriteOperand(s_Operand, s_Body);
        s_Body.AddRange(p_Instruction.Tokens);

        var s_Token = (uint)p_Instruction.Opcode | (uint)p_Instruction.Controls << 11 | (uint)(s_Body.Count + 1) << 24;
        if (s_Extended.Count > 0)
            s_Token |= 0x80000000;
        return [s_Token, ..s_Body];
    }

    static void WriteOperand(DxbcOperand p_Operand, List<uint> p_Tokens)
    {
        var s_Token = (uint)p_Operand.TypeCode << 12 | (uint)p_Operand.Indices.Count << 20;
        s_Token |= p_Operand.Mode switch
        {
            OperandComponents.None => 0u,
            OperandComponents.Scalar => 1u,
            OperandComponents.Mask => 2u | (uint)p_Operand.Components.Sum(p_Lane => 1 << (4 + p_Lane)),
            OperandComponents.Swizzle => 2u | 1u << 2 | (uint)Enumerable.Range(0, 4).Sum(i => p_Operand.Components[i] << (4 + 2 * i)),
            _ => 2u | 2u << 2 | (uint)p_Operand.Components[0] << 4,
        };

        for (var i = 0; i < p_Operand.Indices.Count; i++)
        {
            var s_Index = p_Operand.Indices[i];
            var s_Wide = s_Index.Immediate is < 0 or > uint.MaxValue;
            var s_Representation = s_Index.Relative == null ? s_Wide ? 1 : 0 : s_Wide ? 4 : s_Index.Immediate == 0 ? 2 : 3;
            s_Token |= (uint)s_Representation << (22 + 3 * i);
        }

        var s_Modifier = (p_Operand.Negate ? 1u : 0u) | (p_Operand.Absolute ? 2u : 0u);
        if (s_Modifier != 0)
            s_Token |= 0x80000000;

        p_Tokens.Add(s_Token);
        if (s_Modifier != 0)
            p_Tokens.Add(1u | s_Modifier << 6);
        if (p_Operand.Values != null)
            p_Tokens.AddRange(p_Operand.Values);

        foreach (var s_Index in p_Operand.Indices)
        {
            if (s_Index.Immediate is < 0 or > uint.MaxValue)
                p_Tokens.AddRange([(uint)((ulong)s_Index.Immediate >> 32), (uint)s_Index.Immediate]);
            else if (s_Index.Relative == null || s_Index.Immediate != 0)
                p_Tokens.Add((uint)s_Index.Immediate);
            if (s_Index.Relative != null)
                WriteOperand(s_Index.Relative, p_Tokens);
        }
    }

    static int SignExtend4(uint p_Value) => ((int)(p_Value & 0xf) << 28) >> 28;

    static string Dimension(int p_Code) => p_Code < s_Dimensions.Length ? s_Dimensions[p_Code] : $"dimension_{p_Code}";

    static string ReturnType(int p_Code) => p_Code < s_ReturnTypes.Length ? s_ReturnTypes[p_Code] : $"type_{p_Code}";

    static DxbcOperand ReadOperand(uint[] p_Tokens, ref int p_Next, int p_End, int p_Index)
    {
        uint Take(ref int p_At)
        {
            if (p_At >= p_End)
                throw new InvalidDataException($"An operand of instruction {p_Index} runs past the instruction.");
            return p_Tokens[p_At++];
        }

        var s_Token = Take(ref p_Next);
        var s_TypeCode = (int)(s_Token >> 12) & 0xff;
        var s_Type = s_TypeCode < s_OperandTypes.Length ? s_OperandTypes[s_TypeCode] : $"operand_{s_TypeCode}";

        var s_Mode = OperandComponents.None;
        var s_Components = new List<int>();
        var s_Count = (int)s_Token & 3;
        if (s_Count == 1)
        {
            s_Mode = OperandComponents.Scalar;
            s_Components.Add(0);
        }
        else if (s_Count == 2)
        {
            switch ((s_Token >> 2) & 3)
            {
                case 0:
                    s_Mode = OperandComponents.Mask;
                    for (var i = 0; i < 4; i++)
                        if ((s_Token >> (4 + i) & 1) != 0)
                            s_Components.Add(i);
                    break;
                case 1:
                    s_Mode = OperandComponents.Swizzle;
                    for (var i = 0; i < 4; i++)
                        s_Components.Add((int)(s_Token >> (4 + 2 * i)) & 3);
                    break;
                case 2:
                    s_Mode = OperandComponents.Select;
                    s_Components.Add((int)(s_Token >> 4) & 3);
                    break;
                default:
                    throw new InvalidDataException($"An operand of instruction {p_Index} has an unknown selection mode.");
            }
        }
        else if (s_Count == 3)
            throw new InvalidDataException($"An operand of instruction {p_Index} has N components, which no supported model uses.");

        bool s_Negate = false, s_Absolute = false;
        if ((s_Token & 0x80000000) != 0)
        {
            var s_Extended = Take(ref p_Next);
            if ((s_Extended & 0x3f) == 1)
            {
                var s_Modifier = (s_Extended >> 6) & 0xff;
                s_Negate = s_Modifier is 1 or 3;
                s_Absolute = s_Modifier is 2 or 3;
            }
        }

        uint[]? s_Values = null;
        if (s_TypeCode is 4 or 5)
        {
            var s_Words = (s_TypeCode == 5 ? 2 : 1) * (s_Count == 2 ? 4 : s_Count);
            s_Values = new uint[s_Words];
            for (var i = 0; i < s_Words; i++)
                s_Values[i] = Take(ref p_Next);
        }

        var s_Indices = new List<OperandIndex>();
        var s_Dimension = (int)(s_Token >> 20) & 3;
        for (var i = 0; i < s_Dimension; i++)
        {
            var s_Representation = (int)(s_Token >> (22 + 3 * i)) & 7;
            long s_Immediate = 0;
            DxbcOperand? s_Relative = null;
            switch (s_Representation)
            {
                case 0:
                    s_Immediate = Take(ref p_Next);
                    break;
                case 1:
                    s_Immediate = (long)((ulong)Take(ref p_Next) << 32 | Take(ref p_Next));
                    break;
                case 2:
                    s_Relative = ReadOperand(p_Tokens, ref p_Next, p_End, p_Index);
                    break;
                case 3:
                    s_Immediate = Take(ref p_Next);
                    s_Relative = ReadOperand(p_Tokens, ref p_Next, p_End, p_Index);
                    break;
                case 4:
                    s_Immediate = (long)((ulong)Take(ref p_Next) << 32 | Take(ref p_Next));
                    s_Relative = ReadOperand(p_Tokens, ref p_Next, p_End, p_Index);
                    break;
                default:
                    throw new InvalidDataException($"An operand of instruction {p_Index} has index representation {s_Representation}.");
            }

            s_Indices.Add(new OperandIndex(s_Immediate, s_Relative));
        }

        return new DxbcOperand(s_Type, s_TypeCode, s_Indices, s_Mode, s_Components, s_Negate, s_Absolute, s_Values);
    }

    /// <summary>
    /// The instruction as Microsoft's disassembler writes it, close enough to compare: opcode with its suffixes, then the
    /// operands. Float literals use %.8e, words that look like small integers print as integers.
    /// </summary>
    static string Format(DxbcInstruction p_Instruction)
    {
        var s_Builder = new StringBuilder(p_Instruction.Name);
        var s_Op = p_Instruction.Opcode;

        if (p_Instruction.IsDeclaration)
            return FormatDeclaration(p_Instruction);

        if (p_Instruction.TestNonZero is { } s_NonZero)
            s_Builder.Append(s_NonZero ? "_nz" : "_z");
        if (s_Op == 61)
            s_Builder.Append((p_Instruction.Controls & 3) switch { 1 => "_rcpFloat", 2 => "_uint", _ => "" });
        if (s_Op == 111 && (p_Instruction.Controls & 1) != 0)
            s_Builder.Append("_uint");
        if (p_Instruction.Offsets is { } s_Offsets)
            s_Builder.Append($"_aoffimmi({s_Offsets[0]},{s_Offsets[1]},{s_Offsets[2]})");
        if (p_Instruction.ResourceDimension is { } s_Dimension)
            s_Builder.Append($"_indexable({s_Dimension})");
        if (p_Instruction.ReturnType is { } s_Return && s_Return.Any(p_Type => p_Type != "float"))
            s_Builder.Append($"({string.Join(",", s_Return)})");
        if (p_Instruction.Saturate)
            s_Builder.Append("_sat");

        if (p_Instruction.Operands.Count > 0)
            s_Builder.Append(' ').Append(string.Join(", ", p_Instruction.Operands.Select(p_Operand => FormatOperand(p_Operand, IsIntegerOp(s_Op)))));

        return s_Builder.ToString();
    }

    static string FormatDeclaration(DxbcInstruction p_Instruction)
    {
        var s_Operand = p_Instruction.Operands.Count > 0 ? FormatOperand(p_Instruction.Operands[0], true) : "";
        var s_Controls = p_Instruction.Controls;
        var s_Words = p_Instruction.Tokens;
        return p_Instruction.Opcode switch
        {
            0x58 => $"dcl_resource_{Dimension(s_Controls & 0x1f)} ({string.Join(",", Enumerable.Range(0, 4).Select(i => ReturnType((int)(s_Words[0] >> (4 * i)) & 0xf)))}) {s_Operand}",
            0x59 => $"dcl_constantBuffer {FormatRegister(p_Instruction.Operands[0])}, {((s_Controls & 1) != 0 ? "dynamicIndexed" : "immediateIndexed")}",
            0x5a => $"dcl_sampler {s_Operand}{((s_Controls & 0xf) switch { 0 => "", 1 => ", mode_comparison", 2 => ", mode_mono", var s_Mode => $", mode_{s_Mode}" })}",
            0x62 => $"dcl_input_ps {Interpolation(s_Controls & 0xf)} {s_Operand}",
            0x63 => $"dcl_input_ps_sgv {s_Operand}, {SystemValue(s_Words)}",
            0x64 => $"dcl_input_ps_siv {Interpolation(s_Controls & 0xf)} {s_Operand}, {SystemValue(s_Words)}",
            0x60 or 0x61 or 0x66 or 0x67 => $"{p_Instruction.Name} {s_Operand}, {SystemValue(s_Words)}",
            0x68 => $"dcl_temps {s_Words[0]}",
            0x69 => $"dcl_indexableTemp x{s_Words[0]}[{s_Words[1]}], {s_Words[2]}",
            0x6a => "dcl_globalFlags " + string.Join(" | ", s_GlobalFlags.Where((_, i) => (s_Controls >> i & 1) != 0)),
            _ => (p_Instruction.Name + " " + s_Operand + (s_Words.Count > 0 ? " " + string.Join(", ", s_Words.Select(FormatHex)) : "")).TrimEnd(),
        };
    }

    static string Interpolation(int p_Mode) => p_Mode < s_Interpolation.Length ? s_Interpolation[p_Mode] : $"interpolation_{p_Mode}";

    static string SystemValue(IReadOnlyList<uint> p_Words) => p_Words.Count == 0 ? "" : (p_Words[0] switch
    {
        1 => "position",
        2 => "clip_distance",
        3 => "cull_distance",
        4 => "rendertarget_array_index",
        5 => "viewport_array_index",
        6 => "vertex_id",
        7 => "primitive_id",
        8 => "instance_id",
        9 => "is_front_face",
        10 => "sampleIndex",
        var s_Other => $"system_value_{s_Other}",
    });

    static string FormatHex(uint p_Word) => $"0x{p_Word:x8}";

    /// <summary>Opcodes whose immediates are integers, so their literals print as integers.</summary>
    static bool IsIntegerOp(int p_Opcode) => p_Opcode is 1 or 30 or 32 or 33 or 34 or 35 or 36 or 37 or 38 or 39 or 40 or 41 or 42 or 43
        or 45 or 46 or 59 or 60 or 76 or 6 or 78 or 79 or 80 or 81 or 82 or 83 or 84 or 85 or 86 or 87 or >= 132 and <= 142;

    public static string FormatRegister(DxbcOperand p_Operand)
    {
        if (p_Operand.TypeCode is 4 or 5)
            return "l";

        var s_Builder = new StringBuilder(p_Operand.Type);
        for (var i = 0; i < p_Operand.Indices.Count; i++)
        {
            var s_Index = p_Operand.Indices[i];
            var s_Text = s_Index.Relative == null
                ? s_Index.Immediate.ToString(CultureInfo.InvariantCulture)
                : $"{FormatOperand(s_Index.Relative, true)} + {s_Index.Immediate}";

            // The first index of a register file with a number follows the name directly: r0, v2, cb1[...].
            var s_Bare = i == 0 && s_Index.Relative == null && p_Operand.TypeCode != 9 && (p_Operand.Indices.Count > 1 || p_Operand.TypeCode is not 25 and not 26 and not 27);
            s_Builder.Append(s_Bare ? s_Text : $"[{s_Text}]");
        }

        return s_Builder.ToString();
    }

    static string FormatOperand(DxbcOperand p_Operand, bool p_Integer)
    {
        string s_Text;
        if (p_Operand.Values is { } s_Values)
            s_Text = $"l({string.Join(", ", s_Values.Select(p_Value => FormatLiteral(p_Value, p_Integer)))})";
        else
        {
            s_Text = FormatRegister(p_Operand);
            // A swizzle that repeats one lane prints as that lane, as Microsoft's disassembler does.
            var s_Lanes = p_Operand.Mode == OperandComponents.Swizzle && p_Operand.Components.Distinct().Count() == 1
                ? p_Operand.Components.Take(1)
                : p_Operand.Components;
            if (p_Operand.Mode is not (OperandComponents.None or OperandComponents.Scalar))
                s_Text += "." + new string(s_Lanes.Select(p_Lane => c_Lanes[p_Lane]).ToArray());
        }

        if (p_Operand.Absolute)
            s_Text = $"|{s_Text}|";
        return p_Operand.Negate ? "-" + s_Text : s_Text;
    }

    /// <summary>A literal word: an integer where the opcode is an integer one or the word is small, else a float in %.8e.</summary>
    public static string FormatLiteral(uint p_Word, bool p_Integer)
    {
        if (p_Integer)
            return ((int)p_Word).ToString(CultureInfo.InvariantCulture);

        // The disassembler prints a float word as an integer when its exponent bits are zero or the word is small.
        if (p_Word < 0x00800000 || p_Word >= 0xff800000 && p_Word > 0xffff0000)
            return ((int)p_Word).ToString(CultureInfo.InvariantCulture);

        var s_Value = BitConverter.UInt32BitsToSingle(p_Word);
        if (!float.IsFinite(s_Value))
            return FormatHex(p_Word);
        return ((double)s_Value).ToString("0.00000000e+00", CultureInfo.InvariantCulture);
    }
}
