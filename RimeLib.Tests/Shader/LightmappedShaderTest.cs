using System.Collections.Generic;
using System.Linq;
using RimeShaderEditor;
using RimeShaderEditor.Emit;
using RimeShaderEditor.Translate;
using SharpDX.D3DCompiler;
using Xunit;

namespace RimeLib.Tests.Shader;

/// <summary>A translated shader's light where its target reads a lightmap, whose slots are those the source has its own textures in.</summary>
public class LightmappedShaderTest
{
    private const string c_Outputs = """
        struct Out { float4 a : SV_Target0; float4 b : SV_Target1; float4 c : SV_Target2; float4 d : SV_Target3; };
        cbuffer viewConstants : register(b2) { float3 cameraPos : packoffset(c20); };
        """;

    // A material with its texture where the lightmap's are, and no light of its own.
    private const string c_Source = c_Outputs + """
        Texture2D texture_Texture : register(t1); Texture2D texture_Texture2 : register(t2);
        SamplerState sampler0 : register(s0);
        Out main(float4 pos : SV_Position, float4 world : TEXCOORD0, float4 r0 : TEXCOORD1, float4 r1 : TEXCOORD2, float4 r2 : TEXCOORD3, float4 uv : TEXCOORD4)
        {
            Out o;
            float3 n = texture_Texture2.Sample(sampler0, uv.xy).xyz * 2 - 1;
            n = normalize(float3(dot(n, r0.xyz), dot(n, r1.xyz), dot(n, r2.xyz)));
            float f = pow(saturate(1.001 - dot(n, normalize(cameraPos - world.xyz))), 4);
            o.a = float4(n * 0.5 + 0.5, 0.5);
            o.b = float4(sqrt(texture_Texture.Sample(sampler0, uv.xy).xyz), sqrt(lerp(0.6, 1, f) * 0.1));
            o.c = 0;
            o.d = float4(0, 0, 0, 1.0 / 255);
            return o;
        }
        """;

    private static string Target(string p_Inputs, string p_Transform, string p_Translation, string p_Uv) => c_Outputs + $$"""
        Texture2D texture_lightMapIrradianceChromaTexture : register(t1); Texture2D texture_lightMapIrradianceLumaTexture : register(t2);
        Texture2D texture_lightMapDirectionTexture : register(t3); Texture2D texture_lightMapSkyVisibilityTexture : register(t4);
        Texture2D texture_Texture : register(t5); Texture2D texture_Texture2 : register(t6);
        SamplerState sampler0 : register(s0); SamplerState sampler1 : register(s1);
        cbuffer Globals : register(b0) { float4 lightMapUvTransform; float4 lightMapUvTranslation; };
        Out main(float4 pos : SV_Position, {{p_Inputs}})
        {
            Out o;
            float3 n = texture_Texture2.Sample(sampler1, uv.xy).xyz * 2 - 1;
            n = normalize(float3(dot(n, r0.xyz), dot(n, r1.xyz), dot(n, r2.xyz)));
            float f = pow(saturate(1.001 - dot(n, normalize(cameraPos - world.xyz))), 4);
            o.a = float4(n * 0.5 + 0.5, 0.5);
            o.b = float4(sqrt(texture_Texture.Sample(sampler1, uv.xy).xyz), sqrt(lerp(0.6, 1, f) * 0.1));
            float2 at = float2(dot({{p_Transform}}.xy, {{p_Uv}}), dot({{p_Transform}}.zw, {{p_Uv}})) + {{p_Translation}};
            float4 chroma = texture_lightMapIrradianceChromaTexture.Sample(sampler0, at), dir = texture_lightMapDirectionTexture.Sample(sampler0, at);
            o.c = float4(texture_lightMapSkyVisibilityTexture.Sample(sampler0, at).x, 0, 0, 0);
            float3 light = texture_lightMapIrradianceLumaTexture.Sample(sampler0, at).x * 16 * float3(chroma.y, 1 - chroma.x - chroma.y, chroma.x);
            light *= dot(float4(n * 0.5, 0.5), float4(dir.zyx * 2 - 1, 1)) / max(dir.w, 0.0001) * 0.125;
            float m = ceil(min(max(max(light.r, light.g), max(light.b, 0.000001)), 1) * 255) / 255;
            o.d = float4(light / m, m);
            return o;
        }
        """;

    // As Frostbite 2 compiles them: drawn alone with the place in the lightmap in constants, drawn instanced with it ahead
    // of the rest, and with the unwrap beside the first UV set.
    private const string c_Frame = "float4 r0 : TEXCOORD1, float4 r1 : TEXCOORD2, float4 r2 : TEXCOORD3, ";

    public static IEnumerable<object[]> Targets =>
    [
        [Target("float4 world : TEXCOORD0, " + c_Frame + "float4 uv : TEXCOORD4, float4 lm : TEXCOORD5", "lightMapUvTransform", "lightMapUvTranslation.xy", "lm.xy")],
        [Target("float4 place : TEXCOORD0, float4 world : TEXCOORD1, float4 r0 : TEXCOORD2, float4 r1 : TEXCOORD3, float4 r2 : TEXCOORD4, float4 uv : TEXCOORD5, float4 lm : TEXCOORD6", "place", "uv.zw", "lm.xy")],
        [Target("float4 world : TEXCOORD0, " + c_Frame + "float4 uv : TEXCOORD4", "lightMapUvTransform", "lightMapUvTranslation.xy", "uv.zw")],
    ];

    [Theory]
    [MemberData(nameof(Targets))]
    public void ReadsTheLightmapWhereTheTargetDoes(string p_Target)
    {
        var s_Target = Compile(p_Target);
        var s_Result = ShaderRetargeter.Retarget(Compile(c_Source), null, new Dictionary<int, (string, int, bool)?[]>(), s_Target, new(null, null));

        Assert.Null(s_Result.Failure);
        Assert.False(s_Result.LightmapTermMissing);
        // The source's textures stay where its constants bind them; the lightmap's follow, read through a sampler of their own.
        Assert.Equal(new Dictionary<int, int> { [1] = 3, [2] = 4, [3] = 5, [4] = 6 }, s_Result.Textures.OrderBy(p_T => p_T.Key).ToDictionary());
        Assert.Equal(new Dictionary<int, int> { [0] = 1 }, s_Result.Samplers.ToDictionary());
        var s_Textures = DxbcSignature.ReadResources(s_Result.Bytecode!).Where(p_R => p_R.IsTexture).ToDictionary(p_R => p_R.Register, p_R => p_R.Name);
        Assert.Equal(["texture_Texture", "texture_Texture2"], new[] { 1, 2 }.Select(p_R => s_Textures[p_R]));
        Assert.Equal("texture_lightMapIrradianceChromaTexture", s_Textures[3]);
        Assert.Equal("texture_lightMapSkyVisibilityTexture", s_Textures[6]);
        Assert.Equal(Coordinate(s_Target), Coordinate(s_Result.Bytecode!));
    }

    /// <summary>The operands of the two dots and the sum the lightmap's coordinate is made of, in the order of the code but for a product's factors.</summary>
    private static List<string> Coordinate(byte[] p_Shader)
    {
        using var s_Bytecode = new ShaderBytecode(p_Shader);
        var s_Code = DxbcAsm.Parse(s_Bytecode.Disassemble().Split('\n').Select(p_L => p_L.TrimEnd('\r')));
        var s_Dots = s_Code.Where(p_I => p_I.Opcode == "dp2" && p_I.Sources.All(p_S => p_S.Kind is OperandKind.Input or OperandKind.ConstBuffer)).ToList();
        var s_Sum = s_Code.Skip(s_Code.IndexOf(s_Dots[^1])).First(p_I => p_I.Opcode == "add");
        return s_Dots.Select(p_D => string.Join(" ", p_D.Sources.Select(p_S => p_S.ToString()).Order()))
            .Append(s_Sum.Sources.Single(p_S => p_S.Kind != OperandKind.Temp).ToString()).ToList();
    }

    private static byte[] Compile(string p_Hlsl)
    {
        using var s_Result = ShaderBytecode.Compile(p_Hlsl, "main", "ps_5_0", ShaderFlags.OptimizationLevel3);
        return s_Result.Bytecode.Data;
    }
}
