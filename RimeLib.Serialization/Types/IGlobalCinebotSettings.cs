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
	/// GlobalCinebotSettings, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// Default of SystemSettings.Name: "CinebotSettings" in Contact, DAI.<br/>
	/// </remarks>
	public interface IGlobalCinebotSettings :
		ISystemSettings
	{
		/// <remarks>
		/// DefaultTimelineCameraMode: 'CinebotModeData' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		ICinebotModeData? DefaultTimelineCameraMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
