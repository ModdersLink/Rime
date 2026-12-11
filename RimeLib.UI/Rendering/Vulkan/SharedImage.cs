using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Platform;
using Avalonia.Rendering.Composition;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.EXT;
using Silk.NET.Vulkan.Extensions.KHR;
using Semaphore = Silk.NET.Vulkan.Semaphore;

namespace RimeLib.UI.Rendering.Vulkan;

/// <summary>
/// What a frame renders into: a framebuffer (colour + depth) of a given size.
/// </summary>
public readonly record struct RenderTarget(Framebuffer Framebuffer, uint Width, uint Height);

/// <summary>
/// One image of a <see cref="VulkanSwapchain"/>: a colour image exported to Avalonia's compositor, its
/// depth buffer, and the semaphores that hand the image back and forth between the two GPU users.
/// Rendering waits until the compositor has finished reading the previous frame, and the compositor
/// waits until rendering has finished.
/// </summary>
internal sealed class SharedImage : IAsyncDisposable
{
    // The image must be created the same way on both sides, so these match Avalonia's GpuInterop sample.
    private const ImageUsageFlags c_ColorUsage = ImageUsageFlags.ColorAttachmentBit | ImageUsageFlags.TransferDstBit |
                                                 ImageUsageFlags.TransferSrcBit | ImageUsageFlags.SampledBit;

    private readonly VulkanContext m_Context;
    private readonly ICompositionGpuInterop m_Interop;
    private readonly CompositionDrawingSurface m_Surface;

    private readonly Image m_ColorImage;
    private readonly DeviceMemory m_ColorMemory;
    private readonly ImageView m_ColorView;
    private readonly ulong m_ColorMemorySize;

    private readonly Image m_DepthImage;
    private readonly DeviceMemory m_DepthMemory;
    private readonly ImageView m_DepthView;
    private readonly Framebuffer m_Framebuffer;

    private readonly CommandBuffer m_CommandBuffer;
    private readonly Fence m_Fence;

    // Binary semaphores (Windows, Linux), or one timeline semaphore (macOS).
    private readonly Semaphore m_ImageAvailable;
    private readonly Semaphore m_RenderFinished;
    private readonly Semaphore m_Timeline;
    private ulong m_TimelineValue;
    private bool m_IsFirstUse = true;

    private ICompositionImportedGpuImage? m_ImportedImage;
    private ICompositionImportedGpuSemaphore? m_ImportedAvailable;
    private ICompositionImportedGpuSemaphore? m_ImportedFinished;

    public unsafe SharedImage(VulkanContext p_Context, ICompositionGpuInterop p_Interop, CompositionDrawingSurface p_Surface,
        PixelSize p_Size)
    {
        m_Context = p_Context;
        m_Interop = p_Interop;
        m_Surface = p_Surface;
        Size = p_Size;

        (m_ColorImage, m_ColorMemory, m_ColorMemorySize) = CreateColorImage();
        m_ColorView = CreateView(m_ColorImage, p_Context.ColorFormat, ImageAspectFlags.ColorBit);

        m_DepthImage = CreateImage(p_Context.DepthFormat, ImageUsageFlags.DepthStencilAttachmentBit, null);
        m_DepthMemory = AllocateAndBind(m_DepthImage, null, out _);
        m_DepthView = CreateView(m_DepthImage, p_Context.DepthFormat, ImageAspectFlags.DepthBit);

        m_Framebuffer = CreateFramebuffer();
        m_CommandBuffer = AllocateCommandBuffer();
        m_Fence = CreateFence();

        if (p_Context.Sharing == ImageSharing.IOSurface)
        {
            m_Timeline = CreateTimelineSemaphore();
        }
        else
        {
            m_ImageAvailable = CreateExportableSemaphore();
            m_RenderFinished = CreateExportableSemaphore();
        }
    }

    public PixelSize Size { get; }

    /// <summary>
    /// The compositor's use of the last presented frame; complete once it no longer reads the image.
    /// </summary>
    public Task? LastPresent { get; private set; }

    public RenderTarget Target => new(m_Framebuffer, (uint)Size.Width, (uint)Size.Height);

    /// <summary>
    /// Starts recording a frame into this image.
    /// </summary>
    public CommandBuffer Begin()
    {
        var s_Api = m_Context.Api;
        s_Api.WaitForFences(m_Context.Device, 1, in m_Fence, true, ulong.MaxValue).ThrowOnError();
        s_Api.ResetFences(m_Context.Device, 1, in m_Fence).ThrowOnError();
        s_Api.ResetCommandBuffer(m_CommandBuffer, CommandBufferResetFlags.None).ThrowOnError();

        var s_BeginInfo = new CommandBufferBeginInfo
        {
            SType = StructureType.CommandBufferBeginInfo,
            Flags = CommandBufferUsageFlags.OneTimeSubmitBit,
        };
        s_Api.BeginCommandBuffer(m_CommandBuffer, in s_BeginInfo).ThrowOnError();
        return m_CommandBuffer;
    }

    /// <summary>
    /// Submits the recorded frame and hands the image to the compositor.
    /// </summary>
    public void Present()
    {
        m_Context.Api.EndCommandBuffer(m_CommandBuffer).ThrowOnError();

        if (m_Context.Sharing == ImageSharing.IOSurface)
            PresentWithTimeline();
        else
            PresentWithBinarySemaphores();

        m_IsFirstUse = false;
    }

    private unsafe void PresentWithBinarySemaphores()
    {
        var s_CommandBuffer = m_CommandBuffer;
        var s_Wait = m_ImageAvailable;
        var s_Signal = m_RenderFinished;
        var s_WaitStage = PipelineStageFlags.ColorAttachmentOutputBit | PipelineStageFlags.EarlyFragmentTestsBit;

        // The compositor signals "available" only after it has used the image, so the first frame must not wait.
        var s_SubmitInfo = new SubmitInfo
        {
            SType = StructureType.SubmitInfo,
            WaitSemaphoreCount = m_IsFirstUse ? 0u : 1u,
            PWaitSemaphores = &s_Wait,
            PWaitDstStageMask = &s_WaitStage,
            CommandBufferCount = 1,
            PCommandBuffers = &s_CommandBuffer,
            SignalSemaphoreCount = 1,
            PSignalSemaphores = &s_Signal,
        };
        m_Context.Api.QueueSubmit(m_Context.Queue, 1, in s_SubmitInfo, m_Fence).ThrowOnError();

        m_ImportedImage ??= m_Interop.ImportImage(ExportColorMemory(), GetImportProperties());
        m_ImportedAvailable ??= m_Interop.ImportSemaphore(ExportSemaphore(m_ImageAvailable));
        m_ImportedFinished ??= m_Interop.ImportSemaphore(ExportSemaphore(m_RenderFinished));

        LastPresent = m_Surface.UpdateWithSemaphoresAsync(m_ImportedImage, m_ImportedFinished, m_ImportedAvailable);
    }

    private unsafe void PresentWithTimeline()
    {
        // Wait for the compositor's last signal (0 is already reached), signal +1 for the compositor,
        // which in turn signals +2 once it is done with the image.
        var s_CommandBuffer = m_CommandBuffer;
        var s_Timeline = m_Timeline;
        var s_WaitValue = m_TimelineValue;
        var s_SignalValue = m_TimelineValue + 1;
        var s_WaitStage = PipelineStageFlags.ColorAttachmentOutputBit | PipelineStageFlags.EarlyFragmentTestsBit;

        var s_TimelineInfo = new TimelineSemaphoreSubmitInfo
        {
            SType = StructureType.TimelineSemaphoreSubmitInfo,
            WaitSemaphoreValueCount = 1,
            PWaitSemaphoreValues = &s_WaitValue,
            SignalSemaphoreValueCount = 1,
            PSignalSemaphoreValues = &s_SignalValue,
        };
        var s_SubmitInfo = new SubmitInfo
        {
            SType = StructureType.SubmitInfo,
            PNext = &s_TimelineInfo,
            WaitSemaphoreCount = 1,
            PWaitSemaphores = &s_Timeline,
            PWaitDstStageMask = &s_WaitStage,
            CommandBufferCount = 1,
            PCommandBuffers = &s_CommandBuffer,
            SignalSemaphoreCount = 1,
            PSignalSemaphores = &s_Timeline,
        };
        m_Context.Api.QueueSubmit(m_Context.Queue, 1, in s_SubmitInfo, m_Fence).ThrowOnError();

        m_ImportedImage ??= m_Interop.ImportImage(ExportColorMemory(), GetImportProperties());
        m_ImportedFinished ??= m_Interop.ImportSemaphore(ExportTimeline());

        LastPresent = m_Surface.UpdateWithTimelineSemaphoresAsync(m_ImportedImage,
            m_ImportedFinished, s_SignalValue, m_ImportedFinished, s_SignalValue + 1);
        m_TimelineValue += 2;
    }

    private PlatformGraphicsExternalImageProperties GetImportProperties() => new()
    {
        Format = m_Context.Sharing == ImageSharing.IOSurface
            ? PlatformGraphicsExternalImageFormat.B8G8R8A8UNorm
            : PlatformGraphicsExternalImageFormat.R8G8B8A8UNorm,
        Width = Size.Width,
        Height = Size.Height,
        MemorySize = m_ColorMemorySize,
        // Row 0 is the top, as Vulkan renders it (the compositor defaults to OpenGL's bottom-left origin).
        TopLeftOrigin = true,
        VulkanProperties = new PlatformGraphicsExternalImageVulkanProperties
        {
            Layout = (int)ImageLayout.TransferSrcOptimal,
        },
    };

    public async ValueTask DisposeAsync()
    {
        if (LastPresent is not null)
        {
            try
            {
                await LastPresent;
            }
            catch
            {
                // A failed present still releases the image; carry on freeing it.
            }
        }

        if (m_ImportedImage is not null)
            await m_ImportedImage.DisposeAsync();
        if (m_ImportedAvailable is not null)
            await m_ImportedAvailable.DisposeAsync();
        if (m_ImportedFinished is not null)
            await m_ImportedFinished.DisposeAsync();

        DestroyResources();
    }

    private unsafe void DestroyResources()
    {
        var s_Api = m_Context.Api;
        var s_Device = m_Context.Device;
        s_Api.WaitForFences(s_Device, 1, in m_Fence, true, ulong.MaxValue);

        s_Api.DestroyFence(s_Device, m_Fence, null);
        s_Api.FreeCommandBuffers(s_Device, m_Context.CommandPool, 1, in m_CommandBuffer);
        s_Api.DestroySemaphore(s_Device, m_ImageAvailable, null);
        s_Api.DestroySemaphore(s_Device, m_RenderFinished, null);
        s_Api.DestroySemaphore(s_Device, m_Timeline, null);
        s_Api.DestroyFramebuffer(s_Device, m_Framebuffer, null);
        s_Api.DestroyImageView(s_Device, m_DepthView, null);
        s_Api.DestroyImage(s_Device, m_DepthImage, null);
        s_Api.FreeMemory(s_Device, m_DepthMemory, null);
        s_Api.DestroyImageView(s_Device, m_ColorView, null);
        s_Api.DestroyImage(s_Device, m_ColorImage, null);
        s_Api.FreeMemory(s_Device, m_ColorMemory, null);
    }

    #region Creation

    private unsafe (Image Image, DeviceMemory Memory, ulong Size) CreateColorImage()
    {
        if (m_Context.Sharing == ImageSharing.IOSurface)
        {
            // MoltenVK backs the image with an IOSurface it creates itself; no memory is bound here.
            var s_MetalExport = new ExportMetalObjectCreateInfoEXT
            {
                SType = StructureType.ExportMetalObjectCreateInfoExt,
                ExportObjectType = ExportMetalObjectTypeFlagsEXT.IosurfaceBitExt,
            };
            return (CreateImage(m_Context.ColorFormat, c_ColorUsage, &s_MetalExport), default, 0);
        }

        var s_HandleType = GetMemoryHandleType();
        var s_ExternalInfo = new ExternalMemoryImageCreateInfo
        {
            SType = StructureType.ExternalMemoryImageCreateInfo,
            HandleTypes = s_HandleType,
        };
        var s_Image = CreateImage(m_Context.ColorFormat, c_ColorUsage, &s_ExternalInfo);

        var s_ExportInfo = new ExportMemoryAllocateInfo
        {
            SType = StructureType.ExportMemoryAllocateInfo,
            HandleTypes = s_HandleType,
        };
        var s_Memory = AllocateAndBind(s_Image, &s_ExportInfo, out var s_Size);
        return (s_Image, s_Memory, s_Size);
    }

    private ExternalMemoryHandleTypeFlags GetMemoryHandleType() => m_Context.Sharing == ImageSharing.OpaqueNtHandle
        ? ExternalMemoryHandleTypeFlags.OpaqueWin32Bit
        : ExternalMemoryHandleTypeFlags.OpaqueFDBit;

    private unsafe Image CreateImage(Format p_Format, ImageUsageFlags p_Usage, void* p_Next)
    {
        var s_CreateInfo = new ImageCreateInfo
        {
            SType = StructureType.ImageCreateInfo,
            PNext = p_Next,
            Flags = p_Usage == c_ColorUsage ? ImageCreateFlags.CreateMutableFormatBit : ImageCreateFlags.None,
            ImageType = ImageType.Type2D,
            Format = p_Format,
            Extent = new Extent3D((uint)Size.Width, (uint)Size.Height, 1),
            MipLevels = 1,
            ArrayLayers = 1,
            Samples = SampleCountFlags.Count1Bit,
            Tiling = ImageTiling.Optimal,
            Usage = p_Usage,
            SharingMode = SharingMode.Exclusive,
            InitialLayout = ImageLayout.Undefined,
        };
        m_Context.Api.CreateImage(m_Context.Device, in s_CreateInfo, null, out var s_Image).ThrowOnError();
        return s_Image;
    }

    /// <summary>
    /// Allocates device-local memory for an image. Shared memory is exported as a dedicated allocation,
    /// because that is how Avalonia's compositor imports it.
    /// </summary>
    private unsafe DeviceMemory AllocateAndBind(Image p_Image, ExportMemoryAllocateInfo* p_Export, out ulong p_Size)
    {
        var s_Api = m_Context.Api;
        s_Api.GetImageMemoryRequirements(m_Context.Device, p_Image, out var s_Requirements);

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
            MemoryTypeIndex = m_Context.FindMemoryType(s_Requirements.MemoryTypeBits, MemoryPropertyFlags.DeviceLocalBit),
        };
        s_Api.AllocateMemory(m_Context.Device, in s_AllocateInfo, null, out var s_Memory).ThrowOnError();
        s_Api.BindImageMemory(m_Context.Device, p_Image, s_Memory, 0).ThrowOnError();

        p_Size = s_Requirements.Size;
        return s_Memory;
    }

    private unsafe ImageView CreateView(Image p_Image, Format p_Format, ImageAspectFlags p_Aspect)
    {
        var s_CreateInfo = new ImageViewCreateInfo
        {
            SType = StructureType.ImageViewCreateInfo,
            Image = p_Image,
            ViewType = ImageViewType.Type2D,
            Format = p_Format,
            SubresourceRange = new ImageSubresourceRange(p_Aspect, 0, 1, 0, 1),
        };
        m_Context.Api.CreateImageView(m_Context.Device, in s_CreateInfo, null, out var s_View).ThrowOnError();
        return s_View;
    }

    private unsafe Framebuffer CreateFramebuffer()
    {
        var s_Attachments = stackalloc ImageView[] { m_ColorView, m_DepthView };
        var s_CreateInfo = new FramebufferCreateInfo
        {
            SType = StructureType.FramebufferCreateInfo,
            RenderPass = m_Context.RenderPass,
            AttachmentCount = 2,
            PAttachments = s_Attachments,
            Width = (uint)Size.Width,
            Height = (uint)Size.Height,
            Layers = 1,
        };
        m_Context.Api.CreateFramebuffer(m_Context.Device, in s_CreateInfo, null, out var s_Framebuffer).ThrowOnError();
        return s_Framebuffer;
    }

    private unsafe CommandBuffer AllocateCommandBuffer()
    {
        var s_AllocateInfo = new CommandBufferAllocateInfo
        {
            SType = StructureType.CommandBufferAllocateInfo,
            CommandPool = m_Context.CommandPool,
            Level = CommandBufferLevel.Primary,
            CommandBufferCount = 1,
        };
        m_Context.Api.AllocateCommandBuffers(m_Context.Device, in s_AllocateInfo, out var s_CommandBuffer).ThrowOnError();
        return s_CommandBuffer;
    }

    private unsafe Fence CreateFence()
    {
        // Created signalled, so the first Begin does not wait.
        var s_CreateInfo = new FenceCreateInfo
        {
            SType = StructureType.FenceCreateInfo,
            Flags = FenceCreateFlags.SignaledBit,
        };
        m_Context.Api.CreateFence(m_Context.Device, in s_CreateInfo, null, out var s_Fence).ThrowOnError();
        return s_Fence;
    }

    private unsafe Semaphore CreateExportableSemaphore()
    {
        var s_ExportInfo = new ExportSemaphoreCreateInfo
        {
            SType = StructureType.ExportSemaphoreCreateInfo,
            HandleTypes = m_Context.Sharing == ImageSharing.OpaqueNtHandle
                ? ExternalSemaphoreHandleTypeFlags.OpaqueWin32Bit
                : ExternalSemaphoreHandleTypeFlags.OpaqueFDBit,
        };
        var s_CreateInfo = new SemaphoreCreateInfo
        {
            SType = StructureType.SemaphoreCreateInfo,
            PNext = &s_ExportInfo,
        };
        m_Context.Api.CreateSemaphore(m_Context.Device, in s_CreateInfo, null, out var s_Semaphore).ThrowOnError();
        return s_Semaphore;
    }

    private unsafe Semaphore CreateTimelineSemaphore()
    {
        var s_MetalExport = new ExportMetalObjectCreateInfoEXT
        {
            SType = StructureType.ExportMetalObjectCreateInfoExt,
            ExportObjectType = ExportMetalObjectTypeFlagsEXT.SharedEventBitExt,
        };
        var s_TypeInfo = new SemaphoreTypeCreateInfo
        {
            SType = StructureType.SemaphoreTypeCreateInfo,
            PNext = &s_MetalExport,
            SemaphoreType = SemaphoreType.Timeline,
        };
        var s_CreateInfo = new SemaphoreCreateInfo
        {
            SType = StructureType.SemaphoreCreateInfo,
            PNext = &s_TypeInfo,
        };
        m_Context.Api.CreateSemaphore(m_Context.Device, in s_CreateInfo, null, out var s_Semaphore).ThrowOnError();
        return s_Semaphore;
    }

    #endregion

    #region Export

    private unsafe IPlatformHandle ExportColorMemory()
    {
        var s_Api = m_Context.Api;
        switch (m_Context.Sharing)
        {
            case ImageSharing.OpaqueNtHandle:
            {
                var s_Extension = GetDeviceExtension<KhrExternalMemoryWin32>();
                var s_Info = new MemoryGetWin32HandleInfoKHR
                {
                    SType = StructureType.MemoryGetWin32HandleInfoKhr,
                    Memory = m_ColorMemory,
                    HandleType = ExternalMemoryHandleTypeFlags.OpaqueWin32Bit,
                };
                s_Extension.GetMemoryWin32Handle(m_Context.Device, in s_Info, out var s_Handle).ThrowOnError();
                return new PlatformHandle(s_Handle, KnownPlatformGraphicsExternalImageHandleTypes.VulkanOpaqueNtHandle);
            }
            case ImageSharing.IOSurface:
            {
                var s_Extension = GetDeviceExtension<ExtMetalObjects>();
                var s_SurfaceInfo = new ExportMetalIOSurfaceInfoEXT
                {
                    SType = StructureType.ExportMetalIOSurfaceInfoExt,
                    Image = m_ColorImage,
                };
                var s_Info = new ExportMetalObjectsInfoEXT
                {
                    SType = StructureType.ExportMetalObjectsInfoExt,
                    PNext = &s_SurfaceInfo,
                };
                s_Extension.ExportMetalObjects(m_Context.Device, ref s_Info);
                return new PlatformHandle(s_SurfaceInfo.IoSurface, KnownPlatformGraphicsExternalImageHandleTypes.IOSurfaceRef);
            }
            default:
            {
                var s_Extension = GetDeviceExtension<KhrExternalMemoryFd>();
                var s_Info = new MemoryGetFdInfoKHR
                {
                    SType = StructureType.MemoryGetFDInfoKhr,
                    Memory = m_ColorMemory,
                    HandleType = ExternalMemoryHandleTypeFlags.OpaqueFDBit,
                };
                s_Extension.GetMemoryF(m_Context.Device, in s_Info, out var s_Fd).ThrowOnError();
                return new PlatformHandle(s_Fd, KnownPlatformGraphicsExternalImageHandleTypes.VulkanOpaquePosixFileDescriptor);
            }
        }
    }

    private unsafe IPlatformHandle ExportSemaphore(Semaphore p_Semaphore)
    {
        if (m_Context.Sharing == ImageSharing.OpaqueNtHandle)
        {
            var s_Extension = GetDeviceExtension<KhrExternalSemaphoreWin32>();
            var s_Info = new SemaphoreGetWin32HandleInfoKHR
            {
                SType = StructureType.SemaphoreGetWin32HandleInfoKhr,
                Semaphore = p_Semaphore,
                HandleType = ExternalSemaphoreHandleTypeFlags.OpaqueWin32Bit,
            };
            s_Extension.GetSemaphoreWin32Handle(m_Context.Device, in s_Info, out var s_Handle).ThrowOnError();
            return new PlatformHandle(s_Handle, KnownPlatformGraphicsExternalSemaphoreHandleTypes.VulkanOpaqueNtHandle);
        }
        else
        {
            var s_Extension = GetDeviceExtension<KhrExternalSemaphoreFd>();
            var s_Info = new SemaphoreGetFdInfoKHR
            {
                SType = StructureType.SemaphoreGetFDInfoKhr,
                Semaphore = p_Semaphore,
                HandleType = ExternalSemaphoreHandleTypeFlags.OpaqueFDBit,
            };
            s_Extension.GetSemaphoreF(m_Context.Device, in s_Info, out var s_Fd).ThrowOnError();
            return new PlatformHandle(s_Fd, KnownPlatformGraphicsExternalSemaphoreHandleTypes.VulkanOpaquePosixFileDescriptor);
        }
    }

    private unsafe IPlatformHandle ExportTimeline()
    {
        var s_Extension = GetDeviceExtension<ExtMetalObjects>();
        var s_EventInfo = new ExportMetalSharedEventInfoEXT
        {
            SType = StructureType.ExportMetalSharedEventInfoExt,
            Semaphore = m_Timeline,
        };
        var s_Info = new ExportMetalObjectsInfoEXT
        {
            SType = StructureType.ExportMetalObjectsInfoExt,
            PNext = &s_EventInfo,
        };
        s_Extension.ExportMetalObjects(m_Context.Device, ref s_Info);
        return new PlatformHandle(s_EventInfo.MtlSharedEvent, KnownPlatformGraphicsExternalSemaphoreHandleTypes.MetalSharedEvent);
    }

    private T GetDeviceExtension<T>() where T : Silk.NET.Core.Native.NativeExtension<Vk>
    {
        if (!m_Context.Api.TryGetDeviceExtension(m_Context.Instance, m_Context.Device, out T s_Extension))
            throw new NotSupportedException($"{typeof(T).Name} is not available.");
        return s_Extension;
    }

    #endregion
}
