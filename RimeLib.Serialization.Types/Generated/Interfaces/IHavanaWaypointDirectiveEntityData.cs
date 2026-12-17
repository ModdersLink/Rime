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

/// <summary>HavanaWaypointDirectiveEntityData, in Havana.</summary>
public interface IHavanaWaypointDirectiveEntityData : IHavanaActionDirectiveEntityData
{
	/// <summary>In Havana.</summary>
	float MaxSpeed { get; set; }
	/// <summary>In Havana.</summary>
	PathfindingChoice PathFinding { get; set; }
	/// <summary>In Havana.</summary>
	bool StartAtGeometricallyClosestWaypoint { get; set; }
	/// <summary>In Havana.</summary>
	RouteType TypeOfRoute { get; set; }
}
