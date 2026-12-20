using RimeLib.Shader.Frostbite2013_2;
using Xunit;

namespace RimeLib.Tests.Shader;

public class DecalPixelShaderTest
{
    [Fact]
    public void AnOpaqueDecalCoversAllBelowInTwoTargets()
    {
        var s_Covered = DecalPixelShader.Cover(PixelPrograms.Compile("""
            struct Out { float4 a : SV_Target0; float4 b : SV_Target1; float4 c : SV_Target2; float4 d : SV_Target3; };
            Out main(float4 pos : SV_Position, float4 uv : TEXCOORD0) { Out o; o.a = uv; o.b = uv * 2; o.c = 1; o.d = uv.w; return o; }
            """), out var s_Failure);

        Assert.Null(s_Failure);
        PixelPrograms.AssertComputesAs(PixelPrograms.Compile("""
            struct Out { float4 a : SV_Target0; float4 b : SV_Target1; };
            Out main(float4 pos : SV_Position, float4 uv : TEXCOORD0) { Out o; o.a = float4(uv.xyz, 1); o.b = float4(uv.xyz * 2, 1); return o; }
            """), s_Covered!);
    }
}
