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

/// <summary>BFUseWaypointsEntityData, in Havana, Warsaw.</summary>
public interface IBFUseWaypointsEntityData : IBFParameterEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowAIControlAfterDestinationReached { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	PathfindingChoice PathFinding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ExecutionPriority Priority { get; set; }
	/// <summary>In Havana.</summary>
	float RequiredPrecisionAtWaypoints { get; set; }
	/// <summary>In Havana.</summary>
	float RequiredPrecisionAtWaypointsY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool StartAtGeometricallyClosestWaypoint { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	TacticsEnumeration TacticCondition { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RouteType TypeOfRoute { get; set; }
}
