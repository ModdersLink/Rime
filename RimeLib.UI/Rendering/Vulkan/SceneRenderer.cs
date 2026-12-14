using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using RimeLib.Editor.Engine;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;
using Buffer = Silk.NET.Vulkan.Buffer;

namespace RimeLib.UI.Rendering.Vulkan;

// Inside the namespace so it wins over the RimeLib.Mesh namespace, which name lookup reaches first.
using Mesh = RimeLib.Editor.Engine.Mesh;

/// <summary>
/// How a viewport looks: its background, the colour and width (in pixels) of the selection outline, and
/// how meshes are drawn.
/// </summary>
public readonly record struct RenderSettings(Vector3 ClearColor, Vector4 OutlineColor, int OutlineWidth, RenderMode Mode = RenderMode.Unlit);

/// <summary>
/// Draws a <see cref="Scene"/> as seen by a <see cref="Camera"/>, outlining the objects of a
/// <see cref="Selection"/> and drawing overlay meshes (the gizmo) on top. One renderer serves every viewport: it owns the pipelines and the GPU copies of
/// meshes, which it uploads on first use. A frame runs the three <see cref="ViewportPasses"/>.
/// </summary>
public sealed unsafe class SceneRenderer
{
    private static readonly Dictionary<VulkanContext, SceneRenderer> s_Renderers = [];

    private const int c_UploadsPerFrame = 32;

    private readonly VulkanContext m_Context;
    private readonly PipelineLayout m_MeshLayout;
    private readonly PipelineLayout m_SceneLayout;
    private readonly MaterialDescriptors m_Descriptors;
    private readonly GpuTexture m_DefaultDiffuse;
    private readonly GpuTexture m_DefaultNormal;
    private readonly DescriptorSet m_DefaultSet;
    private readonly PipelineLayout m_OutlineLayout;
    private readonly Pipeline m_TrianglePipeline;
    private readonly Pipeline m_LinePipeline;
    private readonly Pipeline m_BlendedTrianglePipeline;
    private readonly Pipeline m_BlendedLinePipeline;
    private readonly Pipeline m_MaskPipeline;
    private readonly Pipeline m_OutlinePipeline;
    private readonly Pipeline m_OverlayPipeline;

    // Meshes are uploaded on first use and freed once no frame has drawn them for a while (see Evict).
    private readonly Dictionary<Mesh, GpuMesh> m_Meshes = [];
    private long m_RenderCount;

    // Textures are uploaded once loaded and first drawn, and freed like meshes; a material's set follows its textures.
    private readonly Dictionary<MeshTexture, GpuTexture> m_Textures = [];
    private readonly HashSet<MeshTexture> m_FailedTextures = [];
    private readonly Dictionary<MeshMaterial, GpuMaterial> m_Materials = [];
    private readonly List<MeshTexture> m_ToUpload = [];

    // Scratch lists reused by every frame.
    private readonly Dictionary<Mesh, List<SceneObject>> m_Opaque = [];
    private readonly List<(SceneObject Object, float Depth)> m_Blended = [];
    private readonly List<SceneObject> m_Selected = [];
    private InstanceData[] m_Instances = new InstanceData[256];

    private SceneRenderer(VulkanContext p_Context)
    {
        m_Context = p_Context;
        var s_Passes = p_Context.Passes;

        m_MeshLayout = CreatePipelineLayout((uint)sizeof(MeshConstants), ShaderStageFlags.VertexBit, null);
        var s_MaskLayout = s_Passes.MaskLayout;
        m_OutlineLayout = CreatePipelineLayout((uint)sizeof(OutlineConstants), ShaderStageFlags.FragmentBit, &s_MaskLayout);

        m_Descriptors = new MaterialDescriptors(p_Context);
        var s_MaterialLayout = m_Descriptors.Layout;
        m_SceneLayout = CreatePipelineLayout((uint)sizeof(SceneConstants), ShaderStageFlags.VertexBit | ShaderStageFlags.FragmentBit, &s_MaterialLayout);

        // What a material without a diffuse or normal map samples (the shader ignores them by its flags).
        var s_Defaults = GpuTexture.Upload(p_Context,
        [
            new MeshTextureImage(MeshTextureFormat.Rgba8, 1, 1, [[255, 255, 255, 255]]),
            new MeshTextureImage(MeshTextureFormat.Rgba8, 1, 1, [[128, 128, 255, 255]]),
        ]);
        m_DefaultDiffuse = s_Defaults[0].Texture ?? throw new InvalidOperationException($"The default texture couldn't be created: {s_Defaults[0].Error}");
        m_DefaultNormal = s_Defaults[1].Texture ?? throw new InvalidOperationException($"The default texture couldn't be created: {s_Defaults[1].Error}");
        m_DefaultSet = m_Descriptors.Create(m_DefaultDiffuse.View, m_DefaultNormal.View);

        var s_MeshVertex = CreateShaderModule("mesh.vert.spv");
        var s_InstancedVertex = CreateShaderModule("scene.vert.spv");
        var s_MeshFragment = CreateShaderModule("mesh.frag.spv");
        var s_SceneFragment = CreateShaderModule("scene.frag.spv");
        var s_MaskFragment = CreateShaderModule("mask.frag.spv");
        var s_FullscreenVertex = CreateShaderModule("fullscreen.vert.spv");
        var s_OutlineFragment = CreateShaderModule("outline.frag.spv");

        // Scene objects are drawn instanced (one draw per mesh); the push constants are the view-projection and view.
        m_TrianglePipeline = CreatePipeline(new PipelineDescription(s_InstancedVertex, s_SceneFragment, m_SceneLayout, s_Passes.Scene)
        {
            Topology = PrimitiveTopology.TriangleList,
            UsesVertices = true,
            UsesInstances = true,
            UsesDepth = true,
        });
        m_LinePipeline = CreatePipeline(new PipelineDescription(s_InstancedVertex, s_SceneFragment, m_SceneLayout, s_Passes.Scene)
        {
            Topology = PrimitiveTopology.LineList,
            UsesVertices = true,
            UsesInstances = true,
            UsesDepth = true,
        });

        // Partly transparent objects: blended over the opaque ones, depth-tested but not written, so they hide nothing.
        m_BlendedTrianglePipeline = CreatePipeline(new PipelineDescription(s_InstancedVertex, s_SceneFragment, m_SceneLayout, s_Passes.Scene)
        {
            Topology = PrimitiveTopology.TriangleList,
            UsesVertices = true,
            UsesInstances = true,
            UsesDepth = true,
            IsBlended = true,
        });
        m_BlendedLinePipeline = CreatePipeline(new PipelineDescription(s_InstancedVertex, s_SceneFragment, m_SceneLayout, s_Passes.Scene)
        {
            Topology = PrimitiveTopology.LineList,
            UsesVertices = true,
            UsesInstances = true,
            UsesDepth = true,
            IsBlended = true,
        });

        // No depth test: the whole silhouette is outlined, also where other objects hide it.
        m_MaskPipeline = CreatePipeline(new PipelineDescription(s_InstancedVertex, s_MaskFragment, m_SceneLayout, s_Passes.Mask)
        {
            Topology = PrimitiveTopology.TriangleList,
            UsesVertices = true,
            UsesInstances = true,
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

        foreach (var s_Module in (ReadOnlySpan<ShaderModule>)[s_MeshVertex, s_InstancedVertex, s_MeshFragment, s_SceneFragment, s_MaskFragment, s_FullscreenVertex, s_OutlineFragment])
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
    /// <paramref name="p_Overlay"/> over it. True when textures are still waiting to be uploaded: draw again soon.
    /// </summary>
    public bool Render(CommandBuffer p_CommandBuffer, RenderTarget p_Target, Scene p_Scene, Selection p_Selection,
        Camera p_Camera, RenderSettings p_Settings, IReadOnlyList<MeshInstance> p_Overlay)
    {
        var s_Passes = m_Context.Passes;
        var s_View = p_Camera.View;
        var s_ViewProjection = s_View * p_Camera.GetProjection((float)p_Target.Width / p_Target.Height);

        ++m_RenderCount;
        Gather(p_Scene, p_Selection, s_View);
        var s_Instances = p_Target.Instances;
        var s_Mode = p_Settings.Mode is RenderMode.Flat or RenderMode.Textured ? p_Settings.Mode : RenderMode.Unlit;
        var s_Textured = s_Mode != RenderMode.Unlit;
        var s_Constants = new SceneConstants(s_ViewProjection, new Vector4(p_Camera.Forward, 0), (uint)s_Mode, 0);
        var s_MorePending = s_Textured && UploadTextures();

        // 1. The scene: opaque objects instanced per mesh, then the blended ones back to front.
        var s_Clear = p_Settings.ClearColor;
        BeginPass(p_CommandBuffer, s_Passes.Scene, p_Target.Scene, p_Target,
            new ClearValue(new ClearColorValue(s_Clear.X, s_Clear.Y, s_Clear.Z, 1f)),
            new ClearValue(depthStencil: new ClearDepthStencilValue(0f, 0)));

        var s_Count = 0;
        var s_Draws = new List<(Mesh Mesh, Pipeline Pipeline, int First, int Count)>();
        foreach (var (s_Mesh, s_Objects) in m_Opaque)
        {
            s_Draws.Add((s_Mesh, s_Mesh.Topology == MeshTopology.Lines ? m_LinePipeline : m_TrianglePipeline, s_Count, s_Objects.Count));
            foreach (var s_Object in s_Objects)
                AddInstance(ref s_Count, s_Object);
        }

        foreach (var (s_Object, _) in m_Blended)
        {
            s_Draws.Add((s_Object.Mesh, s_Object.Mesh.Topology == MeshTopology.Lines ? m_BlendedLinePipeline : m_BlendedTrianglePipeline, s_Count, 1));
            AddInstance(ref s_Count, s_Object);
        }

        var s_MaskFirst = s_Count;
        foreach (var s_Object in m_Selected)
            AddInstance(ref s_Count, s_Object);

        s_Instances.Write(m_Instances.AsSpan(0, s_Count));

        foreach (var s_Draw in s_Draws)
            DrawScene(p_CommandBuffer, s_Draw.Pipeline, s_Draw.Mesh, s_Instances, s_Draw.First, s_Draw.Count, s_Constants, s_Textured);

        m_Context.Api.CmdEndRenderPass(p_CommandBuffer);

        // 2. The selected objects into the mask (cleared to "nothing selected").
        BeginPass(p_CommandBuffer, s_Passes.Mask, p_Target.Mask, p_Target, new ClearValue(new ClearColorValue(0f, 0f, 0f, 0f)));

        for (var i = 0; i < m_Selected.Count; ++i)
            DrawInstances(p_CommandBuffer, m_MaskPipeline, m_Selected[i].Mesh, s_Instances, s_MaskFirst + i, 1, s_Constants);

        m_Context.Api.CmdEndRenderPass(p_CommandBuffer);

        // 3. The overlay: the outline around the mask, then the gizmo, over the scene.
        BeginPass(p_CommandBuffer, s_Passes.Outline, p_Target.Outline, p_Target,
            default, new ClearValue(depthStencil: new ClearDepthStencilValue(0f, 0)));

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

        if (m_RenderCount % c_EvictEvery == 0)
            Evict();
        return s_MorePending;
    }

    /// <summary>
    /// Uploads textures the frame's materials need that have loaded, a few per frame; asks the others to load.
    /// True when some are left for later frames.
    /// </summary>
    private bool UploadTextures()
    {
        m_ToUpload.Clear();
        var s_Seen = new HashSet<MeshTexture>();
        var s_More = false;

        void Want(MeshTexture? p_Texture)
        {
            if (p_Texture is null || m_Textures.ContainsKey(p_Texture) || m_FailedTextures.Contains(p_Texture) || !s_Seen.Add(p_Texture))
                return;

            if (p_Texture.State == MeshTextureState.NotLoaded)
                p_Texture.RequestLoad();
            else if (p_Texture.State == MeshTextureState.Loaded && p_Texture.Image is not null)
            {
                if (m_ToUpload.Count < c_UploadsPerFrame)
                    m_ToUpload.Add(p_Texture);
                else
                    s_More = true;
            }
            else if (p_Texture.State == MeshTextureState.Failed)
                m_FailedTextures.Add(p_Texture);
        }

        foreach (var s_Mesh in m_Opaque.Keys.Concat(m_Blended.Select(p_B => p_B.Object.Mesh)))
        {
            foreach (var s_Part in s_Mesh.Parts)
            {
                Want(s_Part.Material?.Diffuse);
                Want(s_Part.Material?.Normal);
            }
        }

        if (m_ToUpload.Count == 0)
            return s_More;

        var s_Uploaded = GpuTexture.Upload(m_Context, m_ToUpload.Select(p_T => p_T.Image!).ToList());
        for (var i = 0; i < m_ToUpload.Count; ++i)
        {
            if (s_Uploaded[i].Texture is { } s_Gpu)
            {
                s_Gpu.LastUsed = m_RenderCount;
                m_Textures[m_ToUpload[i]] = s_Gpu;
                // The GPU has it now; read again from the game if it's ever freed.
                m_ToUpload[i].Unload();
            }
            else
            {
                m_FailedTextures.Add(m_ToUpload[i]);
                m_ToUpload[i].Fail(s_Uploaded[i].Error ?? "The GPU upload failed.");
            }
        }

        return s_More;
    }

    /// <summary>The material's descriptor set and shader flags, made again when one of its textures arrives.</summary>
    private (DescriptorSet Set, uint Flags) MaterialOf(MeshMaterial? p_Material)
    {
        if (p_Material is null)
            return (m_DefaultSet, 0);

        var s_Diffuse = GpuOf(p_Material.Diffuse);
        var s_Normal = GpuOf(p_Material.Normal);
        if (!m_Materials.TryGetValue(p_Material, out var s_Gpu) || s_Gpu.Diffuse != s_Diffuse || s_Gpu.Normal != s_Normal)
        {
            var s_Set = s_Diffuse is null && s_Normal is null
                ? m_DefaultSet
                : m_Descriptors.Create((s_Diffuse ?? m_DefaultDiffuse).View, (s_Normal ?? m_DefaultNormal).View);
            var s_Flags = (s_Diffuse is null ? 0u : 1u) | (s_Normal is null ? 0u : 2u)
                          | (s_Diffuse is not null && p_Material.Diffuse!.HasAlpha ? 4u : 0u)
                          | (s_Normal is not null && p_Material.Normal!.NormalEncoding == NormalEncoding.AlphaGreen ? 8u : 0u);
            m_Materials[p_Material] = s_Gpu = new GpuMaterial(s_Set, s_Flags, s_Diffuse, s_Normal);
        }

        return (s_Gpu.Set, s_Gpu.Flags);
    }

    private GpuTexture? GpuOf(MeshTexture? p_Texture)
    {
        if (p_Texture is null || !m_Textures.TryGetValue(p_Texture, out var s_Gpu))
            return null;
        s_Gpu.LastUsed = m_RenderCount;
        return s_Gpu;
    }

    /// <summary>A material on the GPU: its set, its shader flags, and the textures the set shows.</summary>
    private sealed record GpuMaterial(DescriptorSet Set, uint Flags, GpuTexture? Diffuse, GpuTexture? Normal);

    /// <summary>
    /// Sorts the scene's drawable objects: opaque ones by mesh, blended ones back to front, and the
    /// selected ones for the mask. Hidden, fully transparent and empty objects are left out.
    /// </summary>
    private void Gather(Scene p_Scene, Selection p_Selection, Matrix4x4 p_View)
    {
        foreach (var s_List in m_Opaque.Values)
            s_List.Clear();
        m_Blended.Clear();
        m_Selected.Clear();

        foreach (var s_Object in p_Scene.Objects)
        {
            if (!s_Object.IsVisible || s_Object.Opacity <= 0 || s_Object.Mesh.Indices.Length == 0)
                continue;

            if (s_Object.Opacity < 1)
            {
                // View space looks down -Z: the most negative Z is the furthest away, drawn first.
                m_Blended.Add((s_Object, Vector3.Transform(s_Object.Bounds.Center, p_View).Z));
            }
            else
            {
                if (!m_Opaque.TryGetValue(s_Object.Mesh, out var s_List))
                    m_Opaque[s_Object.Mesh] = s_List = [];
                s_List.Add(s_Object);
            }

            if (s_Object.Mesh.Topology == MeshTopology.Triangles && p_Selection.Contains(s_Object))
                m_Selected.Add(s_Object);
        }

        m_Blended.Sort((p_A, p_B) => p_A.Depth.CompareTo(p_B.Depth));

        // Forget meshes no longer in the scene, so the lists don't keep them alive.
        foreach (var s_Mesh in m_Opaque.Where(p_Pair => p_Pair.Value.Count == 0).Select(p_Pair => p_Pair.Key).ToList())
            m_Opaque.Remove(s_Mesh);
    }

    private void AddInstance(ref int p_Count, SceneObject p_Object)
    {
        if (p_Count == m_Instances.Length)
            Array.Resize(ref m_Instances, m_Instances.Length * 2);
        m_Instances[p_Count++] = new InstanceData(p_Object.Transform, new Vector4(p_Object.Opacity, 0, 0, 0));
    }

    /// <summary>
    /// Draws instances of a scene mesh: whole, or (in a textured mode) part by part, each with its material.
    /// </summary>
    private void DrawScene(CommandBuffer p_CommandBuffer, Pipeline p_Pipeline, Mesh p_Mesh, InstanceBuffer p_Instances,
        int p_First, int p_Count, SceneConstants p_Constants, bool p_Textured)
    {
        if (p_Mesh.Indices.Length == 0 || p_Count == 0)
            return;

        var s_Mesh = Upload(p_Mesh);
        var s_Api = m_Context.Api;
        s_Api.CmdBindPipeline(p_CommandBuffer, PipelineBindPoint.Graphics, p_Pipeline);

        if (!p_Textured || !p_Mesh.HasMaterials)
        {
            var s_Set = m_DefaultSet;
            s_Api.CmdBindDescriptorSets(p_CommandBuffer, PipelineBindPoint.Graphics, m_SceneLayout, 0, 1, &s_Set, 0, null);
            Push(p_CommandBuffer, p_Constants);
            s_Mesh.Draw(p_CommandBuffer, p_Instances.Buffer, (uint)p_First, (uint)p_Count);
            return;
        }

        foreach (var s_Part in p_Mesh.Parts)
        {
            var (s_Set, s_Flags) = MaterialOf(s_Part.Material);
            s_Api.CmdBindDescriptorSets(p_CommandBuffer, PipelineBindPoint.Graphics, m_SceneLayout, 0, 1, &s_Set, 0, null);
            Push(p_CommandBuffer, p_Constants with { Material = s_Flags });
            s_Mesh.Draw(p_CommandBuffer, p_Instances.Buffer, (uint)p_First, (uint)p_Count, (uint)s_Part.FirstIndex, (uint)s_Part.IndexCount);
        }
    }

    /// <summary>Draws instances into the selection mask (no material: the mask shader writes 1).</summary>
    private void DrawInstances(CommandBuffer p_CommandBuffer, Pipeline p_Pipeline, Mesh p_Mesh, InstanceBuffer p_Instances,
        int p_First, int p_Count, SceneConstants p_Constants)
    {
        if (p_Mesh.Indices.Length == 0 || p_Count == 0)
            return;

        var s_Mesh = Upload(p_Mesh);
        m_Context.Api.CmdBindPipeline(p_CommandBuffer, PipelineBindPoint.Graphics, p_Pipeline);
        Push(p_CommandBuffer, p_Constants);
        s_Mesh.Draw(p_CommandBuffer, p_Instances.Buffer, (uint)p_First, (uint)p_Count);
    }

    private void Push(CommandBuffer p_CommandBuffer, SceneConstants p_Constants) =>
        m_Context.Api.CmdPushConstants(p_CommandBuffer, m_SceneLayout, ShaderStageFlags.VertexBit | ShaderStageFlags.FragmentBit, 0,
            (uint)sizeof(SceneConstants), &p_Constants);

    private GpuMesh Upload(Mesh p_Mesh)
    {
        if (!m_Meshes.TryGetValue(p_Mesh, out var s_Mesh))
            m_Meshes[p_Mesh] = s_Mesh = new GpuMesh(m_Context, p_Mesh);
        s_Mesh.LastUsed = m_RenderCount;
        return s_Mesh;
    }

    private const int c_EvictEvery = 256;
    private const int c_EvictAfter = 1024;

    /// <summary>
    /// Frees the GPU copies of meshes no render has used in the last <see cref="c_EvictAfter"/> renders
    /// (e.g. those of a level that was closed). Waits for the device first, as an older frame may still read them.
    /// </summary>
    private void Evict()
    {
        var s_Stale = m_Meshes.Where(p_Pair => p_Pair.Value.LastUsed < m_RenderCount - c_EvictAfter).ToList();
        var s_StaleTextures = m_Textures.Where(p_Pair => p_Pair.Value.LastUsed < m_RenderCount - c_EvictAfter).ToList();
        if (s_Stale.Count == 0 && s_StaleTextures.Count == 0)
            return;

        m_Context.Api.DeviceWaitIdle(m_Context.Device);
        foreach (var (s_Mesh, s_Gpu) in s_Stale)
        {
            s_Gpu.Destroy();
            m_Meshes.Remove(s_Mesh);
        }

        if (s_StaleTextures.Count == 0)
            return;

        // Materials showing a freed texture are made again when next drawn (their old sets are dropped).
        var s_Freed = s_StaleTextures.Select(p_Pair => p_Pair.Value).ToHashSet();
        foreach (var s_Material in m_Materials.Where(p_Pair => s_Freed.Contains(p_Pair.Value.Diffuse!) || s_Freed.Contains(p_Pair.Value.Normal!)).Select(p_Pair => p_Pair.Key).ToList())
            m_Materials.Remove(s_Material);
        foreach (var (s_Texture, s_Gpu) in s_StaleTextures)
        {
            s_Gpu.Destroy();
            m_Textures.Remove(s_Texture);
        }

        // Forget failures of textures no longer drawn, so a level opened again can try them again.
        m_FailedTextures.Clear();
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

        var s_Mesh = Upload(p_Mesh);
        var s_Api = m_Context.Api;
        s_Api.CmdBindPipeline(p_CommandBuffer, PipelineBindPoint.Graphics, p_Pipeline);

        var s_Constants = new MeshConstants(p_Transform * p_ViewProjection, p_Transform * p_View);
        s_Api.CmdPushConstants(p_CommandBuffer, m_MeshLayout, ShaderStageFlags.VertexBit, 0,
            (uint)sizeof(MeshConstants), &s_Constants);

        s_Mesh.Draw(p_CommandBuffer, null, 0, 1);
    }

    /// <summary>Per-draw data of an overlay mesh, laid out as in mesh.vert (model-view-projection, model-view).</summary>
    private readonly record struct MeshConstants(Matrix4x4 First, Matrix4x4 Second);

    /// <summary>
    /// Per-draw data of scene meshes, laid out as in scene.vert and scene.frag: view-projection, the camera's
    /// direction, the render mode and the material's flags.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    private readonly record struct SceneConstants(Matrix4x4 ViewProjection, Vector4 CameraForward, uint Mode, uint Material)
    {
        private readonly uint m_Padding0;
        private readonly uint m_Padding1;
    }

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

        /// <summary>Also reads <see cref="InstanceData"/> per instance, from a second buffer.</summary>
        public bool UsesInstances { get; init; }

        public bool UsesDepth { get; init; }

        /// <summary>Alpha-blended, with depth tested but not written.</summary>
        public bool IsBlended { get; init; }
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

            var s_Bindings = stackalloc VertexInputBindingDescription[]
            {
                new(0, (uint)sizeof(Vertex), VertexInputRate.Vertex),
                new(1, (uint)sizeof(InstanceData), VertexInputRate.Instance),
            };
            var s_Attributes = stackalloc VertexInputAttributeDescription[]
            {
                new(0, 0, Format.R32G32B32Sfloat, 0),
                new(1, 0, Format.R32G32B32Sfloat, 12),
                new(2, 0, Format.R32G32B32Sfloat, 24),
                new(3, 1, Format.R32G32B32A32Sfloat, 0),
                new(4, 1, Format.R32G32B32A32Sfloat, 16),
                new(5, 1, Format.R32G32B32A32Sfloat, 32),
                new(6, 1, Format.R32G32B32A32Sfloat, 48),
                new(7, 1, Format.R32G32B32A32Sfloat, 64),
                new(8, 0, Format.R32G32Sfloat, 36),
            };
            var s_VertexInput = new PipelineVertexInputStateCreateInfo
            {
                SType = StructureType.PipelineVertexInputStateCreateInfo,
                VertexBindingDescriptionCount = p_Description.UsesInstances ? 2u : p_Description.UsesVertices ? 1u : 0u,
                PVertexBindingDescriptions = s_Bindings,
                VertexAttributeDescriptionCount = p_Description.UsesInstances ? 9u : p_Description.UsesVertices ? 3u : 0u,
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
                DepthWriteEnable = p_Description.UsesDepth && !p_Description.IsBlended,
                // Reversed-Z (see Camera.GetProjection): nearer is greater, and depth is cleared to 0.
                DepthCompareOp = CompareOp.GreaterOrEqual,
            };
            // Blending keeps the target's alpha (opaque), so the composited viewport doesn't turn see-through.
            var s_BlendAttachment = new PipelineColorBlendAttachmentState
            {
                ColorWriteMask = ColorComponentFlags.RBit | ColorComponentFlags.GBit |
                                 ColorComponentFlags.BBit | ColorComponentFlags.ABit,
                BlendEnable = p_Description.IsBlended,
                SrcColorBlendFactor = BlendFactor.SrcAlpha,
                DstColorBlendFactor = BlendFactor.OneMinusSrcAlpha,
                ColorBlendOp = BlendOp.Add,
                SrcAlphaBlendFactor = BlendFactor.Zero,
                DstAlphaBlendFactor = BlendFactor.One,
                AlphaBlendOp = BlendOp.Add,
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

        /// <summary>The render count at which a frame last drew it.</summary>
        public long LastUsed { get; set; }

        /// <summary>
        /// Draws <paramref name="p_Count"/> instances from <paramref name="p_Instances"/> (binding 1), or once without;
        /// all of the indices, or <paramref name="p_IndexCount"/> from <paramref name="p_FirstIndex"/>.
        /// </summary>
        public void Draw(CommandBuffer p_CommandBuffer, Buffer? p_Instances, uint p_First, uint p_Count, uint p_FirstIndex = 0, uint? p_IndexCount = null)
        {
            var s_Api = m_Context.Api;
            ulong s_Offset = 0;
            var s_VertexBuffer = m_VertexBuffer;
            s_Api.CmdBindVertexBuffers(p_CommandBuffer, 0, 1, &s_VertexBuffer, &s_Offset);
            if (p_Instances is { } s_Instances)
                s_Api.CmdBindVertexBuffers(p_CommandBuffer, 1, 1, &s_Instances, &s_Offset);
            s_Api.CmdBindIndexBuffer(p_CommandBuffer, m_IndexBuffer, 0, IndexType.Uint32);
            s_Api.CmdDrawIndexed(p_CommandBuffer, p_IndexCount ?? m_IndexCount, p_Count, p_FirstIndex, 0, p_First);
        }

        public void Destroy()
        {
            var s_Api = m_Context.Api;
            s_Api.DestroyBuffer(m_Context.Device, m_VertexBuffer, null);
            s_Api.FreeMemory(m_Context.Device, m_VertexMemory, null);
            s_Api.DestroyBuffer(m_Context.Device, m_IndexBuffer, null);
            s_Api.FreeMemory(m_Context.Device, m_IndexMemory, null);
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
