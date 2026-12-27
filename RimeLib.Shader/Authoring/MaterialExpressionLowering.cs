using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Generation;
using RimeLib.Shader.Inspection;

namespace RimeLib.Shader.Authoring;

/// <summary>
/// Where an expression goes in a color pixel program: the program's sample of its diffuse texture (node Diffuse, which
/// gives an expression its uv0, and whose texture and sampler an expression Sample of DiffuseParameter reads), the
/// registers of the other texture parameters the program binds, and the lanes of the color parameter that multiply the
/// result (null for none). Layer covers that (null for none). Shift is added to the uv0 of the expression (null for none).
/// </summary>
public sealed record LoweringTarget(string Diffuse, string DiffuseParameter, IReadOnlyDictionary<string, string> Textures, IReadOnlyList<string>? Color,
    ColorLayer? Layer = null, TextureShift? Shift = null);

/// <summary>A move of a texture along one axis by a program value.</summary>
public sealed record TextureShift(TextureAxis Axis, string Value);

/// <summary>A color of three program values that covers another one by the program value Amount, times Strength.</summary>
public sealed record ColorLayer(IReadOnlyList<string> Color, string Amount, float Strength);

/// <summary>
/// An expression as nodes of a program: the nodes to add, and the values of the diffuse sample that now read the
/// expression's diffuse color instead (node:lane to value), for <see cref="ShaderGraphChanges.Relink"/>.
/// </summary>
public sealed record LoweredExpression(IReadOnlyList<ShaderNodeAddition> Additions, IReadOnlyDictionary<string, string> Replacements);

/// <summary>
/// Writes a material expression as nodes of a color pixel program, in place of the color its diffuse sample gives.
/// Only the nodes the Surface node depends on are written, and such a node with an unknown operation is refused. Every
/// link is checked against the operations it connects, and every node of a known operation against its fields. The code
/// of a Custom or MaterialColor node is compiled as a pixel program of its own, which is recovered and written as nodes;
/// code with branches, loops or resource reads is refused.
/// </summary>
public static class MaterialExpressionLowering
{
    const string c_Lanes = "xyzw";

    /// <summary>
    /// The nodes that compute the diffuse color of <paramref name="p_Expression"/> in the program of <paramref name="p_Graph"/>,
    /// times the color parameter. Without an expression the color parameter is the diffuse color. Throws
    /// <see cref="BuildException"/> naming the node and pin of a problem.
    /// </summary>
    public static LoweredExpression Lower(ShaderGraph p_Graph, MaterialExpression? p_Expression, LoweringTarget p_Target, string p_Surface) =>
        new Lowerer(p_Graph, p_Target, p_Surface).Run(p_Expression);

    /// <summary>A value of the expression: one program value per component.</summary>
    sealed record Value(IReadOnlyList<string> Lanes)
    {
        public int Width => Lanes.Count;
    }

    /// <summary>An argument of an added node: the value it reads and its modifiers.</summary>
    sealed record Operand(Value Value, bool Negate = false, bool Absolute = false);

    static string TypeName(int p_Width) => p_Width == 1 ? "float" : $"float{p_Width}";

    /// <summary>The width of an exact type name such as float3; null for floatN and the other variable types.</summary>
    static int? ExactWidth(string p_Type) => p_Type switch
    {
        "float" => 1,
        "float2" => 2,
        "float3" => 3,
        "float4" => 4,
        _ => null
    };

    static string Word(float p_Value) => $"#{BitConverter.SingleToUInt32Bits(p_Value):x8}";

    static Value Broadcast(Value p_Value, int p_Width) => p_Value.Width == p_Width ? p_Value : new Value(Enumerable.Repeat(p_Value.Lanes[0], p_Width).ToList());

    static Value Constant(float p_Value, int p_Width) => new(Enumerable.Repeat(Word(p_Value), p_Width).ToList());

    static Value Pick(Value p_Value, string p_Components) => new(p_Components.Select(p_C => p_Value.Lanes[c_Lanes.IndexOf(p_C)]).ToList());

    sealed class Lowerer(ShaderGraph p_Graph, LoweringTarget p_Target, string p_Surface)
    {
        readonly Dictionary<string, (ExpressionNode Node, int Index)> m_Nodes = new();
        readonly Dictionary<(string Node, string Input), ExpressionLink> m_Inputs = new();
        readonly Dictionary<string, Dictionary<string, Value>> m_Values = new();
        readonly HashSet<string> m_Visiting = new();
        readonly List<ShaderNodeAddition> m_Additions = new();
        readonly GraphNode m_Diffuse = p_Graph.Nodes.Single(p_N => p_N.Id == p_Target.Diffuse);
        Value? m_Coordinate;
        bool m_MaterialColor;
        int m_Next;

        BuildException Invalid(string p_Message, string? p_Node = null, string? p_Pin = null) =>
            new(BuildError.InvalidExpression, p_Message, Surface: p_Surface, Node: p_Node, Pin: p_Pin);

        Value Coordinate => m_Coordinate ??= Shifted(new Value(Pin(m_Diffuse, "coordinate").Sources.Take(2).ToList()));

        Value Shifted(Value p_Coordinate)
        {
            if (p_Target.Shift is not { } s_Shift)
                return p_Coordinate;

            var s_Along = Emit("add", 1, new Operand(new Value([p_Coordinate.Lanes[(int)s_Shift.Axis]])), new Operand(new Value([s_Shift.Value])));
            return new Value(p_Coordinate.Lanes.Select((p_Lane, i) => i == (int)s_Shift.Axis ? s_Along.Lanes[0] : p_Lane).ToList());
        }

        static GraphArgument Pin(GraphNode p_Node, string p_Pin) => p_Node.Arguments.Single(p_A => p_A.Pin == p_Pin);

        public LoweredExpression Run(MaterialExpression? p_Expression)
        {
            var s_Diffuse = p_Expression == null ? null : Diffuse(p_Expression);
            Value s_Color;
            if (p_Target.Color == null)
                s_Color = s_Diffuse ?? throw new ArgumentException("A lowering without an expression needs the color parameter.", nameof(p_Target));
            else
            {
                var s_Tint = new Value(p_Target.Color.Take(3).ToList());
                s_Color = s_Diffuse == null ? s_Tint : Emit("mul", 3, new Operand(s_Diffuse), new Operand(s_Tint));
            }

            if (p_Target.Layer is { } s_Layer)
            {
                var s_Amount = Emit("mul", 1, true, null, new Operand(new Value([s_Layer.Amount])), new Operand(Constant(s_Layer.Strength, 1)));
                s_Color = Lerp(s_Color, new Value(s_Layer.Color), Broadcast(s_Amount, 3));
            }

            // Each written lane of the sample gives a texel channel. The expression replaces the color channels; alpha stays.
            var s_Replacements = new Dictionary<string, string>();
            for (var i = 0; i < m_Diffuse.Lanes.Count; i++)
            {
                var s_Channel = m_Diffuse.Channels?[i] ?? c_Lanes.IndexOf(m_Diffuse.Lanes[i][0]);
                if (s_Channel < 3)
                    s_Replacements[$"{m_Diffuse.Id}:{m_Diffuse.Lanes[i]}"] = s_Color.Lanes[s_Channel];
            }

            return new LoweredExpression(m_Additions, s_Replacements);
        }

        /// <summary>The diffuse color an expression gives, three lanes.</summary>
        Value Diffuse(MaterialExpression p_Expression)
        {
            if (p_Expression.Nodes == null || p_Expression.Links == null || p_Expression.Output == null)
                throw Invalid("An expression needs nodes, links and an output.");

            for (var i = 0; i < p_Expression.Nodes.Count; i++)
            {
                var s_Node = p_Expression.Nodes[i];
                if (string.IsNullOrEmpty(s_Node.Id))
                    throw Invalid($"Node {i} has no id.");
                if (!m_Nodes.TryAdd(s_Node.Id, (s_Node, i)))
                    throw Invalid($"Two nodes have the id {s_Node.Id}.", s_Node.Id);

                if (MaterialExpressionSource.Operation(s_Node.Op) is { } s_Operation)
                    CheckFields(s_Node, s_Operation);
            }

            foreach (var s_Link in p_Expression.Links)
                CheckLink(s_Link);

            if (!m_Nodes.TryGetValue(p_Expression.Output, out var s_Output) || s_Output.Node.Op != "Surface")
                throw Invalid($"The output {p_Expression.Output} is not a Surface node of the expression.", p_Expression.Output);

            var s_Diffuse = Input(s_Output.Node, "diffuse") ?? throw Invalid("Connect the diffuse color.", s_Output.Node.Id, "diffuse");
            return s_Diffuse.Width switch
            {
                3 => s_Diffuse,
                4 => Pick(s_Diffuse, "xyz"),
                1 => Broadcast(s_Diffuse, 3),
                _ => throw Invalid($"Input diffuse is a {TypeName(s_Diffuse.Width)}. Connect a float3, a float4 (its rgb is used) or a float.",
                    s_Output.Node.Id, "diffuse")
            };
        }

        void CheckFields(ExpressionNode p_Node, ExpressionOperation p_Operation)
        {
            (string Name, bool Present)[] s_Fields =
                [("value", p_Node.Value != null), ("texture", p_Node.Texture != null), ("code", p_Node.Code != null), ("components", p_Node.Components != null)];
            var s_Extra = s_Fields.FirstOrDefault(p_F => p_F.Present && !p_Operation.Fields.Contains(p_F.Name));
            if (s_Extra.Name != null)
                throw Invalid($"A {p_Node.Op} node has no field {s_Extra.Name}.", p_Node.Id);

            var s_Values = p_Node.Op switch { "Color" => (4, 4), "Scalar" => (1, 1), "Vector" => (2, 4), _ => (0, 0) };
            if (s_Values.Item1 > 0 && (p_Node.Value == null || p_Node.Value.Length < s_Values.Item1 || p_Node.Value.Length > s_Values.Item2 ||
                    p_Node.Value.Any(p_V => !float.IsFinite(p_V))))
            {
                var s_Count = s_Values.Item1 == s_Values.Item2 ? $"{s_Values.Item1}" : $"{s_Values.Item1} to {s_Values.Item2}";
                throw Invalid($"A {p_Node.Op} node needs {s_Count} finite values.", p_Node.Id);
            }

            if (p_Node.Op == "Sample" && (string.IsNullOrEmpty(p_Node.Texture) ||
                    Encoding.UTF8.GetByteCount(p_Node.Texture) > MaterialExpressionSource.MaxTextureNameBytes || p_Node.Texture.Any(char.IsControl)))
                throw Invalid($"A Sample node needs the name of a texture parameter, at most {MaterialExpressionSource.MaxTextureNameBytes} bytes without control characters.",
                    p_Node.Id);

            if (p_Node.Op is "Custom" or "MaterialColor" && string.IsNullOrWhiteSpace(p_Node.Code))
                throw Invalid($"A {p_Node.Op} node needs code.", p_Node.Id);

            if (p_Node.Op == "Swizzle" && (p_Node.Components is not { Length: >= 1 and <= 4 } ||
                    !(p_Node.Components.All(p_C => "xyzw".Contains(p_C)) || p_Node.Components.All(p_C => "rgba".Contains(p_C)))))
                throw Invalid("A Swizzle node needs one to four components, all of xyzw or all of rgba, such as \"zyx\" or \"a\".", p_Node.Id);
        }

        /// <summary>Checks the pins of a link. A pin of a node with an unknown operation is checked only if the node is written.</summary>
        void CheckLink(ExpressionLink p_Link)
        {
            if (!m_Nodes.TryGetValue(p_Link.From ?? "", out var s_From))
                throw Invalid($"A link comes from the missing node {p_Link.From}.", p_Link.To, p_Link.Input);
            if (!m_Nodes.TryGetValue(p_Link.To ?? "", out var s_To))
                throw Invalid($"A link goes to the missing node {p_Link.To}.", p_Link.From, p_Link.Output);

            if (MaterialExpressionSource.Operation(s_From.Node.Op) is { } s_Source)
            {
                var s_Outputs = s_Source.Outputs.Select(p_P => p_P.Key).ToArray();
                if (!s_Outputs.Contains(p_Link.Output))
                    throw Invalid(s_Outputs.Length == 0
                        ? $"{s_From.Node.Op} has no outputs."
                        : $"{s_From.Node.Op} has no output {p_Link.Output}. Outputs: {string.Join(", ", s_Outputs)}.", p_Link.From, p_Link.Output);
            }

            if (MaterialExpressionSource.Operation(s_To.Node.Op) is { } s_Target)
            {
                var s_Unavailable = MaterialExpressionSource.Unavailable.FirstOrDefault(p_U => p_U.Op == s_To.Node.Op && p_U.Input == p_Link.Input);
                if (s_Unavailable != null)
                    throw Invalid($"Input {p_Link.Input} of {s_To.Node.Op} is not available. {s_Unavailable.Reason}", p_Link.To, p_Link.Input);

                var s_Inputs = s_Target.Inputs.Select(p_P => p_P.Key).ToArray();
                if (!s_Inputs.Contains(p_Link.Input))
                    throw Invalid(s_Inputs.Length == 0
                        ? $"{s_To.Node.Op} has no inputs."
                        : $"{s_To.Node.Op} has no input {p_Link.Input}. Inputs: {string.Join(", ", s_Inputs)}.", p_Link.To, p_Link.Input);
            }

            if (!m_Inputs.TryAdd((p_Link.To!, p_Link.Input), p_Link))
                throw Invalid($"Input {p_Link.Input} has more than one link.", p_Link.To, p_Link.Input);
        }

        /// <summary>The value linked to an input, or null when nothing is linked.</summary>
        Value? Input(ExpressionNode p_Node, string p_Input)
        {
            if (!m_Inputs.TryGetValue((p_Node.Id, p_Input), out var s_Link))
                return null;

            var s_From = m_Nodes[s_Link.From].Node;
            if (!Evaluate(s_From).TryGetValue(s_Link.Output, out var s_Value))
                throw Invalid($"Input {p_Input} is linked to output {s_Link.Output} of {s_From.Op} node {s_From.Id}, which gives only " +
                    $"{string.Join(", ", m_Values[s_From.Id].Keys)} here.", p_Node.Id, p_Input);

            return s_Value;
        }

        /// <summary>The input values of a node in pin order, each at the width of its pin, and the width N of its floatN pins. A float is broadcast to a wider pin.</summary>
        (Value[] Values, int N) Inputs(ExpressionNode p_Node, ExpressionOperation p_Operation)
        {
            var s_Values = p_Operation.Inputs.Select(p_Pin => Input(p_Node, p_Pin.Key) ?? Default(p_Node, p_Pin)).ToArray();

            var s_Shared = p_Operation.Inputs.Select((p_Pin, i) => (Pin: p_Pin.Key, Value: s_Values[i], p_Pin.Type)).Where(p_P => p_P.Type == "floatN").ToList();
            var s_N = s_Shared.Count == 0 ? 0 : s_Shared.Max(p_P => p_P.Value.Width);
            var s_Widest = s_Shared.FirstOrDefault(p_P => p_P.Value.Width == s_N);
            var s_Other = s_Shared.FirstOrDefault(p_P => p_P.Value.Width != s_N && p_P.Value.Width != 1);
            if (s_Other.Pin != null)
                throw Invalid($"Inputs {s_Other.Pin} ({TypeName(s_Other.Value.Width)}) and {s_Widest.Pin} ({TypeName(s_N)}) differ in width. " +
                    "Connect equal widths or a float.", p_Node.Id, s_Other.Pin);

            for (var i = 0; i < s_Values.Length; i++)
            {
                var s_Pin = p_Operation.Inputs[i];
                var s_Width = s_Pin.Type == "floatN" ? s_N : ExactWidth(s_Pin.Type) ?? s_Values[i].Width;
                if (s_Values[i].Width != s_Width && s_Values[i].Width != 1)
                    throw Invalid($"Input {s_Pin.Key} is a {TypeName(s_Values[i].Width)}. Connect a {TypeName(s_Width)} or a float.", p_Node.Id, s_Pin.Key);

                s_Values[i] = Broadcast(s_Values[i], s_Width);
            }

            return (s_Values, s_N);
        }

        Value Default(ExpressionNode p_Node, ExpressionPin p_Pin) => p_Pin.Default switch
        {
            null => throw Invalid($"Connect input {p_Pin.Key}.", p_Node.Id, p_Pin.Key),
            MaterialExpressionSource.FirstSet => Coordinate,
            _ => Constant(float.Parse(p_Pin.Default, System.Globalization.CultureInfo.InvariantCulture), 1)
        };

        /// <summary>The outputs of a node, adding its program nodes the first time.</summary>
        Dictionary<string, Value> Evaluate(ExpressionNode p_Node)
        {
            if (m_Values.TryGetValue(p_Node.Id, out var s_Done))
                return s_Done;
            if (!m_Visiting.Add(p_Node.Id))
                throw Invalid($"Node {p_Node.Id} depends on its own result.", p_Node.Id);

            var s_Operation = MaterialExpressionSource.Operation(p_Node.Op);
            if (s_Operation == null)
            {
                var s_Unavailable = MaterialExpressionSource.Unavailable.FirstOrDefault(p_U => p_U.Op == p_Node.Op && p_U.Input == null);
                throw Invalid(s_Unavailable != null
                    ? $"{p_Node.Op} node {p_Node.Id} is not available. {s_Unavailable.Reason}"
                    : $"Node {p_Node.Id} has the unknown operation {p_Node.Op}. Known: {string.Join(", ", MaterialExpressionSource.Operations.Select(p_O => p_O.Op))}.",
                    p_Node.Id);
            }

            if (s_Operation.Outputs.Count == 0)
                throw Invalid($"A {p_Node.Op} node has no output to link from.", p_Node.Id);

            var (s_Inputs, s_N) = Inputs(p_Node, s_Operation);
            var s_Outputs = Operation(p_Node, s_Inputs, s_N);

            m_Visiting.Remove(p_Node.Id);
            m_Values.Add(p_Node.Id, s_Outputs);
            return s_Outputs;
        }

        /// <summary>Adds a node of one opcode that writes p_Width lanes, and returns its value.</summary>
        Value Emit(string p_Opcode, int p_Width, params Operand[] p_Operands) => Emit(p_Opcode, p_Width, false, null, p_Operands);

        Value Emit(string p_Opcode, int p_Width, bool p_Saturate, int? p_Result, params Operand[] p_Operands)
        {
            var s_Id = $"m{m_Next++}";
            var s_Lanes = c_Lanes[..p_Width].Select(p_C => p_C.ToString()).ToList();
            var s_Arguments = p_Operands.Select((p_O, i) => new GraphArgument(((char)('a' + i)).ToString(), i + 1, p_O.Value.Lanes, p_O.Negate, p_O.Absolute)).ToList();
            m_Additions.Add(new ShaderNodeAddition(s_Id, p_Opcode, s_Lanes, s_Arguments, p_Saturate, Result: p_Result));
            return new Value(s_Lanes.Select(p_L => $"+{s_Id}:{p_L}").ToList());
        }

        Value Minus(Value p_A, Value p_B) => Emit("add", p_A.Width, new Operand(p_A), new Operand(p_B, true));

        Value Lerp(Value p_A, Value p_B, Value p_Alpha) => Emit("mad", p_A.Width, new Operand(p_Alpha), new Operand(Minus(p_B, p_A)), new Operand(p_A));

        Value Dot(Value p_A, Value p_B) => p_A.Width == 1
            ? Emit("mul", 1, new Operand(p_A), new Operand(p_B))
            : Emit($"dp{p_A.Width}", 1, new Operand(p_A), new Operand(p_B));

        Dictionary<string, Value> Operation(ExpressionNode p_Node, Value[] p_In, int p_N)
        {
            Value Unary(string p_Opcode, bool p_Negate = false, bool p_Absolute = false, bool p_Saturate = false) =>
                Emit(p_Opcode, p_N, p_Saturate, null, new Operand(p_In[0], p_Negate, p_Absolute));
            Value Binary(string p_Opcode) => Emit(p_Opcode, p_N, new Operand(p_In[0]), new Operand(p_In[1]));

            Value s_Value;
            switch (p_Node.Op)
            {
                case "Scalar":
                case "Vector":
                case "Color":
                    s_Value = new Value(p_Node.Value!.Select(Word).ToList());
                    break;
                case "TextureCoordinate":
                    s_Value = Coordinate;
                    break;
                case "Add": s_Value = Binary("add"); break;
                case "Subtract": s_Value = Minus(p_In[0], p_In[1]); break;
                case "Multiply": s_Value = Binary("mul"); break;
                case "Divide": s_Value = Binary("div"); break;
                case "MultiplyAdd": s_Value = Emit("mad", p_N, new Operand(p_In[0]), new Operand(p_In[1]), new Operand(p_In[2])); break;
                case "Min": s_Value = Binary("min"); break;
                case "Max": s_Value = Binary("max"); break;
                case "Power":
                    s_Value = Emit("exp", p_N, new Operand(Emit("mul", p_N, new Operand(Unary("log")), new Operand(p_In[1]))));
                    break;
                case "Abs": s_Value = Unary("mov", p_Absolute: true); break;
                case "Negate": s_Value = Unary("mov", p_Negate: true); break;
                case "OneMinus": s_Value = Emit("add", p_N, new Operand(p_In[0], true), new Operand(Constant(1, p_N))); break;
                case "Reciprocal": s_Value = Emit("div", p_N, new Operand(Constant(1, p_N)), new Operand(p_In[0])); break;
                case "Sqrt": s_Value = Unary("sqrt"); break;
                case "ReciprocalSqrt": s_Value = Unary("rsq"); break;
                case "Exp2": s_Value = Unary("exp"); break;
                case "Log2": s_Value = Unary("log"); break;
                case "Sign":
                {
                    // A true comparison is -1, so (a < 0) - (0 < a) is sign(a).
                    var s_Positive = Emit("lt", p_N, new Operand(Constant(0, p_N)), new Operand(p_In[0]));
                    var s_Negative = Emit("lt", p_N, new Operand(p_In[0]), new Operand(Constant(0, p_N)));
                    s_Value = Emit("itof", p_N, new Operand(Emit("iadd", p_N, new Operand(s_Negative), new Operand(s_Positive, true))));
                    break;
                }
                case "Saturate": s_Value = Unary("mov", p_Saturate: true); break;
                case "Clamp":
                    s_Value = Emit("min", p_N, new Operand(Emit("max", p_N, new Operand(p_In[0]), new Operand(p_In[1]))), new Operand(p_In[2]));
                    break;
                case "Lerp":
                    s_Value = Lerp(p_In[0], p_In[1], p_In[2]);
                    break;
                case "Step":
                    s_Value = Emit("and", p_N, new Operand(Emit("ge", p_N, new Operand(p_In[1]), new Operand(p_In[0]))), new Operand(Constant(1, p_N)));
                    break;
                case "SmoothStep":
                {
                    var s_T = Emit("div", p_N, true, null, new Operand(Minus(p_In[2], p_In[0])), new Operand(Minus(p_In[1], p_In[0])));
                    var s_Curve = Emit("mad", p_N, new Operand(s_T), new Operand(Constant(-2, p_N)), new Operand(Constant(3, p_N)));
                    s_Value = Emit("mul", p_N, new Operand(Emit("mul", p_N, new Operand(s_T), new Operand(s_T))), new Operand(s_Curve));
                    break;
                }
                case "Floor": s_Value = Unary("round_ni"); break;
                case "Ceil": s_Value = Unary("round_pi"); break;
                case "Round": s_Value = Unary("round_ne"); break;
                case "Truncate": s_Value = Unary("round_z"); break;
                case "Frac": s_Value = Unary("frc"); break;
                case "Sine": s_Value = Emit("sincos", p_N, false, 0, new Operand(p_In[0])); break;
                case "Cosine": s_Value = Emit("sincos", p_N, false, 1, new Operand(p_In[0])); break;
                case "Dot": s_Value = Dot(p_In[0], p_In[1]); break;
                case "Cross":
                {
                    var s_Back = Emit("mul", 3, new Operand(Pick(p_In[0], "zxy")), new Operand(Pick(p_In[1], "yzx")));
                    s_Value = Emit("mad", 3, new Operand(Pick(p_In[0], "yzx")), new Operand(Pick(p_In[1], "zxy")), new Operand(s_Back, true));
                    break;
                }
                case "Normalize":
                    s_Value = Emit("mul", p_N, new Operand(p_In[0]), new Operand(Broadcast(Emit("rsq", 1, new Operand(Dot(p_In[0], p_In[0]))), p_N)));
                    break;
                case "Length": s_Value = Emit("sqrt", 1, new Operand(Dot(p_In[0], p_In[0]))); break;
                case "Distance":
                {
                    var s_Difference = Minus(p_In[0], p_In[1]);
                    s_Value = Emit("sqrt", 1, new Operand(Dot(s_Difference, s_Difference)));
                    break;
                }
                case "Append":
                    if (p_In[0].Width + p_In[1].Width > 4)
                        throw Invalid($"Inputs a ({TypeName(p_In[0].Width)}) and b ({TypeName(p_In[1].Width)}) give {p_In[0].Width + p_In[1].Width} components. " +
                            "Append makes at most a float4.", p_Node.Id, "b");
                    s_Value = new Value(p_In[0].Lanes.Concat(p_In[1].Lanes).ToList());
                    break;
                case "Swizzle":
                {
                    var s_Components = string.Concat(p_Node.Components!.Select(p_C => "xyzwxyzw"["xyzwrgba".IndexOf(p_C)]));
                    var s_Missing = s_Components.FirstOrDefault(p_C => c_Lanes.IndexOf(p_C) >= p_In[0].Width);
                    if (s_Missing != default)
                        throw Invalid($"Input a is a {TypeName(p_In[0].Width)}, which has no component {s_Missing}.", p_Node.Id, "a");
                    s_Value = Pick(p_In[0], s_Components);
                    break;
                }
                case "Split":
                    return c_Lanes[..p_In[0].Width].ToDictionary(p_C => p_C.ToString(), p_C => Pick(p_In[0], p_C.ToString()));
                case "ScaleOffset":
                    s_Value = Emit("mad", 2, new Operand(p_In[0]), new Operand(p_In[1]), new Operand(p_In[2]));
                    break;
                case "Rotate":
                {
                    // center + float2x2(cos, -sin, sin, cos) * (uv - center)
                    var s_D = Minus(p_In[0], p_In[1]);
                    var s_Sin = Emit("sincos", 1, false, 0, new Operand(p_In[2]));
                    var s_Cos = Emit("sincos", 1, false, 1, new Operand(p_In[2]));
                    var s_X = Emit("mad", 1, new Operand(s_Cos), new Operand(Pick(s_D, "x")), new Operand(Emit("mul", 1, new Operand(s_Sin), new Operand(Pick(s_D, "y"))), true));
                    var s_Y = Emit("mad", 1, new Operand(s_Cos), new Operand(Pick(s_D, "y")), new Operand(Emit("mul", 1, new Operand(s_Sin), new Operand(Pick(s_D, "x")))));
                    s_Value = Emit("add", 2, new Operand(new Value([s_X.Lanes[0], s_Y.Lanes[0]])), new Operand(p_In[1]));
                    break;
                }
                case "Sample":
                {
                    var s_Sample = Sample(p_Node, p_In[0]);
                    return new()
                    {
                        ["rgba"] = s_Sample, ["rgb"] = Pick(s_Sample, "xyz"),
                        ["r"] = Pick(s_Sample, "x"), ["g"] = Pick(s_Sample, "y"), ["b"] = Pick(s_Sample, "z"), ["a"] = Pick(s_Sample, "w")
                    };
                }
                case "Custom":
                    s_Value = Code(p_Node, $"float4 rime_custom(float4 Color, float2 UV)\n{{\n#line 1 \"code\"\n{p_Node.Code}\n}}\n#line 1 \"rime\"\n" +
                        "float4 Main(float4 rime_color : TEXCOORD0, float2 rime_uv : TEXCOORD1) : SV_Target0 { return rime_custom(rime_color, rime_uv); }\n",
                        p_In);
                    break;
                case "MaterialColor":
                    if (m_MaterialColor)
                        throw Invalid("Only one MaterialColor node can be used: each defines the function MaterialColor.", p_Node.Id);
                    m_MaterialColor = true;
                    s_Value = Code(p_Node, $"#line 1 \"code\"\n{p_Node.Code}\n#line 1 \"rime\"\n" +
                        "float4 Main(float2 rime_uv : TEXCOORD0) : SV_Target0 { return MaterialColor(rime_uv); }\n", p_In);
                    break;
                default:
                    throw new InvalidOperationException($"The operation {p_Node.Op} is not lowered.");
            }

            return new() { ["value"] = s_Value };
        }

        /// <summary>A sample of a texture parameter, with the program's diffuse sampler.</summary>
        Value Sample(ExpressionNode p_Node, Value p_Coordinate)
        {
            string s_Texture;
            if (string.Equals(p_Node.Texture, p_Target.DiffuseParameter, StringComparison.OrdinalIgnoreCase))
                s_Texture = Pin(m_Diffuse, "texture").Register!;
            else if (p_Target.Textures.FirstOrDefault(p_T => string.Equals(p_T.Key, p_Node.Texture, StringComparison.OrdinalIgnoreCase)).Value is { } s_Bound)
                s_Texture = s_Bound;
            else
                throw new BuildException(BuildError.TextureUnavailable,
                    $"The template's color pass binds no texture parameter {p_Node.Texture}. Available: {string.Join(", ", p_Target.Textures.Keys.Prepend(p_Target.DiffuseParameter))}.",
                    Surface: p_Surface, Node: p_Node.Id);

            var s_Id = $"m{m_Next++}";
            m_Additions.Add(new ShaderNodeAddition(s_Id, "sample", ["x", "y", "z", "w"],
            [
                new GraphArgument("coordinate", 1, p_Coordinate.Lanes, false, false),
                new GraphArgument("texture", 2, [], false, false, s_Texture),
                new GraphArgument("sampler", 3, [], false, false, Pin(m_Diffuse, "sampler").Register)
            ], Channels: [0, 1, 2, 3]));
            return new Value(c_Lanes.Select(p_C => $"+{s_Id}:{p_C}").ToList());
        }

        /// <summary>
        /// The value of a node's code: compiled as a program whose TEXCOORD inputs are the node's inputs in pin order and
        /// whose SV_Target0 is its value, recovered, and added as nodes.
        /// </summary>
        Value Code(ExpressionNode p_Node, string p_Source, Value[] p_Inputs)
        {
            var s_Profile = p_Graph.Declarations.Profile;
            var s_Compilation = HlslCompiler.Compile(p_Source, s_Profile);
            if (!s_Compilation.Succeeded)
            {
                var s_Errors = s_Compilation.Diagnostics.Where(p_D => p_D.Severity == ShaderDiagnosticSeverity.Error).ToList();
                var s_Line = s_Errors.FirstOrDefault(p_D => p_D.File == "code")?.Line;
                throw new BuildException(BuildError.ShaderCompile,
                    $"The code of node {p_Node.Id} does not compile ({s_Profile}): " +
                    string.Join("; ", s_Errors.Select(p_D => (p_D.File == "code" ? $"line {p_D.Line}: " : "") + $"{p_D.Code} {p_D.Message}")),
                    Surface: p_Surface, Node: p_Node.Id, Line: s_Line, Profile: s_Profile);
            }

            var s_Program = DxbcInstructions.Read(s_Compilation.Bytecode!);
            var s_Interface = ShaderProgram.Read(s_Compilation.Bytecode!);
            var s_Graph = ShaderGraphRecovery.Recover(s_Program);
            var s_Unsupported = s_Graph.Nodes.FirstOrDefault(p_N => p_N.Kind is not ("input" or "literal" or "operation"));
            if (s_Unsupported != null || s_Graph.SideEffects.Count > 0)
                throw Invalid($"The code of node {p_Node.Id} compiles to {(s_Unsupported?.Kind ?? "a discard")}, which a {p_Node.Op} node cannot use: " +
                    "write it without branches, loops, discards, arrays or texture reads.", p_Node.Id);

            var s_Inputs = new Dictionary<string, string>();
            foreach (var s_Element in s_Interface.Inputs.Where(p_E => p_E.SemanticName.Equals("TEXCOORD", StringComparison.OrdinalIgnoreCase)))
            {
                var s_First = System.Numerics.BitOperations.TrailingZeroCount(s_Element.Mask);
                var s_Value = p_Inputs[s_Element.SemanticIndex];
                for (var c = s_First; c < 4 && (s_Element.Mask & (1 << c)) != 0; c++)
                    s_Inputs[$"v{s_Element.Register}:{c_Lanes[c]}"] = s_Value.Lanes[c - s_First];
            }

            var s_Prefix = $"c{m_Next++}_";
            var s_ById = s_Graph.Nodes.ToDictionary(p_N => p_N.Id);
            string Reference(string p_Reference)
            {
                var s_Node = s_ById[GraphShaderSource.NodeOf(p_Reference)];
                var s_Lane = GraphShaderSource.LaneOf(p_Reference);
                return s_Node.Kind switch
                {
                    "input" => s_Inputs[p_Reference],
                    "literal" => $"#{s_Node.Values![System.Math.Min(c_Lanes.IndexOf(s_Lane[0]), s_Node.Values.Count - 1)]:x8}",
                    _ => $"+{s_Prefix}{s_Node.Id}:{s_Lane}",
                };
            }

            foreach (var s_Node in s_Graph.Nodes.Where(p_N => p_N.Kind == "operation"))
                m_Additions.Add(new ShaderNodeAddition(s_Prefix + s_Node.Id, s_Node.Opcode!, s_Node.Lanes,
                    s_Node.Arguments.Select(p_A => p_A with { Sources = p_A.Sources.Select(Reference).ToList() }).ToList(), s_Node.Saturate,
                    Result: s_Node.Result));

            return new Value(c_Lanes.Select(p_C => Reference(s_Graph.Outputs.Single(p_O => p_O.Register == "o0" && p_O.Lane == p_C.ToString()).Source)).ToList());
        }
    }
}
