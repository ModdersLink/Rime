using System.Collections.Concurrent;
using System.Numerics;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <summary>Follows the paths on the processor. paths.comp does the same on the graphics card: change both, then run mode=compare.</summary>
public sealed class EmbreeBaker(Scene p_Scene, Vector3[] p_SunDirections, BakeSettings p_Settings, int p_Threads) : ILightBaker
{
    private readonly EmbreeScene m_Triangles = new(p_Scene, p_Threads);
    private readonly ParallelOptions m_Parallel = new() { MaxDegreeOfParallelism = p_Threads };
    private LampCells m_Lamps = new(p_Scene.Lamps);

    public void SetLamps(Lamp[] p_Lamps) => m_Lamps = new LampCells(p_Lamps);

    public IEnumerable<IReadOnlyList<ProbeParts>> Bake(Vector3[] p_Points, bool p_AreSurfaces) =>
        (p_AreSurfaces ? Bake(p_Points.Length / 2, i => new PathStart(p_Points[i * 2], p_Points[i * 2 + 1], p_Settings.Rays), []) : BakeWalls(p_Points, [], p_Settings.Rays))
        .Select(p_Batch => p_Batch.Light);

    public IEnumerable<(IReadOnlyList<ProbeParts> Light, IEnumerable<(int[] States, IReadOnlyList<ProbeParts> Changes)> Changes)> BakeWalls(Vector3[] p_Points, WallState[] p_States, int p_Rays) =>
        Bake(p_Points.Length, i => new PathStart(p_Points[i], null, p_Rays), p_States);

    private IEnumerable<(IReadOnlyList<ProbeParts> Light, IEnumerable<(int[] States, IReadOnlyList<ProbeParts> Changes)> Changes)> Bake(int p_Count, Func<int, PathStart> p_GetStart, WallState[] p_States)
    {
        const int c_StatesPerBatch = 4096;
        const int c_PointsPerBatch = 1024;
        var s_NumberCount = ProbeParts.CountNumbers(p_SunDirections.Length);
        var s_StateParts = Array.Empty<ProbeParts>();
        var s_StateNumbers = Array.Empty<float>();
        var s_LightNumbers = new float[Math.Min(p_Count, c_PointsPerBatch) * s_NumberCount];
        var s_Light = ProbeParts.Split(s_LightNumbers, p_SunDirections.Length);
        var s_FirstStates = WallState.FindFirst(p_States, p_Count);
        // Of the threads, for the next batch
        var s_FreeWork = new ConcurrentBag<(PathLight Light, PathLight Changed, MetWalls Met)>();

        for (var (s_Start, s_End) = (0, 0); s_Start < p_Count; s_Start = s_End)
        {
            var s_FirstState = s_FirstStates[s_Start];
            do
                ++s_End;
            while (s_End < p_Count && s_End - s_Start < c_PointsPerBatch && s_FirstStates[s_End + 1] - s_FirstState <= c_StatesPerBatch);

            var s_StateCount = s_FirstStates[s_End] - s_FirstState;
            if (s_StateParts.Length < s_StateCount)
            {
                s_StateNumbers = new float[s_StateCount * s_NumberCount];
                s_StateParts = ProbeParts.Split(s_StateNumbers, p_SunDirections.Length);
            }

            Array.Clear(s_LightNumbers);
            Array.Clear(s_StateNumbers);
            var s_IsChanged = new bool[s_StateCount];
            Parallel.For(s_Start, s_End, m_Parallel, () => s_FreeWork.TryTake(out var s_Work) ? s_Work : (Light: new PathLight(p_SunDirections.Length), Changed: new PathLight(p_SunDirections.Length), Met: new MetWalls(p_Scene)), (i, _, p_Work) =>
            {
                var s_Path = p_GetStart(i);
                for (var s_Ray = 0; s_Ray < s_Path.Count; ++s_Ray)
                {
                    FollowPath(s_Path, s_Ray, p_Work.Met.StartPath(), p_Work.Light);
                    p_Work.Light.AddTo(s_Light[i - s_Start], 1.0f / s_Path.Count);

                    for (var s_State = s_FirstStates[i]; s_State < s_FirstStates[i + 1]; ++s_State)
                    {
                        var (_, s_First, s_Second) = p_States[s_State];
                        if (!p_Work.Met.Contains(s_First) && !p_Work.Met.Contains(s_Second))
                            continue;

                        FollowPath(s_Path, s_Ray, new RayWalls(s_First, s_Second), p_Work.Changed);
                        p_Work.Changed.AddTo(s_StateParts[s_State - s_FirstState], 1.0f / s_Path.Count);
                        p_Work.Light.AddTo(s_StateParts[s_State - s_FirstState], -1.0f / s_Path.Count);
                        s_IsChanged[s_State - s_FirstState] = true;
                    }
                }

                return p_Work;
            }, s_FreeWork.Add);

            var s_Changed = Enumerable.Range(0, s_StateCount).Where(i => s_IsChanged[i]).ToArray();
            yield return (new ArraySegment<ProbeParts>(s_Light, 0, s_End - s_Start), [(Array.ConvertAll(s_Changed, i => s_FirstState + i), Array.ConvertAll(s_Changed, i => s_StateParts[i]))]);
        }
    }

    public void Dispose() => m_Triangles.Dispose();

    /// <summary>Where the paths of a point start.</summary>
    /// <param name="Normal">Null for a probe.</param>
    private readonly record struct PathStart(Vector3 Position, Vector3? Normal, int Count)
    {
        private readonly Vector2 m_Turn = LightPath.Turn(Position);
        private readonly Vector4 m_Scale = LightPath.Scale(Normal != null);

        public Vector3 Origin { get; } = Position + (Normal ?? Vector3.Zero) * LightPath.SurfaceOffset;

        public Vector3 GetDirection(int p_Path, ref PathRandom p_Random) =>
            Normal is { } s_Normal ? LightPath.CosineDirection(s_Normal, ref p_Random) : LightPath.ProbeDirection(m_Turn, p_Path, Count);

        /// <summary>The factors of the light of a path in the light of the point.</summary>
        public Vector4 GetBasis(Vector3 p_Direction) => new Vector4(p_Direction, 1.0f) * m_Scale;
    }

    /// <summary>What a path found, as in the buffer of paths of the graphics card.</summary>
    private sealed class PathLight(int p_SunSteps)
    {
        public Vector4 Basis;
        /// <summary>The number of the sky direction in which it left, or -1.</summary>
        public int Sky;
        /// <summary>If it left without a bounce.</summary>
        public bool SeesSky;
        public bool IsBackFace;
        public Vector3 SkyLight;
        public Vector3 LampLight;
        public readonly Vector3[] SunLight = new Vector3[p_SunSteps];

        public void Start(Vector4 p_Basis)
        {
            (Basis, Sky, SeesSky, IsBackFace, SkyLight, LampLight) = (p_Basis, -1, false, false, Vector3.Zero, Vector3.Zero);
            Array.Clear(SunLight);
        }

        public void AddTo(ProbeParts p_Parts, float p_Factor)
        {
            var s_Basis = Basis * p_Factor;
            if (SeesSky)
            {
                p_Parts.SkyDirect[Sky] += s_Basis;
                return;
            }

            if (Sky >= 0)
                p_Parts.SkyBounced[Sky].Add(s_Basis, SkyLight);
            if (IsBackFace)
                p_Parts.BackFaces += p_Factor;

            var s_Suns = p_Parts.Sun;
            for (var i = 0; i < SunLight.Length; ++i)
                s_Suns[i].Add(s_Basis, SunLight[i]);
            p_Parts.Lamps.Add(s_Basis, LampLight);
        }
    }

    /// <summary>The walls that a path meets.</summary>
    private sealed class MetWalls(Scene p_Scene)
    {
        // The numbers in ScenePlacements start with those that are no walls
        private const int c_First = -ScenePlacements.All;

        /// <summary>For each wall the last path that met it.</summary>
        private readonly int[] m_Paths = GC.AllocateArray<int>(c_First + p_Scene.Walls.Length, true);
        private int m_Path;

        public RayWalls StartPath() => RayWalls.Standing with { Met = Marshal.UnsafeAddrOfPinnedArrayElement(m_Paths, c_First), Path = ++m_Path };

        public bool Contains(int p_Wall) => m_Paths[c_First + p_Wall] == m_Path;
    }

    private void FollowPath(in PathStart p_Start, int p_Path, in RayWalls p_Walls, PathLight p_Light)
    {
        var s_Random = new PathRandom(p_Start.Position, p_Path);
        var s_Direction = p_Start.GetDirection(p_Path, ref s_Random);
        p_Light.Start(p_Start.GetBasis(s_Direction));

        if (!m_Triangles.Follow(p_Start.Origin, s_Direction, false, s_Random.State, p_Walls, out var s_Hit))
        {
            (p_Light.Sky, p_Light.SeesSky) = (SkyIndex(s_Direction), true);
            return;
        }

        p_Light.IsBackFace = s_Hit.IsBackFace;
        var s_Weight = Vector3.One;

        for (var s_Bounce = 0; s_Bounce < p_Settings.Bounces; ++s_Bounce)
        {
            var s_Origin = s_Hit.Position + s_Hit.Normal * LightPath.SurfaceOffset;
            s_Weight *= p_Scene.Materials[s_Hit.Material].Albedo;
            // All rays to the sun and the lamps take this number, so the path does not depend on how many there are
            s_Random.Next();

            for (var i = 0; i < p_SunDirections.Length; ++i)
            {
                var s_Cosine = Vector3.Dot(s_Hit.Normal, p_SunDirections[i]);
                if (s_Cosine > 0.0f && !m_Triangles.IsInShadow(s_Origin, p_SunDirections[i], s_Random.State, p_Walls))
                    p_Light.SunLight[i] += s_Weight * s_Cosine;
            }

            foreach (var s_Lamp in m_Lamps.FindNear(s_Origin))
                p_Light.LampLight += s_Weight * LampLight(s_Lamp, s_Origin, s_Hit.Normal, s_Random.State, p_Walls);

            s_Direction = LightPath.CosineDirection(s_Hit.Normal, ref s_Random);
            if (!m_Triangles.Follow(s_Origin, s_Direction, false, s_Random.State, p_Walls, out s_Hit))
            {
                (p_Light.Sky, p_Light.SkyLight) = (SkyIndex(s_Direction), s_Weight);
                return;
            }
        }
    }

    /// <summary>The light of a lamp of the game. It falls with the square of the distance beyond 1 m and ends at the radius, and the angles of a cone go from side to side, in degrees.</summary>
    private Vector3 LampLight(Lamp p_Lamp, Vector3 p_Position, Vector3 p_Normal, uint p_Number, in RayWalls p_Walls)
    {
        var s_Offset = p_Lamp.Position - p_Position;
        var s_DistanceSquared = s_Offset.LengthSquared();
        if (s_DistanceSquared >= p_Lamp.Radius * p_Lamp.Radius)
            return Vector3.Zero;

        var s_Distance = MathF.Sqrt(s_DistanceSquared);
        var s_Direction = s_Offset / s_Distance;
        var s_Cosine = Vector3.Dot(p_Normal, s_Direction);
        if (s_Cosine <= 0.0f)
            return Vector3.Zero;

        var s_Beyond = MathF.Max(0.0f, s_Distance - 1.0f);
        var s_Share = s_Beyond / (p_Lamp.Radius - 1.0f);
        var s_Strength = (1.0f - s_Share * s_Share) / (s_Beyond * s_Beyond + 1.0f);

        if (p_Lamp.OuterAngle > 0.0f)
        {
            var s_Angle = MathF.Acos(Math.Clamp(Vector3.Dot(p_Lamp.Forward, s_Direction), -1.0f, 1.0f)) * 360.0f / MathF.PI;
            var s_Edge = MathF.Max(1.0f, p_Lamp.OuterAngle - p_Lamp.InnerAngle);
            s_Strength *= Math.Clamp((p_Lamp.OuterAngle - s_Angle) / s_Edge, 0.0f, 1.0f);
        }

        if (s_Strength <= 0.0f || m_Triangles.IsBlocked(p_Position, s_Direction, s_Distance - 0.1f, p_Number, p_Walls))
            return Vector3.Zero;

        return p_Lamp.Colour * (p_Lamp.Radius * p_Lamp.Radius * LightPath.LampThreshold * s_Strength * s_Cosine);
    }

    private static int SkyIndex(Vector3 p_Direction)
    {
        var s_Best = 0;
        var s_BestDot = float.MinValue;

        for (var i = 0; i < ProbeParts.SkyDirections.Length; ++i)
        {
            var s_Dot = Vector3.Dot(p_Direction, ProbeParts.SkyDirections[i]);
            if (s_Dot > s_BestDot)
                (s_Best, s_BestDot) = (i, s_Dot);
        }

        return s_Best;
    }
}
