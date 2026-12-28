using System.Numerics;
using System.Runtime.Intrinsics;

namespace LightBaker;

/// <summary>The random numbers of a path. They come from its place and its number, so a change elsewhere does not change the path.</summary>
public struct PathRandom(Vector3 p_Place, int p_Path)
{
    /// <summary>For <see cref="LightPath.HoleNumber"/> of the next rays.</summary>
    public uint State { get; private set; } = LightPath.Hash(LightPath.Seed(p_Place) + (uint)p_Path);

    public float Next()
    {
        State = LightPath.Hash(State);
        return LightPath.ToNumber(State);
    }
}

/// <summary>
/// What the paths of <see cref="EmbreeBaker"/>, <see cref="GpuBaker"/> and <see cref="WallPairFinder"/> share. scene.glsl and probe.glsl
/// have the same functions, so that a path is the same on the processor and on a card.
/// </summary>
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

    /// <summary>
    /// The start of the random numbers for a place. It comes from the place alone, so another probe elsewhere changes nothing here, and a
    /// second bake follows the same paths.
    /// </summary>
    public static uint Seed(Vector3 p_Place) =>
        Hash(Hash(Hash(BitConverter.SingleToUInt32Bits(p_Place.X)) ^ BitConverter.SingleToUInt32Bits(p_Place.Y)) ^ BitConverter.SingleToUInt32Bits(p_Place.Z));

    /// <summary>Two random numbers that turn the first directions of a probe.</summary>
    public static Vector2 Turn(Vector3 p_Probe) => new(ToNumber(Hash(Seed(p_Probe) + 1)), ToNumber(Hash(Seed(p_Probe) + 2)));

    /// <summary>MathF asks the system for them, and each system rounds in its own way.</summary>
    public static (float Sin, float Cos) SinCos(float p_Turn)
    {
        var (s_Sin, s_Cos) = Vector128.SinCos(Vector128.CreateScalar(p_Turn * MathF.Tau));
        return (s_Sin.ToScalar(), s_Cos.ToScalar());
    }

    /// <summary>
    /// A random number from 0 to 1 that decides if a ray passes a triangle with holes. It does not depend on the order in which the ray
    /// meets them, because each processor and card has its own.
    /// </summary>
    /// <param name="p_Ray">A random number of the ray.</param>
    /// <param name="p_Triangle">Its number among those of all meshes.</param>
    public static float HoleNumber(uint p_Ray, uint p_Triangle, uint p_Placement) => ToNumber(Hash(Hash(p_Ray ^ p_Triangle) ^ p_Placement));

    /// <summary>From 0 to 1.</summary>
    public static float ToNumber(uint p_Hash) => (p_Hash >> 8) / 16777216.0f;

    /// <summary>pcg, https://www.pcg-random.org</summary>
    public static uint Hash(uint p_Value)
    {
        var s_State = p_Value * 747796405u + 2891336453u;
        var s_Word = ((s_State >> (int)((s_State >> 28) + 4)) ^ s_State) * 277803737u;
        return (s_Word >> 22) ^ s_Word;
    }

    /// <summary>The first direction of a path of a probe.</summary>
    /// <param name="p_Turn">Of the probe, see <see cref="Turn"/>.</param>
    /// <param name="p_Paths">The number of all paths.</param>
    public static Vector3 ProbeDirection(Vector2 p_Turn, int p_Path, int p_Paths) =>
        SphereDirection((p_Path + p_Turn.Y) / p_Paths, Fraction(p_Path * 0.61803399f) + p_Turn.X);

    private static float Fraction(float p_Value) => p_Value - MathF.Floor(p_Value);

    private static Vector3 SphereDirection(float p_Height, float p_Turn)
    {
        var y = 1.0f - 2.0f * p_Height;
        var s_Radius = MathF.Sqrt(MathF.Max(0.0f, 1.0f - y * y));
        var (s_Sin, s_Cos) = SinCos(Fraction(p_Turn));
        return new Vector3(s_Radius * s_Cos, y, s_Radius * s_Sin);
    }

    /// <summary>A direction around the normal, with the chance of its cosine.</summary>
    public static Vector3 CosineDirection(Vector3 p_Normal, ref PathRandom p_Random)
    {
        var s_Sum = p_Normal + SphereDirection(p_Random.Next(), p_Random.Next());
        var s_Length = s_Sum.Length();
        return s_Length < 1e-4f ? p_Normal : s_Sum / s_Length;
    }
}
