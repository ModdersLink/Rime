using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using RimeLib.UI.Engine;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;
using Buffer = Silk.NET.Vulkan.Buffer;

namespace RimeLib.UI.Rendering.Vulkan;

/// <summary>
/// Draws a <see cref="Scene"/> as seen by a <see cref="Camera"/>. One renderer serves every viewport:
/// it owns the pipelines and the GPU copies of meshes, which it uploads on first use.
/// </summary>
public sealed unsafe class SceneRenderer
{
    private static readonly Dictionary<VulkanContext, SceneRenderer> s_Renderers = [];

    private readonly VulkanContext m_Context;
    private readonly PipelineLayout m_PipelineLayout;
    private readonly Pipeline m_TrianglePipeline;
    private readonly Pipeline m_LinePipeline;

    // Meshes stay uploaded for the renderer's lifetime. Add eviction once scenes load and unload assets.
    private readonly Dictionary<Mesh, GpuMesh> m_Meshes = [];

    private SceneRenderer(VulkanContext p_Context)
    {
        m_Context = p_Context;
        m_PipelineLayout = CreatePipelineLayout();

        var s_VertexShader = CreateShaderModule("mesh.vert.spv");
        var s_FragmentShader = CreateShaderModule("mesh.frag.spv");
        m_TrianglePipeline = CreatePipeline(s_VertexShader, s_FragmentShader, PrimitiveTopology.TriangleList);
        m_LinePipeline = CreatePipeline(s_VertexShader, s_FragmentShader, PrimitiveTopology.LineList);
        p_Context.Api.DestroyShaderModule(p_Context.Device, s_VertexShader, null);
        p_Context.Api.DestroyShaderModule(p_Context.Device, s_FragmentShader, null);
    }

    public static SceneRenderer Get(VulkanContext p_Context)
    {
        if (!s_Renderers.TryGetValue(p_Context, out var s_Renderer))
            s_Renderers[p_Context] = s_Renderer = new SceneRenderer(p_Context);

        return s_Renderer;
    }

    /// <summary>
    /// Records the commands that draw <paramref name="p_Scene"/> into <paramref name="p_Target"/>.
    /// </summary>
    public void Render(CommandBuffer p_CommandBuffer, RenderTarget p_Target, Scene p_Scene, Camera p_Camera,
        Vector3 p_ClearColor)
    {
        var s_Api = m_Context.Api;

        var s_ClearValues = stackalloc ClearValue[]
        {
            new(new ClearColorValue(p_ClearColor.X, p_ClearColor.Y, p_ClearColor.Z, 1f)),
            new(depthStencil: new ClearDepthStencilValue(1f, 0)),
        };
        var s_BeginInfo = new RenderPassBeginInfo
        {
            SType = StructureType.RenderPassBeginInfo,
            RenderPass = m_Context.RenderPass,
            Framebuffer = p_Target.Framebuffer,
            RenderArea = new Rect2D(new Offset2D(0, 0), new Extent2D(p_Target.Width, p_Target.Height)),
            ClearValueCount = 2,
            PClearValues = s_ClearValues,
        };
        s_Api.CmdBeginRenderPass(p_CommandBuffer, in s_BeginInfo, SubpassContents.Inline);

        var s_Viewport = new Viewport(0, 0, p_Target.Width, p_Target.Height, 0, 1);
        var s_Scissor = new Rect2D(new Offset2D(0, 0), new Extent2D(p_Target.Width, p_Target.Height));
        s_Api.CmdSetViewport(p_CommandBuffer, 0, 1, in s_Viewport);
        s_Api.CmdSetScissor(p_CommandBuffer, 0, 1, in s_Scissor);

        var s_View = p_Camera.View;
        var s_ViewProjection = s_View * p_Camera.GetProjection((float)p_Target.Width / p_Target.Height);

        foreach (var s_Object in p_Scene.Objects)
        {
            if (s_Object.Mesh.Indices.Length == 0)
                continue;

            if (!m_Meshes.TryGetValue(s_Object.Mesh, out var s_Mesh))
                m_Meshes[s_Object.Mesh] = s_Mesh = new GpuMesh(m_Context, s_Object.Mesh);

            var s_Pipeline = s_Object.Mesh.Topology == MeshTopology.Lines ? m_LinePipeline : m_TrianglePipeline;
            s_Api.CmdBindPipeline(p_CommandBuffer, PipelineBindPoint.Graphics, s_Pipeline);

            var s_Constants = new PushConstants(s_Object.Transform * s_ViewProjection, s_Object.Transform * s_View);
            s_Api.CmdPushConstants(p_CommandBuffer, m_PipelineLayout, ShaderStageFlags.VertexBit, 0,
                (uint)sizeof(PushConstants), &s_Constants);

            s_Mesh.Draw(p_CommandBuffer);
        }

        s_Api.CmdEndRenderPass(p_CommandBuffer);
    }

    /// <summary>
    /// Per-draw data, laid out as in mesh.vert.
    /// </summary>
    private readonly record struct PushConstants(Matrix4x4 ModelViewProjection, Matrix4x4 ModelView);

    #region Creation

    private PipelineLayout CreatePipelineLayout()
    {
        var s_Range = new PushConstantRange(ShaderStageFlags.VertexBit, 0, (uint)sizeof(PushConstants));
        var s_CreateInfo = new PipelineLayoutCreateInfo
        {
            SType = StructureType.PipelineLayoutCreateInfo,
            PushConstantRangeCount = 1,
            PPushConstantRanges = &s_Range,
        };
        m_Context.Api.CreatePipelineLayout(m_Context.Device, in s_CreateInfo, null, out var s_Layout).ThrowOnError();
        return s_Layout;
    }

    private ShaderModule CreateShaderModule(string p_Name)
    {
        using var s_Stream = typeof(SceneRenderer).Assembly.GetManifestResourceStream($"RimeLib.UI.Rendering.Shaders.{p_Name}")
                             ?? throw new FileNotFoundException($"Embedded shader {p_Name} not found.");
        var s_Code = new byte[s_Stream.Length];
        s_Stream.ReadExactly(s_Code);

        fixed (byte* s_CodePointer = s_Code)
        {
            var s_CreateInfo = new ShaderModuleCreateInfo
            {
                SType = StructureType.ShaderModuleCreateInfo,
                CodeSize = (nuint)s_Code.Length,
                PCode = (uint*)s_CodePointer,
            };
            m_Context.Api.CreateShaderModule(m_Context.Device, in s_CreateInfo, null, out var s_Module).ThrowOnError();
            return s_Module;
        }
    }

    private Pipeline CreatePipeline(ShaderModule p_VertexShader, ShaderModule p_FragmentShader, PrimitiveTopology p_Topology)
    {
        var s_EntryPoint = (byte*)SilkMarshal.StringToPtr("main");
        try
        {
            var s_Stages = stackalloc PipelineShaderStageCreateInfo[]
            {
                new()
                {
                    SType = StructureType.PipelineShaderStageCreateInfo,
                    Stage = ShaderStageFlags.VertexBit,
                    Module = p_VertexShader,
                    PName = s_EntryPoint,
                },
                new()
                {
                    SType = StructureType.PipelineShaderStageCreateInfo,
                    Stage = ShaderStageFlags.FragmentBit,
                    Module = p_FragmentShader,
                    PName = s_EntryPoint,
                },
            };

            var s_Binding = new VertexInputBindingDescription(0, (uint)sizeof(Vertex), VertexInputRate.Vertex);
            var s_Attributes = stackalloc VertexInputAttributeDescription[]
            {
                new(0, 0, Format.R32G32B32Sfloat, 0),
                new(1, 0, Format.R32G32B32Sfloat, 12),
                new(2, 0, Format.R32G32B32Sfloat, 24),
            };
            var s_VertexInput = new PipelineVertexInputStateCreateInfo
            {
                SType = StructureType.PipelineVertexInputStateCreateInfo,
                VertexBindingDescriptionCount = 1,
                PVertexBindingDescriptions = &s_Binding,
                VertexAttributeDescriptionCount = 3,
                PVertexAttributeDescriptions = s_Attributes,
            };

            var s_InputAssembly = new PipelineInputAssemblyStateCreateInfo
            {
                SType = StructureType.PipelineInputAssemblyStateCreateInfo,
                Topology = p_Topology,
            };

            // Viewport and scissor are set per frame, so one pipeline serves every size.
            var s_ViewportState = new PipelineViewportStateCreateInfo
            {
                SType = StructureType.PipelineViewportStateCreateInfo,
                ViewportCount = 1,
                ScissorCount = 1,
            };
            var s_DynamicStates = stackalloc DynamicState[] { DynamicState.Viewport, DynamicState.Scissor };
            var s_DynamicState = new PipelineDynamicStateCreateInfo
            {
                SType = StructureType.PipelineDynamicStateCreateInfo,
                DynamicStateCount = 2,
                PDynamicStates = s_DynamicStates,
            };

            // No culling: imported meshes come with either winding, and the editor shows back faces.
            var s_Rasterization = new PipelineRasterizationStateCreateInfo
            {
                SType = StructureType.PipelineRasterizationStateCreateInfo,
                PolygonMode = PolygonMode.Fill,
                CullMode = CullModeFlags.None,
                FrontFace = FrontFace.CounterClockwise,
                LineWidth = 1f,
            };
            var s_Multisample = new PipelineMultisampleStateCreateInfo
            {
                SType = StructureType.PipelineMultisampleStateCreateInfo,
                RasterizationSamples = SampleCountFlags.Count1Bit,
            };
            var s_DepthStencil = new PipelineDepthStencilStateCreateInfo
            {
                SType = StructureType.PipelineDepthStencilStateCreateInfo,
                DepthTestEnable = true,
                DepthWriteEnable = true,
                DepthCompareOp = CompareOp.LessOrEqual,
            };
            var s_BlendAttachment = new PipelineColorBlendAttachmentState
            {
                ColorWriteMask = ColorComponentFlags.RBit | ColorComponentFlags.GBit |
                                 ColorComponentFlags.BBit | ColorComponentFlags.ABit,
            };
            var s_ColorBlend = new PipelineColorBlendStateCreateInfo
            {
                SType = StructureType.PipelineColorBlendStateCreateInfo,
                AttachmentCount = 1,
                PAttachments = &s_BlendAttachment,
            };

            var s_CreateInfo = new GraphicsPipelineCreateInfo
            {
                SType = StructureType.GraphicsPipelineCreateInfo,
                StageCount = 2,
                PStages = s_Stages,
                PVertexInputState = &s_VertexInput,
                PInputAssemblyState = &s_InputAssembly,
                PViewportState = &s_ViewportState,
                PRasterizationState = &s_Rasterization,
                PMultisampleState = &s_Multisample,
                PDepthStencilState = &s_DepthStencil,
                PColorBlendState = &s_ColorBlend,
                PDynamicState = &s_DynamicState,
                Layout = m_PipelineLayout,
                RenderPass = m_Context.RenderPass,
                Subpass = 0,
            };
            m_Context.Api.CreateGraphicsPipelines(m_Context.Device, default, 1, in s_CreateInfo, null, out var s_Pipeline)
                .ThrowOnError();
            return s_Pipeline;
        }
        finally
        {
            SilkMarshal.Free((nint)s_EntryPoint);
        }
    }

    #endregion

    /// <summary>
    /// A mesh's vertex and index buffers. Kept in host-visible memory for simplicity; large static meshes
    /// would move to device-local memory through a staging upload.
    /// </summary>
    private sealed class GpuMesh
    {
        private readonly VulkanContext m_Context;
        private readonly Buffer m_VertexBuffer;
        private readonly DeviceMemory m_VertexMemory;
        private readonly Buffer m_IndexBuffer;
        private readonly DeviceMemory m_IndexMemory;
        private readonly uint m_IndexCount;

        public GpuMesh(VulkanContext p_Context, Mesh p_Mesh)
        {
            m_Context = p_Context;
            (m_VertexBuffer, m_VertexMemory) = CreateBuffer<Vertex>(p_Mesh.Vertices, BufferUsageFlags.VertexBufferBit);
            (m_IndexBuffer, m_IndexMemory) = CreateBuffer<uint>(p_Mesh.Indices, BufferUsageFlags.IndexBufferBit);
            m_IndexCount = (uint)p_Mesh.Indices.Length;
        }

        public void Draw(CommandBuffer p_CommandBuffer)
        {
            var s_Api = m_Context.Api;
            ulong s_Offset = 0;
            var s_VertexBuffer = m_VertexBuffer;
            s_Api.CmdBindVertexBuffers(p_CommandBuffer, 0, 1, &s_VertexBuffer, &s_Offset);
            s_Api.CmdBindIndexBuffer(p_CommandBuffer, m_IndexBuffer, 0, IndexType.Uint32);
            s_Api.CmdDrawIndexed(p_CommandBuffer, m_IndexCount, 1, 0, 0, 0);
        }

        private (Buffer, DeviceMemory) CreateBuffer<T>(ReadOnlySpan<T> p_Data, BufferUsageFlags p_Usage) where T : unmanaged
        {
            var s_Api = m_Context.Api;
            var s_Size = (ulong)(p_Data.Length * sizeof(T));

            var s_CreateInfo = new BufferCreateInfo
            {
                SType = StructureType.BufferCreateInfo,
                Size = s_Size,
                Usage = p_Usage,
                SharingMode = SharingMode.Exclusive,
            };
            s_Api.CreateBuffer(m_Context.Device, in s_CreateInfo, null, out var s_Buffer).ThrowOnError();

            s_Api.GetBufferMemoryRequirements(m_Context.Device, s_Buffer, out var s_Requirements);
            var s_AllocateInfo = new MemoryAllocateInfo
            {
                SType = StructureType.MemoryAllocateInfo,
                AllocationSize = s_Requirements.Size,
                MemoryTypeIndex = m_Context.FindMemoryType(s_Requirements.MemoryTypeBits,
                    MemoryPropertyFlags.HostVisibleBit | MemoryPropertyFlags.HostCoherentBit),
            };
            s_Api.AllocateMemory(m_Context.Device, in s_AllocateInfo, null, out var s_Memory).ThrowOnError();
            s_Api.BindBufferMemory(m_Context.Device, s_Buffer, s_Memory, 0).ThrowOnError();

            void* s_Mapped;
            s_Api.MapMemory(m_Context.Device, s_Memory, 0, s_Size, 0, &s_Mapped).ThrowOnError();
            p_Data.CopyTo(new Span<T>(s_Mapped, p_Data.Length));
            s_Api.UnmapMemory(m_Context.Device, s_Memory);

            return (s_Buffer, s_Memory);
        }
    }
}
