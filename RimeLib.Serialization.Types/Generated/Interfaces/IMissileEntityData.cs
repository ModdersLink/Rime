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

/// <summary>MissileEntityData, in Havana, Venice, Warsaw.</summary>
public interface IMissileEntityData : IMeshProjectileEntityData
{
	bool ApplyGravityWhenGuided { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BankingSpeed { get; set; }
	float Damage { get; set; }
	TeamId DefaultTeam { get; set; }
	float Drag { get; set; }
	CtrRef<IExplosionEntityData> DudExplosion { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableBanking { get; set; }
	CtrRef<IEffectBlueprint> EngineEffect { get; set; }
	float EngineStrength { get; set; }
	float EngineTimeToIgnition { get; set; }
	float EngineTimeToLive { get; set; }
	CtrRef<ISoundAsset> FlyBySound { get; set; }
	float FlyBySoundRadius { get; set; }
	float FlyBySoundSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceProxyConvergence { get; set; }
	float Gravity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Icon { get; set; }
	float ImpactImpulse { get; set; }
	IMissileLockableInfoData LockableInfo { get; set; }
	CtrRef<ILockingControllerData> LockingController { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxBankAngle { get; set; }
	float MaxSpeed { get; set; }
	float MaxTurnAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinGhostFrequency { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinTurnAngle { get; set; }
	INearTargetDetonationData NearTargetDetonation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProxyConvergenceDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProxyConvergenceDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ProxyConvergenceInstantOnAttach { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TargetIcon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TargetIconEnemy { get; set; }
	float TimeToActivateGuidingSystem { get; set; }
	float TimeToArm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TurnAngleMultiplier { get; set; }
	IMissileUnguidedData UnguidedData { get; set; }
	bool WarnOnPointingMissile { get; set; }
	WarnTarget WarnTarget { get; set; }
}
