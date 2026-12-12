using System;
using System.Numerics;

namespace RimeLib.Editor.Engine;

/// <summary>
/// An axis-aligned bounding box. <see cref="Empty"/> contains nothing and is the identity for <see cref="Union"/>.
/// </summary>
public readonly record struct BoundingBox(Vector3 Min, Vector3 Max)
{
    public static readonly BoundingBox Empty = new(new Vector3(float.MaxValue), new Vector3(float.MinValue));

    public bool IsEmpty => Min.X > Max.X;
    public Vector3 Center => (Min + Max) * 0.5f;
    public float Radius => IsEmpty ? 0 : (Max - Min).Length() * 0.5f;

    public BoundingBox Include(Vector3 p_Point) => new(Vector3.Min(Min, p_Point), Vector3.Max(Max, p_Point));

    public BoundingBox Union(BoundingBox p_Other) => new(Vector3.Min(Min, p_Other.Min), Vector3.Max(Max, p_Other.Max));

    /// <summary>
    /// The box around this one's eight corners after <paramref name="p_Transform"/>.
    /// </summary>
    public BoundingBox Transform(Matrix4x4 p_Transform)
    {
        if (IsEmpty)
            return this;

        var s_Result = Empty;
        for (var i = 0; i < 8; i++)
        {
            var s_Corner = new Vector3(
                (i & 1) == 0 ? Min.X : Max.X,
                (i & 2) == 0 ? Min.Y : Max.Y,
                (i & 4) == 0 ? Min.Z : Max.Z);
            s_Result = s_Result.Include(Vector3.Transform(s_Corner, p_Transform));
        }

        return s_Result;
    }

    public static BoundingBox FromVertices(ReadOnlySpan<Vertex> p_Vertices)
    {
        var s_Result = Empty;
        foreach (var s_Vertex in p_Vertices)
            s_Result = s_Result.Include(s_Vertex.Position);

        return s_Result;
    }
}
