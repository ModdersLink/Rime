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
	/// LeagueReplayWeeklyRecapInfo, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden26.<br/>
	/// </remarks>
	public interface ILeagueReplayWeeklyRecapInfo
	{
		/// <remarks>
		/// LocalUserInfo: 'LeagueReplayLocalUserInfo' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: { TeamDivisionName: "", PrimaryUserBlazeId: 0, TeamPlayoffStatus: 0, TeamNextOpponentTeamId: 0, TeamKey: 0, TeamDivisionPresentationId: 0 } in Madden26.<br/>
		/// </remarks>
		ILeagueReplayLocalUserInfo LocalUserInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompletedGamesList: 'LeagueReplayGameInfo[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<ILeagueReplayGameInfo> CompletedGamesList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InProgressGamesList: 'LeagueReplayGameInfo[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<ILeagueReplayGameInfo> InProgressGamesList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviousWeekGamesList: 'LeagueReplayGameInfo[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<ILeagueReplayGameInfo> PreviousWeekGamesList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpcomingGamesList: 'LeagueReplayGameInfo[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<ILeagueReplayGameInfo> UpcomingGamesList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeagueInfo: 'LeagueReplayLeagueInfo' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { MaxCloudReplays: 3, NumUserControlledTeams: 0, IsOnlineLeague: false } in Madden26.<br/>
		/// </remarks>
		ILeagueReplayLeagueInfo LeagueInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecapFlowType: 'LeagueReplayWeeklyRecapFlowType' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		LeagueReplayWeeklyRecapFlowType RecapFlowType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
