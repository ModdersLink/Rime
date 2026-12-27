using System;
using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace RimeLib.Texture.Images;

/// <summary>Writes a picture as a PNG.</summary>
public static class Png
{
    /// <param name="p_Channels">The bytes of a texel: 1 for grey, 4 for red, green, blue and alpha.</param>
    public static byte[] Encode(byte[] p_Texels, int p_Width, int p_Height, int p_Channels)
    {
        var s_Header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(s_Header, p_Width);
        BinaryPrimitives.WriteInt32BigEndian(s_Header.AsSpan(4), p_Height);
        // The bits of a channel and the kind of color. The other fields are 0: the usual compression and filters, no interlacing.
        s_Header[8] = 8;
        s_Header[9] = (byte)(p_Channels == 1 ? 0 : 6);

        using var s_Rows = new MemoryStream();
        using (var s_Compressed = new ZLibStream(s_Rows, CompressionLevel.Optimal, true))
        {
            for (var y = 0; y < p_Height; ++y)
            {
                // Each row starts with its filter.
                s_Compressed.WriteByte(0);
                s_Compressed.Write(p_Texels, y * p_Width * p_Channels, p_Width * p_Channels);
            }
        }

        using var s_Png = new MemoryStream();
        s_Png.Write([0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A]);
        WriteChunk(s_Png, "IHDR", s_Header);
        WriteChunk(s_Png, "IDAT", s_Rows.ToArray());
        WriteChunk(s_Png, "IEND", []);

        return s_Png.ToArray();
    }

    private static void WriteChunk(Stream p_Png, string p_Type, byte[] p_Data)
    {
        byte[] s_Checked = [..Encoding.ASCII.GetBytes(p_Type), ..p_Data];
        Span<byte> s_Number = stackalloc byte[4];

        BinaryPrimitives.WriteInt32BigEndian(s_Number, p_Data.Length);
        p_Png.Write(s_Number);
        p_Png.Write(s_Checked);
        BinaryPrimitives.WriteUInt32BigEndian(s_Number, Crc32(s_Checked));
        p_Png.Write(s_Number);
    }

    private static uint Crc32(byte[] p_Data)
    {
        var s_Crc = 0xFFFFFFFF;
        foreach (var s_Byte in p_Data)
        {
            s_Crc ^= s_Byte;
            for (var i = 0; i < 8; ++i)
                s_Crc = (s_Crc >> 1) ^ (0xEDB88320 & (0 - (s_Crc & 1)));
        }

        return ~s_Crc;
    }
}
