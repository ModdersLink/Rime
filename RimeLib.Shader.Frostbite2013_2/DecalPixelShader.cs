using System;
using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Shader.Frostbite2013_2;

/// <summary>
/// The pixel shader of a decal this engine draws as an opaque surface with holes, as one of a see-through decal, the
/// only kind Frostbite 2 draws. Both write the normal to the first target and the colour to the second alike; the
/// see-through one's fourth components are how much of it covers what is below, which is all of it here, and it has
/// no further targets. How smooth and shiny the surface is stays what it is below.
/// </summary>
public static class DecalPixelShader
{
    private const int c_Targets = 2, c_DclOutput = 101, c_Ret = 62;
    private const int c_SignatureHeader = 8, c_SignatureElement = 24;

    public static byte[] Cover(byte[] p_Pixel)
    {
        var s_Chunks = Dxbc.Read(p_Pixel);
        var s_Code = s_Chunks.FindIndex(p_C => p_C.Tag is "SHEX" or "SHDR");
        var s_Program = new List<ShaderInstruction>();
        foreach (var s_Instruction in ShaderInstruction.Read(s_Chunks[s_Code].Data))
        {
            var s_Output = s_Instruction.Opcode == c_DclOutput ? new ShaderOperand { Tokens = s_Instruction.Tokens[1..] } : s_Instruction.Operands.FirstOrDefault();
            if (s_Output is { Type: ShaderOperand.c_Output, Register: >= c_Targets })
                continue;

            if (s_Instruction.Opcode == c_Ret)
            {
                var s_Whole = BitConverter.SingleToUInt32Bits(1);
                for (var i = 0; i < c_Targets; i++)
                    s_Program.Add(ShaderInstruction.Of(ShaderInstruction.c_Mov, false, ShaderOperand.Output(i, 8), ShaderOperand.Literals(s_Whole, s_Whole, s_Whole, s_Whole)));
            }

            s_Program.Add(s_Instruction);
        }

        s_Chunks[s_Code] = (s_Chunks[s_Code].Tag, ShaderInstruction.Write(s_Chunks[s_Code].Data, s_Program));
        var s_Signature = s_Chunks.FindIndex(p_C => p_C.Tag == "OSGN");
        s_Chunks[s_Signature] = ("OSGN", Signature(s_Chunks[s_Signature].Data));
        return Dxbc.Write(s_Chunks);
    }

    /// <summary>The output signature without the further targets: its elements, each naming its semantic by where it is, then the names.</summary>
    private static byte[] Signature(byte[] p_Signature)
    {
        var s_Count = BitConverter.ToInt32(p_Signature);
        var s_Elements = Enumerable.Range(0, s_Count).Select(i => p_Signature.AsSpan(c_SignatureHeader + i * c_SignatureElement, c_SignatureElement).ToArray())
            .Where(p_E => BitConverter.ToInt32(p_E, 16) < c_Targets).ToList();
        foreach (var s_Element in s_Elements)
            BitConverter.TryWriteBytes(s_Element, BitConverter.ToInt32(s_Element) - (s_Count - s_Elements.Count) * c_SignatureElement);

        return [.. BitConverter.GetBytes(s_Elements.Count), .. p_Signature[4..c_SignatureHeader], .. s_Elements.SelectMany(p_E => p_E), .. p_Signature[(c_SignatureHeader + s_Count * c_SignatureElement)..]];
    }
}
