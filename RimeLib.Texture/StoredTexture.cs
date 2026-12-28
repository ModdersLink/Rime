using RimeLib.Texture.DDS;
using RimeLib.Texture.Images;

namespace RimeLib.Texture;

/// <summary>A level of a texture in its own format. It decodes only the texels that are read, which needs less memory than all of them.</summary>
public sealed record StoredTexture(TexturePixelFormat Format, int Width, int Height, bool IsSrgb, byte[] Data)
{
    /// <summary>Blue, green, red and alpha.</summary>
    public (byte Blue, byte Green, byte Red, byte Alpha) ReadTexel(int p_X, int p_Y)
    {
        var s_Side = Format.BlockSize() == 0 ? 1 : 4;
        var s_Size = Format.BlockSize() == 0 ? Format.TexelSize() : Format.BlockSize();
        var s_First = p_Y / s_Side * (int)Format.RowSize(Width) + p_X / s_Side * s_Size;
        var s_Pixels = Decode(Format, s_Side, s_Side, Data[s_First..(s_First + s_Size)])!;
        var s_At = (p_Y % s_Side * s_Side + p_X % s_Side) * 4;
        return (s_Pixels[s_At], s_Pixels[s_At + 1], s_Pixels[s_At + 2], s_Pixels[s_At + 3]);
    }

    internal static bool CanDecode(TexturePixelFormat p_Format) => Decode(p_Format, 0, 0, []) is not null;

    /// <summary>The texels with blue first, or null for a format that has no decoder.</summary>
    internal static byte[]? Decode(TexturePixelFormat p_Format, int p_Width, int p_Height, byte[] p_Data) => p_Format switch
    {
        TexturePixelFormat.Dxt1 or TexturePixelFormat.Dxt1A or TexturePixelFormat.NormalDxt1 => DXTDecoder.DecodeDXT1Texture(p_Width, p_Height, p_Data, false),
        TexturePixelFormat.Dxt3 => DXTDecoder.DecodeDXT23Texture(p_Width, p_Height, p_Data, false),
        TexturePixelFormat.Dxt5 or TexturePixelFormat.NormalDxt5 or TexturePixelFormat.NormalDxt5Rga => DXTDecoder.DecodeDXT45Texture(p_Width, p_Height, p_Data, false),
        TexturePixelFormat.Dxt5A => DXTDecoder.DecodeBC4(p_Width, p_Height, p_Data),
        TexturePixelFormat.NormalDxn => DXTDecoder.DecodeBC5Texture(p_Width, p_Height, p_Data, false),
        TexturePixelFormat.Argb8888 => DXTDecoder.DecodeARGB8888(p_Width, p_Height, p_Data),
        TexturePixelFormat.L8 => DXTDecoder.DecodeL8(p_Width, p_Height, p_Data),
        _ => null,
    };
}
