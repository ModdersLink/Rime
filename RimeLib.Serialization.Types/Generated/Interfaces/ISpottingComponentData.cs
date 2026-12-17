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

/// <summary>SpottingComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISpottingComponentData : IComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool ActiveSpottingEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ActiveSpottingTargetTimeMultiplier { get; set; }
	float AmmoOrderDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AutoSpottingEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AutoSpottingHighlightSpottedEnemies { get; set; }
	/// <summary>In Warsaw.</summary>
	float AutoSpottingSpeedThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AutoSpottingTimeInterval { get; set; }
	int CoolDownAllowedSpotsWithinHistory { get; set; }
	float CoolDownHistoryTime { get; set; }
	float HealOrderDistance { get; set; }
	bool OnlyAllowedToHaveOneSpottedPlayer { get; set; }
	float OrderHealPercentage { get; set; }
	float OrderNeedAmmoPercentage { get; set; }
	float OrderRepairPercentage { get; set; }
	/// <summary>In Warsaw.</summary>
	float PassiveSpottingDistFov { get; set; }
	/// <summary>In Warsaw.</summary>
	float PassiveSpottingDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool PassiveSpottingEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	float PassiveSpottingFov { get; set; }
	float PassiveSpottingTimeInterval { get; set; }
	float PickupOrderDistance { get; set; }
	float RepairOrderDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RequireLineOfSight { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpottingDistFov { get; set; }
	float SpottingDistance { get; set; }
	float SpottingFov { get; set; }
	/// <summary>In Warsaw.</summary>
	float TeamOrderDistFov { get; set; }
	float TeamOrderFov { get; set; }
	float TimeRequiredToPassiveSpot { get; set; }
}
