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

/// <summary>GameTweakTensionTime, in Havana.</summary>
public interface IGameTweakTensionTime : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float AdsToCombat { get; set; }
	/// <summary>In Havana.</summary>
	float AutoStartCombatDistance { get; set; }
	/// <summary>In Havana.</summary>
	float ClosingDistance { get; set; }
	/// <summary>In Havana.</summary>
	float FacingAngleDeg { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeActivateDelay { get; set; }
	/// <summary>In Havana.</summary>
	int FreezeMaxSecondaryCount { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeSecondaryPullRadius { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeSupportMinDistanceFromHuman { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeSupportMinDistanceFromTarget { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeSupportTargetRadius { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeSupportTeleportDelay { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeSuspicionDecayRate { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeSuspicionIncreaseRate { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeSuspicionIncreaseRateModifierPerSecond { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeSuspicionIncreaseRateModifierPerSecondaryCount { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeSuspicionUpdateDelayMaxTime { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeSuspicionUpdateDelayMinTime { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeTargetNoLOSTimeoutTime { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeTerminateDistance { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeTimeoutTime { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeValidAboveDistance { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeValidBelowDistance { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeValidDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MaxPathLength { get; set; }
	/// <summary>In Havana.</summary>
	float MaxPhaseThreeHudValue { get; set; }
	/// <summary>In Havana.</summary>
	int MaxSecondary { get; set; }
	/// <summary>In Havana.</summary>
	float NoVisTimeout { get; set; }
	/// <summary>In Havana.</summary>
	float PhaseShowDownTimeSec { get; set; }
	/// <summary>In Havana.</summary>
	float PhaseThreeHudTaperDistance { get; set; }
	/// <summary>In Havana.</summary>
	float PhaseThreeMinTimeSec { get; set; }
	/// <summary>In Havana.</summary>
	float PhaseThreeTimeSec { get; set; }
	/// <summary>In Havana.</summary>
	float PhaseTwoTimeSec { get; set; }
	/// <summary>In Havana.</summary>
	float PoiSuspicionRequired { get; set; }
	/// <summary>In Havana.</summary>
	float PrimaryStopDistance { get; set; }
	/// <summary>In Havana.</summary>
	float PrincipalFarDistance { get; set; }
	/// <summary>In Havana.</summary>
	float SecondariesMaintainVisualThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float SecondaryFarDistance { get; set; }
	/// <summary>In Havana.</summary>
	float SecondarySelectionInterval { get; set; }
	/// <summary>In Havana.</summary>
	float SecondarySlotsRepopulateDistance { get; set; }
	/// <summary>In Havana.</summary>
	float SecondaryStopDistance { get; set; }
	/// <summary>In Havana.</summary>
	float SeparationDistance { get; set; }
	/// <summary>In Havana.</summary>
	float SituationRadius { get; set; }
	/// <summary>In Havana.</summary>
	float SuspicionIncFacing { get; set; }
	/// <summary>In Havana.</summary>
	float SuspicionIncMoving { get; set; }
	/// <summary>In Havana.</summary>
	float SuspicionIncMovingTowardsModifier { get; set; }
	/// <summary>In Havana.</summary>
	float SuspicionIncSprinting { get; set; }
	/// <summary>In Havana.</summary>
	float SuspicionThresh { get; set; }
	/// <summary>In Havana.</summary>
	float TargetVisualLostTime { get; set; }
}
