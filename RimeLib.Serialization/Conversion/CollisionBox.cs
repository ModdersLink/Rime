using System.Collections.Generic;
using System.Numerics;

namespace RimeLib.Serialization.Conversion;

/// <summary>A solid box of a level that nothing is drawn for, such as a wall around its edge.</summary>
/// <param name="Right">The box's first axis, of length 1, as the other two are.</param>
/// <param name="HalfExtents">Half the box's size along each of its axes.</param>
public sealed record CollisionBox(Vector3 Right, Vector3 Up, Vector3 Forward, Vector3 Centre, Vector3 HalfExtents);

/// <summary>The boxes a source engine has as entities of their own.</summary>
public interface ICollisionBoxes : IEngineInterface
{
    /// <summary>The boxes a world part of the source places, in its space.</summary>
    IReadOnlyList<CollisionBox> Of(DatabasePartitionBase p_Partition);
}
