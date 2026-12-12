using System;
using System.Numerics;

namespace RimeLib.Editor.Engine;

/// <summary>
/// A camera seen through a viewport of a given size: converts between world positions and viewport
/// pixels ((0, 0) top-left).
/// </summary>
public readonly record struct ViewportProjection
{
    public ViewportProjection(Camera p_Camera, Vector2 p_Size)
    {
        Camera = p_Camera;
        Size = p_Size;
        ViewProjection = p_Camera.View * p_Camera.GetProjection(p_Size.X / p_Size.Y);
    }

    public Camera Camera { get; }
    public Vector2 Size { get; }
    public Matrix4x4 ViewProjection { get; }

    public Ray GetRay(Vector2 p_Point) => Picking.GetRay(Camera, p_Point, Size);

    /// <summary>
    /// The pixel a world position lands on; false when it is behind the camera.
    /// </summary>
    public bool TryProject(Vector3 p_World, out Vector2 p_Pixel)
    {
        var s_Clip = Vector4.Transform(new Vector4(p_World, 1f), ViewProjection);
        if (s_Clip.W <= 1e-6f)
        {
            p_Pixel = default;
            return false;
        }

        // The projection flips Y for Vulkan, so normalised device Y already points down like pixels do.
        p_Pixel = (new Vector2(s_Clip.X, s_Clip.Y) / s_Clip.W + Vector2.One) * 0.5f * Size;
        return true;
    }

    /// <summary>
    /// How many world units one pixel covers at a world position (zero or less when it is behind the camera).
    /// </summary>
    public float GetWorldPerPixel(Vector3 p_World)
    {
        var s_ViewHeight = Camera.IsOrthographic
            ? Camera.OrthographicSize
            : 2f * Vector3.Dot(p_World - Camera.Position, Camera.Forward) * MathF.Tan(Camera.FieldOfView * 0.5f);
        return s_ViewHeight / Size.Y;
    }
}
