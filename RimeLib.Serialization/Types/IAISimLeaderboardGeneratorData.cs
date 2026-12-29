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
	/// AISimLeaderboardGeneratorData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IAISimLeaderboardGeneratorData :
		IEntityData
	{
		/// <remarks>
		/// FutureAISimLeaderboard: 'AISimLeaderList' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Rows: null } in Talladega.<br/>
		/// </remarks>
		IAISimLeaderList FutureAISimLeaderboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresentAISimLeaderboard: 'AISimLeaderList' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Rows: null } in Talladega.<br/>
		/// </remarks>
		IAISimLeaderList PresentAISimLeaderboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentEventLeaders: 'TournamentLeaderList' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		ITournamentLeaderList? CurrentEventLeaders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentRoundLeaderboard: 'GolfSimulationAILeaderboardDataList' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfSimulationAILeaderboardDataList? CurrentRoundLeaderboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentRound: 'RoundId' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: -1 in Talladega.<br/>
		/// </remarks>
		RoundId CurrentRound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
