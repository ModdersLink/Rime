using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <summary>Follows the paths on the graphics card. <see cref="EmbreeBaker"/> does the same on the processor: change both.</summary>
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
        public ulong Turns;
        public ulong Paths;
        public ulong Results;
        public ulong Met;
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

    private const int c_PathsPerBatch = 1 << 21;
    /// <summary>The size of sunLight in paths.comp.</summary>
    private const int c_MostSuns = 32;

    private readonly Gpu m_Gpu;
    private readonly GpuScene m_Triangles;
    private readonly GpuBuffer m_Materials;
    private GpuBuffer m_Lamps;
    private readonly GpuBuffer m_Suns;
    private readonly GpuBuffer m_SkyDirections;
    private readonly GpuShader m_Paths;
    private readonly GpuShader m_Collect;
    private readonly GpuShader m_Met;
    private Data m_Data;
    /// <summary>The numbers of one batch.</summary>
    private float[] m_Numbers;
    private ProbeParts[] m_Parts;
    /// <summary>For each seed what <see cref="LightPath.Turn"/> gives. The walls need the same ones millions of times.</summary>
    private Vector2[] m_Turns = [];

    public GpuBaker(Gpu p_Gpu, Scene p_Scene, Vector3[] p_SunDirections, BakeSettings p_Settings)
    {
        if (p_SunDirections.Length > c_MostSuns)
            throw new ArgumentException($"The card takes at most {c_MostSuns} sun steps");

        m_Gpu = p_Gpu;
        m_Triangles = new GpuScene(p_Gpu, p_Scene);
        m_Materials = p_Gpu.Upload<CardMaterial>(p_Scene.Materials.Select(p_Material =>
            new CardMaterial(p_Material.Albedo, p_Material.OpenShare, p_Material.IsDoubleSided ? 1 : 0, p_Material.CastsShadow ? 1 : 0)).ToArray());
        m_Lamps = p_Gpu.Upload<Lamp>(CollectionsMarshal.AsSpan(p_Scene.Lamps));
        m_Suns = p_Gpu.Upload<Vector3>(p_SunDirections);
        m_SkyDirections = p_Gpu.Upload<Vector3>(ProbeParts.SkyDirections);
        m_Paths = p_Gpu.LoadShader("paths.spv");
        m_Collect = p_Gpu.LoadShader("collect.spv");
        m_Met = p_Gpu.LoadShader("met.spv");
        m_Data = new Data
        {
            Tree = m_Triangles.Tree,
            Vertices = m_Triangles.Vertices.Address,
            Indices = m_Triangles.Indices.Address,
            TriangleMaterials = m_Triangles.TriangleMaterials.Address,
            Materials = m_Materials.Address,
            Lamps = m_Lamps.Address,
            Suns = m_Suns.Address,
            SkyDirections = m_SkyDirections.Address,
            SurfaceOffset = LightPath.SurfaceOffset,
            LampThreshold = LightPath.LampThreshold,
            LampCount = p_Scene.Lamps.Count,
            SunCount = p_SunDirections.Length,
            Bounces = p_Settings.Bounces,
        };
        SetRays(p_Settings.Rays);
    }

    /// <summary>For the next bake.</summary>
    [MemberNotNull(nameof(m_Numbers), nameof(m_Parts))]
    public void SetRays(int p_Rays)
    {
        m_Data.Rays = p_Rays;
        m_Numbers = new float[Math.Max(1, c_PathsPerBatch / p_Rays) * ProbeParts.CountNumbers(m_Data.SunCount)];
        m_Parts = ProbeParts.Split(m_Numbers, m_Data.SunCount);
    }

    public void SetLamps(Lamp[] p_Lamps)
    {
        m_Gpu.Destroy(m_Lamps);
        m_Lamps = m_Gpu.Upload<Lamp>(p_Lamps);
        m_Data.Lamps = m_Lamps.Address;
        m_Data.LampCount = p_Lamps.Length;
    }

    /// <summary>Hides these placements and shows all others.</summary>
    public void SetHidden(IReadOnlySet<int> p_Hidden)
    {
        m_Triangles.SetHidden(p_Hidden);
        m_Data.Tree = m_Triangles.Tree;
    }

    public float[] Trace(Vector3[] p_Rays)
    {
        var s_Hits = new float[p_Rays.Length / 2 * 8];
        var s_RayBuffer = m_Gpu.Upload<Vector3>(p_Rays);
        var s_HitBuffer = m_Gpu.CreateBuffer((ulong)s_Hits.Length * sizeof(float));
        var s_DataBuffer = m_Gpu.Upload<Data>([m_Data with { Points = s_RayBuffer.Address, Results = s_HitBuffer.Address }]);
        var s_Shader = m_Gpu.LoadShader("trace.spv");

        m_Gpu.Run(s_Shader, s_DataBuffer, 0, p_Rays.Length / 2);
        m_Gpu.Download<float>(s_HitBuffer, s_Hits);

        m_Gpu.Destroy(s_RayBuffer);
        m_Gpu.Destroy(s_HitBuffer);
        m_Gpu.Destroy(s_DataBuffer);
        m_Gpu.Destroy(s_Shader);
        return s_Hits;
    }

    public IEnumerable<IReadOnlyList<ProbeParts>> Bake(Vector3[] p_Points, bool p_AreSurfaces) => Bake(p_Points, p_AreSurfaces, null);

    /// <summary>Bakes while the results are read, so that only one batch of them is in memory.</summary>
    /// <param name="p_Seeds">A number for each point. The same number gives the same paths.</param>
    public IEnumerable<IReadOnlyList<ProbeParts>> Bake(Vector3[] p_Points, bool p_AreSurfaces, int[]? p_Seeds)
    {
        var s_Count = p_AreSurfaces ? p_Points.Length / 2 : p_Points.Length;
        var s_BatchSize = Math.Min(s_Count, m_Parts.Length);

        // The sky that a point sees, then the bounced sky, the sun steps and the lamps
        var s_Runs = 1 + ProbeParts.SkyDirections.Length + m_Data.SunCount + 1;

        var s_PointBuffer = m_Gpu.Upload<Vector3>(p_Points);
        // collect.comp reads a turn for surfaces too, but it does not count
        var s_TurnBuffer = m_Gpu.Upload<Vector2>(p_AreSurfaces ? new Vector2[s_Count] : FindTurns(p_Seeds ?? [.. Enumerable.Range(0, s_Count)]));
        var s_PathBuffer = CreatePathBuffer(s_BatchSize);
        var s_ResultBuffer = m_Gpu.CreateBuffer((ulong)m_Numbers.Length * sizeof(float));
        var s_DataBuffer = m_Gpu.Upload<Data>([m_Data with
        {
            Points = s_PointBuffer.Address,
            Turns = s_TurnBuffer.Address,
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
                m_Gpu.Run(m_Collect, s_DataBuffer, s_Start, s_Probes * s_Runs);
                m_Gpu.Download<float>(s_ResultBuffer, m_Numbers.AsSpan(0, s_Probes * ProbeParts.CountNumbers(m_Data.SunCount)));
                yield return new ArraySegment<ProbeParts>(m_Parts, 0, s_Probes);
            }
        }
        finally
        {
            foreach (var s_Buffer in new[] { s_PointBuffer, s_TurnBuffer, s_PathBuffer, s_ResultBuffer, s_DataBuffer })
                m_Gpu.Destroy(s_Buffer);
        }
    }

    /// <summary>
    /// Follows the paths of a bake and finds which placements they meet, also hidden ones. The light of a point changes only if one
    /// of them goes or comes.
    /// </summary>
    /// <param name="p_Seeds">As for the bake.</param>
    /// <returns>In batches the number of each point and a bit for each placement. The next batch overwrites the bits.</returns>
    public IEnumerable<IEnumerable<(int Number, ArraySegment<uint> Met)>> FindPlacements(Vector3[] p_Points, int[] p_Seeds)
    {
        var s_Size = (m_Triangles.PlacementCount + 31) / 32;
        var s_BatchSize = Math.Min(p_Points.Length, m_Parts.Length);
        var s_Met = new uint[s_BatchSize * s_Size];
        var s_PointBuffer = m_Gpu.Upload<Vector3>(p_Points);
        var s_TurnBuffer = m_Gpu.Upload<Vector2>(FindTurns(p_Seeds));
        var s_PathBuffer = CreatePathBuffer(s_BatchSize);
        var s_MetBuffer = m_Gpu.CreateBuffer((ulong)s_Met.Length * sizeof(uint));
        var s_DataBuffer = m_Gpu.Upload<Data>([m_Data with
        {
            Points = s_PointBuffer.Address,
            Turns = s_TurnBuffer.Address,
            Paths = s_PathBuffer.Address,
            Scale = LightPath.Scale(false),
            Met = s_MetBuffer.Address,
            MetSize = s_Size,
        }]);

        try
        {
            for (var s_First = 0; s_First < p_Points.Length; s_First += s_BatchSize)
            {
                var s_Count = Math.Min(s_BatchSize, p_Points.Length - s_First);
                m_Gpu.Clear(s_MetBuffer);
                m_Gpu.Run(m_Met, s_DataBuffer, s_First, s_Count * m_Data.Rays);
                m_Gpu.Download<uint>(s_MetBuffer, s_Met);
                yield return Enumerable.Range(0, s_Count).Select(i => (s_First + i, new ArraySegment<uint>(s_Met, i * s_Size, s_Size)));
            }
        }
        finally
        {
            foreach (var s_Buffer in new[] { s_PointBuffer, s_TurnBuffer, s_PathBuffer, s_MetBuffer, s_DataBuffer })
                m_Gpu.Destroy(s_Buffer);
        }
    }

    private GpuBuffer CreatePathBuffer(int p_Points) => m_Gpu.CreateBuffer((ulong)p_Points * (ulong)m_Data.Rays * (ulong)(m_Data.SunCount + 3) * sizeof(uint));

    private Vector2[] FindTurns(int[] p_Seeds)
    {
        var s_Known = m_Turns.Length;
        Array.Resize(ref m_Turns, Math.Max(s_Known, p_Seeds.DefaultIfEmpty(-1).Max() + 1));
        for (var i = s_Known; i < m_Turns.Length; ++i)
            m_Turns[i] = LightPath.Turn(new Random(i));

        return Array.ConvertAll(p_Seeds, i => m_Turns[i]);
    }

    public void Dispose()
    {
        m_Gpu.Destroy(m_Paths);
        m_Gpu.Destroy(m_Collect);
        m_Gpu.Destroy(m_Met);
        m_Triangles.Dispose();
        foreach (var s_Buffer in new[] { m_Materials, m_Lamps, m_Suns, m_SkyDirections })
            m_Gpu.Destroy(s_Buffer);
    }
}
