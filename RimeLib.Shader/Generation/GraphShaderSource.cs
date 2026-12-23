using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Inspection;

namespace RimeLib.Shader.Generation;

/// <summary>The HLSL of a pixel program, or null with the reasons it could not be written.</summary>
public sealed record GeneratedSource(string? Source, string Profile, IReadOnlyList<string> Problems);

/// <summary>
/// Writes HLSL that computes what a recovered pixel program computes. Every register lane is a uint holding the lane's
/// 32 bits, converted at each operation as the opcode reads it, so moves, selects and integer operations keep their bits.
/// Inputs, outputs, constant buffers, textures and samplers keep the program's semantics and registers. A branch becomes
/// an if whose arms assign the lanes its merge holds.
/// </summary>
public static class GraphShaderSource
{
    const string c_Lanes = "xyzw";

    /// <summary>The DXBC bitfield operations, which HLSL has no intrinsics for.</summary>
    const string c_Helpers = """
        uint rime_ubfe(uint p_Width, uint p_Offset, uint p_Value)
        {
            uint s_Width = p_Width & 31u;
            uint s_Offset = p_Offset & 31u;
            if (s_Width == 0u)
                return 0u;
            if (s_Width + s_Offset < 32u)
                return (p_Value << (32u - s_Width - s_Offset)) >> (32u - s_Width);
            return p_Value >> s_Offset;
        }

        uint rime_ibfe(uint p_Width, uint p_Offset, uint p_Value)
        {
            uint s_Width = p_Width & 31u;
            uint s_Offset = p_Offset & 31u;
            if (s_Width == 0u)
                return 0u;
            if (s_Width + s_Offset < 32u)
                return asuint(asint(p_Value << (32u - s_Width - s_Offset)) >> int(32u - s_Width));
            return asuint(asint(p_Value) >> int(s_Offset));
        }

        uint rime_bfi(uint p_Width, uint p_Offset, uint p_Insert, uint p_Base)
        {
            uint s_Width = p_Width & 31u;
            uint s_Offset = p_Offset & 31u;
            uint s_Mask = ((1u << s_Width) - 1u) << s_Offset;
            return ((p_Insert << s_Offset) & s_Mask) | (p_Base & ~s_Mask);
        }

        """;

    public static GeneratedSource Emit(ShaderProgram p_Interface, ShaderGraph p_Graph) =>
        new Emitter(p_Interface, p_Graph).Run();

    public static string NodeOf(string p_Reference) => p_Reference[..p_Reference.IndexOf(':')];

    public static string LaneOf(string p_Reference) => p_Reference[(p_Reference.IndexOf(':') + 1)..];

    /// <summary>The system values whose lanes are integers.</summary>
    internal static bool IsIntegerSystemValue(int p_SystemValue) => p_SystemValue is 4 or 5 or 6 or 7 or 8 or 9 or 10;

    /// <summary>Where each lane of a signature's registers lives: the element and its component.</summary>
    public static Dictionary<string, (int Element, int Component)> SignatureLanes(IReadOnlyList<ShaderSignatureElement> p_Elements, string p_File)
    {
        var s_Lanes = new Dictionary<string, (int, int)>();
        for (var e = 0; e < p_Elements.Count; e++)
        {
            var s_Element = p_Elements[e];
            var s_First = BitOperations.TrailingZeroCount(s_Element.Mask);
            for (var l = 0; l < 4; l++)
                if ((s_Element.Mask >> l & 1) != 0)
                    s_Lanes[$"{RegisterName(s_Element, p_File)}.{c_Lanes[l]}"] = (e, l - s_First);
        }

        return s_Lanes;
    }

    /// <summary>The register a signature element uses as the program names it: v3, o0, oDepth for the depth output or oMask for the coverage.</summary>
    internal static string RegisterName(ShaderSignatureElement p_Element, string p_File)
    {
        if (p_File == "o" && p_Element.SemanticName.Equals("SV_Depth", StringComparison.OrdinalIgnoreCase))
            return "oDepth";
        if (p_File == "o" && p_Element.SemanticName.Equals("SV_Coverage", StringComparison.OrdinalIgnoreCase))
            return "oMask";
        return $"{p_File}{p_Element.Register}";
    }

    static bool IsIntegerOutput(ShaderSignatureElement p_Element) => p_Element.SemanticName.Equals("SV_Coverage", StringComparison.OrdinalIgnoreCase);

    static string Sanitize(string p_Text) => new(p_Text.Select(p_C => char.IsAsciiLetterOrDigit(p_C) ? p_C : '_').ToArray());

    sealed class Emitter(ShaderProgram p_Interface, ShaderGraph p_Graph)
    {
        readonly Dictionary<string, GraphNode> m_ById = p_Graph.Nodes.ToDictionary(p_N => p_N.Id);
        readonly Dictionary<string, string> m_Inputs = new();
        readonly Dictionary<string, (string Field, bool Integer)> m_Outputs = new();
        readonly Dictionary<int, (string Dimension, string Element)> m_Textures = new();
        readonly List<string> m_Problems = [];
        readonly StringBuilder m_Body = new();
        int m_Depth = 1;

        public GeneratedSource Run()
        {
            foreach (var s_Node in p_Graph.Nodes.Where(p_N => p_N.Kind is "region" or "indirect" or "undefined"))
                m_Problems.Add($"{s_Node.Id} is read-only ({s_Node.Reason ?? s_Node.Kind}).");
            if (m_Problems.Count > 0)
                return new GeneratedSource(null, p_Graph.Declarations.Profile, m_Problems);

            var s_Header = Header();
            Block(null);
            foreach (var s_Output in p_Graph.Outputs)
            {
                if (m_Outputs.TryGetValue($"{s_Output.Register}.{s_Output.Lane}", out var s_Target))
                    Line(s_Target.Integer ? $"{s_Target.Field} = {Reference(s_Output.Source)};" : $"{s_Target.Field} = asfloat({Reference(s_Output.Source)});");
                else
                    m_Problems.Add($"{s_Output.Register}.{s_Output.Lane} is not in the output signature.");
            }

            if (m_Problems.Count > 0)
                return new GeneratedSource(null, p_Graph.Declarations.Profile, m_Problems);

            var s_Source = new StringBuilder(s_Header);
            var s_Parameter = p_Interface.Inputs.Count > 0 ? "RimeInput p_In" : "";
            s_Source.Append($"RimeOutput Main({s_Parameter})\n{{\n    RimeOutput s_Out = (RimeOutput)0;\n");
            s_Source.Append(m_Body);
            s_Source.Append("    return s_Out;\n}\n");
            return new GeneratedSource(s_Source.ToString(), p_Graph.Declarations.Profile, []);
        }

        string Header()
        {
            var s_Header = new StringBuilder(c_Helpers);
            var s_Declarations = p_Graph.Declarations;
            foreach (var s_Buffer in s_Declarations.ConstantBuffers)
                s_Header.Append($"cbuffer RimeConstants{s_Buffer.Slot} : register(b{s_Buffer.Slot})\n{{\n    float4 cb{s_Buffer.Slot}[{s_Buffer.Size}];\n}};\n\n");

            if (s_Declarations.ImmediateConstants is { Count: > 0 } s_Words)
            {
                var s_Rows = Enumerable.Range(0, s_Words.Count / 4)
                    .Select(r => $"uint4({string.Join(", ", s_Words.Skip(4 * r).Take(4).Select(p_W => $"0x{p_W:x8}u"))})");
                s_Header.Append($"static const uint4 icb[{s_Words.Count / 4}] =\n{{\n    {string.Join(",\n    ", s_Rows)}\n}};\n\n");
            }

            foreach (var s_Texture in s_Declarations.Textures)
            {
                var s_Type = s_Texture.Dimension switch
                {
                    "buffer" => "Buffer", "texture1d" => "Texture1D", "texture2d" => "Texture2D", "texture2dms" => "Texture2DMS",
                    "texture3d" => "Texture3D", "texturecube" => "TextureCube", "texture1darray" => "Texture1DArray",
                    "texture2darray" => "Texture2DArray", "texture2dmsarray" => "Texture2DMSArray", "texturecubearray" => "TextureCubeArray",
                    _ => null,
                };
                if (s_Type == null)
                {
                    m_Problems.Add($"t{s_Texture.Slot} has the unsupported dimension {s_Texture.Dimension}.");
                    continue;
                }

                m_Textures[s_Texture.Slot] = (s_Texture.Dimension, s_Texture.Element);
                s_Header.Append($"{s_Type}<{s_Texture.Element}> t{s_Texture.Slot} : register(t{s_Texture.Slot});\n");
            }

            foreach (var s_Sampler in s_Declarations.Samplers)
                s_Header.Append($"{(s_Sampler.Comparison ? "SamplerComparisonState" : "SamplerState")} s{s_Sampler.Slot} : register(s{s_Sampler.Slot});\n");

            s_Header.Append("\nstruct RimeInput\n{\n");
            for (var e = 0; e < p_Interface.Inputs.Count; e++)
            {
                var s_Element = p_Interface.Inputs[e];
                var s_Integer = IsIntegerSystemValue(s_Element.SystemValue);
                var s_Width = BitOperations.PopCount((uint)s_Element.Mask);
                var s_Type = (s_Integer ? "uint" : "float") + (s_Width > 1 ? s_Width.ToString(CultureInfo.InvariantCulture) : "");
                s_Header.Append($"    {Interpolation(s_Element)}{s_Type} f{e} : {Semantic(s_Element)};\n");
            }

            foreach (var (s_Lane, (s_Element, s_Component)) in SignatureLanes(p_Interface.Inputs, "v"))
            {
                var s_Field = $"p_In.f{s_Element}" + (BitOperations.PopCount((uint)p_Interface.Inputs[s_Element].Mask) > 1 ? $".{c_Lanes[s_Component]}" : "");
                m_Inputs[s_Lane] = IsIntegerSystemValue(p_Interface.Inputs[s_Element].SystemValue) ? s_Field : $"asuint({s_Field})";
            }

            s_Header.Append("};\n\nstruct RimeOutput\n{\n");
            for (var e = 0; e < p_Interface.Outputs.Count; e++)
            {
                var s_Element = p_Interface.Outputs[e];
                var s_Width = BitOperations.PopCount((uint)s_Element.Mask);
                var s_Type = (IsIntegerOutput(s_Element) ? "uint" : "float") + (s_Width > 1 ? s_Width.ToString(CultureInfo.InvariantCulture) : "");
                s_Header.Append($"    {s_Type} f{e} : {Semantic(s_Element)};\n");
            }

            foreach (var (s_Lane, (s_Element, s_Component)) in SignatureLanes(p_Interface.Outputs, "o"))
            {
                var s_Field = $"s_Out.f{s_Element}" + (BitOperations.PopCount((uint)p_Interface.Outputs[s_Element].Mask) > 1 ? $".{c_Lanes[s_Component]}" : "");
                m_Outputs[s_Lane] = (s_Field, IsIntegerOutput(p_Interface.Outputs[s_Element]));
            }

            s_Header.Append("};\n\n");
            return s_Header.ToString();
        }

        static string Semantic(ShaderSignatureElement p_Element)
        {
            var s_SystemName = p_Element.SemanticName.StartsWith("SV_", StringComparison.OrdinalIgnoreCase);
            return s_SystemName && p_Element.SemanticIndex == 0 && !p_Element.SemanticName.Equals("SV_Target", StringComparison.OrdinalIgnoreCase)
                ? p_Element.SemanticName
                : p_Element.SemanticName + p_Element.SemanticIndex.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>The interpolation modifier of the input declaration that covers the element, empty for linear.</summary>
        string Interpolation(ShaderSignatureElement p_Element)
        {
            var s_Declaration = p_Graph.Declarations.Inputs.FirstOrDefault(p_I => p_I.Register == p_Element.Register && (p_I.Mask & p_Element.Mask) != 0);
            if (s_Declaration == null || IsIntegerSystemValue(p_Element.SystemValue))
                return "";

            return s_Declaration.Interpolation switch
            {
                1 => "nointerpolation ",
                3 => "centroid ",
                4 => "noperspective ",
                5 => "noperspective centroid ",
                6 => "sample ",
                7 => "noperspective sample ",
                _ => "",
            };
        }

        void Line(string p_Text) => m_Body.Append(' ', 4 * m_Depth).Append(p_Text).Append('\n');

        static string Variable(string p_Node, string p_Lane) => $"{Sanitize(p_Node)}_{Sanitize(p_Lane)}";

        /// <summary>The 32 bits a value reference names, as a uint expression.</summary>
        string Reference(string p_Reference)
        {
            var s_Id = NodeOf(p_Reference);
            var s_Lane = LaneOf(p_Reference);
            if (!m_ById.TryGetValue(s_Id, out var s_Node))
            {
                m_Problems.Add($"{p_Reference} names no node.");
                return "0u";
            }

            switch (s_Node.Kind)
            {
                case "literal":
                    return $"0x{s_Node.Values![System.Math.Min(c_Lanes.IndexOf(s_Lane[0]), s_Node.Values.Count - 1)]:x8}u";
                case "input":
                    if (m_Inputs.TryGetValue($"{s_Node.Register}.{s_Lane}", out var s_Input))
                        return s_Input;
                    m_Problems.Add($"{s_Node.Register}.{s_Lane} is not in the input signature.");
                    return "0u";
                case "constant":
                    return s_Node.Register!.StartsWith("icb", StringComparison.Ordinal)
                        ? $"{s_Node.Register}.{s_Lane}"
                        : $"asuint({s_Node.Register}.{s_Lane})";
                default:
                    return Variable(s_Id, s_Lane);
            }
        }

        string Float(GraphArgument p_Argument, int p_Lane)
        {
            var s_Value = $"asfloat({Reference(p_Argument.Sources[p_Lane])})";
            if (p_Argument.Absolute)
                s_Value = $"abs({s_Value})";
            return p_Argument.Negate ? $"(-{s_Value})" : s_Value;
        }

        string Int(GraphArgument p_Argument, int p_Lane)
        {
            var s_Value = $"asint({Reference(p_Argument.Sources[p_Lane])})";
            return p_Argument.Negate ? $"(-{s_Value})" : s_Value;
        }

        string Uint(GraphArgument p_Argument, int p_Lane) =>
            p_Argument.Negate ? $"asuint(-asint({Reference(p_Argument.Sources[p_Lane])}))" : Reference(p_Argument.Sources[p_Lane]);

        /// <summary>A source of a move or select: its bits, or with a modifier the float it applies to.</summary>
        string Bits(GraphArgument p_Argument, int p_Lane) =>
            p_Argument.Negate || p_Argument.Absolute ? $"asuint({Float(p_Argument, p_Lane)})" : Reference(p_Argument.Sources[p_Lane]);

        static string Result(GraphNode p_Node, string p_Float) => p_Node.Saturate ? $"asuint(saturate({p_Float}))" : $"asuint({p_Float})";

        static string Mask(string p_Condition) => $"(({p_Condition}) ? 0xffffffffu : 0u)";

        /// <summary>Writes the nodes of one block in program order: the top level, or one arm of a branch.</summary>
        void Block(string? p_Block)
        {
            foreach (var s_Node in p_Graph.Nodes.Where(p_N => p_N.Block == p_Block))
            {
                switch (s_Node.Kind)
                {
                    case "operation":
                        Operation(s_Node);
                        break;
                    case "resource":
                        Resource(s_Node);
                        break;
                    case "indexed":
                        Indexed(s_Node);
                        break;
                    case "discard":
                        Line($"if ({Reference(s_Node.Arguments[0].Sources[0])} {(s_Node.Opcode == "discard_nz" ? "!=" : "==")} 0u)");
                        Line("    discard;");
                        break;
                    case "branch":
                        Branch(s_Node);
                        break;
                }
            }
        }

        void Branch(GraphNode p_Branch)
        {
            var s_Merge = p_Graph.Nodes.FirstOrDefault(p_N => p_N.Kind == "merge" && p_N.Branch == p_Branch.Id);
            if (s_Merge != null)
                foreach (var s_Lane in s_Merge.Lanes)
                    Line($"uint {Variable(s_Merge.Id, s_Lane)};");

            Line($"if ({Reference(p_Branch.Arguments[0].Sources[0])} {(p_Branch.Opcode == "if_nz" ? "!=" : "==")} 0u)");
            Arm($"{p_Branch.Id}.then", s_Merge, 0);
            Line("else");
            Arm($"{p_Branch.Id}.else", s_Merge, 1);
        }

        void Arm(string p_Block, GraphNode? p_Merge, int p_Side)
        {
            Line("{");
            m_Depth++;
            Block(p_Block);
            if (p_Merge != null)
                for (var k = 0; k < p_Merge.Lanes.Count; k++)
                    Line($"{Variable(p_Merge.Id, p_Merge.Lanes[k])} = {Reference(p_Merge.Arguments[p_Side].Sources[k])};");
            m_Depth--;
            Line("}");
        }

        void Operation(GraphNode p_Node)
        {
            var s_Arguments = p_Node.Arguments;
            for (var i = 0; i < p_Node.Lanes.Count; i++)
            {
                var s_Value = Value(p_Node, s_Arguments, i);
                if (s_Value == null)
                {
                    m_Problems.Add($"{p_Node.Id} ({p_Node.Opcode}{(p_Node.Result is { } s_Result ? $" result {s_Result}" : "")}) has no HLSL form.");
                    return;
                }

                Line($"uint {Variable(p_Node.Id, p_Node.Lanes[i])} = {s_Value};");
            }
        }

        string? Value(GraphNode p_Node, IReadOnlyList<GraphArgument> p_Arguments, int i)
        {
            string F(int p_Argument) => Float(p_Arguments[p_Argument], i);
            string I(int p_Argument) => Int(p_Arguments[p_Argument], i);
            string U(int p_Argument) => Uint(p_Arguments[p_Argument], i);
            string R(string p_Float) => Result(p_Node, p_Float);

            string Dot(int p_Count) =>
                R($"dot(float{p_Count}({string.Join(", ", Enumerable.Range(0, p_Count).Select(k => Float(p_Arguments[0], k)))}), "
                    + $"float{p_Count}({string.Join(", ", Enumerable.Range(0, p_Count).Select(k => Float(p_Arguments[1], k)))}))");

            return p_Node.Opcode switch
            {
                "add" => R($"{F(0)} + {F(1)}"),
                "mul" => R($"{F(0)} * {F(1)}"),
                "mad" => R($"mad({F(0)}, {F(1)}, {F(2)})"),
                "div" => R($"{F(0)} / {F(1)}"),
                "min" => R($"min({F(0)}, {F(1)})"),
                "max" => R($"max({F(0)}, {F(1)})"),
                "sqrt" => R($"sqrt({F(0)})"),
                "rsq" => R($"rsqrt({F(0)})"),
                "rcp" => R($"rcp({F(0)})"),
                "frc" => R($"frac({F(0)})"),
                "round_ni" => R($"floor({F(0)})"),
                "round_pi" => R($"ceil({F(0)})"),
                "round_ne" => R($"round({F(0)})"),
                "round_z" => R($"trunc({F(0)})"),
                "exp" => R($"exp2({F(0)})"),
                "log" => R($"log2({F(0)})"),
                "dp2" => Dot(2),
                "dp3" => Dot(3),
                "dp4" => Dot(4),
                "mov" => p_Node.Saturate ? R(F(0)) : Bits(p_Arguments[0], i),
                "movc" => p_Node.Saturate
                    ? R($"{Reference(p_Arguments[0].Sources[i])} != 0u ? {F(1)} : {F(2)}")
                    : $"({Reference(p_Arguments[0].Sources[i])} != 0u ? {Bits(p_Arguments[1], i)} : {Bits(p_Arguments[2], i)})",
                "swapc" => p_Node.Result == 0
                    ? $"({Reference(p_Arguments[0].Sources[i])} != 0u ? {Bits(p_Arguments[2], i)} : {Bits(p_Arguments[1], i)})"
                    : $"({Reference(p_Arguments[0].Sources[i])} != 0u ? {Bits(p_Arguments[1], i)} : {Bits(p_Arguments[2], i)})",
                "eq" => Mask($"{F(0)} == {F(1)}"),
                "ne" => Mask($"{F(0)} != {F(1)}"),
                "lt" => Mask($"{F(0)} < {F(1)}"),
                "ge" => Mask($"{F(0)} >= {F(1)}"),
                "ieq" => Mask($"{I(0)} == {I(1)}"),
                "ine" => Mask($"{I(0)} != {I(1)}"),
                "ilt" => Mask($"{I(0)} < {I(1)}"),
                "ige" => Mask($"{I(0)} >= {I(1)}"),
                "ult" => Mask($"{U(0)} < {U(1)}"),
                "uge" => Mask($"{U(0)} >= {U(1)}"),
                "and" => $"({U(0)} & {U(1)})",
                "or" => $"({U(0)} | {U(1)})",
                "xor" => $"({U(0)} ^ {U(1)})",
                "not" => $"(~{U(0)})",
                "iadd" => $"asuint({I(0)} + {I(1)})",
                "imad" => $"asuint({I(0)} * {I(1)} + {I(2)})",
                "imax" => $"asuint(max({I(0)}, {I(1)}))",
                "imin" => $"asuint(min({I(0)}, {I(1)}))",
                "ineg" => $"asuint(-{I(0)})",
                "imul" when p_Node.Result == 1 => $"asuint({I(0)} * {I(1)})",
                "umul" when p_Node.Result == 1 => $"({U(0)} * {U(1)})",
                "udiv" => p_Node.Result == 0 ? $"({U(0)} / {U(1)})" : $"({U(0)} % {U(1)})",
                "umad" => $"({U(0)} * {U(1)} + {U(2)})",
                "umax" => $"max({U(0)}, {U(1)})",
                "umin" => $"min({U(0)}, {U(1)})",
                "ishl" => $"({U(0)} << ({U(1)} & 31u))",
                "ishr" => $"asuint({I(0)} >> int({U(1)} & 31u))",
                "ushr" => $"({U(0)} >> ({U(1)} & 31u))",
                "ftoi" => $"asuint(int({F(0)}))",
                "ftou" => $"uint({F(0)})",
                "itof" => R($"float({I(0)})"),
                "utof" => R($"float({U(0)})"),
                "sincos" => R(p_Node.Result == 0 ? $"sin({F(0)})" : $"cos({F(0)})"),
                "f32tof16" => $"f32tof16({F(0)})",
                "f16tof32" => R($"f16tof32({U(0)})"),
                "countbits" => $"countbits({U(0)})",
                "firstbit_lo" => $"firstbitlow({U(0)})",
                // DXBC counts the high bit from the most significant end, HLSL from the least.
                "firstbit_hi" => $"({U(0)} == 0u ? 0xffffffffu : 31u - firstbithigh({U(0)}))",
                "firstbit_shi" => $"(({I(0)} == 0 || {I(0)} == -1) ? 0xffffffffu : 31u - asuint(firstbithigh({I(0)})))",
                "bfrev" => $"reversebits({U(0)})",
                "ubfe" => $"rime_ubfe({U(0)}, {U(1)}, {U(2)})",
                "ibfe" => $"rime_ibfe({U(0)}, {U(1)}, {U(2)})",
                "bfi" => $"rime_bfi({U(0)}, {U(1)}, {U(2)}, {U(3)})",
                "deriv_rtx" => R($"ddx({F(0)})"),
                "deriv_rty" => R($"ddy({F(0)})"),
                "deriv_rtx_coarse" => R($"ddx_coarse({F(0)})"),
                "deriv_rty_coarse" => R($"ddy_coarse({F(0)})"),
                "deriv_rtx_fine" => R($"ddx_fine({F(0)})"),
                "deriv_rty_fine" => R($"ddy_fine({F(0)})"),
                _ => null,
            };
        }

        GraphArgument? Pin(GraphNode p_Node, string p_Pin) => p_Node.Arguments.FirstOrDefault(p_A => p_A.Pin == p_Pin);

        string Vector(GraphArgument p_Argument, int p_Count, bool p_Integer) =>
            (p_Integer ? "int" : "float") + (p_Count > 1 ? p_Count.ToString(CultureInfo.InvariantCulture) : "")
            + $"({string.Join(", ", Enumerable.Range(0, p_Count).Select(k => p_Integer ? Int(p_Argument, k) : Float(p_Argument, k)))})";

        /// <summary>The texel offset argument of a read, when it has a non-zero one.</summary>
        static string Offset(GraphNode p_Node, int p_Count) =>
            p_Node.Offsets is { } s_Offsets && s_Offsets.Any(p_O => p_O != 0)
                ? $", int{(p_Count > 1 ? p_Count.ToString(CultureInfo.InvariantCulture) : "")}({string.Join(", ", s_Offsets.Take(p_Count))})"
                : "";

        static int OffsetLanes(string p_Dimension) => p_Dimension switch
        {
            "texture1d" or "texture1darray" => 1,
            "texture3d" => 3,
            _ => 2,
        };

        void Resource(GraphNode p_Node)
        {
            var s_Texture = Pin(p_Node, "texture")?.Register;
            if (s_Texture == null || !int.TryParse(s_Texture.AsSpan(1), out var s_Slot) || !m_Textures.TryGetValue(s_Slot, out var s_Declared))
            {
                m_Problems.Add($"{p_Node.Id} ({p_Node.Opcode}) reads no declared texture.");
                return;
            }

            var s_Sampler = Pin(p_Node, "sampler")?.Register;
            var s_Dimension = s_Declared.Dimension;
            var s_Coordinate = Pin(p_Node, "coordinate");
            string Coordinate() => Vector(s_Coordinate!, s_Coordinate!.Sources.Count, false);
            string Scalar(string p_Pin) => Float(Pin(p_Node, p_Pin)!, 0);
            string Gradient(string p_Pin) => Vector(Pin(p_Node, p_Pin)!, OffsetLanes(s_Dimension) + (s_Dimension.StartsWith("texturecube", StringComparison.Ordinal) ? 1 : 0), false);
            var s_Offset = Offset(p_Node, OffsetLanes(s_Dimension));

            string? s_Read = p_Node.Opcode switch
            {
                "sample" => $"{s_Texture}.Sample({s_Sampler}, {Coordinate()}{s_Offset})",
                "sample_l" => $"{s_Texture}.SampleLevel({s_Sampler}, {Coordinate()}, {Scalar("lod")}{s_Offset})",
                "sample_b" => $"{s_Texture}.SampleBias({s_Sampler}, {Coordinate()}, {Scalar("bias")}{s_Offset})",
                "sample_d" => $"{s_Texture}.SampleGrad({s_Sampler}, {Coordinate()}, {Gradient("ddx")}, {Gradient("ddy")}{s_Offset})",
                "sample_c" => $"{s_Texture}.SampleCmp({s_Sampler}, {Coordinate()}, {Scalar("reference")}{s_Offset}).xxxx",
                "sample_c_lz" => $"{s_Texture}.SampleCmpLevelZero({s_Sampler}, {Coordinate()}, {Scalar("reference")}{s_Offset}).xxxx",
                "ld" => Load(p_Node, s_Texture, s_Dimension, s_Offset),
                _ => null,
            };
            if (s_Read == null)
            {
                m_Problems.Add($"{p_Node.Id} ({p_Node.Opcode} on {s_Dimension}) has no HLSL form.");
                return;
            }

            var s_Name = Sanitize(p_Node.Id);
            var s_Integer = s_Declared.Element != "float4" && p_Node.Opcode is not ("sample_c" or "sample_c_lz");
            Line($"{(s_Integer ? s_Declared.Element : "float4")} {s_Name} = {s_Read};");
            for (var i = 0; i < p_Node.Lanes.Count; i++)
            {
                var s_Channel = p_Node.Channels?[i] ?? c_Lanes.IndexOf(p_Node.Lanes[i][0]);
                var s_Texel = $"{s_Name}.{c_Lanes[s_Channel]}";
                Line($"uint {Variable(p_Node.Id, p_Node.Lanes[i])} = {(s_Integer ? $"asuint({s_Texel})" : Result(p_Node, s_Texel))};");
            }
        }

        /// <summary>A load at an integer address: the coordinate lanes the dimension uses, then the mip level in the last lane.</summary>
        string? Load(GraphNode p_Node, string p_Texture, string p_Dimension, string p_Offset)
        {
            var s_Address = Pin(p_Node, "address");
            if (s_Address == null || s_Address.Sources.Count < 4)
                return null;

            string A(int p_Lane) => Int(s_Address, p_Lane);
            return p_Dimension switch
            {
                "buffer" => $"{p_Texture}.Load({A(0)})",
                "texture1d" => $"{p_Texture}.Load(int2({A(0)}, {A(3)}){p_Offset})",
                "texture2d" or "texture1darray" => $"{p_Texture}.Load(int3({A(0)}, {A(1)}, {A(3)}){p_Offset})",
                "texture2darray" or "texture3d" => $"{p_Texture}.Load(int4({A(0)}, {A(1)}, {A(2)}, {A(3)}){p_Offset})",
                _ => null,
            };
        }

        /// <summary>A read of a constant buffer or the immediate constant buffer at a register index.</summary>
        void Indexed(GraphNode p_Node)
        {
            var s_Indexing = p_Node.Indexing!;
            if (p_Node.Arguments.Count != 1 || s_Indexing.File is not ("cb" or "icb"))
            {
                m_Problems.Add($"{p_Node.Id} reads {p_Node.Register}, which has no HLSL form.");
                return;
            }

            if (s_Indexing.File == "cb" && s_Indexing.Position != 1)
            {
                m_Problems.Add($"{p_Node.Id} indexes the buffer number of {p_Node.Register}.");
                return;
            }

            var s_Element = $"asint({Reference(p_Node.Arguments[0].Sources[0])}) + {s_Indexing.Base}";
            var s_Read = s_Indexing.File == "icb" ? $"icb[{s_Element}]" : $"asuint(cb{s_Indexing.Buffer}[{s_Element}])";
            var s_Name = Sanitize(p_Node.Id);
            Line($"uint4 {s_Name} = {s_Read};");
            foreach (var s_Lane in p_Node.Lanes)
                Line($"uint {Variable(p_Node.Id, s_Lane)} = {s_Name}.{s_Lane};");
        }
    }
}
