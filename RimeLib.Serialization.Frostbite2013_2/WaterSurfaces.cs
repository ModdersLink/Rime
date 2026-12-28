using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// Frostbite 2013.2's WaterInteractEntityData: a box of water that is its transform, one unit along each axis, whose top
/// the engine makes waves on. The surface is the top at rest; of a box that is turned, what its sides reach.
/// </summary>
public class WaterSurfaces : IWaterSurfaces
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public IReadOnlyList<WaterSurface> Of(DatabasePartitionBase p_Partition) => p_Partition.Instances.OfType<IWaterInteractEntityData>()
        .Where(p_W => ((IGameComponentEntityData)p_W).Enabled)
        .Select(p_W =>
        {
            var (s_Right, s_Up, s_Forward) = (ToVector(p_W.Transform.right) / 2, ToVector(p_W.Transform.up) / 2, ToVector(p_W.Transform.forward) / 2);
            var s_Top = ToVector(p_W.Transform.trans) + s_Up;
            var s_Reach = (Vector3.Abs(s_Right) + Vector3.Abs(s_Forward)) with { Y = 0 };
            return new WaterSurface(s_Top - s_Reach, s_Top + s_Reach, p_W.MaterialPair.Packed);
        })
        .ToList();

    private static Vector3 ToVector(IVec3 p_Value) => new(p_Value.x, p_Value.y, p_Value.z);
}
