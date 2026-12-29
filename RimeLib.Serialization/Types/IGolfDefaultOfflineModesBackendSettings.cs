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
	/// GolfDefaultOfflineModesBackendSettings, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfDefaultOfflineModesBackendSettings :
		ISystemSettings
	{
		/// <remarks>
		/// PlayNow: 'PlayNowSettings' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { PlayNowInstances: null, DefaultCourseOrder: "", EventInfoTimerLength: 0 } in Talladega.<br/>
		/// </remarks>
		IPlayNowSettings PlayNow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameFormats: 'GameFormatSettings[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGameFormatSettings> GameFormats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
