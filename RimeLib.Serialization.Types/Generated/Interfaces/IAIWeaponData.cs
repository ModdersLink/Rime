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

/// <summary>AIWeaponData, in Havana, Venice, Warsaw.</summary>
public interface IAIWeaponData : IGameAIWeaponData
{
	/// <summary>In Venice.</summary>
	float AdditionalMinimumAccuracyAtMinRange { get; set; }
	/// <summary>In Venice.</summary>
	float AimAngularVelocity { get; set; }
	/// <summary>In Venice.</summary>
	bool AimHighIndirectPath { get; set; }
	/// <summary>In Venice.</summary>
	AimOrigin AimOrigin { get; set; }
	/// <summary>In Venice.</summary>
	float AimTransitionFireDelay { get; set; }
	/// <summary>In Venice.</summary>
	bool AimWhileReloading { get; set; }
	/// <summary>In Venice.</summary>
	bool AllowedAgainstImmortals { get; set; }
	/// <summary>In Venice.</summary>
	float AngleToTargetSnap { get; set; }
	/// <summary>In Venice.</summary>
	IBurstLimit BurstLimitFar { get; set; }
	/// <summary>In Venice.</summary>
	IBurstLimit BurstLimitNear { get; set; }
	/// <summary>In Venice.</summary>
	bool CanAltAttack { get; set; }
	/// <summary>In Venice.</summary>
	bool CanSuppress { get; set; }
	/// <summary>In Venice.</summary>
	bool DisableWeaponSway { get; set; }
	/// <summary>In Venice.</summary>
	float FinalAccuracyPercentage { get; set; }
	/// <summary>In Venice.</summary>
	float GravityModifier { get; set; }
	/// <summary>In Venice.</summary>
	bool InaccuracyFollowsTarget { get; set; }
	/// <summary>In Venice.</summary>
	bool Indirect { get; set; }
	/// <summary>In Venice.</summary>
	float InnerInaccurateDistance { get; set; }
	/// <summary>In Venice.</summary>
	bool IsAiAllowed { get; set; }
	/// <summary>In Venice.</summary>
	bool IsBlindFireAllowed { get; set; }
	/// <summary>In Venice.</summary>
	bool IsMelee { get; set; }
	/// <summary>In Venice.</summary>
	bool IsStandStill { get; set; }
	/// <summary>In Venice.</summary>
	float LostTargetBurstCoolDownModifier { get; set; }
	/// <summary>In Venice.</summary>
	float MaxBurstCoolDownTime { get; set; }
	/// <summary>In Venice.</summary>
	float MaxExtraReloadTime { get; set; }
	/// <summary>In Venice.</summary>
	float MaxRange { get; set; }
	/// <summary>In Venice.</summary>
	float MinBurstCoolDownTime { get; set; }
	/// <summary>In Venice.</summary>
	float MinExtraReloadTime { get; set; }
	/// <summary>In Venice.</summary>
	float MinRange { get; set; }
	/// <summary>In Venice.</summary>
	float MinimumAccuracyBeforeFiring { get; set; }
	/// <summary>In Venice.</summary>
	float OptimalRangePercentage { get; set; }
	/// <summary>In Venice.</summary>
	float OuterInaccurateDistance { get; set; }
	/// <summary>In Venice.</summary>
	ReloadBehavior ReloadBehavior { get; set; }
	/// <summary>In Venice.</summary>
	float StartAccuracyPercentage { get; set; }
	/// <summary>In Venice.</summary>
	IStrengths Strengths { get; set; }
	/// <summary>In Venice.</summary>
	float SweepDistance { get; set; }
	/// <summary>In Venice.</summary>
	bool SweepFirstAttack { get; set; }
	/// <summary>In Venice.</summary>
	float SweepTime { get; set; }
	/// <summary>In Venice.</summary>
	SweepSelectionType SweepType { get; set; }
	/// <summary>In Venice.</summary>
	bool UseFromCover { get; set; }
	/// <summary>In Venice.</summary>
	bool UseInaccuracyAtCloseRange { get; set; }
	/// <summary>In Venice.</summary>
	bool UseZoom { get; set; }
	/// <summary>In Venice.</summary>
	float WaitTimeBeforeFire { get; set; }
}
