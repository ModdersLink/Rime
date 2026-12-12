using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Editor.Engine;
using Xunit;

namespace RimeLib.Tests.Engine;

public class GizmoTest
{
    private const float c_Tolerance = 1e-4f;
    private static readonly Vector2 s_DragBy = new(40, -30);

    public static TheoryData<ViewportKind, GizmoMode> Cases()
    {
        var s_Cases = new TheoryData<ViewportKind, GizmoMode>();
        foreach (var s_Kind in Enum.GetValues<ViewportKind>())
        foreach (var s_Mode in Enum.GetValues<GizmoMode>())
            s_Cases.Add(s_Kind, s_Mode);
        return s_Cases;
    }

    /// <summary>
    /// Handles seen edge-on in each orthographic view: an axis pointing at the camera or a plane
    /// seen side-on. These are neither drawn nor grabbable. Rings stay grabbable edge-on.
    /// </summary>
    private static readonly Dictionary<ViewportKind, GizmoHandle[]> s_EdgeOn = new()
    {
        [ViewportKind.Perspective] = [],
        [ViewportKind.Top] = [GizmoHandle.Y, GizmoHandle.XY, GizmoHandle.YZ],   // looks down -Y
        [ViewportKind.Front] = [GizmoHandle.Z, GizmoHandle.XZ, GizmoHandle.YZ], // looks down -Z
        [ViewportKind.Left] = [GizmoHandle.X, GizmoHandle.XY, GizmoHandle.XZ],  // looks down +X
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void EveryHandleFacingTheView_IsHitWhereItIsDrawn(ViewportKind p_Kind, GizmoMode p_Mode)
    {
        var (s_Gizmo, s_Selection, s_Projection, s_Frame) = Setup(p_Kind, p_Mode);

        foreach (var s_Handle in HandlesOf(p_Mode))
        {
            if (p_Mode != GizmoMode.Rotate && s_EdgeOn[p_Kind].Contains(s_Handle))
                continue;

            Assert.True(s_Projection.TryProject(s_Frame.ToWorld(AimPoint(p_Mode, s_Handle)), out var s_Point));
            Assert.Equal(s_Handle, s_Gizmo.HitTest(s_Frame, s_Projection, s_Point, out _));
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void EdgeOnHandles_AreNotDrawn(ViewportKind p_Kind, GizmoMode p_Mode)
    {
        var (s_Gizmo, _, s_Projection, s_Frame) = Setup(p_Kind, p_Mode);
        var s_Drawn = s_Gizmo.GetDrawList(s_Frame, s_Projection, GizmoHandle.None).Count();
        var s_Expected = HandlesOf(p_Mode).Count(p_Handle => p_Mode == GizmoMode.Rotate || !s_EdgeOn[p_Kind].Contains(p_Handle));

        Assert.Equal(s_Expected, s_Drawn);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Dragging_ChangesOnlyWhatTheHandleControls_AndCancelRestores(ViewportKind p_Kind, GizmoMode p_Mode)
    {
        var (s_Gizmo, s_Selection, s_Projection, s_Frame) = Setup(p_Kind, p_Mode);
        var s_Cube = s_Selection.Objects.Single();
        var s_Original = s_Cube.Transform;
        Matrix4x4.Decompose(s_Original, out var s_Scale0, out var s_Rotation0, out var s_Position0);

        foreach (var s_Handle in HandlesOf(p_Mode))
        {
            if (p_Mode != GizmoMode.Rotate && s_EdgeOn[p_Kind].Contains(s_Handle))
                continue;

            Assert.True(s_Projection.TryProject(s_Frame.ToWorld(AimPoint(p_Mode, s_Handle)), out var s_Point));
            var s_Hit = s_Gizmo.HitTest(s_Frame, s_Projection, s_Point, out var s_HitPoint);
            var s_Drag = new GizmoDrag(p_Mode, s_Hit, s_Frame, s_Selection, s_Projection, s_Point, s_HitPoint);
            s_Drag.Update(s_Projection, s_Point + s_DragBy);

            Matrix4x4.Decompose(s_Cube.Transform, out var s_Scale, out var s_Rotation, out var s_Position);
            var s_Axis = Gizmo.GetAxis(s_Handle);

            switch (p_Mode)
            {
                case GizmoMode.Translate:
                    var s_Moved = s_Position - s_Position0;
                    Assert.True(s_Moved.Length() > c_Tolerance, $"{s_Handle} did not move the object");
                    if (s_Handle is GizmoHandle.X or GizmoHandle.Y or GizmoHandle.Z)
                        AssertOnly(s_Moved, s_Axis, $"{s_Handle} moved off its axis");
                    else
                        Assert.True(MathF.Abs(s_Moved[s_Axis]) < c_Tolerance, $"{s_Handle} moved off its plane");
                    AssertEqual(s_Scale0, s_Scale);
                    break;

                case GizmoMode.Rotate:
                    Assert.True(MathF.Abs(Quaternion.Dot(s_Rotation0, s_Rotation)) < 1 - 1e-6f, $"{s_Handle} did not rotate");
                    AssertEqual(s_Position0, s_Position); // rotates around its own pivot
                    AssertEqual(s_Scale0, s_Scale);
                    break;

                case GizmoMode.Scale when s_Handle == GizmoHandle.Center:
                    Assert.NotEqual(1f, s_Scale.X, 3);
                    AssertEqual(new Vector3(s_Scale.X), s_Scale);
                    break;

                case GizmoMode.Scale:
                    Assert.NotEqual(1f, s_Scale[s_Axis], 3);
                    var s_Others = s_Scale;
                    s_Others[s_Axis] = 1f;
                    AssertEqual(Vector3.One, s_Others);
                    AssertEqual(s_Position0, s_Position);
                    break;
            }

            s_Drag.Cancel();
            Assert.Equal(s_Original, s_Cube.Transform);
        }
    }

    [Fact]
    public void TransformChanges_RaiseSceneChanged()
    {
        var (s_Scene, s_Cube) = EngineTestScene.Create();
        var s_Changes = 0;
        s_Scene.Changed += (_, _) => s_Changes++;

        s_Cube.Transform = Matrix4x4.CreateTranslation(1, 0, 0);
        s_Cube.Transform = Matrix4x4.CreateTranslation(1, 0, 0); // unchanged

        Assert.Equal(1, s_Changes);
    }

    private static (Gizmo, Selection, ViewportProjection, GizmoFrame) Setup(ViewportKind p_Kind, GizmoMode p_Mode)
    {
        var (_, s_Cube) = EngineTestScene.Create();
        var s_Selection = new Selection();
        s_Selection.Set([s_Cube]);
        var s_Gizmo = new Gizmo { Mode = p_Mode };
        var s_Projection = new ViewportProjection(EngineTestScene.CameraOn(p_Kind, s_Cube), EngineTestScene.ViewportSize);
        var s_Frame = s_Gizmo.GetFrame(s_Selection, s_Projection) ?? throw new InvalidOperationException("No gizmo frame.");
        return (s_Gizmo, s_Selection, s_Projection, s_Frame);
    }

    private static GizmoHandle[] HandlesOf(GizmoMode p_Mode) => p_Mode switch
    {
        GizmoMode.Translate => [GizmoHandle.X, GizmoHandle.Y, GizmoHandle.Z, GizmoHandle.XY, GizmoHandle.XZ, GizmoHandle.YZ],
        GizmoMode.Rotate => [GizmoHandle.X, GizmoHandle.Y, GizmoHandle.Z],
        _ => [GizmoHandle.X, GizmoHandle.Y, GizmoHandle.Z, GizmoHandle.Center],
    };

    /// <summary>
    /// A point on the handle in gizmo space that only that handle covers: along an axis, inside a
    /// plane square, or on a ring halfway between two axes (where no other ring passes).
    /// </summary>
    private static Vector3 AimPoint(GizmoMode p_Mode, GizmoHandle p_Handle)
    {
        var s_Axis = Gizmo.GetAxis(p_Handle);
        var s_U = Gizmo.Unit((s_Axis + 1) % 3);
        var s_V = Gizmo.Unit((s_Axis + 2) % 3);

        return p_Handle switch
        {
            GizmoHandle.Center => Vector3.Zero,
            GizmoHandle.XY or GizmoHandle.XZ or GizmoHandle.YZ => (s_U + s_V) * 0.35f,
            _ when p_Mode == GizmoMode.Rotate => Vector3.Normalize(s_U + s_V),
            _ => Gizmo.Unit(s_Axis) * 0.6f,
        };
    }

    private static void AssertOnly(Vector3 p_Vector, int p_Axis, string p_Message)
    {
        for (var i = 0; i < 3; i++)
        {
            if (i != p_Axis)
                Assert.True(MathF.Abs(p_Vector[i]) < c_Tolerance, p_Message);
        }
    }

    private static void AssertEqual(Vector3 p_Expected, Vector3 p_Actual) =>
        Assert.True(Vector3.Distance(p_Expected, p_Actual) < c_Tolerance, $"expected {p_Expected}, got {p_Actual}");
}
