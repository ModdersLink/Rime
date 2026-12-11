using Silk.NET.Vulkan;

namespace RimeLib.UI.Rendering.Vulkan;

/// <summary>
/// The render passes of one viewport frame, in order:
/// <list type="number">
/// <item><see cref="Scene"/>: the scene into colour and depth.</item>
/// <item><see cref="Mask"/>: the selected objects into a one-channel mask.</item>
/// <item><see cref="Outline"/>: the overlay over the scene: a full-screen pass that reads the mask and draws
/// the selection outline, then the gizmo. The depth buffer is cleared again so the gizmo is never hidden by
/// the scene but still hides its own back parts. Leaves the colour ready for the compositor
/// (transfer-source layout, as declared on import).</item>
/// </list>
/// </summary>
public sealed unsafe class ViewportPasses
{
    public ViewportPasses(VulkanContext p_Context)
    {
        Scene = CreateScenePass(p_Context);
        Mask = CreateMaskPass(p_Context);
        Outline = CreateOutlinePass(p_Context);
        MaskLayout = CreateMaskLayout(p_Context);
        MaskSampler = CreateMaskSampler(p_Context);
    }

    public Format MaskFormat => Format.R8Unorm;

    public RenderPass Scene { get; }
    public RenderPass Mask { get; }
    public RenderPass Outline { get; }

    /// <summary>
    /// The descriptor set layout the outline pass reads the mask through: one sampled image at binding 0.
    /// </summary>
    public DescriptorSetLayout MaskLayout { get; }

    public Sampler MaskSampler { get; }

    private static RenderPass CreateScenePass(VulkanContext p_Context)
    {
        var s_Attachments = stackalloc AttachmentDescription[]
        {
            Attachment(p_Context.ColorFormat, AttachmentLoadOp.Clear, ImageLayout.Undefined, ImageLayout.ColorAttachmentOptimal),
            Attachment(p_Context.DepthFormat, AttachmentLoadOp.Clear, ImageLayout.Undefined,
                ImageLayout.DepthStencilAttachmentOptimal, AttachmentStoreOp.DontCare),
        };
        var s_Color = new AttachmentReference(0, ImageLayout.ColorAttachmentOptimal);
        var s_Depth = new AttachmentReference(1, ImageLayout.DepthStencilAttachmentOptimal);

        // Wait for the compositor's "image available" semaphore before the first write.
        const PipelineStageFlags c_Stages = PipelineStageFlags.ColorAttachmentOutputBit | PipelineStageFlags.EarlyFragmentTestsBit;
        var s_Dependency = new SubpassDependency
        {
            SrcSubpass = Vk.SubpassExternal,
            DstSubpass = 0,
            SrcStageMask = c_Stages,
            DstStageMask = c_Stages,
            DstAccessMask = AccessFlags.ColorAttachmentWriteBit | AccessFlags.DepthStencilAttachmentWriteBit,
        };

        return Create(p_Context, s_Attachments, 2, &s_Color, &s_Depth, &s_Dependency, 1);
    }

    private RenderPass CreateMaskPass(VulkanContext p_Context)
    {
        var s_Attachment = Attachment(MaskFormat, AttachmentLoadOp.Clear, ImageLayout.Undefined, ImageLayout.ShaderReadOnlyOptimal);
        var s_Mask = new AttachmentReference(0, ImageLayout.ColorAttachmentOptimal);

        // Make the mask visible to the outline pass, which samples it.
        var s_Dependency = new SubpassDependency
        {
            SrcSubpass = 0,
            DstSubpass = Vk.SubpassExternal,
            SrcStageMask = PipelineStageFlags.ColorAttachmentOutputBit,
            SrcAccessMask = AccessFlags.ColorAttachmentWriteBit,
            DstStageMask = PipelineStageFlags.FragmentShaderBit,
            DstAccessMask = AccessFlags.ShaderReadBit,
        };

        return Create(p_Context, &s_Attachment, 1, &s_Mask, null, &s_Dependency, 1);
    }

    private static RenderPass CreateOutlinePass(VulkanContext p_Context)
    {
        var s_Attachments = stackalloc AttachmentDescription[]
        {
            Attachment(p_Context.ColorFormat, AttachmentLoadOp.Load, ImageLayout.ColorAttachmentOptimal, ImageLayout.TransferSrcOptimal),
            Attachment(p_Context.DepthFormat, AttachmentLoadOp.Clear, ImageLayout.Undefined,
                ImageLayout.DepthStencilAttachmentOptimal, AttachmentStoreOp.DontCare),
        };
        var s_Color = new AttachmentReference(0, ImageLayout.ColorAttachmentOptimal);
        var s_Depth = new AttachmentReference(1, ImageLayout.DepthStencilAttachmentOptimal);

        // Draw over the scene, and reuse its depth buffer, only once the scene pass is done with them.
        var s_Dependency = new SubpassDependency
        {
            SrcSubpass = Vk.SubpassExternal,
            DstSubpass = 0,
            SrcStageMask = PipelineStageFlags.ColorAttachmentOutputBit | PipelineStageFlags.LateFragmentTestsBit,
            SrcAccessMask = AccessFlags.ColorAttachmentWriteBit | AccessFlags.DepthStencilAttachmentWriteBit,
            DstStageMask = PipelineStageFlags.ColorAttachmentOutputBit | PipelineStageFlags.EarlyFragmentTestsBit,
            DstAccessMask = AccessFlags.ColorAttachmentReadBit | AccessFlags.ColorAttachmentWriteBit |
                            AccessFlags.DepthStencilAttachmentReadBit | AccessFlags.DepthStencilAttachmentWriteBit,
        };

        return Create(p_Context, s_Attachments, 2, &s_Color, &s_Depth, &s_Dependency, 1);
    }

    private static AttachmentDescription Attachment(Format p_Format, AttachmentLoadOp p_Load, ImageLayout p_Initial,
        ImageLayout p_Final, AttachmentStoreOp p_Store = AttachmentStoreOp.Store) => new()
    {
        Format = p_Format,
        Samples = SampleCountFlags.Count1Bit,
        LoadOp = p_Load,
        StoreOp = p_Store,
        StencilLoadOp = AttachmentLoadOp.DontCare,
        StencilStoreOp = AttachmentStoreOp.DontCare,
        InitialLayout = p_Initial,
        FinalLayout = p_Final,
    };

    private static RenderPass Create(VulkanContext p_Context, AttachmentDescription* p_Attachments, uint p_AttachmentCount,
        AttachmentReference* p_Color, AttachmentReference* p_Depth, SubpassDependency* p_Dependencies, uint p_DependencyCount)
    {
        var s_Subpass = new SubpassDescription
        {
            PipelineBindPoint = PipelineBindPoint.Graphics,
            ColorAttachmentCount = 1,
            PColorAttachments = p_Color,
            PDepthStencilAttachment = p_Depth,
        };
        var s_CreateInfo = new RenderPassCreateInfo
        {
            SType = StructureType.RenderPassCreateInfo,
            AttachmentCount = p_AttachmentCount,
            PAttachments = p_Attachments,
            SubpassCount = 1,
            PSubpasses = &s_Subpass,
            DependencyCount = p_DependencyCount,
            PDependencies = p_Dependencies,
        };
        p_Context.Api.CreateRenderPass(p_Context.Device, in s_CreateInfo, null, out var s_RenderPass).ThrowOnError();
        return s_RenderPass;
    }

    private static DescriptorSetLayout CreateMaskLayout(VulkanContext p_Context)
    {
        var s_Binding = new DescriptorSetLayoutBinding
        {
            Binding = 0,
            DescriptorType = DescriptorType.CombinedImageSampler,
            DescriptorCount = 1,
            StageFlags = ShaderStageFlags.FragmentBit,
        };
        var s_CreateInfo = new DescriptorSetLayoutCreateInfo
        {
            SType = StructureType.DescriptorSetLayoutCreateInfo,
            BindingCount = 1,
            PBindings = &s_Binding,
        };
        p_Context.Api.CreateDescriptorSetLayout(p_Context.Device, in s_CreateInfo, null, out var s_Layout).ThrowOnError();
        return s_Layout;
    }

    private static Sampler CreateMaskSampler(VulkanContext p_Context)
    {
        // The outline shader reads exact texels, so no filtering.
        var s_CreateInfo = new SamplerCreateInfo
        {
            SType = StructureType.SamplerCreateInfo,
            MagFilter = Filter.Nearest,
            MinFilter = Filter.Nearest,
            MipmapMode = SamplerMipmapMode.Nearest,
            AddressModeU = SamplerAddressMode.ClampToEdge,
            AddressModeV = SamplerAddressMode.ClampToEdge,
            AddressModeW = SamplerAddressMode.ClampToEdge,
        };
        p_Context.Api.CreateSampler(p_Context.Device, in s_CreateInfo, null, out var s_Sampler).ThrowOnError();
        return s_Sampler;
    }
}
