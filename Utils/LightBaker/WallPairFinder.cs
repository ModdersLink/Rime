using System.Collections.Concurrent;
using System.Numerics;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <summary>
/// Follows paths that go through all walls and notes which ones, to find the light that needs two of them gone. It leaves out the
/// light of lamps.
/// </summary>
/// <param name="p_Hidden">The placements that are hidden while all walls stand.</param>
public sealed class WallPairFinder(Scene p_Scene, HashSet<int> p_Hidden, Wall[] p_Walls, int p_Threads)
{
    private const int c_Rays = 1024;
    private const int c_Bounces = 4;
    private const float c_SmallestLight = 0.0005f;
    private const float c_SmallestStops = 0.2f;

    /// <summary>The walls that a path went through.</summary>
    private struct PassedWalls
    {
        private int m_Low;
        private int m_High;

        public int Count { get; private set; }
        public readonly bool AreTooMany => Count > 2;

        /// <summary>The numbers of the walls, the second one is -1 if there is only one.</summary>
        public readonly (int, int) Key => Count == 1 ? (m_Low, -1) : (m_Low, m_High);

        public void Add(int p_Wall)
        {
            if (AreTooMany || Count > 0 && p_Wall == m_Low || Count > 1 && p_Wall == m_High)
                return;

            ++Count;
            if (Count == 1)
                m_Low = p_Wall;
            else if (Count == 2)
                (m_Low, m_High) = (Math.Min(m_Low, p_Wall), Math.Max(m_Low, p_Wall));
        }
    }

    private readonly TimeOfDay[] m_Times = Daylight.PairTimes;
    private readonly Dictionary<int, int> m_WallOfPlacement = FindWalls(p_Walls);

    /// <param name="p_Probes">Each with its brightness at the times of the day while all walls stand.</param>
    /// <returns>The walls of each pair and the probe that needs it most.</returns>
    public (int A, int B, int Probe)[] Find((Vector3 Position, float[] Brightness)[] p_Probes)
    {
        using var s_Rays = new EmbreeScene(p_Scene, p_Threads);
        var s_Found = new ConcurrentBag<(int A, int B, int Probe, float Stops)>();

        Parallel.For(0, p_Probes.Length, new ParallelOptions { MaxDegreeOfParallelism = p_Threads }, i =>
        {
            var s_Light = FollowPaths(s_Rays, p_Probes[i].Position);
            foreach (var ((a, b), s_OfPair) in s_Light)
            {
                if (b < 0)
                    continue;

                var s_Stops = 0.0f;
                for (var t = 0; t < m_Times.Length; ++t)
                {
                    var s_Alone = p_Probes[i].Brightness[t] + c_SmallestLight + (s_Light.GetValueOrDefault((a, -1))?[t] ?? 0.0f) + (s_Light.GetValueOrDefault((b, -1))?[t] ?? 0.0f);
                    s_Stops = MathF.Max(s_Stops, MathF.Log2((s_Alone + s_OfPair[t]) / s_Alone));
                }

                if (s_Stops > c_SmallestStops)
                    s_Found.Add((a, b, i, s_Stops));
            }
        });

        return [.. s_Found.GroupBy(p_Found => (p_Found.A, p_Found.B)).OrderBy(p_Pair => p_Pair.Key)
            .Select(p_Pair => (p_Pair.Key.A, p_Pair.Key.B, p_Pair.OrderByDescending(p_Found => p_Found.Stops).ThenBy(p_Found => p_Found.Probe).First().Probe))];
    }

    private static Dictionary<int, int> FindWalls(Wall[] p_Walls)
    {
        var s_Result = new Dictionary<int, int>();
        foreach (var (i, s_Wall) in p_Walls.Index())
        {
            foreach (var s_Placement in s_Wall.Gone)
                s_Result[s_Placement] = i;
        }

        return s_Result;
    }

    /// <summary>The brightness at each time that comes to a probe through one or two walls, by <see cref="PassedWalls.Key"/>.</summary>
    private Dictionary<(int, int), float[]> FollowPaths(EmbreeScene p_Rays, Vector3 p_Probe)
    {
        var s_Result = new Dictionary<(int, int), float[]>();
        var s_Turn = LightPath.Turn(p_Probe);
        var s_Factor = LightPath.Scale(false).W / c_Rays;

        for (var i = 0; i < c_Rays; ++i)
        {
            var s_Random = new PathRandom(p_Probe, i);
            var s_Passed = new PassedWalls();
            var s_Weight = Vector3.One;
            var s_Direction = LightPath.ProbeDirection(s_Turn, i, c_Rays);
            var s_IsHit = Trace(p_Rays, p_Probe, s_Direction, false, s_Random.State, ref s_Passed, out var s_Hit);

            for (var s_Bounce = 0; s_IsHit && s_Bounce < c_Bounces; ++s_Bounce)
            {
                var s_Origin = s_Hit.Position + s_Hit.Normal * LightPath.SurfaceOffset;
                s_Weight *= p_Scene.Materials[s_Hit.Material].Albedo;
                s_Random.Next();

                for (var t = 0; t < m_Times.Length; ++t)
                {
                    var s_Cosine = Vector3.Dot(s_Hit.Normal, m_Times[t].ToSun);
                    var s_PassedToSun = s_Passed;
                    if (s_Cosine > 0.0f && !Trace(p_Rays, s_Origin, m_Times[t].ToSun, true, s_Random.State, ref s_PassedToSun, out _))
                        Add(s_PassedToSun, t, s_Weight * s_Cosine * m_Times[t].Sun);
                }

                s_Direction = LightPath.CosineDirection(s_Hit.Normal, ref s_Random);
                s_IsHit = Trace(p_Rays, s_Origin, s_Direction, false, s_Random.State, ref s_Passed, out s_Hit);
                if (s_Passed.AreTooMany)
                    break;
            }

            if (s_IsHit)
                continue;

            for (var t = 0; t < m_Times.Length; ++t)
                Add(s_Passed, t, s_Weight * m_Times[t].GetSky(s_Direction));
        }

        return s_Result;

        void Add(PassedWalls p_Passed, int p_Time, Vector3 p_Light)
        {
            if (p_Passed.Count == 0 || p_Passed.AreTooMany)
                return;

            ref var s_Sum = ref CollectionsMarshal.GetValueRefOrAddDefault(s_Result, p_Passed.Key, out _);
            s_Sum ??= new float[m_Times.Length];
            s_Sum[p_Time] += Vector3.Dot(p_Light, GridLight.Luma) * s_Factor;
        }
    }

    /// <summary>Follows a ray through all walls to the first other surface.</summary>
    private bool Trace(EmbreeScene p_Rays, Vector3 p_Origin, Vector3 p_Direction, bool p_IsToSun, uint p_Number, ref PassedWalls p_Passed, out SurfaceHit p_Hit)
    {
        const float c_Step = 0.002f;

        while (p_Rays.Follow(p_Origin, p_Direction, float.PositiveInfinity, p_IsToSun, p_Number, out p_Hit))
        {
            if (!p_Hidden.Contains(p_Hit.Placement))
            {
                if (!m_WallOfPlacement.TryGetValue(p_Hit.Placement, out var s_Wall))
                    return true;

                p_Passed.Add(s_Wall);
            }

            p_Origin = p_Hit.Position + p_Direction * c_Step;
        }

        return false;
    }
}
