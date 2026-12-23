using System.Numerics;

namespace RimeLib.Serialization.Conversion;

/// <summary>
/// A hinge that hangs an object on the world, for an engine that keeps it in the object's physics
/// resource: its frame in the object's space and, where it has limits, its angles in degrees.
/// </summary>
/// <param name="Asset">The name of the physics resource.</param>
/// <param name="Axis">What the object turns about.</param>
/// <param name="Up">A direction across the axis.</param>
public sealed record WorldHinge(string Asset, Vector3 Pivot, Vector3 Axis, Vector3 Up, (float Min, float Max)? Limits, float Friction)
{
    private const float c_Tolerance = 1e-3f;

    /// <summary>Whether it hangs its object as another does, but for the rounding of where each object is placed.</summary>
    public bool HangsAs(WorldHinge p_Other) => Vector3.Distance(Pivot, p_Other.Pivot) < c_Tolerance && Vector3.Distance(Axis, p_Other.Axis) < c_Tolerance
        && Vector3.Distance(Up, p_Other.Up) < c_Tolerance && Limits == p_Other.Limits && Friction == p_Other.Friction;
}
