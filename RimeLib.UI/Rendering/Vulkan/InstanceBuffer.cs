using System;
using System.Numerics;
using System.Runtime.InteropServices;
using Silk.NET.Vulkan;
using Buffer = Silk.NET.Vulkan.Buffer;

namespace RimeLib.UI.Rendering.Vulkan;

/// <summary>
/// One drawn instance, laid out as mesh_instanced.vert reads it: the model matrix's rows, then
/// <see cref="Extra"/> (x: opacity).
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public readonly record struct InstanceData(Matrix4x4 Model, Vector4 Extra);

/// <summary>
/// A frame's per-instance data, in host-visible memory. Each frame image owns one and writes it while
/// recording, after waiting for the image's previous use, so no other frame can still be reading it.
/// It grows (doubling) as needed.
/// </summary>
public sealed unsafe class InstanceBuffer(VulkanContext p_Context)
{
    private DeviceMemory m_Memory;
    private void* m_Mapped;
    private int m_Capacity;

    public Buffer Buffer { get; private set; }

    public void Write(ReadOnlySpan<InstanceData> p_Instances)
    {
        if (p_Instances.Length > m_Capacity)
            Grow(System.Math.Max(p_Instances.Length, System.Math.Max(256, m_Capacity * 2)));

        if (p_Instances.Length > 0)
            p_Instances.CopyTo(new Span<InstanceData>(m_Mapped, m_Capacity));
    }

    private void Grow(int p_Capacity)
    {
        Destroy();

        var s_Api = p_Context.Api;
        var s_Size = (ulong)(p_Capacity * sizeof(InstanceData));
        var s_CreateInfo = new BufferCreateInfo
        {
            SType = StructureType.BufferCreateInfo,
            Size = s_Size,
            Usage = BufferUsageFlags.VertexBufferBit,
            SharingMode = SharingMode.Exclusive,
        };
        s_Api.CreateBuffer(p_Context.Device, in s_CreateInfo, null, out var s_Buffer).ThrowOnError();

        s_Api.GetBufferMemoryRequirements(p_Context.Device, s_Buffer, out var s_Requirements);
        var s_AllocateInfo = new MemoryAllocateInfo
        {
            SType = StructureType.MemoryAllocateInfo,
            AllocationSize = s_Requirements.Size,
            MemoryTypeIndex = p_Context.FindMemoryType(s_Requirements.MemoryTypeBits,
                MemoryPropertyFlags.HostVisibleBit | MemoryPropertyFlags.HostCoherentBit),
        };
        s_Api.AllocateMemory(p_Context.Device, in s_AllocateInfo, null, out var s_Memory).ThrowOnError();
        s_Api.BindBufferMemory(p_Context.Device, s_Buffer, s_Memory, 0).ThrowOnError();

        void* s_Mapped;
        s_Api.MapMemory(p_Context.Device, s_Memory, 0, s_Size, 0, &s_Mapped).ThrowOnError();

        Buffer = s_Buffer;
        m_Memory = s_Memory;
        m_Mapped = s_Mapped;
        m_Capacity = p_Capacity;
    }

    /// <summary>Frees the buffer; the frame that owns it must be finished.</summary>
    public void Destroy()
    {
        if (m_Capacity == 0)
            return;

        var s_Api = p_Context.Api;
        s_Api.UnmapMemory(p_Context.Device, m_Memory);
        s_Api.DestroyBuffer(p_Context.Device, Buffer, null);
        s_Api.FreeMemory(p_Context.Device, m_Memory, null);
        Buffer = default;
        m_Mapped = null;
        m_Capacity = 0;
    }
}
