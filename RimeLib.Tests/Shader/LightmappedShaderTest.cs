using System.Collections.Generic;
using System.Linq;
using RimeLib.Shader;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Frostbite2013_2;
using Xunit;

namespace RimeLib.Tests.Shader;

/// <summary>A translated shader's light where its target reads a lightmap, whose slots are those the source has its own textures in.</summary>
public class LightmappedShaderTest
{
    private const string c_Outputs = """
        struct Out { float4 a : SV_Target0; float4 b : SV_Target1; float4 c : SV_Target2; float4 d : SV_Target3; };
        cbuffer viewConstants : register(b2) { float3 cameraPos : packoffset(c20); };
        """;

    private const string c_Material = """
            float3 n = texture_Texture2.Sample(material, uv.xy).xyz * 2 - 1;
            n = normalize(float3(dot(n, r0.xyz), dot(n, r1.xyz), dot(n, r2.xyz)));
            float f = pow(saturate(1.001 - dot(n, normalize(cameraPos - world.xyz))), 4);
            o.a = float4(n * 0.5 + 0.5, 0.5 * smoothness);
            o.b = float4(sqrt(texture_Texture.Sample(material, uv.xy).xyz), sqrt(lerp(0.6, 1, f) * 0.1) * specular);
        """;

    // A material with its texture where the lightmap's are, and no light of its own.
    private const string c_Source = c_Outputs + """
        Texture2D texture_Texture : register(t1); Texture2D texture_Texture2 : register(t2);
        SamplerState material : register(s0);
        static const float smoothness = 1, specular = 1;
        Out main(float4 pos : SV_Position, float4 world : TEXCOORD0, float4 r0 : TEXCOORD1, float4 r1 : TEXCOORD2, float4 r2 : TEXCOORD3, float4 uv : TEXCOORD4)
        {
            Out o;
        """ + c_Material + """
            o.c = 0;
            o.d = 0;
            return o;
        }
        """;

    /// <summary>A target shader with its lightmap's textures from <paramref name="p_Lightmap"/>, the material's from <paramref name="p_Material"/>.</summary>
    private static string Target(string p_Inputs, string p_Transform, string p_Translation, string p_Uv, int p_Lightmap, int p_LightmapSampler, int p_Material,
        int p_MaterialSampler, string p_Scales) => c_Outputs + $$"""
        Texture2D texture_lightMapIrradianceChromaTexture : register(t{{p_Lightmap}}); Texture2D texture_lightMapIrradianceLumaTexture : register(t{{p_Lightmap + 1}});
        Texture2D texture_lightMapDirectionTexture : register(t{{p_Lightmap + 2}}); Texture2D texture_lightMapSkyVisibilityTexture : register(t{{p_Lightmap + 3}});
        Texture2D texture_Texture : register(t{{p_Material}}); Texture2D texture_Texture2 : register(t{{p_Material + 1}});
        SamplerState lightmap : register(s{{p_LightmapSampler}}); SamplerState material : register(s{{p_MaterialSampler}});
        cbuffer Globals : register(b0) { float4 lightMapUvTransform; float4 lightMapUvTranslation; };
        {{p_Scales}}
        Out main(float4 pos : SV_Position, {{p_Inputs}})
        {
            Out o;
        {{c_Material}}
            float2 at = float2(dot({{p_Transform}}.xy, {{p_Uv}}), dot({{p_Transform}}.zw, {{p_Uv}})) + {{p_Translation}};
            float4 chroma = texture_lightMapIrradianceChromaTexture.Sample(lightmap, at), dir = texture_lightMapDirectionTexture.Sample(lightmap, at);
            o.c = float4(texture_lightMapSkyVisibilityTexture.Sample(lightmap, at).x, 0, 0, 0);
            float3 light = texture_lightMapIrradianceLumaTexture.Sample(lightmap, at).x * 16 * float3(chroma.y, 1 - chroma.x - chroma.y, chroma.x);
            light *= dot(float4(n * 0.5, 0.5), float4(dir.zyx * 2 - 1, 1)) / max(dir.w, 0.0001) * 0.125;
            float m = ceil(min(max(max(light.r, light.g), max(light.b, 0.000001)), 1) * 255) / 255;
            o.d = float4(light / m, m);
            return o;
        }
        """;

    // Both engines' vertex shaders compute the frame and the UV sets alike.
    private const string c_Vertex = """
        struct Vertex { float3 position : TEXCOORD0; float3 normal : TEXCOORD1; float3 tangent : TEXCOORD2; float4 uv : TEXCOORD3; float4 more : TEXCOORD4; };
        struct Out { float4 pos : SV_Position; {0} };
        Out main(Vertex v)
        {
            Out o;
            o.pos = float4(v.position, 1);
            float4 world = float4(v.position, 0), uv = v.uv, more = v.more;
            float3 b = cross(v.normal, v.tangent);
            float4 r0 = float4(v.tangent.x, b.x, v.normal.x, 0), r1 = float4(v.tangent.y, b.y, v.normal.y, 0), r2 = float4(v.tangent.z, b.z, v.normal.z, 0);
            {1}
            return o;
        }
        """;

    private static readonly Dictionary<int, VertexValue?[]> s_Vertex = new()
    {
        [0] = [new("Pos", 0), new("Pos", 1), new("Pos", 2), null],
        [1] = [new("Normal", 0), new("Normal", 1), new("Normal", 2), null],
        [2] = [new("Tangent", 0), new("Tangent", 1), new("Tangent", 2), null],
        [3] = [new("TexCoord0", 0), new("TexCoord0", 1), new("TexCoord1", 0), new("TexCoord1", 1)],
    };

    /// <param name="p_More">What the vertex holds in its fifth element, if it has one.</param>
    private static ShaderSolutionPixel Solution(string p_Pixel, string p_Outputs, string p_Writes, string? p_More) => new("ShaderRenderPath_Dx11", 0,
        PixelPrograms.Compile(p_Pixel), Vertex(c_Vertex.Replace("{0}", p_Outputs).Replace("{1}", p_Writes)),
        p_More == null ? s_Vertex : new Dictionary<int, VertexValue?[]>(s_Vertex) { [4] = Enumerable.Range(0, 4).Select(c => (VertexValue?)new VertexValue(p_More, c)).ToArray() });

    private static byte[] Vertex(string p_Source)
    {
        var s_Compilation = HlslCompiler.Compile(p_Source, "vs_5_0", "main");
        Assert.True(s_Compilation.Succeeded, string.Join("\n", s_Compilation.Diagnostics.Select(p_D => $"{p_D.Line}: {p_D.Message}")));
        return s_Compilation.Bytecode!;
    }

    private const string c_Frame = "float4 r0 : TEXCOORD1, float4 r1 : TEXCOORD2, float4 r2 : TEXCOORD3, ";

    // As Frostbite 2 compiles them: drawn alone with the place in the lightmap in constants, drawn instanced with it ahead
    // of the rest, and with the unwrap beside the first UV set.
    public static IEnumerable<object?[]> Targets =>
    [
        ["float4 world : TEXCOORD0, " + c_Frame + "float4 uv : TEXCOORD4, float4 lm : TEXCOORD5", "lightMapUvTransform", "lightMapUvTranslation.xy", "lm.xy",
            "o.world = world; o.r0 = r0; o.r1 = r1; o.r2 = r2; o.uv = uv; o.lm = more;", "RadiosityTexCoord"],
        ["float4 place : TEXCOORD0, float4 world : TEXCOORD1, float4 r0 : TEXCOORD2, float4 r1 : TEXCOORD3, float4 r2 : TEXCOORD4, float4 uv : TEXCOORD5, float4 lm : TEXCOORD6",
            "place", "uv.zw", "lm.xy", "o.place = more; o.world = world; o.r0 = r0; o.r1 = r1; o.r2 = r2; o.uv = uv; o.lm = more.zwxy;", "InstanceUserData0"],
        ["float4 world : TEXCOORD0, " + c_Frame + "float4 uv : TEXCOORD4", "lightMapUvTransform", "lightMapUvTranslation.xy", "uv.zw",
            "o.world = world; o.r0 = r0; o.r1 = r1; o.r2 = r2; o.uv = uv;", null],
    ];

    [Theory]
    [MemberData(nameof(Targets))]
    public void ReadsTheLightmapWhereTheTargetDoes(string p_Inputs, string p_Transform, string p_Translation, string p_Uv, string p_Writes, string? p_More)
    {
        var s_Source = Solution(c_Source, "float4 world : TEXCOORD0; " + c_Frame.Replace(", ", "; ") + "float4 uv : TEXCOORD4;",
            "o.world = world; o.r0 = r0; o.r1 = r1; o.r2 = r2; o.uv = uv;", null);
        var s_Target = Solution(Target(p_Inputs, p_Transform, p_Translation, p_Uv, 1, 0, 5, 1, "static const float smoothness = 1, specular = 1;"),
            string.Join(" ", p_Inputs.Split(", ").Select(p_I => p_I + ";")), p_Writes, p_More);

        var s_Translated = new ShaderDatabaseConverter().Translate(s_Source, s_Target, out var s_Failure);

        Assert.Null(s_Failure);
        // The source's textures stay where its constants bind them; the lightmap's follow, read through a sampler of their own.
        Assert.Equal(new Dictionary<int, int> { [1] = 3, [2] = 4, [3] = 5, [4] = 6 }, s_Translated!.Textures.OrderBy(p_T => p_T.Key).ToDictionary());
        Assert.Equal(new Dictionary<int, int> { [0] = 1 }, s_Translated.Samplers.ToDictionary());
        Assert.Empty(s_Translated.Passed);
        // Read where the target reads it, with the smoothness and the specular on the target's scale.
        PixelPrograms.AssertComputesAs(PixelPrograms.Compile(Target(p_Inputs, p_Transform, p_Translation, p_Uv, 3, 1, 1, 0,
            "static const float smoothness = 0.5, specular = asfloat(0x3eb15cacu);")), s_Translated.Bytecode);
    }
}
