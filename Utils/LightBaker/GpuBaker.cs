using System.Numerics;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <summary>Follows the paths on the graphics card. <see cref="EmbreeBaker"/> does the same on the processor: change both, then run mode=compare.</summary>
public sealed class GpuBaker : ILightBaker
{
    /// <summary>Data of scene.glsl.</summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private struct Data
    {
        public ulong Tree;
        public ulong Vertices;
        public ulong Indices;
        public ulong TriangleMaterials;
        public ulong Materials;
        public ulong Lamps;
        public ulong Suns;
        public ulong SkyDirections;
        public ulong Points;
        public ulong Paths;
        public ulong Results;
        public ulong Met;
        public ulong Walls;
        public ulong States;
        public ulong FirstStates;
        public ulong Changed;
        public ulong FirstChanged;
        public ulong Standing;
        public Vector4 Scale;
        public float SurfaceOffset;
        public float LampThreshold;
        public int LampCount;
        public int SunCount;
        public int Rays;
        public int Bounces;
        public int IsSurface;
        public int MetSize;
    }

    /// <summary>Material of scene.glsl.</summary>
    private readonly record struct CardMaterial(Vector3 Albedo, float OpenShare, int IsDoubleSided, int CastsShadow);

    /// <summary>A path to follow again. The shaders read its two numbers.</summary>
    private readonly record struct ChangedPath(int State, int Path);

    private const int c_PathsPerBatch = 1 << 21;
    /// <summary>The modes of scene.glsl.</summary>
    private const uint c_Notes = 1;
    private const uint c_Changes = 2;
    /// <summary>The size of sunLight in paths.comp.</summary>
    private const int c_MostSuns = 32;

    private readonly Gpu m_Gpu;
    private readonly IGpuScene m_Triangles;
    private readonly GpuBuffer m_Materials;
    private GpuBuffer m_Lamps;
    private readonly GpuBuffer m_Suns;
    private readonly GpuBuffer m_SkyDirections;
    private readonly GpuShader m_Paths;
    private readonly GpuShader m_NotingPaths;
    private readonly GpuShader m_ChangedPaths;
    private readonly GpuShader m_Collect;
    private readonly GpuShader m_CollectChanges;
    private Data m_Data;
    /// <summary>The numbers of one batch.</summary>
    private readonly float[] m_Numbers;
    private readonly ProbeParts[] m_Parts;

    public GpuBaker(Gpu p_Gpu, Scene p_Scene, Vector3[] p_SunDirections, BakeSettings p_Settings)
    {
        if (p_SunDirections.Length > c_MostSuns)
            throw new ArgumentException($"The card takes at most {c_MostSuns} sun steps");

        m_Gpu = p_Gpu;
        m_Triangles = p_Gpu.HasRayTracing ? new GpuScene(p_Gpu, p_Scene) : new GpuTreeScene(p_Gpu, p_Scene);
        m_Materials = p_Gpu.Upload<CardMaterial>(p_Scene.Materials.Select(p_Material =>
            new CardMaterial(p_Material.Albedo, p_Material.OpenShare, p_Material.IsDoubleSided ? 1 : 0, p_Material.CastsShadow ? 1 : 0)).ToArray());
        m_Lamps = p_Gpu.Upload<Lamp>(CollectionsMarshal.AsSpan(p_Scene.Lamps));
        m_Suns = p_Gpu.Upload<Vector3>(p_SunDirections);
        m_SkyDirections = p_Gpu.Upload<Vector3>(ProbeParts.SkyDirections);
        m_Paths = m_Triangles.LoadShader("paths");
        m_NotingPaths = m_Triangles.LoadShader("paths", c_Notes);
        m_ChangedPaths = m_Triangles.LoadShader("paths", c_Changes);
        m_Collect = p_Gpu.LoadShader("collect.spv");
        m_CollectChanges = p_Gpu.LoadShader("collect.spv", c_Changes);
        m_Data = new Data
        {
            Tree = m_Triangles.Tree,
            Vertices = m_Triangles.Vertices.Address,
            Indices = m_Triangles.Indices.Address,
            TriangleMaterials = m_Triangles.TriangleMaterials.Address,
            Materials = m_Materials.Address,
            Walls = m_Triangles.Walls.Address,
            Lamps = m_Lamps.Address,
            Suns = m_Suns.Address,
            SkyDirections = m_SkyDirections.Address,
            SurfaceOffset = LightPath.SurfaceOffset,
            LampThreshold = LightPath.LampThreshold,
            LampCount = p_Scene.Lamps.Count,
            SunCount = p_SunDirections.Length,
            Rays = p_Settings.Rays,
            Bounces = p_Settings.Bounces,
        };
        m_Numbers = new float[Math.Max(1, c_PathsPerBatch / p_Settings.Rays) * ProbeParts.CountNumbers(p_SunDirections.Length)];
        m_Parts = ProbeParts.Split(m_Numbers, p_SunDirections.Length);
    }

    public void SetLamps(Lamp[] p_Lamps)
    {
        m_Gpu.Destroy(m_Lamps);
        m_Lamps = m_Gpu.Upload<Lamp>(p_Lamps);
        m_Data.Lamps = m_Lamps.Address;
        m_Data.LampCount = p_Lamps.Length;
    }

    public float[] Trace(Vector3[] p_Rays)
    {
        var s_Hits = new float[p_Rays.Length / 2 * 8];
        var s_RayBuffer = m_Gpu.Upload<Vector3>(p_Rays);
        var s_HitBuffer = m_Gpu.CreateBuffer((ulong)s_Hits.Length * sizeof(float));
        var s_DataBuffer = m_Gpu.Upload<Data>([m_Data with { Points = s_RayBuffer.Address, Results = s_HitBuffer.Address }]);
        var s_Shader = m_Triangles.LoadShader("trace");

        m_Gpu.Run(s_Shader, s_DataBuffer, 0, p_Rays.Length / 2);
        m_Gpu.Download<float>(s_HitBuffer, s_Hits);

        m_Gpu.Destroy(s_RayBuffer);
        m_Gpu.Destroy(s_HitBuffer);
        m_Gpu.Destroy(s_DataBuffer);
        m_Gpu.Destroy(s_Shader);
        return s_Hits;
    }

    /// <summary>Bakes while the results are read, so that only one batch of them is in memory.</summary>
    public IEnumerable<IReadOnlyList<ProbeParts>> Bake(Vector3[] p_Points, bool p_AreSurfaces)
    {
        var s_Count = p_AreSurfaces ? p_Points.Length / 2 : p_Points.Length;
        var s_BatchSize = Math.Min(s_Count, m_Parts.Length);

        var s_PointBuffer = m_Gpu.Upload<Vector3>(p_Points);
        var s_PathBuffer = CreatePathBuffer(s_BatchSize * m_Data.Rays);
        var s_ResultBuffer = m_Gpu.CreateBuffer((ulong)m_Numbers.Length * sizeof(float));
        var s_DataBuffer = m_Gpu.Upload<Data>([m_Data with
        {
            Points = s_PointBuffer.Address,
            Paths = s_PathBuffer.Address,
            Results = s_ResultBuffer.Address,
            Scale = LightPath.Scale(p_AreSurfaces),
            IsSurface = p_AreSurfaces ? 1 : 0,
        }]);

        try
        {
            for (var s_Start = 0; s_Start < s_Count; s_Start += s_BatchSize)
            {
                var s_Probes = Math.Min(s_BatchSize, s_Count - s_Start);
                m_Gpu.Run(m_Paths, s_DataBuffer, s_Start, s_Probes * m_Data.Rays);
                m_Gpu.Run(m_Collect, s_DataBuffer, s_Start, s_Probes * CountRuns());
                m_Gpu.Download<float>(s_ResultBuffer, m_Numbers.AsSpan(0, s_Probes * ProbeParts.CountNumbers(m_Data.SunCount)));
                yield return new ArraySegment<ProbeParts>(m_Parts, 0, s_Probes);
            }
        }
        finally
        {
            foreach (var s_Buffer in new[] { s_PointBuffer, s_PathBuffer, s_ResultBuffer, s_DataBuffer })
                m_Gpu.Destroy(s_Buffer);
        }
    }

    /// <summary>
    /// Bakes points with all walls standing, and finds what they gain when walls are gone. Only the paths that meet something of these walls
    /// are followed again.
    /// </summary>
    /// <param name="p_States">In the order of the points.</param>
    /// <returns>In batches the light of the points, then the numbers of the states that change it and what each one adds. The next batch
    /// overwrites both.</returns>
    public IEnumerable<(IReadOnlyList<ProbeParts> Light, IEnumerable<(int[] States, IReadOnlyList<ProbeParts> Changes)> Changes)> BakeWalls(Vector3[] p_Points, WallState[] p_States, int p_Rays)
    {
        // Fewer than in other bakes, because there are two buffers of paths and the bits of all states
        const int c_Paths = c_PathsPerBatch / 4;
        const int c_MostStates = 4096;
        if (p_Points.Length == 0)
            yield break;

        var s_BatchSize = Math.Min(p_Points.Length, c_Paths / p_Rays);
        var s_MetSize = (p_Rays + 31) / 32;
        var s_FirstStates = new int[p_Points.Length + 1];
        foreach (var s_State in p_States)
            ++s_FirstStates[s_State.Point + 1];
        for (var i = 0; i < p_Points.Length; ++i)
            s_FirstStates[i + 1] += s_FirstStates[i];
        int GetEnd(int p_Start) => s_FirstStates[Math.Min(p_Points.Length, p_Start + s_BatchSize)];
        var s_MostStates = Enumerable.Range(0, (p_Points.Length + s_BatchSize - 1) / s_BatchSize).Max(i => GetEnd(i * s_BatchSize) - s_FirstStates[i * s_BatchSize]);

        var s_NumberCount = ProbeParts.CountNumbers(m_Data.SunCount);
        var s_LightNumbers = new float[s_BatchSize * s_NumberCount];
        var s_Light = ProbeParts.Split(s_LightNumbers, m_Data.SunCount);
        var s_ChangeNumbers = new float[Math.Min(c_MostStates, s_MostStates) * s_NumberCount];
        var s_Changes = ProbeParts.Split(s_ChangeNumbers, m_Data.SunCount);
        var s_Met = new uint[s_MostStates * s_MetSize];

        var s_Buffers = new List<GpuBuffer>();
        GpuBuffer Keep(GpuBuffer p_Buffer)
        {
            s_Buffers.Add(p_Buffer);
            return p_Buffer;
        }

        var s_ResultBuffer = Keep(m_Gpu.CreateBuffer((ulong)Math.Max(s_LightNumbers.Length, s_ChangeNumbers.Length) * sizeof(float)));
        var s_MetBuffer = Keep(m_Gpu.CreateBuffer((ulong)s_Met.Length * sizeof(uint)));
        var s_ChangedStates = Keep(m_Gpu.CreateBuffer((ulong)(c_MostStates * Marshal.SizeOf<WallState>())));
        var s_ChangedBuffer = Keep(m_Gpu.CreateBuffer((ulong)(c_Paths * Marshal.SizeOf<ChangedPath>())));
        var s_FirstChangedBuffer = Keep(m_Gpu.CreateBuffer((c_MostStates + 1) * sizeof(int)));
        var s_Standing = m_Data with
        {
            Points = Keep(m_Gpu.Upload<Vector3>(p_Points)).Address,
            Paths = Keep(CreatePathBuffer(s_BatchSize * p_Rays)).Address,
            Results = s_ResultBuffer.Address,
            Met = s_MetBuffer.Address,
            MetSize = s_MetSize,
            States = Keep(m_Gpu.Upload<WallState>(p_States)).Address,
            FirstStates = Keep(m_Gpu.Upload<int>(s_FirstStates)).Address,
            Scale = LightPath.Scale(false),
            Rays = p_Rays,
        };
        var s_StandingBuffer = Keep(m_Gpu.Upload<Data>([s_Standing]));
        var s_GoneBuffer = Keep(m_Gpu.Upload<Data>([s_Standing with
        {
            Standing = s_Standing.Paths,
            Paths = Keep(CreatePathBuffer(c_Paths)).Address,
            States = s_ChangedStates.Address,
            Changed = s_ChangedBuffer.Address,
            FirstChanged = s_FirstChangedBuffer.Address,
        }]));

        try
        {
            for (var s_Start = 0; s_Start < p_Points.Length; s_Start += s_BatchSize)
            {
                var s_Count = Math.Min(s_BatchSize, p_Points.Length - s_Start);
                m_Gpu.Clear(s_MetBuffer);
                m_Gpu.Run(m_NotingPaths, s_StandingBuffer, s_Start, s_Count * p_Rays);
                m_Gpu.Run(m_Collect, s_StandingBuffer, s_Start, s_Count * CountRuns());
                m_Gpu.Download<float>(s_ResultBuffer, s_LightNumbers.AsSpan(0, s_Count * s_NumberCount));
                m_Gpu.Download<uint>(s_MetBuffer, s_Met.AsSpan(0, (GetEnd(s_Start) - s_FirstStates[s_Start]) * s_MetSize));
                yield return (new ArraySegment<ProbeParts>(s_Light, 0, s_Count), BakeChanges(s_Start));
            }
        }
        finally
        {
            foreach (var s_Buffer in s_Buffers)
                m_Gpu.Destroy(s_Buffer);
        }

        IEnumerable<(int[], IReadOnlyList<ProbeParts>)> BakeChanges(int p_Start)
        {
            var (s_First, s_End) = (s_FirstStates[p_Start], GetEnd(p_Start));
            for (var s_State = s_First; s_State < s_End;)
            {
                var s_States = new List<int>();
                var s_FirstChanged = new List<int> { 0 };
                var s_Changed = new List<ChangedPath>();
                for (; s_State < s_End && s_States.Count < c_MostStates && s_Changed.Count + p_Rays <= c_Paths; ++s_State)
                {
                    var s_Paths = s_Met.AsSpan((s_State - s_First) * s_MetSize, s_MetSize);
                    for (var i = 0; i < s_MetSize; ++i)
                    {
                        for (var s_Bits = s_Paths[i]; s_Bits != 0; s_Bits &= s_Bits - 1)
                            s_Changed.Add(new ChangedPath(s_States.Count, i * 32 + BitOperations.TrailingZeroCount(s_Bits)));
                    }

                    if (s_Changed.Count > s_FirstChanged[^1])
                    {
                        s_States.Add(s_State);
                        s_FirstChanged.Add(s_Changed.Count);
                    }
                }

                if (s_States.Count == 0)
                    yield break;

                m_Gpu.Write<WallState>(s_ChangedStates, 0, s_States.Select(i => p_States[i]).ToArray());
                m_Gpu.Write<ChangedPath>(s_ChangedBuffer, 0, CollectionsMarshal.AsSpan(s_Changed));
                m_Gpu.Write<int>(s_FirstChangedBuffer, 0, CollectionsMarshal.AsSpan(s_FirstChanged));
                m_Gpu.Run(m_ChangedPaths, s_GoneBuffer, p_Start, s_Changed.Count);
                m_Gpu.Run(m_CollectChanges, s_GoneBuffer, p_Start, s_States.Count * CountRuns());
                m_Gpu.Download<float>(s_ResultBuffer, s_ChangeNumbers.AsSpan(0, s_States.Count * s_NumberCount));
                yield return ([.. s_States], new ArraySegment<ProbeParts>(s_Changes, 0, s_States.Count));
            }
        }
    }

    /// <summary>The sky that a point sees, then the bounced sky, the sun steps and the lamps.</summary>
    private int CountRuns() => 1 + ProbeParts.SkyDirections.Length + m_Data.SunCount + 1;

    private GpuBuffer CreatePathBuffer(int p_Paths) => m_Gpu.CreateBuffer((ulong)p_Paths * (ulong)(m_Data.SunCount + 3) * sizeof(uint));

    public void Dispose()
    {
        foreach (var s_Shader in new[] { m_Paths, m_NotingPaths, m_ChangedPaths, m_Collect, m_CollectChanges })
            m_Gpu.Destroy(s_Shader);

        m_Triangles.Dispose();
        foreach (var s_Buffer in new[] { m_Materials, m_Lamps, m_Suns, m_SkyDirections })
            m_Gpu.Destroy(s_Buffer);
    }
}
