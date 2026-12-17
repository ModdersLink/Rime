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

/// <summary>RailRideVehicleWaypointData, in Havana.</summary>
public interface IRailRideVehicleWaypointData : IWaypointData
{
	/// <summary>In Havana.</summary>
	float AccelerationMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float AccelerationMultiplierOppDir { get; set; }
	/// <summary>In Havana.</summary>
	float BrakingDecelerationMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float Curvature { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ForwardDirection { get; set; }
	/// <summary>In Havana.</summary>
	float GravityMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	bool InheritPreviousLookAtRotation { get; set; }
	/// <summary>In Havana.</summary>
	float Speed { get; set; }
	/// <summary>In Havana.</summary>
	float TerrainNoise { get; set; }
	/// <summary>In Havana.</summary>
	float TurningMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float TurningMultiplierOppDir { get; set; }
	/// <summary>In Havana.</summary>
	bool UseVelocityDirection { get; set; }
	/// <summary>In Havana.</summary>
	float VehicleSlip { get; set; }
}
