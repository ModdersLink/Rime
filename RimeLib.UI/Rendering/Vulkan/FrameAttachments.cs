using Avalonia;
using Silk.NET.Vulkan;

namespace RimeLib.UI.Rendering.Vulkan;

/// <summary>
/// What a frame renders into, one framebuffer per <see cref="ViewportPasses"/> pass, the descriptor set
/// through which the outline pass reads the selection mask, and the frame's instance data buffer.
/// </summary>
public readonly record struct RenderTarget(
    uint Width,
    uint Height,
    Framebuffer Scene,
    Framebuffer Mask,
    Framebuffer Outline,
    DescriptorSet MaskTexture,
    InstanceBuffer Instances);

/// <summary>
/// The attachments a frame needs next to its shared colour image: depth, the selection mask, the
/// framebuffers over them, and the mask's descriptor set.
/// </summary>
internal sealed unsafe class FrameAttachments
{
    private readonly VulkanContext m_Context;
    private readonly Image m_DepthImage;
    private readonly DeviceMemory m_DepthMemory;
    private readonly ImageView m_DepthView;
    private readonly Image m_MaskImage;
    private readonly DeviceMemory m_MaskMemory;
    private readonly ImageView m_MaskView;
    private readonly DescriptorPool m_DescriptorPool;

    public FrameAttachments(VulkanContext p_Context, ImageView p_ColorView, PixelSize p_Size)
    {
        m_Context = p_Context;
        var s_Passes = p_Context.Passes;

        m_DepthImage = p_Context.CreateImage(p_Context.DepthFormat, ImageUsageFlags.DepthStencilAttachmentBit, p_Size);
        m_DepthMemory = p_Context.AllocateImageMemory(m_DepthImage, out _);
        m_DepthView = p_Context.CreateImageView(m_DepthImage, p_Context.DepthFormat, ImageAspectFlags.DepthBit);

        m_MaskImage = p_Context.CreateImage(s_Passes.MaskFormat,
            ImageUsageFlags.ColorAttachmentBit | ImageUsageFlags.SampledBit, p_Size);
        m_MaskMemory = p_Context.AllocateImageMemory(m_MaskImage, out _);
        m_MaskView = p_Context.CreateImageView(m_MaskImage, s_Passes.MaskFormat, ImageAspectFlags.ColorBit);

        (m_DescriptorPool, var s_MaskTexture) = CreateMaskDescriptor();

        Target = new RenderTarget(
            (uint)p_Size.Width,
            (uint)p_Size.Height,
            p_Context.CreateFramebuffer(s_Passes.Scene, p_Size, p_ColorView, m_DepthView),
            p_Context.CreateFramebuffer(s_Passes.Mask, p_Size, m_MaskView),
            p_Context.CreateFramebuffer(s_Passes.Outline, p_Size, p_ColorView, m_DepthView),
            s_MaskTexture,
            new InstanceBuffer(p_Context));
    }

    public RenderTarget Target { get; }

    public void Destroy()
    {
        var s_Api = m_Context.Api;
        var s_Device = m_Context.Device;

        Target.Instances.Destroy();
        s_Api.DestroyFramebuffer(s_Device, Target.Scene, null);
        s_Api.DestroyFramebuffer(s_Device, Target.Mask, null);
        s_Api.DestroyFramebuffer(s_Device, Target.Outline, null);
        s_Api.DestroyDescriptorPool(s_Device, m_DescriptorPool, null);
        s_Api.DestroyImageView(s_Device, m_MaskView, null);
        s_Api.DestroyImage(s_Device, m_MaskImage, null);
        s_Api.FreeMemory(s_Device, m_MaskMemory, null);
        s_Api.DestroyImageView(s_Device, m_DepthView, null);
        s_Api.DestroyImage(s_Device, m_DepthImage, null);
        s_Api.FreeMemory(s_Device, m_DepthMemory, null);
    }

    private (DescriptorPool, DescriptorSet) CreateMaskDescriptor()
    {
        var s_Api = m_Context.Api;
        var s_Passes = m_Context.Passes;

        var s_PoolSize = new DescriptorPoolSize(DescriptorType.CombinedImageSampler, 1);
        var s_PoolInfo = new DescriptorPoolCreateInfo
        {
            SType = StructureType.DescriptorPoolCreateInfo,
            MaxSets = 1,
            PoolSizeCount = 1,
            PPoolSizes = &s_PoolSize,
        };
        s_Api.CreateDescriptorPool(m_Context.Device, in s_PoolInfo, null, out var s_Pool).ThrowOnError();

        var s_Layout = s_Passes.MaskLayout;
        var s_AllocateInfo = new DescriptorSetAllocateInfo
        {
            SType = StructureType.DescriptorSetAllocateInfo,
            DescriptorPool = s_Pool,
            DescriptorSetCount = 1,
            PSetLayouts = &s_Layout,
        };
        s_Api.AllocateDescriptorSets(m_Context.Device, in s_AllocateInfo, out var s_Set).ThrowOnError();

        var s_ImageInfo = new DescriptorImageInfo(s_Passes.MaskSampler, m_MaskView, ImageLayout.ShaderReadOnlyOptimal);
        var s_Write = new WriteDescriptorSet
        {
            SType = StructureType.WriteDescriptorSet,
            DstSet = s_Set,
            DstBinding = 0,
            DescriptorCount = 1,
            DescriptorType = DescriptorType.CombinedImageSampler,
            PImageInfo = &s_ImageInfo,
        };
        s_Api.UpdateDescriptorSets(m_Context.Device, 1, in s_Write, 0, null);

        return (s_Pool, s_Set);
    }
}
