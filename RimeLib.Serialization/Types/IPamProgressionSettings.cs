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
	/// PamProgressionSettings, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// Default of SystemSettings.Name: "PamProgression" in Pamplona.<br/>
	/// </remarks>
	public interface IPamProgressionSettings :
		ISystemSettings
	{
		/// <remarks>
		/// PlayerProgressionData: 'PamProgressionData' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IPamProgressionData? PlayerProgressionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
