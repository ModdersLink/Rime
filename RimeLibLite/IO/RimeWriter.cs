using System;
using System.IO;
using System.Numerics;
using System.Text;
using RimeLib.IO.Conversion;

namespace RimeLib.IO
{
    public class RimeWriter : EndianBinaryWriter
    {
        /*
        public bool Obfuscated { get; internal set; }

        public byte[] XorTable { get; set; } = new byte[260];
		
        protected long m_ObfuscatedDataOffset;
        */

        public RimeWriter(Stream p_Stream, Endianness p_Endianness = Endianness.LittleEndian, bool p_ShouldDispose = true)
            : base(p_Endianness == Endianness.BigEndian ? (EndianBitConverter) EndianBitConverter.Big : EndianBitConverter.Little, p_Stream, p_ShouldDispose)
        {
        }

        /*
        public void EnableObfuscation(byte[] p_XorTable)
        {
            // Make sure the XOR Table is the right size.
            if (p_XorTable.Length != 260)
                throw new ArgumentException("The obfuscation XOR table must contain exactly 260 bytes.", nameof(p_XorTable));

            // Write the XOR Table.
            XorTable = p_XorTable;
            Write(XorTable);

            // Enable de-obfuscation.
            m_ObfuscatedDataOffset = BaseStream.Position;
            Obfuscated = true;
        }

        public void DisableObfuscation()
        {
            Obfuscated = false;
            m_ObfuscatedDataOffset = 0;
        }
        */

        public void WriteNullTerminatedString(string p_Value)
        {
            var s_Data = Encoding.UTF8.GetBytes(p_Value);
            Write(s_Data);
            Write((byte) 0x00);
        }

        /// <summary>
        /// Writes a string into a fixed-width field, null-padded to <paramref name="p_Length"/>.
        ///
        /// The mirror of <see cref="RimeReader.ReadFixedLengthString"/>, which reads the whole field
        /// and cuts at the first null. Round-tripping is therefore byte-exact only when the bytes
        /// after that null are zero -- MEASURED across BF3's shader constants, where every one of
        /// them is.
        /// </summary>
        /// <param name="p_Value">String to write</param>
        /// <param name="p_Length">Width of the field in bytes</param>
        public void WriteFixedLengthString(string p_Value, int p_Length)
        {
            var s_Data = Encoding.UTF8.GetBytes(p_Value);

            if (s_Data.Length > p_Length)
                throw new ArgumentException(
                    $"The string is {s_Data.Length} bytes, which does not fit a {p_Length} byte field.",
                    nameof(p_Value));

            var s_Field = new byte[p_Length];
            Buffer.BlockCopy(s_Data, 0, s_Field, 0, s_Data.Length);

            Write(s_Field);
        }

        public void WriteUnicodeString(string p_Value)
        {
            var s_Data = Encoding.Unicode.GetBytes(p_Value);
            Write(s_Data);
        }

        public void Encode7Bit(uint p_Value)
        {
            do
	        {
		        var s_Byte = (byte) (p_Value & 0x7F);
		        p_Value >>= 7;

		        if (p_Value != 0)
			        s_Byte |= 0x80;

	            Write(s_Byte);
	        } 
            while (p_Value != 0);
        }

        public void Encode7Bit(ulong p_Value)
        {
            do
            {
                var s_Byte = (byte)(p_Value & 0x7F);
                p_Value >>= 7;

                if (p_Value != 0)
                    s_Byte |= 0x80;

                Write(s_Byte);
            }
            while (p_Value != 0);
        }

        public void EncodeZigZag(int p_Value)
        {
            Encode7Bit((uint) ((p_Value >> 31) ^ (p_Value << 1)));
        }

        public void EncodeZigZag(long p_Value)
        {
            Encode7Bit((ulong) ((p_Value >> 63) ^ (p_Value << 1)));
        }

        /// <summary>A 16-bit float, in the writer's byte order.</summary>
        public void WriteHalf(Half p_Value) => Write(System.BitConverter.HalfToUInt16Bits(p_Value));

        public void Write(Vector3 p_Value)
        {
            Write(p_Value.X);
            Write(p_Value.Y);
            Write(p_Value.Z);
        }

        public void Write(Vector4 p_Value)
        {
            Write(p_Value.X);
            Write(p_Value.Y);
            Write(p_Value.Z);
            Write(p_Value.W);
        }

        /// <summary>Sixteen floats, row by row.</summary>
        public void Write(Matrix4x4 p_Value)
        {
            for (var r = 0; r < 4; ++r)
            for (var c = 0; c < 4; ++c)
                Write(p_Value[r, c]);
        }

        /// <summary>A Guid in its 16-byte little-endian layout.</summary>
        public void Write(Guid p_Value) => Write(p_Value.ToByteArray());

        public void Align(int p_Alignment, byte p_Padding = 0x00)
        {
            if (Position % p_Alignment == 0)
                return;

            var s_Number = p_Alignment - (Position % p_Alignment);

            for (var i = 0; i < s_Number; ++i)
                WriteByte(p_Padding);
        }

        /*
        protected override void WriteInternal(byte[] p_Value, int p_Offset, int p_Count)
        {
            // If we're writing in obfuscated mode we need to do some trickery.
            if (Obfuscated)
            {
                var s_CurrentOffset = BaseStream.Position - m_ObfuscatedDataOffset;

                // Copy the data so we don't modify the original buffer.
                var s_Data = new byte[p_Count];
                Buffer.BlockCopy(p_Value, p_Offset, s_Data, 0, p_Count);

                // XOR the data.
                for (var i = 0; i < s_Data.Length; ++i)
                    s_Data[i] ^= (byte)((XorTable[(s_CurrentOffset + i) % 257]) ^ 123);

                base.WriteInternal(s_Data, p_Offset, p_Count);
                return;
            }

            base.WriteInternal(p_Value, p_Offset, p_Count);
        }
        */

        public void WriteNullBytes(uint p_NumberOfBytes)
        {
            if (p_NumberOfBytes > 0)
                Write(new byte[p_NumberOfBytes]);
        }

        public void Write(RimeWriter p_Writer)
        {
            var s_StartPosition = p_Writer.Position;
            p_Writer.Flush();
            p_Writer.Seek(0, SeekOrigin.Begin);

            p_Writer.CopyTo(this);

            p_Writer.Seek(s_StartPosition, SeekOrigin.Begin);
        }

        public void Write(RimeReader p_Reader)
        {
            var s_StartPosition = p_Reader.Position;
            p_Reader.Seek(0, SeekOrigin.Begin);

            p_Reader.CopyTo(this);

            p_Reader.Seek(s_StartPosition, SeekOrigin.Begin);
        }
    }
}
