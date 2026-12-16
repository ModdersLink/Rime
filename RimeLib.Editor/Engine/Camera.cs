using System;
using System.Numerics;

namespace RimeLib.Editor.Engine;

public enum ViewportKind
{
    Perspective,
    Top,
    Front,
    Left,
}

/// <summary>
/// An orbit camera: it looks at <see cref="Target"/> from <see cref="Distance"/> away, along the
/// direction given by <see cref="Yaw"/> and <see cref="Pitch"/>. Every navigation (orbit, look, fly,
/// pan, zoom) is a change to those values, so the camera stays input-agnostic.
/// World space is right-handed with Y up; yaw 0 looks down -Z.
/// <para>Clip space follows Vulkan's convention, the only renderer so far: depth 0..1 and Y pointing
/// down (see <see cref="GetProjection"/>). <see cref="Picking"/> and <see cref="ViewportProjection"/>
/// rely on it; a renderer with another convention would adjust the projection it is given.</para>
/// </summary>
public sealed class Camera
{
    private const float c_MaxPitch = 89f * MathF.PI / 180f;

    private Vector3 m_Target;
    private float m_Distance = 10f;
    private float m_Yaw;
    private float m_Pitch;
    private float m_OrthographicSize = 10f;

    public Camera(ViewportKind p_Kind)
    {
        SetKind(p_Kind);
    }

    /// <summary>
    /// Raised after any change; viewports redraw on it.
    /// </summary>
    public event EventHandler? Changed;

    public ViewportKind Kind { get; private set; }

    public bool IsOrthographic => Kind != ViewportKind.Perspective;

    /// <summary>
    /// Vertical field of view of the perspective projection, in radians.
    /// </summary>
    public float FieldOfView { get; set; } = 60f * MathF.PI / 180f;

    public Vector3 Target => m_Target;
    public float Distance => m_Distance;
    public float Yaw => m_Yaw;
    public float Pitch => m_Pitch;

    /// <summary>
    /// Height of the orthographic view volume, in world units.
    /// </summary>
    public float OrthographicSize => m_OrthographicSize;

    public Vector3 Forward => new(
        MathF.Cos(m_Pitch) * MathF.Sin(m_Yaw),
        MathF.Sin(m_Pitch),
        -MathF.Cos(m_Pitch) * MathF.Cos(m_Yaw));

    public Vector3 Right => new(MathF.Cos(m_Yaw), 0, MathF.Sin(m_Yaw));

    public Vector3 Up => Vector3.Cross(Right, Forward);

    public Vector3 Position => m_Target - Forward * m_Distance;

    public Matrix4x4 View => Matrix4x4.CreateLookAt(Position, m_Target, Up);

    /// <summary>The perspective near plane, in world units (metres); fixed, whatever the camera looks at.</summary>
    public const float NearPlane = 0.05f;

    /// <summary>How far the orthographic views see in front of and behind the camera, in world units.</summary>
    public const float OrthographicDepth = 20000f;

    /// <summary>
    /// The projection for Vulkan, <b>reversed-Z</b>: depth 1 at the near plane falling towards 0 far away (clear depth
    /// to 0 and pass the nearer of two depths with greater-or-equal), which with a float depth buffer keeps precision
    /// all the way out. Perspective: near plane <see cref="NearPlane"/>, no far plane (depth reaches 0 at infinity).
    /// Orthographic: <see cref="OrthographicDepth"/> in front of and behind the camera. Y is flipped because Vulkan's
    /// clip space points Y down.
    /// </summary>
    public Matrix4x4 GetProjection(float p_AspectRatio)
    {
        Matrix4x4 s_Projection;
        if (IsOrthographic)
        {
            // Depth 0..1 from near to far, then reversed (z' = w - z; w is 1 here).
            s_Projection = Matrix4x4.CreateOrthographic(m_OrthographicSize * p_AspectRatio, m_OrthographicSize, -OrthographicDepth, OrthographicDepth)
                           * (Matrix4x4.Identity with { M33 = -1, M43 = 1 });
        }
        else
        {
            // Row vectors, looking down -Z: depth = near / distance, w = distance.
            var s_YScale = 1f / MathF.Tan(FieldOfView * 0.5f);
            s_Projection = new Matrix4x4(
                s_YScale / p_AspectRatio, 0, 0, 0,
                0, s_YScale, 0, 0,
                0, 0, 0, -1,
                0, 0, NearPlane, 0);
        }

        return s_Projection * Matrix4x4.CreateScale(1, -1, 1);
    }

    /// <summary>
    /// Switches the view type, resetting the direction to that view's fixed one.
    /// </summary>
    public void SetKind(ViewportKind p_Kind)
    {
        Kind = p_Kind;
        (m_Yaw, m_Pitch) = p_Kind switch
        {
            ViewportKind.Top => (0f, -MathF.PI / 2),
            ViewportKind.Front => (0f, 0f),
            ViewportKind.Left => (MathF.PI / 2, 0f),
            _ => (-MathF.PI / 4, -MathF.PI / 6),
        };
        OnChanged();
    }

    /// <summary>
    /// Fits <paramref name="p_Bounds"/> in view without changing the direction.
    /// </summary>
    public void Frame(BoundingBox p_Bounds)
    {
        var s_Radius = MathF.Max(p_Bounds.Radius, 0.01f);
        m_Target = p_Bounds.Center;
        m_OrthographicSize = s_Radius * 2.2f;
        m_Distance = IsOrthographic
            ? s_Radius * 4f
            : s_Radius * 1.1f / MathF.Sin(FieldOfView * 0.5f);
        OnChanged();
    }

    /// <summary>
    /// Rotates around the target. Ignored by the orthographic views, whose direction is fixed.
    /// </summary>
    public void Orbit(float p_DeltaYaw, float p_DeltaPitch)
    {
        if (IsOrthographic)
            return;

        m_Yaw += p_DeltaYaw;
        m_Pitch = System.Math.Clamp(m_Pitch + p_DeltaPitch, -c_MaxPitch, c_MaxPitch);
        OnChanged();
    }

    /// <summary>
    /// Rotates in place, as when looking around: the position stays and the target moves.
    /// </summary>
    public void Look(float p_DeltaYaw, float p_DeltaPitch)
    {
        if (IsOrthographic)
            return;

        var s_Position = Position;
        m_Yaw += p_DeltaYaw;
        m_Pitch = System.Math.Clamp(m_Pitch + p_DeltaPitch, -c_MaxPitch, c_MaxPitch);
        m_Target = s_Position + Forward * m_Distance;
        OnChanged();
    }

    /// <summary>
    /// Moves camera and target together. <paramref name="p_Velocity"/> is (right, up, forward) in world units
    /// (metres) per second, with up along world Y; it doesn't depend on the distance to the target.
    /// </summary>
    public void Fly(Vector3 p_Velocity, float p_Seconds)
    {
        if (p_Velocity == Vector3.Zero)
            return;

        var s_Move = Right * p_Velocity.X + Vector3.UnitY * p_Velocity.Y + Forward * p_Velocity.Z;
        m_Target += s_Move * p_Seconds;
        OnChanged();
    }

    /// <summary>
    /// Slides the view so the point under the cursor follows it.
    /// </summary>
    public void Pan(float p_DeltaXPixels, float p_DeltaYPixels, float p_ViewportHeightPixels)
    {
        var s_WorldPerPixel = GetViewHeightAtTarget() / MathF.Max(p_ViewportHeightPixels, 1f);
        m_Target += (-Right * p_DeltaXPixels + Up * p_DeltaYPixels) * s_WorldPerPixel;
        OnChanged();
    }

    /// <summary>
    /// Zooms in for factors below 1 and out above it: dollies the perspective camera towards the
    /// target, and scales the orthographic view volume.
    /// </summary>
    public void Zoom(float p_Factor)
    {
        if (IsOrthographic)
            m_OrthographicSize = System.Math.Clamp(m_OrthographicSize * p_Factor, 1e-3f, 1e6f);
        else
            m_Distance = System.Math.Clamp(m_Distance * p_Factor, 1e-3f, 1e6f);

        OnChanged();
    }

    private float GetViewHeightAtTarget() =>
        IsOrthographic ? m_OrthographicSize : 2f * m_Distance * MathF.Tan(FieldOfView * 0.5f);

    private void OnChanged() => Changed?.Invoke(this, EventArgs.Empty);
}
