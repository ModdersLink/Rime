using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimeLib.Shader;
using RimeLib.Shader.Frostbite2013_2;
using Xunit;

namespace RimeLib.Tests.Shader;

public class DecalPixelShaderTest
{
    private const uint c_PixelShader50 = 0x50, c_DclOutput = 101, c_Ret = 62;

    /// <summary>The signature of an engine's g-buffer pixel shader: one whole target after the other, then their name.</summary>
    private static byte[] Signature(int p_Targets)
    {
        var s_Words = new List<uint> { (uint)p_Targets, 8 };
        for (var i = 0; i < p_Targets; i++)
            s_Words.AddRange([(uint)(8 + p_Targets * 24), (uint)i, 0, 3, (uint)i, 0xF]);
        return [.. s_Words.SelectMany(BitConverter.GetBytes), .. Encoding.ASCII.GetBytes("SV_Target\0\0\0")];
    }

    /// <summary>A shader that writes each target with zeros.</summary>
    private static byte[] Shader(int p_Targets)
    {
        var s_Program = Enumerable.Range(0, p_Targets).Select(i => new ShaderInstruction { Tokens = [c_DclOutput | 3 << 24, .. ShaderOperand.Output(i, 15).Tokens] })
            .Concat(Enumerable.Range(0, p_Targets).Select(i => ShaderInstruction.Of(ShaderInstruction.c_Mov, false, ShaderOperand.Output(i, 15), ShaderOperand.Literals(0, 0, 0, 0))))
            .Append(new ShaderInstruction { Tokens = [c_Ret | 1 << 24] }).ToList();
        return Dxbc.Write([("OSGN", Signature(p_Targets)), ("SHEX", ShaderInstruction.Write(BitConverter.GetBytes(c_PixelShader50), s_Program))]);
    }

    [Fact]
    public void AnOpaqueDecalCoversAllBelowInTwoTargets()
    {
        var s_Chunks = Dxbc.Read(DecalPixelShader.Cover(Shader(4)));

        Assert.Equal(Signature(2), s_Chunks.Single(p_C => p_C.Tag == "OSGN").Data);
        var s_Program = ShaderInstruction.Read(s_Chunks.Single(p_C => p_C.Tag == "SHEX").Data);
        Assert.Equal(2, s_Program.Count(p_I => p_I.Opcode == c_DclOutput));
        // Its own two colours, then the cover of each, last.
        var s_Writes = s_Program.Where(p_I => p_I.Opcode == ShaderInstruction.c_Mov).Select(p_I => (p_I.Operands[0].Register, p_I.Operands[0].Mask, p_I.Operands[1].Literal(3))).ToList();
        Assert.Equal([(0, 15, 0u), (1, 15, 0u), (0, 8, BitConverter.SingleToUInt32Bits(1)), (1, 8, BitConverter.SingleToUInt32Bits(1))], s_Writes);
        Assert.Equal((int)c_Ret, s_Program[^1].Opcode);
    }
}
