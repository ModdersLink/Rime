using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Shader.Frostbite2013_2;

/// <summary>
/// A Frostbite 2013.2 g-buffer pixel shader of the terrain, or of what is scattered on it, for Frostbite 2's deferred lighting. The g-buffers differ in the
/// fourth target alone: Frostbite 2013.2 writes the radiosity there as it is, Frostbite 2 an eighth of it with a common
/// multiplier in alpha, and the smallest multiplier over black where the terrain has no radiosity.
/// </summary>
public static class TerrainPixelShaderPort
{
    private const int c_External = 1, c_Radiosity = 3;
    private const int c_Ret = 62, c_Min = 51, c_Max = 52, c_RoundUp = 66, c_DclConstantBuffer = 89, c_DclOutput = 101;
    private const uint c_X = 0x00, c_Y = 0x55, c_Z = 0xAA, c_W = 0xFF, c_Xyz = 0xE4;

    // Floats: an eighth, the least a multiplier comes from, 1, 255, and 1/255 as Frostbite 2's own shaders have it.
    private const uint c_Eighth = 0x3E000000, c_Least = 0x358637BD, c_One = 0x3F800000, c_Steps = 0x437F0000, c_Step = 0x3B808081;

    /// <summary>Whether the shader has the target the radiosity goes to.</summary>
    public static bool WritesRadiosity(byte[] p_Pixel) =>
        ShaderInstruction.Read(Dxbc.Read(p_Pixel).First(p_C => p_C.Tag is "SHEX" or "SHDR").Data)
            .Any(p_I => p_I.Opcode == c_DclOutput && p_I.Tokens[2] == c_Radiosity);

    /// <summary>The shader for a terrain without radiosity, as it is where it writes none, or null with the reason it cannot be.</summary>
    public static byte[]? Unlit(byte[] p_Pixel, out string? p_Failure) => Port(p_Pixel, null, out p_Failure);

    /// <summary>The shader for a terrain with radiosity, or null with the reason it cannot be.</summary>
    /// <param name="p_Transform">The constant turning the world position into the radiosity's UV. Frostbite 2's is
    /// for a position scaled and moved first.</param>
    /// <param name="p_Scale">The constant to take that scale and offset from, after the shader's own.</param>
    public static byte[]? Lit(byte[] p_Pixel, int p_Transform, int p_Scale, out string? p_Failure) => Port(p_Pixel, (p_Transform, p_Scale), out p_Failure);

    private static byte[]? Port(byte[] p_Pixel, (int Transform, int Scale)? p_Lit, out string? p_Failure)
    {
        p_Failure = null;
        var s_Chunks = Dxbc.Read(p_Pixel);
        var s_Code = s_Chunks.FindIndex(p_C => p_C.Tag is "SHEX" or "SHDR");
        var s_Program = ShaderInstruction.Read(s_Chunks[s_Code].Data);
        var s_Temps = s_Program.FindIndex(p_I => p_I.Opcode == ShaderInstruction.c_DclTemps);
        var s_Writes = s_Program.Where(p_I => p_I.Operands.Count > 0 && IsRadiosity(p_I.Operands[0])).ToList();
        // What is scattered may write the normal and the colour alone, in both engines.
        if (p_Lit == null && !WritesRadiosity(p_Pixel))
            return p_Pixel;

        var s_Once = s_Writes.Count == 2 && s_Writes[0].Operands[0].Mask == 7 && s_Writes[1].Operands[0].Mask == 8;
        var s_Whole = p_Lit == null && s_Writes.Count == 1 && s_Writes[0].Operands[0].Mask == 0xF;
        if (s_Temps < 0 && p_Lit != null || s_Program.Count(p_I => p_I.Opcode == c_Ret) != 1 || s_Program[^1].Opcode != c_Ret || !s_Once && !s_Whole)
        {
            p_Failure = "it does not write the radiosity and its alpha once each";
            return null;
        }

        // The world position is the input the transform into the radiosity's UV takes.
        var s_World = p_Lit is not var (s_Into, _) ? -1 : s_Program.Where(p_I => p_I.Operands.Any(p_O => p_O.IsConstant(c_External, s_Into)))
            .SelectMany(p_I => p_I.Operands).Where(p_O => p_O.Type == ShaderOperand.c_Input).Select(p_O => p_O.Register).FirstOrDefault(-1);
        if (p_Lit != null && s_World < 0)
        {
            p_Failure = "it does not find its radiosity by the world position";
            return null;
        }

        int s_Color = s_Temps < 0 ? 0 : (int)s_Program[s_Temps].Tokens[1], s_Position = s_Color + 1;
        var s_Result = new List<ShaderInstruction>();
        bool s_Started = false, s_Moved = false;
        foreach (var s_Instruction in s_Program)
        {
            if (p_Lit is not { } s_Lit)
            {
                if (s_Instruction.Opcode == c_Ret)
                    s_Result.Add(ShaderInstruction.Of(ShaderInstruction.c_Mov, false, Output(0xF), ShaderOperand.Literals(0, 0, 0, c_Step)));
                if (!s_Writes.Contains(s_Instruction))
                    s_Result.Add(s_Instruction);
                continue;
            }

            if (s_Instruction.Opcode == ShaderInstruction.c_DclTemps)
            {
                s_Result.Add(new ShaderInstruction { Tokens = [s_Instruction.Tokens[0], s_Instruction.Tokens[1] + 2] });
                continue;
            }

            if (s_Instruction.Opcode == c_DclConstantBuffer && s_Instruction.Tokens[2] == c_External)
            {
                s_Result.Add(new ShaderInstruction { Tokens = [.. s_Instruction.Tokens[..3], (uint)s_Lit.Scale + 1] });
                continue;
            }

            if (!s_Started && !s_Instruction.IsDeclaration)
            {
                // position.xz = world.xz * scale.xy + scale.zw
                s_Started = true;
                s_Result.Add(ShaderInstruction.Of(ShaderInstruction.c_Mad, false, ShaderOperand.Temp(s_Position, 0b0101),
                    new ShaderOperand { Tokens = [0x00101002 | 1 << 2 | c_Xyz << 4, (uint)s_World] }, Constant(s_Lit.Scale, 0b01010000), Constant(s_Lit.Scale, 0b11111010)));
            }

            if (s_Instruction == s_Writes[1])
                continue;
            if (s_Instruction == s_Writes[0])
                s_Result.Add(ShaderInstruction.Of(s_Instruction.Opcode, s_Instruction.Saturates, [ShaderOperand.Temp(s_Color, 7), .. s_Instruction.Operands.Skip(1)]));
            else if (s_Instruction.Operands.Any(p_O => p_O.IsConstant(c_External, s_Lit.Transform)))
            {
                var s_Operands = s_Instruction.Operands.Select(p_O => p_O.Type == ShaderOperand.c_Input && p_O.Register == s_World ? Moved(p_O, s_Position) : p_O).ToArray();
                s_Moved |= !s_Operands.SequenceEqual(s_Instruction.Operands);
                s_Result.Add(ShaderInstruction.Of(s_Instruction.Opcode, s_Instruction.Saturates, s_Operands));
            }
            else
            {
                if (s_Instruction.Opcode == c_Ret)
                    s_Result.AddRange(Encode(s_Color));
                s_Result.Add(s_Instruction);
            }
        }

        if (p_Lit != null && !s_Moved)
        {
            p_Failure = "it does not find its radiosity by the world position";
            return null;
        }

        s_Chunks[s_Code] = (s_Chunks[s_Code].Tag, ShaderInstruction.Write(s_Chunks[s_Code].Data, s_Result));
        return Dxbc.Write(s_Chunks);
    }

    /// <summary>The colour as Frostbite 2's terrain shaders write it: the multiplier is the largest channel, rounded up to a step of alpha.</summary>
    private static IEnumerable<ShaderInstruction> Encode(int p_Color)
    {
        ShaderOperand Source(uint p_Swizzle) => new() { Tokens = [0x00100002 | 1 << 2 | p_Swizzle << 4, (uint)p_Color] };
        ShaderOperand Literal(uint p_Value) => ShaderOperand.Literals(p_Value, p_Value, p_Value, p_Value);
        ShaderOperand s_Rgb = ShaderOperand.Temp(p_Color, 7), s_Alpha = ShaderOperand.Temp(p_Color, 8);

        yield return ShaderInstruction.Of(ShaderInstruction.c_Mul, false, s_Rgb, Source(c_Xyz), Literal(c_Eighth));
        yield return ShaderInstruction.Of(c_Max, false, s_Alpha, Source(c_X), Source(c_Y));
        yield return ShaderInstruction.Of(c_Max, false, s_Alpha, Source(c_W), Source(c_Z));
        yield return ShaderInstruction.Of(c_Max, false, s_Alpha, Source(c_W), Literal(c_Least));
        yield return ShaderInstruction.Of(c_Min, false, s_Alpha, Source(c_W), Literal(c_One));
        yield return ShaderInstruction.Of(ShaderInstruction.c_Mul, false, s_Alpha, Source(c_W), Literal(c_Steps));
        yield return ShaderInstruction.Of(c_RoundUp, false, s_Alpha, Source(c_W));
        yield return ShaderInstruction.Of(ShaderInstruction.c_Mul, false, s_Alpha, Source(c_W), Literal(c_Step));
        yield return ShaderInstruction.Of(ShaderInstruction.c_Div, false, Output(7), Source(c_Xyz), Source(c_W));
        yield return ShaderInstruction.Of(ShaderInstruction.c_Mov, false, Output(8), Source(c_W));
    }

    private static bool IsRadiosity(ShaderOperand p_Operand) => p_Operand.Type == ShaderOperand.c_Output && p_Operand.Register == c_Radiosity;

    private static ShaderOperand Output(int p_Mask) => new() { Tokens = [0x00102002 | (uint)p_Mask << 4, c_Radiosity] };

    private static ShaderOperand Constant(int p_Register, uint p_Swizzle) => new() { Tokens = [0x00208002 | 1 << 2 | p_Swizzle << 4, c_External, (uint)p_Register] };

    /// <summary>The operand reading a temporary instead of an input.</summary>
    private static ShaderOperand Moved(ShaderOperand p_Operand, int p_Temp)
    {
        var s_Tokens = (uint[])p_Operand.Tokens.Clone();
        s_Tokens[0] = s_Tokens[0] & ~0x000FF000u;
        s_Tokens[^1] = (uint)p_Temp;
        return new ShaderOperand { Tokens = s_Tokens };
    }
}
