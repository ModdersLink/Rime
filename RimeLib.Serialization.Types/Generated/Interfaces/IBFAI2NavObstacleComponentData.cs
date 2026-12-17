///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>BFAI2NavObstacleComponentData, in Havana.</summary>
public interface IBFAI2NavObstacleComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	List<int> AffectedLayers { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 BoundingVolumeExtentOverride { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 BoundingVolumeOffset { get; set; }
	/// <summary>In Havana.</summary>
	bool EnableOnInit { get; set; }
	/// <summary>In Havana.</summary>
	bool EnableTrackRotation { get; set; }
	/// <summary>In Havana.</summary>
	bool EnableTracking { get; set; }
	/// <summary>In Havana.</summary>
	bool IsPathfinding { get; set; }
	/// <summary>In Havana.</summary>
	BFAINavObstaclePenalty Penalty { get; set; }
}
