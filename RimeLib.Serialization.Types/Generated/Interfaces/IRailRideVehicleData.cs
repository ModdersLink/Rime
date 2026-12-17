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

/// <summary>RailRideVehicleData, in Havana.</summary>
public interface IRailRideVehicleData : IGameComponentEntityData
{
	/// <summary>In Havana.</summary>
	float Acceleration { get; set; }
	/// <summary>In Havana.</summary>
	float AngularDamping { get; set; }
	/// <summary>In Havana.</summary>
	float BaseSlip { get; set; }
	/// <summary>In Havana.</summary>
	float BrakingDeceleration { get; set; }
	/// <summary>In Havana.</summary>
	float EngineAngularAcceleration { get; set; }
	/// <summary>In Havana.</summary>
	float FakeRadius { get; set; }
	/// <summary>In Havana.</summary>
	float Gravity { get; set; }
	/// <summary>In Havana.</summary>
	float NoiseMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	LinearTransform RootTransform { get; set; }
	/// <summary>In Havana.</summary>
	float SlipWheelAngle { get; set; }
	/// <summary>In Havana.</summary>
	float SoundAccelToThrottleMult { get; set; }
	/// <summary>In Havana.</summary>
	float SoundSlipMult { get; set; }
	/// <summary>In Havana.</summary>
	float SoundSpeedToLoadMult { get; set; }
	/// <summary>In Havana.</summary>
	float SoundSpeedToThrottleMult { get; set; }
	/// <summary>In Havana.</summary>
	float SpeedMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float SpringAngularAcceleration { get; set; }
	/// <summary>In Havana.</summary>
	float SpringLength { get; set; }
	/// <summary>In Havana.</summary>
	float SpringLinearAcceleration { get; set; }
	/// <summary>In Havana.</summary>
	float SpringVerticalOffset { get; set; }
	/// <summary>In Havana.</summary>
	float TurningAcceleration { get; set; }
	/// <summary>In Havana.</summary>
	float TurningDamping { get; set; }
	/// <summary>In Havana.</summary>
	float TurningRoll { get; set; }
	/// <summary>In Havana.</summary>
	bool UseSegmentExternalTime { get; set; }
	/// <summary>In Havana.</summary>
	RailRideVehicleType VehicleType { get; set; }
	/// <summary>In Havana.</summary>
	float VerticalLinearDamping { get; set; }
}
