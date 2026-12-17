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

/// <summary>BFCombatBehaviorEntityData, in Havana, Warsaw.</summary>
public interface IBFCombatBehaviorEntityData : IBFParameterEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowDetectHuman { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowFire { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowFireDuringScriptedAnimations { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowTakingCover { get; set; }
	/// <summary>In Havana.</summary>
	bool AttackSuperiorTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CombatEnvironment CombatEnvironment { get; set; }
	/// <summary>In Havana.</summary>
	AICombatIntensity CombatIntensity { get; set; }
	/// <summary>In Havana.</summary>
	bool DisablePreCombatCoverFlankingRule { get; set; }
	/// <summary>In Havana.</summary>
	bool IgnoreWhizBy { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsOnHumanSquad { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LessAggressiveToHuman { get; set; }
	/// <summary>In Havana.</summary>
	float OverrideFriendlyVsEnemyKillDistance { get; set; }
	/// <summary>In Havana.</summary>
	float OverrideStrafeDistanceToDestination { get; set; }
	/// <summary>In Havana.</summary>
	float OverrideStrafeDistanceToTarget { get; set; }
	/// <summary>In Havana.</summary>
	float PlayerDesiredDistancePrioHigh { get; set; }
	/// <summary>In Havana.</summary>
	float PlayerDesiredDistancePrioLow { get; set; }
	/// <summary>In Havana.</summary>
	float PlayerDesiredDistancePrioMedium { get; set; }
	/// <summary>In Havana.</summary>
	float PlayerDesiredDistanceWhenActive { get; set; }
	/// <summary>In Havana.</summary>
	bool SpeedUpWhenNotInView { get; set; }
	/// <summary>In Havana.</summary>
	bool UseCoverNearHuman { get; set; }
	/// <summary>In Havana.</summary>
	float UseCoverNearHumanRadius { get; set; }
	/// <summary>In Havana.</summary>
	bool UseOriginalFriendlyDamageCode { get; set; }
}
