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

/// <summary>BFAI2SystemEntityData, in Havana, Warsaw.</summary>
public interface IBFAI2SystemEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	float AwareSprintingPenaltyMultiplierOverride { get; set; }
	/// <summary>In Havana.</summary>
	float CombatGroupAlertNoLOSTimeOutOverride { get; set; }
	/// <summary>In Havana.</summary>
	int DynamicChargeTacticCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	bool IsNightTime { get; set; }
	/// <summary>In Havana.</summary>
	int SquadItemSupportHumanDeathCooldownModifierCountOverride { get; set; }
	/// <summary>In Havana.</summary>
	bool UseAITargetingAlt { get; set; }
	/// <summary>In Havana.</summary>
	bool UseCommonAlt { get; set; }
}
