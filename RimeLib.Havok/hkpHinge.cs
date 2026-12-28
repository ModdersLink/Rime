using System.Numerics;

namespace RimeLib.Havok;

/// <summary>A hinge between a physics resource's body and the world, in the body's space, its limits in radians.</summary>
/// <param name="Axis">What the body turns about.</param>
/// <param name="Up">A direction across the axis.</param>
public sealed record hkpHinge(Vector3 Pivot, Vector3 Axis, Vector3 Up, (float Min, float Max)? Limits, float Friction);
