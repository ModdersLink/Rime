using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Generation;
using RimeLib.Shader.Inspection;

namespace RimeLib.Shader.Frostbite2013_2;

/// <summary>
/// A Frostbite 2013.2 g-buffer pixel shader of the terrain, or of what is scattered on it, for Frostbite 2's deferred lighting. The g-buffers differ in the
/// fourth target alone: Frostbite 2013.2 writes the radiosity there as it is, Frostbite 2 an eighth of it with a common
/// multiplier in alpha, and the smallest multiplier over black where the terrain has no radiosity.
/// </summary>
public static class TerrainPixelShaderPort
{
    private const int c_Radiosity = 3;
    private const string c_Target = "o3", c_Rgb = "xyz";

    // Floats: zero, an eighth, the least a multiplier comes from, 1, 255, and 1/255 as Frostbite 2's own shaders have it.
    private const string c_Zero = "#00000000", c_Eighth = "#3e000000", c_Least = "#358637bd", c_One = "#3f800000", c_Steps = "#437f0000", c_Step = "#3b808081";

    /// <summary>Whether the shader has the target the radiosity goes to.</summary>
    public static bool WritesRadiosity(byte[] p_Pixel) =>
        ShaderProgram.Read(p_Pixel).Outputs.Any(p_E => string.Equals(p_E.SemanticName, "SV_Target", StringComparison.OrdinalIgnoreCase) && p_E.Register == c_Radiosity);

    /// <summary>The shader for a terrain without radiosity, as it is where it writes none, or null with the reason it cannot be.</summary>
    public static byte[]? Unlit(byte[] p_Pixel, out string? p_Failure)
    {
        // What is scattered may write the normal and the colour alone, in both engines.
        p_Failure = null;
        if (!WritesRadiosity(p_Pixel))
            return p_Pixel;

        var s_Black = c_Rgb.Select(p_L => new ShaderEdit("output", $"{c_Target}.{p_L}", Sources: [c_Zero])).Append(new ShaderEdit("output", $"{c_Target}.w", Sources: [c_Step]));
        return PixelGraphEdit.Apply(PixelGraphEdit.Recover(p_Pixel), s_Black.ToList(), [], null, out p_Failure);
    }

    /// <summary>The shader for a terrain with radiosity, or null with the reason it cannot be.</summary>
    /// <param name="p_Transform">The constant turning the world position into the radiosity's UV. Frostbite 2's is
    /// for a position scaled and moved first.</param>
    /// <param name="p_Scale">The constant to take that scale and offset from, after the shader's own.</param>
    public static byte[]? Lit(byte[] p_Pixel, int p_Transform, int p_Scale, out string? p_Failure)
    {
        var s_Program = PixelGraphEdit.Recover(p_Pixel);
        var s_Graph = s_Program.Graph;
        var s_Radiosity = c_Rgb.Select(p_L => s_Graph.Outputs.FirstOrDefault(p_O => p_O.Register == c_Target && p_O.Lane == p_L.ToString())?.Source).ToList();
        if (s_Radiosity.Any(p_S => p_S == null))
        {
            p_Failure = "it does not write the radiosity";
            return null;
        }

        // The world position is the input the transform into the radiosity's UV takes.
        var s_Transform = $"cb1[{p_Transform}]";
        var s_Kinds = s_Graph.Nodes.ToDictionary(p_N => p_N.Id, p_N => p_N.Kind);
        var s_Readers = s_Graph.Nodes.Where(p_N => p_N.Arguments.Any(p_A => p_A.Sources.Any(p_S => NodeOf(p_S) == s_Transform))).ToList();
        var s_World = s_Readers.SelectMany(p_N => p_N.Arguments).SelectMany(p_A => p_A.Sources).Select(NodeOf).FirstOrDefault(p_N => s_Kinds[p_N] == "input");
        var s_Moved = new Dictionary<string, string> { [$"{s_World}:x"] = "+position:x", [$"{s_World}:z"] = "+position:z" };
        var s_Relinks = s_Readers.SelectMany(p_N => p_N.Arguments.Where(p_A => p_A.Sources.Any(s_Moved.ContainsKey))
            .Select(p_A => new ShaderEdit(p_N.Id, p_A.Pin, Sources: p_A.Sources.Select(p_S => s_Moved.GetValueOrDefault(p_S, p_S)).ToList()))).ToList();
        if (s_World == null || s_Relinks.Count == 0)
        {
            p_Failure = "it does not find its radiosity by the world position";
            return null;
        }

        // position.xz = world.xz * scale.xy + scale.zw
        var s_Scale = $"cb1[{p_Scale}]";
        if (!s_Kinds.ContainsKey(s_Scale))
            s_Program = s_Program with { Graph = s_Graph with { Nodes = [new GraphNode(s_Scale, "constant", ["x", "y", "z", "w"], [], Register: s_Scale), .. s_Graph.Nodes] } };
        var s_Position = new ShaderNodeAddition("position", "mad", ["x", "z"],
            [Argument("a", $"{s_World}:x", $"{s_World}:z"), Argument("b", $"{s_Scale}:x", $"{s_Scale}:y"), Argument("c", $"{s_Scale}:z", $"{s_Scale}:w")]);

        var s_Positioned = PixelGraphEdit.Change(s_Program, s_Relinks, [s_Position], new ShaderDeclarationChange(ConstantBuffers: [new ConstantBufferDeclaration(1, p_Scale + 1)]),
            out p_Failure);
        if (s_Positioned == null)
            return null;

        // Added nodes go in together before their first reader. The encoding reads the radiosity, which is written after
        // the position is read, so it is a second change, placed at the end.
        var s_Encoded = PixelGraphEdit.Change(s_Positioned, Encode().ToList(), Encoding(s_Radiosity!), null, out p_Failure);
        return s_Encoded == null ? null : PixelGraphEdit.Compile(s_Encoded, out p_Failure);
    }

    /// <summary>
    /// The colour as Frostbite 2's terrain shaders write it: the multiplier is the largest channel of an eighth of it,
    /// rounded up to a step of alpha.
    /// </summary>
    private static List<ShaderNodeAddition> Encoding(IReadOnlyList<string> p_Radiosity) =>
    [
        new("eighth", "mul", ["x", "y", "z"], [Argument("a", [.. p_Radiosity]), Argument("b", c_Eighth, c_Eighth, c_Eighth)]),
        new("largest_xy", "max", ["x"], [Argument("a", "+eighth:x"), Argument("b", "+eighth:y")]),
        new("largest", "max", ["x"], [Argument("a", "+largest_xy:x"), Argument("b", "+eighth:z")]),
        new("least", "max", ["x"], [Argument("a", "+largest:x"), Argument("b", c_Least)]),
        new("most", "min", ["x"], [Argument("a", "+least:x"), Argument("b", c_One)]),
        new("steps", "mul", ["x"], [Argument("a", "+most:x"), Argument("b", c_Steps)]),
        new("rounded", "round_pi", ["x"], [Argument("a", "+steps:x")]),
        new("alpha", "mul", ["x"], [Argument("a", "+rounded:x"), Argument("b", c_Step)]),
        new("encoded", "div", ["x", "y", "z"], [Argument("a", "+eighth:x", "+eighth:y", "+eighth:z"), Argument("b", "+alpha:x", "+alpha:x", "+alpha:x")]),
    ];

    private static IEnumerable<ShaderEdit> Encode() =>
        c_Rgb.Select(p_L => new ShaderEdit("output", $"{c_Target}.{p_L}", Sources: [$"+encoded:{p_L}"])).Append(new ShaderEdit("output", $"{c_Target}.w", Sources: ["+alpha:x"]));

    private static GraphArgument Argument(string p_Pin, params string[] p_Sources) => new(p_Pin, p_Pin[0] - 'a' + 1, p_Sources, false, false);

    private static string NodeOf(string p_Reference) => p_Reference[..p_Reference.IndexOf(':')];
}
