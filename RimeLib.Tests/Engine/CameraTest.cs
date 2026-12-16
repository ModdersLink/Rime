using System;
using System.Numerics;
using RimeLib.Editor.Engine;
using Xunit;

namespace RimeLib.Tests.Engine;

public class CameraTest
{
    /// <summary>The depth a point at <paramref name="p_Distance"/> in front of the camera gets.</summary>
    private static float DepthAt(Camera p_Camera, float p_Distance)
    {
        var s_Point = p_Camera.Position + p_Camera.Forward * p_Distance;
        var s_Clip = Vector4.Transform(new Vector4(s_Point, 1), p_Camera.View * p_Camera.GetProjection(16f / 9f));
        return s_Clip.Z / s_Clip.W;
    }

    [Fact]
    public void Perspective_IsReversedZ_WithAFixedNearPlaneAndNoFarPlane()
    {
        var s_Camera = new Camera(ViewportKind.Perspective);

        Assert.Equal(1f, DepthAt(s_Camera, Camera.NearPlane), 4);
        Assert.True(DepthAt(s_Camera, 10f) > DepthAt(s_Camera, 100f));
        Assert.InRange(DepthAt(s_Camera, 1e6f), 0f, 1e-6f);
    }

    [Fact]
    public void Perspective_ClipPlanes_DontFollowTheZoom()
    {
        var s_Camera = new Camera(ViewportKind.Perspective);
        var s_Before = DepthAt(s_Camera, 1f);

        s_Camera.Zoom(50f);

        // Far from the target (500 m here) positions round a little more.
        Assert.Equal(s_Before, DepthAt(s_Camera, 1f), 3);
        Assert.Equal(1f, DepthAt(s_Camera, Camera.NearPlane), 3);
    }

    [Theory]
    [InlineData(ViewportKind.Top)]
    [InlineData(ViewportKind.Front)]
    public void Orthographic_IsReversedZ_AndSeesBehindTheCamera(ViewportKind p_Kind)
    {
        var s_Camera = new Camera(p_Kind);

        Assert.True(DepthAt(s_Camera, 10f) > DepthAt(s_Camera, 100f));
        Assert.InRange(DepthAt(s_Camera, -100f), 0f, 1f);
        Assert.InRange(DepthAt(s_Camera, Camera.OrthographicDepth - 1f), 0f, 1f);
    }

    [Fact]
    public void GetRay_StartsAtTheCamera_AndLooksForward()
    {
        var s_Camera = new Camera(ViewportKind.Perspective);
        var s_Size = new Vector2(1600, 900);

        var s_Ray = Picking.GetRay(s_Camera, s_Size / 2, s_Size);

        Assert.True(Vector3.Distance(s_Ray.Origin, s_Camera.Position) < Camera.NearPlane * 1.01f);
        Assert.True(Vector3.Dot(s_Ray.Direction, s_Camera.Forward) > 0.9999f);
    }

    [Fact]
    public void Fly_MovesInMetresPerSecond_WhateverTheZoom()
    {
        var s_Near = new Camera(ViewportKind.Perspective);
        var s_Far = new Camera(ViewportKind.Perspective);
        s_Far.Zoom(100f);
        var (s_NearStart, s_FarStart) = (s_Near.Position, s_Far.Position);

        s_Near.Fly(new Vector3(0, 0, 10), 0.5f);
        s_Far.Fly(new Vector3(0, 0, 10), 0.5f);

        Assert.Equal(5f, Vector3.Distance(s_NearStart, s_Near.Position), 3);
        Assert.Equal(5f, Vector3.Distance(s_FarStart, s_Far.Position), 3);
    }
}
