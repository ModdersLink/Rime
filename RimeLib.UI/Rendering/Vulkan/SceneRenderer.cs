using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using RimeLib.Editor.Engine;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;
using Buffer = Silk.NET.Vulkan.Buffer;

namespace RimeLib.UI.Rendering.Vulkan;

// Inside the namespace so it wins over the RimeLib.Mesh namespace, which name lookup reaches first.
using Mesh = RimeLib.Editor.Engine.Mesh;

/// <summary>
/// How a viewport looks: its background, and the colour and width (in pixels) of the selection outline.
/// </summary>
public readonly record struct RenderSettings(Vector3 ClearColor, Vector4 OutlineColor, int OutlineWidth);

/// <summary>
/// Draws a <see cref="Scene"/> as seen by a <see cref="Camera"/>, outlining the objects of a
/// <see cref="Selection"/> and drawing overlay meshes (the gizmo) on top. One renderer serves every viewport: it owns the pipelines and the GPU copies of
/// meshes, which it uploads on first use. A frame runs the three <see cref="ViewportPasses"/>.
/// </summary>
public sealed unsafe class SceneRenderer
{
    private static readonly Dictionary<VulkanContext, SceneRenderer> s_Renderers = [];

    private readonly VulkanContext m_Context;
    private readonly PipelineLayout m_MeshLayout;
    private readonly PipelineLayout m_OutlineLayout;
    private readonly Pipeline m_TrianglePipeline;
    private readonly Pipeline m_LinePipeline;
    private readonly Pipeline m_MaskPipeline;
    private readonly Pipeline m_OutlinePipeline;
    private readonly Pipeline m_OverlayPipeline;

    // Meshes stay uploaded for the renderer's lifetime. Add eviction once scenes load and unload assets.
    private readonly Dictionary<Mesh, GpuMesh> m_Meshes = [];

    private SceneRenderer(VulkanContext p_Context)
    {
        m_Context = p_Context;
        var s_Passes = p_Context.Passes;

        m_MeshLayout = CreatePipelineLayout((uint)sizeof(MeshConstants), ShaderStageFlags.VertexBit, null);
        var s_MaskLayout = s_Passes.MaskLayout;
        m_OutlineLayout = CreatePipelineLayout((uint)sizeof(OutlineConstants), ShaderStageFlags.FragmentBit, &s_MaskLayout);

        var s_MeshVertex = CreateShaderModule("mesh.vert.spv");
        var s_MeshFragment = CreateShaderModule("mesh.frag.spv");
        var s_MaskFragment = CreateShaderModule("mask.frag.spv");
        var s_FullscreenVertex = CreateShaderModule("fullscreen.vert.spv");
        var s_OutlineFragment = CreateShaderModule("outline.frag.spv");

        m_TrianglePipeline = CreatePipeline(new PipelineDescription(s_MeshVertex, s_MeshFragment, m_MeshLayout, s_Passes.Scene)
        {
            Topology = PrimitiveTopology.TriangleList,
            UsesVertices = true,
            UsesDepth = true,
        });
        m_LinePipeline = CreatePipeline(new PipelineDescription(s_MeshVertex, s_MeshFragment, m_MeshLayout, s_Passes.Scene)
        {
            Topology = PrimitiveTopology.LineList,
            UsesVertices = true,
            UsesDepth = true,
        });

        // No depth test: the whole silhouette is outlined, also where other objects hide it.
        m_MaskPipeline = CreatePipeline(new PipelineDescription(s_MeshVertex, s_MaskFragment, m_MeshLayout, s_Passes.Mask)
        {
            Topology = PrimitiveTopology.TriangleList,
            UsesVertices = true,
        });
        m_OutlinePipeline = CreatePipeline(new PipelineDescription(s_FullscreenVertex, s_OutlineFragment, m_OutlineLayout, s_Passes.Outline)
        {
            Topology = PrimitiveTopology.TriangleList,
        });
        m_OverlayPipeline = CreatePipeline(new PipelineDescription(s_MeshVertex, s_MeshFragment, m_MeshLayout, s_Passes.Outline)
        {
            Topology = PrimitiveTopology.TriangleList,
            UsesVertices = true,
            UsesDepth = true,
        });

        foreach (var s_Module in (ReadOnlySpan<ShaderModule>)[s_MeshVertex, s_MeshFragment, s_MaskFragment, s_FullscreenVertex, s_OutlineFragment])
            p_Context.Api.DestroyShaderModule(p_Context.Device, s_Module, null);
    }

    public static SceneRenderer Get(VulkanContext p_Context)
    {
        if (!s_Renderers.TryGetValue(p_Context, out var s_Renderer))
            s_Renderers[p_Context] = s_Renderer = new SceneRenderer(p_Context);

        return s_Renderer;
    }

    /// <summary>
    /// Records the commands that draw <paramref name="p_Scene"/> into <paramref name="p_Target"/>, then
    /// <paramref name="p_Overlay"/> over it.
    /// </summary>
    public void Render(CommandBuffer p_CommandBuffer, RenderTarget p_Target, Scene p_Scene, Selection p_Selection,
        Camera p_Camera, RenderSettings p_Settings, IReadOnlyList<MeshInstance> p_Overlay)
    {
        var s_Passes = m_Context.Passes;
        var s_View = p_Camera.View;
        var s_ViewProjection = s_View * p_Camera.GetProjection((float)p_Target.Width / p_Target.Height);

        // 1. The scene.
        var s_Clear = p_Settings.ClearColor;
        BeginPass(p_CommandBuffer, s_Passes.Scene, p_Target.Scene, p_Target,
            new ClearValue(new ClearColorValue(s_Clear.X, s_Clear.Y, s_Clear.Z, 1f)),
            new ClearValue(depthStencil: new ClearDepthStencilValue(1f, 0)));

        foreach (var s_Object in p_Scene.Objects)
        {
            var s_Pipeline = s_Object.Mesh.Topology == MeshTopology.Lines ? m_LinePipeline : m_TrianglePipeline;
            DrawMesh(p_CommandBuffer, s_Pipeline, s_Object.Mesh, s_Object.Transform, s_View, s_ViewProjection);
        }

        m_Context.Api.CmdEndRenderPass(p_CommandBuffer);

        // 2. The selected objects into the mask (cleared to "nothing selected").
        BeginPass(p_CommandBuffer, s_Passes.Mask, p_Target.Mask, p_Target, new ClearValue(new ClearColorValue(0f, 0f, 0f, 0f)));

        foreach (var s_Object in p_Scene.Objects)
        {
            if (s_Object.Mesh.Topology == MeshTopology.Triangles && p_Selection.Contains(s_Object))
                DrawMesh(p_CommandBuffer, m_MaskPipeline, s_Object.Mesh, s_Object.Transform, s_View, s_ViewProjection);
        }

        m_Context.Api.CmdEndRenderPass(p_CommandBuffer);

        // 3. The overlay: the outline around the mask, then the gizmo, over the scene.
        BeginPass(p_CommandBuffer, s_Passes.Outline, p_Target.Outline, p_Target,
            default, new ClearValue(depthStencil: new ClearDepthStencilValue(1f, 0)));

        var s_Api = m_Context.Api;
        var s_MaskTexture = p_Target.MaskTexture;
        s_Api.CmdBindPipeline(p_CommandBuffer, PipelineBindPoint.Graphics, m_OutlinePipeline);
        s_Api.CmdBindDescriptorSets(p_CommandBuffer, PipelineBindPoint.Graphics, m_OutlineLayout, 0, 1, &s_MaskTexture, 0, null);
        var s_OutlineConstants = new OutlineConstants(p_Settings.OutlineColor, p_Settings.OutlineWidth);
        s_Api.CmdPushConstants(p_CommandBuffer, m_OutlineLayout, ShaderStageFlags.FragmentBit, 0,
            (uint)sizeof(OutlineConstants), &s_OutlineConstants);
        s_Api.CmdDraw(p_CommandBuffer, 3, 1, 0, 0);

        foreach (var s_Instance in p_Overlay)
            DrawMesh(p_CommandBuffer, m_OverlayPipeline, s_Instance.Mesh, s_Instance.Transform, s_View, s_ViewProjection);

        s_Api.CmdEndRenderPass(p_CommandBuffer);
    }

    private void BeginPass(CommandBuffer p_CommandBuffer, RenderPass p_Pass, Framebuffer p_Framebuffer, RenderTarget p_Target,
        params ReadOnlySpan<ClearValue> p_ClearValues)
    {
        var s_Api = m_Context.Api;
        var s_Area = new Rect2D(new Offset2D(0, 0), new Extent2D(p_Target.Width, p_Target.Height));

        fixed (ClearValue* s_ClearValues = p_ClearValues)
        {
            var s_BeginInfo = new RenderPassBeginInfo
            {
                SType = StructureType.RenderPassBeginInfo,
                RenderPass = p_Pass,
                Framebuffer = p_Framebuffer,
                RenderArea = s_Area,
                ClearValueCount = (uint)p_ClearValues.Length,
                PClearValues = s_ClearValues,
            };
            s_Api.CmdBeginRenderPass(p_CommandBuffer, in s_BeginInfo, SubpassContents.Inline);
        }

        var s_Viewport = new Viewport(0, 0, p_Target.Width, p_Target.Height, 0, 1);
        s_Api.CmdSetViewport(p_CommandBuffer, 0, 1, in s_Viewport);
        s_Api.CmdSetScissor(p_CommandBuffer, 0, 1, in s_Area);
    }

    private void DrawMesh(CommandBuffer p_CommandBuffer, Pipeline p_Pipeline, Mesh p_Mesh, Matrix4x4 p_Transform,
        Matrix4x4 p_View, Matrix4x4 p_ViewProjection)
    {
        if (p_Mesh.Indices.Length == 0)
            return;

        if (!m_Meshes.TryGetValue(p_Mesh, out var s_Mesh))
            m_Meshes[p_Mesh] = s_Mesh = new GpuMesh(m_Context, p_Mesh);

        var s_Api = m_Context.Api;
        s_Api.CmdBindPipeline(p_CommandBuffer, PipelineBindPoint.Graphics, p_Pipeline);

        var s_Constants = new MeshConstants(p_Transform * p_ViewProjection, p_Transform * p_View);
        s_Api.CmdPushConstants(p_CommandBuffer, m_MeshLayout, ShaderStageFlags.VertexBit, 0,
            (uint)sizeof(MeshConstants), &s_Constants);

        s_Mesh.Draw(p_CommandBuffer);
    }

    /// <summary>
    /// Per-draw data of a mesh, laid out as in mesh.vert.
    /// </summary>
    private readonly record struct MeshConstants(Matrix4x4 ModelViewProjection, Matrix4x4 ModelView);

    /// <summary>
    /// The outline's colour and width, laid out as in outline.frag.
    /// </summary>
    private readonly record struct OutlineConstants(Vector4 Color, int Width);

    #region Creation

    private PipelineLayout CreatePipelineLayout(uint p_ConstantsSize, ShaderStageFlags p_ConstantsStage,
        DescriptorSetLayout* p_SetLayout)
    {
        var s_Range = new PushConstantRange(p_ConstantsStage, 0, p_ConstantsSize);
        var s_CreateInfo = new PipelineLayoutCreateInfo
        {
            SType = StructureType.PipelineLayoutCreateInfo,
            SetLayoutCount = p_SetLayout is null ? 0u : 1u,
            PSetLayouts = p_SetLayout,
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

    /// <summary>
    /// What differs between the renderer's pipelines; everything else (no culling, opaque, dynamic viewport) is shared.
    /// </summary>
    private readonly record struct PipelineDescription(ShaderModule Vertex, ShaderModule Fragment, PipelineLayout Layout, RenderPass Pass)
    {
        public PrimitiveTopology Topology { get; init; }

        /// <summary>Reads <see cref="RimeLib.Editor.Engine.Vertex"/> data from a vertex buffer.</summary>
        public bool UsesVertices { get; init; }

        public bool UsesDepth { get; init; }
    }

    private Pipeline CreatePipeline(PipelineDescription p_Description)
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
                    Module = p_Description.Vertex,
                    PName = s_EntryPoint,
                },
                new()
                {
                    SType = StructureType.PipelineShaderStageCreateInfo,
                    Stage = ShaderStageFlags.FragmentBit,
                    Module = p_Description.Fragment,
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
                VertexBindingDescriptionCount = p_Description.UsesVertices ? 1u : 0u,
                PVertexBindingDescriptions = &s_Binding,
                VertexAttributeDescriptionCount = p_Description.UsesVertices ? 3u : 0u,
                PVertexAttributeDescriptions = s_Attributes,
            };

            var s_InputAssembly = new PipelineInputAssemblyStateCreateInfo
            {
                SType = StructureType.PipelineInputAssemblyStateCreateInfo,
                Topology = p_Description.Topology,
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
                DepthTestEnable = p_Description.UsesDepth,
                DepthWriteEnable = p_Description.UsesDepth,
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
                // Always given: passes with a depth buffer need it even for pipelines that ignore depth.
                PDepthStencilState = &s_DepthStencil,
                PColorBlendState = &s_ColorBlend,
                PDynamicState = &s_DynamicState,
                Layout = p_Description.Layout,
                RenderPass = p_Description.Pass,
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
