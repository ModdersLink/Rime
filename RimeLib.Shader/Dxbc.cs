using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;

namespace RimeLib.Shader
{
    /// <summary>The container of a compiled Direct3D 11 shader: its chunks, and the checksum over them.</summary>
    public static class Dxbc
    {
        private const int c_HeaderSize = 32;

        /// <summary>The chunks, in order.</summary>
        public static List<(string Tag, byte[] Data)> Read(byte[] p_Bytecode)
        {
            if (p_Bytecode.Length < c_HeaderSize || Encoding.ASCII.GetString(p_Bytecode, 0, 4) != "DXBC")
                throw new FormatException("not a compiled shader");

            var s_Chunks = new List<(string, byte[])>();
            for (var i = 0; i < BitConverter.ToInt32(p_Bytecode, 28); i++)
            {
                var s_Offset = BitConverter.ToInt32(p_Bytecode, c_HeaderSize + 4 * i);
                var s_Size = BitConverter.ToInt32(p_Bytecode, s_Offset + 4);
                s_Chunks.Add((Encoding.ASCII.GetString(p_Bytecode, s_Offset, 4), p_Bytecode[(s_Offset + 8)..(s_Offset + 8 + s_Size)]));
            }

            return s_Chunks;
        }

        /// <summary>The container of the chunks, with its checksum, without which Direct3D refuses it.</summary>
        public static byte[] Write(IReadOnlyList<(string Tag, byte[] Data)> p_Chunks)
        {
            var s_Result = new byte[c_HeaderSize + 4 * p_Chunks.Count + p_Chunks.Sum(p_C => 8 + p_C.Data.Length)];
            Encoding.ASCII.GetBytes("DXBC", s_Result);
            BitConverter.TryWriteBytes(s_Result.AsSpan(20), 1);
            BitConverter.TryWriteBytes(s_Result.AsSpan(24), s_Result.Length);
            BitConverter.TryWriteBytes(s_Result.AsSpan(28), p_Chunks.Count);
            var s_Offset = c_HeaderSize + 4 * p_Chunks.Count;
            for (var i = 0; i < p_Chunks.Count; i++)
            {
                BitConverter.TryWriteBytes(s_Result.AsSpan(c_HeaderSize + 4 * i), s_Offset);
                Encoding.ASCII.GetBytes(p_Chunks[i].Tag, s_Result.AsSpan(s_Offset));
                BitConverter.TryWriteBytes(s_Result.AsSpan(s_Offset + 4), p_Chunks[i].Data.Length);
                p_Chunks[i].Data.CopyTo(s_Result, s_Offset + 8);
                s_Offset += 8 + p_Chunks[i].Data.Length;
            }

            Checksum(s_Result).CopyTo(s_Result, 4);
            return s_Result;
        }

        /// <summary>
        /// The checksum of a container: MD5 over everything past the checksum, its last block not padded as MD5 pads
        /// it but with the length in bits first and the same length, changed, last.
        /// </summary>
        public static byte[] Checksum(byte[] p_Bytecode)
        {
            var s_Data = p_Bytecode.AsSpan(20);
            var s_State = new uint[] { 0x67452301, 0xefcdab89, 0x98badcfe, 0x10325476 };
            var s_Whole = s_Data.Length & ~63;
            for (var i = 0; i < s_Whole; i += 64)
                Transform(s_State, s_Data.Slice(i, 64));

            var s_Bits = (uint)s_Data.Length * 8;
            var s_Last = s_Data[s_Whole..];
            Span<byte> s_Block = stackalloc byte[64];
            s_Block.Clear();
            if (s_Last.Length >= 56)
            {
                s_Last.CopyTo(s_Block);
                s_Block[s_Last.Length] = 0x80;
                Transform(s_State, s_Block);
                s_Block.Clear();
            }
            else
            {
                s_Last.CopyTo(s_Block[4..]);
                s_Block[4 + s_Last.Length] = 0x80;
            }

            BinaryPrimitives.WriteUInt32LittleEndian(s_Block, s_Bits);
            BinaryPrimitives.WriteUInt32LittleEndian(s_Block[60..], (s_Bits >> 2) | 1);
            Transform(s_State, s_Block);

            return s_State.SelectMany(BitConverter.GetBytes).ToArray();
        }

        private static readonly uint[] s_Sines = Enumerable.Range(1, 64).Select(p_I => (uint)(System.Math.Abs(System.Math.Sin(p_I)) * 4294967296.0)).ToArray();
        private static readonly int[][] s_Shifts = [[7, 12, 17, 22], [5, 9, 14, 20], [4, 11, 16, 23], [6, 10, 15, 21]];

        /// <summary>MD5's block function.</summary>
        private static void Transform(uint[] p_State, ReadOnlySpan<byte> p_Block)
        {
            var (a, b, c, d) = (p_State[0], p_State[1], p_State[2], p_State[3]);
            for (var i = 0; i < 64; i++)
            {
                var (f, g) = (i / 16) switch
                {
                    0 => ((b & c) | (~b & d), i),
                    1 => ((d & b) | (~d & c), (5 * i + 1) % 16),
                    2 => (b ^ c ^ d, (3 * i + 5) % 16),
                    _ => (c ^ (b | ~d), 7 * i % 16),
                };
                var s_Next = b + BitOperations.RotateLeft(a + f + s_Sines[i] + BinaryPrimitives.ReadUInt32LittleEndian(p_Block[(g * 4)..]), s_Shifts[i / 16][i % 4]);
                (a, b, c, d) = (d, s_Next, b, c);
            }

            p_State[0] += a;
            p_State[1] += b;
            p_State[2] += c;
            p_State[3] += d;
        }
    }
}
