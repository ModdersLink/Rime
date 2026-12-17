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

/// <summary>CameraRelativeControlPerSpeedData, in Havana, Warsaw.</summary>
public interface ICameraRelativeControlPerSpeedData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float AngularYawConstraint { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ExtraForwardZoneAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FullTurningBlending { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FullTurningThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool InvertExtraForwardZoneIfBackwards { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool InvertExtraForwardZoneOnSideFacingCamera { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinInputMagnitude { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpeedThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ThrottleExponent { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ThrottleForSteeringHelp { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ThrottleForSteeringHelpStrength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ThrottleHold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TurningExponent { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseInBoost { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseInForwardAndNeutralGears { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseInReverseGear { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseNotInBoost { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WorldSpaceLockEfficiency { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WorldSpaceLockEfficiencyAway { get; set; }
}
