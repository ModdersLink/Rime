using System.Numerics;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <param name="Rays">Paths for each probe.</param>
public sealed record BakeSettings(int Rays, int Bounces);

/// <summary>A point while one or two walls are gone. The shaders read this as State of scene.glsl.</summary>
/// <param name="Point">Its number.</param>
/// <param name="First">Or <see cref="PlacementWalls.All"/>.</param>
/// <param name="Second">Or <see cref="PlacementWalls.None"/>.</param>
public readonly record struct WallState(int Point, int First, int Second = PlacementWalls.None)
{
    /// <summary>The number of the first state of each point, and at the end the count of all.</summary>
    /// <param name="p_States">In the order of the points.</param>
    public static int[] FindFirst(WallState[] p_States, int p_PointCount)
    {
        var s_First = new int[p_PointCount + 1];
        foreach (var s_State in p_States)
            ++s_First[s_State.Point + 1];
        for (var i = 0; i < p_PointCount; ++i)
            s_First[i + 1] += s_First[i];
        return s_First;
    }
}

/// <summary>Follows light through a <see cref="Scene"/>.</summary>
public interface ILightBaker : IDisposable
{
    /// <summary>The light at each point in order, in batches. The next batch overwrites the numbers. Only for a scene without hidden placements.</summary>
    /// <param name="p_Points">Positions, or pairs of a position and a normal for surfaces.</param>
    /// <param name="p_AreSurfaces">Finds the light that surfaces get. The results are in W of each part.</param>
    IEnumerable<IReadOnlyList<ProbeParts>> Bake(Vector3[] p_Points, bool p_AreSurfaces);

    /// <summary>
    /// Bakes points with all walls standing, and finds what they gain when walls are gone. Only the paths that meet something of these walls
    /// are followed again.
    /// </summary>
    /// <param name="p_States">In the order of the points.</param>
    /// <returns>In batches the light of the points, then the numbers of the states that change it and what each one adds. The next batch
    /// overwrites both.</returns>
    IEnumerable<(IReadOnlyList<ProbeParts> Light, IEnumerable<(int[] States, IReadOnlyList<ProbeParts> Changes)> Changes)> BakeWalls(Vector3[] p_Points, WallState[] p_States, int p_Rays);

    /// <summary>For the next bake, in place of the lamps of the scene.</summary>
    void SetLamps(Lamp[] p_Lamps);

    /// <summary>Position, normal, placement and distance of the first front face on each ray. The distance is -1 if there is none.</summary>
    /// <param name="p_Rays">Pairs of origin and direction.</param>
    float[] Trace(Vector3[] p_Rays);

    /// <summary>The light of surfaces in batches.</summary>
    /// <returns>For each batch the number of its first place, the number of places, and one colour for each part of <see cref="GridLight"/>
    /// of each place. The next batch overwrites the colours.</returns>
    IEnumerable<(int First, int Count, Vector3[] Light)> BakeSurfaces((Vector3 Position, Vector3 Normal)[] p_Places, int p_Threads)
    {
        // The same factor as LightPath gives the constant of a probe
        var s_Scale = LightPath.Scale(false).W;
        var s_Light = Array.Empty<Vector3>();
        var s_First = 0;

        foreach (var s_Batch in Bake(MemoryMarshal.Cast<(Vector3, Vector3), Vector3>(p_Places).ToArray(), true))
        {
            Array.Resize(ref s_Light, Math.Max(s_Light.Length, s_Batch.Count * GridLight.PartCount));
            Parallel.For(0, s_Batch.Count, new ParallelOptions { MaxDegreeOfParallelism = p_Threads }, i =>
            {
                var s_Place = s_Light.AsSpan(i * GridLight.PartCount, GridLight.PartCount);
                s_Batch[i].GetSurfaceLight(s_Place);
                foreach (ref var s_Colour in s_Place)
                    s_Colour *= s_Scale;
            });
            yield return (s_First, s_Batch.Count, s_Light);
            s_First += s_Batch.Count;
        }
    }
}
