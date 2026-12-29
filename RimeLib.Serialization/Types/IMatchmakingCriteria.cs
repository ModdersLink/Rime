///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// MatchmakingCriteria, declared in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMatchmakingCriteria
	{
		/// <remarks>
		/// SizeRule: 'MatchmakingSizeRule' in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { Settings: null, Configurations: null } in Contact, Genesis, Kingston, PVZGW2, Pamplona, Tunguska, Whiteshark, { Setting: "", Configurations: null } in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		IMatchmakingSizeRule SizeRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PingSiteRule: 'MatchmakingPingSiteRule' in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { MinFitThreshold: "" } in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IMatchmakingPingSiteRule PingSiteRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RankedRule: 'MatchmakingRankedRule' in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { MinFitThreshold: "" } in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IMatchmakingRankedRule RankedRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenericRules: 'MatchmakingGenericRule[]' in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IMatchmakingGenericRule> GenericRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VirtualizedRule: 'MatchmakingVirtualizedRule' in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { MinFitThreshold: "", VirtualizationMode: 2 } in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IMatchmakingVirtualizedRule VirtualizedRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UEDRules: 'MatchmakingUserExtendedDataRule[]' in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IMatchmakingUserExtendedDataRule> UEDRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModRule: 'MatchmakingModRule' in Contact, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { Mods: null, MinFitThresholdListName: "" } in Contact, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IMatchmakingModRule ModRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotUtilizationRule: 'MatchmakingSlotUtilizationRule' in Contact, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { PreferredPercentage: 75, MinPercentage: 0, MaxPercentage: 100, RangeOffsetListName: "matchAny" } in Contact, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, { RangeOffsetListName: "matchAny", PreferredPercentage: 75, MinPercentage: 0, MaxPercentage: 100 } in Kingston.<br/>
		/// </remarks>
		IMatchmakingSlotUtilizationRule SlotUtilizationRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HostViabilityRule: 'MatchmakingHostViabilityRule' in Contact, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Contact, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: { MinFitThreshold: "" } in Contact, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IMatchmakingHostViabilityRule HostViabilityRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeolocationRule: 'MatchmakingGeolocationRule' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { MinFitThreshold: "" } in DAI.<br/>
		/// </remarks>
		IMatchmakingGeolocationRule GeolocationRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReputationRequirement: 'MatchmakingReputationRequirement' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		MatchmakingReputationRequirement ReputationRequirement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamUEDBalanceRule: 'MatchmakingUserExtendedDataRule' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Rule: "", MinFitThresHold: "" } in Havana.<br/>
		/// </remarks>
		IMatchmakingUserExtendedDataRule TeamUEDBalanceRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamUEDPositionParityRule: 'MatchmakingUserExtendedDataRule' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Rule: "", MinFitThresHold: "" } in Havana.<br/>
		/// </remarks>
		IMatchmakingUserExtendedDataRule TeamUEDPositionParityRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreePlayerSlotsRule: 'MatchmakingFreePlayerSlotsRule' in Havana, Warsaw.<br/>
		/// Flags: Blittable in Havana, Warsaw.<br/>
		/// Default: { MaxFreePlayerSlots: 0, MinFreePlayerSlots: 0 } in Havana, Warsaw.<br/>
		/// </remarks>
		IMatchmakingFreePlayerSlotsRule FreePlayerSlotsRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReputationRule: 'MatchmakingReputationRule' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { Reputation: 0 } in Havana.<br/>
		/// </remarks>
		IMatchmakingReputationRule ReputationRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamCompositionRule: 'MatchmakingTeamCompositionRule' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { RuleName: "", MinFitThreshold: "" } in Havana.<br/>
		/// </remarks>
		IMatchmakingTeamCompositionRule TeamCompositionRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamCountRule: 'MatchmakingTeamCountRule' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { TeamNumber: 2 } in Havana.<br/>
		/// </remarks>
		IMatchmakingTeamCountRule TeamCountRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamMinSizeRule: 'MatchmakingTeamMinSizeRule' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { TeamMinSize: 0, RangeOffsetListName: "requireExactMatch" } in Havana.<br/>
		/// </remarks>
		IMatchmakingTeamMinSizeRule TeamMinSizeRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalPlayerSlotsRule: 'MatchmakingTotalPlayerSlotsRule' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { MinPlayerSlots: 0, MaxPlayerSlots: 0, DesiredPlayerSlots: 0, RangeOffsetListName: "requireExactMatch" } in Havana.<br/>
		/// </remarks>
		IMatchmakingTotalPlayerSlotsRule TotalPlayerSlotsRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SizeRules: 'MatchmakingSizeRule[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IMatchmakingSizeRule> SizeRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
