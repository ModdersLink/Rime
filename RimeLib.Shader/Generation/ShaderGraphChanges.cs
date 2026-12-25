using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Inspection;

namespace RimeLib.Shader.Generation;

/// <summary>
/// A node an edit adds. Id names it in other edits as +Id:lane. Arguments read values as the edits do; a texture or
/// sampler pin names its register in the edited program. Result picks the destination of an opcode with two, such as
/// sincos (0 the sine, 1 the cosine).
/// </summary>
public sealed record ShaderNodeAddition(
    string Id,
    string Opcode,
    IReadOnlyList<string> Lanes,
    IReadOnlyList<GraphArgument> Arguments,
    bool Saturate = false,
    IReadOnlyList<int>? Channels = null,
    IReadOnlyList<int>? Offsets = null,
    int? Result = null);

/// <summary>
/// What edits change in a program's declarations: textures and samplers it declares in addition, constant buffers it
/// declares or grows to the given size, and output registers it no longer writes.
/// </summary>
public sealed record ShaderDeclarationChange(
    IReadOnlyList<TextureDeclaration>? Textures = null,
    IReadOnlyList<SamplerDeclaration>? Samplers = null,
    IReadOnlyList<ConstantBufferDeclaration>? ConstantBuffers = null,
    IReadOnlyList<int>? DroppedOutputs = null);

/// <summary>An edited graph and the interface to compile it against, or null with the reasons the edits do not apply to the program.</summary>
public sealed record ChangedGraph(ShaderGraph? Graph, ShaderProgram Interface, IReadOnlyList<string> Problems, bool Affected);

/// <summary>
/// Applies edits made on one program (the source) to another program of the surface (the target). Edits are
/// <see cref="ShaderEdit"/>s on source nodes, with Node "output" and Pin o0.x for an output lane, plus added nodes. A value
/// is node:lane in the source program, +id:lane for an added node, #xxxxxxxx for a literal word or cbN[i]:lane for a
/// constant buffer element the source program does not read. Every other source value and
/// node is found in the target by its anchor, a texture or sampler by its binding name. Added nodes go before the first
/// node that reads them. The edited program is compiled against p_Interface when given, the target's interface otherwise,
/// less the outputs the declaration change drops.
/// </summary>
public static class ShaderGraphChanges
{
    const string c_Lanes = "xyzw";

    static readonly HashSet<string> s_ResourceReads = ["sample", "sample_l", "sample_b", "sample_d", "sample_c", "sample_c_lz", "ld"];

    static readonly Regex s_ConstantRegister = new(@"^cb\d+\[\d+\]$");

    public static ChangedGraph Apply(AnchoredProgram p_Source, ShaderGraphAnchors p_SourceAnchors, AnchoredProgram p_Target,
        ShaderGraphAnchors p_TargetAnchors, IReadOnlyList<ShaderEdit> p_Edits, IReadOnlyList<ShaderNodeAddition> p_Additions,
        ShaderDeclarationChange? p_Declarations = null, ShaderProgram? p_Interface = null) =>
        new Changer(p_Source, p_SourceAnchors, p_Target, p_TargetAnchors, p_Declarations ?? new ShaderDeclarationChange(), p_Interface ?? p_Target.Interface)
            .Run(Expand(p_Source.Graph, p_Edits), p_Additions);

    /// <summary>The edits with each change of a literal's words written as a relink of the pins that read it.</summary>
    static List<ShaderEdit> Expand(ShaderGraph p_Graph, IReadOnlyList<ShaderEdit> p_Edits)
    {
        var s_Edits = new List<ShaderEdit>();
        foreach (var s_Edit in p_Edits)
        {
            // An edit of a node that is not in the graph stays as it is, so that it is refused.
            if (s_Edit.Values == null || p_Graph.Nodes.All(p_N => p_N.Id != s_Edit.Node))
            {
                s_Edits.Add(s_Edit);
                continue;
            }

            foreach (var s_Node in p_Graph.Nodes)
                foreach (var s_Argument in s_Node.Arguments)
                    if (s_Argument.Sources.Any(p_S => GraphShaderSource.NodeOf(p_S) == s_Edit.Node))
                        s_Edits.Add(new ShaderEdit(s_Node.Id, s_Argument.Pin, Sources: s_Argument.Sources.Select(p_S => GraphShaderSource.NodeOf(p_S) == s_Edit.Node
                            ? $"#{s_Edit.Values[System.Math.Min(c_Lanes.IndexOf(GraphShaderSource.LaneOf(p_S)[0]), s_Edit.Values.Count - 1)]:x8}"
                            : p_S).ToList()));
            foreach (var s_Output in p_Graph.Outputs.Where(p_O => GraphShaderSource.NodeOf(p_O.Source) == s_Edit.Node))
                s_Edits.Add(new ShaderEdit("output", $"{s_Output.Register}.{s_Output.Lane}",
                    Sources: [$"#{s_Edit.Values[System.Math.Min(c_Lanes.IndexOf(GraphShaderSource.LaneOf(s_Output.Source)[0]), s_Edit.Values.Count - 1)]:x8}"]));
        }

        return s_Edits;
    }

    /// <summary>
    /// The edits that make every node and output that reads a value of <paramref name="p_Replacements"/> (node:lane) read
    /// its replacement instead, one edit per pin.
    /// </summary>
    public static List<ShaderEdit> Relink(ShaderGraph p_Graph, IReadOnlyDictionary<string, string> p_Replacements)
    {
        var s_Edits = new List<ShaderEdit>();
        foreach (var s_Node in p_Graph.Nodes)
            foreach (var s_Argument in s_Node.Arguments.Where(p_A => p_A.Sources.Any(p_Replacements.ContainsKey)))
                s_Edits.Add(new ShaderEdit(s_Node.Id, s_Argument.Pin, Sources: s_Argument.Sources.Select(p_S => p_Replacements.GetValueOrDefault(p_S, p_S)).ToList()));
        foreach (var s_Output in p_Graph.Outputs.Where(p_O => p_Replacements.ContainsKey(p_O.Source)))
            s_Edits.Add(new ShaderEdit("output", $"{s_Output.Register}.{s_Output.Lane}", Sources: [p_Replacements[s_Output.Source]]));
        return s_Edits;
    }

    static string AddedId(string p_Id) => "add_" + new string(p_Id.Select(p_C => char.IsAsciiLetterOrDigit(p_C) ? p_C : '_').ToArray());

    sealed class Changer(AnchoredProgram p_Source, ShaderGraphAnchors p_SourceAnchors, AnchoredProgram p_Target, ShaderGraphAnchors p_TargetAnchors,
        ShaderDeclarationChange p_Change, ShaderProgram p_Interface)
    {
        readonly List<GraphNode> m_Nodes = p_Target.Graph.Nodes.ToList();
        readonly List<GraphOutput> m_Outputs = p_Target.Graph.Outputs.Where(p_O => !Dropped(p_Change, p_O.Register)).ToList();
        readonly ShaderProgram m_Interface = p_Interface with
        {
            Outputs = p_Interface.Outputs.Where(p_E => !Dropped(p_Change, GraphShaderSource.RegisterName(p_E, "o"))).ToList(),
        };
        readonly GraphDeclarations m_Declarations = Declare(p_Target.Graph.Declarations, p_Change);
        readonly Dictionary<string, GraphNode> m_SourceById = p_Source.Graph.Nodes.ToDictionary(p_N => p_N.Id);
        readonly List<GraphNode> m_Added = [];
        readonly List<string> m_Problems = [];
        bool m_Affected;

        public ChangedGraph Run(List<ShaderEdit> p_Edits, IReadOnlyList<ShaderNodeAddition> p_Additions)
        {
            foreach (var s_Addition in p_Additions)
                Add(s_Addition);
            foreach (var s_Edit in p_Edits)
                Edit(s_Edit);

            if (m_Problems.Count == 0)
                Place();
            if (m_Problems.Count == 0)
                Validate();

            var s_Graph = m_Problems.Count == 0 ? p_Target.Graph with { Nodes = m_Nodes, Outputs = m_Outputs, Groups = [], Declarations = m_Declarations } : null;
            return new ChangedGraph(s_Graph, m_Interface, m_Problems, m_Affected || m_Outputs.Count != p_Target.Graph.Outputs.Count
                || !ReferenceEquals(m_Declarations, p_Target.Graph.Declarations));
        }

        static bool Dropped(ShaderDeclarationChange p_Change, string p_Register) =>
            p_Change.DroppedOutputs?.Any(p_R => $"o{p_R}" == p_Register) == true;

        static GraphDeclarations Declare(GraphDeclarations p_Declarations, ShaderDeclarationChange p_Change)
        {
            if (p_Change.Textures == null && p_Change.Samplers == null && p_Change.ConstantBuffers == null)
                return p_Declarations;

            var s_Buffers = p_Declarations.ConstantBuffers.ToList();
            foreach (var s_Buffer in p_Change.ConstantBuffers ?? [])
            {
                var k = s_Buffers.FindIndex(p_B => p_B.Slot == s_Buffer.Slot);
                if (k < 0)
                    s_Buffers.Add(s_Buffer);
                else
                    s_Buffers[k] = s_Buffer with { Size = System.Math.Max(s_Buffer.Size, s_Buffers[k].Size) };
            }

            return p_Declarations with
            {
                ConstantBuffers = s_Buffers.OrderBy(p_B => p_B.Slot).ToList(),
                Textures = p_Declarations.Textures.Concat(p_Change.Textures ?? []).OrderBy(p_T => p_T.Slot).ToList(),
                Samplers = p_Declarations.Samplers.Concat(p_Change.Samplers ?? []).OrderBy(p_S => p_S.Slot).ToList(),
            };
        }

        /// <summary>The target value a source value stands for, or null with a problem when the target has no such value.</summary>
        string? Value(string p_Reference)
        {
            if (p_Reference.StartsWith('#'))
            {
                var s_Word = uint.Parse(p_Reference.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                var s_Id = $"k_{s_Word:x8}";
                if (m_Nodes.All(p_N => p_N.Id != s_Id))
                    m_Nodes.Insert(0, new GraphNode(s_Id, "literal", ["x"], [], Values: [s_Word]));
                return $"{s_Id}:x";
            }

            if (p_Reference.StartsWith('+'))
                return $"{AddedId(GraphShaderSource.NodeOf(p_Reference[1..]))}:{GraphShaderSource.LaneOf(p_Reference)}";

            var s_Register = GraphShaderSource.NodeOf(p_Reference);
            if (!m_SourceById.ContainsKey(s_Register) && s_ConstantRegister.IsMatch(s_Register))
            {
                if (m_Nodes.All(p_N => p_N.Id != s_Register))
                    m_Nodes.Insert(0, new GraphNode(s_Register, "constant", ["x", "y", "z", "w"], [], Register: s_Register));
                return p_Reference;
            }

            if (p_Source.Id == p_Target.Id)
                return p_Reference;
            if (p_SourceAnchors.Anchors.TryGetValue(p_Reference, out var s_Anchor) && p_TargetAnchors.References.TryGetValue(s_Anchor, out var s_Found))
                return s_Found[0];

            m_Problems.Add($"{p_Reference} has no counterpart.");
            return null;
        }

        /// <summary>The register in the target that the source binds under the same name, or the same register when it has no name.</summary>
        string Register(string p_Register)
        {
            var s_Name = p_Source.Bindings.FirstOrDefault(p_B => p_B.Register == p_Register && p_B.Name != null)?.Name;
            return s_Name == null ? p_Register : p_Target.Bindings.FirstOrDefault(p_B => p_B.Name == s_Name && p_B.Register != null)?.Register ?? p_Register;
        }

        List<GraphArgument>? Arguments(IEnumerable<GraphArgument> p_Arguments)
        {
            var s_Arguments = new List<GraphArgument>();
            foreach (var s_Argument in p_Arguments)
            {
                var s_Sources = s_Argument.Sources.Select(Value).ToList();
                if (s_Sources.Any(p_S => p_S == null))
                    return null;
                s_Arguments.Add(ShaderGraphAnchors.IsBinding(s_Argument)
                    ? s_Argument with { Sources = s_Sources!, Register = Register(s_Argument.Register!) }
                    : s_Argument with { Sources = s_Sources!, Register = null });
            }

            return s_Arguments;
        }

        void Add(ShaderNodeAddition p_Addition)
        {
            var s_Arguments = Arguments(p_Addition.Arguments);
            if (s_Arguments == null)
                return;

            var s_Resource = s_ResourceReads.Contains(p_Addition.Opcode);
            string? s_Dimension = null;
            if (s_Resource && s_Arguments.FirstOrDefault(p_A => p_A.Pin == "texture")?.Register is { } s_Texture)
                s_Dimension = m_Declarations.Textures.FirstOrDefault(p_T => $"t{p_T.Slot}" == s_Texture)?.Dimension;

            var s_Node = new GraphNode(AddedId(p_Addition.Id), s_Resource ? "resource" : "operation", p_Addition.Lanes, s_Arguments,
                Opcode: p_Addition.Opcode, Saturate: p_Addition.Saturate, Channels: p_Addition.Channels, Dimension: s_Dimension, Offsets: p_Addition.Offsets,
                Result: p_Addition.Result);
            m_Added.Add(s_Node);
            m_Nodes.Add(s_Node);
        }

        /// <summary>The target nodes that compute what the source node computes: every lane of each has the source lane's anchor.</summary>
        List<int> Counterparts(string p_Node)
        {
            if (p_Node.StartsWith('+'))
                return [m_Nodes.FindIndex(p_N => p_N.Id == AddedId(p_Node[1..]))];

            if (!m_SourceById.TryGetValue(p_Node, out var s_Source))
                return [];
            if (p_Source.Id == p_Target.Id)
                return [m_Nodes.FindIndex(p_N => p_N.Id == p_Node)];

            // A discard or branch has no value: it is found by its kind and the anchor of its condition.
            if (s_Source.Lanes.Count == 0)
            {
                var s_Condition = p_SourceAnchors.Anchors.GetValueOrDefault(s_Source.Arguments[0].Sources[0]);
                return m_Nodes.Select((p_N, i) => (p_N, i)).Where(p_P => p_P.p_N.Kind == s_Source.Kind && p_P.p_N.Opcode == s_Source.Opcode
                    && p_TargetAnchors.Anchors.GetValueOrDefault(p_P.p_N.Arguments[0].Sources[0]) == s_Condition).Select(p_P => p_P.i).ToList();
            }

            var s_Anchors = s_Source.Lanes.Select(p_L => p_SourceAnchors.Anchors.GetValueOrDefault($"{p_Node}:{p_L}")).ToList();
            return m_Nodes.Select((p_N, i) => (p_N, i)).Where(p_P => p_P.p_N.Kind == s_Source.Kind && p_P.p_N.Lanes.Count == s_Source.Lanes.Count
                && p_P.p_N.Lanes.Select(p_L => p_TargetAnchors.Anchors.GetValueOrDefault($"{p_P.p_N.Id}:{p_L}")).SequenceEqual(s_Anchors)).Select(p_P => p_P.i).ToList();
        }

        void Edit(ShaderEdit p_Edit)
        {
            if (p_Edit.Node == "output")
            {
                Output(p_Edit);
                return;
            }

            // Sources first: a literal source adds a node, which moves the indices of the targets.
            List<string>? s_Sources = null;
            if (p_Edit.Sources != null)
            {
                s_Sources = p_Edit.Sources.Select(Value).ToList()!;
                if (s_Sources.Any(p_S => p_S == null))
                    return;
            }

            var s_Targets = Counterparts(p_Edit.Node);
            if (s_Targets.Count == 0 || s_Targets.Contains(-1))
            {
                m_Problems.Add($"{p_Edit.Node} has no counterpart.");
                return;
            }

            foreach (var i in s_Targets)
            {
                var s_Node = m_Nodes[i];
                if (p_Edit.Opcode != null)
                    s_Node = s_Node with { Opcode = p_Edit.Opcode, Op = null };
                if (p_Edit.Saturate is { } s_Saturate)
                    s_Node = s_Node with { Saturate = s_Saturate };
                if (p_Edit.Channels != null)
                    s_Node = s_Node with { Channels = p_Edit.Channels };

                if (p_Edit.Pin != null)
                {
                    var k = s_Node.Arguments.ToList().FindIndex(p_A => p_A.Pin == p_Edit.Pin);
                    if (k < 0)
                    {
                        m_Problems.Add($"{p_Edit.Node} has no pin {p_Edit.Pin}, only {string.Join(", ", s_Node.Arguments.Select(p_A => p_A.Pin))}.");
                        return;
                    }

                    var s_Argument = s_Node.Arguments[k];
                    if (s_Sources != null && s_Sources.Count != s_Argument.Sources.Count)
                    {
                        m_Problems.Add($"{p_Edit.Node}.{p_Edit.Pin} reads {s_Argument.Sources.Count} lane(s), not {s_Sources.Count}.");
                        return;
                    }

                    s_Argument = s_Argument with
                    {
                        Sources = s_Sources ?? s_Argument.Sources,
                        Negate = p_Edit.Negate ?? s_Argument.Negate,
                        Absolute = p_Edit.Absolute ?? s_Argument.Absolute,
                        Register = p_Edit.Register == null ? s_Argument.Register : Register(p_Edit.Register),
                    };
                    var s_Arguments = s_Node.Arguments.ToList();
                    s_Arguments[k] = s_Argument;
                    s_Node = s_Node with { Arguments = s_Arguments };
                }

                m_Nodes[i] = s_Node;
                m_Affected = true;
            }
        }

        void Output(ShaderEdit p_Edit)
        {
            if (p_Edit.Pin == null || p_Edit.Sources is not [var s_Reference])
            {
                m_Problems.Add("An output edit names one output lane and one value.");
                return;
            }

            var s_Dot = p_Edit.Pin.LastIndexOf('.');
            var s_Register = p_Edit.Pin[..s_Dot];
            var s_Lane = p_Edit.Pin[(s_Dot + 1)..];
            if (!GraphShaderSource.SignatureLanes(m_Interface.Outputs, "o").ContainsKey(p_Edit.Pin))
            {
                m_Problems.Add($"{p_Edit.Pin} is not an output of the program.");
                return;
            }

            var s_Value = Value(s_Reference);
            if (s_Value == null)
                return;

            var s_Output = new GraphOutput(s_Register, s_Lane, s_Value, []);
            var k = m_Outputs.FindIndex(p_O => p_O.Register == s_Register && p_O.Lane == s_Lane);
            if (k < 0)
                m_Outputs.Add(s_Output);
            else
                m_Outputs[k] = s_Output;
            m_Affected = true;
        }

        /// <summary>The position of the top level statement a node runs in: itself, or the branch whose arm holds it.</summary>
        int TopLevel(int p_Index)
        {
            var s_Node = m_Nodes[p_Index];
            while (s_Node.Block != null)
            {
                var s_Branch = s_Node.Block[..s_Node.Block.LastIndexOf('.')];
                p_Index = m_Nodes.FindIndex(p_N => p_N.Id == s_Branch);
                s_Node = m_Nodes[p_Index];
            }

            return p_Index;
        }

        /// <summary>Moves the added nodes, in an order where each follows what it reads, before the first statement that reads one of them.</summary>
        void Place()
        {
            if (m_Added.Count == 0)
                return;

            var s_Added = m_Added.Select(p_N => p_N.Id).ToHashSet();
            m_Nodes.RemoveAll(p_N => s_Added.Contains(p_N.Id));

            var s_Readers = m_Nodes.Select((p_N, i) => (p_N, i)).Where(p_P => p_P.p_N.Arguments.Any(p_A => p_A.Sources.Any(p_S => s_Added.Contains(GraphShaderSource.NodeOf(p_S)))))
                .Select(p_P => TopLevel(p_P.i)).ToList();
            var s_Position = s_Readers.Count > 0 ? s_Readers.Min() : m_Nodes.Count;

            var s_Ordered = new List<GraphNode>();
            var s_Pending = m_Added.ToList();
            while (s_Pending.Count > 0)
            {
                var s_Ready = s_Pending.FirstOrDefault(p_N => p_N.Arguments.All(p_A => p_A.Sources.All(p_S =>
                    !s_Added.Contains(GraphShaderSource.NodeOf(p_S)) || s_Ordered.Any(p_O => p_O.Id == GraphShaderSource.NodeOf(p_S)))));
                if (s_Ready == null)
                {
                    m_Problems.Add($"The added nodes {string.Join(", ", s_Pending.Select(p_N => p_N.Id))} read each other in a cycle.");
                    return;
                }

                s_Ordered.Add(s_Ready);
                s_Pending.Remove(s_Ready);
            }

            m_Nodes.InsertRange(s_Position, s_Ordered);
        }

        /// <summary>Every value a node or output reads is written before it, in its block or one that encloses it.</summary>
        void Validate()
        {
            var s_Index = m_Nodes.Select((p_N, i) => (p_N.Id, i)).ToDictionary(p_P => p_P.Id, p_P => p_P.i);
            bool Visible(GraphNode p_Writer, string? p_Block)
            {
                for (var s_Block = p_Block; ; s_Block = Enclosing(s_Block))
                {
                    if (s_Block == p_Writer.Block)
                        return true;
                    if (s_Block == null)
                        return false;
                }
            }

            string? Enclosing(string p_Block)
            {
                var s_Branch = m_Nodes[s_Index[p_Block[..p_Block.LastIndexOf('.')]]];
                return s_Branch.Block;
            }

            void Check(string p_Reference, int p_Reader, string? p_Block, string p_What)
            {
                var s_Writer = m_Nodes[s_Index[GraphShaderSource.NodeOf(p_Reference)]];
                if (s_Writer.Kind is "literal" or "input" or "constant")
                    return;
                if (s_Index[s_Writer.Id] >= p_Reader || !Visible(s_Writer, p_Block))
                    m_Problems.Add($"{p_What} reads {p_Reference}, which is not written before it in its block.");
            }

            // A merge reads its sources at the ends of the arms, which the recovery placed.
            for (var i = 0; i < m_Nodes.Count; i++)
                foreach (var s_Argument in m_Nodes[i].Kind == "merge" ? [] : m_Nodes[i].Arguments)
                    foreach (var s_Source in s_Argument.Sources)
                        Check(s_Source, i, m_Nodes[i].Block, m_Nodes[i].Id);
            foreach (var s_Output in m_Outputs)
                Check(s_Output.Source, m_Nodes.Count, null, $"{s_Output.Register}.{s_Output.Lane}");
        }
    }
}
