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

/// <summary>MotorbikeData, in Havana, Venice, Warsaw.</summary>
public interface IMotorbikeData : IDataContainer
{
	float CounterLeanForce { get; set; }
	bool DampBigJumpImpact { get; set; }
	Vec3 DampBigJumpImpactCounterForce { get; set; }
	float DampBigJumpImpactVelocity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DampBigJumpImpactVerticalVelocity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DampBigJumpMaxSpringForceFraction { get; set; }
	float JumpForwardLeanMinAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float JumpForwardLeanMinNoContactTime { get; set; }
	float JumpForwardLeanMomentum { get; set; }
	float KickstandLinearDamping { get; set; }
	float KickstandRoll { get; set; }
	float LeanForce { get; set; }
	float LeanForceMaxVel { get; set; }
	float MaxLeaningRoll { get; set; }
	/// <summary>In Venice.</summary>
	Vec3 ProximityExtScale { get; set; }
	/// <summary>In Venice.</summary>
	float ProximityHeightTranslation { get; set; }
	float ShortOffgroundGravityMultiplier { get; set; }
	float ShortOffgroundPeriod { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StandStillLeanForce { get; set; }
	float StandStillRoll { get; set; }
	float StoppieActivationVelocity { get; set; }
	float StoppieMomentum { get; set; }
	float StoppieStartVelocity { get; set; }
	float StoppieStopVelocity { get; set; }
	float WheelieAngularDamping { get; set; }
	float WheelieAngularDampingSpeed { get; set; }
	float WheelieAngularStartMomentum { get; set; }
	Vec3 WheelieForce { get; set; }
	Vec3 WheelieForceBodyOffset { get; set; }
	float WheelieInertia { get; set; }
	float WheelieMaxAngle { get; set; }
	float WheelieMaxNoContactTime { get; set; }
	float WheelieMaxNoDownForceContactTime { get; set; }
	float WheelieMaxVelocity { get; set; }
	float WheelieMaxVelocityDampRange { get; set; }
	float WheelieMaxVelocityUndamped { get; set; }
	float WheelieOutAngularMomentum { get; set; }
	float WheelieSpringDamping { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WheelieSpringKScale { get; set; }
	float WheelieStartVelocity { get; set; }
	float WheelieSteeringFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WheelieSwitchOffNoContactTime { get; set; }
	float WheelieVelocityForceScale { get; set; }
	float YawBrakeDampingLerpEndScale { get; set; }
	float YawBrakeDampingLerpStartScale { get; set; }
}
