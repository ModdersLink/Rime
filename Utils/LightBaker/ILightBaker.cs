using System.Numerics;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <param name="Rays">Paths for each probe.</param>
public sealed record BakeSettings(int Rays, int Bounces);

/// <summary>A point while one or two walls are gone. The shaders read this as State of scene.glsl.</summary>
/// <param name="Point">Its number.</param>
/// <param name="First">Or <see cref="PlacementWalls.All"/>.</param>
/// <param name="Second">Or <see cref="PlacementWalls.None"/>.</param>
public readonly record struct WallState(int Point, int First, int Second = PlacementWalls.None);

/// <summary>Follows light through a <see cref="Scene"/>.</summary>
public interface ILightBaker : IDisposable
{
    /// <summary>The light at each point in order, in batches. The next batch overwrites the numbers. Only for a scene without hidden placements.</summary>
    /// <param name="p_Points">Positions, or pairs of a position and a normal for surfaces.</param>
    /// <param name="p_AreSurfaces">Finds the light that surfaces get. The results are in W of each part.</param>
    IEnumerable<IReadOnlyList<ProbeParts>> Bake(Vector3[] p_Points, bool p_AreSurfaces);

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
