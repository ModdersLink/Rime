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

/// <summary>ControllableChaseCameraData, in Havana, Warsaw.</summary>
public interface IControllableChaseCameraData : IChaseCameraData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	float Acceleration { get; set; }
	/// <summary>In Havana.</summary>
	float DeadZoneSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float MaxAcceleration { get; set; }
	/// <summary>In Havana.</summary>
	float MaxSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float MinDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MinSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RotateMaxUpDown { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RotateMinUpDown { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RotateSpeedMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	bool ShouldPitchWithTarget { get; set; }
	/// <summary>In Havana.</summary>
	bool ShouldYawWithTarget { get; set; }
	/// <summary>In Havana.</summary>
	float TrackingSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float TrackingZoneSize { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UseTargetRelativePitch { get; set; }
}
