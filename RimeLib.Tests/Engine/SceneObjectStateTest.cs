using System.Numerics;
using RimeLib.Editor.Engine;
using Xunit;

namespace RimeLib.Tests.Engine;

/// <summary>Visibility, opacity and locking of scene objects, and batched scene changes.</summary>
public class SceneObjectStateTest
{
    private static readonly Vector2 s_Size = EngineTestScene.ViewportSize;

    [Fact]
    public void HiddenOrTransparentObjects_AreNotPicked()
    {
        var (s_Scene, s_Cube) = EngineTestScene.Create();
        var s_Camera = EngineTestScene.CameraOn(ViewportKind.Perspective, s_Cube);
        var s_Ray = Picking.GetRay(s_Camera, s_Size / 2, s_Size);

        s_Cube.IsVisible = false;
        Assert.Null(Picking.Pick(s_Scene, s_Ray));
        Assert.Empty(Picking.InRectangle(s_Scene, s_Camera, Vector2.Zero, s_Size, s_Size));

        s_Cube.IsVisible = true;
        s_Cube.Opacity = 0;
        Assert.Null(Picking.Pick(s_Scene, s_Ray));

        // Partly transparent objects still pick.
        s_Cube.Opacity = 0.5f;
        Assert.Same(s_Cube, Picking.Pick(s_Scene, s_Ray));
    }

    [Fact]
    public void LockedObjects_HaveNoGizmo_AndDontMove()
    {
        var (_, s_Cube) = EngineTestScene.Create();
        var s_Other = new SceneObject("Other", s_Cube.Mesh, s_Cube.Transform * Matrix4x4.CreateTranslation(0.25f, 0, 0));
        var s_Selection = new Selection();
        s_Selection.Set([s_Cube, s_Other]);
        var s_Projection = new ViewportProjection(EngineTestScene.CameraOn(ViewportKind.Perspective, s_Cube), s_Size);
        var s_Gizmo = new Gizmo();

        s_Cube.IsLocked = true;
        Assert.Equal([s_Other], s_Selection.Movable);
        // The gizmo sits on the movable object only.
        Assert.Equal(s_Other.Transform.Translation, s_Gizmo.GetFrame(s_Selection, s_Projection)!.Value.Pivot);

        s_Other.IsLocked = true;
        Assert.Null(s_Gizmo.GetFrame(s_Selection, s_Projection));
    }

    [Fact]
    public void Opacity_IsClamped()
    {
        var (_, s_Cube) = EngineTestScene.Create();
        s_Cube.Opacity = 2;
        Assert.Equal(1f, s_Cube.Opacity);
        s_Cube.Opacity = -1;
        Assert.Equal(0f, s_Cube.Opacity);
    }

    [Fact]
    public void Batch_RaisesChangedOnce()
    {
        var (s_Scene, s_Cube) = EngineTestScene.Create();
        var s_Changes = 0;
        s_Scene.Changed += (_, _) => ++s_Changes;

        s_Scene.Batch(() =>
        {
            s_Cube.IsVisible = false;
            s_Cube.Opacity = 0.5f;
            s_Cube.IsLocked = true;
            s_Scene.AddRange([new SceneObject("A", s_Cube.Mesh, Matrix4x4.Identity), new SceneObject("B", s_Cube.Mesh, Matrix4x4.Identity)]);
        });

        Assert.Equal(1, s_Changes);
        Assert.Equal(2, s_Scene.RemoveAll(p_O => p_O.Name is "A" or "B"));
        Assert.Equal(2, s_Changes);
    }

    [Fact]
    public void Bounds_SkipHiddenObjects()
    {
        var (s_Scene, s_Cube) = EngineTestScene.Create();
        s_Scene.Add(new SceneObject("Far", s_Cube.Mesh, Matrix4x4.CreateTranslation(100, 0, 0)) { IsVisible = false });

        Assert.True(s_Scene.GetBounds().Max.X < 50);
    }
}
