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

/// <summary>MeleeEntityCommonData, in Havana, Venice, Warsaw.</summary>
public interface IMeleeEntityCommonData : IAsset
{
	CtrRef<IAntEnumeration> CrouchAttackType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DefendKillDeadline { get; set; }
	/// <summary>In Venice.</summary>
	float DefendWindow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DefendWindowDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DefendWindowDuration { get; set; }
	bool EnableAbortPossibility { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableDefend { get; set; }
	/// <summary>In Havana.</summary>
	float FastTakedownEndDeadline { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FrontAttackKillDeadline { get; set; }
	float InvalidMeleeAttackZone { get; set; }
	float KillDamage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float KillDeadline { get; set; }
	/// <summary>In Venice.</summary>
	float KillDelay { get; set; }
	float MaxAttackHeightDifference { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MeleeAttackBackZone { get; set; }
	float MeleeAttackDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MeleeAttackFrontZone { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MeleeAttackFrustumAngle { get; set; }
	ICharacterMeleeBinding MeleeBinding { get; set; }
	ICharacterMeleeCommonBinding MeleeCommonBinding { get; set; }
	float MeleeEndDelay { get; set; }
	/// <summary>In Havana.</summary>
	float NonLethalTakeDownEndDeadline { get; set; }
	CtrRef<IAntEnumeration> ProneAttackType { get; set; }
	/// <summary>In Havana.</summary>
	float RestrainEndDeadline { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAntEnumeration> ReviveAttackType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ReviveDelay { get; set; }
	float TriggerDelay { get; set; }
}
