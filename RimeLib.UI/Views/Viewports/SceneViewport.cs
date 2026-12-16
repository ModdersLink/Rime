using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using RimeLib.Editor.Engine;
using RimeLib.UI.Rendering.Vulkan;
using Silk.NET.Vulkan;

namespace RimeLib.UI.Views.Viewports;

/// <summary>
/// An editor viewport: draws a <see cref="RimeLib.Editor.Engine.Scene"/> through a <see cref="RimeLib.Editor.Engine.Camera"/> and
/// navigates with Unreal-style mouse and keyboard controls.
/// <list type="bullet">
/// <item>Right drag: look around (perspective) or pan (orthographic). While held, W/A/S/D move,
/// Q/E move down/up, Shift is faster and the wheel changes the speed.</item>
/// <item>Alt + left drag: orbit around the target (perspective).</item>
/// <item>Middle drag, or Alt + middle drag: pan.</item>
/// <item>Alt + right drag, or the wheel: zoom.</item>
/// <item>F: frame the scene.</item>
/// <item>Left click: select the object under the cursor (nothing: clear). Ctrl + left click: add or
/// remove it. Ctrl + left drag: add the objects inside the rectangle.</item>
/// <item>Left drag on a gizmo handle: move, rotate or scale the selection; Escape during the drag
/// cancels it. W / E / R: move / rotate / scale gizmo; Space: the next one.</item>
/// </list>
/// </summary>
public sealed class SceneViewport : VulkanControl
{
    public static readonly StyledProperty<Scene?> SceneProperty =
        AvaloniaProperty.Register<SceneViewport, Scene?>(nameof(Scene));

    public static readonly StyledProperty<Camera?> CameraProperty =
        AvaloniaProperty.Register<SceneViewport, Camera?>(nameof(Camera));

    public static readonly StyledProperty<Selection?> SelectionProperty =
        AvaloniaProperty.Register<SceneViewport, Selection?>(nameof(Selection));

    public static readonly StyledProperty<Gizmo?> GizmoProperty =
        AvaloniaProperty.Register<SceneViewport, Gizmo?>(nameof(Gizmo));

    /// <summary>How meshes are drawn: grey, with their diffuse textures, or fully textured.</summary>
    public static readonly StyledProperty<RenderMode> RenderModeProperty =
        AvaloniaProperty.Register<SceneViewport, RenderMode>(nameof(RenderMode));

    public RenderMode RenderMode
    {
        get => GetValue(RenderModeProperty);
        set => SetValue(RenderModeProperty, value);
    }

    /// <summary>
    /// An orbit viewer (e.g. the mesh viewer): left drag orbits, right or middle drag pans, Alt + right
    /// drag zooms; nothing is selected. Otherwise the editor's controls (Alt + left orbits, right looks).
    /// </summary>
    public static readonly StyledProperty<bool> IsOrbitViewerProperty =
        AvaloniaProperty.Register<SceneViewport, bool>(nameof(IsOrbitViewer));

    public static readonly DirectProperty<SceneViewport, Rect?> MarqueeProperty =
        AvaloniaProperty.RegisterDirect<SceneViewport, Rect?>(nameof(Marquee), p_Viewport => p_Viewport.Marquee);

    private const float c_LookSpeed = 0.005f; // radians per pixel
    private const float c_OrbitSpeed = 0.008f;
    private const float c_DragZoomSpeed = 0.995f; // zoom factor per pixel
    private const float c_WheelZoomSpeed = 0.85f; // zoom factor per wheel notch
    private const float c_FastMultiplier = 4f;

    // Flying speed (WASD while looking), in metres per second; the wheel while flying scales it.
    private const float c_DefaultFlySpeed = 10f;
    private const float c_MinFlySpeed = 0.1f;
    private const float c_MaxFlySpeed = 5000f;
    private const float c_FlySpeedStep = 1.25f;
    private const double c_MarqueeThreshold = 4; // pixels before a Ctrl + drag becomes a rectangle

    private static readonly Selection s_EmptySelection = new();
    private static readonly Vector3 s_ClearColor = new(0.13f, 0.13f, 0.15f);
    private static readonly Vector4 s_OutlineColor = new(1f, 0.7f, 0.1f, 1f);
    private const double c_OutlineWidth = 2; // device-independent pixels

    private readonly HashSet<Key> m_PressedKeys = [];
    private readonly Stopwatch m_FlyClock = new();
    private DragMode m_DragMode;
    private MouseButton m_DragButton;
    private Point m_LastPosition;
    private Point m_PressPosition;
    private Vector3 m_PressCameraPosition;
    private bool m_IsAdditive;
    private float m_FlySpeed = c_DefaultFlySpeed;
    private Rect? m_Marquee;
    private GizmoDrag? m_GizmoDrag;
    private GizmoHandle m_HoveredHandle;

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
        Select,
        Gizmo,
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

    public Selection? Selection
    {
        get => GetValue(SelectionProperty);
        set => SetValue(SelectionProperty, value);
    }

    /// <summary>
    /// The transform gizmo drawn on the selection; shared by the viewports so they use the same mode.
    /// </summary>
    public Gizmo? Gizmo
    {
        get => GetValue(GizmoProperty);
        set => SetValue(GizmoProperty, value);
    }

    public bool IsOrbitViewer
    {
        get => GetValue(IsOrbitViewerProperty);
        set => SetValue(IsOrbitViewerProperty, value);
    }

    /// <summary>
    /// The rectangle of a Ctrl + drag selection in progress, in this control's coordinates; null otherwise.
    /// </summary>
    public Rect? Marquee
    {
        get => m_Marquee;
        private set => SetAndRaise(MarqueeProperty, ref m_Marquee, value);
    }

    // When the last frames were drawn (Stopwatch ticks), for the frame rate.
    private readonly Queue<long> m_FrameTimes = new();
    private long m_LastFrame;

    /// <summary>
    /// Frames drawn in the last second. Viewports draw on demand, so this is 0 while nothing changes and
    /// the real rate while the camera or the scene moves.
    /// </summary>
    public int FramesPerSecond
    {
        get
        {
            DropOldFrames(Stopwatch.GetTimestamp());
            return m_FrameTimes.Count;
        }
    }

    /// <summary>The average time between the last second's frames, in milliseconds; none with fewer than two.</summary>
    /// <summary>
    /// The flying speed, in metres per second (Shift multiplies it by 4); doesn't depend on how far the camera is
    /// zoomed. The wheel while flying changes it.
    /// </summary>
    public float FlySpeed => m_FlySpeed;

    /// <summary>Whether Shift is held, which multiplies <see cref="FlySpeed"/> while flying.</summary>
    public bool IsFlyingFast => m_PressedKeys.Contains(Key.LeftShift) || m_PressedKeys.Contains(Key.RightShift);

    /// <summary>What Shift multiplies <see cref="FlySpeed"/> by.</summary>
    public static float FastMultiplier => c_FastMultiplier;

    public double? FrameMilliseconds
    {
        get
        {
            DropOldFrames(Stopwatch.GetTimestamp());
            return m_FrameTimes.Count < 2 ? null
                : Stopwatch.GetElapsedTime(m_FrameTimes.Peek(), m_LastFrame).TotalMilliseconds / (m_FrameTimes.Count - 1);
        }
    }

    private void DropOldFrames(long p_Now)
    {
        while (m_FrameTimes.Count > 0 && Stopwatch.GetElapsedTime(m_FrameTimes.Peek(), p_Now).TotalSeconds > 1)
            m_FrameTimes.Dequeue();
    }

    protected override void OnRender(VulkanContext p_Context, CommandBuffer p_CommandBuffer, RenderTarget p_Target)
    {
        if (Scene is not { } s_Scene || Camera is not { } s_Camera)
            return;

        var s_Now = Stopwatch.GetTimestamp();
        m_FrameTimes.Enqueue(s_Now);
        m_LastFrame = s_Now;
        DropOldFrames(s_Now);

        var s_Scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
        var s_Settings = new RenderSettings(s_ClearColor, s_OutlineColor, (int)System.Math.Round(c_OutlineWidth * s_Scaling), RenderMode);

        List<MeshInstance> s_Overlay = [];
        if (Gizmo is { } s_Gizmo && GetGizmoFrame() is { } s_Frame && GetProjection() is { } s_Projection)
            s_Overlay.AddRange(s_Gizmo.GetDrawList(s_Frame, s_Projection, m_GizmoDrag?.Handle ?? m_HoveredHandle));

        // Textures still to upload: draw again next frame, which uploads the next few.
        if (SceneRenderer.Get(p_Context).Render(p_CommandBuffer, p_Target, s_Scene, Selection ?? s_EmptySelection, s_Camera,
                s_Settings, s_Overlay))
            Dispatcher.UIThread.Post(RequestFrame, DispatcherPriority.Background);
    }

    protected override void OnBeforeRender()
    {
        if (m_DragMode != DragMode.Look || Camera is not { } s_Camera)
            return;

        var s_Seconds = (float)System.Math.Min(m_FlyClock.Elapsed.TotalSeconds, 0.1);
        m_FlyClock.Restart();

        var s_Direction = new Vector3(
            Axis(Key.D, Key.A),
            Axis(Key.E, Key.Q),
            Axis(Key.W, Key.S));

        if (s_Direction == Vector3.Zero)
            return;

        s_Camera.Fly(Vector3.Normalize(s_Direction) * m_FlySpeed * (IsFlyingFast ? c_FastMultiplier : 1f), s_Seconds);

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
        else if (change.Property == SelectionProperty)
        {
            if (change.OldValue is Selection s_Old)
                s_Old.Changed -= OnContentChanged;
            if (change.NewValue is Selection s_New)
                s_New.Changed += OnContentChanged;
            RequestFrame();
        }
        else if (change.Property == RenderModeProperty)
        {
            RequestFrame();
        }
        else if (change.Property == GizmoProperty)
        {
            if (change.OldValue is Gizmo s_Old)
                s_Old.Changed -= OnContentChanged;
            if (change.NewValue is Gizmo s_New)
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

        // A plain left press on a gizmo handle drags it; with Ctrl it stays a selection.
        var s_OnGizmo = s_Button == MouseButton.Left && e.KeyModifiers == KeyModifiers.None &&
                        TryBeginGizmoDrag(ToVector(s_Point.Position));

        m_DragMode = s_OnGizmo ? DragMode.Gizmo : IsOrbitViewer ? (s_Button, s_Alt) switch
        {
            (MouseButton.Left, _) => DragMode.Orbit,
            (MouseButton.Right, true) => DragMode.Zoom,
            (MouseButton.Right or MouseButton.Middle, _) => DragMode.Pan,
            _ => DragMode.None,
        } : (s_Button, s_Alt, s_Camera.IsOrthographic) switch
        {
            (MouseButton.Left, false, _) => DragMode.Select,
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
        m_LastPosition = m_PressPosition = s_Point.Position;
        m_PressCameraPosition = s_Camera.Position;
        m_IsAdditive = e.KeyModifiers.HasFlag(KeyModifiers.Control);
        m_FlyClock.Restart();
        e.Pointer.Capture(this);
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (m_DragMode == DragMode.None)
        {
            UpdateHover(e.GetPosition(this));
            return;
        }

        if (Camera is not { } s_Camera)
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
            case DragMode.Gizmo:
                if (GetProjection() is { } s_Projection)
                    m_GizmoDrag?.Update(s_Projection, ToVector(s_Position));
                break;
            case DragMode.Select:
                // Only Ctrl + drag draws a rectangle; a plain drag stays a click.
                var s_Rectangle = new Rect(m_PressPosition, s_Position).Normalize();
                if (m_IsAdditive && (Marquee is not null ||
                                     s_Rectangle.Width > c_MarqueeThreshold || s_Rectangle.Height > c_MarqueeThreshold))
                    Marquee = s_Rectangle;
                break;
        }

        e.Handled = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (m_DragMode == DragMode.None || e.InitialPressMouseButton != m_DragButton)
            return;

        var s_Position = e.GetPosition(this);
        var s_IsContextClick = IsContextClick(s_Position);

        if (m_DragMode == DragMode.Select)
            CompleteSelection(s_Position);
        else if (m_GizmoDrag is { } s_Drag)
            Gizmo?.Complete(s_Drag);

        m_GizmoDrag = null;
        EndDrag();
        e.Pointer.Capture(null);
        e.Handled = true;

        if (s_IsContextClick)
            RaiseContextRequested(s_Position);
    }

    /// <summary>
    /// A right click asks for a context menu on what's under the cursor; the object hit is selected first,
    /// unless it already is. The handler shows the menu (the viewport doesn't know what its objects are).
    /// </summary>
    public event EventHandler<ViewportContextEventArgs>? ContextRequested;

    /// <summary>A right press released where it was, without flying: a click, not a look or pan.</summary>
    private bool IsContextClick(Point p_Position) =>
        m_DragButton == MouseButton.Right && m_DragMode is DragMode.Look or DragMode.Pan &&
        Camera is { } s_Camera && Vector3.Distance(s_Camera.Position, m_PressCameraPosition) < 1e-4f &&
        System.Math.Abs(p_Position.X - m_PressPosition.X) < c_MarqueeThreshold && System.Math.Abs(p_Position.Y - m_PressPosition.Y) < c_MarqueeThreshold;

    private void RaiseContextRequested(Point p_Position)
    {
        if (ContextRequested is null || Scene is not { } s_Scene || Camera is not { } s_Camera)
            return;

        var s_Size = new Vector2((float)Bounds.Width, (float)Bounds.Height);
        if (s_Size.X <= 0 || s_Size.Y <= 0)
            return;

        var s_Hit = Picking.Pick(s_Scene, Picking.GetRay(s_Camera, ToVector(p_Position), s_Size));
        if (s_Hit is not null && Selection is { } s_Selection && !s_Selection.Contains(s_Hit))
            s_Selection.Set([s_Hit]);

        ContextRequested?.Invoke(this, new ViewportContextEventArgs(s_Hit, p_Position));
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (m_DragMode == DragMode.None)
            UpdateHover(null);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        // A drag that wasn't released here (another window took the mouse) is cancelled, not half kept.
        m_GizmoDrag?.Cancel();
        EndDrag();
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (Camera is not { } s_Camera)
            return;

        // While flying, the wheel sets the speed instead of zooming, as in Unreal.
        if (m_DragMode == DragMode.Look)
            m_FlySpeed = System.Math.Clamp(m_FlySpeed * MathF.Pow(c_FlySpeedStep, (float)e.Delta.Y), c_MinFlySpeed, c_MaxFlySpeed);
        else
            s_Camera.Zoom(MathF.Pow(c_WheelZoomSpeed, (float)e.Delta.Y));

        e.Handled = true;
    }

    private void EndDrag()
    {
        m_DragMode = DragMode.None;
        m_GizmoDrag = null;
        Marquee = null;
    }

    private ViewportProjection? GetProjection() =>
        Camera is { } s_Camera && Bounds is { Width: > 0, Height: > 0 } s_Bounds
            ? new ViewportProjection(s_Camera, new Vector2((float)s_Bounds.Width, (float)s_Bounds.Height))
            : null;

    private GizmoFrame? GetGizmoFrame() =>
        Gizmo is { } s_Gizmo && Selection is { } s_Selection && GetProjection() is { } s_Projection
            ? s_Gizmo.GetFrame(s_Selection, s_Projection)
            : null;

    private GizmoHandle HitTestGizmo(Vector2 p_Point, out Vector3 p_HitPoint)
    {
        p_HitPoint = default;
        return Gizmo is { } s_Gizmo && GetGizmoFrame() is { } s_Frame && GetProjection() is { } s_Projection
            ? s_Gizmo.HitTest(s_Frame, s_Projection, p_Point, out p_HitPoint)
            : GizmoHandle.None;
    }

    private bool TryBeginGizmoDrag(Vector2 p_Point)
    {
        var s_Handle = HitTestGizmo(p_Point, out var s_HitPoint);
        if (s_Handle == GizmoHandle.None || Gizmo is not { } s_Gizmo || Selection is not { } s_Selection ||
            GetGizmoFrame() is not { } s_Frame || GetProjection() is not { } s_Projection)
            return false;

        m_GizmoDrag = new GizmoDrag(s_Gizmo.Mode, s_Handle, s_Frame, s_Selection, s_Projection, p_Point, s_HitPoint);
        return true;
    }

    /// <summary>
    /// Highlights the gizmo handle under the cursor (none when <paramref name="p_Position"/> is null).
    /// </summary>
    private void UpdateHover(Point? p_Position)
    {
        var s_Handle = p_Position is { } s_Position ? HitTestGizmo(ToVector(s_Position), out _) : GizmoHandle.None;
        if (s_Handle == m_HoveredHandle)
            return;

        m_HoveredHandle = s_Handle;
        RequestFrame();
    }

    /// <summary>
    /// Applies a finished click or Ctrl + drag to the selection.
    /// </summary>
    private void CompleteSelection(Point p_Position)
    {
        if (Selection is not { } s_Selection || Scene is not { } s_Scene || Camera is not { } s_Camera)
            return;

        var s_Size = new Vector2((float)Bounds.Width, (float)Bounds.Height);
        if (s_Size.X <= 0 || s_Size.Y <= 0)
            return;

        if (Marquee is { } s_Marquee)
        {
            s_Selection.Add(Picking.InRectangle(s_Scene, s_Camera, ToVector(s_Marquee.TopLeft), ToVector(s_Marquee.BottomRight), s_Size));
            return;
        }

        var s_Hit = Picking.Pick(s_Scene, Picking.GetRay(s_Camera, ToVector(p_Position), s_Size));
        if (m_IsAdditive)
        {
            if (s_Hit is not null)
                s_Selection.Toggle(s_Hit);
        }
        else
        {
            s_Selection.Set(s_Hit is null ? [] : [s_Hit]);
        }
    }

    private static Vector2 ToVector(Point p_Point) => new((float)p_Point.X, (float)p_Point.Y);

    #endregion

    #region Keyboard

    /// <summary>What F frames: the visible selected objects, or the whole scene when none are selected.</summary>
    private BoundingBox FrameBounds(Scene p_Scene)
    {
        var s_Bounds = BoundingBox.Empty;
        if (Selection is { } s_Selection)
        {
            foreach (var s_Object in s_Selection.Objects)
            {
                if (s_Object.IsVisible)
                    s_Bounds = s_Bounds.Union(s_Object.Bounds);
            }
        }

        return s_Bounds.IsEmpty ? p_Scene.GetBounds() : s_Bounds;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Key == Key.F && Scene is { } s_Scene && Camera is { } s_Camera)
        {
            s_Camera.Frame(FrameBounds(s_Scene));
            e.Handled = true;
            return;
        }

        if (e.Key == Key.Escape && m_GizmoDrag is { } s_Drag)
        {
            s_Drag.Cancel();
            EndDrag();
            e.Handled = true;
            return;
        }

        if (m_PressedKeys.Add(e.Key) && m_DragMode == DragMode.Look)
        {
            m_FlyClock.Restart();
            RequestFrame();
        }

        // While flying, W / E move the camera; otherwise W / E / R / Space pick the gizmo, as in Unreal.
        if (m_DragMode == DragMode.None && Gizmo is { } s_Gizmo && GetGizmoMode(e.Key, s_Gizmo.Mode) is { } s_Mode)
        {
            s_Gizmo.Mode = s_Mode;
            m_HoveredHandle = GizmoHandle.None;
            e.Handled = true;
        }

        e.Handled |= m_DragMode == DragMode.Look;
    }

    private static GizmoMode? GetGizmoMode(Key p_Key, GizmoMode p_Current) => p_Key switch
    {
        Key.W => GizmoMode.Translate,
        Key.E => GizmoMode.Rotate,
        Key.R => GizmoMode.Scale,
        Key.Space => (GizmoMode)(((int)p_Current + 1) % Enum.GetValues<GizmoMode>().Length),
        _ => null,
    };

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

/// <summary>A right click in a viewport: the object under the cursor, if any, and where (in the viewport).</summary>
public sealed class ViewportContextEventArgs(SceneObject? p_Hit, Point p_Position) : EventArgs
{
    public SceneObject? Hit { get; } = p_Hit;

    public Point Position { get; } = p_Position;
}
