using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Inspection;

namespace RimeLib.Shader.Generation;

/// <summary>A recovered pixel program with what names its leaves: the parameter and texture names its bindings give.</summary>
public sealed record AnchoredProgram(string Id, ShaderProgram Interface, ShaderGraph Graph, IReadOnlyList<ShaderBinding> Bindings);

/// <summary>
/// Names each value lane of a program by what it computes, so the same value can be found in another program of the
/// surface. An anchor is a hash of the value's expression over leaves that mean the same in every program: parameter and
/// texture names, literal words, constants by register, and inputs. Inputs carry generic semantics whose meaning changes
/// between variants, so an input is named after the input of the reference program it stands for: two values with equal
/// expressions apart from their inputs pair their inputs up.
/// </summary>
public sealed class ShaderGraphAnchors
{
    const string c_Lanes = "xyzw";

    static readonly HashSet<string> s_Commutative =
        ["add", "mul", "min", "max", "eq", "ne", "and", "or", "xor", "iadd", "imax", "imin", "umax", "umin", "ieq", "ine", "dp2", "dp3", "dp4"];

    /// <summary>The anchor of each value reference (node:lane) of the program.</summary>
    public IReadOnlyDictionary<string, string> Anchors { get; }

    /// <summary>The value references of each anchor, in program order.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> References { get; }

    ShaderGraphAnchors(Dictionary<string, string> p_Anchors, ShaderGraph p_Graph)
    {
        Anchors = p_Anchors;
        var s_Order = p_Graph.Nodes.Select((p_N, i) => (p_N.Id, i)).ToDictionary(p_P => p_P.Id, p_P => p_P.i);
        References = p_Anchors.GroupBy(p_P => p_P.Value)
            .ToDictionary(p_G => p_G.Key, p_G => (IReadOnlyList<string>)p_G.Select(p_P => p_P.Key).OrderBy(p_R => s_Order.GetValueOrDefault(GraphShaderSource.NodeOf(p_R))).ToList());
    }

    /// <summary>The anchors of the reference program, whose inputs name themselves.</summary>
    public static ShaderGraphAnchors Of(AnchoredProgram p_Reference) =>
        new(new Hasher(p_Reference, p_Key => p_Key).Run(), p_Reference.Graph);

    /// <summary>The anchors of a program, with its inputs named after the reference program's inputs they pair with.</summary>
    public static ShaderGraphAnchors Of(AnchoredProgram p_Program, AnchoredProgram p_Reference)
    {
        if (p_Program.Id == p_Reference.Id)
            return Of(p_Reference);

        var s_Inputs = PairInputs(p_Program, p_Reference);
        return new(new Hasher(p_Program, p_Key => s_Inputs.TryGetValue(p_Key, out var s_Name) ? s_Name : $"{p_Program.Id}:{p_Key}").Run(), p_Program.Graph);
    }

    /// <summary>
    /// Pairs the program's input lanes with the reference's. With every input left out of the expressions, the walk starts at
    /// the output lanes both programs write and at the values only one value of each program computes, where the two
    /// expressions agree. From each pair it steps into the arguments whose expressions still agree, so values that look
    /// alike apart from their inputs are told apart by where they are used. Wherever both sides read an input there, the two
    /// inputs vote for each other; each input lane takes the reference lane most of its places agree on.
    /// </summary>
    static Dictionary<string, string> PairInputs(AnchoredProgram p_Program, AnchoredProgram p_Reference)
    {
        var s_Wild = new Hasher(p_Program, _ => "*");
        var s_ReferenceWild = new Hasher(p_Reference, _ => "*");
        var s_Mine = s_Wild.Run();
        var s_Theirs = s_ReferenceWild.Run();

        var s_Pending = new Queue<(string Own, string Theirs)>();
        foreach (var s_Output in p_Program.Graph.Outputs)
            if (p_Reference.Graph.Outputs.FirstOrDefault(p_O => p_O.Register == s_Output.Register && p_O.Lane == s_Output.Lane) is { } s_Other)
                s_Pending.Enqueue((s_Output.Source, s_Other.Source));
        var s_UniqueMine = Unique(s_Mine);
        foreach (var (s_Anchor, s_Reference) in Unique(s_Theirs))
            if (s_UniqueMine.TryGetValue(s_Anchor, out var s_Own))
                s_Pending.Enqueue((s_Own, s_Reference));

        var s_Seen = new HashSet<(string, string)>();
        var s_Votes = new Dictionary<string, Dictionary<string, int>>();
        while (s_Pending.TryDequeue(out var s_Pair))
        {
            if (!s_Seen.Add(s_Pair) || s_Wild.Anchor(s_Pair.Own) != s_ReferenceWild.Anchor(s_Pair.Theirs))
                continue;

            if (s_Wild.InputKeyOf(s_Pair.Own) is { } s_OwnInput && s_ReferenceWild.InputKeyOf(s_Pair.Theirs) is { } s_TheirInput)
            {
                if (!s_Votes.TryGetValue(s_OwnInput, out var s_Counts))
                    s_Votes[s_OwnInput] = s_Counts = new Dictionary<string, int>();
                s_Counts[s_TheirInput] = s_Counts.GetValueOrDefault(s_TheirInput) + 1;
                continue;
            }

            var s_OwnChildren = s_Wild.Children(s_Pair.Own);
            var s_TheirChildren = s_ReferenceWild.Children(s_Pair.Theirs);
            if (s_OwnChildren.Count != s_TheirChildren.Count)
                continue;

            // Arguments of a commutative operation may be in either order: each takes the first unused one that agrees.
            var s_Used = new bool[s_TheirChildren.Count];
            foreach (var s_Child in s_OwnChildren)
            {
                var k = Enumerable.Range(0, s_TheirChildren.Count).FirstOrDefault(j => !s_Used[j] && s_TheirChildren[j].Group == s_Child.Group
                    && s_ReferenceWild.Anchor(s_TheirChildren[j].Reference) == s_Wild.Anchor(s_Child.Reference), -1);
                if (k < 0)
                    continue;
                s_Used[k] = true;
                s_Pending.Enqueue((s_Child.Reference, s_TheirChildren[k].Reference));
            }
        }

        return s_Votes.ToDictionary(p_P => p_P.Key, p_P => p_P.Value.MaxBy(p_C => p_C.Value).Key);
    }

    /// <summary>A texture or sampler pin, which binds a register and reads no value. Other pins may also name the input register they read.</summary>
    internal static bool IsBinding(GraphArgument p_Argument) => p_Argument.Pin is "texture" or "sampler";

    static Dictionary<string, string> Unique(Dictionary<string, string> p_Anchors) =>
        p_Anchors.GroupBy(p_P => p_P.Value).Where(p_G => p_G.Count() == 1).ToDictionary(p_G => p_G.Key, p_G => p_G.First().Key);

    /// <summary>The input key of a signature lane: its semantic, index and component, such as TEXCOORD2.1.</summary>
    internal static Dictionary<string, string> InputKeys(ShaderProgram p_Interface) =>
        GraphShaderSource.SignatureLanes(p_Interface.Inputs, "v").ToDictionary(p_P => p_P.Key, p_P =>
        {
            var s_Element = p_Interface.Inputs[p_P.Value.Element];
            return $"{s_Element.SemanticName.ToUpperInvariant()}{s_Element.SemanticIndex}.{p_P.Value.Component}";
        });

    sealed class Hasher(AnchoredProgram p_Program, Func<string, string> p_Input)
    {
        readonly Dictionary<string, GraphNode> m_ById = p_Program.Graph.Nodes.ToDictionary(p_N => p_N.Id);
        readonly Dictionary<string, string> m_InputKeys = InputKeys(p_Program.Interface);
        readonly Dictionary<string, string> m_Names = Names(p_Program.Bindings);
        readonly Dictionary<string, string> m_Memo = new();

        static Dictionary<string, string> Names(IReadOnlyList<ShaderBinding> p_Bindings)
        {
            var s_Names = new Dictionary<string, string>();
            foreach (var s_Binding in p_Bindings)
                if (s_Binding.Register != null && s_Binding.Name != null)
                    s_Names.TryAdd(s_Binding.Register, s_Binding.Name);
            return s_Names;
        }

        public Dictionary<string, string> Run()
        {
            var s_Anchors = new Dictionary<string, string>();
            foreach (var s_Node in p_Program.Graph.Nodes.Where(p_N => p_N.Kind is "operation" or "resource" or "merge" or "indexed" or "literal" or "input" or "constant"))
                foreach (var s_Lane in s_Node.Lanes)
                    s_Anchors[$"{s_Node.Id}:{s_Lane}"] = Anchor($"{s_Node.Id}:{s_Lane}");
            return s_Anchors;
        }

        string InputKey(GraphNode p_Input, string p_Lane) =>
            m_InputKeys.GetValueOrDefault($"{p_Input.Register}.{p_Lane}", $"{p_Input.Register}.{p_Lane}");

        /// <summary>The input key a value reference names when it is an input lane, else null.</summary>
        public string? InputKeyOf(string p_Reference)
        {
            var s_Node = m_ById[GraphShaderSource.NodeOf(p_Reference)];
            return s_Node.Kind == "input" ? InputKey(s_Node, GraphShaderSource.LaneOf(p_Reference)) : null;
        }

        /// <summary>
        /// The values one value lane reads, each with its group: the argument it is in, which only arguments of a
        /// commutative operation share.
        /// </summary>
        public List<(string Group, string Reference)> Children(string p_Reference)
        {
            var s_Node = m_ById[GraphShaderSource.NodeOf(p_Reference)];
            var s_Index = s_Node.Lanes.ToList().IndexOf(GraphShaderSource.LaneOf(p_Reference));
            var s_Children = new List<(string, string)>();
            switch (s_Node.Kind)
            {
                case "operation":
                {
                    var s_Dot = s_Node.Opcode is "dp2" or "dp3" or "dp4";
                    var s_Shared = s_Commutative.Contains(s_Node.Opcode!);
                    for (var k = 0; k < s_Node.Arguments.Count; k++)
                    {
                        var s_Sources = s_Node.Arguments[k].Sources;
                        if (s_Dot)
                            for (var j = 0; j < s_Sources.Count; j++)
                                s_Children.Add(($"lane{j}", s_Sources[j]));
                        else
                            s_Children.Add((s_Shared ? "argument" : $"argument{k}", s_Sources[s_Index]));
                    }

                    break;
                }
                case "resource":
                    foreach (var s_Argument in s_Node.Arguments.Where(p_A => !IsBinding(p_A)))
                        for (var j = 0; j < s_Argument.Sources.Count; j++)
                            s_Children.Add(($"{s_Argument.Pin}{j}", s_Argument.Sources[j]));
                    break;
                case "merge":
                    s_Children.Add(("condition", m_ById[s_Node.Branch!].Arguments[0].Sources[0]));
                    for (var k = 0; k < s_Node.Arguments.Count; k++)
                        s_Children.Add(($"side{k}", s_Node.Arguments[k].Sources[s_Index]));
                    break;
                case "indexed":
                    s_Children.Add(("index", s_Node.Arguments[0].Sources[0]));
                    break;
            }

            return s_Children;
        }

        public string Anchor(string p_Reference)
        {
            if (m_Memo.TryGetValue(p_Reference, out var s_Known))
                return s_Known;

            var s_Node = m_ById[GraphShaderSource.NodeOf(p_Reference)];
            var s_Lane = GraphShaderSource.LaneOf(p_Reference);
            string Child(string p_Child) => Anchor(p_Child);

            string s_Text;
            switch (s_Node.Kind)
            {
                case "literal":
                    s_Text = $"lit:{s_Node.Values![System.Math.Min(c_Lanes.IndexOf(s_Lane[0]), s_Node.Values.Count - 1)]:x8}";
                    break;
                case "input":
                {
                    s_Text = $"in:{p_Input(InputKey(s_Node, s_Lane))}";
                    break;
                }
                case "constant":
                {
                    var s_Register = $"{s_Node.Register}.{s_Lane}";
                    s_Text = m_Names.TryGetValue(s_Register, out var s_Name) ? $"par:{s_Name}" : $"cb:{s_Register}";
                    break;
                }
                case "operation":
                {
                    var s_Dot = s_Node.Opcode is "dp2" or "dp3" or "dp4";
                    var s_Index = s_Node.Lanes.ToList().IndexOf(s_Lane);
                    var s_Arguments = s_Node.Arguments.Select(p_A =>
                        (p_A.Negate ? "-" : "") + (p_A.Absolute ? "|" : "")
                        + string.Join(",", (s_Dot ? p_A.Sources : [p_A.Sources[s_Index]]).Select(Child))).ToList();
                    if (s_Commutative.Contains(s_Node.Opcode!))
                        s_Arguments.Sort(StringComparer.Ordinal);
                    s_Text = $"{s_Node.Opcode}{(s_Node.Saturate ? "_sat" : "")}#{s_Node.Result}({string.Join(";", s_Arguments)})";
                    break;
                }
                case "resource":
                {
                    var s_Index = s_Node.Lanes.ToList().IndexOf(s_Lane);
                    var s_Channel = s_Node.Channels?[s_Index] ?? c_Lanes.IndexOf(s_Lane[0]);
                    var s_Pins = s_Node.Arguments.Select(p_A => IsBinding(p_A)
                        ? $"{p_A.Pin}={m_Names.GetValueOrDefault(p_A.Register!, p_A.Register!)}"
                        : $"{p_A.Pin}={(p_A.Negate ? "-" : "")}{(p_A.Absolute ? "|" : "")}{string.Join(",", p_A.Sources.Select(Child))}");
                    s_Text = $"{s_Node.Opcode}{(s_Node.Saturate ? "_sat" : "")}.{s_Channel}({string.Join(";", s_Pins)};{string.Join(",", s_Node.Offsets ?? [])})";
                    break;
                }
                case "merge":
                {
                    var s_Index = s_Node.Lanes.ToList().IndexOf(s_Lane);
                    var s_Branch = m_ById[s_Node.Branch!];
                    s_Text = $"merge({s_Branch.Opcode};{Child(s_Branch.Arguments[0].Sources[0])};"
                        + $"{string.Join(";", s_Node.Arguments.Select(p_A => Child(p_A.Sources[s_Index])))})";
                    break;
                }
                case "indexed":
                {
                    var s_Indexing = s_Node.Indexing!;
                    s_Text = $"indexed({s_Indexing.File}{s_Indexing.Buffer};{s_Indexing.Base};{Child(s_Node.Arguments[0].Sources[0])}).{s_Lane}";
                    break;
                }
                default:
                    s_Text = $"{s_Node.Kind}:{p_Program.Id}:{p_Reference}";
                    break;
            }

            var s_Hash = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(s_Text)))[..20].ToLowerInvariant();
            m_Memo[p_Reference] = s_Hash;
            return s_Hash;
        }
    }
}
