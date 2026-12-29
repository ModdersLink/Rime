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
	/// PlaylistParInfoEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IPlaylistParInfoEntityData :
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
		/// CourseData: 'GolfModesBackendCourseData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfModesBackendCourseData? CourseData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
