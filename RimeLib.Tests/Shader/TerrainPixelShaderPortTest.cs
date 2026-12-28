using RimeLib.Shader.Frostbite2013_2;
using Xunit;

namespace RimeLib.Tests.Shader;

/// <summary>The radiosity of what lies on the terrain: the ground itself reads its place from another input than a stone scattered on it.</summary>
public class TerrainPixelShaderPortTest
{
    private const string c_Outputs = "struct Out { float4 a : SV_Target0; float4 b : SV_Target1; float4 c : SV_Target2; float4 d : SV_Target3; };";

    /// <summary>A terrain shader that reads its radiosity at <paramref name="p_Position"/>, and writes it as <paramref name="p_Write"/> has it.</summary>
    private static string Terrain(string p_Before, string p_Constants, string p_Position, string p_Write) => c_Outputs + $$"""
        Texture2D chroma : register(t0); Texture2D luma : register(t1); SamplerState sampler0 : register(s0);
        cbuffer external : register(b1) { float4 terrain; float4 transform; float4 translation; {{p_Constants}} };
        Out main(float4 pos : SV_Position, {{p_Before}} float4 world : TEXCOORD0)
        {
            Out o;
            clip(world.w + 0.5);
            o.a = float4(terrain.xyz, 1); o.b = 0.5; o.c = float4(1, 0, 0, 0);
            float2 place = {{p_Position}};
            float2 at = float2(dot(transform.xy, place), dot(transform.zw, place)) + translation.xy;
            float4 c = chroma.Sample(sampler0, at);
            float3 radiosity = luma.Sample(sampler0, at).x * 16 * float3(c.y, 1 - c.x - c.y, c.x);
            {{p_Write}}
            return o;
        }
        """;

    private static byte[] Lit(string p_Before) => PixelPrograms.Compile(Terrain(p_Before, "", "world.xz", "o.d = float4(radiosity, 0);"));

    [Theory]
    [InlineData("")]
    [InlineData("float4 other : TEXCOORD1,")]
    public void TakesTheWorldPositionFromTheInputTheShaderHasItIn(string p_Before)
    {
        var s_Lit = TerrainPixelShaderPort.Lit(Lit(p_Before), 1, 3, out var s_Failure);

        Assert.Null(s_Failure);
        // Frostbite 2's transform is for the position scaled and moved by the constant after the shader's own.
        PixelPrograms.AssertComputesAs(PixelPrograms.Compile(Terrain(p_Before, "float4 scale;", "world.xz * scale.xy + scale.zw", """
            float3 eighth = radiosity * 0.125;
            float alpha = ceil(min(max(max(max(eighth.x, eighth.y), eighth.z), asfloat(0x358637bdu)), 1) * 255) * asfloat(0x3b808081u);
            o.d = float4(eighth / alpha, alpha);
            """)), s_Lit!);
    }

    [Fact]
    public void WritesNoLightWithoutRadiosity()
    {
        var s_Unlit = TerrainPixelShaderPort.Unlit(Lit(""), out var s_Failure);

        Assert.Null(s_Failure);
        // All else, the fade by distance among it, stays.
        PixelPrograms.AssertComputesAs(PixelPrograms.Compile(Terrain("", "", "world.xz", "o.d = float4(0, 0, 0, asfloat(0x3b808081u));")), s_Unlit!);
    }

    [Fact]
    public void TakesABlackRadiosityWrittenAsAWhole()
    {
        var s_Unlit = TerrainPixelShaderPort.Unlit(PixelPrograms.Compile(c_Outputs + """
            Out main(float4 pos : SV_Position, float4 world : TEXCOORD0) { Out o; o.a = world; o.b = 0.5; o.c = 0; o.d = 0; return o; }
            """), out var s_Failure);

        Assert.Null(s_Failure);
        PixelPrograms.AssertComputesAs(PixelPrograms.Compile(c_Outputs + """
            Out main(float4 pos : SV_Position, float4 world : TEXCOORD0) { Out o; o.a = world; o.b = 0.5; o.c = 0; o.d = float4(0, 0, 0, asfloat(0x3b808081u)); return o; }
            """), s_Unlit!);
    }

    [Fact]
    public void LeavesAShaderWithoutARadiosityTargetAsItIs()
    {
        var s_Source = PixelPrograms.Compile("""
            struct Out { float4 a : SV_Target0; float4 b : SV_Target1; };
            Out main(float4 pos : SV_Position, float4 world : TEXCOORD0) { Out o; o.a = world; o.b = 0.5; return o; }
            """);

        Assert.Same(s_Source, TerrainPixelShaderPort.Unlit(s_Source, out _));
        Assert.False(TerrainPixelShaderPort.WritesRadiosity(s_Source));
        Assert.True(TerrainPixelShaderPort.WritesRadiosity(Lit("")));
    }
}
