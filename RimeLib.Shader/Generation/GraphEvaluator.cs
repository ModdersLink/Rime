using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Inspection;

namespace RimeLib.Shader.Generation;

/// <summary>What one run of a program left: each output lane by its semantic and component, and whether it discarded.</summary>
public sealed record EvaluatedOutputs(IReadOnlyDictionary<string, uint> Lanes, bool Discarded);

/// <summary>
/// Values a run gives the program's leaves in place of made-up ones, each null to keep the made-up value. A value is the
/// lane's 32 bits.
/// </summary>
public interface IGraphLeaves
{
    uint? Input(int p_Seed, ShaderSignatureElement p_Element, int p_Component);

    uint? Constant(int p_Seed, long p_Buffer, long p_Element, int p_Lane);

    /// <summary>The four channels a load returns at the address.</summary>
    float[]? Load(int p_Seed, GraphNode p_Read, IReadOnlyList<int> p_Address);

    /// <summary>The four channels a sample returns at the coordinate.</summary>
    float[]? Sample(int p_Seed, GraphNode p_Read, IReadOnlyList<float> p_Coordinate);
}

/// <summary>
/// Runs a recovered pixel program on made-up values, to compare two programs that should compute the same. Inputs and
/// constants are pseudo-random numbers chosen by the seed and by what they are (an input's semantic and component, a
/// constant's buffer, element and lane), so two programs see the same values even where they place them in other
/// registers. A texture read returns a smooth function of its coordinates, so small rounding differences stay small. A
/// derivative is a fixed fraction of its operand, since one pixel has no neighbours.
/// </summary>
public static class GraphEvaluator
{
    const string c_Lanes = "xyzw";

    /// <summary>Runs the graph, or returns null with the reason it cannot.</summary>
    public static EvaluatedOutputs? Run(ShaderProgram p_Interface, ShaderGraph p_Graph, int p_Seed, out string? p_Problem) =>
        Run(p_Interface, p_Graph, p_Seed, null, out p_Problem);

    /// <summary>Runs the graph with the leaves' values where they give one, or returns null with the reason it cannot.</summary>
    public static EvaluatedOutputs? Run(ShaderProgram p_Interface, ShaderGraph p_Graph, int p_Seed, IGraphLeaves? p_Leaves, out string? p_Problem) =>
        new Evaluation(p_Interface, p_Graph, p_Leaves).Run(p_Seed, out p_Problem);

    /// <summary>Whether two runs agree: the same discard, and each lane the same bits or floats within a small relative error.</summary>
    public static string? Compare(EvaluatedOutputs p_Expected, EvaluatedOutputs p_Actual)
    {
        if (p_Expected.Discarded != p_Actual.Discarded)
            return $"discard {p_Expected.Discarded} became {p_Actual.Discarded}";
        if (p_Expected.Discarded)
            return null;

        foreach (var (s_Lane, s_Bits) in p_Expected.Lanes)
        {
            if (!p_Actual.Lanes.TryGetValue(s_Lane, out var s_Other))
                return $"{s_Lane} is not written";
            if (s_Bits == s_Other)
                continue;

            var s_A = BitConverter.UInt32BitsToSingle(s_Bits);
            var s_B = BitConverter.UInt32BitsToSingle(s_Other);
            if (float.IsNaN(s_A) && float.IsNaN(s_B))
                continue;
            if (MathF.Abs(s_A - s_B) <= 1e-4f * MathF.Max(1f, MathF.Max(MathF.Abs(s_A), MathF.Abs(s_B))))
                continue;
            return $"{s_Lane} is {s_A:R} (0x{s_Bits:x8}), regenerated {s_B:R} (0x{s_Other:x8})";
        }

        return p_Actual.Lanes.Keys.Except(p_Expected.Lanes.Keys).Select(p_L => $"{p_L} is written only by the regenerated program").FirstOrDefault();
    }

    static uint Hash(int p_Seed, string p_Key)
    {
        var s_Hash = 2166136261u ^ (uint)p_Seed * 16777619u;
        foreach (var s_Char in p_Key)
            s_Hash = (s_Hash ^ s_Char) * 16777619u;
        s_Hash ^= s_Hash >> 15;
        s_Hash *= 0x2c1b3c6du;
        s_Hash ^= s_Hash >> 12;
        return s_Hash;
    }

    /// <summary>A float in [-2, 2) for the key.</summary>
    public static uint Number(int p_Seed, string p_Key) => BitConverter.SingleToUInt32Bits((Hash(p_Seed, p_Key) & 0xffffff) / (float)0x400000 - 2f);

    static float F(uint p_Bits) => BitConverter.UInt32BitsToSingle(p_Bits);

    static uint U(float p_Value) => BitConverter.SingleToUInt32Bits(p_Value);

    static float Saturate(float p_Value) => float.IsNaN(p_Value) ? 0f : System.Math.Clamp(p_Value, 0f, 1f);

    /// <summary>DXBC min and max return the other operand when one is NaN.</summary>
    static float Min(float p_A, float p_B) => float.IsNaN(p_A) ? p_B : float.IsNaN(p_B) ? p_A : MathF.Min(p_A, p_B);

    static float Max(float p_A, float p_B) => float.IsNaN(p_A) ? p_B : float.IsNaN(p_B) ? p_A : MathF.Max(p_A, p_B);

    static int ToInt(float p_Value) => float.IsNaN(p_Value) ? 0 : p_Value >= 2147483647f ? int.MaxValue : p_Value <= -2147483648f ? int.MinValue : (int)p_Value;

    static uint ToUint(float p_Value) => float.IsNaN(p_Value) || p_Value <= 0f ? 0u : p_Value >= 4294967295f ? uint.MaxValue : (uint)p_Value;

    static uint Mask(bool p_Condition) => p_Condition ? 0xffffffffu : 0u;

    /// <summary>One graph with its leaves, for many runs one after the other.</summary>
    public sealed class Evaluation(ShaderProgram p_Interface, ShaderGraph p_Graph, IGraphLeaves? p_Leaves)
    {
        /// <summary>What a source names. Buffer and Element are those of a constant, with -1 as the buffer of the immediate one.</summary>
        sealed record Reference(GraphNode Node, string Lane, long Buffer = 0, long Element = 0);

        readonly Dictionary<string, GraphNode> m_ById = p_Graph.Nodes.ToDictionary(p_N => p_N.Id);
        readonly Dictionary<string, (int Element, int Component)> m_Inputs = GraphShaderSource.SignatureLanes(p_Interface.Inputs, "v");
        readonly Dictionary<string, uint> m_Values = new();
        readonly Dictionary<long, int> m_BufferSizes = p_Graph.Declarations.ConstantBuffers.ToDictionary(p_B => (long)p_B.Slot, p_B => p_B.Size);
        readonly IReadOnlyList<uint> m_Immediate = p_Graph.Declarations.ImmediateConstants;
        readonly ILookup<string?, GraphNode> m_Blocks = p_Graph.Nodes.ToLookup(p_N => p_N.Block);
        readonly ILookup<string?, GraphNode> m_Merges = p_Graph.Nodes.Where(p_N => p_N.Kind == "merge").ToLookup(p_N => p_N.Branch);
        readonly Dictionary<string, string[]> m_LaneNames = p_Graph.Nodes.ToDictionary(p_N => p_N.Id, p_N => p_N.Lanes.Select(p_Lane => $"{p_N.Id}:{p_Lane}").ToArray());
        readonly Dictionary<string, Reference> m_References = new();
        (string Name, string Source)[]? m_Outputs;
        int m_Seed;
        bool m_Discarded;

        /// <summary>Runs the graph, or returns null with the reason it cannot.</summary>
        public EvaluatedOutputs? Run(int p_Seed, out string? p_Problem)
        {
            m_Seed = p_Seed;
            m_Discarded = false;
            m_Values.Clear();
            try
            {
                var s_Outputs = Run();
                p_Problem = null;
                return s_Outputs;
            }
            catch (NotSupportedException s_Error)
            {
                p_Problem = s_Error.Message;
                return null;
            }
        }

        EvaluatedOutputs Run()
        {
            foreach (var s_Node in p_Graph.Nodes.Where(p_N => p_N.Kind is "region" or "indirect" or "undefined"))
                throw new NotSupportedException($"{s_Node.Id} is read-only.");

            Block(null);
            if (m_Discarded)
                return new EvaluatedOutputs(new Dictionary<string, uint>(), true);

            var s_Lanes = new Dictionary<string, uint>();
            foreach (var (s_Name, s_Source) in m_Outputs ??= FindOutputs())
                s_Lanes[s_Name] = Read(s_Source);

            return new EvaluatedOutputs(s_Lanes, m_Discarded);
        }

        (string Name, string Source)[] FindOutputs()
        {
            var s_Outputs = GraphShaderSource.SignatureLanes(p_Interface.Outputs, "o");
            return p_Graph.Outputs.Select(p_Output =>
            {
                if (!s_Outputs.TryGetValue($"{p_Output.Register}.{p_Output.Lane}", out var s_Place))
                    throw new NotSupportedException($"{p_Output.Register}.{p_Output.Lane} is not in the output signature.");
                var s_Element = p_Interface.Outputs[s_Place.Element];
                return ($"{s_Element.SemanticName.ToUpperInvariant()}{s_Element.SemanticIndex}.{c_Lanes[s_Place.Component]}", p_Output.Source);
            }).ToArray();
        }

        void Block(string? p_Block)
        {
            foreach (var s_Node in m_Blocks[p_Block])
            {
                if (m_Discarded)
                    return;

                switch (s_Node.Kind)
                {
                    case "operation":
                        for (var i = 0; i < s_Node.Lanes.Count; i++)
                            m_Values[m_LaneNames[s_Node.Id][i]] = Operation(s_Node, i);
                        break;
                    case "resource":
                        Resource(s_Node);
                        break;
                    case "indexed":
                        Indexed(s_Node);
                        break;
                    case "discard":
                        m_Discarded = (Read(s_Node.Arguments[0].Sources[0]) != 0) == (s_Node.Opcode == "discard_nz");
                        break;
                    case "branch":
                    {
                        var s_Then = (Read(s_Node.Arguments[0].Sources[0]) != 0) == (s_Node.Opcode == "if_nz");
                        Block($"{s_Node.Id}.{(s_Then ? "then" : "else")}");
                        var s_Merge = m_Merges[s_Node.Id].FirstOrDefault();
                        if (s_Merge != null && !m_Discarded)
                            for (var k = 0; k < s_Merge.Lanes.Count; k++)
                                m_Values[m_LaneNames[s_Merge.Id][k]] = Read(s_Merge.Arguments[s_Then ? 0 : 1].Sources[k]);
                        break;
                    }
                }
            }
        }

        uint Read(string p_Reference)
        {
            if (m_Values.TryGetValue(p_Reference, out var s_Value))
                return s_Value;

            if (!m_References.TryGetValue(p_Reference, out var s_Found))
                m_References.Add(p_Reference, s_Found = Find(p_Reference));

            var (s_Node, s_Lane, s_Buffer, s_Element) = s_Found;
            switch (s_Node.Kind)
            {
                case "literal":
                    return s_Node.Values![System.Math.Min(c_Lanes.IndexOf(s_Lane[0]), s_Node.Values.Count - 1)];
                case "input":
                {
                    if (!m_Inputs.TryGetValue($"{s_Node.Register}.{s_Lane}", out var s_Place))
                        throw new NotSupportedException($"{s_Node.Register}.{s_Lane} is not in the input signature.");
                    var s_Input = p_Interface.Inputs[s_Place.Element];
                    if (p_Leaves?.Input(m_Seed, s_Input, s_Place.Component) is { } s_Leaf)
                        return s_Leaf;
                    var s_Key = $"{s_Input.SemanticName.ToUpperInvariant()}{s_Input.SemanticIndex}.{s_Place.Component}";
                    return GraphShaderSource.IsIntegerSystemValue(s_Input.SystemValue) ? Mask((Hash(m_Seed, s_Key) & 1) != 0) : Number(m_Seed, s_Key);
                }
                case "constant":
                    return s_Buffer < 0 ? Immediate(s_Element, c_Lanes.IndexOf(s_Lane[0])) : Constant(s_Buffer, s_Element, s_Lane);
                default:
                    throw new NotSupportedException($"{p_Reference} has no value: {s_Node.Kind} {s_Node.Id} did not run.");
            }
        }

        Reference Find(string p_Reference)
        {
            var s_Node = m_ById[GraphShaderSource.NodeOf(p_Reference)];
            var s_Lane = GraphShaderSource.LaneOf(p_Reference);
            if (s_Node.Kind != "constant")
                return new Reference(s_Node, s_Lane);

            var s_Register = s_Node.Register!;
            var s_Open = s_Register.IndexOf('[');
            return new Reference(s_Node, s_Lane, s_Register.StartsWith("icb", StringComparison.Ordinal) ? -1 : long.Parse(s_Register.AsSpan(2, s_Open - 2)),
                long.Parse(s_Register.AsSpan(s_Open + 1, s_Register.Length - s_Open - 2)));
        }

        /// <summary>A constant buffer element's lane. Reads outside the declared size return zero, as Direct3D does.</summary>
        uint Constant(long p_Buffer, long p_Element, string p_Lane) =>
            p_Element < 0 || p_Element >= m_BufferSizes.GetValueOrDefault(p_Buffer) ? 0u
            : p_Leaves?.Constant(m_Seed, p_Buffer, p_Element, c_Lanes.IndexOf(p_Lane[0])) ?? Number(m_Seed, $"cb{p_Buffer}[{p_Element}].{p_Lane}");

        uint Immediate(long p_Element, int p_Lane) =>
            p_Element < 0 || 4 * p_Element + p_Lane >= m_Immediate.Count ? 0u : m_Immediate[(int)(4 * p_Element + p_Lane)];

        float Float(GraphArgument p_Argument, int p_Lane)
        {
            var s_Value = F(Read(p_Argument.Sources[p_Lane]));
            if (p_Argument.Absolute)
                s_Value = MathF.Abs(s_Value);
            return p_Argument.Negate ? -s_Value : s_Value;
        }

        int Int(GraphArgument p_Argument, int p_Lane)
        {
            var s_Value = (int)Read(p_Argument.Sources[p_Lane]);
            return p_Argument.Negate ? -s_Value : s_Value;
        }

        uint Uint(GraphArgument p_Argument, int p_Lane) => (uint)Int(p_Argument, p_Lane);

        uint Bits(GraphArgument p_Argument, int p_Lane) =>
            p_Argument.Negate || p_Argument.Absolute ? U(Float(p_Argument, p_Lane)) : Read(p_Argument.Sources[p_Lane]);

        uint Operation(GraphNode p_Node, int i)
        {
            var s_A = p_Node.Arguments;
            float Fa(int k) => Float(s_A[k], i);
            int Ia(int k) => Int(s_A[k], i);
            uint Ua(int k) => Uint(s_A[k], i);
            uint R(float p_Value) => U(p_Node.Saturate ? Saturate(p_Value) : p_Value);

            float Dot(int p_Count)
            {
                var s_Sum = 0f;
                for (var k = 0; k < p_Count; k++)
                    s_Sum = k == 0 ? Float(s_A[0], k) * Float(s_A[1], k) : MathF.FusedMultiplyAdd(Float(s_A[0], k), Float(s_A[1], k), s_Sum);
                return s_Sum;
            }

            return p_Node.Opcode switch
            {
                "add" => R(Fa(0) + Fa(1)),
                "mul" => R(Fa(0) * Fa(1)),
                "mad" => R(Fa(0) * Fa(1) + Fa(2)),
                "div" => R(Fa(0) / Fa(1)),
                "min" => R(Min(Fa(0), Fa(1))),
                "max" => R(Max(Fa(0), Fa(1))),
                "sqrt" => R(MathF.Sqrt(Fa(0))),
                "rsq" => R(1f / MathF.Sqrt(Fa(0))),
                "rcp" => R(1f / Fa(0)),
                "frc" => R(Fa(0) - MathF.Floor(Fa(0))),
                "round_ni" => R(MathF.Floor(Fa(0))),
                "round_pi" => R(MathF.Ceiling(Fa(0))),
                "round_ne" => R(MathF.Round(Fa(0), MidpointRounding.ToEven)),
                "round_z" => R(MathF.Truncate(Fa(0))),
                "exp" => R((float)RimeLib.Math.StableMath.Exp2(Fa(0))),
                "log" => R((float)RimeLib.Math.StableMath.Log2(Fa(0))),
                "dp2" => R(Dot(2)),
                "dp3" => R(Dot(3)),
                "dp4" => R(Dot(4)),
                "mov" => p_Node.Saturate ? R(Fa(0)) : Bits(s_A[0], i),
                "movc" => p_Node.Saturate
                    ? R(Read(s_A[0].Sources[i]) != 0 ? Fa(1) : Fa(2))
                    : Read(s_A[0].Sources[i]) != 0 ? Bits(s_A[1], i) : Bits(s_A[2], i),
                "swapc" => (Read(s_A[0].Sources[i]) != 0) == (p_Node.Result == 0) ? Bits(s_A[2], i) : Bits(s_A[1], i),
                "eq" => Mask(Fa(0) == Fa(1)),
                "ne" => Mask(Fa(0) != Fa(1)),
                "lt" => Mask(Fa(0) < Fa(1)),
                "ge" => Mask(Fa(0) >= Fa(1)),
                "ieq" => Mask(Ia(0) == Ia(1)),
                "ine" => Mask(Ia(0) != Ia(1)),
                "ilt" => Mask(Ia(0) < Ia(1)),
                "ige" => Mask(Ia(0) >= Ia(1)),
                "ult" => Mask(Ua(0) < Ua(1)),
                "uge" => Mask(Ua(0) >= Ua(1)),
                "and" => Ua(0) & Ua(1),
                "or" => Ua(0) | Ua(1),
                "xor" => Ua(0) ^ Ua(1),
                "not" => ~Ua(0),
                "iadd" => (uint)(Ia(0) + Ia(1)),
                "imad" => (uint)(Ia(0) * Ia(1) + Ia(2)),
                "imax" => (uint)System.Math.Max(Ia(0), Ia(1)),
                "imin" => (uint)System.Math.Min(Ia(0), Ia(1)),
                "ineg" => (uint)-Ia(0),
                "imul" => p_Node.Result == 1 ? (uint)(Ia(0) * Ia(1)) : (uint)((long)Ia(0) * Ia(1) >> 32),
                "umul" => p_Node.Result == 1 ? Ua(0) * Ua(1) : (uint)((ulong)Ua(0) * Ua(1) >> 32),
                "udiv" => Ua(1) == 0 ? 0xffffffffu : p_Node.Result == 0 ? Ua(0) / Ua(1) : Ua(0) % Ua(1),
                "umad" => Ua(0) * Ua(1) + Ua(2),
                "umax" => System.Math.Max(Ua(0), Ua(1)),
                "umin" => System.Math.Min(Ua(0), Ua(1)),
                "ishl" => Ua(0) << (int)(Ua(1) & 31),
                "ishr" => (uint)(Ia(0) >> (int)(Ua(1) & 31)),
                "ushr" => Ua(0) >> (int)(Ua(1) & 31),
                "ftoi" => (uint)ToInt(Fa(0)),
                "ftou" => ToUint(Fa(0)),
                "itof" => R(Ia(0)),
                "utof" => R(Ua(0)),
                "sincos" => R(p_Node.Result == 0 ? (float)RimeLib.Math.StableMath.Sin(Fa(0)) : (float)RimeLib.Math.StableMath.Cos(Fa(0))),
                "f32tof16" => BitConverter.HalfToUInt16Bits((Half)Fa(0)),
                "f16tof32" => R((float)BitConverter.UInt16BitsToHalf((ushort)Ua(0))),
                "countbits" => (uint)BitOperations.PopCount(Ua(0)),
                "firstbit_lo" => Ua(0) == 0 ? 0xffffffffu : (uint)BitOperations.TrailingZeroCount(Ua(0)),
                "firstbit_hi" => Ua(0) == 0 ? 0xffffffffu : (uint)BitOperations.LeadingZeroCount(Ua(0)),
                "firstbit_shi" => Ia(0) is 0 or -1 ? 0xffffffffu : (uint)BitOperations.LeadingZeroCount(Ia(0) < 0 ? ~Ua(0) : Ua(0)),
                "bfrev" => ReverseBits(Ua(0)),
                "ubfe" => Extract(Ua(0), Ua(1), Ua(2), false),
                "ibfe" => Extract(Ua(0), Ua(1), Ua(2), true),
                "bfi" => Insert(Ua(0), Ua(1), Ua(2), Ua(3)),
                "deriv_rtx" or "deriv_rtx_coarse" or "deriv_rtx_fine" => R(0.25f * Fa(0)),
                "deriv_rty" or "deriv_rty_coarse" or "deriv_rty_fine" => R(-0.125f * Fa(0)),
                _ => throw new NotSupportedException($"{p_Node.Id} ({p_Node.Opcode}) is not evaluated."),
            };
        }

        static uint ReverseBits(uint p_Value)
        {
            var s_Result = 0u;
            for (var b = 0; b < 32; b++)
                s_Result |= (p_Value >> b & 1) << (31 - b);
            return s_Result;
        }

        static uint Extract(uint p_Width, uint p_Offset, uint p_Value, bool p_Signed)
        {
            var s_Width = (int)(p_Width & 31);
            var s_Offset = (int)(p_Offset & 31);
            if (s_Width == 0)
                return 0;
            if (s_Width + s_Offset < 32)
            {
                var s_Shifted = p_Value << (32 - s_Width - s_Offset);
                return p_Signed ? (uint)((int)s_Shifted >> (32 - s_Width)) : s_Shifted >> (32 - s_Width);
            }

            return p_Signed ? (uint)((int)p_Value >> s_Offset) : p_Value >> s_Offset;
        }

        static uint Insert(uint p_Width, uint p_Offset, uint p_Insert, uint p_Base)
        {
            var s_Width = (int)(p_Width & 31);
            var s_Offset = (int)(p_Offset & 31);
            var s_Mask = ((1u << s_Width) - 1u) << s_Offset;
            return (p_Insert << s_Offset & s_Mask) | (p_Base & ~s_Mask);
        }

        GraphArgument? Pin(GraphNode p_Node, string p_Pin) => p_Node.Arguments.FirstOrDefault(p_A => p_A.Pin == p_Pin);

        /// <summary>
        /// A texel: per channel a smooth function of the float coordinates (or a hash of the integer address of a load) and
        /// of the texture, the read's other operands and its offset. A comparison returns one value in every channel.
        /// </summary>
        void Resource(GraphNode p_Node)
        {
            var s_Texture = Pin(p_Node, "texture")?.Register ?? throw new NotSupportedException($"{p_Node.Id} reads no texture.");
            // A gradient reads the lanes of the texture's dimensions, a level, bias or reference only its first lane.
            var s_Gradient = p_Node.Dimension switch { "texture1d" or "texture1darray" => 1, "texture3d" or "texturecube" or "texturecubearray" => 3, _ => 2 };
            var s_Extra = p_Node.Arguments.Where(p_A => !ShaderGraphAnchors.IsBinding(p_A) && p_A.Pin is not ("coordinate" or "address"))
                .SelectMany(p_A => Enumerable.Range(0, System.Math.Min(p_A.Sources.Count, p_A.Pin is "ddx" or "ddy" ? s_Gradient : 1)).Select(k => Float(p_A, k)))
                .Sum();
            var s_Offset = p_Node.Offsets?.Select((p_O, k) => p_O * (k + 1)).Sum() ?? 0;
            var s_Phase = (Hash(m_Seed, s_Texture + p_Node.Opcode) & 0xff) / 64f + s_Offset * 0.37f + 0.29f * s_Extra;

            float[] s_Texel;
            if (p_Node.Opcode is "sample" or "sample_l" or "sample_b" or "sample_d" or "sample_c" or "sample_c_lz")
            {
                var s_Coordinate = Pin(p_Node, "coordinate")!;
                var s_Sum = s_Phase + Enumerable.Range(0, s_Coordinate.Sources.Count).Sum(k => (1.3f + 0.7f * k) * Float(s_Coordinate, k));
                s_Texel = p_Leaves?.Sample(m_Seed, p_Node, Enumerable.Range(0, s_Coordinate.Sources.Count).Select(k => Float(s_Coordinate, k)).ToList())
                    ?? Enumerable.Range(0, 4).Select(c => 0.5f + 0.25f * (float)RimeLib.Math.StableMath.Sin(s_Sum + 1.9f * c)).ToArray();
                if (p_Node.Opcode is "sample_c" or "sample_c_lz")
                    s_Texel = Enumerable.Repeat(s_Texel[0], 4).ToArray();
            }
            else if (p_Node.Opcode == "ld")
            {
                var s_Address = Pin(p_Node, "address")!;
                var s_At = Enumerable.Range(0, s_Address.Sources.Count).Select(k => Int(s_Address, k)).ToList();
                var s_Key = string.Join(",", s_At) + s_Texture + s_Offset;
                s_Texel = p_Leaves?.Load(m_Seed, p_Node, s_At) ?? Enumerable.Range(0, 4).Select(c => F(Number(m_Seed, s_Key + c))).ToArray();
            }
            else
                throw new NotSupportedException($"{p_Node.Id} ({p_Node.Opcode}) is not evaluated.");

            for (var i = 0; i < p_Node.Lanes.Count; i++)
            {
                var s_Channel = p_Node.Channels?[i] ?? c_Lanes.IndexOf(p_Node.Lanes[i][0]);
                var s_Value = s_Texel[s_Channel];
                m_Values[m_LaneNames[p_Node.Id][i]] = U(p_Node.Saturate ? Saturate(s_Value) : s_Value);
            }
        }

        void Indexed(GraphNode p_Node)
        {
            var s_Indexing = p_Node.Indexing!;
            var s_Element = (int)Read(p_Node.Arguments[0].Sources[0]) + s_Indexing.Base;
            foreach (var s_Lane in p_Node.Lanes)
                m_Values[$"{p_Node.Id}:{s_Lane}"] = s_Indexing.File == "icb"
                    ? Immediate(s_Element, c_Lanes.IndexOf(s_Lane[0]))
                    : Constant(s_Indexing.Buffer, s_Element, s_Lane);
        }
    }
}
