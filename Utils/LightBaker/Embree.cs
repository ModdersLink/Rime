using System.Numerics;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <summary>The part of Embree 4's C interface that the baker needs.</summary>
internal static unsafe partial class Embree
{
    public const int GeometryTriangle = 0;
    public const int GeometryInstance = 121;
    public const int BufferIndex = 0;
    public const int BufferVertex = 1;
    public const int FormatUint3 = 0x5003;
    public const int FormatFloat3 = 0x9003;
    /// <summary>The rows of a Matrix4x4 are the columns of an Embree matrix.</summary>
    public const int FormatFloat4x4ColumnMajor = 0x9244;
    public const uint InvalidId = uint.MaxValue;

    static Embree()
    {
        // Embree asks for libtbb.so.12, but the package has only libtbb.so. Once that is loaded, the system knows it by both names.
        if (OperatingSystem.IsLinux())
            NativeLibrary.TryLoad("tbb", typeof(Embree).Assembly, null, out _);
    }

    [LibraryImport("embree4", StringMarshalling = StringMarshalling.Utf8)]
    public static partial nint rtcNewDevice(string? p_Config);

    [LibraryImport("embree4")]
    public static partial void rtcReleaseDevice(nint p_Device);

    [LibraryImport("embree4")]
    public static partial int rtcGetDeviceError(nint p_Device);

    [LibraryImport("embree4")]
    public static partial nint rtcNewScene(nint p_Device);

    [LibraryImport("embree4")]
    public static partial void rtcReleaseScene(nint p_Scene);

    [LibraryImport("embree4")]
    public static partial void rtcCommitScene(nint p_Scene);

    [LibraryImport("embree4")]
    public static partial nint rtcNewGeometry(nint p_Device, int p_Type);

    [LibraryImport("embree4")]
    public static partial void rtcSetSharedGeometryBuffer(nint p_Geometry, int p_Type, uint p_Slot, int p_Format, void* p_Data, nuint p_Offset, nuint p_Stride, nuint p_Count);

    [LibraryImport("embree4")]
    public static partial void rtcSetGeometryInstancedScene(nint p_Geometry, nint p_Scene);

    [LibraryImport("embree4")]
    public static partial void rtcSetGeometryTransform(nint p_Geometry, uint p_TimeStep, int p_Format, void* p_Transform);

    [LibraryImport("embree4")]
    public static partial void rtcCommitGeometry(nint p_Geometry);

    [LibraryImport("embree4")]
    public static partial uint rtcAttachGeometry(nint p_Scene, nint p_Geometry);

    [LibraryImport("embree4")]
    public static partial void rtcReleaseGeometry(nint p_Geometry);

    [LibraryImport("embree4")]
    public static partial void rtcSetGeometryEnableFilterFunctionFromArguments(nint p_Geometry, [MarshalAs(UnmanagedType.U1)] bool p_Enable);

    [LibraryImport("embree4")]
    public static partial void rtcIntersect1(nint p_Scene, RayHit* p_Ray, IntersectArguments* p_Arguments);

    /// <summary>Looks for any hit. The far end of the ray is negative infinity if there is one.</summary>
    [LibraryImport("embree4")]
    public static partial void rtcOccluded1(nint p_Scene, RayHit* p_Ray, IntersectArguments* p_Arguments);

    public const int BuildQualityMedium = 1;

    [LibraryImport("embree4")]
    public static partial nint rtcNewBVH(nint p_Device);

    [LibraryImport("embree4")]
    public static partial void rtcReleaseBVH(nint p_Bvh);

    [LibraryImport("embree4")]
    public static partial nint rtcBuildBVH(BuildArguments* p_Arguments);

    /// <summary>For the callbacks of <see cref="BuildArguments"/>. The memory lives until the next build.</summary>
    [LibraryImport("embree4")]
    public static partial void* rtcThreadLocalAlloc(nint p_Allocator, nuint p_Size, nuint p_Alignment);

    /// <summary>RTCBuildPrimitive. Embree needs it at an address that is a multiple of 32.</summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct BuildPrimitive
    {
        public Vector3 Low;
        public uint Geometry;
        public Vector3 High;
        public uint Number;
    }

    /// <summary>RTCBuildArguments</summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct BuildArguments
    {
        public nuint Size;
        public int Quality;
        public int Flags;
        public uint MostChildren;
        public uint MostDepth;
        public uint BlockSize;
        public uint FewestInLeaf;
        public uint MostInLeaf;
        public float NodeCost;
        public float LeafCost;
        public nint Bvh;
        public BuildPrimitive* Primitives;
        public nuint Count;
        public nuint Capacity;
        public delegate* unmanaged[Cdecl]<nint, uint, nint, nint> CreateNode;
        public delegate* unmanaged[Cdecl]<nint, nint*, uint, nint, void> SetChildren;
        public delegate* unmanaged[Cdecl]<nint, Vector4**, uint, nint, void> SetBounds;
        public delegate* unmanaged[Cdecl]<nint, BuildPrimitive*, nuint, nint, nint> CreateLeaf;
        public nint SplitPrimitive;
        public nint Progress;
        public nint User;
    }

    /// <summary>RTCRayQueryContext, and behind it what the filter needs</summary>
    public struct QueryContext
    {
        public uint Instance;
        public uint InstancePrimitive;
        public EmbreeScene.FilterPlacement* Placements;
        public EmbreeScene.FilterMaterial* Materials;
        /// <summary>Random. Without it, a ray passes what is more than half open.</summary>
        public uint? Number;
        public bool IsToSun;
        /// <summary>Those of <see cref="ScenePlacements"/>.</summary>
        public int* PlacementWalls;
        public RayWalls Walls;
    }

    /// <summary>RTCIntersectArguments</summary>
    public struct IntersectArguments
    {
        public const int InvokeFilterForAll = 1 << 1;
        public const int AllFeatures = -1;

        public int Flags;
        public int Features;
        public QueryContext* Context;
        public delegate* unmanaged[Cdecl]<FilterArguments*, void> Filter;
        public nint Intersect;
    }

    /// <summary>RTCFilterFunctionNArguments, for one ray. The ray and the hit are in the space of the mesh.</summary>
    public struct FilterArguments
    {
        public int* Valid;
        public nint UserData;
        public QueryContext* Context;
        public RayHit* Ray;
        public Hit* Hit;
        public uint Count;
    }

    /// <summary>RTCHit</summary>
    public struct Hit
    {
        public Vector3 Normal;
        public float U;
        public float V;
        public uint Triangle;
    }

    /// <summary>RTCRayHit. Embree needs it at an address that is a multiple of 16.</summary>
    [StructLayout(LayoutKind.Sequential, Size = 96)]
    public struct RayHit
    {
        public Vector3 Origin;
        public float Near;
        public Vector3 Direction;
        public float Time;
        public float Far;
        public uint Mask;
        public uint Id;
        public uint Flags;
        public Vector3 Normal;
        public float U;
        public float V;
        public uint Triangle;
        public uint Geometry;
        public uint Instance;
    }
}
