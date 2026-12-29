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
	/// GolfCareerPlayoffsHelperEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfCareerPlayoffsHelperEntityData :
		IEntityData
	{
		/// <remarks>
		/// Playlist: 'GolfCoursePlaylistData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Playoffs: null, Playlist: null, PlaylistStartIndex: 0, PlayoffsMode: 0 } in Talladega.<br/>
		/// </remarks>
		IGolfCoursePlaylistData Playlist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScorecardInfo: 'ScoreInfoList' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { ScoresInfo: null } in Talladega.<br/>
		/// </remarks>
		IScoreInfoList ScorecardInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentHoleIndex: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int CurrentHoleIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlternateEvent: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool AlternateEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GetTournamentFromStage: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool GetTournamentFromStage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
