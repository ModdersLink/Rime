using System.Collections.Generic;
using System.Linq;
using fb;
using RimeLib.Mesh.Frostbite2_0;
using RimeLib.Mesh.Sets;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Frostbite2_0.Frostbite;
using RimeLib.Shader.Frostbite2_0.Frostbite.Functions;
using RimeLib.Shader.Frostbite2_0.Frostbite.Shaders;
using RimeLib.Shader.Frostbite2_0.Frostbite.Solutions;
using SharpDX.Direct3D11;
using SharpDX.DXGI;
using SharpDX.Mathematics.Interop;
using FrostbiteConstant = RimeLib.Shader.Frostbite2_0.Frostbite.ShaderConstant;

namespace RimeLib.Shader.Frostbite2_0;

/// <summary>
/// Builds the surfaces of the pictures in sights. They need no template: their programs are compiled from the HLSL here,
/// and nothing in the database comes from the game.
/// </summary>
public partial class SurfaceCodec
{
    // The flag of a surface with programs for the color pass.
    const byte c_ColorPass = 1;

    // How many vectors of its light probe an instance has before its world transform.
    const int c_ProbeVectors = 4;

    // The states in which the game draws the transparent parts of a rigid mesh, and the vertex program of each.
    static readonly (ShaderObjectLighting Lighting, ShaderInstancingMethod Instancing, int VertexProgram)[] ReticleStates =
    [
        (ShaderObjectLighting.ShaderObjectLighting_None, ShaderInstancingMethod.ShaderInstancingMethod_None, 0),
        (ShaderObjectLighting.ShaderObjectLighting_None, ShaderInstancingMethod.ShaderInstancingMethod_DxBuffer, 1),
        (ShaderObjectLighting.ShaderObjectLighting_LightProbe, ShaderInstancingMethod.ShaderInstancingMethod_None, 0),
        (ShaderObjectLighting.ShaderObjectLighting_LightProbe, ShaderInstancingMethod.ShaderInstancingMethod_DxBuffer, 2)
    ];

    const string c_SingleTransform = """
        cbuffer functionConstants : register(b0)
        {
            float4 worldMatrix[4];
        };

        float4 worldRow(uint row, uint instance)
        {
            return worldMatrix[row];
        }
        """;

    static string InstanceTransform(int p_VectorsBefore) => $$"""
        cbuffer functionConstants : register(b0)
        {
            float firstInstance;
            float vectorsPerInstance;
        };

        Buffer<float4> instances : register(t0);

        float4 worldRow(uint row, uint instance)
        {
            return instances.Load(uint(firstInstance) + instance * uint(vectorsPerInstance) + {{p_VectorsBefore}} + row);
        }
        """;

    static string VertexSource(string p_Transform) => $$"""
        cbuffer viewConstants : register(b2)
        {
            float4 viewProjectionFromCamera[4] : packoffset(c15);
            float3 cameraPosition : packoffset(c20);
            float3 fogStartEndMost : packoffset(c21);
        };

        {{p_Transform}}

        float fromCamera(float3 position, uint axis, uint instance)
        {
            float4 row = worldRow(axis, instance);
            return dot(position, row.xyz) + (row.w - cameraPosition[axis]);
        }

        void Main(float3 position : TEXCOORD0, float2 uv : TEXCOORD1, uint instance : SV_InstanceID, out float4 projected : SV_Position, out float3 uvAndFade : TEXCOORD0)
        {
            float4 place = float4(fromCamera(position, 0, instance), fromCamera(position, 1, instance), fromCamera(position, 2, instance), 1);
            projected.x = dot(place, viewProjectionFromCamera[0]);
            projected.y = dot(place, viewProjectionFromCamera[1]);
            projected.z = dot(place, viewProjectionFromCamera[2]);
            projected.w = dot(place, viewProjectionFromCamera[3]);

            float fog = saturate((projected.w - fogStartEndMost.x) / (fogStartEndMost.y - fogStartEndMost.x));
            uvAndFade = float3(uv, 1 - min(fog, fogStartEndMost.z));
        }
        """;

    // The game adds the color as it is and darkens what is behind by the alpha.
    const string c_ReticlePixel = """
        cbuffer externalConstants : register(b1)
        {
            float3 color;
        };

        Texture2D picture : register(t1);
        SamplerState pictureSampler : register(s0);

        float4 Main(float4 projected : SV_Position, float3 uvAndFade : TEXCOORD0) : SV_Target0
        {
            float solid = picture.Sample(pictureSampler, uvAndFade.xy).r * uvAndFade.z;
            return float4(5 * color * solid, solid);
        }
        """;

    SurfaceDatabase BuildReticle(SurfaceDatabaseRequest p_Request)
    {
        var s_Layout = new MeshSetCodec().AuthoredFormat(MeshKind.Rigid, true)!.Value.Layout;
        var s_Container = CreateContainer();
        foreach (var s_Path in DrawPaths)
            s_Container.Databases.Add(s_Path, ReticleDatabase(s_Path, s_Layout, p_Request.Surfaces));

        s_Container.Serialize(out var s_Data);
        return new SurfaceDatabase(s_Data!, [], []);
    }

    ShaderDatabase ReticleDatabase(ShaderRenderPath p_Path, VertexLayout p_Layout, IReadOnlyList<PrivateSurface> p_Surfaces)
    {
        var s_Declaration = MeshSetCodec.Declaration(p_Layout.Elements, [new VertexStream(p_Layout.Stride, VertexClassification.PerVertex)]);
        var s_ShaderModel = p_Path == ShaderRenderPath.ShaderRenderPath_Dx11 ? "5_0" : "4_1";
        var s_Vertex = $"vs_{s_ShaderModel}";

        var s_Database = new ShaderDatabase
        {
            RenderPath = p_Path,
            Constants = [new(), new() { ConstantCount = 4 }, new() { ConstantCount = 1 }, ReticleParameters()],
            ConstantFunctions =
            [
                new(),
                ConstantFunction(ShaderConstantFunction.ShaderConstantFunction_WorldMatrix, 4),
                ConstantFunction(ShaderConstantFunction.ShaderConstantFunction_DxVectorBufferOffsets, 1)
            ],
            TextureFunctions = [new()],
            VertexPermutations =
            [
                ReticleVertex(s_Vertex, c_SingleTransform, 1, p_Layout),
                ReticleVertex(s_Vertex, InstanceTransform(0), 2, p_Layout),
                ReticleVertex(s_Vertex, InstanceTransform(c_ProbeVectors), 2, p_Layout)
            ],
            PixelPermutations = [Permutation(new PixelShaderPermutation(), $"ps_{s_ShaderModel}", c_ReticlePixel)],
            Declarations = [new() { Hash = s_Declaration.Hash, Desc = s_Declaration }]
        };

        foreach (var s_Surface in p_Surfaces)
        {
            var s_Info = new SurfaceShaderInfo { Key = GetSurfaceKey(s_Surface.Name), SurfaceShaderType = SurfaceShaderType.SurfaceShaderType_Transparent, Flags = c_ColorPass };
            foreach (var (s_Lighting, s_Instancing, s_VertexProgram) in ReticleStates)
            {
                var s_State = new ShaderSolutionState
                {
                    SurfaceShaderNameHash = s_Info.Key,
                    GeometryDeclarationHash = s_Declaration.Hash,
                    GeometrySpace = ShaderGeometrySpace.ShaderGeometrySpace_ObjectScaled,
                    InstancingMethod = s_Instancing,
                    ObjectLighting = s_Lighting,
                    OutdoorLightEnable = true,
                    OutdoorLightMultisampleCount = 1
                };

                s_Info.SolutionIndices.Add(checked((ushort)s_Database.Solutions.Count));
                s_Database.Solutions.Add(new ShaderSolution
                {
                    StateHash = s_State.Hash,
                    State = s_State,
                    Flags = c_GammaCorrection,
                    SurfaceType = SurfaceShaderType.SurfaceShaderType_Transparent,
                    BlendMode = ShaderBlendMode.ShaderBlendMode_Lerp,
                    VertexPermutationIndex = s_VertexProgram,
                    PixelPermutationIndex = 0,
                    VertexConstantsIndex = 0,
                    PixelConstantsIndex = 3
                });
            }

            s_Database.ShaderInfos.Add(s_Info);
        }

        return s_Database;
    }

    static ShaderConstantFunctionData ConstantFunction(ShaderConstantFunction p_Function, byte p_Vectors) => new()
    {
        Constants = [new() { Function = p_Function, Parameter = byte.MaxValue, ArraySize = 1, VectorCount = p_Vectors }]
    };

    /// <summary>What the pixel program reads: the color and the picture of the material. Around the picture is nothing.</summary>
    static FrostbiteConstant ReticleParameters()
    {
        var s_Sampler = SamplerStateDescription.Default();
        s_Sampler.Filter = Filter.Anisotropic;
        s_Sampler.AddressU = s_Sampler.AddressV = s_Sampler.AddressW = TextureAddressMode.Border;
        s_Sampler.BorderColor = new RawColor4(0, 0, 0, 0);
        s_Sampler.MaximumAnisotropy = 1;

        return new FrostbiteConstant
        {
            ExternalValues = [new() { Name = c_ColorParameter, Handle = RimeLib.Frostbite.Utils.HashQuickLowerCase(c_ColorParameter), ArraySize = 1, Size = 3 }],
            ExternalTextures = [new() { Name = c_DiffuseParameter, Handle = RimeLib.Frostbite.Utils.HashQuickLowerCase(c_DiffuseParameter), Index = 1 }],
            Samplers = [new() { Desc = s_Sampler }]
        };
    }

    /// <summary>A vertex program with the transform, which reads its constant and constant function blocks from the same index.</summary>
    static VertexShaderPermutation ReticleVertex(string p_Profile, string p_Transform, int p_Constants, VertexLayout p_Layout)
    {
        var s_Permutation = Permutation(new VertexShaderPermutation(), p_Profile, VertexSource(p_Transform));
        s_Permutation.ConstantIndex = s_Permutation.ConstantFunctionIndex = p_Constants;
        s_Permutation.InputSignatureBytecode = Dxbc.Write(Dxbc.Read(s_Permutation.ShaderBytecode).Where(p_C => p_C.Tag == "ISGN").ToList());

        // A format of three halves does not exist, so the position takes the binormal sign after it along.
        int Offset(VertexUsage p_Usage) => p_Layout.Elements.Single(p_E => p_E.Usage == p_Usage).Offset;
        s_Permutation.Elements =
        [
            new InputElement("TEXCOORD", 0, Format.R16G16B16A16_Float, Offset(VertexUsage.Pos), 0),
            new InputElement("TEXCOORD", 1, Format.R16G16_Float, Offset(VertexUsage.TexCoord0), 0)
        ];
        return s_Permutation;
    }

    static T Permutation<T>(T p_Permutation, string p_Profile, string p_Source) where T : ShaderPermutation
    {
        var s_Compilation = HlslCompiler.Compile(p_Source, p_Profile, p_SourceName: "Reticle");
        if (!s_Compilation.Succeeded)
            throw new BuildException(BuildError.ShaderGeneration, $"The {p_Profile} program of a reticle does not compile: " +
                string.Join("; ", s_Compilation.Diagnostics.Select(p_D => $"{p_D.Line}: {p_D.Message}")), Profile: p_Profile);

        p_Permutation.SetProgram(s_Compilation.Bytecode!);
        return p_Permutation;
    }
}
