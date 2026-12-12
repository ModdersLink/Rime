using System;
using System.Linq;
using System.Numerics;
using RimeLib.Editor.Engine;
using Xunit;

namespace RimeLib.Tests.Engine;

public class PickingTest
{
    private static readonly Vector2 s_Size = EngineTestScene.ViewportSize;

    public static TheoryData<ViewportKind> Kinds()
    {
        var s_Kinds = new TheoryData<ViewportKind>();
        foreach (var s_Kind in Enum.GetValues<ViewportKind>())
            s_Kinds.Add(s_Kind);
        return s_Kinds;
    }

    [Theory]
    [MemberData(nameof(Kinds))]
    public void ClickOnCube_PicksCube(ViewportKind p_Kind)
    {
        var (s_Scene, s_Cube) = EngineTestScene.Create();
        var s_Camera = EngineTestScene.CameraOn(p_Kind, s_Cube);

        var s_Hit = Picking.Pick(s_Scene, Picking.GetRay(s_Camera, s_Size / 2, s_Size));

        Assert.Same(s_Cube, s_Hit);
    }

    [Theory]
    [MemberData(nameof(Kinds))]
    public void ClickOnEmptySpace_PicksNothing_EvenOverTheGrid(ViewportKind p_Kind)
    {
        var (s_Scene, s_Cube) = EngineTestScene.Create();
        var s_Camera = EngineTestScene.CameraOn(p_Kind, s_Cube);

        // The corner shows the grid (a helper) or the background; neither is pickable.
        Assert.Null(Picking.Pick(s_Scene, Picking.GetRay(s_Camera, new Vector2(5, 5), s_Size)));
    }

    [Theory]
    [MemberData(nameof(Kinds))]
    public void Rectangle_SelectsObjectsInside_AndNotOthers(ViewportKind p_Kind)
    {
        var (s_Scene, s_Cube) = EngineTestScene.Create();
        var s_Camera = EngineTestScene.CameraOn(p_Kind, s_Cube);

        var s_All = Picking.InRectangle(s_Scene, s_Camera, Vector2.Zero, s_Size, s_Size);
        var s_Centre = Picking.InRectangle(s_Scene, s_Camera, s_Size / 2 - new Vector2(5), s_Size / 2 + new Vector2(5), s_Size);
        var s_Corner = Picking.InRectangle(s_Scene, s_Camera, Vector2.Zero, new Vector2(10), s_Size);

        Assert.Equal([s_Cube], s_All);
        Assert.Equal([s_Cube], s_Centre);
        Assert.Empty(s_Corner);
    }

    [Fact]
    public void Click_PicksNearestObject()
    {
        var (s_Scene, s_Cube) = EngineTestScene.Create();
        var s_Behind = new SceneObject("Behind", s_Cube.Mesh, Matrix4x4.CreateTranslation(0, 0.5f, -5));
        s_Scene.Add(s_Behind);
        var s_Camera = EngineTestScene.CameraOn(ViewportKind.Front, s_Cube); // looks down -Z

        Assert.Same(s_Cube, Picking.Pick(s_Scene, Picking.GetRay(s_Camera, s_Size / 2, s_Size)));
        Assert.Equal(2, Picking.InRectangle(s_Scene, s_Camera, Vector2.Zero, s_Size, s_Size).Count);
    }

    [Fact]
    public void Click_HitsRotatedObjectByItsTriangles()
    {
        var (s_Scene, s_Cube) = EngineTestScene.Create();
        s_Cube.Transform = Matrix4x4.CreateRotationY(MathF.PI / 4) * Matrix4x4.CreateTranslation(0, 0.5f, 0);
        var s_Camera = EngineTestScene.CameraOn(ViewportKind.Top, s_Cube);
        var s_Projection = new ViewportProjection(s_Camera, s_Size);

        // A world point just inside the rotated cube's corner hits; one just outside (but inside its
        // axis-aligned world bounds) misses, so the test is against triangles, not bounds.
        Assert.True(s_Projection.TryProject(new Vector3(0.65f, 1f, 0), out var s_Inside));
        Assert.True(s_Projection.TryProject(new Vector3(0.6f, 1f, 0.6f), out var s_Outside));

        Assert.Same(s_Cube, Picking.Pick(s_Scene, s_Projection.GetRay(s_Inside)));
        Assert.Null(Picking.Pick(s_Scene, s_Projection.GetRay(s_Outside)));
    }
}
