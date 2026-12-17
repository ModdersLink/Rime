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

/// <summary>MatchmakingCriteria, in Havana, Venice, Warsaw.</summary>
public interface IMatchmakingCriteria : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IMatchmakingFreePlayerSlotsRule FreePlayerSlotsRule { get; set; }
	List<IMatchmakingGenericRule> GenericRules { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IMatchmakingModRule ModRule { get; set; }
	IMatchmakingPingSiteRule PingSiteRule { get; set; }
	IMatchmakingRankedRule RankedRule { get; set; }
	/// <summary>In Havana.</summary>
	IMatchmakingReputationRule ReputationRule { get; set; }
	IMatchmakingSizeRule SizeRule { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IMatchmakingSlotUtilizationRule SlotUtilizationRule { get; set; }
	/// <summary>In Havana.</summary>
	IMatchmakingTeamCompositionRule TeamCompositionRule { get; set; }
	/// <summary>In Havana.</summary>
	IMatchmakingTeamCountRule TeamCountRule { get; set; }
	/// <summary>In Havana.</summary>
	IMatchmakingTeamMinSizeRule TeamMinSizeRule { get; set; }
	/// <summary>In Havana.</summary>
	IMatchmakingUserExtendedDataRule TeamUEDBalanceRule { get; set; }
	/// <summary>In Havana.</summary>
	IMatchmakingUserExtendedDataRule TeamUEDPositionParityRule { get; set; }
	/// <summary>In Havana.</summary>
	IMatchmakingTotalPlayerSlotsRule TotalPlayerSlotsRule { get; set; }
	List<IMatchmakingUserExtendedDataRule> UEDRules { get; set; }
	IMatchmakingVirtualizedRule VirtualizedRule { get; set; }
}
