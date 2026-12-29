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
	/// GameModePlaylistReadableContext, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IGameModePlaylistReadableContext :
		IBindrReadonlyContextData
	{
		/// <remarks>
		/// OutroInfo: 'OutroInfo' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { RewardInfo: { GiftedVehicleList: null, Unlocks: null, Xp: 0, Money: 0, XpMultiplier: 0.0, MoneyMultiplier: 0.0, WantedIncrease: 0.0 }, RivalList: null, EntrantList: null, RivalEntrantInfo: { LeaderboardPosition: 0, RivalDefinitionId: 0, EntrantId: 0, LocalPlayerIsBeatingRival: false, EntrantIdIsValid: false, RivalDefinitionIdIsValid: false }, TotalEntrants: 0, RivalListIsValid: false, EventWasSuccessful: false, EntrantListIsValid: false } in Excalibur.<br/>
		/// </remarks>
		IOutroInfo OutroInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntrantInfo: 'GameModePlaylistEntrantArray' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { VehicleSelectEntrantListByTeam: { EntrantListTeam0: null, EntrantListTeam1: null, IsLocalPlayerOnRacerTeam: true }, EntrantListByTeam: { EntrantListTeam0: null, EntrantListTeam1: null, IsLocalPlayerOnRacerTeam: true }, EntrantList: null, VehicleSelectEntrantList: null, VehicleSelectLocalEntrantIndex: 0 } in Excalibur.<br/>
		/// </remarks>
		IGameModePlaylistEntrantArray EntrantInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleSelectRestrictions: 'VehicleSelectRestrictionSettings' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { AllowedRaceVehicleIds: null, ImpoundedRaceVehicleStringId: "", DisallowedVehicleCustomizationIds: null, DisallowedRaceVehicleIds: null, DisallowedVehicleCustomizationStringId: "", DisallowedRaceVehicleStringId: "", JackedRaceVehicleStringId: "", AllowedVehicleCustomizationIds: null, GarageToUse: 0, IgnoreJackedVehicleStatus: true, AllowImpoundedVehicles: true, DisplayDisallowedVehiclesInVehicleSelect: false } in Excalibur.<br/>
		/// </remarks>
		IVehicleSelectRestrictionSettings VehicleSelectRestrictions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextEventInfo: 'GameModePlaylistEventInfo' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { EventName: "", EventGuid: "00000000-0000-0000-0000-000000000000", EventHeatLevel: 0.0, TrackedActionType: 0, EventType: 0 } in Excalibur.<br/>
		/// </remarks>
		IGameModePlaylistEventInfo NextEventInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventRewards: 'PotentialEventReward' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { GiftedVehicleList: null, PrizeMoney: null, Unlocks: null } in Excalibur.<br/>
		/// </remarks>
		IPotentialEventReward EventRewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaylistName: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string PlaylistName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventList: 'GameModePlaylistEventsInfo' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { EventInfo: null } in Excalibur.<br/>
		/// </remarks>
		IGameModePlaylistEventsInfo EventList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaylistRounds: 'TeamRounds' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { TeamNumbers: null } in Excalibur.<br/>
		/// </remarks>
		ITeamRounds PlaylistRounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemovedEntrants: 'RemovedEntrantInfo[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IRemovedEntrantInfo> RemovedEntrants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveGameModeBindrKey: 'UInt64' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		ulong ActiveGameModeBindrKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaylistGuid: 'Guid' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Excalibur.<br/>
		/// </remarks>
		Guid PlaylistGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHumanEntrantCount: 'UInt32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		uint MaxHumanEntrantCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentState: 'GameModePlaylistState' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		GameModePlaylistState CurrentState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaylistType: 'GameModePlaylistType' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		GameModePlaylistType PlaylistType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalEntrants: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int TotalEntrants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaylistAssetId: 'UInt32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		uint PlaylistAssetId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeUntilNextState: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.0 in Excalibur.<br/>
		/// </remarks>
		float TimeUntilNextState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleSelectTier: 'Tier' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: -1 in Excalibur.<br/>
		/// </remarks>
		ITier VehicleSelectTier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilteredEventCount: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int FilteredEventCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilteredEventIndex: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int FilteredEventIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayType: 'PlaylistDisplayType' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		PlaylistDisplayType DisplayType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilteredEventNumber: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int FilteredEventNumber
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFeatured: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsFeatured
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlayerIsEliminated: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool LocalPlayerIsEliminated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowVehiclesUpToTier: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool AllowVehiclesUpToTier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldFinishLineCameraOnEventFinish: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool HoldFinishLineCameraOnEventFinish
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContinueOnEliminatedAllowed: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool ContinueOnEliminatedAllowed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipVehicleSelectImmediately: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool SkipVehicleSelectImmediately
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowVehicleSelectTimer: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool ShowVehicleSelectTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceLoanerVehicle: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool ForceLoanerVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAMultiTierPlaylist: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsAMultiTierPlaylist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestartOnEliminatedAllowed: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool RestartOnEliminatedAllowed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
