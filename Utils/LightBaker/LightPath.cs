using System.Numerics;

namespace LightBaker;

/// <summary>What the paths of <see cref="EmbreeBaker"/>, <see cref="GpuBaker"/> and <see cref="WallPairFinder"/> share.</summary>
public static class LightPath
{
    /// <summary>How far in front of a surface a ray starts.</summary>
    public const float SurfaceOffset = 0.01f;

    /// <summary>The share of the colour of a lamp that is left at its radius, if the light falls with the square of the distance.</summary>
    public const float LampThreshold = 0.01f;

    /// <summary>
    /// The factors that a light probe of the game has: the square root of 3 for the direction, and two thirds of it for the constant.
    /// </summary>
    private static readonly Vector4 s_ProbeScale = new(1.7320508f, 1.7320508f, 1.7320508f, 1.1547005f);

    /// <summary>The factors of the first direction of a path and of the constant in the light of a point.</summary>
    public static Vector4 Scale(bool p_IsSurface) => p_IsSurface ? Vector4.UnitW : s_ProbeScale;

    /// <summary>Two random numbers that turn the first directions of a probe.</summary>
    public static Vector2 Turn(Random p_Random) => new(p_Random.NextSingle(), p_Random.NextSingle());

    public static Vector3 SphereDirection(float p_Height, float p_Turn)
    {
        var y = 1.0f - 2.0f * p_Height;
        var s_Radius = MathF.Sqrt(MathF.Max(0.0f, 1.0f - y * y));
        var (s_Sin, s_Cos) = MathF.SinCos(p_Turn * MathF.Tau);
        return new Vector3(s_Radius * s_Cos, y, s_Radius * s_Sin);
    }

    /// <summary>A direction around the normal, with the chance of its cosine.</summary>
    public static Vector3 CosineDirection(Vector3 p_Normal, Random p_Random)
    {
        var s_Sum = p_Normal + SphereDirection(p_Random.NextSingle(), p_Random.NextSingle());
        var s_Length = s_Sum.Length();
        return s_Length < 1e-4f ? p_Normal : s_Sum / s_Length;
    }
}
