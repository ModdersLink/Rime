using System;
using System.Collections.Generic;
using RimeLib.Editor.AssetData;
using RimeLib.Editor.Engine;
using RimeLib.Texture.Images;
using Silk.NET.Vulkan;
using Buffer = Silk.NET.Vulkan.Buffer;

namespace RimeLib.UI.Rendering.Vulkan;

/// <summary>A texture on the GPU: an image with its mip levels, ready to sample.</summary>
internal sealed unsafe class GpuTexture
{
    private readonly VulkanContext m_Context;
    private readonly Image m_Image;
    private readonly DeviceMemory m_Memory;

    private GpuTexture(VulkanContext p_Context, Image p_Image, DeviceMemory p_Memory, ImageView p_View, ulong p_Size)
    {
        m_Context = p_Context;
        m_Image = p_Image;
        m_Memory = p_Memory;
        View = p_View;
        Size = p_Size;
    }

    public ImageView View { get; }

    /// <summary>Bytes of GPU memory.</summary>
    public ulong Size { get; }

    /// <summary>The render count at which a frame last drew with it.</summary>
    public long LastUsed { get; set; }

    public void Destroy()
    {
        var s_Api = m_Context.Api;
        s_Api.DestroyImageView(m_Context.Device, View, null);
        s_Api.DestroyImage(m_Context.Device, m_Image, null);
        s_Api.FreeMemory(m_Context.Device, m_Memory, null);
    }

    /// <summary>
    /// Uploads images with one submission, waiting for it. Block-compressed images the device can't sample are
    /// decoded to RGBA first. An image that fails (e.g. a format the device lacks) gives no texture and why.
    /// </summary>
    public static (GpuTexture? Texture, string? Error)[] Upload(VulkanContext p_Context, IReadOnlyList<MeshTextureImage> p_Images)
    {
        var s_Api = p_Context.Api;
        var s_Device = p_Context.Device;
        var s_Result = new (GpuTexture? Texture, string? Error)[p_Images.Count];
        var s_Staging = new List<(Buffer Buffer, DeviceMemory Memory)>();

        var s_AllocateInfo = new CommandBufferAllocateInfo
        {
            SType = StructureType.CommandBufferAllocateInfo,
            CommandPool = p_Context.CommandPool,
            Level = CommandBufferLevel.Primary,
            CommandBufferCount = 1,
        };
        s_Api.AllocateCommandBuffers(s_Device, in s_AllocateInfo, out var s_CommandBuffer).ThrowOnError();
        var s_BeginInfo = new CommandBufferBeginInfo
        {
            SType = StructureType.CommandBufferBeginInfo,
            Flags = CommandBufferUsageFlags.OneTimeSubmitBit,
        };
        s_Api.BeginCommandBuffer(s_CommandBuffer, in s_BeginInfo).ThrowOnError();

        try
        {
            for (var i = 0; i < p_Images.Count; ++i)
            {
                try
                {
                    var s_Image = p_Context.SupportsBlockCompression ? p_Images[i] : Decompressed(p_Images[i]);
                    s_Result[i] = (Record(p_Context, s_CommandBuffer, s_Image, s_Staging), null);
                }
                catch (Exception s_Ex)
                {
                    s_Result[i] = (null, $"The GPU upload of its {p_Images[i].Format} {p_Images[i].Width}×{p_Images[i].Height} image failed: {s_Ex.Message}");
                }
            }

            s_Api.EndCommandBuffer(s_CommandBuffer).ThrowOnError();

            var s_FenceInfo = new FenceCreateInfo { SType = StructureType.FenceCreateInfo };
            s_Api.CreateFence(s_Device, in s_FenceInfo, null, out var s_Fence).ThrowOnError();
            try
            {
                var s_SubmitInfo = new SubmitInfo
                {
                    SType = StructureType.SubmitInfo,
                    CommandBufferCount = 1,
                    PCommandBuffers = &s_CommandBuffer,
                };
                s_Api.QueueSubmit(p_Context.Queue, 1, in s_SubmitInfo, s_Fence).ThrowOnError();
                s_Api.WaitForFences(s_Device, 1, in s_Fence, true, ulong.MaxValue).ThrowOnError();
            }
            finally
            {
                s_Api.DestroyFence(s_Device, s_Fence, null);
            }
        }
        finally
        {
            s_Api.FreeCommandBuffers(s_Device, p_Context.CommandPool, 1, in s_CommandBuffer);
            foreach (var (s_Buffer, s_Memory) in s_Staging)
            {
                s_Api.DestroyBuffer(s_Device, s_Buffer, null);
                s_Api.FreeMemory(s_Device, s_Memory, null);
            }
        }

        return s_Result;
    }

    private static Format FormatOf(MeshTextureImage p_Image) => p_Image.Format switch
    {
        MeshTextureFormat.Bc1 => p_Image.HasAlpha ? Format.BC1RgbaUnormBlock : Format.BC1RgbUnormBlock,
        MeshTextureFormat.Bc2 => Format.BC2UnormBlock,
        MeshTextureFormat.Bc3 => Format.BC3UnormBlock,
        MeshTextureFormat.Bc4 => Format.BC4UnormBlock,
        MeshTextureFormat.Bc5 => Format.BC5UnormBlock,
        MeshTextureFormat.Bc7 => Format.BC7UnormBlock,
        _ => Format.R8G8B8A8Unorm,
    };

    /// <summary>A block-compressed image decoded to RGBA, for devices without BC support.</summary>
    private static MeshTextureImage Decompressed(MeshTextureImage p_Image)
    {
        if (p_Image.Format == MeshTextureFormat.Rgba8)
            return p_Image;

        var s_Format = p_Image.Format switch
        {
            MeshTextureFormat.Bc1 => p_Image.HasAlpha ? TexturePixelFormat.Dxt1A : TexturePixelFormat.Dxt1,
            MeshTextureFormat.Bc2 => TexturePixelFormat.Dxt3,
            MeshTextureFormat.Bc3 => TexturePixelFormat.Dxt5,
            MeshTextureFormat.Bc4 => TexturePixelFormat.Dxt5A,
            MeshTextureFormat.Bc5 => TexturePixelFormat.Dxn,
            _ => TexturePixelFormat.Bc7,
        };

        var s_Mips = new List<byte[]>();
        for (var m = 0; m < p_Image.Mips.Count; ++m)
        {
            var s_Width = System.Math.Max(1, p_Image.Width >> m);
            var s_Height = System.Math.Max(1, p_Image.Height >> m);
            s_Mips.Add(TexelDecoder.Decode(s_Format, s_Width, s_Height, p_Image.Mips[m]).Rgba8!);
        }

        return p_Image with { Format = MeshTextureFormat.Rgba8, Mips = s_Mips };
    }

    /// <summary>Creates the image and records copying its mips from a staging buffer, then making it sampleable.</summary>
    private static GpuTexture Record(VulkanContext p_Context, CommandBuffer p_CommandBuffer, MeshTextureImage p_Image,
        List<(Buffer, DeviceMemory)> p_Staging)
    {
        var s_Api = p_Context.Api;
        var s_Device = p_Context.Device;
        var s_Format = FormatOf(p_Image);
        var s_MipCount = (uint)p_Image.Mips.Count;

        var s_CreateInfo = new ImageCreateInfo
        {
            SType = StructureType.ImageCreateInfo,
            ImageType = ImageType.Type2D,
            Format = s_Format,
            Extent = new Extent3D((uint)p_Image.Width, (uint)p_Image.Height, 1),
            MipLevels = s_MipCount,
            ArrayLayers = 1,
            Samples = SampleCountFlags.Count1Bit,
            Tiling = ImageTiling.Optimal,
            Usage = ImageUsageFlags.TransferDstBit | ImageUsageFlags.SampledBit,
            SharingMode = SharingMode.Exclusive,
            InitialLayout = ImageLayout.Undefined,
        };
        s_Api.CreateImage(s_Device, in s_CreateInfo, null, out var s_Image).ThrowOnError();

        DeviceMemory s_Memory;
        ulong s_Size;
        try
        {
            s_Memory = p_Context.AllocateImageMemory(s_Image, out s_Size);
        }
        catch
        {
            s_Api.DestroyImage(s_Device, s_Image, null);
            throw;
        }

        // Every mip into one staging buffer, each at an offset the copy accepts (a multiple of 16).
        ulong s_Total = 0;
        var s_Offsets = new ulong[s_MipCount];
        for (var m = 0; m < s_MipCount; ++m)
        {
            s_Offsets[m] = s_Total;
            s_Total += ((ulong)p_Image.Mips[m].Length + 15) & ~15UL;
        }

        var s_Staging = CreateStaging(p_Context, s_Total);
        p_Staging.Add(s_Staging);
        void* s_Mapped;
        s_Api.MapMemory(s_Device, s_Staging.Memory, 0, s_Total, 0, &s_Mapped).ThrowOnError();
        for (var m = 0; m < s_MipCount; ++m)
            p_Image.Mips[m].CopyTo(new Span<byte>((byte*)s_Mapped + s_Offsets[m], p_Image.Mips[m].Length));
        s_Api.UnmapMemory(s_Device, s_Staging.Memory);

        var s_Range = new ImageSubresourceRange(ImageAspectFlags.ColorBit, 0, s_MipCount, 0, 1);
        Barrier(s_Api, p_CommandBuffer, s_Image, s_Range, ImageLayout.Undefined, ImageLayout.TransferDstOptimal,
            0, AccessFlags.TransferWriteBit, PipelineStageFlags.TopOfPipeBit, PipelineStageFlags.TransferBit);

        var s_Regions = new BufferImageCopy[s_MipCount];
        for (var m = 0; m < s_MipCount; ++m)
        {
            s_Regions[m] = new BufferImageCopy
            {
                BufferOffset = s_Offsets[m],
                ImageSubresource = new ImageSubresourceLayers(ImageAspectFlags.ColorBit, (uint)m, 0, 1),
                ImageExtent = new Extent3D((uint)System.Math.Max(1, p_Image.Width >> m), (uint)System.Math.Max(1, p_Image.Height >> m), 1),
            };
        }

        fixed (BufferImageCopy* s_RegionPointer = s_Regions)
            s_Api.CmdCopyBufferToImage(p_CommandBuffer, s_Staging.Buffer, s_Image, ImageLayout.TransferDstOptimal, s_MipCount, s_RegionPointer);

        Barrier(s_Api, p_CommandBuffer, s_Image, s_Range, ImageLayout.TransferDstOptimal, ImageLayout.ShaderReadOnlyOptimal,
            AccessFlags.TransferWriteBit, AccessFlags.ShaderReadBit, PipelineStageFlags.TransferBit, PipelineStageFlags.FragmentShaderBit);

        var s_ViewInfo = new ImageViewCreateInfo
        {
            SType = StructureType.ImageViewCreateInfo,
            Image = s_Image,
            ViewType = ImageViewType.Type2D,
            Format = s_Format,
            SubresourceRange = s_Range,
        };
        s_Api.CreateImageView(s_Device, in s_ViewInfo, null, out var s_View).ThrowOnError();
        return new GpuTexture(p_Context, s_Image, s_Memory, s_View, s_Size);
    }

    private static void Barrier(Vk p_Api, CommandBuffer p_CommandBuffer, Image p_Image, ImageSubresourceRange p_Range,
        ImageLayout p_From, ImageLayout p_To, AccessFlags p_SourceAccess, AccessFlags p_TargetAccess,
        PipelineStageFlags p_SourceStage, PipelineStageFlags p_TargetStage)
    {
        var s_Barrier = new ImageMemoryBarrier
        {
            SType = StructureType.ImageMemoryBarrier,
            OldLayout = p_From,
            NewLayout = p_To,
            SrcAccessMask = p_SourceAccess,
            DstAccessMask = p_TargetAccess,
            SrcQueueFamilyIndex = Vk.QueueFamilyIgnored,
            DstQueueFamilyIndex = Vk.QueueFamilyIgnored,
            Image = p_Image,
            SubresourceRange = p_Range,
        };
        p_Api.CmdPipelineBarrier(p_CommandBuffer, p_SourceStage, p_TargetStage, 0, 0, null, 0, null, 1, in s_Barrier);
    }

    private static (Buffer Buffer, DeviceMemory Memory) CreateStaging(VulkanContext p_Context, ulong p_Size)
    {
        var s_Api = p_Context.Api;
        var s_CreateInfo = new BufferCreateInfo
        {
            SType = StructureType.BufferCreateInfo,
            Size = p_Size,
            Usage = BufferUsageFlags.TransferSrcBit,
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
        return (s_Buffer, s_Memory);
    }
}

/// <summary>
/// The descriptor sets that give the scene shader a material's diffuse and normal maps (set 0, bindings 0
/// and 1), with one sampler for all. Sets come from pools added as needed; they're never freed one by one,
/// as a frame in flight may still read one.
/// </summary>
internal sealed unsafe class MaterialDescriptors
{
    private const uint c_SetsPerPool = 1024;

    private readonly VulkanContext m_Context;
    private readonly List<DescriptorPool> m_Pools = [];

    public MaterialDescriptors(VulkanContext p_Context)
    {
        m_Context = p_Context;
        var s_Api = p_Context.Api;

        var s_Bindings = stackalloc DescriptorSetLayoutBinding[]
        {
            new(0, DescriptorType.CombinedImageSampler, 1, ShaderStageFlags.FragmentBit),
            new(1, DescriptorType.CombinedImageSampler, 1, ShaderStageFlags.FragmentBit),
        };
        var s_LayoutInfo = new DescriptorSetLayoutCreateInfo
        {
            SType = StructureType.DescriptorSetLayoutCreateInfo,
            BindingCount = 2,
            PBindings = s_Bindings,
        };
        s_Api.CreateDescriptorSetLayout(p_Context.Device, in s_LayoutInfo, null, out var s_Layout).ThrowOnError();
        Layout = s_Layout;

        var s_SamplerInfo = new SamplerCreateInfo
        {
            SType = StructureType.SamplerCreateInfo,
            MagFilter = Filter.Linear,
            MinFilter = Filter.Linear,
            MipmapMode = SamplerMipmapMode.Linear,
            AddressModeU = SamplerAddressMode.Repeat,
            AddressModeV = SamplerAddressMode.Repeat,
            AddressModeW = SamplerAddressMode.Repeat,
            AnisotropyEnable = p_Context.SupportsAnisotropy,
            MaxAnisotropy = p_Context.SupportsAnisotropy ? 8 : 1,
            MaxLod = Vk.LodClampNone,
        };
        s_Api.CreateSampler(p_Context.Device, in s_SamplerInfo, null, out var s_Sampler).ThrowOnError();
        Sampler = s_Sampler;
    }

    public DescriptorSetLayout Layout { get; }

    public Sampler Sampler { get; }

    /// <summary>A new set showing <paramref name="p_Diffuse"/> and <paramref name="p_Normal"/>.</summary>
    public DescriptorSet Create(ImageView p_Diffuse, ImageView p_Normal)
    {
        var s_Set = Allocate();
        var s_Images = stackalloc DescriptorImageInfo[]
        {
            new(Sampler, p_Diffuse, ImageLayout.ShaderReadOnlyOptimal),
            new(Sampler, p_Normal, ImageLayout.ShaderReadOnlyOptimal),
        };
        var s_Writes = stackalloc WriteDescriptorSet[]
        {
            new()
            {
                SType = StructureType.WriteDescriptorSet,
                DstSet = s_Set,
                DstBinding = 0,
                DescriptorCount = 1,
                DescriptorType = DescriptorType.CombinedImageSampler,
                PImageInfo = &s_Images[0],
            },
            new()
            {
                SType = StructureType.WriteDescriptorSet,
                DstSet = s_Set,
                DstBinding = 1,
                DescriptorCount = 1,
                DescriptorType = DescriptorType.CombinedImageSampler,
                PImageInfo = &s_Images[1],
            },
        };
        m_Context.Api.UpdateDescriptorSets(m_Context.Device, 2, s_Writes, 0, null);
        return s_Set;
    }

    private DescriptorSet Allocate()
    {
        if (m_Pools.Count > 0 && TryAllocate(m_Pools[^1], out var s_Set))
            return s_Set;

        var s_Size = new DescriptorPoolSize(DescriptorType.CombinedImageSampler, c_SetsPerPool * 2);
        var s_PoolInfo = new DescriptorPoolCreateInfo
        {
            SType = StructureType.DescriptorPoolCreateInfo,
            MaxSets = c_SetsPerPool,
            PoolSizeCount = 1,
            PPoolSizes = &s_Size,
        };
        m_Context.Api.CreateDescriptorPool(m_Context.Device, in s_PoolInfo, null, out var s_Pool).ThrowOnError();
        m_Pools.Add(s_Pool);

        return TryAllocate(s_Pool, out s_Set) ? s_Set : throw new InvalidOperationException("A new descriptor pool had no room.");
    }

    private bool TryAllocate(DescriptorPool p_Pool, out DescriptorSet p_Set)
    {
        var s_Layout = Layout;
        var s_AllocateInfo = new DescriptorSetAllocateInfo
        {
            SType = StructureType.DescriptorSetAllocateInfo,
            DescriptorPool = p_Pool,
            DescriptorSetCount = 1,
            PSetLayouts = &s_Layout,
        };
        return m_Context.Api.AllocateDescriptorSets(m_Context.Device, in s_AllocateInfo, out p_Set) == Result.Success;
    }
}
