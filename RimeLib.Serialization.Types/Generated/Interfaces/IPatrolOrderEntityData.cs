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

/// <summary>PatrolOrderEntityData, in Venice.</summary>
public interface IPatrolOrderEntityData : IBFOrderEntityData
{
	/// <summary>In Venice.</summary>
	CombatPatrolMode CombatMode { get; set; }
	/// <summary>In Venice.</summary>
	bool StartAtGeometricallyClosestWaypoint { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IWaypointData> StartingWaypoint { get; set; }
	/// <summary>In Venice.</summary>
	RouteType TypeOfRoute { get; set; }
	/// <summary>In Venice.</summary>
	bool UsePathFinding { get; set; }
}
