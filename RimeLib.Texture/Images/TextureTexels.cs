using System;

namespace RimeLib.Texture.Images;

/// <summary>Reads the texels of an image, whatever its format.</summary>
public static class TextureTexels
{
    private const int c_AlphaSize = 8;

    /// <summary>RGBA texels, four bytes each, of a mip level of the first slice, none for a format this does not read.</summary>
    public static byte[]? Decode(TextureImage p_Image, int p_Level)
    {
        int s_Width = System.Math.Max(1, p_Image.Width >> p_Level), s_Height = System.Math.Max(1, p_Image.Height >> p_Level);
        var s_Offset = 0L;
        for (var i = 0; i < p_Level; i++)
            s_Offset += p_Image.MipSize(i);
        var s_Data = p_Image.Data.AsSpan(checked((int)s_Offset), (int)p_Image.MipSize(p_Level));

        switch (p_Image.Format)
        {
            case TexturePixelFormat.Dxt5 or TexturePixelFormat.NormalDxt5 or TexturePixelFormat.NormalDxt5Rga:
                return Bc3.Decode(s_Width, s_Height, s_Data);
            case TexturePixelFormat.Dxt1 or TexturePixelFormat.NormalDxt1:
                return DecodeDxt1(s_Width, s_Height, s_Data);
            case TexturePixelFormat.Dxt3:
                return DecodeDxt3(s_Width, s_Height, s_Data);
            case TexturePixelFormat.Argb8888:
                return s_Data.ToArray();
            case TexturePixelFormat.L8:
                var s_Greys = new byte[4 * s_Data.Length];
                for (var i = 0; i < s_Data.Length; i++)
                    (s_Greys[4 * i], s_Greys[4 * i + 1], s_Greys[4 * i + 2], s_Greys[4 * i + 3]) = (s_Data[i], s_Data[i], s_Data[i], byte.MaxValue);
                return s_Greys;
            default:
                return null;
        }
    }

    private static byte[] DecodeDxt1(int p_Width, int p_Height, ReadOnlySpan<byte> p_Blocks)
    {
        const int c_BlockSize = 8;
        var s_Blocks = new byte[2 * p_Blocks.Length];
        for (var i = 0; i < p_Blocks.Length; i += c_BlockSize)
        {
            s_Blocks.AsSpan(2 * i, 2).Fill(byte.MaxValue);
            p_Blocks.Slice(i, c_BlockSize).CopyTo(s_Blocks.AsSpan(2 * i + c_AlphaSize));
        }

        var s_Texels = Bc3.Decode(p_Width, p_Height, s_Blocks);
        // With the lesser end point first there are three colours: the third is their middle, and the fourth is clear black.
        for (var y = 0; y < p_Height; y++)
        for (var x = 0; x < p_Width; x++)
        {
            var s_Block = p_Blocks[((y / 4 * ((p_Width + 3) / 4) + x / 4) * c_BlockSize)..];
            if ((s_Block[0] | s_Block[1] << 8) > (s_Block[2] | s_Block[3] << 8))
                continue;

            var s_Texel = s_Texels.AsSpan(4 * (y * p_Width + x), 4);
            var s_Index = s_Block[4 + y % 4] >> 2 * (x % 4) & 3;
            if (s_Index == 3)
                s_Texel.Clear();
            else if (s_Index == 2)
                (s_Texel[0], s_Texel[1], s_Texel[2]) = (Middle(s_Block, 11, 5), Middle(s_Block, 5, 6), Middle(s_Block, 0, 5));
        }

        return s_Texels;
    }

    /// <summary>The colours are as in DXT5, and each texel has four bits of alpha of its own.</summary>
    private static byte[] DecodeDxt3(int p_Width, int p_Height, ReadOnlySpan<byte> p_Blocks)
    {
        const int c_BlockSize = 16;
        var s_Texels = Bc3.Decode(p_Width, p_Height, p_Blocks.ToArray());
        for (var y = 0; y < p_Height; y++)
        for (var x = 0; x < p_Width; x++)
        {
            var s_Pair = p_Blocks[(y / 4 * ((p_Width + 3) / 4) + x / 4) * c_BlockSize + 2 * (y % 4) + x % 4 / 2];
            s_Texels[4 * (y * p_Width + x) + 3] = (byte)((x % 2 == 0 ? s_Pair & 0xF : s_Pair >> 4) * 17);
        }

        return s_Texels;
    }

    private static byte Middle(ReadOnlySpan<byte> p_Block, int p_Shift, int p_Bits)
    {
        var s_Largest = (1 << p_Bits) - 1;
        var s_Sum = ((p_Block[0] | p_Block[1] << 8) >> p_Shift & s_Largest) + ((p_Block[2] | p_Block[3] << 8) >> p_Shift & s_Largest);
        return (byte)(s_Sum * byte.MaxValue / (2 * s_Largest));
    }
}
