using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Serialization;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Frostbite2_0;
using RimeLib.Shader.Generation;
using RimeLib.Shader.Inspection;
using ShaderProgram = RimeLib.Shader.Compilation.ShaderProgram;
using ShaderLightingModel = Rime.Serialization.Frostbite2013_2.ShaderLightingModel;

namespace RimeLib.Shader.Frostbite2013_2;

/// <summary>
/// A Frostbite 2013.2 g-buffer pixel shader rewritten to be drawn with a Frostbite 2 shader's vertex shader and to write
/// Frostbite 2's g-buffer. Each interpolator lane it reads is taken from the target's interpolator that holds the same
/// value: both vertex shaders are run on the same vertex, with the engine's constants by name, and the lanes compared.
/// A lane the target does not pass and the source's vertex shader copies from the vertex is passed besides.
/// </summary>
internal static class PixelShaderTranslation
{
    private static readonly IContainerTypeResolver s_Types = GameTypes.Default(EngineType.Frostbite2013_2);

    private const int c_Seeds = 4;
    private const string c_Lanes = "xyzw";

    // D3D_NAME values of what the rasterizer gives a pixel shader by itself.
    private const int c_PrimitiveId = 7, c_IsFrontFace = 9, c_SampleIndex = 10;

    // The vertex elements the target's vertex shader reads for itself: another value passed in their place would not
    // be what the mesh holds there.
    private static readonly HashSet<string> s_TargetOwn =
        ["BoneIndices", "Normal", "Tangent", "Binormal", "BinormalSign", "VisInfo", "RadiosityTexCoord", "InstanceUserData0", "InstanceUserData1"];

    // The deferred passes of both engines read the g-buffer alike but for the smoothness: a specular power of
    // 2^(12s + 1) here, 2^(10s + 1) in Frostbite 2. The specular is taken as it is.
    private static readonly string s_Smoothness = Literal(12f / 10f);

    // Each solution is translated with many others.
    private static readonly ConditionalWeakTable<ShaderSolutionPixel, AnchoredProgram> s_Programs = new();
    private static readonly ConditionalWeakTable<ShaderSolutionPixel, Tuple<VertexRun?, string?>> s_Vertices = new();

    private static AnchoredProgram ProgramOf(ShaderSolutionPixel p_Pixel) => s_Programs.GetValue(p_Pixel, p_P => PixelGraphEdit.Recover(p_P.Bytecode));

    private static VertexRun? VertexOf(ShaderSolutionPixel p_Pixel, out string? p_Failure)
    {
        (var s_Run, p_Failure) = s_Vertices.GetValue(p_Pixel, p_P => Tuple.Create(Run(p_P.Vertex!, p_P.VertexInputs, out var s_Failure), s_Failure));
        return s_Run;
    }

    /// <summary>Whether the pixel shader writes the g-buffer: its four targets, or two or three of them with the normal packed in the first,
    /// cut out by its texture. One that writes those without cutting out may be a decal, blended by its alpha.</summary>
    public static bool WritesGBuffer(ShaderSolutionPixel p_Pixel) =>
        p_Pixel.Outputs == 4 || p_Pixel.Outputs is 2 or 3 && ProgramOf(p_Pixel).Graph is var s_Graph
            && s_Graph.Nodes.Any(p_N => p_N.Opcode is "discard_z" or "discard_nz") && Normal(s_Graph) != null;

    /// <summary>The source's g-buffer pixel shader for the target's solution, or null with the reason it does not translate.</summary>
    public static TranslatedPixelShader? Translate(ShaderSolutionPixel p_Source, ShaderSolutionPixel p_Target, out string? p_Failure)
    {
        if (p_Source.Vertex == null || p_Target.Vertex == null)
        {
            p_Failure = "a solution has no vertex shader";
            return null;
        }

        var s_SourceVertex = VertexOf(p_Source, out p_Failure);
        var s_TargetVertex = s_SourceVertex == null ? null : VertexOf(p_Target, out p_Failure);
        if (s_SourceVertex == null || s_TargetVertex == null)
            return null;

        var s_Program = OffWithoutMovie(ProgramOf(p_Source));
        var s_Target = ProgramOf(p_Target);
        var s_Rebound = Rebind(s_Program, s_SourceVertex, s_Target.Interface, s_Target.Graph.Declarations, s_TargetVertex, out var s_Passed, out p_Failure);
        if (s_Rebound == null || Lighting(s_Rebound, s_Target, out var s_Textures, out var s_Samplers, out p_Failure) is not { } s_Lit)
            return null;

        var s_Scaled = Scale(s_Lit, out p_Failure);
        var s_Bytecode = s_Scaled == null ? null : PixelGraphEdit.Compile(s_Scaled, out p_Failure);
        return s_Bytecode == null ? null : new TranslatedPixelShader(s_Bytecode, s_Passed, s_Textures!, s_Samplers!);
    }

    /// <summary>
    /// The program reading the target's interpolators, and the ones passed besides, or null with the reason a lane it
    /// reads is in neither.
    /// </summary>
    private static AnchoredProgram? Rebind(AnchoredProgram p_Program, VertexRun p_Source, ShaderProgram p_Target, GraphDeclarations p_TargetDeclarations,
        VertexRun p_TargetVertex, out List<PassedInterpolator> p_Passed, out string? p_Failure)
    {
        p_Passed = [];
        var s_Graph = p_Program.Graph;
        if (s_Graph.Nodes.FirstOrDefault(p_N => p_N.Indexing?.File == "v") is { } s_Indexed)
        {
            p_Failure = $"{s_Indexed.Id} reads an interpolator by index";
            return null;
        }

        var s_SourceLanes = GraphShaderSource.SignatureLanes(p_Program.Interface.Inputs, "v");
        var s_TargetLanes = GraphShaderSource.SignatureLanes(p_Target.Inputs, "v").Select(p_L => (Register: p_L.Key, Key: Key(p_Target.Inputs[p_L.Value.Element], p_L.Value.Component),
            Element: p_Target.Inputs[p_L.Value.Element])).ToList();
        var s_Inputs = s_Graph.Nodes.Where(p_N => p_N.Kind == "input").Select(p_N => p_N.Id).ToHashSet();
        var s_Read = s_Graph.Nodes.SelectMany(p_N => p_N.Arguments).SelectMany(p_A => p_A.Sources).Concat(s_Graph.Outputs.Select(p_O => p_O.Source))
            .Where(p_R => s_Inputs.Contains(GraphShaderSource.NodeOf(p_R))).Distinct().Order(StringComparer.Ordinal).ToList();

        var s_Moved = new Dictionary<string, string>();
        var s_PassedLanes = new Dictionary<ShaderSignatureElement, VertexValue?[]>();
        var s_Generated = new HashSet<ShaderSignatureElement>();
        foreach (var s_Reference in s_Read)
        {
            var s_Register = $"{GraphShaderSource.NodeOf(s_Reference)}.{GraphShaderSource.LaneOf(s_Reference)}";
            if (!s_SourceLanes.TryGetValue(s_Register, out var s_Place))
            {
                p_Failure = $"{s_Register} is not in the input signature";
                return null;
            }

            var s_Element = p_Program.Interface.Inputs[s_Place.Element];
            var s_Key = Key(s_Element, s_Place.Component);
            string? s_Found;
            if (s_Element.SystemValue != 0)
                s_Found = s_TargetLanes.FirstOrDefault(p_L => p_L.Key == s_Key).Register;
            else if (p_Source.Outputs.TryGetValue(s_Key, out var s_Values))
                s_Found = s_TargetLanes.Where(p_L => p_L.Element.SystemValue == 0 && p_TargetVertex.Outputs.TryGetValue(p_L.Key, out var s_Other) && Same(s_Values, s_Other))
                    .OrderBy(p_L => p_L.Key == s_Key ? 0 : 1).FirstOrDefault().Register;
            else
            {
                p_Failure = $"its vertex shader does not write {s_Key}";
                return null;
            }

            if (s_Found != null)
            {
                s_Moved[s_Reference] = s_Found.Replace('.', ':');
                continue;
            }

            // The rasterizer gives these to any pixel shader that declares them; no vertex shader passes them.
            if (s_Element.SystemValue is c_PrimitiveId or c_IsFrontFace or c_SampleIndex)
            {
                s_Generated.Add(s_Element);
                continue;
            }

            var s_Value = p_Source.Copied(s_Key);
            if (s_Value != null && Unpassed(s_Value) is { } s_Literal)
            {
                s_Moved[s_Reference] = $"unpassed_{s_Literal:x8}:x";
                continue;
            }

            if (s_Value == null || s_TargetOwn.Contains(s_Value.Usage))
            {
                p_Failure = $"it reads {s_Key}, which the target's vertex shader does not pass";
                return null;
            }

            if (!s_PassedLanes.TryGetValue(s_Element, out var s_Lanes))
                s_PassedLanes[s_Element] = s_Lanes = new VertexValue?[4];
            s_Lanes[c_Lanes.IndexOf(GraphShaderSource.LaneOf(s_Reference)[0])] = s_Value;
        }

        // A value passed besides goes in the interpolator after the target's last.
        var s_Index = p_Target.Inputs.Concat(p_TargetVertex.Interface.Outputs).Where(p_E => p_E.SystemValue == 0).Select(p_E => p_E.SemanticIndex).DefaultIfEmpty(-1).Max() + 1;
        var s_Next = p_Target.Inputs.Select(p_E => p_E.Register).DefaultIfEmpty(-1).Max() + 1;
        var s_Elements = p_Target.Inputs.ToList();
        var s_Interpolation = p_TargetDeclarations.Inputs.ToList();
        foreach (var (s_Element, s_Values) in s_PassedLanes.OrderBy(p_P => p_P.Key.Register))
        {
            var s_Passed = new PassedInterpolator(s_Index++, s_Next++, s_Values);
            p_Passed.Add(s_Passed);
            s_Elements.Add(new ShaderSignatureElement("TEXCOORD", s_Passed.Index, s_Passed.Register, s_Element.Mask, s_Element.UsedMask, 0));
            s_Interpolation.Add(new InputDeclaration(s_Passed.Register, s_Element.Mask, 2));
            foreach (var s_Reference in s_Read.Where(p_R => GraphShaderSource.NodeOf(p_R) == $"v{s_Element.Register}" && !s_Moved.ContainsKey(p_R)))
                s_Moved[s_Reference] = $"v{s_Passed.Register}:{GraphShaderSource.LaneOf(s_Reference)}";
        }

        // A value of the rasterizer the target's pixel shader does not declare is declared after the others.
        foreach (var s_Element in s_Generated.OrderBy(p_E => p_E.Register))
        {
            var s_Register = s_Next++;
            s_Elements.Add(s_Element with { Register = s_Register });
            foreach (var s_Reference in s_Read.Where(p_R => GraphShaderSource.NodeOf(p_R) == $"v{s_Element.Register}" && !s_Moved.ContainsKey(p_R)))
                s_Moved[s_Reference] = $"v{s_Register}:{GraphShaderSource.LaneOf(s_Reference)}";
        }

        string Move(string p_Reference) => s_Moved.GetValueOrDefault(p_Reference, p_Reference);
        var s_Nodes = s_Moved.Values.Select(GraphShaderSource.NodeOf).Distinct().Order(StringComparer.Ordinal)
            .Select(p_R => p_R.StartsWith("unpassed_", StringComparison.Ordinal)
                ? new GraphNode(p_R, "literal", ["x"], [], Values: [uint.Parse(p_R["unpassed_".Length..], NumberStyles.HexNumber)])
                : new GraphNode(p_R, "input", ["x", "y", "z", "w"], [], Register: p_R))
            .Concat(s_Graph.Nodes.Where(p_N => p_N.Kind != "input").Select(p_N => p_N with
            {
                Arguments = p_N.Arguments.Select(p_A => p_A with { Sources = p_A.Sources.Select(Move).ToList() }).ToList(),
            })).ToList();

        p_Failure = null;
        return p_Program with
        {
            Interface = p_Target with { Inputs = s_Elements },
            Graph = s_Graph with
            {
                Nodes = s_Nodes,
                Outputs = s_Graph.Outputs.Select(p_O => p_O with { Source = Move(p_O.Source) }).ToList(),
                Groups = [],
                Declarations = s_Graph.Declarations with { Inputs = s_Interpolation },
            },
        };
    }

    /// <summary>
    /// The program writing the target's own third and fourth g-buffer targets from the source's normal: the light the
    /// target's shader reads, of a light probe or a lightmap, as the target's lighting decodes it. The target's lightmaps
    /// move to slots the source does not use, after the source's samplers.
    /// </summary>
    private static AnchoredProgram? Lighting(AnchoredProgram p_Program, AnchoredProgram p_Target, out IReadOnlyDictionary<int, int>? p_Textures,
        out IReadOnlyDictionary<int, int>? p_Samplers, out string? p_Failure)
    {
        p_Textures = p_Samplers = null;
        var s_Graph = p_Program.Graph;
        var s_Target = p_Target.Graph;
        if (Normal(s_Graph) is not { } s_Normal || Normal(s_Target) is not { } s_TargetNormal)
        {
            p_Failure = "it does not write the normal as the target does";
            return null;
        }

        var s_TargetById = s_Target.Nodes.ToDictionary(p_N => p_N.Id);
        var s_Lit = s_Target.Outputs.Where(p_O => p_O.Register is "o2" or "o3").ToList();
        var s_Taken = new HashSet<string>();
        var s_Pending = new Stack<string>(s_Lit.Select(p_O => GraphShaderSource.NodeOf(p_O.Source)));
        var s_Replaced = s_TargetNormal.Zip(s_Normal).ToDictionary(p_P => p_P.First, p_P => p_P.Second);
        while (s_Pending.TryPop(out var s_Id))
        {
            var s_Node = s_TargetById[s_Id];
            if (!s_Taken.Add(s_Id))
                continue;
            if (s_Node.Kind is not ("operation" or "resource" or "literal" or "input" or "constant" or "indexed") || s_Node.Block != null)
            {
                p_Failure = $"the target computes its lighting in {s_Node.Kind} {s_Id}";
                return null;
            }

            foreach (var s_Source in s_Node.Arguments.SelectMany(p_A => p_A.Sources).Where(p_S => !s_Replaced.ContainsKey(p_S)))
                s_Pending.Push(GraphShaderSource.NodeOf(s_Source));
        }

        // Taken: the source's textures and the engine's that are not lightmaps.
        var s_TargetTextures = p_Target.Interface.Resources.Where(p_R => p_R.Kind == ShaderResourceKind.Texture).ToList();
        var s_Read = s_Taken.Select(p_Id => s_TargetById[p_Id]).SelectMany(p_N => p_N.Arguments).Where(p_A => p_A.Pin == "texture").Select(p_A => int.Parse(p_A.Register![1..]))
            .Distinct().Order().ToList();
        if (s_Read.Select(p_R => s_TargetTextures.First(p_T => p_T.Register == p_R)).FirstOrDefault(p_T => !IsLightmap(p_T)) is { } s_Material)
        {
            p_Failure = $"the target's lighting reads {s_Material.Name}";
            return null;
        }

        var s_Used = s_Graph.Declarations.Textures.Select(p_T => p_T.Slot)
            .Concat(s_TargetTextures.Where(p_T => !IsLightmap(p_T) && p_T.Name?.StartsWith("texture_", StringComparison.Ordinal) != true).Select(p_T => p_T.Register)).ToHashSet();
        var s_Textures = new Dictionary<int, int>();
        foreach (var s_Map in s_Read)
        {
            var s_Slot = s_Map;
            while (!s_Used.Add(s_Slot))
                s_Slot++;
            s_Textures[s_Map] = s_Slot;
        }

        var s_Sampler = s_Graph.Declarations.Samplers.Select(p_S => p_S.Slot).DefaultIfEmpty(-1).Max() + 1;
        var s_Samplers = s_Taken.Select(p_Id => s_TargetById[p_Id]).SelectMany(p_N => p_N.Arguments).Where(p_A => p_A.Pin == "sampler")
            .Select(p_A => int.Parse(p_A.Register![1..])).Distinct().ToDictionary(p_S => p_S, _ => s_Sampler);

        // The target's buffers are read as the target has them: the source has to bind the same there, or none.
        foreach (var s_Slot in s_Taken.Select(p_Id => s_TargetById[p_Id]).Where(p_N => p_N.Kind is "constant" or "indexed").Select(p_N => BufferOf(p_N)).Distinct())
        {
            var s_Theirs = Variables(p_Target.Interface, s_Slot);
            var s_Ours = Variables(p_Program.Interface, s_Slot);
            if (s_Ours != null && s_Theirs != null && !s_Theirs.All(p_V => s_Ours.Contains(p_V)))
            {
                p_Failure = $"the source binds another buffer than the target's lighting reads at cb{s_Slot}";
                return null;
            }
        }

        // Inputs are the target's already, and a constant is the same register in both: those keep their node.
        var s_Ids = s_Graph.Nodes.Select(p_N => p_N.Id).ToHashSet();
        string Imported(string p_Id) => s_TargetById[p_Id].Kind is "input" or "constant" ? p_Id : $"target_{p_Id}";
        string Reference(string p_Reference) => s_Replaced.TryGetValue(p_Reference, out var s_Normal)
            ? s_Normal
            : $"{Imported(GraphShaderSource.NodeOf(p_Reference))}:{GraphShaderSource.LaneOf(p_Reference)}";
        GraphArgument Moved(GraphArgument p_Argument) => p_Argument.Pin switch
        {
            "texture" => p_Argument with { Register = $"t{s_Textures[int.Parse(p_Argument.Register![1..])]}" },
            "sampler" => p_Argument with { Register = $"s{s_Samplers[int.Parse(p_Argument.Register![1..])]}" },
            _ => p_Argument with { Sources = p_Argument.Sources.Select(Reference).ToList() },
        };

        var s_Imported = s_Target.Nodes.Where(p_N => s_Taken.Contains(p_N.Id) && !s_Ids.Contains(Imported(p_N.Id)))
            .Select(p_N => p_N with { Id = Imported(p_N.Id), Arguments = p_N.Arguments.Select(Moved).ToList() }).ToList();
        var s_Declarations = s_Graph.Declarations with
        {
            Textures = s_Graph.Declarations.Textures.Concat(s_Textures.Select(p_M => s_Target.Declarations.Textures.First(p_T => p_T.Slot == p_M.Key) with { Slot = p_M.Value })).ToList(),
            Samplers = s_Samplers.Count == 0 ? s_Graph.Declarations.Samplers
                : [.. s_Graph.Declarations.Samplers, s_Target.Declarations.Samplers.First(p_S => p_S.Slot == s_Samplers.Keys.First()) with { Slot = s_Sampler }],
            ConstantBuffers = s_Graph.Declarations.ConstantBuffers.Concat(s_Target.Declarations.ConstantBuffers).GroupBy(p_B => p_B.Slot)
                .Select(p_G => new ConstantBufferDeclaration(p_G.Key, p_G.Max(p_B => p_B.Size))).OrderBy(p_B => p_B.Slot).ToList(),
        };

        var s_Model = LightingModel(s_Graph);
        var s_LitOutputs = s_Lit.Select(p_O => p_O with
        {
            Source = s_Model != null && p_O is { Register: "o2", Lane: "w" } ? $"{s_Model.Id}:x" : Reference(p_O.Source),
        });

        p_Textures = s_Textures;
        p_Samplers = s_Samplers;
        p_Failure = null;
        return p_Program with
        {
            Graph = s_Graph with
            {
                Nodes = [.. s_Graph.Nodes, .. s_Imported, .. s_Model == null ? Array.Empty<GraphNode>() : [s_Model]],
                Outputs = [.. s_Graph.Outputs.Where(p_O => p_O.Register is not ("o2" or "o3")), .. s_LitOutputs],
                Declarations = s_Declarations,
            },
        };
    }

    /// <summary>
    /// The lighting model the source writes to its third target's w as a byte, as Frostbite 2's literal, null where it
    /// computes it or Frostbite 2 has no model of that name. Both engines' deferred passes shade by that byte: the
    /// material's own model, not its stand-in's, is the one its colour and specular are authored for.
    /// </summary>
    private static GraphNode? LightingModel(ShaderGraph p_Graph)
    {
        var s_ById = p_Graph.Nodes.ToDictionary(p_N => p_N.Id);
        if (p_Graph.Outputs.FirstOrDefault(p_O => p_O is { Register: "o2", Lane: "w" }) is not { } s_Output || Moved(s_ById, s_Output.Source) is not { } s_Word)
            return null;

        var s_Byte = F(s_Word) * 255f;
        var s_Number = (int)MathF.Round(s_Byte);
        var s_Model = s_Types.InGame((ShaderLightingModel)s_Number);
        if (MathF.Abs(s_Byte - s_Number) > 0.02f || !Enum.IsDefined(s_Model.GetType(), s_Model) || !Enum.TryParse<Rime.Serialization.Frostbite2_0.ShaderLightingModel>(s_Model.ToString(), out var s_Target))
            return null;

        return new GraphNode("lighting_model", "literal", ["x"], [], Values: [BitConverter.SingleToUInt32Bits((int)s_Target / 255f)]);
    }

    /// <summary>The literal word a lane is, past moves without modifiers.</summary>
    private static uint? Moved(Dictionary<string, GraphNode> p_ById, string p_Reference)
    {
        var s_Node = p_ById[GraphShaderSource.NodeOf(p_Reference)];
        if (s_Node is not { Kind: "operation", Opcode: "mov", Saturate: false } || s_Node.Arguments[0] is not { Negate: false, Absolute: false } s_Argument)
            return Word(p_ById, p_Reference);

        return Moved(p_ById, s_Argument.Sources[s_Node.Lanes.ToList().IndexOf(GraphShaderSource.LaneOf(p_Reference))]);
    }

    /// <summary>
    /// The normal a g-buffer pixel shader writes to its first target as n * 0.5 + 0.5, in one instruction or two, null
    /// where it writes it otherwise.
    /// </summary>
    private static List<string>? Normal(ShaderGraph p_Graph)
    {
        var s_ById = p_Graph.Nodes.ToDictionary(p_N => p_N.Id);
        var s_Normal = new List<string>();
        foreach (var s_Lane in "xyz")
        {
            if (p_Graph.Outputs.FirstOrDefault(p_O => p_O.Register == "o0" && p_O.Lane == s_Lane.ToString()) is not { } s_Output)
                return null;

            var s_Value = Operands(s_ById, s_Output.Source, "mad") is [var s_N, var s_Half, var s_Offset] && IsHalf(s_ById, s_Half) && IsHalf(s_ById, s_Offset) ? s_N
                : Operands(s_ById, s_Output.Source, "add") is [var s_A, var s_B] && IsHalf(s_ById, IsHalf(s_ById, s_A) ? s_A : s_B) &&
                  Operands(s_ById, IsHalf(s_ById, s_A) ? s_B : s_A, "mul") is [var s_M, var s_F] && (IsHalf(s_ById, s_M) || IsHalf(s_ById, s_F))
                    ? IsHalf(s_ById, s_M) ? s_F : s_M
                    : null;
            if (s_Value == null)
                return null;
            s_Normal.Add(s_Value);
        }

        return s_Normal;
    }

    /// <summary>What the lane's value is the opcode of, past moves, without modifiers: the operand of each argument for the lane.</summary>
    private static List<string>? Operands(Dictionary<string, GraphNode> p_ById, string p_Reference, string p_Opcode)
    {
        var s_Node = p_ById[GraphShaderSource.NodeOf(p_Reference)];
        var s_At = s_Node.Lanes.ToList().IndexOf(GraphShaderSource.LaneOf(p_Reference));
        if (s_Node.Kind != "operation" || s_Node.Saturate || s_Node.Arguments.Any(p_A => p_A.Negate || p_A.Absolute))
            return null;

        return s_Node.Opcode == "mov" ? Operands(p_ById, s_Node.Arguments[0].Sources[s_At], p_Opcode)
            : s_Node.Opcode == p_Opcode ? s_Node.Arguments.Select(p_A => p_A.Sources[s_At]).ToList()
            : null;
    }

    private static bool IsHalf(Dictionary<string, GraphNode> p_ById, string p_Reference) => Word(p_ById, p_Reference) == 0x3f000000u;

    private static uint? Word(Dictionary<string, GraphNode> p_ById, string p_Reference) =>
        p_ById[GraphShaderSource.NodeOf(p_Reference)] is { Kind: "literal", Values: { } s_Values }
            ? s_Values[System.Math.Min(c_Lanes.IndexOf(GraphShaderSource.LaneOf(p_Reference)[0]), s_Values.Count - 1)]
            : null;

    private static bool IsLightmap(ShaderResource p_Texture) => p_Texture.Name?.Contains("lightMap", StringComparison.OrdinalIgnoreCase) == true;

    private static long BufferOf(GraphNode p_Node) =>
        p_Node.Indexing?.Buffer ?? long.Parse(p_Node.Register!.AsSpan(2, p_Node.Register.IndexOf('[') - 2), CultureInfo.InvariantCulture);

    /// <summary>The variables of the buffer bound at the slot, by name and offset; null where its layout is not known.</summary>
    private static HashSet<(string, int)>? Variables(ShaderProgram p_Interface, long p_Slot)
    {
        var s_Name = p_Interface.Resources.FirstOrDefault(p_R => p_R.Kind == ShaderResourceKind.ConstantBuffer && p_R.Register == p_Slot)?.Name;
        return p_Interface.ConstantBuffers.FirstOrDefault(p_B => p_B.Name == s_Name)?.Variables.Select(p_V => (p_V.Name, p_V.Offset)).ToHashSet();
    }

    /// <summary>
    /// The program with a screen black where no movie plays on it. Frostbite 2013.2 plays one movie on any number of
    /// objects, Frostbite 2 on the one its movie entity links to: the others have none of the three channels, which are
    /// white then, and as a colour that is pink.
    /// </summary>
    public static byte[] OffWithoutMovie(byte[] p_Pixel)
    {
        if (p_Pixel.AsSpan().IndexOf("g_yChannel"u8) < 0)
            return p_Pixel;

        var s_Program = PixelGraphEdit.Recover(p_Pixel);
        var s_Off = OffWithoutMovie(s_Program);
        return ReferenceEquals(s_Off, s_Program) ? p_Pixel : PixelGraphEdit.Compile(s_Off, out _) ?? p_Pixel;
    }

    /// <inheritdoc cref="OffWithoutMovie(byte[])"/>
    internal static AnchoredProgram OffWithoutMovie(AnchoredProgram p_Program)
    {
        // What the first read of a channel gives; more than one read is of the same place.
        string? Channel(string p_Name) => p_Program.Interface.Resources.FirstOrDefault(p_R => p_R.Kind == ShaderResourceKind.Texture && p_R.Name?.EndsWith(p_Name, StringComparison.Ordinal) == true) is { } s_Texture
            ? p_Program.Graph.Nodes.FirstOrDefault(p_N => p_N.Kind == "resource" && p_N.Block == null && p_N.Arguments.Any(p_A => p_A.Pin == "texture" && p_A.Register == $"t{s_Texture.Register}")) is { Lanes: [var s_Lane, ..] } s_Node
                ? $"{s_Node.Id}:{s_Lane}" : null
            : null;
        if (Channel("g_yChannel") is not { } s_Y || Channel("g_crChannel") is not { } s_Cr || Channel("g_cbChannel") is not { } s_Cb)
            return p_Program;

        ShaderNodeAddition Add(string p_Id, string p_Opcode, params string[] p_Sources) => new(p_Id, p_Opcode, ["x"], p_Sources.Select((p_S, p_I) => Argument(((char)('a' + p_I)).ToString(), p_S)).ToList());
        return PixelGraphEdit.Change(p_Program, ShaderGraphChanges.Relink(p_Program.Graph, new Dictionary<string, string> { [s_Y] = "+moviey:x", [s_Cr] = "+moviecr:x", [s_Cb] = "+moviecb:x" }),
        [
            Add("movieleast", "min", s_Cr, s_Cb), Add("movieall", "min", s_Y, "+movieleast:x"), Add("movieplays", "lt", "+movieall:x", Literal(0.999f)),
            Add("moviey", "movc", "+movieplays:x", s_Y, Literal(0)), Add("moviecr", "movc", "+movieplays:x", s_Cr, Literal(0.5f)), Add("moviecb", "movc", "+movieplays:x", s_Cb, Literal(0.5f)),
        ], null, out _) ?? p_Program;
    }

    /// <summary>The program with the smoothness on Frostbite 2's scale. What goes over 1 is cut by the target's format, as here.</summary>
    private static AnchoredProgram? Scale(AnchoredProgram p_Program, out string? p_Failure)
    {
        if (p_Program.Graph.Outputs.FirstOrDefault(p_O => p_O is { Register: "o0", Lane: "w" }) is not { } s_Output)
        {
            p_Failure = null;
            return p_Program;
        }

        return PixelGraphEdit.Change(p_Program, [new ShaderEdit("output", "o0.w", Sources: ["+smoothness:x"])],
            [new ShaderNodeAddition("smoothness", "mul", ["x"], [Argument("a", s_Output.Source), Argument("b", s_Smoothness)])], null, out p_Failure);
    }

    /// <summary>
    /// What a vertex value no target passes is read as. Materials tint by what an instance is drawn with: read as white,
    /// the surface keeps its own colour. They read the height within the object for the dirt around its foot: read as
    /// above that, the object stays clean.
    /// </summary>
    private static uint? Unpassed(VertexValue p_Value) => p_Value.Usage switch
    {
        "InstanceUserData0" or "InstanceUserData1" => BitConverter.SingleToUInt32Bits(1f),
        "Pos" => BitConverter.SingleToUInt32Bits(p_Value.Component switch { 1 => 10f, 3 => 1f, _ => 0f }),
        _ => null,
    };

    /// <summary>How an evaluated lane is named: its semantic and component.</summary>
    private static string Key(ShaderSignatureElement p_Element, int p_Component) => $"{p_Element.SemanticName.ToUpperInvariant()}{p_Element.SemanticIndex}.{c_Lanes[p_Component]}";

    private static bool Same(uint[] p_A, uint[] p_B) => p_A.Zip(p_B).All(p_P => p_P.First == p_P.Second ||
        MathF.Abs(F(p_P.First) - F(p_P.Second)) <= 1e-4f * MathF.Max(1f, MathF.Max(MathF.Abs(F(p_P.First)), MathF.Abs(F(p_P.Second)))));

    private static float F(uint p_Bits) => BitConverter.UInt32BitsToSingle(p_Bits);

    private static string Literal(float p_Value) => $"#{BitConverter.SingleToUInt32Bits(p_Value):x8}";

    private static GraphArgument Argument(string p_Pin, params string[] p_Sources) => new(p_Pin, p_Pin[0] - 'a' + 1, p_Sources, false, false);

    /// <summary>A vertex shader run on the same vertices on every seed: each output lane's values by its semantic and component.</summary>
    private sealed record VertexRun(ShaderProgram Interface, ShaderGraph Graph, IReadOnlyDictionary<int, VertexValue?[]> Inputs, Dictionary<string, uint[]> Outputs)
    {
        /// <summary>The vertex value an output lane copies, null where it computes it.</summary>
        public VertexValue? Copied(string p_Key)
        {
            var s_Lane = GraphShaderSource.SignatureLanes(Interface.Outputs, "o").FirstOrDefault(p_L => Key(Interface.Outputs[p_L.Value.Element], p_L.Value.Component) == p_Key).Key;
            var s_Output = s_Lane == null ? null : Graph.Outputs.FirstOrDefault(p_O => $"{p_O.Register}.{p_O.Lane}" == s_Lane);
            return s_Output == null ? null : Follow(s_Output.Source);
        }

        // Through moves and conversions to float; through an if where one arm writes a literal, as a skinned vertex
        // shader writes nothing for a hidden bone.
        private bool IsLiteral(string p_Reference)
        {
            var s_Node = Graph.Nodes.First(p_N => p_N.Id == GraphShaderSource.NodeOf(p_Reference));
            return s_Node.Kind == "literal" || s_Node is { Kind: "operation", Opcode: "mov" } &&
                IsLiteral(s_Node.Arguments[0].Sources[s_Node.Lanes.ToList().IndexOf(GraphShaderSource.LaneOf(p_Reference))]);
        }

        private VertexValue? Follow(string p_Reference)
        {
            var s_Node = Graph.Nodes.First(p_N => p_N.Id == GraphShaderSource.NodeOf(p_Reference));
            var s_Lane = GraphShaderSource.LaneOf(p_Reference);
            switch (s_Node.Kind)
            {
                case "input":
                {
                    if (!GraphShaderSource.SignatureLanes(Interface.Inputs, "v").TryGetValue($"{s_Node.Register}.{s_Lane}", out var s_Place) ||
                        Interface.Inputs[s_Place.Element].SystemValue != 0)
                        return null;
                    var s_Element = Interface.Inputs[s_Place.Element];
                    return Inputs.GetValueOrDefault(s_Element.SemanticIndex)?[BitOperations.TrailingZeroCount(s_Element.Mask) + s_Place.Component];
                }
                case "operation" when s_Node.Opcode is "mov" or "utof" or "itof" && !s_Node.Saturate && s_Node.Arguments[0] is { Negate: false, Absolute: false } s_Argument:
                    return Follow(s_Argument.Sources[s_Node.Lanes.ToList().IndexOf(s_Lane)]);
                case "merge":
                {
                    var s_Arms = s_Node.Arguments.Select(p_A => p_A.Sources[s_Node.Lanes.ToList().IndexOf(s_Lane)]).Where(p_S => !IsLiteral(p_S)).ToList();
                    return s_Arms.Count == 1 ? Follow(s_Arms[0]) : null;
                }
                default:
                    return null;
            }
        }
    }

    private static VertexRun? Run(byte[] p_Vertex, IReadOnlyDictionary<int, VertexValue?[]> p_Inputs, out string? p_Failure)
    {
        var s_Interface = ShaderProgram.Read(p_Vertex);
        var s_Graph = ShaderGraphRecovery.Recover(DxbcInstructions.Read(p_Vertex));
        var s_Leaves = new VertexLeaves(s_Interface, s_Graph, p_Inputs);
        var s_Outputs = new Dictionary<string, uint[]>();
        for (var s_Seed = 0; s_Seed < c_Seeds; s_Seed++)
        {
            var s_Run = GraphEvaluator.Run(s_Interface, s_Graph, s_Seed, s_Leaves, out var s_Problem);
            if (s_Run == null)
            {
                p_Failure = $"its vertex shader does not run: {s_Problem}";
                return null;
            }

            foreach (var (s_Lane, s_Value) in s_Run.Lanes)
            {
                if (!s_Outputs.TryGetValue(s_Lane, out var s_Values))
                    s_Outputs[s_Lane] = s_Values = new uint[c_Seeds];
                s_Values[s_Seed] = s_Value;
            }
        }

        p_Failure = null;
        return new VertexRun(s_Interface, s_Graph, p_Inputs, s_Outputs);
    }

    /// <summary>
    /// A vertex both engines' vertex shaders read alike: its elements by usage, the engine's constants by name. It is drawn
    /// in place: the world and each bone transform are the identity, its bones and instance the first, and the rest of
    /// what is drawn per instance is 1 (shown, as white).
    /// </summary>
    private sealed class VertexLeaves : IGraphLeaves
    {
        private readonly ShaderProgram m_Interface;
        private readonly IReadOnlyDictionary<int, VertexValue?[]> m_Inputs;
        private readonly Dictionary<string, int> m_InstanceRows = new();
        private readonly HashSet<string> m_InstanceLoads;
        private readonly bool m_WorldRows;

        public VertexLeaves(ShaderProgram p_Interface, ShaderGraph p_Graph, IReadOnlyDictionary<int, VertexValue?[]> p_Inputs)
        {
            m_Interface = p_Interface;
            m_Inputs = p_Inputs;
            m_WorldRows = p_Inputs.Values.Any(p_V => p_V.Any(p_E => p_E?.Usage == "WorldTrans2"));

            // An instance's transform is the rows of the instance buffer the vertex position is multiplied by, the first at
            // the lowest address. The engines lay out the rest of an instance's data differently.
            var s_Instances = p_Interface.Resources.FirstOrDefault(p_R => p_R is { Kind: ShaderResourceKind.Texture, Name: "instanceVectorBuffer" });
            var s_ById = p_Graph.Nodes.ToDictionary(p_N => p_N.Id);
            m_InstanceLoads = p_Graph.Nodes.Where(p_N => p_N.Opcode == "ld" && s_Instances != null && p_N.Arguments.Any(p_A => p_A.Register == $"t{s_Instances.Register}"))
                .Select(p_N => p_N.Id).ToHashSet();
            var s_Rows = p_Graph.Nodes.Where(p_N => p_N.Opcode == "dp4" && p_N.Arguments.Any(p_A => p_A.Sources.Take(3).All(p_S => IsPosition(s_ById, p_Interface, p_S))))
                .SelectMany(p_N => p_N.Arguments.Select(p_A => GraphShaderSource.NodeOf(p_A.Sources[0])).Where(m_InstanceLoads.Contains))
                .Distinct().Select(p_Id => (Id: p_Id, Address: Offset(s_ById, s_ById[p_Id].Arguments.First(p_A => p_A.Pin == "address").Sources[0])))
                .OrderBy(p_L => p_L.Address.Offset).ToList();
            for (var i = 0; i < s_Rows.Count; i++)
                m_InstanceRows[s_Rows[i].Id] = i;
        }

        private bool IsPosition(Dictionary<string, GraphNode> p_ById, ShaderProgram p_Interface, string p_Reference)
        {
            var s_Node = p_ById[GraphShaderSource.NodeOf(p_Reference)];
            var s_Lane = GraphShaderSource.LaneOf(p_Reference);
            if (s_Node is { Kind: "operation", Opcode: "mov" })
                return IsPosition(p_ById, p_Interface, s_Node.Arguments[0].Sources[s_Node.Lanes.ToList().IndexOf(s_Lane)]);
            if (s_Node.Kind != "input" || !GraphShaderSource.SignatureLanes(p_Interface.Inputs, "v").TryGetValue($"{s_Node.Register}.{s_Lane}", out var s_Place))
                return false;

            var s_Element = p_Interface.Inputs[s_Place.Element];
            return m_Inputs.GetValueOrDefault(s_Element.SemanticIndex)?[BitOperations.TrailingZeroCount(s_Element.Mask) + s_Place.Component]?.Usage == "Pos";
        }

        /// <summary>An address as a value and the literal added to it.</summary>
        private static (string Base, int Offset) Offset(Dictionary<string, GraphNode> p_ById, string p_Reference)
        {
            var s_Node = p_ById[GraphShaderSource.NodeOf(p_Reference)];
            if (s_Node.Opcode != "iadd")
                return (p_Reference, 0);

            var s_Lane = s_Node.Lanes.ToList().IndexOf(GraphShaderSource.LaneOf(p_Reference));
            var s_Sources = s_Node.Arguments.Select(p_A => p_A.Sources[s_Lane]).ToList();
            var s_Literal = s_Sources.FindIndex(p_S => p_ById[GraphShaderSource.NodeOf(p_S)].Kind == "literal");
            if (s_Literal < 0)
                return (p_Reference, 0);

            var s_Value = p_ById[GraphShaderSource.NodeOf(s_Sources[s_Literal])];
            return (s_Sources[1 - s_Literal], (int)s_Value.Values![System.Math.Min(c_Lanes.IndexOf(GraphShaderSource.LaneOf(s_Sources[s_Literal])[0]), s_Value.Values.Count - 1)]);
        }

        public uint? Input(int p_Seed, ShaderSignatureElement p_Element, int p_Component)
        {
            if (p_Element.SystemValue != 0)
                return 0;
            if (m_Inputs.GetValueOrDefault(p_Element.SemanticIndex)?[BitOperations.TrailingZeroCount(p_Element.Mask) + p_Component] is not { } s_Value)
                return null;

            // An instance's transform is three rows, or alone a translation and a scale.
            if (s_Value.Usage.StartsWith("WorldTrans", StringComparison.Ordinal))
                return One(s_Value.Component == (m_WorldRows ? s_Value.Usage[^1] - '1' : 3));
            if (s_Value.Usage == "BoneWeights")
                return One(s_Value.Component == 0);
            if (s_Value.Usage == "BoneIndices")
                return 0;

            // A mesh stores the binormal, or the sign of the cross product the shader takes it from.
            if (s_Value.Usage == "Binormal")
            {
                var (a, b) = ((s_Value.Component + 1) % 3, (s_Value.Component + 2) % 3);
                return BitConverter.SingleToUInt32Bits((Vector(p_Seed, "Tangent", a) * Vector(p_Seed, "Normal", b) - Vector(p_Seed, "Tangent", b) * Vector(p_Seed, "Normal", a)) *
                    Vector(p_Seed, "BinormalSign", 0));
            }

            if (s_Value is { Usage: "Normal" or "Tangent", Component: < 3 })
                return BitConverter.SingleToUInt32Bits(Vector(p_Seed, s_Value.Usage, s_Value.Component));

            var s_Number = GraphEvaluator.Number(p_Seed, $"{s_Value.Usage}.{s_Value.Component}");
            return s_Value.Integer ? s_Number & 0xff : s_Number;
        }

        // A mesh's normal and tangent are of unit length and at right angles, so a shader that normalizes one passes what
        // a shader that does not passes.
        private static float Vector(int p_Seed, string p_Usage, int p_Component) => p_Usage switch
        {
            "Normal" => Unit(p_Seed, "Normal")[p_Component],
            "Tangent" => Tangent(p_Seed)[p_Component],
            _ => BitConverter.UInt32BitsToSingle(GraphEvaluator.Number(p_Seed, $"{p_Usage}.{p_Component}")),
        };

        private static System.Numerics.Vector3 Unit(int p_Seed, string p_Usage)
        {
            float At(int p_Component) => BitConverter.UInt32BitsToSingle(GraphEvaluator.Number(p_Seed, $"{p_Usage}.{p_Component}"));
            return System.Numerics.Vector3.Normalize(new System.Numerics.Vector3(At(0), At(1), At(2)));
        }

        private static System.Numerics.Vector3 Tangent(int p_Seed)
        {
            var (s_Normal, s_Tangent) = (Unit(p_Seed, "Normal"), Unit(p_Seed, "Tangent"));
            return System.Numerics.Vector3.Normalize(s_Tangent - s_Normal * System.Numerics.Vector3.Dot(s_Normal, s_Tangent));
        }

        public uint? Constant(int p_Seed, long p_Buffer, long p_Element, int p_Lane)
        {
            var s_Name = m_Interface.Resources.FirstOrDefault(p_R => p_R.Kind == ShaderResourceKind.ConstantBuffer && p_R.Register == p_Buffer)?.Name;
            var s_Offset = (int)(16 * p_Element + 4 * p_Lane);
            if (m_Interface.ConstantBuffers.FirstOrDefault(p_B => p_B.Name == s_Name)?.Variables.FirstOrDefault(p_V => p_V.Offset <= s_Offset && s_Offset < p_V.Offset + p_V.Size)
                is not { } s_Variable)
                return null;

            var s_Row = (s_Offset - s_Variable.Offset) / 16;
            return s_Variable.Name switch
            {
                "worldMatrix" => One(s_Row == p_Lane),
                "boneVectors" => One(s_Row % 3 == p_Lane),
                "dxVectorBufferOffsets" => 0,
                _ => GraphEvaluator.Number(p_Seed, $"{s_Variable.Name}+{s_Offset - s_Variable.Offset}"),
            };
        }

        public float[]? Load(int p_Seed, GraphNode p_Read, IReadOnlyList<int> p_Address) =>
            m_InstanceRows.TryGetValue(p_Read.Id, out var s_Row) ? Enumerable.Range(0, 4).Select(c => c == s_Row ? 1f : 0f).ToArray()
            : m_InstanceLoads.Contains(p_Read.Id) ? [1f, 1f, 1f, 1f] : null;

        public float[]? Sample(int p_Seed, GraphNode p_Read, IReadOnlyList<float> p_Coordinate) => null;

        private static uint One(bool p_One) => p_One ? 0x3f800000u : 0u;
    }
}
