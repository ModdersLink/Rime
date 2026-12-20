using System.Collections.Generic;
using System.Linq;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Generation;
using RimeLib.Shader.Inspection;
using Xunit;

namespace RimeLib.Tests.Shader;

public class MaterialExpressionLoweringTest
{
    private const string c_Template = """
        Texture2D Diffuse : register(t1);
        SamplerState Linear : register(s0);
        float4 main(float4 position : SV_Position, float2 uv : TEXCOORD0) : SV_Target0
        {
            float4 texel = Diffuse.Sample(Linear, uv);
            return float4(texel.rgb * 0.5 + 0.25, texel.a);
        }
        """;

    private static MaterialExpression Expression(params ExpressionNode[] p_Nodes) =>
        new([..p_Nodes, new ExpressionNode("surface", "Surface")], Links(p_Nodes), "surface");

    private static List<ExpressionLink> Links(ExpressionNode[] p_Nodes)
    {
        var s_Links = new List<ExpressionLink>();
        for (var i = 1; i < p_Nodes.Length; i++)
            s_Links.Add(new ExpressionLink(p_Nodes[i - 1].Id, p_Nodes[i - 1].Op == "Sample" ? "rgba" : "value", p_Nodes[i].Id, "color"));
        s_Links.Add(new ExpressionLink(p_Nodes[^1].Id, p_Nodes[^1].Op == "Sample" ? "rgba" : "value", "surface", "diffuse"));
        return s_Links;
    }

    /// <summary>The template with the expression in place of its diffuse color, compiled back.</summary>
    private static byte[] Lower(byte[] p_Template, MaterialExpression p_Expression)
    {
        var s_Interface = ShaderProgram.Read(p_Template);
        var s_Graph = ShaderGraphRecovery.Recover(DxbcInstructions.Read(p_Template));
        var s_Diffuse = s_Graph.Nodes.Single(p_N => p_N.Opcode == "sample");
        var s_Lowered = MaterialExpressionLowering.Lower(s_Graph, p_Expression, new LoweringTarget(s_Diffuse.Id, "Diffuse", new Dictionary<string, string>(), null),
            "test");

        var s_Program = new AnchoredProgram("template", s_Interface, s_Graph, []);
        var s_Anchors = ShaderGraphAnchors.Of(s_Program);
        var s_Changed = ShaderGraphChanges.Apply(s_Program, s_Anchors, s_Program, s_Anchors, ShaderGraphChanges.Relink(s_Graph, s_Lowered.Replacements),
            s_Lowered.Additions);
        Assert.True(s_Changed.Graph != null, string.Join(" ", s_Changed.Problems));

        var s_Result = GraphRegeneration.Regenerate(s_Changed.Interface, s_Changed.Graph!, 4);
        Assert.True(s_Result.Succeeded, s_Result.Problem);
        return s_Result.Bytecode!;
    }

    [Fact]
    public void SampleOfTheDiffuseTextureComputesAsTheTemplate()
    {
        var s_Template = PixelPrograms.Compile(c_Template);
        var s_Lowered = Lower(s_Template, Expression(new ExpressionNode("texture", "Sample", Texture: "Diffuse")));

        PixelPrograms.AssertComputesAs(s_Template, s_Lowered);
    }

    [Fact]
    public void CustomCodeComputesAsWritten()
    {
        var s_Template = PixelPrograms.Compile(c_Template);
        var s_Lowered = Lower(s_Template, Expression(new ExpressionNode("texture", "Sample", Texture: "Diffuse"),
            new ExpressionNode("custom", "Custom", Code: "return float4(1 - Color.rgb, 1) * UV.x;")));

        PixelPrograms.AssertComputesAs(PixelPrograms.Compile(c_Template.Replace("texel.rgb * 0.5", "(1 - texel.rgb) * uv.x * 0.5")), s_Lowered);
    }
}
