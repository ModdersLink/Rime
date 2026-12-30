using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using RimeLib.Shader;
using RimeLib.Shader.Frostbite2013_2;

namespace RimeLib.Tests.Shader;

public class VertexShaderPortTest
{
    private const uint c_DclInput = 95, c_Ret = 62;

    /// <summary>A vertex shader of nine inputs that hands on the first and, as given, one of an instance's two values.</summary>
    private static byte[] Shader(uint p_Read)
    {
        static uint[] Input(uint p_Register) => [c_DclInput | 3 << 24, 0x001010F2, p_Register];
        static ShaderInstruction Move(uint p_To, uint p_From) => ShaderInstruction.Of(ShaderInstruction.c_Mov, false,
            new ShaderOperand { Tokens = [0x001020F2, p_To] }, new ShaderOperand { Tokens = [0x00101E46, p_From] });

        List<ShaderInstruction> s_Program =
        [
            new() { Tokens = Input(0) }, new() { Tokens = Input(p_Read) }, Move(0, 0), Move(1, p_Read), new() { Tokens = [c_Ret | 1 << 24] },
        ];
        var s_Signature = new byte[8 + 9 * 24];
        BitConverter.TryWriteBytes(s_Signature, 9);
        return Dxbc.Write([("ISGN", s_Signature), ("SHEX", ShaderInstruction.Write([0x50, 0, 1, 0, 0, 0, 0, 0], s_Program))]);
    }

    [Fact]
    public void GivesAParticlesMeshTheColourItWouldBeMultipliedByAsOne()
    {
        var s_Chunks = Dxbc.Read(VertexShaderPort.WithoutInstanceData(Shader(8))!);
        var s_Program = ShaderInstruction.Read(s_Chunks[1].Data);

        Assert.Equal(7, BitConverter.ToInt32(s_Chunks[0].Data));
        Assert.Equal(7, BitConverter.ToInt32(Dxbc.Read(VertexShaderPort.SignatureWithoutInstanceData(Shader(8)))[0].Data));
        Assert.Equal(4, s_Program.Count);
        Assert.Equal(0, s_Program[1].Operands[1].Register);
        Assert.Equal(1, s_Program[2].Operands[0].Register);
        Assert.Equal(1f, BitConverter.UInt32BitsToSingle(s_Program[2].Operands[1].Literal(3)));
    }

    [Fact]
    public void ReadsTheFadeFromItsOwnRow()
    {
        static ShaderOperand View(uint p_Register, uint p_Component) => new() { Tokens = [0x00208006 | p_Component * 0b01010101 << 4, 2, p_Register] };
        var s_X = ShaderOperand.TempSource(0, 0);
        List<ShaderInstruction> s_Program =
        [
            new() { Tokens = [ShaderInstruction.c_DclConstantBuffer | 4 << 24, 0x00208E46, 2, 23] },
            new() { Tokens = [ShaderInstruction.c_DclTemps | 2 << 24, 1] },
            ShaderInstruction.Of(ShaderInstruction.c_Mul, true, ShaderOperand.Temp(0, 1), s_X, View(21, 1)),
            ShaderInstruction.Of(51, false, ShaderOperand.Temp(0, 1), s_X, View(21, 2)),
            new() { Tokens = [c_Ret | 1 << 24] },
        ];
        var s_Shader = Dxbc.Write([("SHEX", ShaderInstruction.Write([0x50, 0, 1, 0, 0, 0, 0, 0], s_Program))]);

        var s_Ported = ShaderInstruction.Read(Dxbc.Read(VertexShaderPort.Port(s_Shader, false, false, 0, out _)!)[0].Data);

        Assert.Equal(26u, s_Ported[0].Tokens[3]);
        Assert.Equal([25, 25, 25], s_Ported.SelectMany(p_I => p_I.Operands).Where(p_O => p_O.Type == ShaderOperand.c_ConstantBuffer).Select(p_O => (int)p_O.Tokens[^1]));
    }

    [Fact]
    public void LeavesOutAShaderThatNeedsTheOtherValueOfAnInstance() => Assert.Null(VertexShaderPort.WithoutInstanceData(Shader(7)));
}
