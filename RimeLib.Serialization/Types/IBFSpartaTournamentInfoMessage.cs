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
	/// BFSpartaTournamentInfoMessage, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFSpartaTournamentInfoMessage :
		ISpartaPayload
	{
		/// <remarks>
		/// TournamentTitle: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "" in Casablanca.<br/>
		/// </remarks>
		string TournamentTitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YourTeamData: 'TournamentTeamData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { TeamId: 0, TeamName: "", TeamIcon: "" } in Casablanca.<br/>
		/// </remarks>
		ITournamentTeamData YourTeamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyTeamData: 'TournamentTeamData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { TeamId: 0, TeamName: "", TeamIcon: "" } in Casablanca.<br/>
		/// </remarks>
		ITournamentTeamData EnemyTeamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
