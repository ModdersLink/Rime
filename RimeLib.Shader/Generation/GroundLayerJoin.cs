using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using RimeLib.Shader.Inspection;

namespace RimeLib.Shader.Generation;

/// <summary>
/// Joins pixel programs that draw a few layers of the ground into one that draws all of them. A program of two layers
/// gives the lower one a weight, so with that weight the values of any other program can take the place of the lower layer.
/// </summary>
public static class GroundLayerJoin
{
    const string c_Mask = "worldToMask0UvTransform";
    const string c_MaskMap = "maskMap";

    /// <summary>The constant buffer with the values.</summary>
    const int c_Values = 1;

    /// <summary>The program of <paramref name="p_Ground"/> with the layer on top that <paramref name="p_Upper"/> draws over <paramref name="p_Lower"/>.</summary>
    /// <param name="p_Mask">The number of the layer's mask in the joined program.</param>
    public static AnchoredProgram Add(AnchoredProgram p_Ground, AnchoredProgram p_Upper, AnchoredProgram p_Lower, int p_Mask)
    {
        var s_Bindings = p_Ground.Bindings.ToList();
        var s_Registers = new Dictionary<string, string>();
        foreach (var s_Binding in p_Upper.Bindings.Where(p_B => p_B is { Name: not null, Register: not null }))
        {
            var s_Name = s_Binding.Name == c_Mask ? $"worldToMask{p_Mask}UvTransform" : s_Binding.Name;
            var s_Held = s_Bindings.Find(p_B => p_B.Name == s_Name && p_B.Register != null);
            if (s_Held == null)
            {
                var s_IsValue = s_Binding.Kind == "externalValue";
                var s_Slot = s_Bindings.Where(p_B => p_B.Name != null && p_B.Kind == "externalValue" == s_IsValue).Max(p_B => p_B.Slot) + 1;
                // The engine numbers the values from 1.
                s_Held = s_Binding with { Name = s_Name, Slot = s_Slot, Register = s_IsValue ? $"cb{c_Values}[{s_Slot - 1}].xyzw" : $"t{s_Slot}", Evidence = "added" };
                s_Bindings.Add(s_Held);
            }

            s_Registers[Register(s_Binding)] = Register(s_Held);
        }

        var s_Prefix = $"layer{p_Mask}_";
        var s_Upper = Moved(p_Upper.Graph, s_Registers, s_Prefix);
        var s_Lower = Moved(p_Lower.Graph, p_Lower.Bindings.Where(p_B => p_B is { Name: not null, Register: not null })
            .ToDictionary(Register, p_B => Register(s_Bindings.Find(p_H => p_H.Name == p_B.Name && p_H.Register != null)!)), "lowest_");

        // Each value that the upper program blends becomes itself + weight * (the value of the ground - the value of the lower layer).
        var s_Weight = s_Prefix + Weight(p_Upper, p_Lower);
        var s_Blended = Blended(s_Upper);
        var s_Lanes = Enumerable.Range(0, s_Blended.Count).Select(i => $"l{i}").ToList();
        GraphNode Operation(string p_Name, string p_Opcode, params GraphArgument[] p_Arguments) => new(s_Prefix + p_Name, "operation", s_Lanes, p_Arguments, Opcode: p_Opcode);
        GraphNode[] s_Blend =
        [
            Operation("difference", "add", new("a", 0, Blended(p_Ground.Graph), false, false), new("b", 0, Blended(s_Lower), true, false)),
            Operation("blend", "mad", new("a", 0, s_Lanes.Select(_ => s_Weight).ToList(), false, false),
                new("b", 0, s_Lanes.Select(p_L => $"{s_Prefix}difference:{p_L}").ToList(), false, false), new("c", 0, s_Blended, false, false)),
        ];

        var s_New = s_Blended.Zip(s_Lanes).ToDictionary(p_P => p_P.First, p_P => $"{s_Prefix}blend:{p_P.Second}");
        string New(string p_Reference) => s_New.GetValueOrDefault(p_Reference, p_Reference);

        // What reads a blended value, also through others, comes after the blend.
        var s_Before = p_Ground.Graph.Nodes.Concat(s_Lower.Nodes).ToList();
        var s_After = new List<GraphNode>();
        var s_Late = s_Blend.Select(p_N => p_N.Id).ToHashSet();
        foreach (var s_Node in s_Upper.Nodes.Select(p_N => p_N with { Arguments = p_N.Arguments.Select(p_A => p_A with { Sources = p_A.Sources.Select(New).ToList() }).ToList() }))
        {
            var s_IsLate = s_Node.Arguments.SelectMany(p_A => p_A.Sources).Any(p_S => s_Late.Contains(GraphShaderSource.NodeOf(p_S)));
            if (s_IsLate)
                s_Late.Add(s_Node.Id);
            (s_IsLate ? s_After : s_Before).Add(s_Node);
        }

        var s_Graph = p_Ground.Graph with
        {
            // The programs share their inputs and constants.
            Nodes = s_Before.Concat(s_Blend).Concat(s_After).GroupBy(p_N => p_N.Id).Select(p_G => p_G.First() with { Lanes = p_G.SelectMany(p_N => p_N.Lanes).Distinct().ToList() }).ToList(),
            Outputs = s_Upper.Outputs.Select(p_O => p_O with { Source = New(p_O.Source) }).ToList(),
            Declarations = Merged(p_Ground.Graph.Declarations, s_Upper.Declarations, s_Bindings.Count(p_B => p_B.Kind == "externalValue")),
        };
        return new AnchoredProgram($"{p_Ground.Id}+{p_Upper.Id}", p_Ground.Interface, WithoutRepeats(p_Ground with { Graph = s_Graph, Bindings = s_Bindings }), s_Bindings);
    }

    /// <summary>The program where its layer covers the ground.</summary>
    public static AnchoredProgram Covering(AnchoredProgram p_Program)
    {
        var s_MaskMap = Register(p_Program.Bindings.First(p_B => p_B.Name == c_MaskMap));
        var s_One = Enumerable.Repeat(BitConverter.SingleToUInt32Bits(1), 4).ToList();
        var s_Graph = p_Program.Graph with
        {
            Nodes = p_Program.Graph.Nodes.Select(p_N => p_N.Arguments.Any(p_A => p_A.Pin == "texture" && p_A.Register == s_MaskMap)
                ? new GraphNode(p_N.Id, "literal", ["x", "y", "z", "w"], [], Values: s_One) : p_N).ToList(),
        };
        return p_Program with { Id = p_Program.Id + "+", Graph = WithoutRepeats(p_Program with { Graph = s_Graph }) };
    }

    /// <summary>What two programs declare, with a buffer of p_Values values.</summary>
    static GraphDeclarations Merged(GraphDeclarations p_A, GraphDeclarations p_B, int p_Values) => p_A with
    {
        Inputs = p_A.Inputs.Concat(p_B.Inputs).GroupBy(p_I => p_I.Register).Select(p_G => p_G.First() with { Mask = p_G.Aggregate(0, (p_M, p_I) => p_M | p_I.Mask) }).ToList(),
        Textures = p_A.Textures.Concat(p_B.Textures).DistinctBy(p_T => p_T.Slot).OrderBy(p_T => p_T.Slot).ToList(),
        Samplers = p_A.Samplers.Concat(p_B.Samplers).DistinctBy(p_S => p_S.Slot).OrderBy(p_S => p_S.Slot).ToList(),
        ConstantBuffers = p_A.ConstantBuffers.Concat(p_B.ConstantBuffers).GroupBy(p_C => p_C.Slot)
            .Select(p_G => new ConstantBufferDeclaration(p_G.Key, p_G.Key == c_Values ? p_Values : p_G.Max(p_C => p_C.Size))).ToList(),
    };

    /// <summary>The part of a pixel that the upper program leaves for the lower layer: what it multiplies the color of that layer with.</summary>
    static string Weight(AnchoredProgram p_Upper, AnchoredProgram p_Lower)
    {
        var s_Anchors = ShaderGraphAnchors.Of(p_Lower).Anchors;
        var s_References = ShaderGraphAnchors.Of(p_Upper, p_Lower).References;
        var s_Color = Blended(p_Lower.Graph).Take(3).SelectMany(p_C => s_References.GetValueOrDefault(s_Anchors[p_C], [])).ToHashSet();
        var s_Weights = p_Upper.Graph.Nodes.Where(p_N => p_N.Opcode is "mul" or "mad")
            .SelectMany(p_N => new[] { (Color: 0, Weight: 1), (Color: 1, Weight: 0) }.Where(p_P => p_N.Arguments[p_P.Color].Sources.All(s_Color.Contains)).SelectMany(p_P => p_N.Arguments[p_P.Weight].Sources))
            .Distinct().ToList();
        return s_Weights is [var s_Weight] ? s_Weight : throw new InvalidOperationException($"Ground program {p_Upper.Id[..8]} does not blend the color of {p_Lower.Id[..8]}.");
    }

    static string Register(ShaderBinding p_Binding) => p_Binding.Register!.Split('.')[0];

    /// <summary>The values that a ground program blends its layers into: color, normal and smoothness.</summary>
    static IReadOnlyList<string> Blended(ShaderGraph p_Graph)
    {
        var s_Nodes = p_Graph.Nodes.ToDictionary(p_N => p_N.Id);

        GraphNode NodeOf(string p_Reference) => s_Nodes[GraphShaderSource.NodeOf(p_Reference)];

        string Read(string p_Reference)
        {
            var s_Node = NodeOf(p_Reference);
            return s_Node.Arguments[0].Sources[s_Node.Lanes.ToList().IndexOf(GraphShaderSource.LaneOf(p_Reference))];
        }

        string Moved(string p_Reference)
        {
            while (NodeOf(p_Reference) is { Opcode: "mov", Saturate: false, Arguments: [{ Negate: false, Absolute: false }] })
                p_Reference = Read(p_Reference);
            return p_Reference;
        }

        string Output(string p_Register, string p_Lane) => Moved(p_Graph.Outputs.First(p_O => p_O.Register == p_Register && p_O.Lane == p_Lane).Source);

        // The G-buffer holds the square root of the color.
        var s_Color = new[] { "x", "y", "z", "w" }.Select(p_L => Output("o1", p_L)).Select(p_R => NodeOf(p_R).Opcode == "sqrt" ? Moved(Read(p_R)) : p_R);

        // The normal is the vector whose length the program divides by.
        var s_Seen = new HashSet<string>();
        var s_Open = new Queue<string>([Output("o0", "x")]);
        while (s_Open.TryDequeue(out var s_Reference))
        {
            var s_Node = NodeOf(s_Reference);
            if (!s_Seen.Add(s_Node.Id))
                continue;
            if (s_Node.Opcode == "rsq" && NodeOf(s_Node.Arguments[0].Sources[0]) is { Opcode: "dp3" } s_Length)
                return [.. s_Color, .. s_Length.Arguments[0].Sources, Output("o0", "w")];
            foreach (var s_Source in s_Node.Arguments.SelectMany(p_A => p_A.Sources))
                s_Open.Enqueue(s_Source);
        }

        throw new InvalidOperationException("The ground program has no normal.");
    }

    /// <summary>The graph with its nodes under other names, and what it reads from the registers in others.</summary>
    static ShaderGraph Moved(ShaderGraph p_Graph, IReadOnlyDictionary<string, string> p_Registers, string p_Prefix)
    {
        string Register(string p_Register) => p_Registers.GetValueOrDefault(p_Register, p_Register);

        var s_Ids = p_Graph.Nodes.ToDictionary(p_N => p_N.Id, p_N => p_N.Kind switch
        {
            "constant" => Register(p_N.Register!),
            "input" => p_N.Id,
            _ => p_Prefix + p_N.Id,
        });
        string Reference(string p_Reference) => $"{s_Ids[GraphShaderSource.NodeOf(p_Reference)]}:{GraphShaderSource.LaneOf(p_Reference)}";

        return p_Graph with
        {
            Nodes = p_Graph.Nodes.Select(p_N => p_N with
            {
                Id = s_Ids[p_N.Id],
                Register = p_N.Kind == "constant" ? s_Ids[p_N.Id] : p_N.Register,
                Block = p_N.Block == null ? null : p_Prefix + p_N.Block,
                Branch = p_N.Branch == null ? null : p_Prefix + p_N.Branch,
                Arguments = p_N.Arguments.Select(p_A => p_A with { Sources = p_A.Sources.Select(Reference).ToList(), Register = p_A.Register == null ? null : Register(p_A.Register) }).ToList(),
            }).ToList(),
            Outputs = p_Graph.Outputs.Select(p_O => p_O with { Source = Reference(p_O.Source) }).ToList(),
            Declarations = p_Graph.Declarations with
            {
                Textures = p_Graph.Declarations.Textures.Select(p_T => p_T with { Slot = int.Parse(Register($"t{p_T.Slot}")[1..], CultureInfo.InvariantCulture) }).ToList(),
            },
        };
    }

    /// <summary>The graph without values that an earlier node computes, and without nodes that no output reads.</summary>
    static ShaderGraph WithoutRepeats(AnchoredProgram p_Program)
    {
        var s_Graph = p_Program.Graph;
        var s_Anchors = ShaderGraphAnchors.Of(p_Program).Anchors;
        var s_Always = s_Graph.Nodes.Where(p_N => p_N.Block == null).Select(p_N => p_N.Id).ToHashSet();
        var s_First = new Dictionary<string, string>();
        var s_Nodes = new List<GraphNode>();

        string First(string p_Reference) => s_Anchors.TryGetValue(p_Reference, out var s_Anchor) ? s_First.GetValueOrDefault(s_Anchor, p_Reference) : p_Reference;

        foreach (var s_Node in s_Graph.Nodes)
        {
            s_Nodes.Add(s_Node with { Arguments = s_Node.Arguments.Select(p_A => p_A with { Sources = p_A.Sources.Select(First).ToList() }).ToList() });
            if (!s_Always.Contains(s_Node.Id))
                continue;
            foreach (var s_Reference in s_Node.Lanes.Select(p_L => $"{s_Node.Id}:{p_L}"))
                if (s_Anchors.TryGetValue(s_Reference, out var s_Anchor))
                    s_First.TryAdd(s_Anchor, s_Reference);
        }

        var s_Outputs = s_Graph.Outputs.Select(p_O => p_O with { Source = First(p_O.Source) }).ToList();
        var s_ById = s_Nodes.ToDictionary(p_N => p_N.Id);
        var s_Read = new HashSet<string>();
        var s_Open = new Stack<string>(s_Outputs.Select(p_O => GraphShaderSource.NodeOf(p_O.Source)).Concat(s_Graph.SideEffects));
        while (s_Open.TryPop(out var s_Id))
        {
            if (!s_Read.Add(s_Id))
                continue;
            var s_Node = s_ById[s_Id];
            foreach (var s_Source in s_Node.Arguments.SelectMany(p_A => p_A.Sources))
                s_Open.Push(GraphShaderSource.NodeOf(s_Source));
            if (s_Node.Block is { } s_Block)
                s_Open.Push(s_Block[..s_Block.LastIndexOf('.')]);
            if (s_Node.Branch is { } s_Branch)
                s_Open.Push(s_Branch);
        }

        return s_Graph with { Nodes = s_Nodes.Where(p_N => s_Read.Contains(p_N.Id)).ToList(), Outputs = s_Outputs };
    }
}
