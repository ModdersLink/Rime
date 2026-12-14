using System;
using System.Collections.Generic;
using System.Numerics;

namespace RimeLib.Editor.Engine;

public readonly record struct Ray(Vector3 Origin, Vector3 Direction);

/// <summary>
/// Finds the objects at a point or inside a rectangle of a viewport. Points and rectangles are in
/// viewport pixels, (0, 0) top-left. Helpers (such as the grid) and line meshes are never picked.
/// </summary>
public static class Picking
{
    /// <summary>
    /// The ray from the camera through a point of the viewport.
    /// </summary>
    public static Ray GetRay(Camera p_Camera, Vector2 p_Point, Vector2 p_ViewportSize)
    {
        var s_ViewProjection = p_Camera.View * p_Camera.GetProjection(p_ViewportSize.X / p_ViewportSize.Y);
        Matrix4x4.Invert(s_ViewProjection, out var s_Inverse);

        // The projection flips Y for Vulkan, so normalised device Y already points down like pixels do.
        var s_Ndc = p_Point / p_ViewportSize * 2f - Vector2.One;
        // Reversed-Z: depth 1 is the near plane, and 0 is infinitely far in perspective, so take a point between.
        var s_Near = Unproject(new Vector3(s_Ndc, 1f), s_Inverse);
        var s_Further = Unproject(new Vector3(s_Ndc, 0.5f), s_Inverse);
        return new Ray(s_Near, Vector3.Normalize(s_Further - s_Near));
    }

    /// <summary>
    /// The nearest object the ray hits, tested against its triangles.
    /// </summary>
    public static SceneObject? Pick(Scene p_Scene, Ray p_Ray)
    {
        SceneObject? s_Nearest = null;
        var s_NearestDistance = float.MaxValue;

        foreach (var s_Object in p_Scene.Objects)
        {
            if (!IsPickable(s_Object) || !Matrix4x4.Invert(s_Object.Transform, out var s_ToObject))
                continue;

            // In object space the ray keeps its parameter, so distances compare across objects.
            var s_Local = new Ray(Vector3.Transform(p_Ray.Origin, s_ToObject), Vector3.TransformNormal(p_Ray.Direction, s_ToObject));
            if (IntersectBox(s_Local, s_Object.Mesh.Bounds) is not { } s_BoxDistance || s_BoxDistance >= s_NearestDistance)
                continue;

            if (IntersectMesh(s_Local, s_Object.Mesh) is { } s_Distance && s_Distance < s_NearestDistance)
            {
                s_Nearest = s_Object;
                s_NearestDistance = s_Distance;
            }
        }

        return s_Nearest;
    }

    /// <summary>
    /// The objects whose bounds are at least partly inside the rectangle, as seen by the camera.
    /// </summary>
    public static List<SceneObject> InRectangle(Scene p_Scene, Camera p_Camera, Vector2 p_Min, Vector2 p_Max,
        Vector2 p_ViewportSize)
    {
        // Stretch the projection so the rectangle fills clip space: its frustum is then the camera's,
        // and Gribb-Hartmann plane extraction gives the rectangle's planes.
        var s_NdcMin = p_Min / p_ViewportSize * 2f - Vector2.One;
        var s_NdcMax = Vector2.Max(p_Max / p_ViewportSize * 2f - Vector2.One, s_NdcMin + new Vector2(1e-4f));
        var s_Scale = new Vector2(2f) / (s_NdcMax - s_NdcMin);
        var s_Offset = -(s_NdcMin + s_NdcMax) / (s_NdcMax - s_NdcMin);
        var s_ToRectangle = Matrix4x4.Identity with
        {
            M11 = s_Scale.X, M41 = s_Offset.X,
            M22 = s_Scale.Y, M42 = s_Offset.Y,
        };
        var s_ViewProjection = p_Camera.View * p_Camera.GetProjection(p_ViewportSize.X / p_ViewportSize.Y) * s_ToRectangle;

        var s_Result = new List<SceneObject>();
        Span<Vector4> s_Planes = stackalloc Vector4[6];
        foreach (var s_Object in p_Scene.Objects)
        {
            if (!IsPickable(s_Object))
                continue;

            // The planes in the object's own space test its exact (oriented) bounds.
            GetFrustumPlanes(s_Object.Transform * s_ViewProjection, s_Planes);
            if (IsBoxInside(s_Object.Mesh.Bounds, s_Planes))
                s_Result.Add(s_Object);
        }

        return s_Result;
    }

    private static bool IsPickable(SceneObject p_Object) =>
        !p_Object.IsHelper && p_Object.IsVisible && p_Object.Opacity > 0 && p_Object.Mesh.Topology == MeshTopology.Triangles && !p_Object.Mesh.Bounds.IsEmpty;

    private static Vector3 Unproject(Vector3 p_Ndc, Matrix4x4 p_InverseViewProjection)
    {
        var s_Point = Vector4.Transform(new Vector4(p_Ndc, 1f), p_InverseViewProjection);
        return new Vector3(s_Point.X, s_Point.Y, s_Point.Z) / s_Point.W;
    }

    /// <summary>
    /// Distance along the ray to the box (0 when the ray starts inside it), or null when it misses.
    /// </summary>
    private static float? IntersectBox(Ray p_Ray, BoundingBox p_Box)
    {
        var s_Inverse = Vector3.One / p_Ray.Direction;
        var s_T1 = (p_Box.Min - p_Ray.Origin) * s_Inverse;
        var s_T2 = (p_Box.Max - p_Ray.Origin) * s_Inverse;
        var s_Near = Vector3.Min(s_T1, s_T2);
        var s_Far = Vector3.Max(s_T1, s_T2);

        var s_Enter = MathF.Max(MathF.Max(s_Near.X, s_Near.Y), s_Near.Z);
        var s_Exit = MathF.Min(MathF.Min(s_Far.X, s_Far.Y), s_Far.Z);
        return s_Exit >= MathF.Max(s_Enter, 0f) ? MathF.Max(s_Enter, 0f) : null;
    }

    /// <summary>
    /// Distance along the ray to the nearest triangle (either side), or null when it misses all of them.
    /// </summary>
    private static float? IntersectMesh(Ray p_Ray, Mesh p_Mesh)
    {
        float? s_Nearest = null;
        var s_Indices = p_Mesh.Indices;
        var s_Vertices = p_Mesh.Vertices;

        for (var i = 0; i + 2 < s_Indices.Length; i += 3)
        {
            var s_Distance = IntersectTriangle(p_Ray,
                s_Vertices[s_Indices[i]].Position,
                s_Vertices[s_Indices[i + 1]].Position,
                s_Vertices[s_Indices[i + 2]].Position);

            if (s_Distance < (s_Nearest ?? float.MaxValue))
                s_Nearest = s_Distance;
        }

        return s_Nearest;
    }

    /// <summary>
    /// Möller-Trumbore ray-triangle intersection.
    /// </summary>
    private static float? IntersectTriangle(Ray p_Ray, Vector3 p_A, Vector3 p_B, Vector3 p_C)
    {
        var s_Edge1 = p_B - p_A;
        var s_Edge2 = p_C - p_A;
        var s_P = Vector3.Cross(p_Ray.Direction, s_Edge2);
        var s_Determinant = Vector3.Dot(s_Edge1, s_P);
        if (MathF.Abs(s_Determinant) < 1e-12f)
            return null;

        var s_InverseDeterminant = 1f / s_Determinant;
        var s_ToOrigin = p_Ray.Origin - p_A;
        var s_U = Vector3.Dot(s_ToOrigin, s_P) * s_InverseDeterminant;
        if (s_U is < 0f or > 1f)
            return null;

        var s_Q = Vector3.Cross(s_ToOrigin, s_Edge1);
        var s_V = Vector3.Dot(p_Ray.Direction, s_Q) * s_InverseDeterminant;
        if (s_V < 0f || s_U + s_V > 1f)
            return null;

        var s_Distance = Vector3.Dot(s_Edge2, s_Q) * s_InverseDeterminant;
        return s_Distance >= 0f ? s_Distance : null;
    }

    /// <summary>
    /// The six planes of the frustum a matrix projects to clip space (Vulkan: depth 0..1), as
    /// (normal, distance) with the inside where dot(normal, p) + distance >= 0.
    /// </summary>
    private static void GetFrustumPlanes(Matrix4x4 p_Matrix, Span<Vector4> p_Planes)
    {
        // Row-vector convention: clip = v * M, so each clip coordinate is v dotted with a column.
        var s_X = new Vector4(p_Matrix.M11, p_Matrix.M21, p_Matrix.M31, p_Matrix.M41);
        var s_Y = new Vector4(p_Matrix.M12, p_Matrix.M22, p_Matrix.M32, p_Matrix.M42);
        var s_Z = new Vector4(p_Matrix.M13, p_Matrix.M23, p_Matrix.M33, p_Matrix.M43);
        var s_W = new Vector4(p_Matrix.M14, p_Matrix.M24, p_Matrix.M34, p_Matrix.M44);

        p_Planes[0] = s_W + s_X;
        p_Planes[1] = s_W - s_X;
        p_Planes[2] = s_W + s_Y;
        p_Planes[3] = s_W - s_Y;
        p_Planes[4] = s_Z;
        p_Planes[5] = s_W - s_Z;
    }

    private static bool IsBoxInside(BoundingBox p_Box, ReadOnlySpan<Vector4> p_Planes)
    {
        foreach (var s_Plane in p_Planes)
        {
            // The corner furthest along the plane's normal; if even it is outside, the whole box is.
            var s_Corner = new Vector3(
                s_Plane.X >= 0 ? p_Box.Max.X : p_Box.Min.X,
                s_Plane.Y >= 0 ? p_Box.Max.Y : p_Box.Min.Y,
                s_Plane.Z >= 0 ? p_Box.Max.Z : p_Box.Min.Z);

            if (Vector3.Dot(new Vector3(s_Plane.X, s_Plane.Y, s_Plane.Z), s_Corner) + s_Plane.W < 0)
                return false;
        }

        return true;
    }
}
