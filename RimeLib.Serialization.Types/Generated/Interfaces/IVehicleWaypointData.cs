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

/// <summary>VehicleWaypointData, in Havana, Venice, Warsaw.</summary>
public interface IVehicleWaypointData : IWaypointData
{
	float Angleoffset { get; set; }
	float MinSlowdownSpeed { get; set; }
	float Speed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpeedLimitMovingTowards { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpeedLimitOnReached { get; set; }
	float SpeedOverrideMovingTowards { get; set; }
	bool StopHere { get; set; }
	float StopHereRadius { get; set; }
	float StoppingDeceleration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WaitHere { get; set; }
}
