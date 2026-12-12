using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RimeLib.Shader
{
    /// <summary>
    /// Adds outputs to a compiled vertex shader that pass on values of the vertex: instructions before its first,
    /// which leaves its own maths, and the depth it draws at, bit for bit what they were.
    /// </summary>
    public static class VertexShaderOutputs
    {
        // Direct3D 11 shader tokens (d3d11tokenizedprogramformat.h): an opcode with its length in dwords in bits 24-30.
        private const uint c_Mov = 54, c_Utof = 86, c_DclInput = 95, c_DclOutput = 101, c_DclTemps = 104, c_CustomData = 53;
        private const uint c_InputOperand = 0x00101000, c_OutputOperand = 0x00102000, c_FourComponents = 2, c_Swizzle = 1 << 2;
        private const uint c_Literal = 0x00004002;

        /// <summary>The shader passing the interpolators, or null with the reason it cannot.</summary>
        /// <param name="p_Inputs">What each input of the shader holds, by its semantic index.</param>
        public static byte[]? Pass(byte[] p_Vertex, IReadOnlyDictionary<int, VertexValue?[]> p_Inputs, IReadOnlyList<PassedInterpolator> p_Passed, out string? p_Failure)
        {
            p_Failure = null;
            var s_Chunks = Dxbc.Read(p_Vertex);
            var s_Code = s_Chunks.FindIndex(p_C => p_C.Tag is "SHEX" or "SHDR");
            var s_InputChunk = s_Chunks.FindIndex(p_C => p_C.Tag == "ISGN");
            var s_OutputChunk = s_Chunks.FindIndex(p_C => p_C.Tag == "OSGN");
            if (s_Code < 0 || s_InputChunk < 0 || s_OutputChunk < 0)
            {
                p_Failure = "it has no code or signatures";
                return null;
            }

            var s_Inputs = Elements(s_Chunks[s_InputChunk].Data);
            var s_Outputs = Elements(s_Chunks[s_OutputChunk].Data);
            foreach (var s_Output in s_Outputs)
            {
                if (!p_Passed.Any(p_P => p_P.Register == s_Output.Register || p_P.Index == s_Output.Index && s_Output.Semantic == "TEXCOORD"))
                    continue;

                p_Failure = $"it writes {s_Output.Semantic}{s_Output.Index} in register {s_Output.Register} itself";
                return null;
            }

            // The vertex values by the register and component they are in.
            var s_Registers = s_Inputs.Where(p_I => p_I.Semantic == "TEXCOORD").ToDictionary(p_I => p_I.Index, p_I => p_I.Register);
            var s_Values = new Dictionary<VertexValue, (int Register, int Component)>();
            foreach (var (s_Index, s_Components) in p_Inputs)
            {
                for (var i = 0; i < s_Components.Length; i++)
                    if (s_Components[i] is { } s_Value && s_Registers.TryGetValue(s_Index, out var s_Register))
                        s_Values.TryAdd(s_Value, (s_Register, i));
            }

            var s_Read = new Dictionary<int, int>();
            var s_Moves = new List<uint>();
            foreach (var s_Passed in p_Passed)
            {
                var s_Sources = Enumerable.Range(0, 4).Select(i => Source(s_Passed.Values.ElementAtOrDefault(i), s_Values)).ToArray();
                foreach (var s_Group in Enumerable.Range(0, 4).Where(i => s_Sources[i].Register >= 0).GroupBy(i => (s_Sources[i].Register, s_Sources[i].Integer)))
                {
                    uint s_Mask = 0, s_Swizzle = 0;
                    foreach (var i in s_Group)
                    {
                        s_Mask |= 1u << i;
                        s_Swizzle |= (uint)s_Sources[i].Component << (2 * i);
                        s_Read[s_Group.Key.Register] = s_Read.GetValueOrDefault(s_Group.Key.Register) | 1 << s_Sources[i].Component;
                    }

                    s_Moves.AddRange([(s_Group.Key.Integer ? c_Utof : c_Mov) | 5u << 24, c_OutputOperand | c_FourComponents | s_Mask << 4, (uint)s_Passed.Register,
                        c_InputOperand | c_FourComponents | c_Swizzle | s_Swizzle << 4, (uint)s_Group.Key.Register]);
                }

                var s_Constants = Enumerable.Range(0, 4).Where(i => s_Sources[i].Register < 0).ToList();
                if (s_Constants.Count > 0)
                    s_Moves.AddRange([c_Mov | 8u << 24, c_OutputOperand | c_FourComponents | s_Constants.Aggregate(0u, (p_M, i) => p_M | 1u << i) << 4, (uint)s_Passed.Register,
                        c_Literal, .. s_Sources.Select(p_S => BitConverter.SingleToUInt32Bits(p_S.Constant))]);
            }

            var s_Tokens = new List<uint>();
            for (var i = 0; i + 4 <= s_Chunks[s_Code].Data.Length; i += 4)
                s_Tokens.Add(BitConverter.ToUInt32(s_Chunks[s_Code].Data, i));

            // The inputs read are declared with the components read, the outputs all; both before the temporaries.
            int? s_Declarations = null;
            var s_At = 2;
            var s_Undeclared = new Dictionary<int, int>(s_Read);
            while (s_At < s_Tokens.Count)
            {
                var s_Opcode = s_Tokens[s_At] & 0x7FF;
                if (!IsDeclaration(s_Opcode))
                    break;
                if (s_Opcode == c_DclTemps)
                    s_Declarations ??= s_At;
                if (s_Opcode == c_DclInput && s_Undeclared.Remove((int)s_Tokens[s_At + 2], out var s_Components))
                    s_Tokens[s_At + 1] |= (uint)s_Components << 4;
                s_At += s_Opcode == c_CustomData ? (int)s_Tokens[s_At + 1] : (int)(s_Tokens[s_At] >> 24 & 0x7F);
            }

            s_Tokens.InsertRange(s_At, s_Moves);
            s_Tokens.InsertRange(s_Declarations ?? s_At, s_Undeclared.SelectMany(p_U => new[] { c_DclInput | 3u << 24, c_InputOperand | c_FourComponents | (uint)p_U.Value << 4, (uint)p_U.Key })
                .Concat(p_Passed.SelectMany(p_P => new[] { c_DclOutput | 3u << 24, c_OutputOperand | c_FourComponents | 0xF0, (uint)p_P.Register })).ToList());
            s_Tokens[1] = (uint)s_Tokens.Count;
            s_Chunks[s_Code] = (s_Chunks[s_Code].Tag, s_Tokens.SelectMany(BitConverter.GetBytes).ToArray());

            var s_InputData = s_Chunks[s_InputChunk].Data;
            foreach (var s_Input in s_Inputs)
                s_InputData[s_Input.Offset + 21] |= (byte)s_Read.GetValueOrDefault(s_Input.Register);
            s_Chunks[s_OutputChunk] = ("OSGN", WithOutputs(s_Chunks[s_OutputChunk].Data, p_Passed));
            return Dxbc.Write(s_Chunks);
        }

        /// <summary>
        /// Where a component comes from. A vertex without the element has its first UV set for another, white for a
        /// colour, and zero for anything else.
        /// </summary>
        private static (int Register, int Component, bool Integer, float Constant) Source(VertexValue? p_Value, IReadOnlyDictionary<VertexValue, (int Register, int Component)> p_Values)
        {
            if (p_Value == null)
                return (-1, 0, false, 0);
            if (p_Values.TryGetValue(p_Value, out var s_Own))
                return (s_Own.Register, s_Own.Component, p_Value.Integer, 0);
            if (p_Value.Usage.StartsWith("TexCoord", StringComparison.Ordinal) && p_Values.TryGetValue(p_Value with { Usage = "TexCoord0" }, out var s_First))
                return (s_First.Register, s_First.Component, false, 0);
            return (-1, 0, false, p_Value.Usage.StartsWith("Color", StringComparison.Ordinal) ? 1 : 0);
        }

        private static bool IsDeclaration(uint p_Opcode) => p_Opcode is c_CustomData or >= 88 and <= 106 or >= 143 and <= 162;

        private static List<(string Semantic, int Index, int Register, int Offset)> Elements(byte[] p_Signature)
        {
            var s_Result = new List<(string, int, int, int)>();
            for (var i = 0; i < BitConverter.ToInt32(p_Signature, 0); i++)
            {
                var s_Offset = 8 + 24 * i;
                var s_Name = BitConverter.ToInt32(p_Signature, s_Offset);
                var s_End = Array.IndexOf(p_Signature, (byte)0, s_Name);
                s_Result.Add((Encoding.ASCII.GetString(p_Signature, s_Name, s_End - s_Name), BitConverter.ToInt32(p_Signature, s_Offset + 4),
                    BitConverter.ToInt32(p_Signature, s_Offset + 16), s_Offset));
            }

            return s_Result;
        }

        /// <summary>The output signature with the interpolators as float4s after its own elements.</summary>
        private static byte[] WithOutputs(byte[] p_Signature, IReadOnlyList<PassedInterpolator> p_Passed)
        {
            var s_Count = BitConverter.ToInt32(p_Signature, 0);
            var s_Added = 24 * p_Passed.Count;
            var s_Result = new byte[p_Signature.Length + s_Added];
            var s_Strings = 8 + 24 * s_Count;
            p_Signature.AsSpan(0, s_Strings).CopyTo(s_Result);
            p_Signature.AsSpan(s_Strings).CopyTo(s_Result.AsSpan(s_Strings + s_Added));
            BitConverter.TryWriteBytes(s_Result, s_Count + p_Passed.Count);
            for (var i = 0; i < s_Count; i++)
                BitConverter.TryWriteBytes(s_Result.AsSpan(8 + 24 * i), BitConverter.ToInt32(p_Signature, 8 + 24 * i) + s_Added);

            var s_TexCoord = Elements(p_Signature).First(p_E => p_E.Semantic == "TEXCOORD").Offset;
            for (var i = 0; i < p_Passed.Count; i++)
            {
                var s_Element = s_Result.AsSpan(s_Strings + 24 * i);
                BitConverter.TryWriteBytes(s_Element, BitConverter.ToInt32(p_Signature, s_TexCoord) + s_Added);
                BitConverter.TryWriteBytes(s_Element[4..], p_Passed[i].Index);
                BitConverter.TryWriteBytes(s_Element[12..], 3); // D3D_REGISTER_COMPONENT_FLOAT32
                BitConverter.TryWriteBytes(s_Element[16..], p_Passed[i].Register);
                s_Element[20] = 0xF;
            }

            return s_Result;
        }
    }
}
