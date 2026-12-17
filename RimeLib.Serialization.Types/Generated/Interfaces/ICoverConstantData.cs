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

/// <summary>CoverConstantData, in Venice.</summary>
public interface ICoverConstantData : IAsset
{
	/// <summary>In Venice.</summary>
	float AttackPositionEvaluationWeight { get; set; }
	/// <summary>In Venice.</summary>
	float ContinueMeleeFromCoverDistance { get; set; }
	/// <summary>In Venice.</summary>
	float CoverFailIgnoreTime { get; set; }
	/// <summary>In Venice.</summary>
	CoverSelectionMethod CoverSelectionMethod { get; set; }
	/// <summary>In Venice.</summary>
	float CrouchCoverModifier { get; set; }
	/// <summary>In Venice.</summary>
	float CrouchHeight { get; set; }
	/// <summary>In Venice.</summary>
	float DislikePreviousCoverWeight { get; set; }
	/// <summary>In Venice.</summary>
	float DistanceEvaluationWeight { get; set; }
	/// <summary>In Venice.</summary>
	float EnemiesEvaluationWeight { get; set; }
	/// <summary>In Venice.</summary>
	float ExtraCoverSize { get; set; }
	/// <summary>In Venice.</summary>
	float InCoverDistance { get; set; }
	/// <summary>In Venice.</summary>
	float IntermediateCoverSlotModifier { get; set; }
	/// <summary>In Venice.</summary>
	int MaxCoversInMemory { get; set; }
	/// <summary>In Venice.</summary>
	float MaxHeightDifference { get; set; }
	/// <summary>In Venice.</summary>
	float MediumCoverModifier { get; set; }
	/// <summary>In Venice.</summary>
	float MediumHeight { get; set; }
	/// <summary>In Venice.</summary>
	float MinAttackableEnemyDistance { get; set; }
	/// <summary>In Venice.</summary>
	float MinimumOpenCoverWidth { get; set; }
	/// <summary>In Venice.</summary>
	float OptimalWeaponDistanceEvaluationWeight { get; set; }
	/// <summary>In Venice.</summary>
	float ProneCoverModifier { get; set; }
	/// <summary>In Venice.</summary>
	float ProneHeight { get; set; }
	/// <summary>In Venice.</summary>
	float ReevaluationTime { get; set; }
	/// <summary>In Venice.</summary>
	float SearchRadius { get; set; }
	/// <summary>In Venice.</summary>
	float SlotBlockedEdgeDistance { get; set; }
	/// <summary>In Venice.</summary>
	float SlotEdgeDistance { get; set; }
	/// <summary>In Venice.</summary>
	float SlotSize { get; set; }
	/// <summary>In Venice.</summary>
	float SlotSpacing { get; set; }
	/// <summary>In Venice.</summary>
	float StandCoverModifier { get; set; }
	/// <summary>In Venice.</summary>
	float StandHeight { get; set; }
	/// <summary>In Venice.</summary>
	float StartMeleeFromCoverDistance { get; set; }
	/// <summary>In Venice.</summary>
	float SwitchCoverUrgencyThreshold { get; set; }
	/// <summary>In Venice.</summary>
	float ThreatRadius { get; set; }
}
