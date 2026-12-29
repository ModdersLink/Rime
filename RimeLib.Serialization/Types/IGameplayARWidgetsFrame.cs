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
	/// GameplayARWidgetsFrame, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IGameplayARWidgetsFrame :
		IDataContainer
	{
		/// <remarks>
		/// TeamVTeamWidgetData: 'TeamVTeamWidgetData' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { TeamVTeamValues: null, HomeTeamName: "", AwayTeamName: "", CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, StatTypeToTrigger: -1, HomeCrestID: 0, AwayCrestID: 0 } in FC25, FC26.<br/>
		/// </remarks>
		ITeamVTeamWidgetData TeamVTeamWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerStatWidgetData: 'PlayerStatWidgetData' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { PlayerStatInfoPanelData: { StatName: "", Title: "", CrestID: 0 }, PlayerStatPlayerInfoData: null, CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, StatType: -1 } in FC25, FC26.<br/>
		/// </remarks>
		IPlayerStatWidgetData PlayerStatWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotsWidgetData: 'ShotsWidgetData' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { AwayShots: null, HomeShots: null, CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, Goals: 0, OffTarget: 0, CrestID: 0, ShootingSide: -1, OnTarget: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IShotsWidgetData ShotsWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggeredInfo: 'TriggeredInfo[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ITriggeredInfo> TriggeredInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchJournalWidgetData: 'MatchJournalWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, BroadcastStoryType: -1, PlayerDBId: 0, Side: -1 } in FC25, FC26.<br/>
		/// </remarks>
		IMatchJournalWidgetData MatchJournalWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FvFCountdownWidgetData: 'FvFCountdownWidgetData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { CommonWidgetData: { PlayerId: 0, ShotFromFoot: 0, ShotPosX: 0.0, ReplayType: 0, ShotPosZ: 0.0, IsEnabled: false }, CountNumber: 0, CountdownType: -1 } in FC25, FC26.<br/>
		/// </remarks>
		IFvFCountdownWidgetData FvFCountdownWidgetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
