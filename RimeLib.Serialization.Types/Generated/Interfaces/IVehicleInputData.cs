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

/// <summary>VehicleInputData, in Havana, Venice, Warsaw.</summary>
public interface IVehicleInputData : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float AdvancedSteeringInputYawThreshold { get; set; }
	float BrakeDeadzone { get; set; }
	float BrakeInertiaInDuration { get; set; }
	float BrakeInertiaMinRatio { get; set; }
	float BrakeInertiaOutDuration { get; set; }
	float PitchDeadzone { get; set; }
	float PitchInertiaInDuration { get; set; }
	float PitchInertiaMinRatio { get; set; }
	float PitchInertiaOutDuration { get; set; }
	float RollDeadzone { get; set; }
	float RollInertiaInDuration { get; set; }
	float RollInertiaMinRatio { get; set; }
	float RollInertiaOutDuration { get; set; }
	float ThrottleDeadzone { get; set; }
	float ThrottleInertiaInDuration { get; set; }
	float ThrottleInertiaMinRatio { get; set; }
	float ThrottleInertiaOutDuration { get; set; }
	float YawDeadzone { get; set; }
	float YawInertiaInDuration { get; set; }
	float YawInertiaMinRatio { get; set; }
	float YawInertiaOutDuration { get; set; }
}
