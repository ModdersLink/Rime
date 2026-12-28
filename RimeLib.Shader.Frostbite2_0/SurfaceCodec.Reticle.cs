using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Content.Mounting;
using RimeLib.Mesh.Frostbite2_0;
using RimeLib.Mesh.Sets;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Frostbite2_0.Frostbite;
using RimeLib.Shader.Frostbite2_0.Frostbite.Functions;
using RimeLib.Shader.Frostbite2_0.Frostbite.ShaderConstants;
using RimeLib.Shader.Frostbite2_0.Frostbite.Shaders;
using RimeLib.Shader.Frostbite2_0.Frostbite.Solutions;
using SharpDX.Direct3D11;
using SharpDX.DXGI;
using SharpDX.Mathematics.Interop;
using FrostbiteConstant = RimeLib.Shader.Frostbite2_0.Frostbite.ShaderConstant;
using ShaderConstantFunction = Rime.Serialization.Frostbite2_0.ShaderConstantFunction;
using ShaderInstancingMethod = Rime.Serialization.Frostbite2_0.ShaderInstancingMethod;
using ShaderRenderPath = Rime.Serialization.Frostbite2_0.ShaderRenderPath;
using SurfaceShaderType = Rime.Serialization.Frostbite2_0.SurfaceShaderType;

namespace RimeLib.Shader.Frostbite2_0;

/// <summary>
/// Builds the surfaces of the pictures in sights and of the dark edge around them. They need no template: their programs
/// are compiled from the HLSL here, and nothing in the database comes from the game.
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

    /// <summary>
    /// What the vertex programs read after the position, the two values that they make of this input for the pixel program,
    /// and the pixel program.
    /// </summary>
    sealed record ReticleProgram(VertexUsage Usage, Format Format, string Type, string Value, string Pixel);

    static readonly ReticleProgram s_Picture = new(VertexUsage.TexCoord0, Format.R16G16_Float, "float2", "input", c_ReticlePixel);

    // The edge is as dark as the color is black. The marks that a scope has in the same subset are white or have no alpha.
    static readonly ReticleProgram s_LensEdge = new(VertexUsage.Color0, Format.R8G8B8A8_UNorm, "float4", "float2(input.a * (1 - input.r), 0)", c_EdgePixel);

    static string VertexSource(string p_Transform, ReticleProgram p_Program) => $$"""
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

        void Main(float3 position : TEXCOORD0, {{p_Program.Type}} input : TEXCOORD1, uint instance : SV_InstanceID, out float4 projected : SV_Position, out float3 valueAndFade : TEXCOORD0)
        {
            float4 place = float4(fromCamera(position, 0, instance), fromCamera(position, 1, instance), fromCamera(position, 2, instance), 1);
            projected.x = dot(place, viewProjectionFromCamera[0]);
            projected.y = dot(place, viewProjectionFromCamera[1]);
            projected.z = dot(place, viewProjectionFromCamera[2]);
            projected.w = dot(place, viewProjectionFromCamera[3]);

            float fog = saturate((projected.w - fogStartEndMost.x) / (fogStartEndMost.y - fogStartEndMost.x));
            valueAndFade = float3({{p_Program.Value}}, 1 - min(fog, fogStartEndMost.z));
        }
        """;

    // The game adds the color as it is and darkens what is behind by the alpha. A thermal view gives every color another
    // one and makes this violet a bright yellow, as for the reticles of the game.
    const string c_ReticlePixel = """
        cbuffer externalConstants : register(b1)
        {
            float3 color;
            float4 thermal;
        };

        Texture2D picture : register(t1);
        SamplerState pictureSampler : register(s0);

        float4 Main(float4 projected : SV_Position, float3 uvAndFade : TEXCOORD0) : SV_Target0
        {
            float isThermal = saturate(thermal.w);
            float solid = picture.Sample(pictureSampler, uvAndFade.xy).r;
            solid = lerp(solid, saturate(3 * solid), isThermal) * uvAndFade.z;
            return float4(lerp(5 * color, float3(0.1, 0, 0.1), isThermal) * solid, solid);
        }
        """;

    // A thermal view has no dark edge.
    const string c_EdgePixel = """
        cbuffer externalConstants : register(b1)
        {
            float4 thermal;
        };

        float4 Main(float4 projected : SV_Position, float3 darkAndFade : TEXCOORD0) : SV_Target0
        {
            return float4(0, 0, 0, darkAndFade.x * darkAndFade.z * (1 - saturate(thermal.w)));
        }
        """;

    SurfaceDatabase BuildReticle(IEngineMounter p_Mounter, SurfaceDatabaseRequest p_Request)
    {
        var s_Layout = new MeshSetCodec().AuthoredFormat(MeshKind.Rigid, true)!.Value.Layout;
        var s_EdgeLayout = p_Request.LensEdge is { } s_Edge ? EdgeLayout(p_Mounter, s_Edge) : null;
        var s_Container = CreateContainer();
        foreach (var s_Path in DrawPaths)
        {
            var s_Database = ReticleDatabase(s_Path);
            AddReticleSurfaces(s_Database, s_Layout, s_Picture, ReticleParameters(), p_Request.Surfaces.Select(p_S => p_S.Name));
            if (s_EdgeLayout != null)
                AddReticleSurfaces(s_Database, s_EdgeLayout, s_LensEdge, new() { ExternalValues = [ExternalVector(c_ThermalParameter, 4)] }, [p_Request.LensEdge!.Surface]);

            s_Container.Databases.Add(s_Path, s_Database);
        }

        s_Container.Serialize(out var s_Data);
        return new SurfaceDatabase(s_Data!, [], []);
    }

    /// <summary>The vertices of the subsets that show the edge. All scopes of the game have the same.</summary>
    static VertexLayout EdgeLayout(IEngineMounter p_Mounter, LensEdge p_Edge)
    {
        if (!p_Mounter.TryGetResource(p_Edge.Mesh, out var s_Resource))
            throw new BuildException(BuildError.DependencyMissing, $"The model {p_Edge.Mesh} is not in the mounted game.");

        var s_Layouts = new MeshSetCodec().Decode(MeshSetPayload.Read(s_Resource.FirstVariant)).Lods
            .SelectMany(p_Lod => p_Lod.Subsets.Where((p_S, i) => !MeshGeometry.IsDepthOnly(p_Lod, i) && p_Edge.Materials.Contains((int)p_S.MaterialIndex)))
            .Select(p_S => VertexLayout.OneStream(p_S)).Distinct().ToList();
        if (s_Layouts is not [{ } s_Layout] || s_Layout.Elements.All(p_E => p_E.Usage != VertexUsage.Color0))
            throw new BuildException(BuildError.Unsupported, $"The edge of the lens in {p_Edge.Mesh} has no vertex colors in one layout.");

        return s_Layout;
    }

    static ShaderDatabase ReticleDatabase(ShaderRenderPath p_Path) => new()
    {
        RenderPath = p_Path,
        Constants = [new(), new() { ConstantCount = 4 }, new() { ConstantCount = 1 }],
        ConstantFunctions =
        [
            new(),
            ConstantFunction(ShaderConstantFunction.ShaderConstantFunction_WorldMatrix, 4),
            ConstantFunction(ShaderConstantFunction.ShaderConstantFunction_DxVectorBufferOffsets, 1)
        ],
        TextureFunctions = [new()]
    };

    void AddReticleSurfaces(ShaderDatabase p_Database, VertexLayout p_Layout, ReticleProgram p_Program, FrostbiteConstant p_Parameters, IEnumerable<string> p_Surfaces)
    {
        var s_Declaration = MeshSetCodec.Declaration(p_Layout.Elements, [new VertexStream(p_Layout.Stride, VertexClassification.PerVertex)]);
        var s_ShaderModel = p_Database.RenderPath == ShaderRenderPath.ShaderRenderPath_Dx11 ? "5_0" : "4_1";
        var s_FirstVertex = p_Database.VertexPermutations.Count;
        var s_Pixel = p_Database.PixelPermutations.Count;
        var s_Parameters = p_Database.Constants.Count;

        foreach (var (s_Transform, s_Constants) in new[] { (c_SingleTransform, 1), (InstanceTransform(0), 2), (InstanceTransform(c_ProbeVectors), 2) })
            p_Database.VertexPermutations.Add(ReticleVertex($"vs_{s_ShaderModel}", s_Transform, s_Constants, p_Layout, p_Program));

        p_Database.PixelPermutations.Add(Permutation(new PixelShaderPermutation(), $"ps_{s_ShaderModel}", p_Program.Pixel));
        p_Database.Constants.Add(p_Parameters);
        p_Database.Declarations.Add(new() { Hash = s_Declaration.Hash, Desc = s_Declaration });

        foreach (var s_Surface in p_Surfaces)
        {
            var s_Info = new SurfaceShaderInfo { Key = GetSurfaceKey(s_Surface), SurfaceShaderType = SurfaceShaderType.SurfaceShaderType_Transparent, Flags = c_ColorPass };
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

                s_Info.SolutionIndices.Add(checked((ushort)p_Database.Solutions.Count));
                p_Database.Solutions.Add(new ShaderSolution
                {
                    StateHash = s_State.Hash,
                    State = s_State,
                    Flags = c_GammaCorrection,
                    SurfaceType = SurfaceShaderType.SurfaceShaderType_Transparent,
                    BlendMode = ShaderBlendMode.ShaderBlendMode_Lerp,
                    VertexPermutationIndex = s_FirstVertex + s_VertexProgram,
                    PixelPermutationIndex = s_Pixel,
                    VertexConstantsIndex = 0,
                    PixelConstantsIndex = s_Parameters
                });
            }

            p_Database.ShaderInfos.Add(s_Info);
        }
    }

    static ShaderConstantFunctionData ConstantFunction(ShaderConstantFunction p_Function, byte p_Vectors) => new()
    {
        Constants = [new() { Function = p_Function, Parameter = byte.MaxValue, ArraySize = 1, VectorCount = p_Vectors }]
    };

    static ExternalValueConstant ExternalVector(string p_Name, byte p_Size) => new()
    {
        Name = p_Name, Handle = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name), ArraySize = 1, Size = p_Size
    };

    /// <summary>What the pixel program of a picture reads: the color and the picture of the material, and the thermal view. Around the picture is nothing.</summary>
    static FrostbiteConstant ReticleParameters()
    {
        var s_Sampler = SamplerStateDescription.Default();
        s_Sampler.Filter = Filter.Anisotropic;
        s_Sampler.AddressU = s_Sampler.AddressV = s_Sampler.AddressW = TextureAddressMode.Border;
        s_Sampler.BorderColor = new RawColor4(0, 0, 0, 0);
        s_Sampler.MaximumAnisotropy = 1;

        return new FrostbiteConstant
        {
            ExternalValues = [ExternalVector(c_ColorParameter, 3), ExternalVector(c_ThermalParameter, 4)],
            ExternalTextures = [new() { Name = c_DiffuseParameter, Handle = RimeLib.Frostbite.Utils.HashQuickLowerCase(c_DiffuseParameter), Index = 1 }],
            Samplers = [new() { Desc = s_Sampler }]
        };
    }

    /// <summary>A vertex program with the transform, which reads its constant and constant function blocks from the same index.</summary>
    static VertexShaderPermutation ReticleVertex(string p_Profile, string p_Transform, int p_Constants, VertexLayout p_Layout, ReticleProgram p_Program)
    {
        var s_Permutation = Permutation(new VertexShaderPermutation(), p_Profile, VertexSource(p_Transform, p_Program));
        s_Permutation.ConstantIndex = s_Permutation.ConstantFunctionIndex = p_Constants;
        s_Permutation.InputSignatureBytecode = Dxbc.Write(Dxbc.Read(s_Permutation.ShaderBytecode).Where(p_C => p_C.Tag == "ISGN").ToList());

        // A format of three halves does not exist, so the position takes the binormal sign after it along.
        int Offset(VertexUsage p_Usage) => p_Layout.Elements.Single(p_E => p_E.Usage == p_Usage).Offset;
        s_Permutation.Elements =
        [
            new InputElement("TEXCOORD", 0, Format.R16G16B16A16_Float, Offset(VertexUsage.Pos), 0),
            new InputElement("TEXCOORD", 1, p_Program.Format, Offset(p_Program.Usage), 0)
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
