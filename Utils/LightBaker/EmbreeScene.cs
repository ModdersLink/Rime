using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <param name="IsBackFace">If the ray meets a side that the game does not draw.</param>
public readonly record struct SurfaceHit(Vector3 Position, Vector3 Normal, int Material, float Distance, bool IsBackFace, int Placement);

/// <summary>Two walls that are gone for a ray, see <see cref="PlacementWalls"/>, and where it notes which walls it meets.</summary>
/// <param name="Met">Null, or the address of a number for wall 0. Each wall that the ray meets gets the number of the path.</param>
public readonly record struct RayWalls(int First, int Second, nint Met = 0, int Path = 0)
{
    public static readonly RayWalls Standing = new(PlacementWalls.None, PlacementWalls.None);
}

/// <summary>The triangles of a <see cref="Scene"/> in Embree, with a tree for each mesh and one over the placements.</summary>
public sealed unsafe class EmbreeScene : IDisposable
{
    /// <param name="Materials">The address of the material numbers of its triangles.</param>
    /// <param name="FirstTriangle">The number of its first triangle among those of all meshes.</param>
    /// <param name="Normals">Turns the normals of the mesh.</param>
    public readonly record struct Placement(nint Materials, uint FirstTriangle, Matrix4x4 Normals);

    /// <summary>What the filter needs of a <see cref="Material"/>.</summary>
    public readonly record struct FilterMaterial(float OpenShare, bool IsDoubleSided, bool CastsShadow);

    /// <summary>Embree reads the arrays of its meshes.</summary>
    private readonly Scene m_Level;
    private readonly nint m_Device;
    private readonly nint m_Scene;

    // In memory that does not move, for the filter
    private readonly Placement[] m_Placements;
    private readonly FilterMaterial[] m_Materials;
    private readonly int[] m_PlacementWalls;

    public EmbreeScene(Scene p_Scene, int p_Threads)
    {
        m_Level = p_Scene;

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

        var s_Walls = new PlacementWalls(p_Scene);
        var s_Placements = new List<Placement>();
        var s_FirstTriangle = 0u;
        foreach (var s_Mesh in p_Scene.Meshes)
            AddMesh(s_Mesh, s_Placements, s_Walls, ref s_FirstTriangle);

        m_Placements = Pin(s_Placements);
        m_PlacementWalls = Pin([.. s_Walls.Numbers]);
        m_Materials = Pin(p_Scene.Materials.ConvertAll(p_Material => new FilterMaterial(p_Material.OpenShare, p_Material.IsDoubleSided, p_Material.CastsShadow)));
        Embree.rtcCommitScene(m_Scene);

        var s_Error = Embree.rtcGetDeviceError(m_Device);
        if (s_Error != 0)
            throw new InvalidOperationException($"Embree error {s_Error}");
    }

    private static T[] Pin<T>(List<T> p_Values)
    {
        var s_Pinned = GC.AllocateUninitializedArray<T>(p_Values.Count, true);
        p_Values.CopyTo(s_Pinned);
        return s_Pinned;
    }

    private void AddMesh(Mesh p_Mesh, List<Placement> p_Placements, PlacementWalls p_Walls, ref uint p_FirstTriangle)
    {
        var s_Geometry = Embree.rtcNewGeometry(m_Device, Embree.GeometryTriangle);
        SetBuffer(s_Geometry, Embree.BufferVertex, Embree.FormatFloat3, p_Mesh.Vertices, p_Mesh.Vertices.Length);
        SetBuffer(s_Geometry, Embree.BufferIndex, Embree.FormatUint3, p_Mesh.Indices, p_Mesh.Materials.Length);
        var s_IsPlain = p_Mesh.Materials.Distinct().All(p_Material => m_Level.Materials[p_Material].IsPlain) &&
                        Enumerable.Range(p_Placements.Count, p_Mesh.Placements.Length).All(i => !m_Level.Hidden.Contains(i) && !p_Walls.CanChange(i));
        Embree.rtcSetGeometryEnableFilterFunctionFromArguments(s_Geometry, !s_IsPlain);
        Embree.rtcCommitGeometry(s_Geometry);

        var s_MeshScene = Embree.rtcNewScene(m_Device);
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
            p_Placements.Add(new Placement(Marshal.UnsafeAddrOfPinnedArrayElement(p_Mesh.Materials, 0), p_FirstTriangle, Matrix4x4.Transpose(s_Inverse)));
        }

        p_FirstTriangle += (uint)p_Mesh.Materials.Length;
        // The placements keep it.
        Embree.rtcReleaseScene(s_MeshScene);
    }

    private static void SetBuffer<T>(nint p_Geometry, int p_Type, int p_Format, T[] p_Data, int p_Count) where T : unmanaged =>
        Embree.rtcSetSharedGeometryBuffer(p_Geometry, p_Type, 0, p_Format, (void*)Marshal.UnsafeAddrOfPinnedArrayElement(p_Data, 0), 0, 12, (nuint)p_Count);

    /// <param name="p_Number">Random, chooses if the ray passes a cut-out surface. Without it, a ray passes what is more than half open.</param>
    public bool Trace(Vector3 p_Origin, Vector3 p_Direction, out SurfaceHit p_Hit, uint? p_Number = null) =>
        Follow(p_Origin, p_Direction, false, p_Number, RayWalls.Standing, out p_Hit);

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

    public bool IsBlocked(Vector3 p_Origin, Vector3 p_Direction, float p_Distance, uint p_Number, in RayWalls p_Walls) =>
        MeetsAny(p_Origin, p_Direction, p_Distance, false, p_Number, p_Walls);

    /// <summary>If the sun of the game makes a shadow here. Its shadow map has only what looks to the sun.</summary>
    public bool IsInShadow(Vector3 p_Origin, Vector3 p_ToSun, uint p_Number, in RayWalls p_Walls) =>
        MeetsAny(p_Origin, p_ToSun, float.PositiveInfinity, true, p_Number, p_Walls);

    private bool MeetsAny(Vector3 p_Origin, Vector3 p_Direction, float p_Distance, bool p_IsToSun, uint p_Number, in RayWalls p_Walls)
    {
        var s_Memory = stackalloc byte[sizeof(Embree.RayHit) + 16];
        var s_Ray = Prepare(s_Memory, p_Origin, p_Direction, p_Distance);
        var s_Context = CreateContext(p_IsToSun, p_Number, p_Walls);
        var s_Arguments = CreateArguments(&s_Context);
        Embree.rtcOccluded1(m_Scene, s_Ray, &s_Arguments);
        return float.IsNegativeInfinity(s_Ray->Far);
    }

    public bool Follow(Vector3 p_Origin, Vector3 p_Direction, bool p_IsToSun, uint? p_Number, in RayWalls p_Walls, out SurfaceHit p_Hit)
    {
        var s_Memory = stackalloc byte[sizeof(Embree.RayHit) + 16];
        var s_Ray = Prepare(s_Memory, p_Origin, p_Direction, float.PositiveInfinity);
        var s_Context = CreateContext(p_IsToSun, p_Number, p_Walls);
        var s_Arguments = CreateArguments(&s_Context);
        Embree.rtcIntersect1(m_Scene, s_Ray, &s_Arguments);

        if (s_Ray->Geometry == Embree.InvalidId)
        {
            p_Hit = default;
            return false;
        }

        ref var s_Placement = ref m_Placements[s_Ray->Instance];
        var s_Material = ((int*)s_Placement.Materials)[s_Ray->Triangle];
        var s_Normal = Vector3.Normalize(Vector3.TransformNormal(s_Ray->Normal, s_Placement.Normals));
        var s_IsBack = Vector3.Dot(s_Normal, p_Direction) > 0.0f;
        p_Hit = new SurfaceHit(p_Origin + p_Direction * s_Ray->Far, s_IsBack ? -s_Normal : s_Normal,
            s_Material, s_Ray->Far, s_IsBack && !m_Materials[s_Material].IsDoubleSided, (int)s_Ray->Instance);
        return true;
    }

    private Embree.QueryContext CreateContext(bool p_IsToSun, uint? p_Number, in RayWalls p_Walls) => new()
    {
        Instance = Embree.InvalidId,
        InstancePrimitive = Embree.InvalidId,
        Placements = (Placement*)Marshal.UnsafeAddrOfPinnedArrayElement(m_Placements, 0),
        Materials = (FilterMaterial*)Marshal.UnsafeAddrOfPinnedArrayElement(m_Materials, 0),
        Number = p_Number,
        IsToSun = p_IsToSun,
        PlacementWalls = (int*)Marshal.UnsafeAddrOfPinnedArrayElement(m_PlacementWalls, 0),
        Walls = p_Walls,
    };

    private static Embree.IntersectArguments CreateArguments(Embree.QueryContext* p_Context) => new()
    {
        Flags = p_Context->IsToSun ? Embree.IntersectArguments.InvokeFilterForAll : 0,
        Features = Embree.IntersectArguments.AllFeatures,
        Context = p_Context,
        Filter = &Filter,
    };

    /// <summary>Lets rays pass holes and what does not stand, and rays to the sun what is not in the shadow map.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void Filter(Embree.FilterArguments* p_Arguments)
    {
        var s_Context = p_Arguments->Context;
        var s_Hit = p_Arguments->Hit;
        var s_Placement = s_Context->Placements + s_Context->Instance;
        var s_Material = s_Context->Materials[((int*)s_Placement->Materials)[s_Hit->Triangle]];

        var s_IsNotDrawn = s_Context->IsToSun && (!s_Material.CastsShadow || (!s_Material.IsDoubleSided && Vector3.Dot(s_Hit->Normal, p_Arguments->Ray->Direction) <= 0.0f));
        if (s_IsNotDrawn || IsHidden(s_Context) || s_Material.OpenShare > GetHoleNumber(s_Context, s_Placement->FirstTriangle + s_Hit->Triangle))
            *p_Arguments->Valid = 0;
    }

    /// <summary>If the placement is not there with these walls gone. Notes the walls that change it.</summary>
    private static bool IsHidden(Embree.QueryContext* p_Context)
    {
        ref readonly var s_Walls = ref p_Context->Walls;
        var s_Start = p_Context->PlacementWalls[p_Context->Instance];
        var s_End = p_Context->PlacementWalls[p_Context->Instance + 1] >> 1;
        var s_IsChanged = false;

        for (var i = s_Start >> 1; i < s_End; ++i)
        {
            var s_Wall = p_Context->PlacementWalls[i];
            s_IsChanged |= s_Wall == s_Walls.First || s_Wall == s_Walls.Second;
            if (s_Walls.Met != 0)
                ((int*)s_Walls.Met)[s_Wall] = s_Walls.Path;
        }

        return (s_Start & 1) != 0 != s_IsChanged;
    }

    private static float GetHoleNumber(Embree.QueryContext* p_Context, uint p_Triangle) =>
        p_Context->Number is { } s_Number ? LightPath.HoleNumber(s_Number, p_Triangle, p_Context->Instance) : 0.5f;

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
