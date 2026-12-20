using System.Collections.Generic;
using System.Numerics;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Conversion;

/// <summary>A point light an effect has beside its particles, such as a fire's glow on what is around it.</summary>
/// <param name="Instance">The instance the effect has it as, in the source.</param>
/// <param name="Color">Its color times its intensity.</param>
/// <param name="Curve">How bright it is over its lifetime, from 0 to 1: the factors of x³, x², x and 1.</param>
/// <param name="Range">What the curve is clamped to.</param>
/// <param name="Random">What the brightness is varied by.</param>
/// <param name="Lifetime">In seconds; a light that loops starts its curve again after it.</param>
public sealed record EffectLight(DataContainerId Instance, Vector3 Color, float Radius, System.Numerics.Vector4 Curve, (float Min, float Max) Range, (float Min, float Max) Random, float Lifetime, bool Loops);

/// <summary>The lights a source engine's effects have as entities of their own.</summary>
public interface IEffectLights : IEngineInterface
{
    IReadOnlyList<EffectLight> Of(DatabasePartitionBase p_Partition);
}
