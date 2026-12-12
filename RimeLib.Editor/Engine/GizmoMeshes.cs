using System;
using System.Collections.Generic;
using System.Numerics;

namespace RimeLib.Editor.Engine;

/// <summary>
/// The parts of the transform gizmo, built once in gizmo space: unit length, with the gizmo's X, Y
/// and Z axes along world X, Y and Z. Each part comes in its own colour and in the highlight colour.
/// The sizes here are what <see cref="Gizmo"/> hit-tests against.
/// </summary>
internal static class GizmoMeshes
{
    public const float AxisStart = 0.15f; // the handles leave the centre free
    public const float PlaneMin = 0.25f;
    public const float PlaneMax = 0.45f;
    public const float RingRadius = 1f;

    private static readonly Vector3 s_HighlightColor = new(1f, 0.85f, 0.1f);
    private static readonly Vector3 s_CenterColor = new(0.85f);
    private static readonly Vector3[] s_AxisColors =
    [
        new(0.9f, 0.2f, 0.2f),
        new(0.3f, 0.8f, 0.25f),
        new(0.2f, 0.4f, 1f),
    ];

    private static readonly Dictionary<(GizmoMode, GizmoHandle, bool), Mesh> s_Meshes = [];

    public static IReadOnlyList<GizmoHandle> GetHandles(GizmoMode p_Mode) => p_Mode switch
    {
        GizmoMode.Translate => [GizmoHandle.X, GizmoHandle.Y, GizmoHandle.Z, GizmoHandle.XY, GizmoHandle.XZ, GizmoHandle.YZ],
        GizmoMode.Rotate => [GizmoHandle.X, GizmoHandle.Y, GizmoHandle.Z],
        _ => [GizmoHandle.X, GizmoHandle.Y, GizmoHandle.Z, GizmoHandle.Center],
    };

    public static Mesh Get(GizmoMode p_Mode, GizmoHandle p_Handle, bool p_Highlighted)
    {
        if (!s_Meshes.TryGetValue((p_Mode, p_Handle, p_Highlighted), out var s_Mesh))
        {
            var s_Color = p_Highlighted ? s_HighlightColor
                : p_Handle == GizmoHandle.Center ? s_CenterColor
                : s_AxisColors[Gizmo.GetAxis(p_Handle)];
            s_Meshes[(p_Mode, p_Handle, p_Highlighted)] = s_Mesh = Create(p_Mode, p_Handle, s_Color);
        }

        return s_Mesh;
    }

    private static Mesh Create(GizmoMode p_Mode, GizmoHandle p_Handle, Vector3 p_Color)
    {
        var s_Builder = new Builder();

        if (p_Handle == GizmoHandle.Center)
        {
            s_Builder.AddBox(Vector3.Zero, new Vector3(0.14f), p_Color, Matrix4x4.Identity);
            return s_Builder.Build();
        }

        if (p_Handle is GizmoHandle.XY or GizmoHandle.XZ or GizmoHandle.YZ)
        {
            // A square between the two axes of the plane, coloured like the axis it is perpendicular to.
            var s_Normal = Gizmo.GetAxis(p_Handle);
            var s_U = Gizmo.Unit((s_Normal + 1) % 3);
            var s_V = Gizmo.Unit((s_Normal + 2) % 3);
            s_Builder.AddQuad(s_U * PlaneMin + s_V * PlaneMin, s_U * PlaneMax + s_V * PlaneMin,
                s_U * PlaneMax + s_V * PlaneMax, s_U * PlaneMin + s_V * PlaneMax, p_Color);
            return s_Builder.Build();
        }

        // Axis parts are built along X, then turned onto their axis.
        var s_ToAxis = AlongAxis(Gizmo.GetAxis(p_Handle));
        switch (p_Mode)
        {
            case GizmoMode.Translate:
                s_Builder.AddBox(new Vector3((AxisStart + 0.82f) / 2, 0, 0), new Vector3(0.82f - AxisStart, 0.025f, 0.025f), p_Color, s_ToAxis);
                s_Builder.AddCone(0.8f, 1f, 0.06f, p_Color, s_ToAxis);
                break;
            case GizmoMode.Rotate:
                s_Builder.AddTorus(RingRadius, 0.02f, p_Color, s_ToAxis);
                break;
            default:
                s_Builder.AddBox(new Vector3((AxisStart + 0.9f) / 2, 0, 0), new Vector3(0.9f - AxisStart, 0.025f, 0.025f), p_Color, s_ToAxis);
                s_Builder.AddBox(new Vector3(0.95f, 0, 0), new Vector3(0.1f), p_Color, s_ToAxis);
                break;
        }

        return s_Builder.Build();
    }

    /// <summary>
    /// Turns X onto the given axis (a cyclic permutation of the axes, so handedness is kept).
    /// </summary>
    private static Matrix4x4 AlongAxis(int p_Axis) => p_Axis switch
    {
        1 => new Matrix4x4(0, 1, 0, 0, 0, 0, 1, 0, 1, 0, 0, 0, 0, 0, 0, 1),
        2 => new Matrix4x4(0, 0, 1, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1),
        _ => Matrix4x4.Identity,
    };

    private sealed class Builder
    {
        private const int c_Sides = 16;
        private const int c_RingSegments = 64;
        private const int c_TubeSides = 8;

        private readonly List<Vertex> m_Vertices = [];
        private readonly List<uint> m_Indices = [];

        public Mesh Build() => new([.. m_Vertices], [.. m_Indices]);

        public void AddBox(Vector3 p_Center, Vector3 p_Size, Vector3 p_Color, Matrix4x4 p_Transform)
        {
            var s_Cube = Mesh.CreateCube(1f, p_Color);
            Append(s_Cube, Matrix4x4.CreateScale(p_Size) * Matrix4x4.CreateTranslation(p_Center) * p_Transform);
        }

        /// <summary>
        /// A cone along X, its base at <paramref name="p_Start"/> and its tip at <paramref name="p_End"/>.
        /// </summary>
        public void AddCone(float p_Start, float p_End, float p_Radius, Vector3 p_Color, Matrix4x4 p_Transform)
        {
            var s_Tip = new Vector3(p_End, 0, 0);
            var s_Centre = new Vector3(p_Start, 0, 0);

            for (var i = 0; i < c_Sides; i++)
            {
                var (s_Dir0, s_Dir1) = (RingDirection(i, c_Sides), RingDirection(i + 1, c_Sides));
                var s_Normal = Vector3.Normalize(RingDirection(i + 0.5f, c_Sides) * (p_End - p_Start) + Vector3.UnitX * p_Radius);
                var s_First = (uint)m_Vertices.Count;

                AddVertex(s_Centre + s_Dir0 * p_Radius, s_Normal, p_Color, p_Transform);
                AddVertex(s_Centre + s_Dir1 * p_Radius, s_Normal, p_Color, p_Transform);
                AddVertex(s_Tip, s_Normal, p_Color, p_Transform);
                AddVertex(s_Centre, -Vector3.UnitX, p_Color, p_Transform);
                AddVertex(s_Centre + s_Dir0 * p_Radius, -Vector3.UnitX, p_Color, p_Transform);
                AddVertex(s_Centre + s_Dir1 * p_Radius, -Vector3.UnitX, p_Color, p_Transform);
                m_Indices.AddRange([s_First, s_First + 1, s_First + 2, s_First + 3, s_First + 5, s_First + 4]);
            }
        }

        /// <summary>
        /// A ring around X (in the YZ plane).
        /// </summary>
        public void AddTorus(float p_Radius, float p_Tube, Vector3 p_Color, Matrix4x4 p_Transform)
        {
            var s_First = (uint)m_Vertices.Count;
            for (var i = 0; i < c_RingSegments; i++)
            {
                var s_Outward = RingDirection(i, c_RingSegments);
                for (var j = 0; j < c_TubeSides; j++)
                {
                    var s_Angle = j * MathF.Tau / c_TubeSides;
                    var s_Normal = s_Outward * MathF.Cos(s_Angle) + Vector3.UnitX * MathF.Sin(s_Angle);
                    AddVertex(s_Outward * p_Radius + s_Normal * p_Tube, s_Normal, p_Color, p_Transform);
                }
            }

            for (var i = 0; i < c_RingSegments; i++)
            {
                for (var j = 0; j < c_TubeSides; j++)
                {
                    uint Index(int p_I, int p_J) => s_First + (uint)(p_I % c_RingSegments * c_TubeSides + p_J % c_TubeSides);
                    m_Indices.AddRange([Index(i, j), Index(i + 1, j), Index(i + 1, j + 1), Index(i, j), Index(i + 1, j + 1), Index(i, j + 1)]);
                }
            }
        }

        /// <summary>
        /// A flat, unlit quad.
        /// </summary>
        public void AddQuad(Vector3 p_A, Vector3 p_B, Vector3 p_C, Vector3 p_D, Vector3 p_Color)
        {
            var s_First = (uint)m_Vertices.Count;
            foreach (var s_Corner in (ReadOnlySpan<Vector3>)[p_A, p_B, p_C, p_D])
                m_Vertices.Add(new Vertex(s_Corner, Vector3.Zero, p_Color));

            m_Indices.AddRange([s_First, s_First + 1, s_First + 2, s_First, s_First + 2, s_First + 3]);
        }

        private void Append(Mesh p_Mesh, Matrix4x4 p_Transform)
        {
            var s_First = (uint)m_Vertices.Count;
            foreach (var s_Vertex in p_Mesh.Vertices)
                AddVertex(s_Vertex.Position, s_Vertex.Normal, s_Vertex.Color, p_Transform);
            foreach (var s_Index in p_Mesh.Indices)
                m_Indices.Add(s_First + s_Index);
        }

        private void AddVertex(Vector3 p_Position, Vector3 p_Normal, Vector3 p_Color, Matrix4x4 p_Transform)
        {
            var s_Normal = Vector3.TransformNormal(p_Normal, p_Transform);
            m_Vertices.Add(new Vertex(Vector3.Transform(p_Position, p_Transform),
                s_Normal == Vector3.Zero ? s_Normal : Vector3.Normalize(s_Normal), p_Color));
        }

        /// <summary>
        /// A unit direction in the YZ plane, step <paramref name="p_Step"/> of <paramref name="p_Steps"/> around X.
        /// </summary>
        private static Vector3 RingDirection(float p_Step, int p_Steps)
        {
            var s_Angle = p_Step * MathF.Tau / p_Steps;
            return new Vector3(0, MathF.Cos(s_Angle), MathF.Sin(s_Angle));
        }
    }
}
