using RimeLib.Shader;
using RimeLib.Shader.Frostbite2013_2;
using Xunit;

namespace RimeLib.Tests.Shader;

public class GBufferPixelShaderTest
{
    private static bool Writes(string p_Outputs, string p_Body) => new ShaderDatabaseConverter().WritesGBuffer(new ShaderSolutionPixel("", 0, PixelPrograms.Compile($$"""
        struct Out { {{p_Outputs}} };
        Out main(float4 pos : SV_Position, float4 n : TEXCOORD0, float4 uv : TEXCOORD1) { Out o; {{p_Body}} return o; }
        """), null, new System.Collections.Generic.Dictionary<int, VertexValue?[]>()));

    [Fact]
    public void TellsPlantsThatWriteTwoTargetsFromWhatIsBlended()
    {
        const string c_Two = "float4 a : SV_Target0; float4 b : SV_Target1;";
        Assert.True(Writes(c_Two, "clip(uv.w - 0.5); o.a = float4(n.xyz * 0.5 + 0.5, 0.02); o.b = uv;"));
        Assert.True(Writes(c_Two + " float4 c : SV_Target2; float4 d : SV_Target3;", "o.a = o.b = o.c = o.d = uv;"));
        // A decal, blended by its alpha; light in two targets; and one that only writes light.
        Assert.False(Writes(c_Two, "o.a = float4(n.xyz * 0.5 + 0.5, uv.w); o.b = uv;"));
        Assert.False(Writes(c_Two, "clip(uv.w - 0.5); o.a = uv; o.b = uv.w;"));
        Assert.False(Writes("float4 a : SV_Target0;", "clip(uv.w - 0.5); o.a = float4(n.xyz * 0.5 + 0.5, 0);"));
    }
}
