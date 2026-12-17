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

/// <summary>PropellerEngineConfigData, in Havana, Venice, Warsaw.</summary>
public interface IPropellerEngineConfigData : IEngineConfigData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool ApplyForceAsTorque { get; set; }
	float AttackAngleMod { get; set; }
	float BankingLimit { get; set; }
	float BankingStrength { get; set; }
	float CollectiveBrakeInputScale { get; set; }
	float CollectiveInputIdle { get; set; }
	float CollectiveThrottleInputScale { get; set; }
	float CyclicInputScalePitch { get; set; }
	float CyclicInputScaleRoll { get; set; }
	float CyclicPitchLiftMod { get; set; }
	float CyclicPitchStrafeBrakeMod { get; set; }
	float CyclicPitchStrafeMod { get; set; }
	float CyclicRollLiftMod { get; set; }
	float CyclicRollStrafeMod { get; set; }
	float DefaultAngleOfAttack { get; set; }
	uint DirectionVectorIndex { get; set; }
	bool EnableNewHelicopter { get; set; }
	ForceMagnitudeInputType ForceMagnitudeInputType { get; set; }
	float ForceMagnitudeMultiplier { get; set; }
	float GravityMod { get; set; }
	Vec3 HorisontalForceOffset { get; set; }
	float HorisontalMinEffectMod { get; set; }
	float HorisontalMinEffectVelocity { get; set; }
	float LiftForceDampingConstant { get; set; }
	float LiftForceSpringConstant { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxHorizontalVelocity { get; set; }
	float PitchFromVel { get; set; }
	float PitchLimit { get; set; }
	float PitchStrength { get; set; }
	float PitchUpWhenBankLimit { get; set; }
	float PitchUpWhenBankStrength { get; set; }
	PropellerType PropellerType { get; set; }
	float RollStrength { get; set; }
	CtrRef<IRotorParameters> RotorConfig { get; set; }
	bool SPAllowed { get; set; }
	bool SPDefault { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ForceMagnitudeInputType SPForwardInput { get; set; }
	float SPForwardStrength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ForceMagnitudeInputType SPPitchInput { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SPReverseForceMod { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ForceMagnitudeInputType SPSidewaysInput { get; set; }
	float SPSidewaysStrength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ForceMagnitudeInputType SPVerticalInput { get; set; }
	float SPVerticalStrength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ForceMagnitudeInputType SPYawInput { get; set; }
	float StabilizerMod { get; set; }
	float VelocityFromPitch { get; set; }
}
