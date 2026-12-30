using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Shader.Frostbite2013_2;

/// <summary>
/// A Frostbite 2013.2 vertex shader for Frostbite 2's engine. Both hand it the same values in the same places but three:
/// where an instance's rows start, which Frostbite 2 gives as floats; a skinned instance's bones, which follow three rows
/// Frostbite 2 does not write; and how a transparent surface fades by distance, which has no curve in Frostbite 2.
/// The fade is read from a row the unmodified game does not have, so only VU shows it.
/// </summary>
public static class VertexShaderPort
{
    private const int c_Functions = 0, c_View = 2, c_FadeRange = 21, c_FadeCurve = 22, c_PortedFadeRange = 25, c_RowsBeforeBones = 3, c_DclInput = 95;

    /// <summary>
    /// The shader without the values of its own an instance carries after its transform, which Frostbite 2's particle
    /// meshes do not have, or null where it needs them. The last one multiplies the colour: it is one, as in the
    /// solutions without it. They are the last two inputs.
    /// </summary>
    public static byte[]? WithoutInstanceData(byte[] p_Vertex)
    {
        var s_Chunks = Dxbc.Read(p_Vertex);
        var s_Code = s_Chunks.FindIndex(p_C => p_C.Tag is "SHEX" or "SHDR");
        var s_First = DropInstanceData(s_Chunks);
        var s_Result = new List<ShaderInstruction>();
        foreach (var s_Instruction in ShaderInstruction.Read(s_Chunks[s_Code].Data))
        {
            if (s_Instruction.Opcode == c_DclInput && s_Instruction.Tokens[2] >= s_First)
                continue;

            if (!s_Instruction.Operands.Any(p_O => p_O.Type == ShaderOperand.c_Input && p_O.Register >= s_First))
            {
                s_Result.Add(s_Instruction);
                continue;
            }

            // Only as a whole is it known to be the colour.
            if (s_Instruction.Opcode != ShaderInstruction.c_Mov || s_Instruction.Operands[1].Register != s_First + 1 || s_Instruction.Operands[1].Tokens.Length != 2)
                return null;

            var s_One = System.BitConverter.SingleToUInt32Bits(1);
            s_Result.Add(ShaderInstruction.Of(ShaderInstruction.c_Mov, s_Instruction.Saturates, s_Instruction.Operands[0], ShaderOperand.Literals(s_One, s_One, s_One, s_One)));
        }

        s_Chunks[s_Code] = (s_Chunks[s_Code].Tag, ShaderInstruction.Write(s_Chunks[s_Code].Data, s_Result));
        return Dxbc.Write(s_Chunks);
    }

    /// <summary>The signature a vertex shader is stored with, without the same two inputs.</summary>
    public static byte[] SignatureWithoutInstanceData(byte[] p_Signature)
    {
        var s_Chunks = Dxbc.Read(p_Signature);
        DropInstanceData(s_Chunks);
        return Dxbc.Write(s_Chunks);
    }

    /// <summary>Leaves the last two inputs out of the signature, whose entries are counted first; the inputs left.</summary>
    private static int DropInstanceData(List<(string Tag, byte[] Data)> p_Chunks)
    {
        var s_Inputs = p_Chunks.FindIndex(p_C => p_C.Tag == "ISGN");
        var s_Signature = (byte[])p_Chunks[s_Inputs].Data.Clone();
        var s_Left = System.BitConverter.ToInt32(s_Signature) - 2;
        System.BitConverter.TryWriteBytes(s_Signature, s_Left);
        p_Chunks[s_Inputs] = (p_Chunks[s_Inputs].Tag, s_Signature);
        return s_Left;
    }

    /// <summary>The shader, or null with the reason it reads what Frostbite 2 does not have.</summary>
    /// <param name="p_Instanced">Whether it reads its transforms from the instance buffer.</param>
    /// <param name="p_Bones">Whether it blends bones.</param>
    /// <param name="p_LightRows">The rows of light before an instance's transforms.</param>
    public static byte[]? Port(byte[] p_Vertex, bool p_Instanced, bool p_Bones, int p_LightRows, out string? p_Failure)
    {
        p_Failure = null;
        var s_Chunks = Dxbc.Read(p_Vertex);
        var s_Code = s_Chunks.FindIndex(p_C => p_C.Tag is "SHEX" or "SHDR");
        var s_Program = ShaderInstruction.Read(s_Chunks[s_Code].Data);

        var s_Temps = s_Program.FindIndex(p_I => p_I.Opcode == ShaderInstruction.c_DclTemps);
        if (s_Temps < 0)
        {
            p_Failure = "its vertex shader has no temporaries";
            return null;
        }

        var s_Scratch = (int)s_Program[s_Temps].Tokens[1];
        var s_Result = new List<ShaderInstruction>();
        ShaderOperand? s_Index = null;
        bool s_Faded = false, s_Moved = false;
        foreach (var s_Instruction in s_Program)
        {
            var s_Operands = s_Instruction.Operands;
            if (p_Instanced && s_Instruction.Opcode == ShaderInstruction.c_MadInt && s_Operands[2].IsConstant(c_Functions, 0) && s_Operands[3].IsConstant(c_Functions, 0))
            {
                // The instance's first row: its number times the rows of one, from the first.
                s_Index = s_Operands[0];
                var s_Component = System.Numerics.BitOperations.TrailingZeroCount(s_Index.Mask);
                var s_Own = ShaderOperand.TempSource(s_Index.Register, s_Component);
                s_Result.Add(ShaderInstruction.Of(ShaderInstruction.c_UintToFloat, false, s_Index, s_Operands[1]));
                s_Result.Add(ShaderInstruction.Of(ShaderInstruction.c_Mad, false, s_Index, s_Own, s_Operands[2], s_Operands[3]));
                s_Result.Add(ShaderInstruction.Of(ShaderInstruction.c_FloatToUint, false, s_Index, s_Own));
                continue;
            }

            if (p_Instanced && p_Bones && !s_Moved && s_Index != null && s_Instruction.Opcode == ShaderInstruction.c_AddInt &&
                s_Operands[1].Type == ShaderOperand.c_Temp && s_Operands[1].Register == s_Index.Register && s_Operands[2].Type == ShaderOperand.c_Immediate)
            {
                var s_Component = System.Numerics.BitOperations.TrailingZeroCount(s_Operands[0].Mask);
                if (s_Operands[2].Literal(s_Component) != p_LightRows + c_RowsBeforeBones || System.Numerics.BitOperations.PopCount((uint)s_Operands[0].Mask) != 1)
                {
                    p_Failure = "its bones do not follow the instance's light";
                    return null;
                }

                var s_Rows = (uint)p_LightRows;
                s_Result.Add(ShaderInstruction.Of(ShaderInstruction.c_AddInt, false, s_Operands[0], s_Operands[1], ShaderOperand.Literals(s_Rows, s_Rows, s_Rows, s_Rows)));
                s_Moved = true;
                continue;
            }

            if (s_Instruction.Opcode == ShaderInstruction.c_Mul && s_Operands[2].IsConstant(c_View, c_FadeRange))
            {
                // Past the start, by the slope: the slope is one over the range here, the range's end there.
                var s_Range = s_Operands[2];
                s_Result.Add(ShaderInstruction.Of(ShaderInstruction.c_Add, false, ShaderOperand.Temp(s_Scratch, 1), s_Range.Splat(0).Negated(), s_Range.Splat(1)));
                s_Result.Add(ShaderInstruction.Of(ShaderInstruction.c_Div, s_Instruction.Saturates, s_Operands[0], s_Operands[1], ShaderOperand.TempSource(s_Scratch, 0)));
                s_Faded = true;
                continue;
            }

            if (s_Instruction.Opcode == ShaderInstruction.c_Dp4 && s_Operands[2].IsConstant(c_View, c_FadeCurve) && s_Operands[1].Type == ShaderOperand.c_Temp)
            {
                // The curve of (x^3, x^2, x, 1) is x itself.
                s_Result.Add(ShaderInstruction.Of(ShaderInstruction.c_Mov, true, s_Operands[0], s_Operands[1].Splat(s_Operands[1].Component(2))));
                continue;
            }

            s_Result.Add(s_Instruction);
        }

        // What is left of what differs would be read as something else.
        if (s_Result.Any(p_I => p_I.Operands.Any(p_O => p_O.IsConstant(c_View, c_FadeCurve) || !s_Faded && p_O.IsConstant(c_View, c_FadeRange))))
            p_Failure = "it fades in another way";
        else if (p_Instanced && s_Index == null)
            p_Failure = "it finds its instance in another way";
        else if (p_Instanced && s_Result.Any(p_I => p_I.Opcode != ShaderInstruction.c_Mad && p_I.Operands.Any(p_O => p_O.IsConstant(c_Functions, 0))))
            p_Failure = "it reads the instance buffer's layout elsewhere";
        else if (p_Instanced && p_Bones && !s_Moved)
            p_Failure = "its bones are found in another way";
        if (p_Failure != null)
            return null;

        if (s_Faded)
        {
            s_Result[s_Temps] = new ShaderInstruction { Tokens = [s_Program[s_Temps].Tokens[0], (uint)s_Scratch + 1] };
            var s_View = s_Result.FindIndex(p_I => p_I.Opcode == ShaderInstruction.c_DclConstantBuffer && p_I.Tokens[2] == c_View);
            var s_Rows = System.Math.Max(s_Result[s_View].Tokens[^1], c_PortedFadeRange + 1);
            s_Result[s_View] = new ShaderInstruction { Tokens = [.. s_Result[s_View].Tokens.SkipLast(1), s_Rows] };
            s_Result = s_Result.ConvertAll(ReadPortedFade);
        }

        s_Chunks[s_Code] = (s_Chunks[s_Code].Tag, ShaderInstruction.Write(s_Chunks[s_Code].Data, s_Result));
        return Dxbc.Write(s_Chunks);
    }

    private static ShaderInstruction ReadPortedFade(ShaderInstruction p_Instruction)
    {
        if (!p_Instruction.Operands.Any(p_O => p_O.IsConstant(c_View, c_FadeRange)))
            return p_Instruction;

        var s_Operands = p_Instruction.Operands.Select(p_O => p_O.IsConstant(c_View, c_FadeRange) ? p_O.AtConstant(c_PortedFadeRange) : p_O);
        return ShaderInstruction.Of(p_Instruction.Opcode, p_Instruction.Saturates, s_Operands.ToArray());
    }
}
