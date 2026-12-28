using System.Linq;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Generation;
using RimeLib.Shader.Inspection;
using Xunit;

namespace RimeLib.Tests.Shader;

/// <summary>Pixel programs compiled with libvkd3d-shader and compared on the values the graph evaluator makes up.</summary>
internal static class PixelPrograms
{
    private const int c_Seeds = 16;

    public static byte[] Compile(string p_Source)
    {
        var s_Compilation = HlslCompiler.Compile(p_Source, "ps_5_0", "main");
        Assert.True(s_Compilation.Succeeded, string.Join("\n", s_Compilation.Diagnostics.Select(p_D => $"{p_D.Line}: {p_D.Message}")));
        return s_Compilation.Bytecode!;
    }

    private static (string, int, int, int)[] Targets(byte[] p_Pixel) =>
        ShaderProgram.Read(p_Pixel).Outputs.Select(p_E => (p_E.SemanticName, p_E.SemanticIndex, p_E.Register, p_E.Mask)).ToArray();

    private static EvaluatedOutputs Evaluate(byte[] p_Pixel, int p_Seed)
    {
        var s_Outputs = GraphEvaluator.Run(ShaderProgram.Read(p_Pixel), ShaderGraphRecovery.Recover(DxbcInstructions.Read(p_Pixel)), p_Seed, out var s_Problem);
        Assert.True(s_Outputs != null, s_Problem);
        return s_Outputs!;
    }

    /// <summary>Asserts that both programs write the same targets and compute the same, with some seeds that draw a pixel.</summary>
    public static void AssertComputesAs(byte[] p_Expected, byte[] p_Actual)
    {
        Assert.Equal(Targets(p_Expected), Targets(p_Actual));
        var s_Drawn = 0;
        for (var s_Seed = 0; s_Seed < c_Seeds; s_Seed++)
        {
            var s_Expected = Evaluate(p_Expected, s_Seed);
            Assert.Null(GraphEvaluator.Compare(s_Expected, Evaluate(p_Actual, s_Seed)));
            s_Drawn += s_Expected.Discarded ? 0 : 1;
        }

        Assert.NotEqual(0, s_Drawn);
    }
}
