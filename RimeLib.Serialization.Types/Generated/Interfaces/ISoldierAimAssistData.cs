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

/// <summary>SoldierAimAssistData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierAimAssistData : IGameDataContainer
{
	float AccelerationDamping { get; set; }
	float AccelerationInputThreshold { get; set; }
	float AccelerationMultiplier { get; set; }
	float AccelerationTimeThreshold { get; set; }
	/// <summary>In Venice.</summary>
	List<float> AttractDistanceFallOff { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 AttractDistanceFallOffs { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AttractMoveInputCap { get; set; }
	float AttractOwnRequiredMovementForMaximumAttract { get; set; }
	float AttractOwnSpeedInfluence { get; set; }
	float AttractPitchStrength { get; set; }
	float AttractSoftZone { get; set; }
	float AttractStartInputThreshold { get; set; }
	float AttractTargetSpeedInfluence { get; set; }
	float AttractUserInputMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AttractUserInputMultiplier_NoZoom { get; set; }
	float AttractYawStrength { get; set; }
	/// <summary>In Venice.</summary>
	float AttractZoomingMultiplier { get; set; }
	/// <summary>In Venice.</summary>
	float AttractZoomingPostTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CheckBoneCenterOnlyDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DisableForcedTargetRecalcDistance { get; set; }
	Vec3 EyePosOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceSoldierBackupSkeletonCollisionUse { get; set; }
	List<float> InputPolynomial { get; set; }
	Vec2 MaxAcceleration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxToTargetAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxToTargetXZAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OverrideAimingRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OverrideAimingRangeCrouch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OverrideAimingRangeProne { get; set; }
	float PitchSpeedStrength { get; set; }
	Vec3 SnapBoxScale { get; set; }
	Vec3 SnapDistanceScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SnapZoomAutoEngageTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SnapZoomBreakMaxInput { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SnapZoomBreakMinAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SnapZoomBreakTimeAtMaxInput { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SnapZoomLateralSpeedLimit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SnapZoomPostTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SnapZoomPostTimeDynamicPoint { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SnapZoomPostTimeNoInput { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint SnapZoomReticlePointPriority { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SnapZoomSpamGuardTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SnapZoomTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SnapZoomUserShorterWeaponTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISkeletonCollisionData> SoldierBackupSkeletonCollisionData { get; set; }
	float SquaredAcceleration { get; set; }
	Vec3 StickyBoxScale { get; set; }
	Vec3 StickyDistanceScale { get; set; }
	bool UsePitchAcceleration { get; set; }
	bool UseYawAcceleration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ViewObstructedKeepTime { get; set; }
	float YawSpeedStrength { get; set; }
	List<float> ZoomedInputPolynomial { get; set; }
}
