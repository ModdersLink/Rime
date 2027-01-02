using System;
using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Shader
{
    /// <summary>An operand of a Direct3D 11 shader instruction, with its first token taken apart.</summary>
    public sealed class ShaderOperand
    {
        public const int c_Temp = 0, c_Input = 1, c_Output = 2, c_Immediate = 4, c_ConstantBuffer = 8;

        public required uint[] Tokens { get; init; }

        public int Type => (int)(Tokens[0] >> 12 & 0xFF);
        private bool Extended => (Tokens[0] & 0x80000000) != 0;
        private int IndexAt => Extended ? 2 : 1;

        /// <summary>The operand's first index: the register of a temporary or input, the slot of a constant buffer.</summary>
        public int Register => Type == c_Immediate ? -1 : (int)Tokens[IndexAt];

        /// <summary>The components a destination writes, as a mask.</summary>
        public int Mask => (Tokens[0] & 3) == 1 ? 1 : (int)(Tokens[0] >> 4 & 0xF);

        /// <summary>The component of the register the operand has at a component of the instruction.</summary>
        public int Component(int p_Component) => (Tokens[0] >> 2 & 3) switch
        {
            1 => (int)(Tokens[0] >> (4 + 2 * p_Component) & 3),
            2 => (int)(Tokens[0] >> 4 & 3),
            _ => p_Component,
        };

        /// <summary>Whether it reads this register of this constant buffer, indexed directly.</summary>
        public bool IsConstant(int p_Buffer, int p_Register) =>
            Type == c_ConstantBuffer && (Tokens[0] >> 22 & 0x3F) == 0 && Tokens[IndexAt] == p_Buffer && Tokens[IndexAt + 1] == p_Register;

        /// <summary>The operand, of another register of its constant buffer, which it indexes directly.</summary>
        public ShaderOperand AtConstant(int p_Register) => new() { Tokens = [.. Tokens.SkipLast(1), (uint)p_Register] };

        /// <summary>The value of a literal at a component.</summary>
        public uint Literal(int p_Component) => (Tokens[0] & 3) == 1 ? Tokens[1] : Tokens[1 + p_Component];

        public static ShaderOperand Literals(params uint[] p_Values) => new() { Tokens = [0x00004002, .. p_Values] };
        public static ShaderOperand Temp(int p_Register, int p_Mask) => new() { Tokens = [0x00100002 | (uint)p_Mask << 4, (uint)p_Register] };

        public static ShaderOperand Output(int p_Register, int p_Mask) => new() { Tokens = [0x00102002 | (uint)p_Mask << 4, (uint)p_Register] };

        /// <summary>The operand, one component for all.</summary>
        public ShaderOperand Splat(int p_Component) =>
            new() { Tokens = [Tokens[0] & ~0xFFCu | 1 << 2 | (uint)(p_Component * 0b01010101) << 4, .. Tokens.Skip(1)] };

        /// <summary>The operand with its sign changed; it has no modifier of its own.</summary>
        public ShaderOperand Negated()
        {
            if (Extended)
                throw new NotSupportedException("the operand has a modifier already");
            return new() { Tokens = [Tokens[0] | 0x80000000, 1 | 1 << 6, .. Tokens.Skip(1)] };
        }

        /// <summary>The source operand of a temporary's component, for every component.</summary>
        public static ShaderOperand TempSource(int p_Register, int p_Component) =>
            new() { Tokens = [0x00100002 | 1 << 2 | (uint)(p_Component * 0b01010101) << 4, (uint)p_Register] };
    }

    /// <summary>An instruction or declaration of a Direct3D 11 shader (d3d11tokenizedprogramformat.h).</summary>
    public sealed class ShaderInstruction
    {
        public const int c_Add = 0, c_Div = 14, c_Dp4 = 17, c_FloatToUint = 28, c_AddInt = 30, c_MadInt = 35, c_Mad = 50, c_CustomData = 53, c_Mov = 54,
            c_Mul = 56, c_UintToFloat = 86, c_DclConstantBuffer = 89, c_DclTemps = 104;

        private const uint c_Saturate = 1 << 13;

        public required uint[] Tokens { get; init; }
        public int Opcode => (int)(Tokens[0] & 0x7FF);
        public bool Saturates => (Tokens[0] & c_Saturate) != 0;
        public bool IsDeclaration => Opcode is c_CustomData or >= 88 and <= 106 or >= 143 and <= 162;

        private IReadOnlyList<ShaderOperand>? m_Operands;

        /// <summary>The operands, the destination first; none of a declaration.</summary>
        public IReadOnlyList<ShaderOperand> Operands => m_Operands ??= IsDeclaration ? [] : ReadOperands();

        public static ShaderInstruction Of(int p_Opcode, bool p_Saturate, params ShaderOperand[] p_Operands)
        {
            var s_Length = 1 + p_Operands.Sum(p_O => p_O.Tokens.Length);
            return new() { Tokens = [(uint)p_Opcode | (p_Saturate ? c_Saturate : 0) | (uint)s_Length << 24, .. p_Operands.SelectMany(p_O => p_O.Tokens)] };
        }

        private List<ShaderOperand> ReadOperands()
        {
            var s_At = 1;
            while ((Tokens[s_At - 1] & 0x80000000) != 0)
                ++s_At;

            var s_Operands = new List<ShaderOperand>();
            while (s_At < Tokens.Length)
            {
                var s_Length = Length(s_At);
                s_Operands.Add(new ShaderOperand { Tokens = Tokens[s_At..(s_At + s_Length)] });
                s_At += s_Length;
            }

            return s_Operands;
        }

        private int Length(int p_At)
        {
            var s_Token = Tokens[p_At];
            var s_Length = (s_Token & 0x80000000) != 0 ? 2 : 1;
            if ((s_Token >> 12 & 0xFF) == ShaderOperand.c_Immediate)
                return s_Length + ((s_Token & 3) == 1 ? 1 : 4);

            for (var i = 0; i < (int)(s_Token >> 20 & 3); i++)
            {
                // An index is a number, a register, or both.
                var s_Kind = s_Token >> (22 + 3 * i) & 7;
                if (s_Kind is 0 or 3)
                    ++s_Length;
                if (s_Kind is 2 or 3)
                    s_Length += Length(p_At + s_Length);
            }

            return s_Length;
        }

        /// <summary>The program of a shader, its version and length left out.</summary>
        public static List<ShaderInstruction> Read(byte[] p_Code)
        {
            var s_Tokens = new uint[p_Code.Length / 4];
            Buffer.BlockCopy(p_Code, 0, s_Tokens, 0, s_Tokens.Length * 4);
            var s_Result = new List<ShaderInstruction>();
            for (var i = 2; i < s_Tokens.Length;)
            {
                var s_Length = (s_Tokens[i] & 0x7FF) == c_CustomData ? (int)s_Tokens[i + 1] : (int)(s_Tokens[i] >> 24 & 0x7F);
                s_Result.Add(new ShaderInstruction { Tokens = s_Tokens[i..(i + s_Length)] });
                i += s_Length;
            }

            return s_Result;
        }

        /// <summary>The code of a program, of the version of the code it was read from.</summary>
        public static byte[] Write(byte[] p_From, IReadOnlyList<ShaderInstruction> p_Program)
        {
            uint[] s_Tokens = [BitConverter.ToUInt32(p_From), (uint)(2 + p_Program.Sum(p_I => p_I.Tokens.Length)), .. p_Program.SelectMany(p_I => p_I.Tokens)];
            var s_Result = new byte[s_Tokens.Length * 4];
            Buffer.BlockCopy(s_Tokens, 0, s_Result, 0, s_Result.Length);
            return s_Result;
        }
    }
}
