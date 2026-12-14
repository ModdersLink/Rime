using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace RimeLib.Editor.Engine;

/// <summary>
/// One drag of a gizmo handle. Every update applies the whole change since the drag began to the
/// transforms the objects had then, so nothing drifts and <see cref="Cancel"/> can restore them.
/// </summary>
public sealed class GizmoDrag
{
    private const float c_RotateSpeed = 0.5f * MathF.PI / 180f; // radians per pixel along the ring
    private const float c_UniformScaleSpeed = 0.01f; // per pixel
    private const float c_MinScale = 0.01f;

    private readonly GizmoMode m_Mode;
    private readonly GizmoFrame m_Frame;
    private readonly Dictionary<SceneObject, Matrix4x4> m_Originals;
    private readonly Vector2 m_StartPoint;
    private readonly Vector3 m_StartPosition; // where the cursor's ray met the axis or plane
    private readonly Vector2 m_RingTangent; // rotate: the screen direction that turns the ring forwards

    public GizmoDrag(GizmoMode p_Mode, GizmoHandle p_Handle, GizmoFrame p_Frame, Selection p_Selection,
        ViewportProjection p_Projection, Vector2 p_Point, Vector3 p_HitPoint)
    {
        m_Mode = p_Mode;
        Handle = p_Handle;
        m_Frame = p_Frame;
        m_Originals = p_Selection.Movable.ToDictionary(p_Object => p_Object, p_Object => p_Object.Transform);
        m_StartPoint = p_Point;
        m_StartPosition = GetDragPosition(p_Projection.GetRay(p_Point)) ?? p_Frame.Pivot;

        if (p_Mode == GizmoMode.Rotate)
            m_RingTangent = GetRingTangent(p_Projection, p_HitPoint);
    }

    public GizmoHandle Handle { get; }

    /// <summary>Each moved object with its transform before the drag and now.</summary>
    public IReadOnlyList<ObjectMove> Moves => m_Originals.Select(p_P => new ObjectMove(p_P.Key, p_P.Value, p_P.Key.Transform)).ToList();

    /// <summary>
    /// Moves the drag to a viewport point and updates the objects.
    /// </summary>
    public void Update(ViewportProjection p_Projection, Vector2 p_Point)
    {
        var s_Axis = Gizmo.GetAxis(Handle);
        var s_Direction = m_Frame.GetAxis(s_Axis);

        switch (m_Mode)
        {
            case GizmoMode.Translate:
                if (GetDragPosition(p_Projection.GetRay(p_Point)) is { } s_Position)
                    Apply(Matrix4x4.CreateTranslation(s_Position - m_StartPosition), p_Local: false);
                break;

            case GizmoMode.Rotate:
                var s_Angle = Vector2.Dot(p_Point - m_StartPoint, m_RingTangent) * c_RotateSpeed;
                Apply(Matrix4x4.CreateTranslation(-m_Frame.Pivot) *
                      Matrix4x4.CreateFromAxisAngle(s_Direction, s_Angle) *
                      Matrix4x4.CreateTranslation(m_Frame.Pivot), p_Local: false);
                break;

            case GizmoMode.Scale when Handle == GizmoHandle.Center:
                var s_Moved = p_Point - m_StartPoint;
                Apply(Matrix4x4.CreateScale(MathF.Max(1f + (s_Moved.X - s_Moved.Y) * c_UniformScaleSpeed, c_MinScale)), p_Local: true);
                break;

            case GizmoMode.Scale:
                // How far along the axis the cursor is now, relative to where it grabbed.
                var s_Start = Vector3.Dot(m_StartPosition - m_Frame.Pivot, s_Direction);
                if (MathF.Abs(s_Start) < 1e-6f || GetDragPosition(p_Projection.GetRay(p_Point)) is not { } s_Current)
                    break;

                var s_Factor = MathF.Max(Vector3.Dot(s_Current - m_Frame.Pivot, s_Direction) / s_Start, c_MinScale);
                var s_Scale = Vector3.One;
                s_Scale[s_Axis] = s_Factor;
                Apply(Matrix4x4.CreateScale(s_Scale), p_Local: true);
                break;
        }
    }

    /// <summary>
    /// Puts every object back where it was when the drag began.
    /// </summary>
    public void Cancel()
    {
        foreach (var (s_Object, s_Transform) in m_Originals)
            s_Object.Transform = s_Transform;
    }

    /// <summary>
    /// Applies a change to every object's original transform: in its own space (before it), or in
    /// world space (after it).
    /// </summary>
    private void Apply(Matrix4x4 p_Change, bool p_Local)
    {
        foreach (var (s_Object, s_Original) in m_Originals)
            s_Object.Transform = p_Local ? p_Change * s_Original : s_Original * p_Change;
    }

    /// <summary>
    /// Where the cursor's ray meets the dragged axis (the point of the axis nearest to the ray) or plane;
    /// null when the ray runs along the axis or the plane, so no position can be read.
    /// </summary>
    private Vector3? GetDragPosition(Ray p_Ray)
    {
        var s_Pivot = m_Frame.Pivot;
        var s_Normal = m_Frame.GetAxis(Gizmo.GetAxis(Handle));

        if (Handle is GizmoHandle.XY or GizmoHandle.XZ or GizmoHandle.YZ)
        {
            var s_Facing = Vector3.Dot(p_Ray.Direction, s_Normal);
            if (MathF.Abs(s_Facing) < 1e-4f)
                return null;

            return p_Ray.Origin + p_Ray.Direction * (Vector3.Dot(s_Pivot - p_Ray.Origin, s_Normal) / s_Facing);
        }

        // Closest points of two lines: the axis (pivot + a * t) and the ray.
        var s_Alignment = Vector3.Dot(s_Normal, p_Ray.Direction);
        var s_Denominator = 1f - s_Alignment * s_Alignment;
        if (s_Denominator < 1e-4f)
            return null;

        var s_ToPivot = s_Pivot - p_Ray.Origin;
        var s_T = (s_Alignment * Vector3.Dot(p_Ray.Direction, s_ToPivot) - Vector3.Dot(s_Normal, s_ToPivot)) / s_Denominator;
        return s_Pivot + s_Normal * s_T;
    }

    /// <summary>
    /// The screen direction in which the grabbed point of the ring moves when it turns by a positive angle.
    /// Dragging along it turns the ring, which works whichever way the ring faces the camera.
    /// </summary>
    private Vector2 GetRingTangent(ViewportProjection p_Projection, Vector3 p_HitPoint)
    {
        var s_Axis = m_Frame.GetAxis(Gizmo.GetAxis(Handle));
        var s_Tangent = Vector3.Cross(s_Axis, p_HitPoint - m_Frame.Pivot);
        if (s_Tangent.LengthSquared() > 1e-12f &&
            p_Projection.TryProject(p_HitPoint, out var s_From) &&
            p_Projection.TryProject(p_HitPoint + Vector3.Normalize(s_Tangent) * (m_Frame.Size * 0.2f), out var s_To) &&
            Vector2.Distance(s_From, s_To) > 1f)
            return Vector2.Normalize(s_To - s_From);

        // The ring is seen edge-on at that point: drag right to turn it.
        return Vector2.UnitX;
    }
}

/// <summary>An object a gizmo drag moved: its transform before and after.</summary>
public sealed record ObjectMove(SceneObject Object, Matrix4x4 Before, Matrix4x4 After);
