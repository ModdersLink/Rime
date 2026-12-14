using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Platform;
using Avalonia.Rendering.Composition;
using Silk.NET.Core;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.EXT;
using Silk.NET.Vulkan.Extensions.KHR;

namespace RimeLib.UI.Rendering.Vulkan;

/// <summary>
/// How rendered images and their semaphores are handed to Avalonia's compositor.
/// </summary>
public enum ImageSharing
{
    /// <summary>Linux: opaque POSIX file descriptors.</summary>
    OpaqueFd,

    /// <summary>Windows: opaque NT handles.</summary>
    OpaqueNtHandle,

    /// <summary>macOS (MoltenVK): IOSurface images and a Metal shared event as a timeline semaphore.</summary>
    IOSurface,
}

/// <summary>
/// The Vulkan device every viewport renders with. It is created once, on the GPU Avalonia's
/// compositor uses, so images can be shared with it without copies (see Avalonia's GpuInterop sample).
/// </summary>
public sealed unsafe class VulkanContext
{
    private static VulkanContext? s_Shared;
    private static string? s_SharedError;

    private VulkanContext(Vk p_Api, Instance p_Instance, PhysicalDevice p_PhysicalDevice, Device p_Device,
        uint p_QueueFamilyIndex, ImageSharing p_Sharing, string p_DeviceName)
    {
        Api = p_Api;
        Instance = p_Instance;
        PhysicalDevice = p_PhysicalDevice;
        Device = p_Device;
        QueueFamilyIndex = p_QueueFamilyIndex;
        Sharing = p_Sharing;
        DeviceName = p_DeviceName;

        // CreateDevice enables these when the device has them.
        p_Api.GetPhysicalDeviceFeatures(p_PhysicalDevice, out var s_Features);
        SupportsBlockCompression = s_Features.TextureCompressionBC;
        SupportsAnisotropy = s_Features.SamplerAnisotropy;

        p_Api.GetDeviceQueue(p_Device, p_QueueFamilyIndex, 0, out var s_Queue);
        Queue = s_Queue;

        var s_PoolInfo = new CommandPoolCreateInfo
        {
            SType = StructureType.CommandPoolCreateInfo,
            Flags = CommandPoolCreateFlags.ResetCommandBufferBit,
            QueueFamilyIndex = p_QueueFamilyIndex,
        };
        p_Api.CreateCommandPool(p_Device, in s_PoolInfo, null, out var s_CommandPool).ThrowOnError();
        CommandPool = s_CommandPool;

        Passes = new ViewportPasses(this);
    }

    public Vk Api { get; }
    public Instance Instance { get; }
    public PhysicalDevice PhysicalDevice { get; }
    public Device Device { get; }
    public Queue Queue { get; }
    public uint QueueFamilyIndex { get; }
    public CommandPool CommandPool { get; }
    public ImageSharing Sharing { get; }
    public string DeviceName { get; }

    /// <summary>Textures can stay in BC1–BC7: the GPU samples them itself.</summary>
    public bool SupportsBlockCompression { get; }

    /// <summary>Samplers can filter anisotropically.</summary>
    public bool SupportsAnisotropy { get; }

    /// <summary>
    /// The colour format of shared images: the one the compositor imports on each platform.
    /// </summary>
    public Format ColorFormat => Sharing == ImageSharing.IOSurface ? Format.B8G8R8A8Unorm : Format.R8G8B8A8Unorm;

    public Format DepthFormat => Format.D32Sfloat;

    /// <summary>
    /// The render passes of a viewport frame, and what they share.
    /// </summary>
    public ViewportPasses Passes { get; }

    /// <summary>
    /// Returns the shared context, creating it on first use. Returns null with a reason when the
    /// compositor cannot import Vulkan images or no matching device exists.
    /// </summary>
    public static VulkanContext? GetShared(ICompositionGpuInterop p_Interop, out string? p_Error)
    {
        if (s_Shared is null && s_SharedError is null)
        {
            try
            {
                s_Shared = Create(p_Interop, out s_SharedError);
            }
            catch (Exception s_Exception)
            {
                s_SharedError = s_Exception.Message;
            }
        }

        p_Error = s_SharedError;
        return s_Shared;
    }

    public uint FindMemoryType(uint p_TypeBits, MemoryPropertyFlags p_Flags)
    {
        Api.GetPhysicalDeviceMemoryProperties(PhysicalDevice, out var s_Properties);
        for (var i = 0; i < s_Properties.MemoryTypeCount; i++)
        {
            if ((p_TypeBits & (1u << i)) != 0 && s_Properties.MemoryTypes[i].PropertyFlags.HasFlag(p_Flags))
                return (uint)i;
        }

        throw new InvalidOperationException($"No Vulkan memory type with {p_Flags}.");
    }

    private static VulkanContext? Create(ICompositionGpuInterop p_Interop, out string? p_Error)
    {
        var s_Sharing = OperatingSystem.IsWindows() ? ImageSharing.OpaqueNtHandle
            : OperatingSystem.IsMacOS() ? ImageSharing.IOSurface
            : ImageSharing.OpaqueFd;

        var (s_ImageHandle, s_SemaphoreHandle) = s_Sharing switch
        {
            ImageSharing.OpaqueNtHandle => (KnownPlatformGraphicsExternalImageHandleTypes.VulkanOpaqueNtHandle,
                KnownPlatformGraphicsExternalSemaphoreHandleTypes.VulkanOpaqueNtHandle),
            ImageSharing.IOSurface => (KnownPlatformGraphicsExternalImageHandleTypes.IOSurfaceRef,
                KnownPlatformGraphicsExternalSemaphoreHandleTypes.MetalSharedEvent),
            _ => (KnownPlatformGraphicsExternalImageHandleTypes.VulkanOpaquePosixFileDescriptor,
                KnownPlatformGraphicsExternalSemaphoreHandleTypes.VulkanOpaquePosixFileDescriptor),
        };

        if (!p_Interop.SupportedImageHandleTypes.Contains(s_ImageHandle) ||
            !p_Interop.SupportedSemaphoreTypes.Contains(s_SemaphoreHandle))
        {
            p_Error = $"The UI renderer cannot import {s_ImageHandle} images. Run with Avalonia's Vulkan renderer (see Program.cs).";
            return null;
        }

        var s_Api = Vk.GetApi();
        var s_Instance = CreateInstance(s_Api, s_Sharing);

        List<string> s_DeviceExtensions = s_Sharing switch
        {
            ImageSharing.OpaqueNtHandle => [KhrExternalMemoryWin32.ExtensionName, KhrExternalSemaphoreWin32.ExtensionName],
            ImageSharing.IOSurface => [ExtMetalObjects.ExtensionName],
            _ => [KhrExternalMemoryFd.ExtensionName, KhrExternalSemaphoreFd.ExtensionName],
        };

        uint s_Count = 0;
        s_Api.EnumeratePhysicalDevices(s_Instance, ref s_Count, null).ThrowOnError();
        var s_PhysicalDevices = new PhysicalDevice[s_Count];
        s_Api.EnumeratePhysicalDevices(s_Instance, ref s_Count, ref s_PhysicalDevices[0]).ThrowOnError();

        foreach (var s_PhysicalDevice in s_PhysicalDevices)
        {
            if (s_DeviceExtensions.Any(p_Name => !s_Api.IsDeviceExtensionPresent(s_PhysicalDevice, p_Name)))
                continue;

            if (!IsCompositorDevice(s_Api, s_PhysicalDevice, p_Interop, out var s_Name))
                continue;

            if (FindGraphicsQueueFamily(s_Api, s_PhysicalDevice) is not { } s_QueueFamily)
                continue;

            // MoltenVK is a "portability" implementation: its subset extension must be enabled when present.
            if (s_Api.IsDeviceExtensionPresent(s_PhysicalDevice, "VK_KHR_portability_subset"))
                s_DeviceExtensions.Add("VK_KHR_portability_subset");

            var s_Device = CreateDevice(s_Api, s_PhysicalDevice, s_QueueFamily, s_DeviceExtensions,
                p_TimelineSemaphores: s_Sharing == ImageSharing.IOSurface);

            p_Error = null;
            return new VulkanContext(s_Api, s_Instance, s_PhysicalDevice, s_Device, s_QueueFamily, s_Sharing, s_Name);
        }

        p_Error = "No Vulkan device matches the one the UI renderer uses.";
        return null;
    }

    private static Instance CreateInstance(Vk p_Api, ImageSharing p_Sharing)
    {
        var s_Extensions = new List<string>();
        var s_Layers = new List<string>();
        var s_Flags = InstanceCreateFlags.None;

        if (p_Sharing == ImageSharing.IOSurface)
        {
            s_Extensions.Add("VK_KHR_portability_enumeration");
            s_Flags |= InstanceCreateFlags.EnumeratePortabilityBitKhr;
        }

#if DEBUG
        // Validation messages go to stdout when the layer is installed (e.g. with the Vulkan SDK).
        if (IsLayerAvailable(p_Api, "VK_LAYER_KHRONOS_validation"))
            s_Layers.Add("VK_LAYER_KHRONOS_validation");
#endif

        var s_AppName = (byte*)SilkMarshal.StringToPtr("Rime");
        var s_ExtensionNames = (byte**)SilkMarshal.StringArrayToPtr(s_Extensions);
        var s_LayerNames = (byte**)SilkMarshal.StringArrayToPtr(s_Layers);
        try
        {
            var s_AppInfo = new ApplicationInfo
            {
                SType = StructureType.ApplicationInfo,
                PApplicationName = s_AppName,
                PEngineName = s_AppName,
                ApiVersion = Vk.Version12,
            };

            var s_CreateInfo = new InstanceCreateInfo
            {
                SType = StructureType.InstanceCreateInfo,
                PApplicationInfo = &s_AppInfo,
                Flags = s_Flags,
                EnabledExtensionCount = (uint)s_Extensions.Count,
                PpEnabledExtensionNames = s_ExtensionNames,
                EnabledLayerCount = (uint)s_Layers.Count,
                PpEnabledLayerNames = s_LayerNames,
            };

            p_Api.CreateInstance(in s_CreateInfo, null, out var s_Instance).ThrowOnError();
            return s_Instance;
        }
        finally
        {
            SilkMarshal.Free((nint)s_AppName);
            SilkMarshal.Free((nint)s_ExtensionNames);
            SilkMarshal.Free((nint)s_LayerNames);
        }
    }

    /// <summary>
    /// Whether this is the GPU the compositor runs on, matched by LUID (Windows) or UUID.
    /// </summary>
    private static bool IsCompositorDevice(Vk p_Api, PhysicalDevice p_PhysicalDevice, ICompositionGpuInterop p_Interop,
        out string p_Name)
    {
        var s_Ids = new PhysicalDeviceIDProperties { SType = StructureType.PhysicalDeviceIDProperties };
        var s_Properties = new PhysicalDeviceProperties2
        {
            SType = StructureType.PhysicalDeviceProperties2,
            PNext = &s_Ids,
        };
        p_Api.GetPhysicalDeviceProperties2(p_PhysicalDevice, &s_Properties);
        p_Name = SilkMarshal.PtrToString((nint)s_Properties.Properties.DeviceName) ?? "Unknown GPU";

        if (p_Interop.DeviceLuid is { } s_Luid && s_Ids.DeviceLuidvalid)
            return new ReadOnlySpan<byte>(s_Ids.DeviceLuid, 8).SequenceEqual(s_Luid);

        if (p_Interop.DeviceUuid is { } s_Uuid)
            return new ReadOnlySpan<byte>(s_Ids.DeviceUuid, 16).SequenceEqual(s_Uuid);

        return true;
    }

    private static uint? FindGraphicsQueueFamily(Vk p_Api, PhysicalDevice p_PhysicalDevice)
    {
        uint s_Count = 0;
        p_Api.GetPhysicalDeviceQueueFamilyProperties(p_PhysicalDevice, &s_Count, null);
        var s_Families = stackalloc QueueFamilyProperties[(int)s_Count];
        p_Api.GetPhysicalDeviceQueueFamilyProperties(p_PhysicalDevice, &s_Count, s_Families);

        for (uint i = 0; i < s_Count; i++)
        {
            if (s_Families[i].QueueFlags.HasFlag(QueueFlags.GraphicsBit))
                return i;
        }

        return null;
    }

    private static Device CreateDevice(Vk p_Api, PhysicalDevice p_PhysicalDevice, uint p_QueueFamily,
        List<string> p_Extensions, bool p_TimelineSemaphores)
    {
        var s_Priority = 1f;
        var s_QueueInfo = new DeviceQueueCreateInfo
        {
            SType = StructureType.DeviceQueueCreateInfo,
            QueueFamilyIndex = p_QueueFamily,
            QueueCount = 1,
            PQueuePriorities = &s_Priority,
        };

        var s_TimelineFeatures = new PhysicalDeviceTimelineSemaphoreFeatures
        {
            SType = StructureType.PhysicalDeviceTimelineSemaphoreFeatures,
            TimelineSemaphore = true,
        };

        // Block-compressed textures and anisotropic filtering, for the textured render modes, when available.
        p_Api.GetPhysicalDeviceFeatures(p_PhysicalDevice, out var s_Supported);
        var s_Features = new PhysicalDeviceFeatures
        {
            TextureCompressionBC = s_Supported.TextureCompressionBC,
            SamplerAnisotropy = s_Supported.SamplerAnisotropy,
        };

        var s_ExtensionNames = (byte**)SilkMarshal.StringArrayToPtr(p_Extensions);
        try
        {
            var s_CreateInfo = new DeviceCreateInfo
            {
                PEnabledFeatures = &s_Features,
                SType = StructureType.DeviceCreateInfo,
                PNext = p_TimelineSemaphores ? &s_TimelineFeatures : null,
                QueueCreateInfoCount = 1,
                PQueueCreateInfos = &s_QueueInfo,
                EnabledExtensionCount = (uint)p_Extensions.Count,
                PpEnabledExtensionNames = s_ExtensionNames,
            };

            p_Api.CreateDevice(p_PhysicalDevice, in s_CreateInfo, null, out var s_Device).ThrowOnError();
            return s_Device;
        }
        finally
        {
            SilkMarshal.Free((nint)s_ExtensionNames);
        }
    }

    #region Helpers

    public Image CreateImage(Format p_Format, ImageUsageFlags p_Usage, PixelSize p_Size, void* p_Next = null,
        ImageCreateFlags p_Flags = ImageCreateFlags.None)
    {
        var s_CreateInfo = new ImageCreateInfo
        {
            SType = StructureType.ImageCreateInfo,
            PNext = p_Next,
            Flags = p_Flags,
            ImageType = ImageType.Type2D,
            Format = p_Format,
            Extent = new Extent3D((uint)p_Size.Width, (uint)p_Size.Height, 1),
            MipLevels = 1,
            ArrayLayers = 1,
            Samples = SampleCountFlags.Count1Bit,
            Tiling = ImageTiling.Optimal,
            Usage = p_Usage,
            SharingMode = SharingMode.Exclusive,
            InitialLayout = ImageLayout.Undefined,
        };
        Api.CreateImage(Device, in s_CreateInfo, null, out var s_Image).ThrowOnError();
        return s_Image;
    }

    /// <summary>
    /// Allocates device-local memory for an image and binds it. Exported memory
    /// (<paramref name="p_Export"/>) is a dedicated allocation, as Avalonia's compositor imports it.
    /// </summary>
    public DeviceMemory AllocateImageMemory(Image p_Image, out ulong p_Size, ExportMemoryAllocateInfo* p_Export = null)
    {
        Api.GetImageMemoryRequirements(Device, p_Image, out var s_Requirements);

        var s_DedicatedInfo = new MemoryDedicatedAllocateInfo
        {
            SType = StructureType.MemoryDedicatedAllocateInfo,
            Image = p_Image,
        };
        if (p_Export is not null)
            p_Export->PNext = &s_DedicatedInfo;

        var s_AllocateInfo = new MemoryAllocateInfo
        {
            SType = StructureType.MemoryAllocateInfo,
            PNext = p_Export,
            AllocationSize = s_Requirements.Size,
            MemoryTypeIndex = FindMemoryType(s_Requirements.MemoryTypeBits, MemoryPropertyFlags.DeviceLocalBit),
        };
        Api.AllocateMemory(Device, in s_AllocateInfo, null, out var s_Memory).ThrowOnError();
        Api.BindImageMemory(Device, p_Image, s_Memory, 0).ThrowOnError();

        p_Size = s_Requirements.Size;
        return s_Memory;
    }

    public ImageView CreateImageView(Image p_Image, Format p_Format, ImageAspectFlags p_Aspect)
    {
        var s_CreateInfo = new ImageViewCreateInfo
        {
            SType = StructureType.ImageViewCreateInfo,
            Image = p_Image,
            ViewType = ImageViewType.Type2D,
            Format = p_Format,
            SubresourceRange = new ImageSubresourceRange(p_Aspect, 0, 1, 0, 1),
        };
        Api.CreateImageView(Device, in s_CreateInfo, null, out var s_View).ThrowOnError();
        return s_View;
    }

    public Framebuffer CreateFramebuffer(RenderPass p_RenderPass, PixelSize p_Size, params ReadOnlySpan<ImageView> p_Attachments)
    {
        fixed (ImageView* s_Attachments = p_Attachments)
        {
            var s_CreateInfo = new FramebufferCreateInfo
            {
                SType = StructureType.FramebufferCreateInfo,
                RenderPass = p_RenderPass,
                AttachmentCount = (uint)p_Attachments.Length,
                PAttachments = s_Attachments,
                Width = (uint)p_Size.Width,
                Height = (uint)p_Size.Height,
                Layers = 1,
            };
            Api.CreateFramebuffer(Device, in s_CreateInfo, null, out var s_Framebuffer).ThrowOnError();
            return s_Framebuffer;
        }
    }

    #endregion

#if DEBUG
    private static bool IsLayerAvailable(Vk p_Api, string p_Name)
    {
        uint s_Count = 0;
        p_Api.EnumerateInstanceLayerProperties(ref s_Count, null).ThrowOnError();
        var s_Layers = stackalloc LayerProperties[(int)s_Count];
        p_Api.EnumerateInstanceLayerProperties(ref s_Count, s_Layers).ThrowOnError();

        for (var i = 0; i < s_Count; i++)
        {
            if (SilkMarshal.PtrToString((nint)s_Layers[i].LayerName) == p_Name)
                return true;
        }

        return false;
    }
#endif
}

internal static class VulkanResultExtensions
{
    public static void ThrowOnError(this Result p_Result)
    {
        if (p_Result != Result.Success)
            throw new InvalidOperationException($"Vulkan call failed: {p_Result}");
    }
}
