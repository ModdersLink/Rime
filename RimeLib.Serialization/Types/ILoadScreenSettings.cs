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
	/// LoadScreenSettings, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of SystemSettings.Name: "LoadScreenSettings" in Contact.<br/>
	/// </remarks>
	public interface ILoadScreenSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Data: 'LoadingScreensData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ILoadingScreensData? Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
