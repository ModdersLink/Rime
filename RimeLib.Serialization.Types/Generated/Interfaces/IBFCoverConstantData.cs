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

/// <summary>BFCoverConstantData, in Havana, Warsaw.</summary>
public interface IBFCoverConstantData : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	float AttackPositionEvaluationWeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	BFCoverSelectionMethod BFCoverSelectionMethod { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ContinueMeleeFromCoverDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CoverFailIgnoreTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CrouchAllowFireHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CrouchCoverModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CrouchHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DislikePreviousCoverWeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DistanceEvaluationWeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EnemiesEvaluationWeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IBFCoverZones EnemyCoverZones { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ExtraCoverSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FireHeightCrouch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FireHeightMedium { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FireHeightOpen { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FireHeightProne { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FireHeightStanding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IBFCoverZones FriendlyCoverZones { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InCoverDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IntermediateCoverSlotModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MaxCoversInMemory { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxHeightDifference { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MediumAllowFireHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MediumCoverModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MediumHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinAttackableEnemyDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinFreeShootDist { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinimumOpenCoverWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OpenAllowFireHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OptimalWeaponDistanceEvaluationWeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProneAllowFireHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProneCoverModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ReevaluationTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SearchRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SlotBlockedEdgeDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SlotEdgeDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SlotSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SlotSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StandCoverModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StandHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartMeleeFromCoverDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SwitchCoverUrgencyThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ThreatRadius { get; set; }
}
