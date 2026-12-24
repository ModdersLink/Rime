using System;
using System.Linq;
using System.Numerics;

namespace RimeLib.Texture.Images;

/// <summary>Reads a texture as a graphics card does: between its texels, and around its sides.</summary>
public sealed class TextureSampler
{
    private static readonly float[] s_ToLinear = Enumerable.Range(0, 256).Select(i => i <= 10 ? i / 255f / 12.92f : MathF.Pow((i / 255f + 0.055f) / 1.055f, 2.4f)).ToArray();

    private readonly byte[] m_Texels;

    public int Width { get; }
    public int Height { get; }

    /// <param name="p_Level">The mip level that is read.</param>
    public TextureSampler(TextureImage p_Image, int p_Level = 0)
    {
        m_Texels = TextureTexels.Decode(p_Image, p_Level) ?? throw new NotSupportedException($"Textures of the format {p_Image.Format} are not read.");
        (Width, Height) = (TextureImage.Level(p_Image.Width, p_Level), TextureImage.Level(p_Image.Height, p_Level));
    }

    /// <summary>The channels as they are stored, from 0 to 1.</summary>
    public Vector4 Raw(float p_U, float p_V) => Read(p_U, p_V, p_Value => p_Value / 255f);

    /// <summary>The linear colour of a texture of sRGB colours, and its alpha.</summary>
    public Vector4 Linear(float p_U, float p_V) => Read(p_U, p_V, p_Value => s_ToLinear[p_Value]);

    private Vector4 Read(float p_U, float p_V, Func<byte, float> p_Color)
    {
        var (x, y) = (p_U * Width - 0.5f, p_V * Height - 0.5f);
        var (s_Left, s_Top) = ((int)MathF.Floor(x), (int)MathF.Floor(y));
        Vector4 At(int p_X, int p_Y)
        {
            var i = 4 * (Around(p_Y, Height) * Width + Around(p_X, Width));
            return new Vector4(p_Color(m_Texels[i]), p_Color(m_Texels[i + 1]), p_Color(m_Texels[i + 2]), m_Texels[i + 3] / 255f);
        }

        return Vector4.Lerp(Vector4.Lerp(At(s_Left, s_Top), At(s_Left + 1, s_Top), x - s_Left), Vector4.Lerp(At(s_Left, s_Top + 1), At(s_Left + 1, s_Top + 1), x - s_Left), y - s_Top);
    }

    private static int Around(int p_Index, int p_Size) => (p_Index % p_Size + p_Size) % p_Size;
}
