using System;
using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Shader.Inspection;

/// <summary>
/// A pin of a graph node: Sources holds one value reference per lane it reads, written node:lane. Register names the
/// texture or sampler a resource pin binds.
/// </summary>
public sealed record GraphArgument(string Pin, int Operand, IReadOnlyList<string> Sources, bool Negate, bool Absolute, string? Register = null);

/// <summary>
/// A node of a recovered program. Kind is input, constant, literal, operation, resource, discard, branch, merge, indexed,
/// or one of the read-only kinds: region (instructions kept as they are, Reason says why), indirect (a read of an
/// indexable temporary through a register index) and undefined (a register read before any write). An operation or
/// resource node is one instruction (or one of its destinations, Result); Op is the matching material expression operation
/// where it computes the same per lane. Lanes are the node's outputs. Channels gives, per lane of a resource read, the
/// texel channel it returns. Offset and Length are the node's bytes in the program.
/// <para>
/// A branch is an if (Instruction) with its condition, its else (Else) and endif (LastInstruction). Nodes that run in one
/// of its arms name it in Block, as "&lt;branch&gt;.then" or "&lt;branch&gt;.else". A merge follows the endif of Branch: each lane,
/// a register lane such as r1.x, is its then source where the condition held and its else source where not. An indexed
/// node reads a constant buffer, the immediate constant buffer or an input at the register index its index pins give.
/// </para>
/// </summary>
public sealed record GraphNode(
    string Id,
    string Kind,
    IReadOnlyList<string> Lanes,
    IReadOnlyList<GraphArgument> Arguments,
    string? Register = null,
    int? Instruction = null,
    int? LastInstruction = null,
    int? Result = null,
    string? Opcode = null,
    string? Op = null,
    string? Type = null,
    bool Saturate = false,
    IReadOnlyList<uint>? Values = null,
    IReadOnlyList<int>? Channels = null,
    string? Dimension = null,
    IReadOnlyList<int>? Offsets = null,
    string? Reason = null,
    int? Offset = null,
    int? Length = null,
    string? Block = null,
    string? Branch = null,
    int? Else = null,
    GraphIndexing? Indexing = null);

/// <summary>
/// What an indexed node reads: the register file (cb, icb or v), the buffer or register number, the immediate the index
/// register adds to, and which index of the operand holds the index register.
/// </summary>
public sealed record GraphIndexing(string File, long Buffer, long Base, int Position);

/// <summary>The final value of one output lane and the read-only nodes it depends on.</summary>
public sealed record GraphOutput(string Register, string Lane, string Source, IReadOnlyList<string> ReadOnly);

/// <summary>
/// A presentation group over exact nodes: what it computes (Kind, with the matching expression Op), its members, its
/// input pins and the member that gives its value. Shared lists members whose values are also used outside the group.
/// </summary>
public sealed record GraphGroup(string Id, string Kind, string Op, IReadOnlyList<string> Members, IReadOnlyList<GraphArgument> Inputs, string Output,
    IReadOnlyList<string> Shared);

/// <summary>
/// The bytes of the program's instructions by how they are represented: exact nodes, read-only regions, declarations and
/// the return that ends the program. They add up to the program's instruction bytes.
/// </summary>
public sealed record GraphCoverage(int Exact, int ReadOnly, int Declarations, int Return, int Total);

/// <summary>A constant buffer the program declares: its slot and its size in four-lane elements.</summary>
public sealed record ConstantBufferDeclaration(int Slot, int Size);

/// <summary>A texture the program declares: its slot, dimension (texture2d, texturecube, ...) and element type (float4, int4, uint4).</summary>
public sealed record TextureDeclaration(int Slot, string Dimension, string Element);

/// <summary>A sampler the program declares, and whether it is a comparison sampler.</summary>
public sealed record SamplerDeclaration(int Slot, bool Comparison);

/// <summary>An interpolated input register lanes and its interpolation mode as the dcl_input_ps controls store it.</summary>
public sealed record InputDeclaration(int Register, int Mask, int Interpolation);

/// <summary>What a program declares besides its signature: its profile, resources, input interpolation and immediate constants.</summary>
public sealed record GraphDeclarations(
    string Profile,
    IReadOnlyList<ConstantBufferDeclaration> ConstantBuffers,
    IReadOnlyList<TextureDeclaration> Textures,
    IReadOnlyList<SamplerDeclaration> Samplers,
    IReadOnlyList<InputDeclaration> Inputs,
    IReadOnlyList<uint> ImmediateConstants);

/// <summary>
/// The value graph of one program: every value an output, discard or other side effect can depend on, one node per
/// instruction, with exact per-lane references to the values each read saw, and the declarations it needs to be
/// written back as a program. Its groups are only for showing it: a recovered graph has none until they are looked for
/// (<see cref="ShaderGroups.Find"/>), which takes longer than the recovery.
/// </summary>
public sealed record ShaderGraph(
    IReadOnlyList<GraphNode> Nodes,
    IReadOnlyList<GraphOutput> Outputs,
    IReadOnlyList<string> SideEffects,
    IReadOnlyList<GraphGroup> Groups,
    GraphCoverage Coverage,
    IReadOnlyList<InspectionDiagnostic> Diagnostics,
    GraphDeclarations Declarations);

/// <summary>
/// Builds the value graph of a decoded program. Straight-line code becomes one node per instruction that reads the values
/// its source registers held at that point. An if becomes a branch whose arms are built the same way, followed by a merge
/// of the lanes the arms leave different. Loops, switches, calls, indirect writes and opcodes without a lane model stay
/// read-only regions: what they write afterwards refers to the region, never to zero or to the earlier value.
/// </summary>
public static class ShaderGraphRecovery
{
    const string c_Lanes = "xyzw";

    static readonly Dictionary<string, string> s_Ops = new()
    {
        ["add"] = "Add", ["mul"] = "Multiply", ["mad"] = "MultiplyAdd", ["div"] = "Divide", ["min"] = "Min", ["max"] = "Max",
        ["sqrt"] = "Sqrt", ["rsq"] = "ReciprocalSqrt", ["rcp"] = "Reciprocal", ["frc"] = "Frac", ["round_ni"] = "Floor",
        ["round_pi"] = "Ceil", ["round_ne"] = "Round", ["round_z"] = "Truncate", ["exp"] = "Exp2", ["log"] = "Log2",
        ["dp2"] = "Dot", ["dp3"] = "Dot", ["dp4"] = "Dot", ["mov"] = "Swizzle", ["sample"] = "Sample",
    };

    /// <summary>Lane by lane operations: each written lane reads the same lane of each source after its swizzle.</summary>
    static readonly HashSet<string> s_Componentwise =
    [
        "add", "and", "div", "eq", "exp", "frc", "ftoi", "ftou", "ge", "iadd", "ieq", "ige", "ilt", "imad", "imax", "imin", "imul", "ine",
        "ineg", "ishl", "ishr", "itof", "log", "lt", "mad", "min", "max", "mov", "movc", "mul", "ne", "not", "or", "round_ne", "round_ni",
        "round_pi", "round_z", "rsq", "sqrt", "sincos", "udiv", "ult", "uge", "umul", "umad", "umax", "umin", "ushr", "utof", "xor", "rcp",
        "f32tof16", "f16tof32", "countbits", "firstbit_hi", "firstbit_lo", "firstbit_shi", "ubfe", "ibfe", "bfi", "bfrev", "swapc",
        "uaddc", "usubb", "deriv_rtx", "deriv_rty", "deriv_rtx_coarse", "deriv_rtx_fine", "deriv_rty_coarse", "deriv_rty_fine",
    ];

    static readonly Dictionary<string, int> s_Dots = new() { ["dp2"] = 2, ["dp3"] = 3, ["dp4"] = 4 };

    /// <summary>Reads of a resource, with the names of their pins after the destination.</summary>
    static readonly Dictionary<string, string[]> s_ResourceReads = new()
    {
        ["sample"] = ["coordinate", "texture", "sampler"],
        ["sample_l"] = ["coordinate", "texture", "sampler", "lod"],
        ["sample_b"] = ["coordinate", "texture", "sampler", "bias"],
        ["sample_d"] = ["coordinate", "texture", "sampler", "ddx", "ddy"],
        ["sample_c"] = ["coordinate", "texture", "sampler", "reference"],
        ["sample_c_lz"] = ["coordinate", "texture", "sampler", "reference"],
        ["gather4"] = ["coordinate", "texture", "sampler"],
        ["gather4_c"] = ["coordinate", "texture", "sampler", "reference"],
        ["gather4_po"] = ["coordinate", "offset", "texture", "sampler"],
        ["gather4_po_c"] = ["coordinate", "offset", "texture", "sampler", "reference"],
        ["ld"] = ["address", "texture"],
        ["ld_ms"] = ["address", "texture", "sample"],
        ["lod"] = ["coordinate", "texture", "sampler"],
        ["resinfo"] = ["lod", "texture"],
        ["sample_info"] = ["texture"],
        ["sample_pos"] = ["texture", "sample"],
        ["bufinfo"] = ["texture"],
        ["ld_raw"] = ["address", "texture"],
        ["ld_structured"] = ["index", "offset", "texture"],
        ["eval_centroid"] = ["input"],
        ["eval_sample_index"] = ["input", "sample"],
        ["eval_snapped"] = ["input", "offset"],
    };

    /// <summary>The coordinate lanes a sample reads, by resource dimension.</summary>
    static readonly Dictionary<string, int> s_CoordinateLanes = new()
    {
        ["buffer"] = 1, ["texture1d"] = 1, ["texture2d"] = 2, ["texture2dms"] = 2, ["texture3d"] = 3, ["texturecube"] = 3,
        ["texture1darray"] = 2, ["texture2darray"] = 3, ["texture2dmsarray"] = 3, ["texturecubearray"] = 4,
    };

    static readonly HashSet<string> s_TwoResults = ["sincos", "imul", "umul", "udiv", "uaddc", "usubb", "swapc"];

    static readonly HashSet<string> s_Opening = ["if", "loop", "switch"];
    static readonly HashSet<string> s_Closing = ["endif", "endloop", "endswitch"];

    /// <summary>Register files an indexed read can see without any earlier write: inputs, constant buffers, the immediate constant buffer.</summary>
    static readonly HashSet<int> s_IndexedTypes = [1, 8, 9];

    /// <summary>Register files whose writes are the program's results.</summary>
    static readonly HashSet<int> s_OutputTypes = [2, 12, 15, 38, 39];

    /// <summary>Register files that hold values between instructions.</summary>
    static readonly HashSet<int> s_StateTypes = [0, 2, 3, 12, 15, 38, 39];

    public static ShaderGraph Recover(DxbcProgram p_Program)
    {
        var s_Builder = new Builder(p_Program);
        s_Builder.Run();
        return s_Builder.Finish();
    }

    sealed class Builder(DxbcProgram p_Program)
    {
        readonly List<GraphNode> m_Nodes = [];
        readonly Dictionary<string, GraphNode> m_ById = new();
        readonly Dictionary<string, string> m_State = new();
        readonly Dictionary<string, string> m_Poisoned = new();
        readonly List<string> m_SideEffects = [];
        readonly List<InspectionDiagnostic> m_Diagnostics = [];
        readonly Dictionary<int, string> m_Dimensions = new();
        readonly List<string> m_Merges = [];
        int m_Exact, m_ReadOnly, m_Declarations, m_Return, m_Subroutines;
        string? m_Block;

        IReadOnlyList<DxbcInstruction> Instructions => p_Program.Instructions;

        public void Run()
        {
            foreach (var s_Declaration in Instructions.Where(p_I => p_I.IsDeclaration))
            {
                m_Declarations += s_Declaration.Length;
                if (s_Declaration.Name == "dcl_resource" && s_Declaration.Operands.Count > 0)
                    m_Dimensions[(int)s_Declaration.Operands[0].Indices[0].Immediate] = DimensionOf(s_Declaration.Text);
            }

            var s_End = Instructions.Count;
            var s_Return = Enumerable.Range(0, Instructions.Count).FirstOrDefault(i => Instructions[i].Name == "ret" && Depth(i) == 0, -1);
            m_Subroutines = s_Return < 0 ? s_End : s_Return + 1;

            for (var i = 0; i < m_Subroutines; i++)
            {
                var s_Instruction = Instructions[i];
                if (s_Instruction.IsDeclaration)
                    continue;

                if (i == s_Return)
                {
                    m_Return += s_Instruction.Length;
                    break;
                }

                if (s_Instruction.Name == "retc")
                {
                    Region(i, m_Subroutines - 1, "conditional-return", Instructions.Skip(i).Take(m_Subroutines - i));
                    break;
                }

                i = Statement(i);
            }

            // Subroutine bodies after the return run only through the calls that reach them, which keep them read-only.
            m_ReadOnly += Instructions.Skip(m_Subroutines).Where(p_I => !p_I.IsDeclaration).Sum(p_I => p_I.Length);
        }

        /// <summary>Adds the instruction, or the block it opens, to the graph and returns the index of the last instruction it took.</summary>
        int Statement(int p_Index)
        {
            var s_Instruction = Instructions[p_Index];
            var s_Name = s_Instruction.Name;

            if (s_Opening.Contains(s_Name))
            {
                var s_Close = Match(p_Index);
                if (s_Name == "if" && IsStructured(p_Index, s_Close))
                    Branch(p_Index, s_Close);
                else
                    Region(p_Index, s_Close, "control-flow", Instructions.Skip(p_Index).Take(s_Close - p_Index + 1));
                return s_Close;
            }

            if (s_Name is "call" or "callc" or "fcall")
                Region(p_Index, p_Index, "call", Instructions.Skip(m_Subroutines).Prepend(s_Instruction));
            else if (s_Name == "discard")
                Discard(s_Instruction);
            else if (s_Name == "nop")
                m_Exact += s_Instruction.Length;
            else if (s_Instruction.Operands.Count > 0 && s_Instruction.Operands[0].IsRelative)
                Region(p_Index, p_Index, "indirect-write", [s_Instruction]);
            else if (s_Componentwise.Contains(s_Name) || s_Dots.ContainsKey(s_Name) || s_ResourceReads.ContainsKey(s_Name))
                Operation(s_Instruction);
            else
                Region(p_Index, p_Index, "unsupported-opcode", [s_Instruction]);

            return p_Index;
        }

        /// <summary>
        /// Whether an if can be a branch: it is closed by an endif, and nothing in it leaves the block other than through its
        /// end (a return, call, or a break, continue or case not inside a nested loop or switch) or writes through an index.
        /// </summary>
        bool IsStructured(int p_If, int p_Endif)
        {
            if (Instructions[p_Endif].Name != "endif" || m_Poisoned.Count > 0)
                return false;

            var s_Nested = 0;
            for (var i = p_If + 1; i < p_Endif; i++)
            {
                var s_Instruction = Instructions[i];
                switch (s_Instruction.Name)
                {
                    case "loop" or "switch":
                        s_Nested++;
                        break;
                    case "endloop" or "endswitch":
                        s_Nested--;
                        break;
                    case "ret" or "retc" or "call" or "callc" or "fcall" or "label":
                        return false;
                    case "break" or "breakc" or "continue" or "continuec" or "case" or "default" when s_Nested == 0:
                        return false;
                }

                if (!s_Instruction.IsDeclaration && s_Instruction.Operands.Count > 0 && s_Instruction.Operands[0].IsRelative)
                    return false;
            }

            return true;
        }

        /// <summary>The else of the if at p_If, if it has one.</summary>
        int? Else(int p_If, int p_Endif)
        {
            var s_Depth = 0;
            for (var i = p_If + 1; i < p_Endif; i++)
            {
                var s_Name = Instructions[i].Name;
                if (s_Opening.Contains(s_Name))
                    s_Depth++;
                else if (s_Closing.Contains(s_Name))
                    s_Depth--;
                else if (s_Name == "else" && s_Depth == 0)
                    return i;
            }

            return null;
        }

        /// <summary>
        /// Builds both arms of an if from the same entry values, then merges each lane the arms leave different: after the
        /// endif it holds the then value where the condition held and the else value (or the entry value) where not.
        /// </summary>
        void Branch(int p_If, int p_Endif)
        {
            var s_If = Instructions[p_If];
            var s_Else = Else(p_If, p_Endif);
            var s_Id = $"n{p_If}";
            var s_Condition = s_If.Operands[0];

            Add(new GraphNode(s_Id, "branch", [], [new GraphArgument("condition", 0, Read(s_If, 0, Lanes(s_Condition)), s_Condition.Negate, s_Condition.Absolute)],
                Instruction: p_If, LastInstruction: p_Endif, Opcode: s_If.TestNonZero == true ? "if_nz" : "if_z", Offset: s_If.Offset, Length: s_If.Length,
                Else: s_Else));
            m_Exact += s_If.Length + Instructions[p_Endif].Length + (s_Else is { } s_ElseIndex ? Instructions[s_ElseIndex].Length : 0);

            var s_Outer = m_Block;
            var s_Entry = new Dictionary<string, string>(m_State);

            m_Block = $"{s_Id}.then";
            Arm(p_If + 1, s_Else ?? p_Endif);
            var s_Then = new Dictionary<string, string>(m_State);

            m_State.Clear();
            foreach (var (s_Key, s_Value) in s_Entry)
                m_State[s_Key] = s_Value;

            if (s_Else != null)
            {
                m_Block = $"{s_Id}.else";
                Arm(s_Else.Value + 1, p_Endif);
            }

            m_Block = s_Outer;
            Merge(s_Id, p_Endif, s_Then);
        }

        void Arm(int p_First, int p_End)
        {
            for (var i = p_First; i < p_End; i++)
                if (!Instructions[i].IsDeclaration)
                    i = Statement(i);
        }

        /// <summary>
        /// Adds the merge after an endif, with m_State holding the else side. A lane with no value on one side gets an
        /// undefined source there. Finish drops the lanes nothing reads.
        /// </summary>
        void Merge(string p_Branch, int p_Endif, Dictionary<string, string> p_Then)
        {
            var s_Keys = p_Then.Keys.Union(m_State.Keys).Where(p_Key => p_Then.GetValueOrDefault(p_Key) != m_State.GetValueOrDefault(p_Key))
                .OrderBy(p_Key => p_Key[..p_Key.LastIndexOf('.')], StringComparer.Ordinal).ThenBy(p_Key => c_Lanes.IndexOf(p_Key[^1])).ToList();
            if (s_Keys.Count == 0)
                return;

            var s_Id = $"merge{p_Endif}";
            var s_ThenSources = s_Keys.Select(p_Key => p_Then.GetValueOrDefault(p_Key) ?? UndefinedReference(p_Key)).ToList();
            var s_ElseSources = s_Keys.Select(p_Key => m_State.GetValueOrDefault(p_Key) ?? UndefinedReference(p_Key)).ToList();
            Add(new GraphNode(s_Id, "merge", s_Keys,
                [new GraphArgument("then", -1, s_ThenSources, false, false), new GraphArgument("else", -1, s_ElseSources, false, false)],
                Instruction: p_Endif, Branch: p_Branch));
            m_Merges.Add(s_Id);

            foreach (var s_Key in s_Keys)
                m_State[s_Key] = $"{s_Id}:{s_Key}";
        }

        static string UndefinedReference(string p_Key)
        {
            var s_Dot = p_Key.LastIndexOf('.');
            return $"undefined_{p_Key[..s_Dot]}:{p_Key[(s_Dot + 1)..]}";
        }

        static string DimensionOf(string p_Text)
        {
            var s_Name = p_Text.Split(' ')[0];
            return s_Name.StartsWith("dcl_resource_", StringComparison.Ordinal) ? s_Name["dcl_resource_".Length..] : "unknown";
        }

        int Depth(int p_Index)
        {
            var s_Depth = 0;
            for (var i = 0; i < p_Index; i++)
            {
                if (s_Opening.Contains(Instructions[i].Name))
                    s_Depth++;
                else if (s_Closing.Contains(Instructions[i].Name))
                    s_Depth--;
            }

            return s_Depth;
        }

        int Match(int p_Open)
        {
            var s_Depth = 0;
            for (var i = p_Open; i < Instructions.Count; i++)
            {
                if (s_Opening.Contains(Instructions[i].Name))
                    s_Depth++;
                else if (s_Closing.Contains(Instructions[i].Name) && --s_Depth == 0)
                    return i;
            }

            m_Diagnostics.Add(new InspectionDiagnostic("unbalanced_control_flow", "The block is never closed; the rest of the program stays read-only.",
                Instruction: p_Open));
            return Instructions.Count - 1;
        }

        GraphNode Add(GraphNode p_Node)
        {
            if (p_Node.Kind is "operation" or "resource" or "discard" or "branch" or "merge" or "region")
                p_Node = p_Node with { Block = m_Block };
            m_Nodes.Add(p_Node);
            m_ById[p_Node.Id] = p_Node;
            return p_Node;
        }

        static string Key(DxbcOperand p_Operand) => p_Operand.Register;

        /// <summary>The value references of an operand's lanes, after its swizzle, with a node for inputs, constants and literals.</summary>
        List<string> Read(DxbcInstruction p_Instruction, int p_Operand, IReadOnlyList<int> p_Lanes)
        {
            var s_Operand = p_Instruction.Operands[p_Operand];

            if (s_Operand.Values is { } s_Values)
            {
                var s_Id = $"l{p_Instruction.Index}_{p_Operand}";
                if (!m_ById.ContainsKey(s_Id))
                    Add(new GraphNode(s_Id, "literal", c_Lanes[..s_Values.Count].Select(p_C => p_C.ToString()).ToList(), [], Values: s_Values,
                        Instruction: p_Instruction.Index));
                return p_Lanes.Select(p_Lane => $"{s_Id}:{c_Lanes[System.Math.Min(p_Lane, s_Values.Count - 1)]}").ToList();
            }

            if (s_Operand.IsRelative)
            {
                var s_Id = $"i{p_Instruction.Index}_{p_Operand}";
                if (!m_ById.ContainsKey(s_Id))
                {
                    var s_Relative = s_Operand.Indices.Select((p_Index, k) => (p_Index, k)).First(p_P => p_P.p_Index.Relative != null);
                    var s_Indexing = new GraphIndexing(s_Operand.Type, s_Operand.Indices[0].Immediate, s_Relative.p_Index.Immediate, s_Relative.k);
                    var s_Arguments = s_Operand.Indices.Where(p_Index => p_Index.Relative != null).Select((p_Index, i) =>
                        new GraphArgument($"index{i}", p_Operand, Lanes(p_Index.Relative!).Select(p_Lane => ReadRegister(p_Index.Relative!, p_Lane)).ToList(),
                            p_Index.Relative!.Negate, p_Index.Relative.Absolute)).ToList();

                    // Indexable temporaries hold whatever earlier writes left in any element, which the graph does not track.
                    if (s_IndexedTypes.Contains(s_Operand.TypeCode))
                        Add(new GraphNode(s_Id, "indexed", ["x", "y", "z", "w"], s_Arguments, Register: s_Operand.Register, Instruction: p_Instruction.Index,
                            Offset: p_Instruction.Offset, Length: p_Instruction.Length, Indexing: s_Indexing));
                    else
                    {
                        Add(new GraphNode(s_Id, "indirect", ["x", "y", "z", "w"], s_Arguments, Register: s_Operand.Register, Instruction: p_Instruction.Index,
                            Reason: "indirect-read", Offset: p_Instruction.Offset, Length: p_Instruction.Length));
                        m_Diagnostics.Add(new InspectionDiagnostic("indirect_read",
                            $"Instruction {p_Instruction.Index} reads {s_Operand.Register} through a register index; the value stays read-only.",
                            Instruction: p_Instruction.Index));
                    }
                }

                return p_Lanes.Select(p_Lane => $"{s_Id}:{c_Lanes[p_Lane]}").ToList();
            }

            return p_Lanes.Select(p_Lane => ReadRegister(s_Operand, p_Lane)).ToList();
        }

        string ReadRegister(DxbcOperand p_Operand, int p_Lane)
        {
            var s_Key = Key(p_Operand);
            if (s_StateTypes.Contains(p_Operand.TypeCode))
            {
                if (m_State.TryGetValue($"{s_Key}.{c_Lanes[p_Lane]}", out var s_Value))
                    return s_Value;

                if (p_Operand.TypeCode == 3 && m_Poisoned.TryGetValue(p_Operand.Type + p_Operand.Indices[0].Immediate, out var s_Region))
                    return $"{s_Region}:{s_Key}.{c_Lanes[p_Lane]}";

                Undefined(s_Key);
                return $"undefined_{s_Key}:{c_Lanes[p_Lane]}";
            }

            var s_Kind = p_Operand.TypeCode is 8 or 9 ? "constant" : "input";
            if (!m_ById.ContainsKey(s_Key))
                Add(new GraphNode(s_Key, s_Kind, ["x", "y", "z", "w"], [], Register: s_Key));
            return $"{s_Key}:{c_Lanes[p_Lane]}";
        }

        void Undefined(string p_Register)
        {
            var s_Id = $"undefined_{p_Register}";
            if (m_ById.ContainsKey(s_Id))
                return;

            Add(new GraphNode(s_Id, "undefined", ["x", "y", "z", "w"], [], Register: p_Register, Reason: "read-before-write"));
            m_Diagnostics.Add(new InspectionDiagnostic("read_before_write", $"{p_Register} is read before any write on some path."));
        }

        /// <summary>The lanes an operand reads, in order: its swizzle, its selected lane, the lanes of a mask, or every word of an immediate.</summary>
        static IReadOnlyList<int> Lanes(DxbcOperand p_Operand) =>
            p_Operand.Values is { } s_Values ? Enumerable.Range(0, s_Values.Count).ToList() : p_Operand.Components;

        /// <summary>The source lane a written lane reads, for a lane by lane operation.</summary>
        static int SourceLane(DxbcOperand p_Source, int p_Written) => p_Source.Mode switch
        {
            OperandComponents.Swizzle => p_Source.Components[p_Written],
            OperandComponents.Select or OperandComponents.Scalar => p_Source.Components[0],
            _ => p_Written,
        };

        void Operation(DxbcInstruction p_Instruction)
        {
            m_Exact += p_Instruction.Length;
            var s_Name = p_Instruction.Name;
            var s_Results = s_TwoResults.Contains(s_Name) ? 2 : 1;
            var s_Sources = Enumerable.Range(s_Results, p_Instruction.Operands.Count - s_Results).ToList();

            if (s_ResourceReads.TryGetValue(s_Name, out var s_Pins))
            {
                Resource(p_Instruction, s_Pins, s_Sources);
                return;
            }

            for (var r = 0; r < s_Results; r++)
            {
                var s_Destination = p_Instruction.Operands[r];
                if (s_Destination.TypeCode == 13)
                    continue;

                var s_Written = s_Destination.Components;
                var s_Id = r == 0 ? $"n{p_Instruction.Index}" : $"n{p_Instruction.Index}_{r}";
                var s_Arguments = new List<GraphArgument>();
                foreach (var s_Source in s_Sources)
                {
                    var s_Operand = p_Instruction.Operands[s_Source];
                    var s_Lanes = s_Dots.TryGetValue(s_Name, out var s_Count)
                        ? Enumerable.Range(0, s_Count).Select(i => SourceLane(s_Operand, i)).ToList()
                        : s_Written.Select(p_Lane => SourceLane(s_Operand, p_Lane)).ToList();
                    s_Arguments.Add(new GraphArgument(((char)('a' + s_Arguments.Count)).ToString(), s_Source, Read(p_Instruction, s_Source, s_Lanes),
                        s_Operand.Negate, s_Operand.Absolute));
                }

                var s_Op = s_Name == "sincos" ? (r == 0 ? "Sine" : "Cosine") : s_Ops.GetValueOrDefault(s_Name);
                Add(new GraphNode(s_Id, "operation", s_Written.Select(p_Lane => c_Lanes[p_Lane].ToString()).ToList(), s_Arguments,
                    Instruction: p_Instruction.Index, Result: s_Results > 1 ? r : null, Opcode: s_Name, Op: s_Op, Type: TypeOf(s_Name),
                    Saturate: p_Instruction.Saturate, Offset: p_Instruction.Offset, Length: p_Instruction.Length));
            }

            // Every source is read before any destination is written.
            for (var r = 0; r < s_Results; r++)
            {
                var s_Destination = p_Instruction.Operands[r];
                if (s_Destination.TypeCode != 13)
                    Write(s_Destination, r == 0 ? $"n{p_Instruction.Index}" : $"n{p_Instruction.Index}_{r}");
            }
        }

        void Resource(DxbcInstruction p_Instruction, string[] p_Pins, List<int> p_Sources)
        {
            var s_Destination = p_Instruction.Operands[0];
            var s_Texture = p_Sources.Select(p_S => p_Instruction.Operands[p_S]).FirstOrDefault(p_O => p_O.TypeCode is 7 or 30);
            var s_Dimension = p_Instruction.ResourceDimension
                ?? (s_Texture != null && s_Texture.TypeCode == 7 ? m_Dimensions.GetValueOrDefault((int)s_Texture.Indices[0].Immediate) : null);

            var s_Arguments = new List<GraphArgument>();
            for (var i = 0; i < p_Sources.Count; i++)
            {
                var s_Operand = p_Instruction.Operands[p_Sources[i]];
                var s_Pin = i < p_Pins.Length ? p_Pins[i] : $"operand{p_Sources[i]}";
                if (s_Operand.TypeCode is 6 or 7 or 30)
                {
                    s_Arguments.Add(new GraphArgument(s_Pin, p_Sources[i], [], false, false, s_Operand.Register));
                    continue;
                }

                var s_Lanes = Lanes(s_Operand);
                if (s_Pin == "coordinate" && s_Dimension != null && s_CoordinateLanes.TryGetValue(s_Dimension, out var s_Count))
                    s_Lanes = s_Lanes.Take(s_Count).ToList();
                s_Arguments.Add(new GraphArgument(s_Pin, p_Sources[i], Read(p_Instruction, p_Sources[i], s_Lanes), s_Operand.Negate, s_Operand.Absolute,
                    s_Operand.TypeCode == 1 ? s_Operand.Register : null));
            }

            // Each written lane returns the texel channel the resource operand's swizzle selects for it.
            var s_Written = s_Destination.Components;
            var s_Channels = s_Texture is { Mode: OperandComponents.Swizzle } ? s_Written.Select(p_Lane => s_Texture.Components[p_Lane]).ToList() : null;
            var s_Id = $"n{p_Instruction.Index}";
            Add(new GraphNode(s_Id, "resource", s_Written.Select(p_Lane => c_Lanes[p_Lane].ToString()).ToList(), s_Arguments,
                Instruction: p_Instruction.Index, Opcode: p_Instruction.Name, Op: s_Ops.GetValueOrDefault(p_Instruction.Name),
                Type: p_Instruction.Name is "resinfo" or "sample_info" or "bufinfo" ? "uint" : "float", Saturate: p_Instruction.Saturate,
                Channels: s_Channels, Dimension: s_Dimension, Offsets: p_Instruction.Offsets, Offset: p_Instruction.Offset, Length: p_Instruction.Length));

            if (s_Destination.TypeCode != 13)
                Write(s_Destination, s_Id);
        }

        void Write(DxbcOperand p_Destination, string p_Node)
        {
            var s_Key = Key(p_Destination);
            foreach (var s_Lane in p_Destination.Components)
                m_State[$"{s_Key}.{c_Lanes[s_Lane]}"] = $"{p_Node}:{c_Lanes[s_Lane]}";
        }

        void Discard(DxbcInstruction p_Instruction)
        {
            m_Exact += p_Instruction.Length;
            var s_Id = $"n{p_Instruction.Index}";
            Add(new GraphNode(s_Id, "discard", [], [new GraphArgument("condition", 0, Read(p_Instruction, 0, Lanes(p_Instruction.Operands[0])), false, false)],
                Instruction: p_Instruction.Index, Opcode: p_Instruction.TestNonZero == true ? "discard_nz" : "discard_z", Offset: p_Instruction.Offset,
                Length: p_Instruction.Length));
            m_SideEffects.Add(s_Id);
        }

        /// <summary>
        /// Keeps instructions as one read-only node. It reads every register value the instructions can see on entry,
        /// including the old value of each lane they write, since a write may not happen; each written lane then refers to it.
        /// </summary>
        void Region(int p_First, int p_Last, string p_Reason, IEnumerable<DxbcInstruction> p_Body)
        {
            var s_Id = $"region{p_First}";
            var s_Reads = new List<string>();
            var s_Written = new List<string>();
            var s_Arrays = new HashSet<string>();
            var s_SideEffects = false;

            void Read(DxbcOperand p_Operand)
            {
                foreach (var s_Index in p_Operand.Indices.Where(p_Index => p_Index.Relative != null))
                    Read(s_Index.Relative!);
                if (p_Operand.TypeCode is 4 or 5 or 6 or 7 or 13 || p_Operand.Mode == OperandComponents.None)
                    return;
                foreach (var s_Lane in p_Operand.Components.Distinct())
                {
                    var s_Key = $"{p_Operand.Register}.{c_Lanes[s_Lane]}";
                    if (!s_Written.Contains(s_Key) && !p_Operand.IsRelative)
                        s_Reads.Add(ReadRegister(p_Operand, s_Lane));
                }
            }

            foreach (var s_Instruction in p_Body.Where(p_I => !p_I.IsDeclaration))
            {
                var s_Destinations = DestinationCount(s_Instruction);
                for (var o = s_Destinations; o < s_Instruction.Operands.Count; o++)
                    Read(s_Instruction.Operands[o]);

                for (var o = 0; o < s_Destinations; o++)
                {
                    var s_Operand = s_Instruction.Operands[o];
                    foreach (var s_Index in s_Operand.Indices.Where(p_Index => p_Index.Relative != null))
                        Read(s_Index.Relative!);
                    if (!s_StateTypes.Contains(s_Operand.TypeCode))
                    {
                        s_SideEffects |= s_Operand.TypeCode is 30 or 31;
                        continue;
                    }

                    if (s_Operand.IsRelative)
                    {
                        s_Arrays.Add(s_Operand.Type + s_Operand.Indices[0].Immediate);
                        continue;
                    }

                    foreach (var s_Lane in s_Operand.Components)
                    {
                        var s_Key = $"{s_Operand.Register}.{c_Lanes[s_Lane]}";
                        if (!s_Written.Contains(s_Key))
                        {
                            if (m_State.TryGetValue(s_Key, out var s_Old))
                                s_Reads.Add(s_Old);
                            s_Written.Add(s_Key);
                        }
                    }
                }

                s_SideEffects |= s_Instruction.Name is "discard" || s_Instruction.Name.StartsWith("store_", StringComparison.Ordinal)
                    || s_Instruction.Name.Contains("atomic", StringComparison.Ordinal) || s_Instruction.Name.StartsWith("emit", StringComparison.Ordinal)
                    || s_Instruction.Name.StartsWith("cut", StringComparison.Ordinal);
            }

            var s_First = Instructions[p_First];
            var s_Last = Instructions[p_Last];
            var s_Bytes = Instructions.Skip(p_First).Take(p_Last - p_First + 1).Where(p_I => !p_I.IsDeclaration).Sum(p_I => p_I.Length);
            m_ReadOnly += s_Bytes;

            Add(new GraphNode(s_Id, "region", s_Written, [new GraphArgument("reads", -1, s_Reads.Distinct().ToList(), false, false)],
                Instruction: p_First, LastInstruction: p_Last, Opcode: s_First.Name, Reason: p_Reason, Offset: s_First.Offset,
                Length: s_Last.Offset + s_Last.Length - s_First.Offset));
            m_Diagnostics.Add(new InspectionDiagnostic(p_Reason.Replace('-', '_'),
                $"Instructions {p_First}-{p_Last} ({s_First.Name}) are kept read-only: {p_Reason}.", Instruction: p_First));

            foreach (var s_Key in s_Written)
                m_State[s_Key] = $"{s_Id}:{s_Key}";
            foreach (var s_Array in s_Arrays)
            {
                m_Poisoned[s_Array] = s_Id;
                foreach (var s_Key in m_State.Keys.Where(p_Key => p_Key.StartsWith(s_Array + "[", StringComparison.Ordinal)).ToList())
                    m_State[s_Key] = $"{s_Id}:{s_Key}";
            }

            if (s_SideEffects)
                m_SideEffects.Add(s_Id);
        }

        /// <summary>How many leading operands an instruction writes, for an instruction inside a region.</summary>
        static int DestinationCount(DxbcInstruction p_Instruction)
        {
            var s_Name = p_Instruction.Name;
            if (s_TwoResults.Contains(s_Name))
                return 2;
            if (s_Componentwise.Contains(s_Name) || s_Dots.ContainsKey(s_Name) || s_ResourceReads.ContainsKey(s_Name) || s_Name.StartsWith("ld", StringComparison.Ordinal)
                || s_Name.StartsWith("imm_atomic", StringComparison.Ordinal) || s_Name.StartsWith("store_", StringComparison.Ordinal)
                || s_Name.StartsWith("atomic", StringComparison.Ordinal) || s_Name.StartsWith("d", StringComparison.Ordinal) && s_Name is not "discard" and not "default")
                return p_Instruction.Operands.Count > 0 ? 1 : 0;
            return 0;
        }

        static string TypeOf(string p_Name) => p_Name switch
        {
            "eq" or "ne" or "lt" or "ge" or "ieq" or "ine" or "ilt" or "ige" or "ult" or "uge" => "mask",
            "iadd" or "imul" or "imad" or "imax" or "imin" or "ineg" or "ishl" or "ishr" or "ftoi" or "ibfe" or "firstbit_shi" => "int",
            "and" or "or" or "xor" or "not" or "ushr" or "umax" or "umin" or "umul" or "umad" or "udiv" or "ftou" or "ubfe" or "bfi" or "bfrev"
                or "countbits" or "firstbit_hi" or "firstbit_lo" or "uaddc" or "usubb" or "f32tof16" => "uint",
            "mov" or "movc" or "swapc" => "bits",
            _ => "float",
        };

        public ShaderGraph Finish()
        {
            var s_Final = m_State.Where(p_P => IsOutput(p_P.Key[..p_P.Key.LastIndexOf('.')]))
                .OrderBy(p_P => p_P.Key[..p_P.Key.LastIndexOf('.')], StringComparer.Ordinal).ThenBy(p_P => c_Lanes.IndexOf(p_P.Key[^1])).ToList();
            FinishMerges(s_Final.Select(p_P => p_P.Value));

            var s_Outputs = new List<GraphOutput>();
            foreach (var (s_Key, s_Value) in s_Final)
            {
                var s_Dot = s_Key.LastIndexOf('.');
                s_Outputs.Add(new GraphOutput(s_Key[..s_Dot], s_Key[(s_Dot + 1)..], s_Value, ReadOnlyBehind([s_Value])));
            }

            var s_Total = Instructions.Sum(p_I => p_I.Length);
            var s_Coverage = new GraphCoverage(m_Exact, m_ReadOnly, m_Declarations, m_Return, s_Total);
            if (m_Exact + m_ReadOnly + m_Declarations + m_Return != s_Total)
                m_Diagnostics.Add(new InspectionDiagnostic("coverage_gap",
                    $"Exact {m_Exact}, read-only {m_ReadOnly}, declarations {m_Declarations} and return {m_Return} bytes do not add up to {s_Total}."));

            return new ShaderGraph(m_Nodes, s_Outputs, m_SideEffects, [], s_Coverage, m_Diagnostics,
                Declarations());
        }

        GraphDeclarations Declarations()
        {
            var s_Buffers = new List<ConstantBufferDeclaration>();
            var s_Textures = new List<TextureDeclaration>();
            var s_Samplers = new List<SamplerDeclaration>();
            var s_Inputs = new List<InputDeclaration>();
            IReadOnlyList<uint> s_Immediate = [];
            foreach (var s_Declaration in Instructions.Where(p_I => p_I.IsDeclaration))
            {
                switch (s_Declaration.Name)
                {
                    case "dcl_constantbuffer":
                        s_Buffers.Add(new ConstantBufferDeclaration((int)s_Declaration.Operands[0].Indices[0].Immediate, (int)s_Declaration.Operands[0].Indices[1].Immediate));
                        break;
                    case "dcl_immediateConstantBuffer":
                        s_Immediate = s_Declaration.Tokens;
                        break;
                    case "dcl_resource":
                        s_Textures.Add(new TextureDeclaration((int)s_Declaration.Operands[0].Indices[0].Immediate, DimensionOf(s_Declaration.Text),
                            (s_Declaration.Tokens[0] & 0xf) switch { 3 => "int4", 4 => "uint4", _ => "float4" }));
                        break;
                    case "dcl_sampler":
                        s_Samplers.Add(new SamplerDeclaration((int)s_Declaration.Operands[0].Indices[0].Immediate, (s_Declaration.Controls & 0xf) == 1));
                        break;
                    case "dcl_input_ps" or "dcl_input_ps_siv":
                    {
                        var s_Operand = s_Declaration.Operands[0];
                        var s_Mask = s_Operand.Components.Aggregate(0, (p_Mask, p_Lane) => p_Mask | 1 << p_Lane);
                        s_Inputs.Add(new InputDeclaration((int)s_Operand.Indices[0].Immediate, s_Mask, s_Declaration.Controls & 0xf));
                        break;
                    }
                }
            }

            return new GraphDeclarations(p_Program.Profile, s_Buffers, s_Textures, s_Samplers, s_Inputs, s_Immediate);
        }

        /// <summary>
        /// Keeps only the merge lanes something reads, adding the undefined node a kept lane depends on where one side never
        /// wrote it. Later merges go first, since they can read the lanes of earlier ones.
        /// </summary>
        void FinishMerges(IEnumerable<string> p_Outputs)
        {
            var s_Reads = new Dictionary<string, int>();
            void Count(string p_Value, int p_By) => s_Reads[p_Value] = s_Reads.GetValueOrDefault(p_Value) + p_By;
            foreach (var s_Source in m_Nodes.SelectMany(p_N => p_N.Arguments).SelectMany(p_A => p_A.Sources).Concat(p_Outputs))
                Count(s_Source, 1);

            for (var m = m_Merges.Count - 1; m >= 0; m--)
            {
                var s_Merge = m_ById[m_Merges[m]];
                var s_Kept = new List<int>();
                for (var k = 0; k < s_Merge.Lanes.Count; k++)
                {
                    var s_Sides = s_Merge.Arguments.Select(p_A => p_A.Sources[k]).ToList();
                    if (s_Reads.GetValueOrDefault($"{s_Merge.Id}:{s_Merge.Lanes[k]}") > 0)
                    {
                        foreach (var s_Source in s_Sides.Where(p_S => p_S.StartsWith("undefined_", StringComparison.Ordinal)))
                            Undefined(NodeOf(s_Source)["undefined_".Length..]);
                        s_Kept.Add(k);
                        continue;
                    }

                    foreach (var s_Source in s_Sides)
                        Count(s_Source, -1);
                }

                if (s_Kept.Count == s_Merge.Lanes.Count)
                    continue;

                var s_Index = m_Nodes.IndexOf(s_Merge);
                if (s_Kept.Count == 0)
                {
                    m_Nodes.RemoveAt(s_Index);
                    m_ById.Remove(s_Merge.Id);
                    continue;
                }

                var s_Trimmed = s_Merge with
                {
                    Lanes = s_Kept.Select(k => s_Merge.Lanes[k]).ToList(),
                    Arguments = s_Merge.Arguments.Select(p_A => p_A with { Sources = s_Kept.Select(k => p_A.Sources[k]).ToList() }).ToList(),
                };
                m_Nodes[s_Index] = s_Trimmed;
                m_ById[s_Merge.Id] = s_Trimmed;
            }
        }

        static bool IsOutput(string p_Register) => p_Register.StartsWith('o') && p_Register.Length > 1;

        /// <summary>The read-only nodes the values depend on.</summary>
        List<string> ReadOnlyBehind(IEnumerable<string> p_Values)
        {
            var s_Found = new SortedSet<string>(StringComparer.Ordinal);
            var s_Seen = new HashSet<string>();
            var s_Pending = new Stack<string>(p_Values.Select(NodeOf));
            while (s_Pending.Count > 0)
            {
                var s_Id = s_Pending.Pop();
                if (!s_Seen.Add(s_Id) || !m_ById.TryGetValue(s_Id, out var s_Node))
                    continue;
                if (s_Node.Kind is "region" or "indirect" or "undefined")
                    s_Found.Add(s_Id);
                foreach (var s_Argument in s_Node.Arguments)
                foreach (var s_Source in s_Argument.Sources)
                    s_Pending.Push(NodeOf(s_Source));
            }

            return s_Found.ToList();
        }
    }

    static string NodeOf(string p_Reference) => p_Reference[..p_Reference.IndexOf(':')];
}
