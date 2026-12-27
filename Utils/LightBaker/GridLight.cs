using System.Numerics;

namespace LightBaker;

/// <summary>The light of a probe in the parts that the game mixes: four of the sky, the steps of the sun, the lamps.</summary>
public sealed record GridLight
{
    /// <summary>The last one is the sun of the level.</summary>
    public const int SunSteps = 16;
    public const int SkyParts = 4;
    public const int PartCount = SkyParts + SunSteps + 1;

    public static readonly Vector3 Luma = new(0.3f, 0.59f, 0.11f);

    /// <summary>
    /// The factors of the parts at four times of the day, with the sun of the level and at night, about those of the day of Grand
    /// Bazaar. The bake needs them only to compare light.
    /// </summary>
    private static readonly float[][] s_Times = [.. new[] { 1, 4, 9, 13, SunSteps - 1 }.Select(p_Step => MakeTime(0.15f, 0.7f, p_Step, 0.0f)), MakeTime(0.015f, 0.0f, 0, 0.25f)];

    public static int TimeCount => s_Times.Length;

    public ProbeLight[] Parts { get; init; } = new ProbeLight[PartCount];

    /// <summary>The sky that the probe sees, of radiance 1.</summary>
    public Vector4 OpenSky { get; init; }

    public GridLight() { }

    /// <summary>The 24 directions of the sky become a constant and one part for each axis.</summary>
    public GridLight(ProbeParts p_Baked)
    {
        for (var i = 0; i < ProbeParts.SkyDirections.Length; ++i)
        {
            var s_Direct = p_Baked.SkyDirect[i];
            var s_Direction = ProbeParts.SkyDirections[i];
            OpenSky += s_Direct;

            for (var k = 0; k < SkyParts; ++k)
            {
                var s_Factor = k == 0 ? 1.0f : s_Direction[k - 1];
                AddLight(ref Parts[k], new ProbeLight { Red = s_Direct, Green = s_Direct, Blue = s_Direct }, s_Factor);
                AddLight(ref Parts[k], p_Baked.SkyBounced[i], s_Factor);
            }
        }

        p_Baked.Sun.CopyTo(Parts.AsSpan(SkyParts));
        Parts[^1] = p_Baked.Lamps;
    }

    public static GridLight OfLamps(ProbeLight p_Lamps)
    {
        var s_Light = new GridLight();
        s_Light.Parts[^1] = p_Lamps;
        return s_Light;
    }

    public void Add(GridLight p_Other, float p_Factor)
    {
        for (var i = 0; i < Parts.Length; ++i)
            AddLight(ref Parts[i], p_Other.Parts[i], p_Factor);
    }

    /// <summary>This light and what changed from one light to another.</summary>
    public GridLight With(GridLight p_From, GridLight p_To)
    {
        var s_Light = new GridLight { Parts = [.. Parts], OpenSky = OpenSky + p_To.OpenSky - p_From.OpenSky };
        s_Light.Add(p_To, 1.0f);
        s_Light.Add(p_From, -1.0f);
        return s_Light;
    }

    public void Scale(float p_Factor)
    {
        foreach (ref var s_Part in Parts.AsSpan())
        {
            s_Part.Red *= p_Factor;
            s_Part.Green *= p_Factor;
            s_Part.Blue *= p_Factor;
        }
    }

    /// <summary>The brightness from six sides at each of the <see cref="s_Times"/>.</summary>
    public IEnumerable<float> SampleBrightness()
    {
        for (var s_Time = 0; s_Time < TimeCount; ++s_Time)
        {
            var s_Light = GetBrightness(s_Time);

            for (var i = 0; i < 3; ++i)
            {
                yield return MathF.Max(s_Light.W + s_Light[i], 1e-5f);
                yield return MathF.Max(s_Light.W - s_Light[i], 1e-5f);
            }
        }
    }

    /// <summary>The three directional numbers and the constant of the brightness at one of the times.</summary>
    public Vector4 GetBrightness(int p_Time)
    {
        var s_Sum = Vector4.Zero;
        for (var i = 0; i < PartCount; ++i)
            s_Sum += GetBrightness(Parts[i]) * s_Times[p_Time][i];

        return s_Sum;
    }

    /// <summary>The three directional numbers and the constant of the brightness.</summary>
    public static Vector4 GetBrightness(ProbeLight p_Light) => p_Light.Red * Luma.X + p_Light.Green * Luma.Y + p_Light.Blue * Luma.Z;

    /// <summary>The brightness of a surface at one of the times.</summary>
    /// <param name="p_Colours">One for each part.</param>
    public static float GetBrightness(ReadOnlySpan<Vector3> p_Colours, int p_Time)
    {
        var s_Sum = 0.0f;
        for (var i = 0; i < p_Colours.Length; ++i)
            s_Sum += Vector3.Dot(p_Colours[i], Luma) * s_Times[p_Time][i];

        return MathF.Max(s_Sum, 0.0f);
    }

    /// <summary>The colours that each part gives to a surface with this normal.</summary>
    public static Vector3 GetColour(in ProbeLight p_Light, Vector4 p_Normal) =>
        new(Vector4.Dot(p_Light.Red, p_Normal), Vector4.Dot(p_Light.Green, p_Normal), Vector4.Dot(p_Light.Blue, p_Normal));

    private static float[] MakeTime(float p_Sky, float p_Sun, int p_Step, float p_Lamps)
    {
        var s_Factors = new float[PartCount];
        s_Factors[0] = p_Sky;
        s_Factors[2] = p_Sky / 2.0f;
        s_Factors[SkyParts + p_Step] = p_Sun;
        s_Factors[^1] = p_Lamps;
        return s_Factors;
    }

    private static void AddLight(ref ProbeLight p_Sum, ProbeLight p_Light, float p_Factor)
    {
        p_Sum.Red += p_Light.Red * p_Factor;
        p_Sum.Green += p_Light.Green * p_Factor;
        p_Sum.Blue += p_Light.Blue * p_Factor;
    }
}
