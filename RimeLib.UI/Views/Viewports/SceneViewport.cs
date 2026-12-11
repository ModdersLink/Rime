using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using Avalonia;
using Avalonia.Input;
using RimeLib.UI.Engine;
using RimeLib.UI.Rendering.Vulkan;
using Silk.NET.Vulkan;

namespace RimeLib.UI.Views.Viewports;

/// <summary>
/// An editor viewport: draws a <see cref="Engine.Scene"/> through a <see cref="Engine.Camera"/> and
/// navigates with Unreal-style mouse and keyboard controls.
/// <list type="bullet">
/// <item>Right drag: look around (perspective) or pan (orthographic). While held, W/A/S/D move,
/// Q/E move down/up, Shift is faster and the wheel changes the speed.</item>
/// <item>Alt + left drag: orbit around the target (perspective).</item>
/// <item>Middle drag, or Alt + middle drag: pan.</item>
/// <item>Alt + right drag, or the wheel: zoom.</item>
/// <item>F: frame the scene.</item>
/// </list>
/// Left drag without Alt is left free for selection.
/// </summary>
public sealed class SceneViewport : VulkanControl
{
    public static readonly StyledProperty<Scene?> SceneProperty =
        AvaloniaProperty.Register<SceneViewport, Scene?>(nameof(Scene));

    public static readonly StyledProperty<Camera?> CameraProperty =
        AvaloniaProperty.Register<SceneViewport, Camera?>(nameof(Camera));

    private const float c_LookSpeed = 0.005f; // radians per pixel
    private const float c_OrbitSpeed = 0.008f;
    private const float c_DragZoomSpeed = 0.995f; // zoom factor per pixel
    private const float c_WheelZoomSpeed = 0.85f; // zoom factor per wheel notch
    private const float c_FastMultiplier = 4f;

    private static readonly Vector3 s_ClearColor = new(0.13f, 0.13f, 0.15f);

    private readonly HashSet<Key> m_PressedKeys = [];
    private readonly Stopwatch m_FlyClock = new();
    private DragMode m_DragMode;
    private MouseButton m_DragButton;
    private Point m_LastPosition;
    private float m_FlySpeed = 1f;

    static SceneViewport()
    {
        FocusableProperty.OverrideDefaultValue<SceneViewport>(true);
    }

    private enum DragMode
    {
        None,
        Look,
        Orbit,
        Pan,
        Zoom,
    }

    public Scene? Scene
    {
        get => GetValue(SceneProperty);
        set => SetValue(SceneProperty, value);
    }

    public Camera? Camera
    {
        get => GetValue(CameraProperty);
        set => SetValue(CameraProperty, value);
    }

    protected override void OnRender(VulkanContext p_Context, CommandBuffer p_CommandBuffer, RenderTarget p_Target)
    {
        if (Scene is { } s_Scene && Camera is { } s_Camera)
            SceneRenderer.Get(p_Context).Render(p_CommandBuffer, p_Target, s_Scene, s_Camera, s_ClearColor);
    }

    protected override void OnBeforeRender()
    {
        if (m_DragMode != DragMode.Look || Camera is not { } s_Camera)
            return;

        var s_Seconds = (float)Math.Min(m_FlyClock.Elapsed.TotalSeconds, 0.1);
        m_FlyClock.Restart();

        var s_Direction = new Vector3(
            Axis(Key.D, Key.A),
            Axis(Key.E, Key.Q),
            Axis(Key.W, Key.S));

        if (s_Direction == Vector3.Zero)
            return;

        var s_Fast = m_PressedKeys.Contains(Key.LeftShift) || m_PressedKeys.Contains(Key.RightShift);
        s_Camera.Fly(Vector3.Normalize(s_Direction) * m_FlySpeed * (s_Fast ? c_FastMultiplier : 1f), s_Seconds);

        // Camera.Changed requests the next frame, so movement continues while a key is held.
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SceneProperty)
        {
            if (change.OldValue is Scene s_Old)
                s_Old.Changed -= OnContentChanged;
            if (change.NewValue is Scene s_New)
                s_New.Changed += OnContentChanged;
            RequestFrame();
        }
        else if (change.Property == CameraProperty)
        {
            if (change.OldValue is Camera s_Old)
                s_Old.Changed -= OnContentChanged;
            if (change.NewValue is Camera s_New)
                s_New.Changed += OnContentChanged;
            RequestFrame();
        }
    }

    private void OnContentChanged(object? p_Sender, EventArgs p_Args) => RequestFrame();

    #region Mouse

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        Focus();

        if (m_DragMode != DragMode.None || Camera is not { } s_Camera)
            return;

        var s_Point = e.GetCurrentPoint(this);
        var s_Button = s_Point.Properties.PointerUpdateKind.GetMouseButton();
        var s_Alt = e.KeyModifiers.HasFlag(KeyModifiers.Alt);

        m_DragMode = (s_Button, s_Alt, s_Camera.IsOrthographic) switch
        {
            (MouseButton.Left, true, false) => DragMode.Orbit,
            (MouseButton.Right, true, _) => DragMode.Zoom,
            (MouseButton.Right, false, false) => DragMode.Look,
            (MouseButton.Right, false, true) => DragMode.Pan,
            (MouseButton.Middle, _, _) => DragMode.Pan,
            _ => DragMode.None,
        };

        if (m_DragMode == DragMode.None)
            return;

        m_DragButton = s_Button;
        m_LastPosition = s_Point.Position;
        m_FlyClock.Restart();
        e.Pointer.Capture(this);
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (m_DragMode == DragMode.None || Camera is not { } s_Camera)
            return;

        var s_Position = e.GetPosition(this);
        var s_Delta = s_Position - m_LastPosition;
        m_LastPosition = s_Position;
        var (s_X, s_Y) = ((float)s_Delta.X, (float)s_Delta.Y);

        switch (m_DragMode)
        {
            case DragMode.Look:
                s_Camera.Look(s_X * c_LookSpeed, -s_Y * c_LookSpeed);
                break;
            case DragMode.Orbit:
                s_Camera.Orbit(s_X * c_OrbitSpeed, -s_Y * c_OrbitSpeed);
                break;
            case DragMode.Pan:
                s_Camera.Pan(s_X, s_Y, (float)Bounds.Height);
                break;
            case DragMode.Zoom:
                s_Camera.Zoom(MathF.Pow(c_DragZoomSpeed, s_X - s_Y));
                break;
        }

        e.Handled = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (m_DragMode == DragMode.None || e.InitialPressMouseButton != m_DragButton)
            return;

        EndDrag();
        e.Pointer.Capture(null);
        e.Handled = true;
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        EndDrag();
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (Camera is not { } s_Camera)
            return;

        // While flying, the wheel sets the speed instead of zooming, as in Unreal.
        if (m_DragMode == DragMode.Look)
            m_FlySpeed = Math.Clamp(m_FlySpeed * MathF.Pow(1.25f, (float)e.Delta.Y), 0.05f, 50f);
        else
            s_Camera.Zoom(MathF.Pow(c_WheelZoomSpeed, (float)e.Delta.Y));

        e.Handled = true;
    }

    private void EndDrag()
    {
        m_DragMode = DragMode.None;
    }

    #endregion

    #region Keyboard

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Key == Key.F && Scene is { } s_Scene && Camera is { } s_Camera)
        {
            s_Camera.Frame(s_Scene.GetBounds());
            e.Handled = true;
            return;
        }

        if (m_PressedKeys.Add(e.Key) && m_DragMode == DragMode.Look)
        {
            m_FlyClock.Restart();
            RequestFrame();
        }

        e.Handled |= m_DragMode == DragMode.Look;
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        m_PressedKeys.Remove(e.Key);
    }

    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        m_PressedKeys.Clear();
        EndDrag();
    }

    private float Axis(Key p_Positive, Key p_Negative) =>
        (m_PressedKeys.Contains(p_Positive) ? 1f : 0f) - (m_PressedKeys.Contains(p_Negative) ? 1f : 0f);

    #endregion
}
