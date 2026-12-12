using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Rendering.Composition;
using RimeLib.UI.Rendering.Vulkan;
using Silk.NET.Vulkan;

namespace RimeLib.UI.Views.Viewports;

/// <summary>
/// A control whose content is rendered with Vulkan and handed to Avalonia's compositor without copies
/// (the approach of Avalonia's GpuInterop sample). Frames are drawn on demand: call
/// <see cref="RequestFrame"/> when something visible changes. Derived controls record their drawing
/// in <see cref="OnRender"/>.
/// </summary>
public abstract class VulkanControl : Control
{
    private Compositor? m_Compositor;
    private CompositionSurfaceVisual? m_Visual;
    private VulkanSwapchain? m_Swapchain;
    private string? m_Error;
    private bool m_IsFrameQueued;
    private int m_Generation;

    protected VulkanContext? Context { get; private set; }

    /// <summary>
    /// Schedules a frame for the next composition update. Several requests before then make one frame.
    /// </summary>
    public void RequestFrame()
    {
        if (m_IsFrameQueued || m_Compositor is null || m_Swapchain is null)
            return;

        m_IsFrameQueued = true;
        m_Compositor.RequestCompositionUpdate(RenderFrame);
    }

    /// <summary>
    /// Records the commands for one frame into <paramref name="p_Target"/>.
    /// </summary>
    protected abstract void OnRender(VulkanContext p_Context, CommandBuffer p_CommandBuffer, RenderTarget p_Target);

    /// <summary>
    /// Called before each frame is drawn, for per-frame updates such as continuous camera movement.
    /// Calling <see cref="RequestFrame"/> from here keeps frames coming.
    /// </summary>
    protected virtual void OnBeforeRender()
    {
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        InitializeAsync();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        // Docking moves controls between windows (and compositors), so everything is rebuilt on re-attach.
        m_Generation++;
        ElementComposition.SetElementChildVisual(this, null);
        _ = m_Swapchain?.DisposeAsync();
        m_Swapchain = null;
        m_Visual = null;
        m_Compositor = null;
        m_IsFrameQueued = false;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == BoundsProperty)
            RequestFrame();
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        // The Vulkan image is a child visual; this transparent fill only makes the control hit-testable.
        context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));

        if (m_Error is null)
            return;

        var s_Text = new FormattedText($"Viewport unavailable: {m_Error}", CultureInfo.CurrentUICulture,
            FlowDirection.LeftToRight, Typeface.Default, 12, Brushes.OrangeRed)
        {
            MaxTextWidth = System.Math.Max(Bounds.Width - 16, 1),
        };
        context.DrawText(s_Text, new Point(8, 8));
    }

    private async void InitializeAsync()
    {
        var s_Generation = m_Generation;
        try
        {
            if (ElementComposition.GetElementVisual(this) is not { } s_SelfVisual)
                return;

            var s_Compositor = s_SelfVisual.Compositor;
            var s_Interop = await s_Compositor.TryGetCompositionGpuInterop();
            if (s_Generation != m_Generation)
                return; // Detached while waiting.

            if (s_Interop is null)
            {
                ShowError("the UI renderer does not support GPU interop.");
                return;
            }

            if (VulkanContext.GetShared(s_Interop, out var s_Error) is not { } s_Context)
            {
                ShowError(s_Error ?? "Vulkan is not available.");
                return;
            }

            var s_Surface = s_Compositor.CreateDrawingSurface();
            m_Visual = s_Compositor.CreateSurfaceVisual();
            m_Visual.Surface = s_Surface;
            m_Visual.Size = new Vector(Bounds.Width, Bounds.Height);
            ElementComposition.SetElementChildVisual(this, m_Visual);

            Context = s_Context;
            m_Compositor = s_Compositor;
            m_Swapchain = new VulkanSwapchain(s_Context, s_Interop, s_Surface);
            ShowError(null);
            RequestFrame();
        }
        catch (Exception s_Exception)
        {
            ShowError(s_Exception.Message);
        }
    }

    private void RenderFrame()
    {
        m_IsFrameQueued = false;
        OnBeforeRender();

        if (m_Swapchain is null || m_Visual is null || Context is null || TopLevel.GetTopLevel(this) is not { } s_TopLevel)
            return;

        var s_Size = PixelSize.FromSize(Bounds.Size, s_TopLevel.RenderScaling);
        if (s_Size.Width <= 0 || s_Size.Height <= 0)
            return;

        m_Visual.Size = new Vector(Bounds.Width, Bounds.Height);

        try
        {
            var s_Context = Context;
            m_Swapchain.Render(s_Size, (p_CommandBuffer, p_Target) => OnRender(s_Context, p_CommandBuffer, p_Target));
        }
        catch (Exception s_Exception)
        {
            ShowError(s_Exception.Message);
        }
    }

    private void ShowError(string? p_Error)
    {
        m_Error = p_Error;
        InvalidateVisual();
    }
}
