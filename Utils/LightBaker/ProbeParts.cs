using System.Numerics;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <summary>Light as a probe of the game stores it: per colour three directional numbers and a constant.</summary>
public struct ProbeLight
{
    public Vector4 Red;
    public Vector4 Green;
    public Vector4 Blue;

    /// <summary>The constant of each colour.</summary>
    public readonly Vector3 Constant => new(Red.W, Green.W, Blue.W);

    public void Add(Vector4 p_Basis, Vector3 p_Radiance)
    {
        Red += p_Basis * p_Radiance.X;
        Green += p_Basis * p_Radiance.Y;
        Blue += p_Basis * p_Radiance.Z;
    }
}

/// <summary>The light of one probe in parts that can be scaled and added. collect.comp writes the same numbers.</summary>
/// <param name="p_Numbers">All parts in the order of the baker's output, see <see cref="CountNumbers"/>.</param>
public sealed class ProbeParts(Memory<float> p_Numbers)
{
    /// <summary>The directions of the sky: four squares on each face of a cube.</summary>
    public static readonly Vector3[] SkyDirections =
    [
        new(0.816f, 0.408f, 0.408f), new(0.816f, 0.408f, -0.408f), new(0.816f, -0.408f, 0.408f), new(0.816f, -0.408f, -0.408f),
        new(-0.816f, 0.408f, -0.408f), new(-0.816f, 0.408f, 0.408f), new(-0.816f, -0.408f, -0.408f), new(-0.816f, -0.408f, 0.408f),
        new(-0.408f, 0.816f, -0.408f), new(0.408f, 0.816f, -0.408f), new(-0.408f, 0.816f, 0.408f), new(0.408f, 0.816f, 0.408f),
        new(-0.408f, -0.816f, 0.408f), new(0.408f, -0.816f, 0.408f), new(-0.408f, -0.816f, -0.408f), new(0.408f, -0.816f, -0.408f),
        new(-0.408f, 0.408f, 0.816f), new(0.408f, 0.408f, 0.816f), new(-0.408f, -0.408f, 0.816f), new(0.408f, -0.408f, 0.816f),
        new(0.408f, 0.408f, -0.816f), new(-0.408f, 0.408f, -0.816f), new(0.408f, -0.408f, -0.816f), new(-0.408f, -0.408f, -0.816f),
    ];

    public Span<float> Numbers => p_Numbers.Span;

    /// <summary>The sky's 24 directions (<see cref="SkyDirections"/>), each with radiance 1, seen from the probe.</summary>
    public Span<Vector4> SkyDirect => MemoryMarshal.Cast<float, Vector4>(Numbers[..(SkyDirections.Length * 4)]);

    /// <summary>The same sky after one or more bounces.</summary>
    public Span<ProbeLight> SkyBounced => Lights[..SkyDirections.Length];

    /// <summary>The bounced light of a white sun of strength 1, per step of its path.</summary>
    public Span<ProbeLight> Sun => Lights[SkyDirections.Length..^1];

    public ref ProbeLight Lamps => ref Lights[^1];

    /// <summary>The share of directions that see the back of a surface: high inside a wall or below the ground.</summary>
    public ref float BackFaces => ref Numbers[^1];

    private Span<ProbeLight> Lights => MemoryMarshal.Cast<float, ProbeLight>(Numbers[(SkyDirections.Length * 4)..^1]);

    /// <summary>The light of a surface, from a bake of surfaces: the four inputs of the sky, the sun steps and the lamps.</summary>
    /// <param name="p_Light">One colour for each.</param>
    public void GetSurfaceLight(Span<Vector3> p_Light)
    {
        for (var k = 0; k < 4; ++k)
        {
            p_Light[k] = Vector3.Zero;
            for (var i = 0; i < SkyDirections.Length; ++i)
                p_Light[k] += (new Vector3(SkyDirect[i].W) + SkyBounced[i].Constant) * (k == 0 ? 1.0f : SkyDirections[i][k - 1]);
        }

        for (var i = 0; i < Sun.Length; ++i)
            p_Light[4 + i] = Sun[i].Constant;

        p_Light[4 + Sun.Length] = Lamps.Constant;
    }

    /// <summary>Views of the numbers of many probes.</summary>
    public static ProbeParts[] Split(float[] p_Numbers, int p_SunSteps)
    {
        var s_Count = CountNumbers(p_SunSteps);
        return [.. Enumerable.Range(0, p_Numbers.Length / s_Count).Select(i => new ProbeParts(p_Numbers.AsMemory(i * s_Count, s_Count)))];
    }

    public static int CountNumbers(int p_SunSteps) => SkyDirections.Length * 16 + (p_SunSteps + 1) * 12 + 1;
}
