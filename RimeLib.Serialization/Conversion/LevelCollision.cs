using System.Collections.Generic;
using System.Numerics;

namespace RimeLib.Serialization.Conversion;

/// <summary>What the parts of a level collide with, and where soldiers stand from the start.</summary>
/// <param name="Placed">The physics assets, with where each is placed, for row vectors.</param>
public sealed record LevelCollision(IReadOnlyList<(string Asset, Matrix4x4 World)> Placed, IReadOnlyList<Vector3> Spawns);
