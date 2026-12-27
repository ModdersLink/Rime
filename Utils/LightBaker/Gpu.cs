using System.Diagnostics;
using System.Runtime.InteropServices;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;
using Buffer = Silk.NET.Vulkan.Buffer;

namespace LightBaker;

/// <summary>Memory on the card. Shaders reach it by its address.</summary>
public readonly record struct GpuBuffer(Buffer Buffer, DeviceMemory Memory, ulong Size, ulong Address);

public sealed class GpuShader(Pipeline p_Pipeline, PipelineLayout p_Layout)
{
    public Pipeline Pipeline { get; } = p_Pipeline;
    public PipelineLayout Layout { get; } = p_Layout;
    /// <summary>For one submit. Follows the speed of the card, because Windows resets the driver when a submit takes 2 s.</summary>
    public int Items { get; set; } = Gpu.FewestItems;
}

/// <summary>A graphics card, for the compute shaders of this program.</summary>
public sealed unsafe class Gpu : IDisposable
{
    /// <summary>Constants of scene.glsl.</summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private readonly record struct Constants(ulong Data, int Start, int Count, int First);

    private const ulong c_TransferSize = 16 << 20;
    /// <summary>local_size_x of the shaders.</summary>
    private const int c_GroupSize = 64;
    internal const int FewestItems = 1 << 12;
    private const int c_MostItems = 1 << 18;

    private static readonly string[] s_Extensions = [KhrAccelerationStructure.ExtensionName, KhrDeferredHostOperations.ExtensionName, "VK_KHR_ray_query"];

    private readonly Instance m_Instance;
    private readonly PhysicalDevice m_PhysicalDevice;
    private readonly Queue m_Queue;
    private readonly CommandPool m_CommandPool;
    private readonly CommandBuffer m_Commands;
    private readonly Fence m_Fence;
    private readonly GpuBuffer m_Transfer;
    private readonly void* m_TransferMemory;
    private readonly HashSet<GpuBuffer> m_Buffers = [];
    private readonly HashSet<GpuShader> m_Shaders = [];
    private readonly HashSet<AccelerationStructureKHR> m_Trees = [];
    private ulong m_Allocated;

    public Vk Api { get; }
    public Device Device { get; }
    public bool HasRayTracing { get; }
    /// <summary>Only with ray tracing.</summary>
    public KhrAccelerationStructure Acceleration { get; } = null!;
    public string Name { get; }
    public uint ScratchAlignment { get; }
    public ulong MostAllocated { get; private set; }
    /// <summary>The longest time that the card was busy with one step. Windows resets the driver after 2 s.</summary>
    public TimeSpan LongestSubmit { get; private set; }

    private Gpu(Vk p_Api, Instance p_Instance, PhysicalDevice p_PhysicalDevice, uint p_QueueFamily, bool p_HasRayTracing)
    {
        HasRayTracing = p_HasRayTracing;
        Api = p_Api;
        m_Instance = p_Instance;
        m_PhysicalDevice = p_PhysicalDevice;

        var s_Acceleration = new PhysicalDeviceAccelerationStructurePropertiesKHR { SType = StructureType.PhysicalDeviceAccelerationStructurePropertiesKhr };
        var s_Properties = new PhysicalDeviceProperties2 { SType = StructureType.PhysicalDeviceProperties2, PNext = &s_Acceleration };
        Api.GetPhysicalDeviceProperties2(p_PhysicalDevice, &s_Properties);
        Name = SilkMarshal.PtrToString((nint)s_Properties.Properties.DeviceName) ?? "";
        ScratchAlignment = s_Acceleration.MinAccelerationStructureScratchOffsetAlignment;

        Device = CreateDevice(p_QueueFamily);
        Api.GetDeviceQueue(Device, p_QueueFamily, 0, out m_Queue);
        if (HasRayTracing && Api.TryGetDeviceExtension(m_Instance, Device, out KhrAccelerationStructure s_AccelerationApi))
            Acceleration = s_AccelerationApi;

        var s_PoolInfo = new CommandPoolCreateInfo
        {
            SType = StructureType.CommandPoolCreateInfo,
            Flags = CommandPoolCreateFlags.ResetCommandBufferBit,
            QueueFamilyIndex = p_QueueFamily,
        };
        Api.CreateCommandPool(Device, in s_PoolInfo, null, out m_CommandPool).ThrowOnError();

        var s_CommandsInfo = new CommandBufferAllocateInfo
        {
            SType = StructureType.CommandBufferAllocateInfo,
            CommandPool = m_CommandPool,
            Level = CommandBufferLevel.Primary,
            CommandBufferCount = 1,
        };
        Api.AllocateCommandBuffers(Device, in s_CommandsInfo, out m_Commands).ThrowOnError();

        var s_FenceInfo = new FenceCreateInfo { SType = StructureType.FenceCreateInfo };
        Api.CreateFence(Device, in s_FenceInfo, null, out m_Fence).ThrowOnError();

        // The processor reads memory without a cache very slowly
        const MemoryPropertyFlags c_Host = MemoryPropertyFlags.HostVisibleBit | MemoryPropertyFlags.HostCoherentBit;
        m_Transfer = CreateBuffer(c_TransferSize, 0, HasMemoryType(c_Host | MemoryPropertyFlags.HostCachedBit) ? c_Host | MemoryPropertyFlags.HostCachedBit : c_Host);
        void* s_Memory;
        Api.MapMemory(Device, m_Transfer.Memory, 0, c_TransferSize, 0, &s_Memory).ThrowOnError();
        m_TransferMemory = s_Memory;
    }

    /// <summary>
    /// The first card with ray tracing or with own memory. Others are only taken by their name, because the processor beside them can be faster.
    /// Null if there is none.
    /// </summary>
    /// <param name="p_Name">A part of the wanted card's name.</param>
    /// <param name="p_UseRayTracing">False to use no card's ray tracing.</param>
    /// <param name="p_Reason">Why there is none.</param>
    public static Gpu? Find(string p_Name, bool p_UseRayTracing, out string p_Reason)
    {
        Vk s_Api;
        Instance s_Instance;
        p_Reason = "There is no driver with Vulkan 1.2. It comes with the driver of the graphics card.";

        var s_AppInfo = new ApplicationInfo { SType = StructureType.ApplicationInfo, ApiVersion = Vk.Version12 };
        var s_InstanceInfo = new InstanceCreateInfo { SType = StructureType.InstanceCreateInfo, PApplicationInfo = &s_AppInfo };

        try
        {
            s_Api = Vk.GetApi();
            if (s_Api.CreateInstance(in s_InstanceInfo, null, out s_Instance) != Result.Success)
                return null;
        }
        catch (FileNotFoundException)
        {
            return null;
        }

        bool HasRayTracing(PhysicalDevice p_Device) => p_UseRayTracing && s_Extensions.All(p_Extension => s_Api.IsDeviceExtensionPresent(p_Device, p_Extension));

        var s_Unusable = new List<string>();
        foreach (var s_Device in s_Api.GetPhysicalDevices(s_Instance).OrderByDescending(HasRayTracing).ThenBy(p_Device => s_Api.GetPhysicalDeviceProperties(p_Device).DeviceType != PhysicalDeviceType.DiscreteGpu))
        {
            var s_Properties = s_Api.GetPhysicalDeviceProperties(s_Device);
            var s_DeviceName = SilkMarshal.PtrToString((nint)s_Properties.DeviceName) ?? "";
            var s_HasRayTracing = HasRayTracing(s_Device);

            if (s_DeviceName.Contains(p_Name, StringComparison.OrdinalIgnoreCase)
                && (p_Name.Length > 0 || s_Properties.DeviceType == PhysicalDeviceType.DiscreteGpu || (s_HasRayTracing && s_Properties.DeviceType != PhysicalDeviceType.Cpu))
                && HasFeatures(s_Api, s_Device)
                && FindComputeQueue(s_Api, s_Device) is { } s_QueueFamily)
                return new Gpu(s_Api, s_Instance, s_Device, s_QueueFamily, s_HasRayTracing);

            s_Unusable.Add(s_DeviceName);
        }

        s_Api.DestroyInstance(s_Instance, null);
        p_Reason = $"No graphics card {(p_Name.Length > 0 ? $"with \"{p_Name}\" in its name " : "")}can do the work by Vulkan 1.2. Found: {string.Join(", ", s_Unusable.Distinct().DefaultIfEmpty("none"))}.";
        return null;
    }

    private static bool HasFeatures(Vk p_Api, PhysicalDevice p_Device)
    {
        if (p_Api.GetPhysicalDeviceProperties(p_Device).ApiVersion < Vk.Version12)
            return false;

        var s_Vulkan12 = new PhysicalDeviceVulkan12Features { SType = StructureType.PhysicalDeviceVulkan12Features };
        var s_Features = new PhysicalDeviceFeatures2 { SType = StructureType.PhysicalDeviceFeatures2, PNext = &s_Vulkan12 };
        p_Api.GetPhysicalDeviceFeatures2(p_Device, &s_Features);
        return s_Vulkan12.BufferDeviceAddress && s_Vulkan12.ScalarBlockLayout;
    }

    private static uint? FindComputeQueue(Vk p_Api, PhysicalDevice p_Device)
    {
        uint s_Count = 0;
        p_Api.GetPhysicalDeviceQueueFamilyProperties(p_Device, &s_Count, null);
        var s_Families = stackalloc QueueFamilyProperties[(int)s_Count];
        p_Api.GetPhysicalDeviceQueueFamilyProperties(p_Device, &s_Count, s_Families);

        for (uint i = 0; i < s_Count; ++i)
        {
            if (s_Families[i].QueueFlags.HasFlag(QueueFlags.ComputeBit))
                return i;
        }

        return null;
    }

    private Device CreateDevice(uint p_QueueFamily)
    {
        var s_RayQuery = new PhysicalDeviceRayQueryFeaturesKHR { SType = StructureType.PhysicalDeviceRayQueryFeaturesKhr, RayQuery = true };
        var s_Acceleration = new PhysicalDeviceAccelerationStructureFeaturesKHR
        {
            SType = StructureType.PhysicalDeviceAccelerationStructureFeaturesKhr,
            PNext = &s_RayQuery,
            AccelerationStructure = true,
        };
        var s_Features = new PhysicalDeviceVulkan12Features
        {
            SType = StructureType.PhysicalDeviceVulkan12Features,
            PNext = HasRayTracing ? &s_Acceleration : null,
            BufferDeviceAddress = true,
            ScalarBlockLayout = true,
        };

        var s_Priority = 1.0f;
        var s_QueueInfo = new DeviceQueueCreateInfo
        {
            SType = StructureType.DeviceQueueCreateInfo,
            QueueFamilyIndex = p_QueueFamily,
            QueueCount = 1,
            PQueuePriorities = &s_Priority,
        };

        var s_ExtensionNames = (byte**)SilkMarshal.StringArrayToPtr(s_Extensions);
        var s_CreateInfo = new DeviceCreateInfo
        {
            SType = StructureType.DeviceCreateInfo,
            PNext = &s_Features,
            QueueCreateInfoCount = 1,
            PQueueCreateInfos = &s_QueueInfo,
            EnabledExtensionCount = HasRayTracing ? (uint)s_Extensions.Length : 0,
            PpEnabledExtensionNames = s_ExtensionNames,
        };

        var s_Result = Api.CreateDevice(m_PhysicalDevice, in s_CreateInfo, null, out var s_Device);
        SilkMarshal.Free((nint)s_ExtensionNames);
        s_Result.ThrowOnError();
        return s_Device;
    }

    public GpuBuffer CreateBuffer(ulong p_Size, BufferUsageFlags p_Usage = 0, MemoryPropertyFlags p_Memory = MemoryPropertyFlags.DeviceLocalBit)
    {
        var s_BufferInfo = new BufferCreateInfo
        {
            SType = StructureType.BufferCreateInfo,
            Size = Math.Max(p_Size, 16),
            Usage = p_Usage | BufferUsageFlags.StorageBufferBit | BufferUsageFlags.ShaderDeviceAddressBit
                    | BufferUsageFlags.TransferSrcBit | BufferUsageFlags.TransferDstBit,
        };
        Api.CreateBuffer(Device, in s_BufferInfo, null, out var s_Buffer).ThrowOnError();
        Api.GetBufferMemoryRequirements(Device, s_Buffer, out var s_Requirements);

        var s_Flags = new MemoryAllocateFlagsInfo { SType = StructureType.MemoryAllocateFlagsInfo, Flags = MemoryAllocateFlags.DeviceAddressBit };
        var s_MemoryInfo = new MemoryAllocateInfo
        {
            SType = StructureType.MemoryAllocateInfo,
            PNext = &s_Flags,
            AllocationSize = s_Requirements.Size,
            MemoryTypeIndex = FindMemoryType(s_Requirements.MemoryTypeBits, p_Memory),
        };
        Api.AllocateMemory(Device, in s_MemoryInfo, null, out var s_Memory).ThrowOnError();
        Api.BindBufferMemory(Device, s_Buffer, s_Memory, 0).ThrowOnError();
        m_Allocated += s_Requirements.Size;
        MostAllocated = Math.Max(MostAllocated, m_Allocated);

        var s_AddressInfo = new BufferDeviceAddressInfo { SType = StructureType.BufferDeviceAddressInfo, Buffer = s_Buffer };
        var s_Result = new GpuBuffer(s_Buffer, s_Memory, s_Requirements.Size, Api.GetBufferDeviceAddress(Device, in s_AddressInfo));
        m_Buffers.Add(s_Result);
        return s_Result;
    }

    /// <summary>Makes a tree in a part of a buffer. It must still be built.</summary>
    public AccelerationStructureKHR CreateTree(AccelerationStructureTypeKHR p_Type, GpuBuffer p_Buffer, ulong p_Offset, ulong p_Size)
    {
        var s_CreateInfo = new AccelerationStructureCreateInfoKHR
        {
            SType = StructureType.AccelerationStructureCreateInfoKhr,
            Buffer = p_Buffer.Buffer,
            Offset = p_Offset,
            Size = p_Size,
            Type = p_Type,
        };
        Acceleration.CreateAccelerationStructure(Device, in s_CreateInfo, null, out var s_Tree).ThrowOnError();
        m_Trees.Add(s_Tree);
        return s_Tree;
    }

    private bool HasMemoryType(MemoryPropertyFlags p_Flags)
    {
        Api.GetPhysicalDeviceMemoryProperties(m_PhysicalDevice, out var s_Properties);
        return Enumerable.Range(0, (int)s_Properties.MemoryTypeCount).Any(i => s_Properties.MemoryTypes[i].PropertyFlags.HasFlag(p_Flags));
    }

    private uint FindMemoryType(uint p_TypeBits, MemoryPropertyFlags p_Flags)
    {
        Api.GetPhysicalDeviceMemoryProperties(m_PhysicalDevice, out var s_Properties);

        for (var i = 0; i < s_Properties.MemoryTypeCount; ++i)
        {
            if ((p_TypeBits & (1u << i)) != 0 && s_Properties.MemoryTypes[i].PropertyFlags.HasFlag(p_Flags))
                return (uint)i;
        }

        throw new InvalidOperationException($"No Vulkan memory type with {p_Flags}");
    }

    public void Destroy(GpuBuffer p_Buffer)
    {
        Api.DestroyBuffer(Device, p_Buffer.Buffer, null);
        Api.FreeMemory(Device, p_Buffer.Memory, null);
        m_Allocated -= p_Buffer.Size;
        m_Buffers.Remove(p_Buffer);
    }

    public void Destroy(AccelerationStructureKHR p_Tree)
    {
        Acceleration.DestroyAccelerationStructure(Device, p_Tree, null);
        m_Trees.Remove(p_Tree);
    }

    public void Destroy(GpuShader p_Shader)
    {
        Api.DestroyPipeline(Device, p_Shader.Pipeline, null);
        Api.DestroyPipelineLayout(Device, p_Shader.Layout, null);
        m_Shaders.Remove(p_Shader);
    }

    public GpuBuffer Upload<T>(ReadOnlySpan<T> p_Data, BufferUsageFlags p_Usage = 0) where T : unmanaged
    {
        var s_Buffer = CreateBuffer((ulong)p_Data.Length * (ulong)sizeof(T), p_Usage);
        Write(s_Buffer, 0, p_Data);
        return s_Buffer;
    }

    /// <param name="p_First">Where the data start in the buffer, in elements.</param>
    public void Write<T>(GpuBuffer p_Buffer, int p_First, ReadOnlySpan<T> p_Data) where T : unmanaged
    {
        var s_PerCopy = (int)(c_TransferSize / (ulong)sizeof(T));

        for (var s_From = 0; s_From < p_Data.Length; s_From += s_PerCopy)
        {
            var s_Part = p_Data.Slice(s_From, Math.Min(s_PerCopy, p_Data.Length - s_From));
            s_Part.CopyTo(new Span<T>(m_TransferMemory, s_Part.Length));
            Copy(m_Transfer, 0, p_Buffer, (ulong)(p_First + s_From) * (ulong)sizeof(T), (ulong)s_Part.Length * (ulong)sizeof(T));
        }
    }

    /// <summary>Fills a buffer with zeros.</summary>
    public void Clear(GpuBuffer p_Buffer) => Submit(p_Commands => Api.CmdFillBuffer(p_Commands, p_Buffer.Buffer, 0, Vk.WholeSize, 0));

    public void Download<T>(GpuBuffer p_Buffer, Span<T> p_Data) where T : unmanaged
    {
        var s_PerCopy = (int)(c_TransferSize / (ulong)sizeof(T));

        for (var s_From = 0; s_From < p_Data.Length; s_From += s_PerCopy)
        {
            var s_Part = p_Data.Slice(s_From, Math.Min(s_PerCopy, p_Data.Length - s_From));
            Copy(p_Buffer, (ulong)s_From * (ulong)sizeof(T), m_Transfer, 0, (ulong)s_Part.Length * (ulong)sizeof(T));
            new Span<T>(m_TransferMemory, s_Part.Length).CopyTo(s_Part);
        }
    }

    private void Copy(GpuBuffer p_From, ulong p_FromOffset, GpuBuffer p_To, ulong p_ToOffset, ulong p_Size) => Submit(p_Commands =>
    {
        var s_Region = new BufferCopy(p_FromOffset, p_ToOffset, p_Size);
        Api.CmdCopyBuffer(p_Commands, p_From.Buffer, p_To.Buffer, 1, in s_Region);
    });

    /// <summary>Records commands, runs them and waits for their end.</summary>
    /// <returns>The time that the card took.</returns>
    public TimeSpan Submit(Action<CommandBuffer> p_Record)
    {
        var s_BeginInfo = new CommandBufferBeginInfo { SType = StructureType.CommandBufferBeginInfo, Flags = CommandBufferUsageFlags.OneTimeSubmitBit };
        Api.BeginCommandBuffer(m_Commands, in s_BeginInfo).ThrowOnError();
        p_Record(m_Commands);

        // Everything written so far must be visible to all that follows.
        var s_Barrier = new MemoryBarrier
        {
            SType = StructureType.MemoryBarrier,
            SrcAccessMask = AccessFlags.MemoryWriteBit,
            DstAccessMask = AccessFlags.MemoryReadBit | AccessFlags.MemoryWriteBit | AccessFlags.HostReadBit,
        };
        Api.CmdPipelineBarrier(m_Commands, PipelineStageFlags.AllCommandsBit, PipelineStageFlags.AllCommandsBit | PipelineStageFlags.HostBit,
            0, 1, in s_Barrier, 0, null, 0, null);
        Api.EndCommandBuffer(m_Commands).ThrowOnError();

        var s_Commands = m_Commands;
        var s_SubmitInfo = new SubmitInfo { SType = StructureType.SubmitInfo, CommandBufferCount = 1, PCommandBuffers = &s_Commands };
        Api.QueueSubmit(m_Queue, 1, in s_SubmitInfo, m_Fence).ThrowOnError();
        var s_Clock = Stopwatch.StartNew();
        Api.WaitForFences(Device, 1, in m_Fence, true, ulong.MaxValue).ThrowOnError();

        var s_Time = s_Clock.Elapsed;
        if (s_Time > LongestSubmit)
            LongestSubmit = s_Time;

        Api.ResetFences(Device, 1, in m_Fence).ThrowOnError();
        return s_Time;
    }

    /// <summary>A compute shader from the SPIR-V files in this program.</summary>
    /// <param name="p_Mode">c_Mode of scene.glsl.</param>
    /// <param name="p_StackSize">c_StackSize of walk.glsl.</param>
    public GpuShader LoadShader(string p_Name, uint p_Mode = 0, uint p_StackSize = 1)
    {
        using var s_Stream = typeof(Gpu).Assembly.GetManifestResourceStream(p_Name) ?? throw new FileNotFoundException(p_Name);
        var s_Code = new byte[s_Stream.Length];
        s_Stream.ReadExactly(s_Code);

        ShaderModule s_Module;
        fixed (byte* s_CodeStart = s_Code)
        {
            var s_ModuleInfo = new ShaderModuleCreateInfo
            {
                SType = StructureType.ShaderModuleCreateInfo,
                CodeSize = (nuint)s_Code.Length,
                PCode = (uint*)s_CodeStart,
            };
            Api.CreateShaderModule(Device, in s_ModuleInfo, null, out s_Module).ThrowOnError();
        }

        var s_Constants = new PushConstantRange(ShaderStageFlags.ComputeBit, 0, (uint)sizeof(Constants));
        var s_LayoutInfo = new PipelineLayoutCreateInfo
        {
            SType = StructureType.PipelineLayoutCreateInfo,
            PushConstantRangeCount = 1,
            PPushConstantRanges = &s_Constants,
        };
        Api.CreatePipelineLayout(Device, in s_LayoutInfo, null, out var s_Layout).ThrowOnError();

        var s_Values = stackalloc uint[] { p_Mode, p_StackSize };
        var s_Entries = stackalloc SpecializationMapEntry[] { new(0, 0, sizeof(uint)), new(1, sizeof(uint), sizeof(uint)) };
        var s_Specialization = new SpecializationInfo(2, s_Entries, 2 * sizeof(uint), s_Values);
        var s_EntryPoint = (byte*)SilkMarshal.StringToPtr("main");
        var s_PipelineInfo = new ComputePipelineCreateInfo
        {
            SType = StructureType.ComputePipelineCreateInfo,
            Layout = s_Layout,
            Stage = new PipelineShaderStageCreateInfo
            {
                SType = StructureType.PipelineShaderStageCreateInfo,
                Stage = ShaderStageFlags.ComputeBit,
                Module = s_Module,
                PName = s_EntryPoint,
                PSpecializationInfo = &s_Specialization,
            },
        };
        Api.CreateComputePipelines(Device, default, 1, in s_PipelineInfo, null, out var s_Pipeline).ThrowOnError();
        SilkMarshal.Free((nint)s_EntryPoint);
        Api.DestroyShaderModule(Device, s_Module, null);

        var s_Shader = new GpuShader(s_Pipeline, s_Layout);
        m_Shaders.Add(s_Shader);
        return s_Shader;
    }

    /// <summary>Runs a shader for a number of items, in more than one submit if there are many.</summary>
    /// <param name="p_Data">Data of scene.glsl.</param>
    /// <param name="p_Start">The first probe of the batch.</param>
    public void Run(GpuShader p_Shader, GpuBuffer p_Data, int p_Start, int p_Count)
    {
        for (var s_First = 0; s_First < p_Count;)
        {
            var s_Constants = new Constants(p_Data.Address, p_Start, p_Count, s_First);
            var s_Items = Math.Min(p_Shader.Items, p_Count - s_First);

            var s_Time = Submit(p_Commands =>
            {
                Api.CmdBindPipeline(p_Commands, PipelineBindPoint.Compute, p_Shader.Pipeline);
                Api.CmdPushConstants(p_Commands, p_Shader.Layout, ShaderStageFlags.ComputeBit, 0, (uint)sizeof(Constants), ref s_Constants);
                Api.CmdDispatch(p_Commands, (uint)((s_Items + c_GroupSize - 1) / c_GroupSize), 1, 1);
            });
            s_First += s_Items;

            if (s_Time.TotalMilliseconds > 200)
                p_Shader.Items = Math.Max(p_Shader.Items / 2, FewestItems);
            else if (s_Time.TotalMilliseconds < 50 && s_Items == p_Shader.Items)
                p_Shader.Items = Math.Min(p_Shader.Items * 2, c_MostItems);
        }
    }

    public void Dispose()
    {
        foreach (var s_Tree in m_Trees.ToArray())
            Destroy(s_Tree);

        foreach (var s_Buffer in m_Buffers.ToArray())
            Destroy(s_Buffer);

        foreach (var s_Shader in m_Shaders.ToArray())
            Destroy(s_Shader);

        Api.DestroyFence(Device, m_Fence, null);
        Api.DestroyCommandPool(Device, m_CommandPool, null);
        Api.DestroyDevice(Device, null);
        Api.DestroyInstance(m_Instance, null);
    }
}

internal static class VulkanResultExtensions
{
    public static void ThrowOnError(this Result p_Result)
    {
        if (p_Result != Result.Success)
        {
            throw new InvalidOperationException(p_Result switch
            {
                Result.ErrorOutOfDeviceMemory => "The graphics card has too little free memory. Close other programs that use it, or use device=cpu.",
                Result.ErrorDeviceLost => "The driver of the graphics card stopped the program. Try again, or use device=cpu.",
                _ => $"Vulkan call failed: {p_Result}",
            });
        }
    }
}
