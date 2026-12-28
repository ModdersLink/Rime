using System.Numerics;
using RimeLib.Texture.Images;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>A compressed texture of colours that a shader gave.</summary>
internal static class PaintedTexture
{
    /// <param name="p_Colors">The linear colour and the alpha of each texel.</param>
    public static TextureImage Create(int p_Width, int p_Height, IReadOnlyList<Vector4> p_Colors)
    {
        var s_Data = new byte[4 * p_Colors.Count];
        for (var i = 0; i < p_Colors.Count; i++)
        {
            (s_Data[4 * i], s_Data[4 * i + 1], s_Data[4 * i + 2]) = (ImageImport.Srgb(p_Colors[i].X), ImageImport.Srgb(p_Colors[i].Y), ImageImport.Srgb(p_Colors[i].Z));
            s_Data[4 * i + 3] = (byte)MathF.Round(System.Math.Clamp(p_Colors[i].W, 0, 1) * byte.MaxValue);
        }

        var s_Image = new TextureImage
        {
            Kind = TextureKind.Texture2D, Format = TexturePixelFormat.Argb8888, Options = TextureOptions.NoSkipMip | TextureOptions.SrgbGamma, Width = p_Width, Height = p_Height, Data = s_Data,
        };
        ImageImport.GenerateMips(s_Image);
        ImageImport.Compress(s_Image);
        return s_Image;
    }
}
