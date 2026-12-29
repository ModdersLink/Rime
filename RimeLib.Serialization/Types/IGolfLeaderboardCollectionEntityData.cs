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
	/// GolfLeaderboardCollectionEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfLeaderboardCollectionEntityData :
		IEntityData
	{
		/// <remarks>
		/// FilterInfo: 'GolfLeaderboardFilterInfo' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { LeaderboardCategoryId: "", Friends: null, LeaderboardId: "", TournamentType: 0, PeriodFilter: 0, LeaderboardPoolId: -1, Season: 0, GameplayStyle: 0, TournamentId: -1 } in Talladega.<br/>
		/// </remarks>
		IGolfLeaderboardFilterInfo FilterInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeaderboardRowList: 'GolfLeaderboardRowList' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfLeaderboardRowList? LeaderboardRowList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeaderboardPercentileRowList: 'GolfPercLeaderboardRowList' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfPercLeaderboardRowList? LeaderboardPercentileRowList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentLeaderboardData: 'GolfLeaderboardData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfLeaderboardData? CurrentLeaderboardData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerGamertag: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string PlayerGamertag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SortInfo: 'GolfLeaderboardSortInfo' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { GolfSortCriterium: 0, ColumnIndex: -1 } in Talladega.<br/>
		/// </remarks>
		IGolfLeaderboardSortInfo SortInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartRow: 'UInt32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		uint StartRow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeaderboardId: 'GolfLeaderboardId' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		GolfLeaderboardId LeaderboardId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumRowsToFetch: 'UInt32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 100 in Talladega.<br/>
		/// </remarks>
		uint NumRowsToFetch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentSeason: 'UInt32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		uint CurrentSeason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenteredOnPlayer: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool CenteredOnPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
