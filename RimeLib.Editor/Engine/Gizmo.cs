using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace RimeLib.Editor.Engine;

public enum GizmoMode
{
    Translate,
    Rotate,
    Scale,
}

/// <summary>
/// A part of the gizmo: an axis (arrow, ring or scale handle), a plane, or the centre (uniform scale).
/// </summary>
public enum GizmoHandle
{
    None,
    X,
    Y,
    Z,
    XY,
    XZ,
    YZ,
    Center,
}

/// <summary>
/// Where the gizmo is: its pivot, its orientation, and its size in world units.
/// </summary>
public readonly record struct GizmoFrame(Vector3 Pivot, Quaternion Rotation, float Size)
{
    public Matrix4x4 World =>
        Matrix4x4.CreateScale(Size) * Matrix4x4.CreateFromQuaternion(Rotation) * Matrix4x4.CreateTranslation(Pivot);

    /// <summary>
    /// The gizmo's axis 0, 1 or 2 (X, Y, Z) in world space.
    /// </summary>
    public Vector3 GetAxis(int p_Axis) => Vector3.Transform(Gizmo.Unit(p_Axis), Rotation);

    public Vector3 ToWorld(Vector3 p_Local) => Vector3.Transform(p_Local, World);
}

/// <summary>
/// The move / rotate / scale gizmo of the selected objects. Its mode is shared by every viewport;
/// each viewport places it (<see cref="GetFrame"/>) so it keeps the same size on screen, draws it, and
/// hit-tests it. Dragging a handle is a <see cref="GizmoDrag"/>.
/// <para>Translate and rotate work along the world axes. Scale works along each object's own axes;
/// with one object selected the gizmo shows those axes.</para>
/// </summary>
public sealed class Gizmo
{
    private const float c_SizeInPixels = 90f;
    private const float c_HitDistance = 8f; // pixels
    private const float c_CenterHitRadius = 10f;
    // Handles seen edge-on (an axis pointing at the camera, a plane seen side-on) are neither drawn nor
    // grabbable: they cannot be dragged meaningfully and would cover the handles behind them.
    private const float c_MinAxisLength = 12f; // pixels
    private const float c_MinPlaneArea = 30f; // square pixels
    private const int c_RingHitSegments = 48;

    private GizmoMode m_Mode;

    public event EventHandler? Changed;

    /// <summary>
    /// A drag ended with the mouse released (not cancelled). Whoever owns the moved objects turns the moves
    /// into one undoable command (the level does); objects nobody owns just stay where they were dragged.
    /// </summary>
    public event EventHandler<IReadOnlyList<ObjectMove>>? DragCompleted;

    /// <summary>Called by the viewport when a drag ends with the mouse released.</summary>
    public void Complete(GizmoDrag p_Drag)
    {
        var s_Moves = p_Drag.Moves.Where(p_M => p_M.Before != p_M.After).ToList();
        if (s_Moves.Count > 0)
            DragCompleted?.Invoke(this, s_Moves);
    }

    public GizmoMode Mode
    {
        get => m_Mode;
        set
        {
            if (m_Mode == value)
                return;

            m_Mode = value;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Where the gizmo of <paramref name="p_Selection"/> is in this view; null when nothing movable is selected
    /// or the pivot is behind the camera.
    /// </summary>
    public GizmoFrame? GetFrame(Selection p_Selection, ViewportProjection p_Projection)
    {
        // Locked objects stay put, so the gizmo only covers the movable ones.
        var s_Movable = p_Selection.Movable;
        if (s_Movable.Count == 0)
            return null;

        var s_Pivot = s_Movable.Aggregate(Vector3.Zero, (p_Sum, p_Object) => p_Sum + p_Object.Transform.Translation)
                      / s_Movable.Count;

        var s_WorldPerPixel = p_Projection.GetWorldPerPixel(s_Pivot);
        if (s_WorldPerPixel <= 0)
            return null;

        var s_Rotation = Quaternion.Identity;
        if (Mode == GizmoMode.Scale && s_Movable.Count == 1 &&
            Matrix4x4.Decompose(s_Movable[0].Transform, out _, out var s_ObjectRotation, out _))
            s_Rotation = s_ObjectRotation;

        return new GizmoFrame(s_Pivot, s_Rotation, s_WorldPerPixel * c_SizeInPixels);
    }

    /// <summary>
    /// The meshes to draw, with <paramref name="p_Highlighted"/> (hovered or dragged) in the highlight colour.
    /// </summary>
    public IEnumerable<MeshInstance> GetDrawList(GizmoFrame p_Frame, ViewportProjection p_Projection, GizmoHandle p_Highlighted)
    {
        var s_World = p_Frame.World;
        foreach (var s_Handle in GetVisibleHandles(p_Frame, p_Projection))
            yield return new MeshInstance(GizmoMeshes.Get(Mode, s_Handle, s_Handle == p_Highlighted), s_World);
    }

    /// <summary>
    /// The handle under a viewport point, or <see cref="GizmoHandle.None"/>. For a ring,
    /// <paramref name="p_HitPoint"/> is the point of the ring that was hit; otherwise the pivot.
    /// </summary>
    public GizmoHandle HitTest(GizmoFrame p_Frame, ViewportProjection p_Projection, Vector2 p_Point, out Vector3 p_HitPoint)
    {
        var s_Best = GizmoHandle.None;
        var s_BestDistance = c_HitDistance;
        p_HitPoint = p_Frame.Pivot;

        foreach (var s_Handle in GetVisibleHandles(p_Frame, p_Projection))
        {
            var s_HitPoint = p_Frame.Pivot;
            var s_Distance = s_Handle switch
            {
                GizmoHandle.Center => DistanceToCenter(p_Frame, p_Projection, p_Point),
                GizmoHandle.XY or GizmoHandle.XZ or GizmoHandle.YZ => DistanceToPlane(p_Frame, p_Projection, p_Point, GetAxis(s_Handle)),
                _ when Mode == GizmoMode.Rotate => DistanceToRing(p_Frame, p_Projection, p_Point, GetAxis(s_Handle), out s_HitPoint),
                _ => DistanceToAxis(p_Frame, p_Projection, p_Point, GetAxis(s_Handle)),
            };

            if (s_Distance < s_BestDistance)
            {
                s_Best = s_Handle;
                s_BestDistance = s_Distance;
                p_HitPoint = s_HitPoint;
            }
        }

        return s_Best;
    }

    private IEnumerable<GizmoHandle> GetVisibleHandles(GizmoFrame p_Frame, ViewportProjection p_Projection) =>
        GizmoMeshes.GetHandles(Mode).Where(p_Handle => !IsEdgeOn(p_Handle, p_Frame, p_Projection));

    private bool IsEdgeOn(GizmoHandle p_Handle, GizmoFrame p_Frame, ViewportProjection p_Projection)
    {
        switch (p_Handle)
        {
            case GizmoHandle.Center:
                return false;

            case GizmoHandle.XY or GizmoHandle.XZ or GizmoHandle.YZ:
                Span<Vector2> s_Corners = stackalloc Vector2[4];
                if (!TryProjectPlane(p_Frame, p_Projection, GetAxis(p_Handle), s_Corners))
                    return true;

                // Shoelace formula.
                var s_Area = 0f;
                for (var i = 0; i < 4; i++)
                    s_Area += s_Corners[i].X * s_Corners[(i + 1) % 4].Y - s_Corners[(i + 1) % 4].X * s_Corners[i].Y;
                return MathF.Abs(s_Area) * 0.5f < c_MinPlaneArea;

            // A ring seen edge-on is a line, which still turns the ring when dragged.
            case var _ when Mode == GizmoMode.Rotate:
                return false;

            default:
                return !TryProjectAxis(p_Frame, p_Projection, GetAxis(p_Handle), out var s_Start, out var s_End) ||
                       Vector2.Distance(s_Start, s_End) < c_MinAxisLength;
        }
    }

    /// <summary>
    /// The axis of an axis handle, or the normal axis of a plane handle: 0, 1 or 2.
    /// </summary>
    public static int GetAxis(GizmoHandle p_Handle) => p_Handle switch
    {
        GizmoHandle.Y or GizmoHandle.XZ => 1,
        GizmoHandle.Z or GizmoHandle.XY => 2,
        _ => 0,
    };

    public static Vector3 Unit(int p_Axis) => p_Axis switch
    {
        1 => Vector3.UnitY,
        2 => Vector3.UnitZ,
        _ => Vector3.UnitX,
    };

    private static float DistanceToCenter(GizmoFrame p_Frame, ViewportProjection p_Projection, Vector2 p_Point) =>
        p_Projection.TryProject(p_Frame.Pivot, out var s_Pivot) && Vector2.Distance(s_Pivot, p_Point) <= c_CenterHitRadius
            ? 0f
            : float.MaxValue;

    private static bool TryProjectAxis(GizmoFrame p_Frame, ViewportProjection p_Projection, int p_Axis,
        out Vector2 p_Start, out Vector2 p_End)
    {
        var s_Unit = Unit(p_Axis);
        p_End = default;
        return p_Projection.TryProject(p_Frame.ToWorld(s_Unit * GizmoMeshes.AxisStart), out p_Start) &&
               p_Projection.TryProject(p_Frame.ToWorld(s_Unit), out p_End);
    }

    private static bool TryProjectPlane(GizmoFrame p_Frame, ViewportProjection p_Projection, int p_Normal, Span<Vector2> p_Corners)
    {
        var s_U = Unit((p_Normal + 1) % 3);
        var s_V = Unit((p_Normal + 2) % 3);
        ReadOnlySpan<(float U, float V)> s_Local =
        [
            (GizmoMeshes.PlaneMin, GizmoMeshes.PlaneMin), (GizmoMeshes.PlaneMax, GizmoMeshes.PlaneMin),
            (GizmoMeshes.PlaneMax, GizmoMeshes.PlaneMax), (GizmoMeshes.PlaneMin, GizmoMeshes.PlaneMax),
        ];

        for (var i = 0; i < 4; i++)
        {
            if (!p_Projection.TryProject(p_Frame.ToWorld(s_U * s_Local[i].U + s_V * s_Local[i].V), out p_Corners[i]))
                return false;
        }

        return true;
    }

    private static float DistanceToAxis(GizmoFrame p_Frame, ViewportProjection p_Projection, Vector2 p_Point, int p_Axis) =>
        TryProjectAxis(p_Frame, p_Projection, p_Axis, out var s_Start, out var s_End)
            ? DistanceToSegment(p_Point, s_Start, s_End, out _)
            : float.MaxValue;

    private static float DistanceToPlane(GizmoFrame p_Frame, ViewportProjection p_Projection, Vector2 p_Point, int p_Normal)
    {
        Span<Vector2> s_Corners = stackalloc Vector2[4];
        if (!TryProjectPlane(p_Frame, p_Projection, p_Normal, s_Corners))
            return float.MaxValue;

        return IsInTriangle(p_Point, s_Corners[0], s_Corners[1], s_Corners[2]) ||
               IsInTriangle(p_Point, s_Corners[0], s_Corners[2], s_Corners[3])
            ? 0f
            : float.MaxValue;
    }

    private static float DistanceToRing(GizmoFrame p_Frame, ViewportProjection p_Projection, Vector2 p_Point, int p_Axis,
        out Vector3 p_HitPoint)
    {
        var s_U = Unit((p_Axis + 1) % 3);
        var s_V = Unit((p_Axis + 2) % 3);
        var s_Best = float.MaxValue;
        p_HitPoint = p_Frame.Pivot;

        Vector3 RingPoint(int p_Step)
        {
            var s_Angle = p_Step * MathF.Tau / c_RingHitSegments;
            return p_Frame.ToWorld((s_U * MathF.Cos(s_Angle) + s_V * MathF.Sin(s_Angle)) * GizmoMeshes.RingRadius);
        }

        for (var i = 0; i < c_RingHitSegments; i++)
        {
            var (s_A, s_B) = (RingPoint(i), RingPoint(i + 1));
            if (!p_Projection.TryProject(s_A, out var s_ScreenA) || !p_Projection.TryProject(s_B, out var s_ScreenB))
                continue;

            var s_Distance = DistanceToSegment(p_Point, s_ScreenA, s_ScreenB, out var s_T);
            if (s_Distance < s_Best)
            {
                s_Best = s_Distance;
                p_HitPoint = Vector3.Lerp(s_A, s_B, s_T);
            }
        }

        return s_Best;
    }

    private static float DistanceToSegment(Vector2 p_Point, Vector2 p_A, Vector2 p_B, out float p_T)
    {
        var s_Segment = p_B - p_A;
        var s_LengthSquared = s_Segment.LengthSquared();
        p_T = s_LengthSquared > 0 ? System.Math.Clamp(Vector2.Dot(p_Point - p_A, s_Segment) / s_LengthSquared, 0f, 1f) : 0f;
        return Vector2.Distance(p_Point, p_A + s_Segment * p_T);
    }

    private static bool IsInTriangle(Vector2 p_Point, Vector2 p_A, Vector2 p_B, Vector2 p_C)
    {
        static float Side(Vector2 p_P, Vector2 p_From, Vector2 p_To) =>
            (p_To.X - p_From.X) * (p_P.Y - p_From.Y) - (p_To.Y - p_From.Y) * (p_P.X - p_From.X);

        var (s_D1, s_D2, s_D3) = (Side(p_Point, p_A, p_B), Side(p_Point, p_B, p_C), Side(p_Point, p_C, p_A));
        var s_HasNegative = s_D1 < 0 || s_D2 < 0 || s_D3 < 0;
        var s_HasPositive = s_D1 > 0 || s_D2 > 0 || s_D3 > 0;
        return !(s_HasNegative && s_HasPositive);
    }
}
