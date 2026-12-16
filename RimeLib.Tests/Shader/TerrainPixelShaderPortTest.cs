using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Shader;
using RimeLib.Shader.Frostbite2013_2;
using SharpDX.D3DCompiler;
using Xunit;

namespace RimeLib.Tests.Shader;

/// <summary>The radiosity of what lies on the terrain: the ground itself reads its place from another input than a stone scattered on it.</summary>
public class TerrainPixelShaderPortTest
{
    private static byte[] Lit(string p_Before) => Compile($$"""
        Texture2D chroma : register(t0); Texture2D luma : register(t1); SamplerState sampler0 : register(s0);
        cbuffer external : register(b1) { float4 terrain; float4 transform; float4 translation; };
        struct Out { float4 a : SV_Target0; float4 b : SV_Target1; float4 c : SV_Target2; float4 d : SV_Target3; };
        Out main(float4 pos : SV_Position, {{p_Before}} float4 world : TEXCOORD0)
        {
            Out o;
            clip(world.w + 0.5);
            o.a = float4(terrain.xyz, 1); o.b = 0.5; o.c = float4(1, 0, 0, 0);
            float2 at = float2(dot(transform.xy, world.xz), dot(transform.zw, world.xz)) + translation.xy;
            float4 c = chroma.Sample(sampler0, at);
            o.d = float4(luma.Sample(sampler0, at).x * 16 * float3(c.y, 1 - c.x - c.y, c.x), 0);
            return o;
        }
        """);

    private static byte[] Compile(string p_Source)
    {
        using var s_Result = ShaderBytecode.Compile(p_Source, "main", "ps_5_0", ShaderFlags.OptimizationLevel3);
        return s_Result.Bytecode.Data;
    }

    private static List<ShaderInstruction> Program(byte[] p_Pixel) =>
        ShaderInstruction.Read(Dxbc.Read(p_Pixel).First(p_C => p_C.Tag is "SHEX" or "SHDR").Data).Where(p_I => !p_I.IsDeclaration).ToList();

    private static IEnumerable<ShaderInstruction> Radiosity(byte[] p_Pixel) =>
        Program(p_Pixel).Where(p_I => p_I.Operands.Count > 0 && p_I.Operands[0].Type == ShaderOperand.c_Output && p_I.Operands[0].Register == 3);

    [Theory]
    [InlineData("", 1)]
    [InlineData("float4 other : TEXCOORD1,", 2)]
    public void TakesTheWorldPositionFromTheInputTheShaderHasItIn(string p_Before, int p_Register)
    {
        var s_Lit = TerrainPixelShaderPort.Lit(Lit(p_Before), 1, 3, out var s_Failure);

        Assert.Null(s_Failure);
        var s_Scaled = Program(s_Lit!)[0];
        Assert.Equal(ShaderInstruction.c_Mad, s_Scaled.Opcode);
        Assert.Equal((ShaderOperand.c_Input, p_Register), (s_Scaled.Operands[1].Type, s_Scaled.Operands[1].Register));
        Assert.True(s_Scaled.Operands[2].IsConstant(1, 3));
        Assert.DoesNotContain(Program(s_Lit!), p_I => p_I.Operands.Any(p_O => p_O.IsConstant(1, 1)) && p_I.Operands.Any(p_O => p_O.Type == ShaderOperand.c_Input));
    }

    [Fact]
    public void WritesNoLightWithoutRadiosity()
    {
        var s_Source = Lit("");
        var s_Unlit = TerrainPixelShaderPort.Unlit(s_Source, out _);

        var s_Write = Assert.Single(Radiosity(s_Unlit!));
        Assert.Equal([0f, 0f, 0f, 1 / 255f], Enumerable.Range(0, 4).Select(i => BitConverter.UInt32BitsToSingle(s_Write.Operands[1].Literal(i))));
        // All else, the fade by distance among it, stays.
        Assert.Equal(Program(s_Source).Count - 1, Program(s_Unlit!).Count);
    }

    [Fact]
    public void TakesABlackRadiosityWrittenAsAWhole()
    {
        var s_Unlit = TerrainPixelShaderPort.Unlit(Compile("""
            struct Out { float4 a : SV_Target0; float4 b : SV_Target1; float4 c : SV_Target2; float4 d : SV_Target3; };
            Out main(float4 pos : SV_Position, float4 world : TEXCOORD0) { Out o; o.a = world; o.b = 0.5; o.c = 0; o.d = 0; return o; }
            """), out var s_Failure);

        Assert.Null(s_Failure);
        Assert.Equal(1 / 255f, BitConverter.UInt32BitsToSingle(Assert.Single(Radiosity(s_Unlit!)).Operands[1].Literal(3)));
    }

    [Fact]
    public void LeavesAShaderWithoutARadiosityTargetAsItIs()
    {
        var s_Source = Compile("""
            struct Out { float4 a : SV_Target0; float4 b : SV_Target1; };
            Out main(float4 pos : SV_Position, float4 world : TEXCOORD0) { Out o; o.a = world; o.b = 0.5; return o; }
            """);

        Assert.Same(s_Source, TerrainPixelShaderPort.Unlit(s_Source, out _));
        Assert.False(TerrainPixelShaderPort.WritesRadiosity(s_Source));
        Assert.True(TerrainPixelShaderPort.WritesRadiosity(Lit("")));
    }
}
