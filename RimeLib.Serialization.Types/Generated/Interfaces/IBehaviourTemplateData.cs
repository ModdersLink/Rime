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

/// <summary>BehaviourTemplateData, in Venice.</summary>
public interface IBehaviourTemplateData : IGameBehaviourTemplateData
{
	/// <summary>In Venice.</summary>
	float AccuracyIncreaseTime { get; set; }
	/// <summary>In Venice.</summary>
	float AccuracyModifier { get; set; }
	/// <summary>In Venice.</summary>
	float AccuracyModifierVsNonHumans { get; set; }
	/// <summary>In Venice.</summary>
	float AltAttackProbability { get; set; }
	/// <summary>In Venice.</summary>
	CoverFireType AlwaysInFirePose { get; set; }
	/// <summary>In Venice.</summary>
	bool AlwaysStrafeToCoversBehindMe { get; set; }
	/// <summary>In Venice.</summary>
	float AlwaysStrafeToCoversWithinDistance { get; set; }
	/// <summary>In Venice.</summary>
	bool AlwaysStrafeToFirstCover { get; set; }
	/// <summary>In Venice.</summary>
	bool AlwaysUpdate { get; set; }
	/// <summary>In Venice.</summary>
	float AttackUrgencyModifier { get; set; }
	/// <summary>In Venice.</summary>
	bool CanMeleeFromScriptedCover { get; set; }
	/// <summary>In Venice.</summary>
	float ChargeSurpriseFlankedDistance { get; set; }
	/// <summary>In Venice.</summary>
	float ChargeSurpriseNearDistance { get; set; }
	/// <summary>In Venice.</summary>
	float ChargeSurpriseVelocity { get; set; }
	/// <summary>In Venice.</summary>
	float CloseRangeAccuracyDistanceOverride { get; set; }
	/// <summary>In Venice.</summary>
	IFloatRangeDefaultZero CoverSwitchTime { get; set; }
	/// <summary>In Venice.</summary>
	IFloatRange CoverWaitTime { get; set; }
	/// <summary>In Venice.</summary>
	float CrouchProbability { get; set; }
	/// <summary>In Venice.</summary>
	bool DisableMissileGravity { get; set; }
	/// <summary>In Venice.</summary>
	float ExplosiveObjectChance { get; set; }
	/// <summary>In Venice.</summary>
	IUIntRange FireBlindOutBurstCount { get; set; }
	/// <summary>In Venice.</summary>
	float FireBlindOutChance { get; set; }
	/// <summary>In Venice.</summary>
	IUIntRange FireBlindOverBurstCount { get; set; }
	/// <summary>In Venice.</summary>
	float FireBlindOverChance { get; set; }
	/// <summary>In Venice.</summary>
	IUIntRange FireGrenadeBlindOverBurstCount { get; set; }
	/// <summary>In Venice.</summary>
	float FireGrenadeBlindOverChance { get; set; }
	/// <summary>In Venice.</summary>
	IUIntRange FireGrenadeStepOutBurstCount { get; set; }
	/// <summary>In Venice.</summary>
	float FireGrenadeStepOutChance { get; set; }
	/// <summary>In Venice.</summary>
	IUIntRange FireLeanBurstCount { get; set; }
	/// <summary>In Venice.</summary>
	float FireLeanChance { get; set; }
	/// <summary>In Venice.</summary>
	IUIntRange FireLmgBurstCount { get; set; }
	/// <summary>In Venice.</summary>
	float FireLmgChance { get; set; }
	/// <summary>In Venice.</summary>
	IUIntRange FireOverBurstCount { get; set; }
	/// <summary>In Venice.</summary>
	float FireOverChance { get; set; }
	/// <summary>In Venice.</summary>
	IUIntRange FireStepOutBurstCount { get; set; }
	/// <summary>In Venice.</summary>
	float FireStepOutChance { get; set; }
	/// <summary>In Venice.</summary>
	IUIntRange FireStepOutFireFromHipBurstCount { get; set; }
	/// <summary>In Venice.</summary>
	float FireStepOutFireFromHipChance { get; set; }
	/// <summary>In Venice.</summary>
	IUIntRange FireStepOutSlowBurstCount { get; set; }
	/// <summary>In Venice.</summary>
	float FireStepOutSlowChance { get; set; }
	/// <summary>In Venice.</summary>
	IUIntRange FireStepOutStandToCrouchBurstCount { get; set; }
	/// <summary>In Venice.</summary>
	float FireStepOutStandToCrouchChance { get; set; }
	/// <summary>In Venice.</summary>
	IUIntRange FireStepOutUrgentBurstCount { get; set; }
	/// <summary>In Venice.</summary>
	float FireStepOutUrgentChance { get; set; }
	/// <summary>In Venice.</summary>
	float FireStyleTimeout { get; set; }
	/// <summary>In Venice.</summary>
	float InvestigateStopDelay { get; set; }
	/// <summary>In Venice.</summary>
	float InvestigateVisualTestDist { get; set; }
	/// <summary>In Venice.</summary>
	bool LeaveVehicleOnSearchAndDestroyOrder { get; set; }
	/// <summary>In Venice.</summary>
	float MaxAngleDiffForBlindFire { get; set; }
	/// <summary>In Venice.</summary>
	uint MaxAttackBursts { get; set; }
	/// <summary>In Venice.</summary>
	float MaxSuppressTime { get; set; }
	/// <summary>In Venice.</summary>
	float MeleeMaxTime { get; set; }
	/// <summary>In Venice.</summary>
	float MeleeProbability { get; set; }
	/// <summary>In Venice.</summary>
	float MeleeRange { get; set; }
	/// <summary>In Venice.</summary>
	uint MinAttackBursts { get; set; }
	/// <summary>In Venice.</summary>
	float ReadinessReactionTimeMultiplier { get; set; }
	/// <summary>In Venice.</summary>
	float ReloadBelowPercent { get; set; }
	/// <summary>In Venice.</summary>
	float ShotAtFireBlindOutChance { get; set; }
	/// <summary>In Venice.</summary>
	float ShotAtFireBlindOverChance { get; set; }
	/// <summary>In Venice.</summary>
	float ShotAtFireGrenadeBlindOverChance { get; set; }
	/// <summary>In Venice.</summary>
	bool ShouldFireThroughSmoke { get; set; }
	/// <summary>In Venice.</summary>
	float SoldierMovementVolumeOverride { get; set; }
	/// <summary>In Venice.</summary>
	float StandProbability { get; set; }
	/// <summary>In Venice.</summary>
	bool StepBackIfBeingShot { get; set; }
	/// <summary>In Venice.</summary>
	float StrafeToCoverProbablity { get; set; }
	/// <summary>In Venice.</summary>
	float SuppressIndirectProbability { get; set; }
	/// <summary>In Venice.</summary>
	int SuppressingBurstCount { get; set; }
	/// <summary>In Venice.</summary>
	int SuppressingBurstCountMax { get; set; }
	/// <summary>In Venice.</summary>
	int SuppressingBurstCountMin { get; set; }
	/// <summary>In Venice.</summary>
	float TargetDangerFactor { get; set; }
	/// <summary>In Venice.</summary>
	float TargetDistanceFactor { get; set; }
	/// <summary>In Venice.</summary>
	float TargetIsAttackingFactor { get; set; }
	/// <summary>In Venice.</summary>
	float TargetStrengthFactor { get; set; }
	/// <summary>In Venice.</summary>
	float TurnAgainstTargetDistance { get; set; }
	/// <summary>In Venice.</summary>
	bool UseShotAtSettings { get; set; }
}
