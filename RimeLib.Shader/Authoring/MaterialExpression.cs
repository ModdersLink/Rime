using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Shader.Authoring;

/// <summary>A typed material expression: its nodes, the links between their pins, and the id of the Surface node that gives the result.</summary>
public sealed record MaterialExpression(IReadOnlyList<ExpressionNode> Nodes, IReadOnlyList<ExpressionLink> Links, string Output)
{
    /// <summary>
    /// The ids of the nodes an output depends on through the links. An editor graph keeps unlinked nodes, which may use
    /// operations that cannot compile, and the links into a reached node are the ones the output reads.
    /// </summary>
    public static HashSet<string> Reached(IEnumerable<ExpressionLink> p_Links, string p_Output)
    {
        var s_Links = p_Links.ToList();
        var s_Reached = new HashSet<string>();
        var s_Pending = new Stack<string>([p_Output]);
        while (s_Pending.TryPop(out var s_Id))
        {
            if (!s_Reached.Add(s_Id))
                continue;

            foreach (var s_Link in s_Links.Where(p_L => p_L.To == s_Id))
                s_Pending.Push(s_Link.From);
        }

        return s_Reached;
    }

    /// <summary>The expression of a slot without one: its color, times its texture when it has one.</summary>
    public static MaterialExpression SlotColor(float[] p_Color, bool p_Textured)
    {
        if (!p_Textured)
            return new([new("blender_color", "Color", p_Color), new("output", "Surface")], [new("blender_color", "value", "output", "diffuse")], "output");

        return new(
            [new("blender_color", "Color", p_Color), new("output", "Surface"), new("blender_texture", "Sample", Texture: "Diffuse"), new("blender_multiply", "Multiply")],
            [
                new("blender_color", "value", "blender_multiply", "b"),
                new("blender_texture", "rgba", "blender_multiply", "a"),
                new("blender_multiply", "value", "output", "diffuse")
            ], "output");
    }
}

/// <summary>
/// One operation of a material expression and its fields: the constant of a Scalar (one value), Vector (two to four)
/// or Color (four), the material texture parameter a Sample reads, the components a Swizzle selects, or the HLSL of a
/// Custom node (a function body with the parameters Color and UV) or a MaterialColor node (declarations that define
/// float4 MaterialColor(float2 UV), the form of earlier saved materials). <see cref="MaterialExpressionSource.Operations"/>
/// lists the operations, their fields and their pins.
/// </summary>
public sealed record ExpressionNode(string Id, string Op, float[]? Value = null, string? Texture = null, string? Code = null, string? Components = null);

/// <summary>A link from an output pin of one node to an input pin of another. The id is the editor's, and optional.</summary>
public sealed record ExpressionLink(string From, string Output, string To, string Input, string? Id = null);
