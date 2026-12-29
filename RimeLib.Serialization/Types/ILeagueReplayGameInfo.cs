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
	/// LeagueReplayGameInfo, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden26.<br/>
	/// </remarks>
	public interface ILeagueReplayGameInfo
	{
		/// <remarks>
		/// HomeTeamData: 'LeagueReplayTeamData' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: { DivisionalName: "", TeamLocation: "", TeamName: "", PostGameTeamRecord: { TeamTies: 0, TeamWins: 0, TeamLosses: 0 }, PreGameTeamRecord: { TeamTies: 0, TeamWins: 0, TeamLosses: 0 }, UniformIndex: 0, UniformHelmetPartNumber: 0, DivisionId: 0, TeamLosses: 0, TeamColor: 0, PostGameWinLossStreak: 0, TeamKey: 0, DivisionStanding: 0, ConferenceStanding: 0, TeamWins: 0, PlayOffStatus: 0, UniformJerseyPartNumber: 0, UniformSocksPartNumber: 0, CityId: 0, ConferenceId: 0, TeamTies: 0, UniformShoesPartNumber: 0, UniformPantPartNumber: 0, TeamLogoId: 0, TeamID: 0, WinLossStreak: 0 } in Madden26.<br/>
		/// </remarks>
		ILeagueReplayTeamData HomeTeamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwayTeamData: 'LeagueReplayTeamData' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: { DivisionalName: "", TeamLocation: "", TeamName: "", PostGameTeamRecord: { TeamTies: 0, TeamWins: 0, TeamLosses: 0 }, PreGameTeamRecord: { TeamTies: 0, TeamWins: 0, TeamLosses: 0 }, UniformIndex: 0, UniformHelmetPartNumber: 0, DivisionId: 0, TeamLosses: 0, TeamColor: 0, PostGameWinLossStreak: 0, TeamKey: 0, DivisionStanding: 0, ConferenceStanding: 0, TeamWins: 0, PlayOffStatus: 0, UniformJerseyPartNumber: 0, UniformSocksPartNumber: 0, CityId: 0, ConferenceId: 0, TeamTies: 0, UniformShoesPartNumber: 0, UniformPantPartNumber: 0, TeamLogoId: 0, TeamID: 0, WinLossStreak: 0 } in Madden26.<br/>
		/// </remarks>
		ILeagueReplayTeamData AwayTeamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserData: 'LeagueReplayUserData' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: { AwayUserBlazeId: 0, HomeUserBlazeId: 0, HomeUserGamertag: "", AwayUserGamertag: "", IsUserGame: false, IsSimmed: false } in Madden26.<br/>
		/// </remarks>
		ILeagueReplayUserData UserData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SavedReplays: 'LeagueReplaySavedReplayData[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<ILeagueReplaySavedReplayData> SavedReplays
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoringSummaryList: 'LeagueReplayScoringSummary[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<ILeagueReplayScoringSummary> ScoringSummaryList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackedPlaysList: 'LeagueReplayTrackedPlay[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<ILeagueReplayTrackedPlay> TrackedPlaysList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnvironmentData: 'LeagueReplayEnvironmentData' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Wind: 0, WeekType: 0, StadiumID: 0, CityID: 0, Temperature: 0, SeasonGameID: 0, Week: 0, GameDay: 1, CloudCover: 0, Precipitation: 0, Year: 0, GameStartTime: 0, WeatherType: 0 } in Madden26.<br/>
		/// </remarks>
		ILeagueReplayEnvironmentData EnvironmentData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinalHomeScore: 'Int32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		int FinalHomeScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStatus: 'LeagueReplayGameStatus' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		LeagueReplayGameStatus GameStatus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinalAwayScore: 'Int32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		int FinalAwayScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
