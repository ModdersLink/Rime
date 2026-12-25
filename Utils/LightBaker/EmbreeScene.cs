using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <param name="IsBackFace">If the ray meets a side that the game does not draw.</param>
public readonly record struct SurfaceHit(Vector3 Position, Vector3 Normal, int Material, float Distance, bool IsBackFace, int Placement);

/// <summary>The triangles of a <see cref="Scene"/> in Embree, with a tree for each mesh and one over the placements.</summary>
public sealed unsafe class EmbreeScene : IDisposable
{
    private readonly List<(Mesh Mesh, int FirstTriangle, Matrix4x4 Normals)> m_Placements = [];
    private readonly List<Material> m_Materials;
    private readonly nint m_Device;
    private readonly nint m_Scene;
    private int m_TriangleCount;

    // The query of this thread, for the filter that Embree calls
    [ThreadStatic] private static EmbreeScene? t_Scene;
    [ThreadStatic] private static uint? t_Ray;
    [ThreadStatic] private static Vector3 t_Direction;
    [ThreadStatic] private static bool t_IsToSun;

    public EmbreeScene(Scene p_Scene, int p_Threads)
    {
        m_Materials = p_Scene.Materials;

        try
        {
            m_Device = Embree.rtcNewDevice($"threads={p_Threads}");
        }
        catch (DllNotFoundException s_Exception) when (OperatingSystem.IsWindows())
        {
            throw new InvalidOperationException("embree4.dll did not load. It must be beside this program, and it needs the Microsoft Visual C++ Redistributable (x64).", s_Exception);
        }

        if (m_Device == 0)
            throw new InvalidOperationException($"Embree did not start: error {Embree.rtcGetDeviceError(0)}");

        m_Scene = Embree.rtcNewScene(m_Device);

        foreach (var s_Mesh in p_Scene.Meshes)
            AddMesh(s_Mesh);

        Embree.rtcCommitScene(m_Scene);

        var s_Error = Embree.rtcGetDeviceError(m_Device);
        if (s_Error != 0)
            throw new InvalidOperationException($"Embree error {s_Error}");
    }

    private void AddMesh(Mesh p_Mesh)
    {
        var s_Geometry = Embree.rtcNewGeometry(m_Device, Embree.GeometryTriangle);
        SetBuffer(s_Geometry, Embree.BufferVertex, Embree.FormatFloat3, p_Mesh.Vertices, p_Mesh.Vertices.Length);
        SetBuffer(s_Geometry, Embree.BufferIndex, Embree.FormatUint3, p_Mesh.Indices, p_Mesh.Materials.Length);
        Embree.rtcSetGeometryEnableFilterFunctionFromArguments(s_Geometry, p_Mesh.Materials.Distinct().Any(p_Material => !m_Materials[p_Material].IsPlain));
        Embree.rtcCommitGeometry(s_Geometry);

        var s_MeshScene = Embree.rtcNewScene(m_Device);
        Embree.rtcSetSceneFlags(s_MeshScene, Embree.SceneCompact);
        Embree.rtcAttachGeometry(s_MeshScene, s_Geometry);
        Embree.rtcReleaseGeometry(s_Geometry);
        Embree.rtcCommitScene(s_MeshScene);

        foreach (var s_Placement in p_Mesh.Placements)
        {
            var s_Instance = Embree.rtcNewGeometry(m_Device, Embree.GeometryInstance);
            Embree.rtcSetGeometryInstancedScene(s_Instance, s_MeshScene);
            Embree.rtcSetGeometryTransform(s_Instance, 0, Embree.FormatFloat4x4ColumnMajor, &s_Placement);
            Embree.rtcCommitGeometry(s_Instance);
            Embree.rtcAttachGeometry(m_Scene, s_Instance);
            Embree.rtcReleaseGeometry(s_Instance);

            Matrix4x4.Invert(s_Placement with { Translation = Vector3.Zero }, out var s_Inverse);
            m_Placements.Add((p_Mesh, m_TriangleCount, Matrix4x4.Transpose(s_Inverse)));
        }

        m_TriangleCount += p_Mesh.Materials.Length;
        // The placements keep it.
        Embree.rtcReleaseScene(s_MeshScene);
    }

    /// <summary>Embree reads the arrays of the mesh, see <see cref="Mesh"/>.</summary>
    private static void SetBuffer<T>(nint p_Geometry, int p_Type, int p_Format, T[] p_Data, int p_Count) where T : unmanaged =>
        Embree.rtcSetSharedGeometryBuffer(p_Geometry, p_Type, 0, p_Format, (void*)Marshal.UnsafeAddrOfPinnedArrayElement(p_Data, 0), 0, 12, (nuint)p_Count);

    /// <param name="p_Number">Random, chooses if the ray passes a cut-out surface. Without it, a ray passes what is more than half open.</param>
    public bool Trace(Vector3 p_Origin, Vector3 p_Direction, out SurfaceHit p_Hit, uint? p_Number = null) =>
        Follow(p_Origin, p_Direction, float.PositiveInfinity, false, p_Number, out p_Hit);

    /// <summary>
    /// If a ray ends behind a surface, as in a wall. Some doors are two sheets that show their backs to the outside,
    /// where the game draws the front of the farther one.
    /// </summary>
    public bool IsBehindSurface(SurfaceHit p_Hit, Vector3 p_Direction)
    {
        const float c_Gap = 0.02f;
        const float c_Step = 0.0005f;
        if (!p_Hit.IsBackFace)
            return false;

        var s_IsFront = Trace(p_Hit.Position + p_Direction * c_Step, p_Direction, out var s_Next) && !s_Next.IsBackFace;
        return !s_IsFront || s_Next.Distance * MathF.Abs(Vector3.Dot(s_Next.Normal, p_Direction)) > c_Gap;
    }

    public bool IsBlocked(Vector3 p_Origin, Vector3 p_Direction, float p_Distance, uint p_Number) =>
        Follow(p_Origin, p_Direction, p_Distance, false, p_Number, out _);

    /// <summary>If the sun of the game makes a shadow here. Its shadow map has only what looks to the sun.</summary>
    public bool IsInShadow(Vector3 p_Origin, Vector3 p_ToSun, uint p_Number) => Follow(p_Origin, p_ToSun, float.PositiveInfinity, true, p_Number, out _);

    public bool Follow(Vector3 p_Origin, Vector3 p_Direction, float p_Distance, bool p_IsToSun, uint? p_Number, out SurfaceHit p_Hit)
    {
        (t_Scene, t_Ray, t_Direction, t_IsToSun) = (this, p_Number, p_Direction, p_IsToSun);

        var s_Memory = stackalloc byte[sizeof(Embree.RayHit) + 16];
        var s_Ray = Prepare(s_Memory, p_Origin, p_Direction, p_Distance);
        var s_Context = new Embree.QueryContext { Instance = Embree.InvalidId, InstancePrimitive = Embree.InvalidId };
        var s_Arguments = new Embree.IntersectArguments
        {
            Flags = p_IsToSun ? Embree.IntersectArguments.InvokeFilterForAll : 0,
            Features = Embree.IntersectArguments.AllFeatures,
            Context = &s_Context,
            Filter = &Filter,
        };
        Embree.rtcIntersect1(m_Scene, s_Ray, &s_Arguments);

        if (s_Ray->Geometry == Embree.InvalidId)
        {
            p_Hit = default;
            return false;
        }

        var (s_Material, s_Normal) = Find(s_Ray->Instance, s_Ray->Triangle, s_Ray->Normal);
        var s_IsBack = Vector3.Dot(s_Normal, p_Direction) > 0.0f;
        p_Hit = new SurfaceHit(p_Origin + p_Direction * s_Ray->Far, s_IsBack ? -s_Normal : s_Normal,
            s_Material, s_Ray->Far, s_IsBack && !m_Materials[s_Material].IsDoubleSided, (int)s_Ray->Instance);
        return true;
    }

    /// <summary>Lets rays pass holes, and rays to the sun what is not in the shadow map.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void Filter(Embree.FilterArguments* p_Arguments)
    {
        var s_Scene = t_Scene!;
        var s_Hit = p_Arguments->Hit;
        var (s_Index, s_Normal) = s_Scene.Find(p_Arguments->Context->Instance, s_Hit->Triangle, s_Hit->Normal);
        var s_Material = s_Scene.m_Materials[s_Index];

        var s_IsNotDrawn = t_IsToSun && (!s_Material.CastsShadow || (!s_Material.IsDoubleSided && Vector3.Dot(s_Normal, t_Direction) <= 0.0f));
        var s_Number = t_Ray is { } s_Ray ? LightPath.HoleNumber(s_Ray, (uint)s_Scene.m_Placements[(int)p_Arguments->Context->Instance].FirstTriangle + s_Hit->Triangle, p_Arguments->Context->Instance) : 0.5f;
        if (s_IsNotDrawn || s_Material.OpenShare > s_Number)
            *p_Arguments->Valid = 0;
    }

    private (int Material, Vector3 Normal) Find(uint p_Placement, uint p_Triangle, Vector3 p_Normal)
    {
        var (s_Mesh, _, s_Normals) = m_Placements[(int)p_Placement];
        return (s_Mesh.Materials[p_Triangle], Vector3.Normalize(Vector3.TransformNormal(p_Normal, s_Normals)));
    }

    public void Dispose()
    {
        Embree.rtcReleaseScene(m_Scene);
        Embree.rtcReleaseDevice(m_Device);
    }

    private static Embree.RayHit* Prepare(byte* p_Memory, Vector3 p_Origin, Vector3 p_Direction, float p_Far)
    {
        var s_Ray = (Embree.RayHit*)(((nint)p_Memory + 15) & ~15);
        *s_Ray = new Embree.RayHit
        {
            Origin = p_Origin,
            Direction = p_Direction,
            Far = p_Far,
            Mask = uint.MaxValue,
            Geometry = Embree.InvalidId,
            Instance = Embree.InvalidId,
        };
        return s_Ray;
    }
}
