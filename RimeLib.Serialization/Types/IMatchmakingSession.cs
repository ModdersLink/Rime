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
	/// MatchmakingSession, declared in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMatchmakingSession :
		IDataContainer
	{
		/// <summary>
		/// The type of MatchmakingSession.CreateGameParams, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGameParametersData?: 'GameParametersData' from Contact, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// IMatchmakingCreateGameParameters: 'MatchmakingCreateGameParameters' from DAI, MOHW, Venice.<br/>
		/// </remarks>
		public union CreateGameParamsUnion(IGameParametersData?, IMatchmakingCreateGameParameters);

		/// <summary>
		/// The type of MatchmakingSession.OnNotFound, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMatchmakingSession?: 'MatchmakingSession' from Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union OnNotFoundUnion(IMatchmakingSession?, IDataContainer?);

		/// <summary>
		/// The type of MatchmakingSession.Modifiers, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IMatchmakingModifier?&gt;: 'MatchmakingModifier[]' from Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union ModifiersUnion(IList<IMatchmakingModifier?>, IList<IDataContainer?>);

		/// <remarks>
		/// Mode: 'MatchmakingSessionMode' in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: 0 in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		MatchmakingSessionMode Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DurationMs: 'UInt32' in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint DurationMs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Criteria: 'MatchmakingCriteria' in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { SizeRule: { Settings: null, Configurations: null }, PingSiteRule: { MinFitThreshold: "" }, RankedRule: { MinFitThreshold: "" }, GenericRules: null, VirtualizedRule: { MinFitThreshold: "", VirtualizationMode: 2 }, UEDRules: null, ModRule: { Mods: null, MinFitThresholdListName: "" }, SlotUtilizationRule: { PreferredPercentage: 75, MinPercentage: 0, MaxPercentage: 100, RangeOffsetListName: "matchAny" }, HostViabilityRule: { MinFitThreshold: "" } } in Contact, PVZGW2, Pamplona, Tunguska, Whiteshark, { SizeRule: { Setting: "", Configurations: null }, PingSiteRule: { MinFitThreshold: "" }, GeolocationRule: { MinFitThreshold: "" }, RankedRule: { MinFitThreshold: "" }, GenericRules: null, VirtualizedRule: { MinFitThreshold: "", VirtualizationMode: 2 }, UEDRules: null, ReputationRequirement: 0 } in DAI, { SizeRule: { Settings: null, Configurations: null }, PingSiteRule: { MinFitThreshold: "" }, RankedRule: { MinFitThreshold: "" }, GenericRules: null, VirtualizedRule: { MinFitThreshold: "", VirtualizationMode: 2 }, UEDRules: null, ModRule: { Mods: null, MinFitThresholdListName: "" }, SlotUtilizationRule: { PreferredPercentage: 75, MinPercentage: 0, MaxPercentage: 100, RangeOffsetListName: "matchAny" } } in Genesis, { SizeRule: { Setting: "", Configurations: null }, PingSiteRule: { MinFitThreshold: "" }, RankedRule: { MinFitThreshold: "" }, GenericRules: null, VirtualizedRule: { MinFitThreshold: "", VirtualizationMode: 2 }, UEDRules: null, TeamUEDBalanceRule: { Rule: "", MinFitThresHold: "" }, TeamUEDPositionParityRule: { Rule: "", MinFitThresHold: "" }, ModRule: { Mods: null, MinFitThresholdListName: "" }, SlotUtilizationRule: { PreferredPercentage: 75, MinPercentage: 0, MaxPercentage: 100, RangeOffsetListName: "matchAny" }, FreePlayerSlotsRule: { MaxFreePlayerSlots: 0, MinFreePlayerSlots: 0 }, ReputationRule: { Reputation: 0 }, TeamCompositionRule: { RuleName: "", MinFitThreshold: "" }, TeamCountRule: { TeamNumber: 2 }, TeamMinSizeRule: { TeamMinSize: 0, RangeOffsetListName: "requireExactMatch" }, TotalPlayerSlotsRule: { MinPlayerSlots: 0, MaxPlayerSlots: 0, DesiredPlayerSlots: 0, RangeOffsetListName: "requireExactMatch" } } in Havana, { SlotUtilizationRule: { RangeOffsetListName: "matchAny", PreferredPercentage: 75, MinPercentage: 0, MaxPercentage: 100 }, SizeRule: { Settings: null, Configurations: null }, ModRule: { Mods: null, MinFitThresholdListName: "" }, VirtualizedRule: { MinFitThreshold: "", VirtualizationMode: 2 }, GenericRules: null, HostViabilityRule: { MinFitThreshold: "" }, PingSiteRule: { MinFitThreshold: "" }, RankedRule: { MinFitThreshold: "" }, UEDRules: null } in Kingston, { SizeRule: { Setting: "", Configurations: null }, PingSiteRule: { MinFitThreshold: "" }, RankedRule: { MinFitThreshold: "" }, GenericRules: null, VirtualizedRule: { MinFitThreshold: "", VirtualizationMode: 2 }, UEDRules: null, ModRule: { Mods: null, MinFitThresholdListName: "" }, SlotUtilizationRule: { PreferredPercentage: 75, MinPercentage: 0, MaxPercentage: 100, RangeOffsetListName: "matchAny" }, HostViabilityRule: { MinFitThreshold: "" } } in PVZGW1, { SizeRule: { Setting: "", Configurations: null }, PingSiteRule: { MinFitThreshold: "" }, RankedRule: { MinFitThreshold: "" }, GenericRules: null, VirtualizedRule: { MinFitThreshold: "", VirtualizationMode: 2 }, UEDRules: null } in Venice, { SizeRule: { Setting: "", Configurations: null }, PingSiteRule: { MinFitThreshold: "" }, RankedRule: { MinFitThreshold: "" }, GenericRules: null, VirtualizedRule: { MinFitThreshold: "", VirtualizationMode: 2 }, UEDRules: null, ModRule: { Mods: null, MinFitThresholdListName: "" }, SlotUtilizationRule: { PreferredPercentage: 75, MinPercentage: 0, MaxPercentage: 100, RangeOffsetListName: "matchAny" }, FreePlayerSlotsRule: { MaxFreePlayerSlots: 0, MinFreePlayerSlots: 0 } } in Warsaw.<br/>
		/// </remarks>
		IMatchmakingCriteria Criteria
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreateGameParams: 'GameParametersData' in Contact, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, 'MatchmakingCreateGameParameters' in DAI, MOHW, Venice.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { GameTopology: 0, PeerMode: 0, VoipTopology: 0, SettingsByVisibility: null, Attributes: null, QueueCapacity: 0 } in DAI, { GameTopology: 0, PeerMode: 0, VoipTopology: 0, Settings: { OpenToBrowsing: false, OpenToInvites: false, OpenToMatchmaking: false, OpenToJoinByPlayer: false, HostMigratable: false, Ranked: false, AdminOnlyInvites: false, EnforceSingleGroupJoin: false, JoinInProgressSupported: false, AdminInvitesOnlyIgnoreEntryChecks: false, EnablePersistedGameId: false, AllowSameTeamId: false }, Attributes: null, QueueCapacity: 0 } in Venice.<br/>
		/// </remarks>
		CreateGameParamsUnion CreateGameParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnNotFound: 'MatchmakingSession' in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		OnNotFoundUnion OnNotFound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modifiers: 'MatchmakingModifier[]' in Contact, DAI, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ModifiersUnion Modifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenarioName: 'CString' in Contact, Kingston, PVZGW2, Tunguska, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Contact, Kingston, PVZGW2, Tunguska, Whiteshark.<br/>
		/// Default: "" in Contact, Kingston, PVZGW2, Tunguska, Whiteshark.<br/>
		/// </remarks>
		string ScenarioName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
