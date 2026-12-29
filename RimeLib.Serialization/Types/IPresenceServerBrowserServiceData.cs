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
	/// PresenceServerBrowserServiceData, declared in DAI, Havana, MOHW, PVZGW1, Talladega, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, MOHW, PVZGW1, Talladega, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IPresenceServerBrowserServiceData :
		IPresenceServiceData
	{
		/// <remarks>
		/// FilterCriterias: 'MatchmakingCriteria' in DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: { SizeRule: { Setting: "", Configurations: null }, PingSiteRule: { MinFitThreshold: "" }, GeolocationRule: { MinFitThreshold: "" }, RankedRule: { MinFitThreshold: "" }, GenericRules: null, VirtualizedRule: { MinFitThreshold: "", VirtualizationMode: 2 }, UEDRules: null, ReputationRequirement: 0 } in DAI, { SizeRule: { Setting: "", Configurations: null }, PingSiteRule: { MinFitThreshold: "" }, RankedRule: { MinFitThreshold: "" }, GenericRules: null, VirtualizedRule: { MinFitThreshold: "", VirtualizationMode: 2 }, UEDRules: null, TeamUEDBalanceRule: { Rule: "", MinFitThresHold: "" }, TeamUEDPositionParityRule: { Rule: "", MinFitThresHold: "" }, ModRule: { Mods: null, MinFitThresholdListName: "" }, SlotUtilizationRule: { PreferredPercentage: 75, MinPercentage: 0, MaxPercentage: 100, RangeOffsetListName: "matchAny" }, FreePlayerSlotsRule: { MaxFreePlayerSlots: 0, MinFreePlayerSlots: 0 }, ReputationRule: { Reputation: 0 }, TeamCompositionRule: { RuleName: "", MinFitThreshold: "" }, TeamCountRule: { TeamNumber: 2 }, TeamMinSizeRule: { TeamMinSize: 0, RangeOffsetListName: "requireExactMatch" }, TotalPlayerSlotsRule: { MinPlayerSlots: 0, MaxPlayerSlots: 0, DesiredPlayerSlots: 0, RangeOffsetListName: "requireExactMatch" } } in Havana, { SizeRule: { Setting: "", Configurations: null }, PingSiteRule: { MinFitThreshold: "" }, RankedRule: { MinFitThreshold: "" }, GenericRules: null, VirtualizedRule: { MinFitThreshold: "", VirtualizationMode: 2 }, UEDRules: null, ModRule: { Mods: null, MinFitThresholdListName: "" }, SlotUtilizationRule: { PreferredPercentage: 75, MinPercentage: 0, MaxPercentage: 100, RangeOffsetListName: "matchAny" }, HostViabilityRule: { MinFitThreshold: "" } } in PVZGW1, { SizeRule: { Settings: null, Configurations: null }, PingSiteRule: { MinFitThreshold: "" }, RankedRule: { MinFitThreshold: "" }, GenericRules: null, VirtualizedRule: { MinFitThreshold: "", VirtualizationMode: 2 }, UEDRules: null, ModRule: { Mods: null, MinFitThresholdListName: "" }, SlotUtilizationRule: { PreferredPercentage: 75, MinPercentage: 0, MaxPercentage: 100, RangeOffsetListName: "matchAny" }, HostViabilityRule: { MinFitThreshold: "" } } in Tunguska, { SizeRule: { Setting: "", Configurations: null }, PingSiteRule: { MinFitThreshold: "" }, RankedRule: { MinFitThreshold: "" }, GenericRules: null, VirtualizedRule: { MinFitThreshold: "", VirtualizationMode: 2 }, UEDRules: null } in Venice, { SizeRule: { Setting: "", Configurations: null }, PingSiteRule: { MinFitThreshold: "" }, RankedRule: { MinFitThreshold: "" }, GenericRules: null, VirtualizedRule: { MinFitThreshold: "", VirtualizationMode: 2 }, UEDRules: null, ModRule: { Mods: null, MinFitThresholdListName: "" }, SlotUtilizationRule: { PreferredPercentage: 75, MinPercentage: 0, MaxPercentage: 100, RangeOffsetListName: "matchAny" }, FreePlayerSlotsRule: { MaxFreePlayerSlots: 0, MinFreePlayerSlots: 0 } } in Warsaw.<br/>
		/// </remarks>
		IMatchmakingCriteria FilterCriterias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListCapacity: 'UInt32' in DAI, Havana, MOHW, PVZGW1, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, MOHW, PVZGW1, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0 in DAI, Havana, PVZGW1, Talladega, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		uint ListCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
