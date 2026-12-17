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

/// <summary>SpotlightWaypointData, in Havana.</summary>
public interface ISpotlightWaypointData : IWaypointData
{
	/// <summary>In Havana.</summary>
	float Acceleration { get; set; }
	/// <summary>In Havana.</summary>
	float Deceleration { get; set; }
	/// <summary>In Havana.</summary>
	FollowWayPointType FollowType { get; set; }
	/// <summary>In Havana.</summary>
	float Speed { get; set; }
	/// <summary>In Havana.</summary>
	float WaitHere { get; set; }
	/// <summary>In Havana.</summary>
	float WaypointRadius { get; set; }
}
