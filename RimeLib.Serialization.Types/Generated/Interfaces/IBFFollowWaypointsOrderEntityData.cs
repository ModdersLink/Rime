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

/// <summary>BFFollowWaypointsOrderEntityData, in Havana, Warsaw.</summary>
public interface IBFFollowWaypointsOrderEntityData : IBFOrderEntityBaseData
{
	/// <summary>In Havana, Warsaw.</summary>
	PathfindingChoice PathFinding { get; set; }
	/// <summary>In Havana.</summary>
	float RequiredPrecisionAtWaypoints { get; set; }
	/// <summary>In Havana.</summary>
	float RequiredPrecisionAtWaypointsY { get; set; }
	/// <summary>In Havana.</summary>
	float SpeedScaleWhenOutOfView { get; set; }
	/// <summary>In Havana.</summary>
	bool SpeedUpWhenOutOfView { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool StartAtGeometricallyClosestWaypoint { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RouteType TypeOfRoute { get; set; }
}
