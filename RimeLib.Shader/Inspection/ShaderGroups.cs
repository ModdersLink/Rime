using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace RimeLib.Shader.Inspection;

/// <summary>
/// Finds groups of a recovered graph: fixed patterns of exact operations, such as Dot, Reciprocal Sqrt and Multiply on
/// the same vector as Normalize. A pattern matches only when every operand, modifier and literal agrees, so partial
/// matches stay ungrouped.
/// <para>
/// Groups nest. A larger pattern, such as Encode Normal, holds whole smaller groups, such as Normalize, and never part
/// of one. The groups are listed outermost first, so that a reader that takes each group whose members no earlier
/// group holds gets the outermost ones.
/// </para>
/// </summary>
static class ShaderGroups
{
    sealed record Match(string Op, List<GraphNode> Members, List<GraphArgument> Inputs);

    public static List<GraphGroup> Find(IReadOnlyList<GraphNode> p_Nodes, IReadOnlyList<GraphOutput> p_Outputs)
    {
        var s_Recognizer = new Recognizer(p_Nodes, p_Outputs);
        var s_Nodes = p_Nodes.Reverse().ToList();

        // Consumers first, so a Lerp claims its subtraction before One Minus can.
        foreach (var s_Node in s_Nodes)
        {
            if (!IsExact(s_Node) || s_Recognizer.Owner.ContainsKey(s_Node.Id))
                continue;

            var s_Match = s_Recognizer.EncodeRgbm(s_Node)
                ?? s_Recognizer.Transform(s_Node)
                ?? s_Recognizer.WeightedRows(s_Node)
                ?? s_Recognizer.Cross(s_Node)
                ?? s_Recognizer.Power(s_Node)
                ?? s_Recognizer.AtlasCoordinates(s_Node)
                ?? s_Recognizer.SnapToGrid(s_Node)
                ?? s_Recognizer.Quantize(s_Node)
                ?? s_Recognizer.Normalize(s_Node)
                ?? s_Recognizer.Length(s_Node)
                ?? s_Recognizer.Lerp(s_Node)
                ?? s_Recognizer.UnpackNormalXy(s_Node)
                ?? s_Recognizer.UnsignedToSigned(s_Node)
                ?? s_Recognizer.SignedToUnsigned(s_Node)
                ?? s_Recognizer.Clamp(s_Node)
                ?? s_Recognizer.Frac(s_Node)
                ?? s_Recognizer.Square(s_Node)
                ?? s_Recognizer.OneMinus(s_Node);
            if (s_Match != null)
                s_Recognizer.Accept(s_Match.Op, s_Match.Members, s_Match.Inputs, s_Node);
        }

        // Patterns that hold whole groups of the pass above.
        foreach (var s_Node in s_Nodes)
            s_Recognizer.UnpackNormal(s_Node);
        foreach (var s_Node in s_Nodes)
            s_Recognizer.Overlay(s_Node);
        foreach (var s_Node in s_Nodes)
            s_Recognizer.Clip(s_Node);
        foreach (var s_Node in s_Nodes)
            s_Recognizer.NormalizedTransform(s_Node);
        foreach (var s_Node in s_Nodes)
            s_Recognizer.Direction(s_Node);
        foreach (var s_Node in s_Nodes)
            s_Recognizer.Fresnel(s_Node);
        foreach (var s_Node in s_Nodes)
            s_Recognizer.EncodeNormal(s_Node);

        var s_Groups = s_Recognizer.Recognized;
        s_Groups.Reverse();
        return s_Groups.Select((p_Group, i) => p_Group with { Id = $"group{i}" }).ToList();
    }

    /// <summary>A float operation without saturate, so its result is the plain operation.</summary>
    static bool IsExact(GraphNode p_Node) => p_Node.Kind == "operation" && p_Node.Type == "float" && !p_Node.Saturate;

    static bool IsPlain(GraphArgument p_Argument) => !p_Argument.Negate && !p_Argument.Absolute;

    static bool SameArgument(GraphArgument p_A, GraphArgument p_B) =>
        p_A.Sources.SequenceEqual(p_B.Sources) && p_A.Negate == p_B.Negate && p_A.Absolute == p_B.Absolute;

    static GraphArgument Input(string p_Pin, GraphArgument p_From, IReadOnlyList<string>? p_Sources = null) =>
        new(p_Pin, p_From.Operand, p_Sources ?? p_From.Sources, p_From.Negate, p_From.Absolute);

    static GraphArgument? Argument(GraphNode p_Node, string p_Pin) => p_Node.Arguments.FirstOrDefault(p_A => p_A.Pin == p_Pin);

    /// <summary>Both orders of the two operands of a commutative operation.</summary>
    static (GraphArgument, GraphArgument)[] Orders(GraphNode p_Node) =>
        [(p_Node.Arguments[0], p_Node.Arguments[1]), (p_Node.Arguments[1], p_Node.Arguments[0])];

    static string NodeOf(string p_Source) => p_Source[..p_Source.IndexOf(':')];

    static string LaneOf(string p_Source) => p_Source[(p_Source.IndexOf(':') + 1)..];

    sealed class Recognizer(IReadOnlyList<GraphNode> p_Nodes, IReadOnlyList<GraphOutput> p_Outputs)
    {
        readonly Dictionary<string, GraphNode> m_ById = p_Nodes.ToDictionary(p_N => p_N.Id);

        /// <summary>The outermost group that holds each node.</summary>
        public readonly Dictionary<string, GraphGroup> Owner = new();

        public readonly List<GraphGroup> Recognized = [];

        /// <summary>The exact operation that produces every source, if there is one.</summary>
        GraphNode? ExactProducer(IReadOnlyList<string>? p_Sources)
        {
            if (p_Sources is not { Count: > 0 })
                return null;

            var s_Id = NodeOf(p_Sources[0]);
            if (p_Sources.Any(p_S => NodeOf(p_S) != s_Id))
                return null;

            return m_ById.TryGetValue(s_Id, out var s_Node) && IsExact(s_Node) ? s_Node : null;
        }

        GraphNode? Producer(IReadOnlyList<string>? p_Sources, string p_Op)
        {
            var s_Node = ExactProducer(p_Sources);
            return s_Node?.Op == p_Op ? s_Node : null;
        }

        bool IsLiteral(GraphArgument p_Argument) =>
            p_Argument.Sources.Count > 0 && p_Argument.Sources.All(p_S => m_ById.TryGetValue(NodeOf(p_S), out var s_Node) && s_Node.Kind == "literal");

        float? Literal(string p_Source)
        {
            if (!m_ById.TryGetValue(NodeOf(p_Source), out var s_Literal) || s_Literal.Kind != "literal")
                return null;

            var s_Index = s_Literal.Lanes.ToList().IndexOf(LaneOf(p_Source));
            return s_Index < 0 ? null : BitConverter.UInt32BitsToSingle(s_Literal.Values![s_Index]);
        }

        /// <summary>A plain literal operand with value in every lane.</summary>
        bool IsValue(GraphArgument? p_Argument, float p_Value) =>
            p_Argument != null && IsPlain(p_Argument) && IsLiteral(p_Argument) && p_Argument.Sources.All(p_S => Literal(p_S) == p_Value);

        bool IsOne(GraphArgument p_Argument) => IsValue(p_Argument, 1);

        /// <summary>Equal sources, or literals with equal values.</summary>
        bool Same(string p_A, string p_B) => p_A == p_B || Literal(p_A) is { } s_Value && s_Value == Literal(p_B);

        /// <summary>
        /// The operand of an operation for each lane the consumer reads, such as the x operand behind a read of "n4:x".
        /// Null when the operation does not write one of the lanes.
        /// </summary>
        static string[]? Through(IReadOnlyList<string> p_Reads, GraphNode p_Node, GraphArgument p_From)
        {
            var s_Lanes = p_Node.Lanes.ToList();
            var s_Sources = new string[p_Reads.Count];
            for (var i = 0; i < p_Reads.Count; i++)
            {
                var s_Index = s_Lanes.IndexOf(LaneOf(p_Reads[i]));
                if (s_Index < 0 || s_Index >= p_From.Sources.Count)
                    return null;
                s_Sources[i] = p_From.Sources[s_Index];
            }

            return s_Sources;
        }

        /// <summary>
        /// Adds a group of the nodes. A group that already holds one of them must lie wholly inside and becomes a child.
        /// A node in a group with members outside the nodes, or nodes equal to an existing group, add nothing.
        /// </summary>
        public GraphGroup? Accept(string p_Op, IEnumerable<GraphNode> p_Members, List<GraphArgument> p_Inputs, GraphNode p_Output)
        {
            var s_Members = p_Members.Select(p_N => p_N.Id).ToHashSet();
            var s_Children = new HashSet<GraphGroup>();
            foreach (var s_Id in s_Members)
            {
                if (!Owner.TryGetValue(s_Id, out var s_Group))
                    continue;
                if (!s_Group.Members.All(s_Members.Contains))
                    return null;
                s_Children.Add(s_Group);
            }

            if (s_Children.Any(p_C => p_C.Members.Count == s_Members.Count))
                return null;

            var s_Ordered = OrderedMembers(s_Members);
            var s_Result = new GraphGroup("", p_Op, p_Op, s_Ordered, p_Inputs, p_Output.Id, Shared(s_Members, p_Output.Id));
            foreach (var s_Id in s_Ordered)
                Owner[s_Id] = s_Result;
            Recognized.Add(s_Result);
            return s_Result;
        }

        List<string> OrderedMembers(HashSet<string> p_Members) => p_Nodes.Where(p_N => p_Members.Contains(p_N.Id)).Select(p_N => p_N.Id).ToList();

        /// <summary>Members other than the output whose lanes a node outside the group or a program output reads.</summary>
        List<string> Shared(HashSet<string> p_Members, string p_Output)
        {
            var s_Used = new HashSet<string>();
            foreach (var s_Node in p_Nodes.Where(p_N => !p_Members.Contains(p_N.Id)))
            foreach (var s_Argument in s_Node.Arguments)
            foreach (var s_Source in s_Argument.Sources)
                s_Used.Add(NodeOf(s_Source));
            foreach (var s_Output in p_Outputs)
                s_Used.Add(NodeOf(s_Output.Source));

            return OrderedMembers(p_Members).Where(p_Id => p_Id != p_Output && s_Used.Contains(p_Id)).ToList();
        }

        /// <summary>The outermost group that ends in the node, so that a pattern can hold it whole.</summary>
        GraphGroup? GroupOf(GraphNode p_Node) => Owner.TryGetValue(p_Node.Id, out var s_Group) && s_Group.Output == p_Node.Id ? s_Group : null;

        List<GraphNode> MembersOf(GraphGroup p_Group) => p_Group.Members.Select(p_Id => m_ById[p_Id]).ToList();

        /// <summary>v * rsqrt(dot(v, v)), and v * rsqrt(dot(v, v)) + c as one Multiply Add.</summary>
        public Match? Normalize(GraphNode p_Node)
        {
            if (p_Node.Op is not ("Multiply" or "MultiplyAdd"))
                return null;

            foreach (var (s_Vector, s_Scale) in Orders(p_Node))
            {
                var s_Rsq = Producer(s_Scale.Sources, "ReciprocalSqrt");
                if (s_Rsq == null || !IsPlain(s_Scale) || !IsPlain(s_Rsq.Arguments[0]))
                    continue;

                var s_Dot = Producer(s_Rsq.Arguments[0].Sources, "Dot");
                if (s_Dot == null)
                    continue;

                var (s_A, s_B) = (s_Dot.Arguments[0], s_Dot.Arguments[1]);
                if (!IsPlain(s_Vector) || !SameArgument(s_A, s_B) || !SameArgument(s_A, s_Vector))
                    continue;

                if (p_Node.Op == "Multiply")
                    return new Match("Normalize", [s_Dot, s_Rsq, p_Node], [Input("a", s_Vector)]);

                return new Match("NormalizeAndAdd", [s_Dot, s_Rsq, p_Node], [Input("vector", s_Vector), Input("add", Argument(p_Node, "c")!)]);
            }

            return null;
        }

        /// <summary>
        /// t * (b - a) + a. The subtraction is an Add of the negated a or of the negated literal a, or a Multiply Add
        /// x * y - a, with b as the product.
        /// </summary>
        public Match? Lerp(GraphNode p_Node)
        {
            if (p_Node.Op != "MultiplyAdd")
                return null;

            var s_C = Argument(p_Node, "c")!;
            if (!IsPlain(s_C))
                return null;

            bool Subtracts(IReadOnlyList<string> p_Reads, GraphNode p_Difference, GraphArgument p_A)
            {
                if (Through(p_Reads, p_Difference, p_A) is not { } s_Sources)
                    return false;
                if (p_A.Negate && !p_A.Absolute)
                    return s_Sources.SequenceEqual(s_C.Sources);

                return IsPlain(p_A) && IsLiteral(p_A) && IsLiteral(s_C) && s_Sources.Length == s_C.Sources.Count
                    && s_Sources.Select((p_S, i) => Literal(p_S) is { } s_Value && s_Value == -Literal(s_C.Sources[i])).All(p_Equal => p_Equal);
            }

            foreach (var (s_T, s_Reads) in new[] { (Argument(p_Node, "a")!, Argument(p_Node, "b")!), (Argument(p_Node, "b")!, Argument(p_Node, "a")!) })
            {
                if (!IsPlain(s_Reads) || !IsPlain(s_T))
                    continue;

                if (Producer(s_Reads.Sources, "Add") is { } s_Difference)
                {
                    foreach (var (s_B, s_A) in Orders(s_Difference))
                    {
                        if (!IsPlain(s_B) || !Subtracts(s_Reads.Sources, s_Difference, s_A))
                            continue;

                        return new Match("Lerp", [s_Difference, p_Node],
                            [Input("a", s_C), Input("b", s_B, Through(s_Reads.Sources, s_Difference, s_B)), Input("alpha", s_T)]);
                    }
                }

                var s_Product = Producer(s_Reads.Sources, "MultiplyAdd");
                if (s_Product == null || !IsPlain(s_Product.Arguments[0]) || !IsPlain(s_Product.Arguments[1]))
                    continue;
                if (!Subtracts(s_Reads.Sources, s_Product, Argument(s_Product, "c")!))
                    continue;

                var (s_End, s_Scale) = IsLiteral(s_Product.Arguments[0])
                    ? (s_Product.Arguments[1], s_Product.Arguments[0])
                    : (s_Product.Arguments[0], s_Product.Arguments[1]);
                return new Match("Lerp", [s_Product, p_Node],
                [
                    Input("a", s_C),
                    Input("b", s_End, Through(s_Reads.Sources, s_Product, s_End)),
                    Input("b scale", s_Scale, Through(s_Reads.Sources, s_Product, s_Scale)),
                    Input("alpha", s_T),
                ]);
            }

            return null;
        }

        /// <summary>exp2(log2(x) * y)</summary>
        public Match? Power(GraphNode p_Node)
        {
            if (p_Node.Op != "Exp2" || !IsPlain(p_Node.Arguments[0]))
                return null;

            var s_Reads = p_Node.Arguments[0].Sources;
            var s_Multiply = Producer(s_Reads, "Multiply");
            if (s_Multiply == null)
                return null;

            foreach (var (s_LogReads, s_Y) in Orders(s_Multiply))
            {
                if (!IsPlain(s_LogReads) || !IsPlain(s_Y))
                    continue;

                var s_FromLog = Through(s_Reads, s_Multiply, s_LogReads);
                var s_Log = Producer(s_FromLog, "Log2");
                if (s_Log == null || !IsPlain(s_Log.Arguments[0]))
                    continue;

                var s_X = s_Log.Arguments[0];
                return new Match("Power", [s_Log, s_Multiply, p_Node],
                    [Input("x", s_X, Through(s_FromLog!, s_Log, s_X)), Input("y", s_Y, Through(s_Reads, s_Multiply, s_Y))]);
            }

            return null;
        }

        static readonly Regex s_ConstantRow = new(@"^(.*)\[(\d+)\]$");
        static readonly Regex s_InputRow = new(@"^(v)(\d+)$");

        /// <summary>The register buffer and row a Dot's second operand reads whole, such as cb0 and 2 for cb0[2].</summary>
        (string Buffer, int Index)? Row(GraphNode p_Dot)
        {
            var s_B = p_Dot.Arguments[1];
            if (!m_ById.TryGetValue(NodeOf(s_B.Sources[0]), out var s_Register) || s_Register.Kind is not ("constant" or "input") || !IsPlain(s_B))
                return null;
            if (!s_B.Sources.SequenceEqual(s_Register.Lanes.Take(s_B.Sources.Count).Select(p_Lane => s_Register.Id + ":" + p_Lane)))
                return null;

            var s_Match = s_ConstantRow.Match(s_Register.Id);
            if (!s_Match.Success)
                s_Match = s_InputRow.Match(s_Register.Id);
            return s_Match.Success ? (s_Match.Groups[1].Value, int.Parse(s_Match.Groups[2].Value)) : null;
        }

        /// <summary>Dot products of one vector with consecutive rows, such as cb0[0] to cb0[2] or the inputs v1 to v3.</summary>
        public Match? Transform(GraphNode p_Node)
        {
            if (p_Node.Op != "Dot" || Row(p_Node) is not { } s_Row)
                return null;

            bool IsRow(GraphNode p_Dot) => IsExact(p_Dot) && p_Dot.Opcode == p_Node.Opcode && !Owner.ContainsKey(p_Dot.Id) && IsPlain(p_Dot.Arguments[0])
                && SameArgument(p_Dot.Arguments[0], p_Node.Arguments[0]) && Row(p_Dot)?.Buffer == s_Row.Buffer;

            if (!IsRow(p_Node))
                return null;

            var s_Rows = p_Nodes.Where(IsRow).OrderBy(p_D => Row(p_D)!.Value.Index).ToList();
            if (s_Rows.Count < 3 || s_Rows.Where((p_D, i) => i > 0 && Row(p_D)!.Value.Index != Row(s_Rows[i - 1])!.Value.Index + 1).Any())
                return null;

            var s_Members = s_Rows.OrderBy(p_D => p_D.Instruction ?? 0).ToList();
            if (s_Members[^1] != p_Node)
                return null;

            return new Match("MatrixTransform", s_Members,
                [Input("vector", p_Node.Arguments[0]), ..s_Rows.Select(p_D => Input("row " + Row(p_D)!.Value.Index, p_D.Arguments[1]))]);
        }

        /// <summary>
        /// s.x * r0 + s.y * r1 + s.z * r2 as a Multiply and Multiply Adds, with each s lane the same in every lane of
        /// its term and all from one vector s.
        /// </summary>
        public Match? WeightedRows(GraphNode p_Node)
        {
            if (p_Node.Lanes.Count < 2)
                return null;

            var s_Terms = new List<(GraphArgument Scale, GraphArgument Row)>();
            var s_Members = new List<GraphNode>();
            GraphNode? s_Current = p_Node;
            IReadOnlyList<string> s_Reads = p_Node.Lanes.Select(p_Lane => p_Node.Id + ":" + p_Lane).ToList();
            while (s_Current != null)
            {
                s_Members.Insert(0, s_Current);
                var s_Step = s_Current;

                bool Term(GraphArgument p_A, GraphArgument p_B)
                {
                    var s_Scale = Through(s_Reads, s_Step, p_A);
                    var s_Row = Through(s_Reads, s_Step, p_B);
                    if (!IsPlain(p_A) || !IsPlain(p_B) || s_Scale == null || s_Row == null || s_Scale.Any(p_S => p_S != s_Scale[0]))
                        return false;

                    s_Terms.Insert(0, (Input("", p_A, [s_Scale[0]]), Input("", p_B, s_Row)));
                    return true;
                }

                if (s_Step.Op == "Multiply")
                {
                    if (!Orders(s_Step).Any(p_O => Term(p_O.Item1, p_O.Item2)))
                        return null;
                    s_Current = null;
                }
                else if (s_Step.Op == "MultiplyAdd")
                {
                    var s_C = Argument(s_Step, "c")!;
                    var (s_A, s_B) = (s_Step.Arguments[0], s_Step.Arguments[1]);
                    if (!IsPlain(s_C) || !(Term(s_A, s_B) || Term(s_B, s_A)))
                        return null;

                    var s_Next = Producer(s_C.Sources, "MultiplyAdd") ?? Producer(s_C.Sources, "Multiply");
                    if (s_Next == null || Through(s_Reads, s_Step, s_C) is not { } s_NextReads)
                        return null;

                    s_Reads = s_NextReads;
                    s_Current = s_Next;
                }
                else
                {
                    return null;
                }
            }

            if (s_Terms.Count < 3)
                return null;

            var s_Scales = s_Terms.Select(p_T => p_T.Scale.Sources[0]).ToList();
            var s_Vector = NodeOf(s_Scales[0]);
            if (s_Scales.Any(p_S => NodeOf(p_S) != s_Vector) || s_Scales.Distinct().Count() != s_Scales.Count)
                return null;

            return new Match("MatrixTransform", s_Members,
                [s_Terms[0].Scale with { Pin = "vector", Sources = s_Scales }, ..s_Terms.Select((p_T, i) => p_T.Row with { Pin = "row " + i })]);
        }

        /// <summary>a.yzx * b.zxy - a.zxy * b.yzx as a Multiply and a Multiply Add with the product negated.</summary>
        public Match? Cross(GraphNode p_Node)
        {
            if (p_Node.Op != "MultiplyAdd" || p_Node.Lanes.Count != 3)
                return null;

            var s_C = Argument(p_Node, "c")!;
            var s_Multiply = Producer(s_C.Sources, "Multiply");
            if (s_Multiply == null || !s_C.Negate || s_C.Absolute || !IsPlain(s_Multiply.Arguments[0]) || !IsPlain(s_Multiply.Arguments[1]))
                return null;

            var s_P = Through(s_C.Sources, s_Multiply, s_Multiply.Arguments[0]);
            var s_Q = Through(s_C.Sources, s_Multiply, s_Multiply.Arguments[1]);
            if (s_P == null || s_Q == null)
                return null;

            foreach (var (s_First, s_Second) in Orders(p_Node))
            {
                if (!IsPlain(s_First) || !IsPlain(s_Second))
                    continue;

                var s_A = new string[3];
                var s_B = new string[3];
                for (var i = 0; i < 3; i++)
                {
                    s_A[(i + 1) % 3] = s_First.Sources[i];
                    s_B[(i + 2) % 3] = s_Second.Sources[i];
                }

                bool Matches(string[] p_X, string[] p_Y) => Enumerable.Range(0, 3).All(i => Same(p_X[i], s_A[(i + 2) % 3]) && Same(p_Y[i], s_B[(i + 1) % 3]));

                if (!Matches(s_P, s_Q) && !Matches(s_Q, s_P))
                    continue;

                return new Match("Cross", [s_Multiply, p_Node], [Input("a", s_First, s_A), Input("b", s_Second, s_B)]);
            }

            return null;
        }

        /// <summary>v * 2 - 1, which maps [0, 1] to [-1, 1].</summary>
        public Match? UnsignedToSigned(GraphNode p_Node)
        {
            if (p_Node.Op != "MultiplyAdd")
                return null;

            var s_V = Orders(p_Node).Where(p_O => IsValue(p_O.Item2, 2)).Select(p_O => p_O.Item1).FirstOrDefault();
            if (s_V == null || !IsPlain(s_V) || !IsValue(Argument(p_Node, "c"), -1))
                return null;

            return new Match("UnsignedToSigned", [p_Node], [Input("x", s_V)]);
        }

        /// <summary>v * 0.5 + 0.5, which maps [-1, 1] to [0, 1].</summary>
        public Match? SignedToUnsigned(GraphNode p_Node)
        {
            if (p_Node.Op != "MultiplyAdd")
                return null;

            var s_V = Orders(p_Node).Where(p_O => IsValue(p_O.Item2, 0.5f)).Select(p_O => p_O.Item1).FirstOrDefault();
            if (s_V == null || !IsPlain(s_V) || !IsValue(Argument(p_Node, "c"), 0.5f))
                return null;

            return new Match("SignedToUnsigned", [p_Node], [Input("x", s_V)]);
        }

        /// <summary>n.xy = (s.a * s.b, s.c) * 2 - 1 with s one texture sample, the x and y of a normal from a normal map.</summary>
        public Match? UnpackNormalXy(GraphNode p_Node)
        {
            if (p_Node.Lanes.Count != 2 || UnsignedToSigned(p_Node)?.Inputs[0] is not { } s_V)
                return null;

            if (!m_ById.TryGetValue(NodeOf(s_V.Sources[0]), out var s_Product) || s_Product.Op != "Multiply" || !IsExact(s_Product))
                return null;

            var s_A = Through([s_V.Sources[0]], s_Product, s_Product.Arguments[0]);
            var s_B = Through([s_V.Sources[0]], s_Product, s_Product.Arguments[1]);
            if (s_A == null || s_B == null)
                return null;

            if (!m_ById.TryGetValue(NodeOf(s_A[0]), out var s_Sample) || s_Sample.Kind != "resource"
                || !IsPlain(s_Product.Arguments[0]) || !IsPlain(s_Product.Arguments[1]))
                return null;
            if (NodeOf(s_B[0]) != s_Sample.Id || NodeOf(s_V.Sources[1]) != s_Sample.Id)
                return null;

            return new Match("UnpackNormalXY", [s_Product, p_Node],
                [Input("x", s_Product.Arguments[0], s_A), Input("x scale", s_Product.Arguments[1], s_B), Input("y", s_V, [s_V.Sources[1]])]);
        }

        /// <summary>
        /// sqrt(max(1 - dot(n.xy, n.xy), 0)) with n.xy = v * 2 - 1, the z of a unit normal from its x and y. The group
        /// that ends in n.xy is held whole.
        /// </summary>
        public void UnpackNormal(GraphNode p_Node)
        {
            if (p_Node.Op != "Sqrt" || !IsPlain(p_Node.Arguments[0]))
                return;

            var s_Max = Producer(p_Node.Arguments[0].Sources, "Max");
            if (s_Max == null)
                return;

            foreach (var (s_Reads, s_Zero) in Orders(s_Max))
            {
                if (!IsPlain(s_Reads) || !IsValue(s_Zero, 0))
                    continue;

                var s_OneMinus = Producer(s_Reads.Sources, "Add");
                if (s_OneMinus == null)
                    continue;

                foreach (var (s_One, s_Squared) in Orders(s_OneMinus))
                {
                    if (!IsOne(s_One) || !s_Squared.Negate || s_Squared.Absolute)
                        continue;

                    var s_Dot = Producer(s_Squared.Sources, "Dot");
                    if (s_Dot == null || !IsPlain(s_Dot.Arguments[0]) || !SameArgument(s_Dot.Arguments[0], s_Dot.Arguments[1]))
                        continue;

                    var s_Expand = Producer(s_Dot.Arguments[0].Sources, "MultiplyAdd");
                    if (s_Expand == null || s_Expand.Lanes.Count != 2)
                        continue;
                    if (!s_Dot.Arguments[0].Sources.SequenceEqual(s_Expand.Lanes.Select(p_Lane => s_Expand.Id + ":" + p_Lane)))
                        continue;

                    var s_Xy = UnpackNormalXy(s_Expand) ?? UnsignedToSigned(s_Expand);
                    if (s_Xy == null)
                        continue;

                    var s_Held = GroupOf(s_Expand);
                    var s_Members = s_Held?.Op == s_Xy.Op ? MembersOf(s_Held) : s_Xy.Members;
                    var s_Inputs = s_Xy.Op == "UnpackNormalXY" ? s_Xy.Inputs : [s_Xy.Inputs[0] with { Pin = "xy" }];
                    Accept("UnpackNormal", [..s_Members, s_Dot, s_OneMinus, s_Max, p_Node], s_Inputs, p_Node);
                    return;
                }
            }
        }

        /// <summary>
        /// The RGBM encoding of a color c: m = ceil(min(max(c.r, c.g, c.b, e), 1) * k) / k, then c / m. A Swizzle that
        /// copies m to an output belongs to it.
        /// </summary>
        public Match? EncodeRgbm(GraphNode p_Node)
        {
            if (p_Node.Op != "Divide" || p_Node.Lanes.Count != 3)
                return null;

            var (s_Color, s_M) = (p_Node.Arguments[0], p_Node.Arguments[1]);
            if (!IsPlain(s_Color) || !IsPlain(s_M) || s_M.Sources.Any(p_S => p_S != s_M.Sources[0]))
                return null;

            var s_Descale = Producer([s_M.Sources[0]], "Multiply");
            if (s_Descale == null)
                return null;

            foreach (var (s_CeilReads, s_Inverse) in Orders(s_Descale))
            {
                var s_Ceil = Producer(s_CeilReads.Sources, "Ceil");
                if (s_Ceil == null || !IsPlain(s_CeilReads) || !IsPlain(s_Ceil.Arguments[0]))
                    continue;
                if (!IsPlain(s_Inverse) || !IsLiteral(s_Inverse))
                    continue;

                var s_Scale = Producer(s_Ceil.Arguments[0].Sources, "Multiply");
                if (s_Scale == null)
                    continue;

                foreach (var (s_MinReads, s_K) in Orders(s_Scale))
                {
                    if (!IsPlain(s_MinReads) || !IsPlain(s_K) || !IsLiteral(s_K))
                        continue;
                    if (System.Math.Abs((double)(Literal(s_K.Sources[0]) * Literal(s_Inverse.Sources[0]) ?? float.NaN) - 1) > 1e-6)
                        continue;

                    var s_Min = Producer(s_MinReads.Sources, "Min");
                    if (s_Min == null)
                        continue;

                    foreach (var (s_MaxReads, s_One) in Orders(s_Min))
                    {
                        if (!IsPlain(s_MaxReads) || !IsOne(s_One))
                            continue;

                        var s_Maxima = Maxima(s_MaxReads.Sources[0]);
                        if (s_Maxima == null)
                            continue;

                        var s_Lanes = s_Maxima.Value.Leaves.Where(p_S => Literal(p_S) == null).ToList();
                        if (s_Lanes.Count != 3 || !s_Color.Sources.All(s_Lanes.Contains))
                            continue;
                        if (s_Maxima.Value.Leaves.Count - s_Lanes.Count > 1)
                            continue;

                        var s_Copy = p_Nodes.FirstOrDefault(p_N => p_N.Op == "Swizzle" && !p_N.Saturate && p_N.Arguments.Count == 1 && IsPlain(p_N.Arguments[0])
                            && p_N.Arguments[0].Sources.All(p_S => p_S == s_M.Sources[0]));
                        return new Match("EncodeRGBM",
                            [..s_Maxima.Value.Members, s_Min, s_Scale, s_Ceil, s_Descale, p_Node, ..(s_Copy != null ? new[] { s_Copy } : [])],
                            [Input("color", s_Color)]);
                    }
                }
            }

            return null;
        }

        /// <summary>The operands of a tree of single lane Max operations, such as max(max(c.y, c.x), max(c.z, e)).</summary>
        (List<GraphNode> Members, List<string> Leaves)? Maxima(string p_Source)
        {
            var s_Max = Producer([p_Source], "Max");
            if (s_Max == null || s_Max.Lanes.Count != 1)
                return ([], [p_Source]);

            var s_Members = new List<GraphNode> { s_Max };
            var s_Leaves = new List<string>();
            foreach (var s_Argument in s_Max.Arguments)
            {
                if (!IsPlain(s_Argument) || s_Argument.Sources.Count != 1 || Maxima(s_Argument.Sources[0]) is not { } s_Inner)
                    return null;

                s_Members.InsertRange(0, s_Inner.Members);
                s_Leaves.AddRange(s_Inner.Leaves);
            }

            return (s_Members, s_Leaves);
        }

        /// <summary>1 + -x</summary>
        public Match? OneMinus(GraphNode p_Node)
        {
            if (p_Node.Op != "Add")
                return null;

            foreach (var (s_One, s_X) in Orders(p_Node))
            {
                if (!IsOne(s_One) || !s_X.Negate || s_X.Absolute)
                    continue;

                return new Match("OneMinus", [p_Node], [Input("a", s_X) with { Negate = false }]);
            }

            return null;
        }

        /// <summary>
        /// sqrt(dot(v, v)), and sqrt(dot(a - b, a - b)) as Distance. A Sqrt of several lanes, each from its own Dot, is
        /// the Length of each vector.
        /// </summary>
        public Match? Length(GraphNode p_Node)
        {
            if (p_Node.Op != "Sqrt" || !IsPlain(p_Node.Arguments[0]))
                return null;

            var s_Dot = Producer(p_Node.Arguments[0].Sources, "Dot");
            if (s_Dot == null)
                return Lengths(p_Node);
            if (!IsPlain(s_Dot.Arguments[0]) || !SameArgument(s_Dot.Arguments[0], s_Dot.Arguments[1]))
                return null;

            if (Producer(s_Dot.Arguments[0].Sources, "Add") is { } s_Difference)
            {
                var s_Reads = s_Dot.Arguments[0].Sources;
                foreach (var (s_A, s_B) in Orders(s_Difference))
                {
                    if (!IsPlain(s_A) || !s_B.Negate || s_B.Absolute)
                        continue;

                    return new Match("Distance", [s_Difference, s_Dot, p_Node],
                        [Input("a", s_A, Through(s_Reads, s_Difference, s_A)), Input("b", s_B, Through(s_Reads, s_Difference, s_B)) with { Negate = false }]);
                }
            }

            return new Match("Length", [s_Dot, p_Node], [Input("vector", s_Dot.Arguments[0])]);
        }

        Match? Lengths(GraphNode p_Node)
        {
            if (p_Node.Lanes.Count < 2)
                return null;

            var s_Dots = p_Node.Arguments[0].Sources.Select(p_S => Producer([p_S], "Dot")).ToList();
            if (s_Dots.Any(p_D => p_D == null || !IsPlain(p_D.Arguments[0]) || !SameArgument(p_D.Arguments[0], p_D.Arguments[1])))
                return null;
            if (s_Dots.Distinct().Count() != s_Dots.Count)
                return null;

            return new Match("Length", [..s_Dots.Select(p_D => p_D!), p_Node],
                s_Dots.Select((p_D, i) => Input("vector " + p_Node.Lanes[i], p_D!.Arguments[0])).ToList());
        }

        /// <summary>min(max(x, lo), hi) with a literal lo.</summary>
        public Match? Clamp(GraphNode p_Node)
        {
            if (p_Node.Op != "Min")
                return null;

            foreach (var (s_Reads, s_Hi) in Orders(p_Node))
            {
                var s_Max = Producer(s_Reads.Sources, "Max");
                if (s_Max == null || !IsPlain(s_Reads) || !IsPlain(s_Hi) || !s_Max.Arguments.All(IsPlain))
                    continue;

                var s_Literal = s_Max.Arguments.Where(IsLiteral).ToList();
                if (s_Literal.Count != 1)
                    continue;

                var s_Lo = s_Literal[0];
                var s_X = s_Max.Arguments.First(p_A => p_A != s_Lo);
                return new Match("Clamp", [s_Max, p_Node],
                [
                    Input("x", s_X, Through(s_Reads.Sources, s_Max, s_X)),
                    Input("min", s_Lo, Through(s_Reads.Sources, s_Max, s_Lo)),
                    Input("max", s_Hi),
                ]);
            }

            return null;
        }

        /// <summary>x * x</summary>
        public Match? Square(GraphNode p_Node)
        {
            if (p_Node.Op != "Multiply" || !SameArgument(p_Node.Arguments[0], p_Node.Arguments[1]))
                return null;

            return new Match("Square", [p_Node], [Input("x", p_Node.Arguments[0])]);
        }

        /// <summary>x + -floor(x)</summary>
        public Match? Frac(GraphNode p_Node)
        {
            if (p_Node.Op != "Add")
                return null;

            foreach (var (s_X, s_Floored) in Orders(p_Node))
            {
                if (!IsPlain(s_X) || !s_Floored.Negate || s_Floored.Absolute)
                    continue;

                var s_Floor = Producer(s_Floored.Sources, "Floor");
                if (s_Floor == null || !IsPlain(s_Floor.Arguments[0]))
                    continue;
                if (Through(s_Floored.Sources, s_Floor, s_Floor.Arguments[0]) is not { } s_Inner || !s_Inner.SequenceEqual(s_X.Sources))
                    continue;

                return new Match("Frac", [s_Floor, p_Node], [Input("x", s_X)]);
            }

            return null;
        }

        /// <summary>x + -frac(x * k) * (1 / k) with a literal k, which is x rounded down to a multiple of 1 / k.</summary>
        public Match? SnapToGrid(GraphNode p_Node)
        {
            if (p_Node.Op != "MultiplyAdd")
                return null;

            var s_X = Argument(p_Node, "c")!;
            if (!IsPlain(s_X))
                return null;

            foreach (var (s_Fraction, s_Inverse) in Orders(p_Node))
            {
                if (!s_Fraction.Negate || s_Fraction.Absolute || !IsPlain(s_Inverse) || !IsLiteral(s_Inverse))
                    continue;

                var s_Frac = Producer(s_Fraction.Sources, "Frac");
                if (s_Frac == null || !IsPlain(s_Frac.Arguments[0]))
                    continue;

                var s_Reads = Through(s_Fraction.Sources, s_Frac, s_Frac.Arguments[0]);
                var s_Scale = Producer(s_Reads, "Multiply");
                if (s_Scale == null)
                    continue;

                foreach (var (s_Y, s_K) in Orders(s_Scale))
                {
                    if (!IsPlain(s_Y) || !IsPlain(s_K) || !IsLiteral(s_K))
                        continue;
                    if (Through(s_Reads!, s_Scale, s_Y) is not { } s_Scaled || !s_Scaled.SequenceEqual(s_X.Sources))
                        continue;

                    var s_Cells = Through(s_Reads!, s_Scale, s_K)!;
                    var s_Inverses = s_Cells.Select((p_S, i) => System.Math.Abs((double)(Literal(p_S) * Literal(s_Inverse.Sources[i]) ?? float.NaN) - 1) <= 1e-6);
                    if (s_Cells.Length != s_Inverse.Sources.Count || !s_Inverses.All(p_Ok => p_Ok))
                        continue;

                    return new Match("SnapToGrid", [s_Scale, s_Frac, p_Node], [Input("x", s_X), Input("cells", s_K, s_Cells)]);
                }
            }

            return null;
        }

        /// <summary>round(x * scale) * step</summary>
        public Match? Quantize(GraphNode p_Node)
        {
            if (p_Node.Op != "Multiply")
                return null;

            foreach (var (s_Rounded, s_Step) in Orders(p_Node))
            {
                var s_Round = Producer(s_Rounded.Sources, "Round");
                if (s_Round == null || !IsPlain(s_Rounded) || !IsPlain(s_Step) || !IsPlain(s_Round.Arguments[0]))
                    continue;

                var s_Reads = Through(s_Rounded.Sources, s_Round, s_Round.Arguments[0]);
                var s_Scaled = Producer(s_Reads, "Multiply");
                if (s_Scaled == null || !s_Scaled.Arguments.All(IsPlain))
                    continue;

                var (s_X, s_Scale) = (s_Scaled.Arguments[0], s_Scaled.Arguments[1]);
                return new Match("Quantize", [s_Scaled, s_Round, p_Node],
                [
                    Input("x", s_X, Through(s_Reads!, s_Scaled, s_X)),
                    Input("scale", s_Scale, Through(s_Reads!, s_Scaled, s_Scale)),
                    Input("step", s_Step),
                ]);
            }

            return null;
        }

        /// <summary>
        /// frac(x * tiles) * scale + offset, a point of a tile mapped into the tile's rectangle of an atlas. The scale and
        /// the offset may be a chain of Multiply, Multiply Add and Add operations, such as frac(x * tiles) * a * b + c + d.
        /// </summary>
        public Match? AtlasCoordinates(GraphNode p_Node)
        {
            var s_Chain = TileChain(p_Node, p_Node.Lanes.Select(p_Lane => p_Node.Id + ":" + p_Lane).ToList(), 0);
            if (s_Chain == null || !s_Chain.Value.Pins.Contains("scale") || !s_Chain.Value.Pins.Contains("offset"))
                return null;

            var s_Count = new Dictionary<string, int>();
            var s_Inputs = s_Chain.Value.Inputs.Select((p_A, i) =>
            {
                var s_Pin = s_Chain.Value.Pins[i];
                s_Count[s_Pin] = s_Count.GetValueOrDefault(s_Pin) + 1;
                return p_A with { Pin = s_Count[s_Pin] > 1 ? s_Pin + " " + s_Count[s_Pin] : s_Pin };
            }).ToList();
            return new Match("AtlasCoordinates", s_Chain.Value.Members, s_Inputs);
        }

        /// <summary>The operations from frac(x * tiles) to the node, which its consumer reads at the reads, with their other operands.</summary>
        (List<GraphNode> Members, List<GraphArgument> Inputs, List<string> Pins)? TileChain(GraphNode p_Node, IReadOnlyList<string> p_Reads, int p_Depth)
        {
            if (p_Node.Op == "Frac")
            {
                if (p_Depth == 0 || !IsPlain(p_Node.Arguments[0]) || Through(p_Reads, p_Node, p_Node.Arguments[0]) is not { } s_FracReads)
                    return null;

                var s_Scaled = Producer(s_FracReads, "Multiply");
                if (s_Scaled == null || !s_Scaled.Arguments.All(IsPlain))
                    return null;

                var s_X = Through(s_FracReads, s_Scaled, s_Scaled.Arguments[0]);
                var s_Tiles = Through(s_FracReads, s_Scaled, s_Scaled.Arguments[1]);
                if (s_X == null || s_Tiles == null)
                    return null;

                return ([s_Scaled, p_Node], [Input("", s_Scaled.Arguments[0], s_X), Input("", s_Scaled.Arguments[1], s_Tiles)], ["x", "tiles"]);
            }

            if (p_Depth == 4 || p_Node.Op is not ("Multiply" or "MultiplyAdd" or "Add"))
                return null;

            var s_C = p_Node.Op == "MultiplyAdd" ? Argument(p_Node, "c") : null;
            if (s_C != null && !IsPlain(s_C))
                return null;

            foreach (var (s_Step, s_Other) in Orders(p_Node))
            {
                if (!IsPlain(s_Step) || !IsPlain(s_Other) || Through(p_Reads, p_Node, s_Step) is not { } s_StepReads)
                    continue;

                var s_Previous = ExactProducer(s_StepReads);
                if (s_Previous == null || TileChain(s_Previous, s_StepReads, p_Depth + 1) is not { } s_Chain)
                    continue;
                if (Through(p_Reads, p_Node, s_Other) is not { } s_OtherReads)
                    continue;

                var s_Inputs = new List<GraphArgument>(s_Chain.Inputs) { Input("", s_Other, s_OtherReads) };
                var s_Pins = new List<string>(s_Chain.Pins) { p_Node.Op == "Add" ? "offset" : "scale" };
                if (s_C != null)
                {
                    if (Through(p_Reads, p_Node, s_C) is not { } s_CReads)
                        continue;
                    s_Inputs.Add(Input("", s_C, s_CReads));
                    s_Pins.Add("offset");
                }

                return ([..s_Chain.Members, p_Node], s_Inputs, s_Pins);
            }

            return null;
        }

        /// <summary>The node of every source with the opcode, such as lt, whatever its type.</summary>
        GraphNode? OpcodeProducer(IReadOnlyList<string> p_Sources, string p_Opcode)
        {
            if (p_Sources.Count == 0 || !m_ById.TryGetValue(NodeOf(p_Sources[0]), out var s_Node) || p_Sources.Any(p_S => NodeOf(p_S) != s_Node.Id))
                return null;

            return s_Node.Kind == "operation" && s_Node.Opcode == p_Opcode && !s_Node.Saturate ? s_Node : null;
        }

        /// <summary>1 + -x, with the operation it is and the x it complements.</summary>
        (List<GraphNode> Members, string Of)? Complement(string p_Source)
        {
            var s_Add = Producer([p_Source], "Add");
            if (s_Add == null)
                return null;

            foreach (var (s_One, s_X) in Orders(s_Add))
            {
                if (Through([p_Source], s_Add, s_One) is not { } s_OneReads || !IsOne(Input("", s_One, s_OneReads)) || !s_X.Negate || s_X.Absolute)
                    continue;
                if (Through([p_Source], s_Add, s_X) is not { } s_Of)
                    continue;

                return ([s_Add], s_Of[0]);
            }

            return null;
        }

        /// <summary>(1 + -x) + (1 + -x)</summary>
        (List<GraphNode> Members, string Of)? DoubledComplement(string p_Source)
        {
            var s_Add = Producer([p_Source], "Add");
            if (s_Add == null || !s_Add.Arguments.All(IsPlain))
                return null;

            var s_A = Through([p_Source], s_Add, s_Add.Arguments[0]);
            var s_B = Through([p_Source], s_Add, s_Add.Arguments[1]);
            if (s_A == null || s_B == null || s_A[0] != s_B[0] || Complement(s_A[0]) is not { } s_Complement)
                return null;

            return ([..s_Complement.Members, s_Add], s_Complement.Of);
        }

        /// <summary>
        /// base &lt; 0.5 ? 2 * base * blend : 1 - 2 * (1 - base) * (1 - blend), the overlay of blend on base. It is lt and
        /// movc with a Dot of (blend, blend) and (base, base) for the doubled product, and a Multiply Add of 1 minus the
        /// doubled 1 - base or 1 - blend times the other.
        /// </summary>
        public void Overlay(GraphNode p_Node)
        {
            if (p_Node.Opcode != "movc" || p_Node.Saturate || p_Node.Lanes.Count != 1 || !p_Node.Arguments.All(IsPlain))
                return;

            var (s_Condition, s_Low, s_High) = (p_Node.Arguments[0], p_Node.Arguments[1], p_Node.Arguments[2]);
            var s_Less = OpcodeProducer(s_Condition.Sources, "lt");
            if (s_Less == null || !s_Less.Arguments.All(IsPlain))
                return;

            var s_BaseReads = Through(s_Condition.Sources, s_Less, s_Less.Arguments[0]);
            var s_HalfReads = Through(s_Condition.Sources, s_Less, s_Less.Arguments[1]);
            if (s_BaseReads == null || s_HalfReads == null || Literal(s_HalfReads[0]) != 0.5f)
                return;
            var s_Base = s_BaseReads[0];

            var s_Dot = Producer(s_Low.Sources, "Dot");
            if (s_Dot == null)
                return;

            var s_Pairs = s_Dot.Arguments.Select(p_A => IsPlain(p_A) && p_A.Sources.Count == 2 && p_A.Sources[0] == p_A.Sources[1] ? p_A.Sources[0] : null).ToList();
            if (s_Pairs.Count < 2 || s_Pairs[0] == null || s_Pairs[1] == null || !s_Pairs.Contains(s_Base))
                return;

            var s_BlendIndex = s_Pairs[0] == s_Base ? 1 : 0;
            var s_Blend = s_Pairs[s_BlendIndex]!;

            var s_Product = Producer(s_High.Sources, "MultiplyAdd");
            if (s_Product == null)
                return;

            var s_One = Argument(s_Product, "c")!;
            if (Through(s_High.Sources, s_Product, s_One) is not { } s_OneReads || !IsOne(Input("", s_One, s_OneReads)))
                return;

            var (s_P, s_Q) = (s_Product.Arguments[0], s_Product.Arguments[1]);
            if (s_P.Negate == s_Q.Negate || s_P.Absolute || s_Q.Absolute)
                return;

            var s_X = Through(s_High.Sources, s_Product, s_P);
            var s_Y = Through(s_High.Sources, s_Product, s_Q);
            if (s_X == null || s_Y == null)
                return;

            foreach (var (s_Doubled, s_Single) in new[] { (DoubledComplement(s_X[0]), Complement(s_Y[0])), (DoubledComplement(s_Y[0]), Complement(s_X[0])) })
            {
                if (s_Doubled == null || s_Single == null)
                    continue;

                string[] s_Of = [s_Doubled.Value.Of, s_Single.Value.Of];
                if (!s_Of.Contains(s_Base) || !s_Of.Contains(s_Blend) || s_Base == s_Blend)
                    continue;

                Accept("Overlay", [s_Less, s_Dot, ..s_Doubled.Value.Members, ..s_Single.Value.Members, s_Product, p_Node],
                    [Input("base", s_Less.Arguments[0], [s_Base]), Input("blend", s_Dot.Arguments[s_BlendIndex], [s_Blend])], p_Node);
                return;
            }
        }

        /// <summary>discard_nz of x &lt; 0, which discards the pixel where x is negative.</summary>
        public void Clip(GraphNode p_Node)
        {
            if (p_Node.Kind != "discard" || p_Node.Opcode != "discard_nz" || !IsPlain(p_Node.Arguments[0]))
                return;

            var s_Reads = p_Node.Arguments[0].Sources;
            var s_Less = s_Reads.Count == 1 ? OpcodeProducer(s_Reads, "lt") : null;
            if (s_Less == null || !s_Less.Arguments.All(IsPlain))
                return;

            var s_X = Through(s_Reads, s_Less, s_Less.Arguments[0]);
            var s_Zero = Through(s_Reads, s_Less, s_Less.Arguments[1]);
            if (s_X == null || s_Zero == null || !IsValue(Input("", s_Less.Arguments[1], s_Zero), 0))
                return;

            Accept("Clip", [s_Less, p_Node], [Input("x", s_Less.Arguments[0], s_X)], p_Node);
        }

        /// <summary>Normalize of to - from, as an Add of the negated from. The group that ends in the Normalize is held whole.</summary>
        public void Direction(GraphNode p_Node)
        {
            var s_Normalize = Normalize(p_Node);
            var s_Held = GroupOf(p_Node);
            if (s_Normalize?.Op != "Normalize" || s_Held?.Op != "Normalize")
                return;

            var s_Vector = s_Normalize.Inputs[0].Sources;
            var s_Difference = Producer(s_Vector, "Add");
            if (s_Difference == null)
                return;

            foreach (var (s_To, s_From) in Orders(s_Difference))
            {
                if (!IsPlain(s_To) || !s_From.Negate || s_From.Absolute)
                    continue;

                Accept("Direction", [s_Difference, ..MembersOf(s_Held)],
                    [Input("from", s_From, Through(s_Vector, s_Difference, s_From)) with { Negate = false }, Input("to", s_To, Through(s_Vector, s_Difference, s_To))],
                    p_Node);
                return;
            }
        }

        /// <summary>
        /// (bias - dot(n, v)) squared one or more times, with an optional * scale + offset. v is a Direction group and n
        /// is normalized. The Square groups are held whole.
        /// </summary>
        public void Fresnel(GraphNode p_Node)
        {
            if (p_Node.Lanes.Count != 1)
                return;

            var s_Members = new List<GraphNode>();
            var s_Inputs = new List<GraphArgument>();
            IReadOnlyList<string> s_Reads = [p_Node.Id + ":" + p_Node.Lanes[0]];
            if (p_Node.Op == "MultiplyAdd" && IsExact(p_Node))
            {
                var s_Offset = Argument(p_Node, "c")!;
                var s_Found = Orders(p_Node).Where(p_O => IsPlain(p_O.Item2) && IsLiteral(p_O.Item2)).ToList();
                if (s_Found.Count == 0)
                    return;

                var (s_X, s_Scale) = s_Found[0];
                if (!IsPlain(s_X) || !IsPlain(s_Offset) || !IsLiteral(s_Offset))
                    return;

                s_Members.Add(p_Node);
                s_Inputs.Add(Input("scale", s_Scale));
                s_Inputs.Add(Input("offset", s_Offset));
                s_Reads = s_X.Sources;
            }

            var s_Squares = 0;
            for (var s_Square = Producer(s_Reads, "Multiply"); s_Square != null && Square(s_Square) != null; s_Squares++)
            {
                s_Members.Insert(0, s_Square);
                s_Reads = s_Square.Arguments[0].Sources;
                s_Square = Producer(s_Reads, "Multiply");
            }

            if (s_Squares == 0)
                return;

            if (s_Reads.Count != 1 || !m_ById.TryGetValue(NodeOf(s_Reads[0]), out var s_Facing) || s_Facing.Kind != "operation" || s_Facing.Op != "Add"
                || s_Facing.Type != "float")
                return;

            foreach (var (s_Bias, s_D) in Orders(s_Facing))
            {
                if (!IsPlain(s_Bias) || !IsLiteral(s_Bias) || !s_D.Negate || s_D.Absolute)
                    continue;

                var s_Dot = Producer(s_D.Sources, "Dot");
                if (s_Dot == null || s_Dot.Lanes.Count != 1 || !s_Dot.Arguments.All(IsPlain))
                    continue;

                foreach (var (s_N, s_V) in Orders(s_Dot))
                {
                    var s_View = ExactProducer(s_V.Sources);
                    var s_Normal = ExactProducer(s_N.Sources);
                    if (s_View == null || GroupOf(s_View)?.Op != "Direction")
                        continue;
                    if (s_Normal == null || Normalize(s_Normal)?.Op != "Normalize")
                        continue;

                    Accept("Fresnel", [s_Dot, s_Facing, ..s_Members], [Input("normal", s_N), Input("view", s_V), Input("bias", s_Bias), ..s_Inputs], p_Node);
                    return;
                }
            }
        }

        /// <summary>Normalize of a Matrix Transform, with both groups held whole.</summary>
        public void NormalizedTransform(GraphNode p_Node)
        {
            var s_Normalize = GroupOf(p_Node);
            if (s_Normalize is not { Op: "Normalize" } || Normalize(p_Node) == null)
                return;

            var s_Vector = s_Normalize.Inputs[0].Sources;
            if (!Owner.TryGetValue(NodeOf(s_Vector[0]), out var s_Transform) || s_Transform.Op != "MatrixTransform")
                return;
            if (s_Vector.Any(p_S => Owner.GetValueOrDefault(NodeOf(p_S)) != s_Transform))
                return;

            Accept("NormalizedTransform", [..MembersOf(s_Transform), ..MembersOf(s_Normalize)], s_Transform.Inputs.ToList(), p_Node);
        }

        /// <summary>v * 0.5 + 0.5 of a normalized v, the [0, 1] encoding of a unit vector. The group that ends in the Normalize is held whole.</summary>
        public void EncodeNormal(GraphNode p_Node)
        {
            if (p_Node.Op != "MultiplyAdd" || !IsExact(p_Node))
                return;

            var s_V = Orders(p_Node).Where(p_O => IsValue(p_O.Item2, 0.5f)).Select(p_O => p_O.Item1).FirstOrDefault();
            var s_Normalized = s_V == null ? null : Producer(s_V.Sources, "Multiply");
            if (s_Normalized == null || !IsPlain(s_V!) || !IsValue(Argument(p_Node, "c"), 0.5f))
                return;

            var s_Match = Normalize(s_Normalized);
            if (s_Match == null)
                return;

            var s_Held = GroupOf(s_Normalized);
            var s_Members = s_Held != null ? MembersOf(s_Held) : s_Match.Members;
            Accept("EncodeNormal", [..s_Members, p_Node], s_Held != null ? s_Held.Inputs.ToList() : s_Match.Inputs, p_Node);
        }
    }
}
