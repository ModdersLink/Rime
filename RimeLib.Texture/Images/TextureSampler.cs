using System;
using System.Linq;
using System.Numerics;
using RimeLib.Math;

namespace RimeLib.Texture.Images;

/// <summary>Reads a texture as a graphics card does: between its texels, and around its sides.</summary>
public sealed class TextureSampler
{
    private static readonly float[] s_ToLinear = Enumerable.Range(0, 256).Select(i => i <= 10 ? i / 255f / 12.92f : (float)StableMath.Pow((i / 255f + 0.055f) / 1.055f, 2.4f)).ToArray();

    private static readonly float[] s_ToShare = Enumerable.Range(0, 256).Select(i => i / 255f).ToArray();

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
    public Vector4 Raw(float p_U, float p_V) => Read(p_U, p_V, s_ToShare);

    /// <summary>The linear colour of a texture of sRGB colours, and its alpha.</summary>
    public Vector4 Linear(float p_U, float p_V) => Read(p_U, p_V, s_ToLinear);

    private Vector4 Read(float p_U, float p_V, float[] p_Color)
    {
        var (x, y) = (p_U * Width - 0.5f, p_V * Height - 0.5f);
        var (s_Left, s_Top) = ((int)MathF.Floor(x), (int)MathF.Floor(y));
        var (s_Right, s_Bottom) = (4 * Around(s_Left + 1, Width), 4 * Width * Around(s_Top + 1, Height));
        var (s_LeftAt, s_TopAt) = (4 * Around(s_Left, Width), 4 * Width * Around(s_Top, Height));
        return StableMath.Lerp(StableMath.Lerp(At(s_TopAt + s_LeftAt, p_Color), At(s_TopAt + s_Right, p_Color), x - s_Left),
            StableMath.Lerp(At(s_Bottom + s_LeftAt, p_Color), At(s_Bottom + s_Right, p_Color), x - s_Left), y - s_Top);
    }

    private Vector4 At(int p_Offset, float[] p_Color)
    {
        var s_Texel = m_Texels.AsSpan(p_Offset, 4);
        return new Vector4(p_Color[s_Texel[0]], p_Color[s_Texel[1]], p_Color[s_Texel[2]], s_ToShare[s_Texel[3]]);
    }

    /// <summary>The place in a texture that repeats. The sizes of most are powers of two.</summary>
    private static int Around(int p_Index, int p_Size) => (p_Size & p_Size - 1) == 0 ? p_Index & p_Size - 1 : (p_Index % p_Size + p_Size) % p_Size;
}
