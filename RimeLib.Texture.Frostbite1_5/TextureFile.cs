using System.Buffers.Binary;
using RimeLib.Texture.Images;

namespace RimeLib.Texture.Frostbite1_5;

/// <summary>Reads Frostbite 1.5's ITexture: a header with the size of every mip level, then the texels, one face after another.</summary>
public static class TextureFile
{
    private const int c_HeaderSize = 0x5C;
    private const int c_Version = 3;
    private const int c_MaxMips = 15;

    /// <summary>The rows of raw formats are padded to this many bytes.</summary>
    private const int c_RowAlignment = 4;

    public static TextureImage Read(string p_Name, byte[] p_Data)
    {
        if (p_Data.Length < c_HeaderSize)
            throw new InvalidDataException($"The texture {p_Name} has {p_Data.Length} bytes.");

        int Field(int p_Offset) => BinaryPrimitives.ReadInt32LittleEndian(p_Data.AsSpan(p_Offset));
        if (Field(0) != c_Version)
            throw new InvalidDataException($"The texture {p_Name} has version {Field(0)}.");

        var s_Cube = Field(4) == 1;
        var s_Image = new TextureImage
        {
            Kind = s_Cube ? TextureKind.Cube : TextureKind.Texture2D,
            Format = Field(8) switch
            {
                0 => TexturePixelFormat.Dxt1,
                1 => TexturePixelFormat.Dxt3,
                2 => TexturePixelFormat.Dxt5,
                9 => TexturePixelFormat.Argb8888,
                10 => TexturePixelFormat.L8,
                13 => TexturePixelFormat.Abgr16F,
                18 => TexturePixelFormat.NormalDxt1,
                19 => TexturePixelFormat.NormalDxt5,
                20 => TexturePixelFormat.NormalDxt5Rga,
                var s_Format => throw new NotSupportedException($"The texture {p_Name} has the format {s_Format}."),
            },
            Options = (Field(0xC) & 1) != 0 ? TextureOptions.SrgbGamma : TextureOptions.None,
            Width = Field(0x10),
            Height = Field(0x14),
            MipCount = Field(0x1C),
            Depth = s_Cube ? 6 : 1,
            SliceCount = s_Cube ? 6 : 1,
        };
        if (s_Image.MipCount is < 1 or > c_MaxMips)
            throw new InvalidDataException($"The texture {p_Name} has {s_Image.MipCount} mip levels.");

        for (var i = 0; i < s_Image.MipCount; i++)
        {
            if (Field(0x20 + 4 * i) != s_Image.MipSize(i, c_RowAlignment))
                throw new InvalidDataException($"Mip level {i} of the {s_Image.Width}x{s_Image.Height} {s_Image.Format} texture {p_Name} has {Field(0x20 + 4 * i)} bytes, not {s_Image.MipSize(i, c_RowAlignment)}.");
        }

        var s_Texels = p_Data[c_HeaderSize..];
        if (s_Texels.Length != s_Image.DataSize(c_RowAlignment))
            throw new InvalidDataException($"The texture {p_Name} has {s_Texels.Length} bytes of texels, not {s_Image.DataSize(c_RowAlignment)}.");
        s_Image.Data = s_Image.RealignRows(s_Texels, c_RowAlignment, 1);

        // The engine keeps blue first.
        if (s_Image.Format == TexturePixelFormat.Argb8888)
        {
            for (var i = 0; i < s_Image.Data.Length; i += 4)
                (s_Image.Data[i], s_Image.Data[i + 2]) = (s_Image.Data[i + 2], s_Image.Data[i]);
        }

        return s_Image;
    }
}
