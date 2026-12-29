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
	/// LeagueReplayHalftimeInfo, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden26.<br/>
	/// </remarks>
	public interface ILeagueReplayHalftimeInfo
	{
		/// <remarks>
		/// LastMatchup: 'LeagueReplayGameInfo' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: { HomeTeamData: { DivisionalName: "", TeamLocation: "", TeamName: "", PostGameTeamRecord: { TeamTies: 0, TeamWins: 0, TeamLosses: 0 }, PreGameTeamRecord: { TeamTies: 0, TeamWins: 0, TeamLosses: 0 }, UniformIndex: 0, UniformHelmetPartNumber: 0, DivisionId: 0, TeamLosses: 0, TeamColor: 0, PostGameWinLossStreak: 0, TeamKey: 0, DivisionStanding: 0, ConferenceStanding: 0, TeamWins: 0, PlayOffStatus: 0, UniformJerseyPartNumber: 0, UniformSocksPartNumber: 0, CityId: 0, ConferenceId: 0, TeamTies: 0, UniformShoesPartNumber: 0, UniformPantPartNumber: 0, TeamLogoId: 0, TeamID: 0, WinLossStreak: 0 }, AwayTeamData: { DivisionalName: "", TeamLocation: "", TeamName: "", PostGameTeamRecord: { TeamTies: 0, TeamWins: 0, TeamLosses: 0 }, PreGameTeamRecord: { TeamTies: 0, TeamWins: 0, TeamLosses: 0 }, UniformIndex: 0, UniformHelmetPartNumber: 0, DivisionId: 0, TeamLosses: 0, TeamColor: 0, PostGameWinLossStreak: 0, TeamKey: 0, DivisionStanding: 0, ConferenceStanding: 0, TeamWins: 0, PlayOffStatus: 0, UniformJerseyPartNumber: 0, UniformSocksPartNumber: 0, CityId: 0, ConferenceId: 0, TeamTies: 0, UniformShoesPartNumber: 0, UniformPantPartNumber: 0, TeamLogoId: 0, TeamID: 0, WinLossStreak: 0 }, UserData: { AwayUserBlazeId: 0, HomeUserBlazeId: 0, HomeUserGamertag: "", AwayUserGamertag: "", IsUserGame: false, IsSimmed: false }, SavedReplays: null, ScoringSummaryList: null, TrackedPlaysList: null, EnvironmentData: { Wind: 0, WeekType: 0, StadiumID: 0, CityID: 0, Temperature: 0, SeasonGameID: 0, Week: 0, GameDay: 1, CloudCover: 0, Precipitation: 0, Year: 0, GameStartTime: 0, WeatherType: 0 }, FinalHomeScore: 0, GameStatus: 0, FinalAwayScore: 0 } in Madden26.<br/>
		/// </remarks>
		ILeagueReplayGameInfo LastMatchup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
	}
}
