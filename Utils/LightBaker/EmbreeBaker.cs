using System.Numerics;

namespace LightBaker;

/// <summary>Follows the paths on the processor. paths.comp does the same on the graphics card: change both, then run mode=compare.</summary>
public sealed class EmbreeBaker(Scene p_Scene, Vector3[] p_SunDirections, BakeSettings p_Settings, int p_Threads) : ILightBaker
{
    private readonly EmbreeScene m_Triangles = new(p_Scene, p_Threads);
    private readonly ParallelOptions m_Parallel = new() { MaxDegreeOfParallelism = p_Threads };
    private LampCells m_Lamps = new(p_Scene.Lamps);

    public void SetLamps(Lamp[] p_Lamps) => m_Lamps = new LampCells(p_Lamps);

    public float[] Trace(Vector3[] p_Rays)
    {
        var s_Hits = new float[p_Rays.Length / 2 * 8];
        Parallel.For(0, p_Rays.Length / 2, m_Parallel, i =>
        {
            var s_Origin = p_Rays[i * 2];
            var s_Direction = p_Rays[i * 2 + 1];
            var s_Number = LightPath.Hash((uint)i);
            SurfaceHit s_Hit;
            bool s_Found;

            // The game does not draw the backs of surfaces.
            while ((s_Found = m_Triangles.Trace(s_Origin, s_Direction, out s_Hit, s_Number)) && s_Hit.IsBackFace)
                s_Origin = s_Hit.Position + s_Direction * 0.002f;

            if (!s_Found)
                s_Hit = new SurfaceHit(default, default, 0, -1.0f, false, -1);

            var (p, n) = (s_Hit.Position, s_Hit.Normal);
            float[] s_Values = [p.X, p.Y, p.Z, n.X, n.Y, n.Z, s_Hit.Placement, s_Hit.Distance];
            s_Values.CopyTo(s_Hits, i * 8);
        });
        return s_Hits;
    }

    public IEnumerable<IReadOnlyList<ProbeParts>> Bake(Vector3[] p_Points, bool p_AreSurfaces)
    {
        const int c_PointsPerBatch = 4096;
        var s_Count = p_AreSurfaces ? p_Points.Length / 2 : p_Points.Length;

        var s_Numbers = new float[Math.Min(s_Count, c_PointsPerBatch) * ProbeParts.CountNumbers(p_SunDirections.Length)];
        var s_Parts = ProbeParts.Split(s_Numbers, p_SunDirections.Length);

        for (var s_Start = 0; s_Start < s_Count; s_Start += c_PointsPerBatch)
        {
            var s_End = Math.Min(s_Start + c_PointsPerBatch, s_Count);
            Array.Clear(s_Numbers);
            Parallel.For(s_Start, s_End, m_Parallel, i =>
            {
                if (p_AreSurfaces)
                    Bake(s_Parts[i - s_Start], p_Points[i * 2], p_Points[i * 2 + 1]);
                else
                    Bake(s_Parts[i - s_Start], p_Points[i], null);
            });
            yield return new ArraySegment<ProbeParts>(s_Parts, 0, s_End - s_Start);
        }
    }

    public void Dispose() => m_Triangles.Dispose();

    /// <param name="p_Normal">Null for a probe.</param>
    private void Bake(ProbeParts p_Parts, Vector3 p_Position, Vector3? p_Normal)
    {
        var s_Origin = p_Position + (p_Normal ?? Vector3.Zero) * LightPath.SurfaceOffset;
        var s_Turn = p_Normal == null ? LightPath.Turn(p_Position) : default;
        var s_Scale = LightPath.Scale(p_Normal != null);

        for (var i = 0; i < p_Settings.Rays; ++i)
        {
            var s_Random = new PathRandom(p_Position, i);
            var s_Direction = p_Normal is { } s_Normal ? LightPath.CosineDirection(s_Normal, ref s_Random) : LightPath.ProbeDirection(s_Turn, i, p_Settings.Rays);
            var s_Basis = new Vector4(s_Direction, 1.0f) * s_Scale;

            if (!m_Triangles.Trace(s_Origin, s_Direction, out var s_Hit, s_Random.State))
            {
                p_Parts.SkyDirect[SkyIndex(s_Direction)] += s_Basis;
                continue;
            }

            if (s_Hit.IsBackFace)
                p_Parts.BackFaces += 1.0f;

            FollowPath(p_Parts, s_Basis, s_Hit, ref s_Random);
        }

        foreach (ref var s_Number in p_Parts.Numbers)
            s_Number /= p_Settings.Rays;
    }

    private void FollowPath(ProbeParts p_Parts, Vector4 p_Basis, SurfaceHit p_Hit, ref PathRandom p_Random)
    {
        var s_Weight = Vector3.One;
        var s_Suns = p_Parts.Sun;

        for (var s_Bounce = 0; s_Bounce < p_Settings.Bounces; ++s_Bounce)
        {
            var s_Origin = p_Hit.Position + p_Hit.Normal * LightPath.SurfaceOffset;
            s_Weight *= p_Scene.Materials[p_Hit.Material].Albedo;
            // All rays to the sun and the lamps take this number, so the path does not depend on how many there are
            p_Random.Next();

            for (var i = 0; i < p_SunDirections.Length; ++i)
            {
                var s_Cosine = Vector3.Dot(p_Hit.Normal, p_SunDirections[i]);
                if (s_Cosine > 0.0f && !m_Triangles.IsInShadow(s_Origin, p_SunDirections[i], p_Random.State))
                    s_Suns[i].Add(p_Basis, s_Weight * s_Cosine);
            }

            foreach (var s_Lamp in m_Lamps.FindNear(s_Origin))
                p_Parts.Lamps.Add(p_Basis, s_Weight * LampLight(s_Lamp, s_Origin, p_Hit.Normal, p_Random.State));

            var s_Direction = LightPath.CosineDirection(p_Hit.Normal, ref p_Random);
            if (!m_Triangles.Trace(s_Origin, s_Direction, out p_Hit, p_Random.State))
            {
                p_Parts.SkyBounced[SkyIndex(s_Direction)].Add(p_Basis, s_Weight);
                return;
            }
        }
    }

    /// <summary>The light of a lamp of the game. It falls with the square of the distance beyond 1 m and ends at the radius, and the angles of a cone go from side to side, in degrees.</summary>
    private Vector3 LampLight(Lamp p_Lamp, Vector3 p_Position, Vector3 p_Normal, uint p_Number)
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

        if (s_Strength <= 0.0f || m_Triangles.IsBlocked(p_Position, s_Direction, s_Distance - 0.1f, p_Number))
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
