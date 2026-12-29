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
	/// GolfSimulationAIInputInfo, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfSimulationAIInputInfo :
		IDataContainer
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
		/// WeatherSetting: 'GolfWeatherInfo' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { MinWindSpeed: 0, MaxWindSpeed: 0 } in Talladega.<br/>
		/// </remarks>
		IGolfWeatherInfo WeatherSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIDifficulty: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int AIDifficulty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
