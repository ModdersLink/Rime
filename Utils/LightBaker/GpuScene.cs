using System.Numerics;
using System.Runtime.InteropServices;
using Silk.NET.Vulkan;

namespace LightBaker;

/// <summary>What the shaders need of the triangles of a <see cref="Scene"/>.</summary>
public interface IGpuScene : IDisposable
{
    /// <summary>None without ray tracing, as the indices.</summary>
    GpuBuffer Vertices { get; }
    /// <summary>Three vertex numbers for each triangle of all meshes. A placement knows the number of its first triangle.</summary>
    GpuBuffer Indices { get; }
    GpuBuffer TriangleMaterials { get; }
    /// <summary>For each placement where its walls start in this buffer, see <see cref="PlacementWalls"/>.</summary>
    GpuBuffer Walls { get; }
    /// <summary>The address of the tree over the placements.</summary>
    ulong Tree { get; }

    /// <summary>Loads a shader that follows rays through this scene.</summary>
    GpuShader LoadShader(string p_Name, uint p_Mode = 0);
}

/// <summary>For cards with ray tracing: the triangles, with a tree for each mesh and one over the placements.</summary>
public sealed unsafe class GpuScene : IGpuScene
{
    private const ulong c_StructureAlignment = 256;

    private readonly Gpu m_Gpu;
    private readonly List<AccelerationStructureKHR> m_Trees = [];
    private readonly List<GpuBuffer> m_TreeBuffers = [];

    public GpuBuffer Vertices { get; }
    public GpuBuffer Indices { get; }
    public GpuBuffer TriangleMaterials { get; }
    public GpuBuffer Walls { get; }
    public ulong Tree { get; }

    public GpuScene(Gpu p_Gpu, Scene p_Scene)
    {
        m_Gpu = p_Gpu;

        const BufferUsageFlags c_Input = BufferUsageFlags.AccelerationStructureBuildInputReadOnlyBitKhr;
        var s_VertexCount = p_Scene.Meshes.Sum(p_Mesh => p_Mesh.Vertices.Length);
        var s_TriangleCount = p_Scene.Meshes.Sum(p_Mesh => p_Mesh.Materials.Length);
        Vertices = p_Gpu.CreateBuffer((ulong)s_VertexCount * 12, c_Input);
        Indices = p_Gpu.CreateBuffer((ulong)s_TriangleCount * 12, c_Input);
        TriangleMaterials = p_Gpu.CreateBuffer((ulong)s_TriangleCount * sizeof(int));

        var s_FirstTriangles = new List<int>();
        var s_FirstVertex = 0;
        var s_FirstTriangle = 0;

        foreach (var s_Mesh in p_Scene.Meshes)
        {
            p_Gpu.Write<Vector3>(Vertices, s_FirstVertex, s_Mesh.Vertices);
            p_Gpu.Write<int>(Indices, s_FirstTriangle * 3, Array.ConvertAll(s_Mesh.Indices, p_Index => p_Index + s_FirstVertex));
            p_Gpu.Write<int>(TriangleMaterials, s_FirstTriangle, s_Mesh.Materials);

            s_FirstTriangles.Add(s_FirstTriangle);
            s_FirstVertex += s_Mesh.Vertices.Length;
            s_FirstTriangle += s_Mesh.Materials.Length;
        }

        // The shaders look only at the triangles of the other meshes.
        var s_IsPlain = p_Scene.Meshes.Select(p_Mesh => p_Mesh.Materials.Distinct().All(p_Material => p_Scene.Materials[p_Material].IsPlain)).ToArray();

        var s_Geometries = new AccelerationStructureGeometryKHR[p_Scene.Meshes.Count];
        for (var i = 0; i < s_Geometries.Length; ++i)
        {
            s_Geometries[i] = new AccelerationStructureGeometryKHR
            {
                SType = StructureType.AccelerationStructureGeometryKhr,
                GeometryType = GeometryTypeKHR.TrianglesKhr,
                Flags = s_IsPlain[i] ? GeometryFlagsKHR.OpaqueBitKhr : GeometryFlagsKHR.NoDuplicateAnyHitInvocationBitKhr,
                Geometry = new AccelerationStructureGeometryDataKHR
                {
                    Triangles = new AccelerationStructureGeometryTrianglesDataKHR
                    {
                        SType = StructureType.AccelerationStructureGeometryTrianglesDataKhr,
                        VertexFormat = Format.R32G32B32Sfloat,
                        VertexData = new DeviceOrHostAddressConstKHR(Vertices.Address),
                        VertexStride = 12,
                        MaxVertex = (uint)s_VertexCount - 1,
                        IndexType = IndexType.Uint32,
                        IndexData = new DeviceOrHostAddressConstKHR(Indices.Address + (ulong)s_FirstTriangles[i] * 12),
                    },
                },
            };
        }

        var s_MeshTrees = Build(AccelerationStructureTypeKHR.BottomLevelKhr, s_Geometries, p_Scene.Meshes.Select(p_Mesh => p_Mesh.Materials.Length).ToArray());

        var s_Walls = new PlacementWalls(p_Scene);
        Walls = p_Gpu.Upload<int>(s_Walls.Numbers);
        var s_Instances = new List<AccelerationStructureInstanceKHR>();

        for (var i = 0; i < p_Scene.Meshes.Count; ++i)
        {
            foreach (var s_Placement in p_Scene.Meshes[i].Placements)
            {
                var s_CanChange = s_Walls.CanChange(s_Instances.Count);
                var s_Instance = new AccelerationStructureInstanceKHR
                {
                    InstanceCustomIndex = (uint)s_FirstTriangles[i],
                    Mask = s_CanChange || !p_Scene.Hidden.Contains(s_Instances.Count) ? 0xffu : 0u,
                    Flags = (s_IsPlain[i] ? 0 : GeometryInstanceFlagsKHR.TriangleFacingCullDisableBitKhr) | (s_CanChange ? GeometryInstanceFlagsKHR.ForceNoOpaqueBitKhr : 0),
                    AccelerationStructureReference = s_MeshTrees[i],
                };

                for (var s_Row = 0; s_Row < 3; ++s_Row)
                {
                    for (var s_Column = 0; s_Column < 4; ++s_Column)
                        s_Instance.Transform.Matrix[s_Row * 4 + s_Column] = s_Placement[s_Column, s_Row];
                }

                s_Instances.Add(s_Instance);
            }
        }

        var s_InstanceBuffer = p_Gpu.Upload<AccelerationStructureInstanceKHR>(CollectionsMarshal.AsSpan(s_Instances), BufferUsageFlags.AccelerationStructureBuildInputReadOnlyBitKhr);
        var s_InstanceGeometry = new AccelerationStructureGeometryKHR
        {
            SType = StructureType.AccelerationStructureGeometryKhr,
            GeometryType = GeometryTypeKHR.InstancesKhr,
            Geometry = new AccelerationStructureGeometryDataKHR
            {
                Instances = new AccelerationStructureGeometryInstancesDataKHR
                {
                    SType = StructureType.AccelerationStructureGeometryInstancesDataKhr,
                    Data = new DeviceOrHostAddressConstKHR(s_InstanceBuffer.Address),
                },
            },
        };
        Tree = Build(AccelerationStructureTypeKHR.TopLevelKhr, [s_InstanceGeometry], [s_Instances.Count])[0];
        p_Gpu.Destroy(s_InstanceBuffer);
    }

    public GpuShader LoadShader(string p_Name, uint p_Mode) => m_Gpu.LoadShader($"{p_Name}.spv", p_Mode);

    public void Dispose()
    {
        foreach (var s_Tree in m_Trees)
            m_Gpu.Destroy(s_Tree);

        foreach (var s_Buffer in m_TreeBuffers.Append(Vertices).Append(Indices).Append(TriangleMaterials).Append(Walls))
            m_Gpu.Destroy(s_Buffer);
    }

    /// <summary>Builds one tree for each geometry and returns their addresses.</summary>
    private ulong[] Build(AccelerationStructureTypeKHR p_Type, AccelerationStructureGeometryKHR[] p_Geometries, int[] p_Counts)
    {
        var s_Offsets = new ulong[p_Geometries.Length];
        var s_Sizes = new ulong[p_Geometries.Length];
        ulong s_Total = 0;
        ulong s_ScratchSize = 0;

        fixed (AccelerationStructureGeometryKHR* s_First = p_Geometries)
        {
            for (var i = 0; i < p_Geometries.Length; ++i)
            {
                var s_Info = BuildInfo(p_Type, s_First + i);
                var s_Count = (uint)p_Counts[i];
                var s_BuildSizes = new AccelerationStructureBuildSizesInfoKHR { SType = StructureType.AccelerationStructureBuildSizesInfoKhr };
                m_Gpu.Acceleration.GetAccelerationStructureBuildSizes(m_Gpu.Device, AccelerationStructureBuildTypeKHR.DeviceKhr, &s_Info, &s_Count, &s_BuildSizes);

                s_Offsets[i] = s_Total;
                s_Sizes[i] = s_BuildSizes.AccelerationStructureSize;
                s_Total += (s_Sizes[i] + c_StructureAlignment - 1) / c_StructureAlignment * c_StructureAlignment;
                s_ScratchSize = Math.Max(s_ScratchSize, s_BuildSizes.BuildScratchSize);
            }
        }

        var s_Storage = m_Gpu.CreateBuffer(s_Total, BufferUsageFlags.AccelerationStructureStorageBitKhr);
        m_TreeBuffers.Add(s_Storage);
        var s_Scratch = m_Gpu.CreateBuffer(s_ScratchSize + m_Gpu.ScratchAlignment);
        var s_ScratchAddress = (s_Scratch.Address + m_Gpu.ScratchAlignment - 1) / m_Gpu.ScratchAlignment * m_Gpu.ScratchAlignment;
        var s_Addresses = new ulong[p_Geometries.Length];

        for (var i = 0; i < p_Geometries.Length; ++i)
        {
            var s_Tree = m_Gpu.CreateTree(p_Type, s_Storage, s_Offsets[i], s_Sizes[i]);
            m_Trees.Add(s_Tree);
            var s_Geometry = p_Geometries[i];
            var s_Range = new AccelerationStructureBuildRangeInfoKHR { PrimitiveCount = (uint)p_Counts[i] };

            m_Gpu.Submit(p_Commands =>
            {
                var s_BuiltGeometry = s_Geometry;
                var s_BuiltRange = s_Range;
                var s_Ranges = &s_BuiltRange;
                var s_Info = BuildInfo(p_Type, &s_BuiltGeometry);
                s_Info.DstAccelerationStructure = s_Tree;
                s_Info.ScratchData = new DeviceOrHostAddressKHR(s_ScratchAddress);
                m_Gpu.Acceleration.CmdBuildAccelerationStructures(p_Commands, 1, &s_Info, &s_Ranges);
            });

            var s_AddressInfo = new AccelerationStructureDeviceAddressInfoKHR
            {
                SType = StructureType.AccelerationStructureDeviceAddressInfoKhr,
                AccelerationStructure = s_Tree,
            };
            s_Addresses[i] = m_Gpu.Acceleration.GetAccelerationStructureDeviceAddress(m_Gpu.Device, in s_AddressInfo);
        }

        m_Gpu.Destroy(s_Scratch);
        return s_Addresses;
    }

    private static AccelerationStructureBuildGeometryInfoKHR BuildInfo(AccelerationStructureTypeKHR p_Type, AccelerationStructureGeometryKHR* p_Geometry) => new()
    {
        SType = StructureType.AccelerationStructureBuildGeometryInfoKhr,
        Type = p_Type,
        Flags = BuildAccelerationStructureFlagsKHR.PreferFastTraceBitKhr,
        Mode = BuildAccelerationStructureModeKHR.BuildKhr,
        GeometryCount = 1,
        PGeometries = p_Geometry,
    };
}
