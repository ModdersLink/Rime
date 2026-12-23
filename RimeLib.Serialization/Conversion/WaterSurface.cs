using System.Collections.Generic;
using System.Numerics;

namespace RimeLib.Serialization.Conversion;

/// <summary>A level stretch of water, its sides along the world's axes.</summary>
/// <param name="Min">Its corner of the least X and Z, at the height of the surface as the other is.</param>
/// <param name="Material">Its material, packed as the engine packs one.</param>
public sealed record WaterSurface(Vector3 Min, Vector3 Max, uint Material);

/// <summary>The water a source engine has as entities of their own.</summary>
public interface IWaterSurfaces : IEngineInterface
{
    /// <summary>The water a partition of the source places, in its space.</summary>
    IReadOnlyList<WaterSurface> Of(DatabasePartitionBase p_Partition);
}
