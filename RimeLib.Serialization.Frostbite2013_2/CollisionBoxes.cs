using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// Frostbite 2013.2's OBBCollisionEntityData: the server makes a fixed body of a box without a material of each, which
/// soldiers and bullets stop at alike.
/// </summary>
public class CollisionBoxes : ICollisionBoxes
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public IReadOnlyList<CollisionBox> Of(DatabasePartitionBase p_Partition) => p_Partition.Instances.OfType<IOBBCollisionEntityData>()
        .Where(p_B => ((IGameComponentEntityData)p_B).Enabled)
        .Select(p_B => new CollisionBox(Axis(p_B.Transform.right), Axis(p_B.Transform.up), Axis(p_B.Transform.forward), ToVector(p_B.Transform.trans), ToVector(p_B.HalfExtents)))
        .ToList();

    /// <summary>The engine takes the scale out of the box's axes; its size is only in its extents.</summary>
    private static Vector3 Axis(IVec3 p_Value) => Vector3.Normalize(ToVector(p_Value));

    private static Vector3 ToVector(IVec3 p_Value) => new(p_Value.x, p_Value.y, p_Value.z);
}
