using RimeLib.Shader.Authoring;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Generation;
using RimeLib.Shader.Inspection;

namespace RimeLib.Toolkit.Authoring;

/// <summary>Another color and clarity for a water shader of the game, as a change of the end of its pixel programs.</summary>
static class WaterShader
{
    const int c_Seeds = 4;

    /// <summary>How much of the light comes back from below the surface. A color with all of it looks like paint.</summary>
    const float c_LightFromBelow = 0.25f;

    // Values of the light of the level that each water shader can read.
    const string c_SunDirection = "cb0[0]";
    const string c_SkyLight = "cb0[2]";
    const string c_SunLight = "cb0[4]";

    /// <summary>The variants of a water shader for a model, with the color and clarity of the request.</summary>
    public static List<VariantEdit> Variants(SurfaceModel p_Surface, WaterLookRequest p_Request)
    {
        var s_Programs = new Dictionary<string, byte[]>();
        var s_Variants = new List<VariantEdit>();

        foreach (var s_Variant in p_Surface.Variants)
        {
            byte[]? s_Bytecode = null;
            if ((p_Request.Color != null || p_Request.Clarity != null) && s_Variant.Stages.FirstOrDefault(p_S => p_S.Stage == "Pixel") is { } s_Pixel &&
                !s_Programs.TryGetValue(s_Pixel.Program, out s_Bytecode))
                s_Programs.Add(s_Pixel.Program, s_Bytecode = Change(s_Pixel, p_Request));

            foreach (var s_Instancing in new[] { ModelInstancing.None, ModelInstancing.Buffer })
                s_Variants.Add(new VariantEdit(s_Variant.Source, s_Bytecode, Model: s_Instancing));
        }

        return s_Variants;
    }

    static byte[] Change(StageModel p_Pixel, WaterLookRequest p_Request)
    {
        var s_Program = new AnchoredProgram(p_Pixel.Program, ShaderProgram.Read(p_Pixel.Bytecode), ShaderGraphRecovery.Recover(DxbcInstructions.Read(p_Pixel.Bytecode)),
            p_Pixel.Bindings);

        if (p_Request.Clarity is { } s_Clarity)
        {
            var s_Depth = DepthOfWater(s_Program) ?? throw new BuildException(BuildError.InvalidInput,
                $"The water of {p_Request.Surface} doesn't get clearer where it is shallow, so it can't have a clarity.", Field: "waterLook.clarity");
            s_Program = Replace(s_Program, [s_Depth], "depth", [Node("depth", "mul", ["x"], [s_Depth], [Literal(1 / s_Clarity)])]);
        }

        if (p_Request.Color is { } s_Color)
        {
            s_Program = Colored(s_Program, s_Color) ?? throw new BuildException(BuildError.ShaderGeneration,
                $"The shader of {p_Request.Surface} doesn't keep the reflection apart, so it can't have a color.");
        }

        var s_Result = GraphRegeneration.Regenerate(s_Program.Interface, s_Program.Graph, c_Seeds);
        if (!s_Result.Succeeded)
            throw new BuildException(BuildError.ShaderGeneration, $"The changed shader of {p_Request.Surface} does not compile: {s_Result.Problem}.");

        return s_Result.Bytecode!;
    }

    /// <summary>
    /// The program with a color of the author for the light that comes from below the surface. The reflection stays as it is.
    /// Null when the program doesn't add up the two.
    /// </summary>
    static AnchoredProgram? Colored(AnchoredProgram p_Program, float[] p_Color)
    {
        var s_Graph = p_Program.Graph;
        var s_Nodes = s_Graph.Nodes.ToDictionary(p_N => p_N.Id);
        var s_SkyRegister = p_Program.Bindings.FirstOrDefault(p_B => p_B.Name == "OutdoorLightSkyEnvmap")?.Register;
        var s_Reflecting = new Dictionary<string, bool>();

        bool Reflects(string p_Source)
        {
            if (!s_Nodes.TryGetValue(GraphShaderSource.NodeOf(p_Source), out var s_Node))
                return false;

            if (!s_Reflecting.TryGetValue(s_Node.Id, out var s_Known))
                s_Reflecting[s_Node.Id] = s_Known = s_Node.Arguments.Any(p_A =>
                    (p_A.Pin == "texture" && p_A.Register == s_SkyRegister) || p_A.Sources.Any(Reflects));

            return s_Known;
        }

        GraphArgument Lanes(GraphArgument p_Argument, GraphNode p_Node, IReadOnlyList<string> p_Values) => p_Argument with
        {
            Sources = p_Values.Select(p_V => p_Argument.Sources[p_Node.Lanes.ToList().IndexOf(GraphShaderSource.LaneOf(p_V))]).ToList()
        };

        var s_Output = "xyz".Select(p_L => s_Graph.Outputs.Single(p_O => p_O.Register == "o0" && p_O.Lane == p_L.ToString()).Source).ToList();

        // The last instruction multiplies the color by how solid the water is.
        var s_Last = s_Nodes[GraphShaderSource.NodeOf(s_Output[0])];
        var s_Color = s_Last.Arguments.Select(p_A => Lanes(p_A, s_Last, s_Output)).FirstOrDefault(p_A => p_A.Sources.Any(Reflects));
        if (s_Last.Opcode != "mul" || s_Color == null)
            return null;

        var s_Old = s_Color.Sources;
        var s_Reflection = s_Color with { Pin = "a", Operand = 1 };
        var s_Strength = new GraphArgument("b", 2, [Literal(1), Literal(1), Literal(1)], false, false);

        // Looks through the sums for the part with the reflection and leaves the others out.
        while (s_Nodes[GraphShaderSource.NodeOf(s_Reflection.Sources[0])] is { Opcode: "mad" } s_Sum)
        {
            var s_Parts = s_Sum.Arguments.Select(p_A => Lanes(p_A, s_Sum, s_Reflection.Sources)).ToList();
            if (!s_Parts[2].Sources.Any(Reflects))
            {
                (s_Reflection, s_Strength) = (s_Parts[0], s_Parts[1]);
                break;
            }

            s_Reflection = s_Parts[2] with { Pin = "a", Operand = 1 };
        }

        string[] s_Lanes = ["x", "y", "z"];
        return Replace(p_Program, s_Old, "color",
        [
            Node("sun", "max", ["x"], [$"{c_SunDirection}:y"], [Literal(0)]),
            new ShaderNodeAddition("light", "mad", s_Lanes,
            [
                Argument("a", 1, [.. s_Lanes.Select(p_L => $"{c_SunLight}:{p_L}")]),
                Argument("b", 2, ["+sun:x", "+sun:x", "+sun:x"]),
                Argument("c", 3, [.. s_Lanes.Select(p_L => $"{c_SkyLight}:{p_L}")])
            ]),
            Node("below", "mul", s_Lanes, [.. s_Lanes.Select(p_L => $"+light:{p_L}")], [.. p_Color.Select(p_C => Literal(p_C * c_LightFromBelow))]),
            new ShaderNodeAddition("color", "mad", s_Lanes, [s_Reflection, s_Strength, Argument("c", 3, [.. s_Lanes.Select(p_L => $"+below:{p_L}")])])
        ]);
    }

    /// <summary>The program with new nodes. What read the old values reads those of the node <paramref name="p_New"/>.</summary>
    static AnchoredProgram Replace(AnchoredProgram p_Program, IReadOnlyList<string> p_Old, string p_New, IReadOnlyList<ShaderNodeAddition> p_Nodes)
    {
        var s_Replacements = p_Old.Select((p_O, i) => (p_O, i)).ToDictionary(p_P => p_P.p_O, p_P => $"+{p_New}:{"xyz"[p_P.i]}");
        var s_Anchors = ShaderGraphAnchors.Of(p_Program);
        var s_Changed = ShaderGraphChanges.Apply(p_Program, s_Anchors, p_Program, s_Anchors, ShaderGraphChanges.Relink(p_Program.Graph, s_Replacements), p_Nodes);
        return p_Program with
        {
            Graph = s_Changed.Graph ?? throw new BuildException(BuildError.ShaderGeneration, $"A shader of water can't change: {string.Join(" ", s_Changed.Problems)}")
        };
    }

    /// <summary>The value that says how much farther away the ground is than the surface, or null when the shader doesn't look at it.</summary>
    static string? DepthOfWater(AnchoredProgram p_Program)
    {
        var s_Register = p_Program.Bindings.FirstOrDefault(p_B => p_B.Name == "DepthBufferTexture")?.Register;
        var s_Sample = p_Program.Graph.Nodes.FirstOrDefault(p_N => s_Register != null && p_N.Arguments.Any(p_A => p_A.Pin == "texture" && p_A.Register == s_Register));
        var s_Difference = p_Program.Graph.Nodes.FirstOrDefault(p_N => s_Sample != null && p_N.Opcode == "add" &&
            p_N.Arguments.Any(p_A => p_A.Sources.Any(p_S => p_S.StartsWith(s_Sample.Id + ":", StringComparison.Ordinal))));
        return s_Difference == null ? null : $"{s_Difference.Id}:{s_Difference.Lanes[0]}";
    }

    static string Literal(float p_Value) => $"#{BitConverter.SingleToUInt32Bits(p_Value):x8}";

    static ShaderNodeAddition Node(string p_Id, string p_Opcode, string[] p_Lanes, IReadOnlyList<string> p_A, IReadOnlyList<string> p_B) =>
        new(p_Id, p_Opcode, p_Lanes, [Argument("a", 1, p_A), Argument("b", 2, p_B)]);

    static GraphArgument Argument(string p_Pin, int p_Operand, IReadOnlyList<string> p_Sources) => new(p_Pin, p_Operand, p_Sources, false, false);
}
