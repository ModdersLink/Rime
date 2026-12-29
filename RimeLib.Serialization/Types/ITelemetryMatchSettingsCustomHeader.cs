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
	/// TelemetryMatchSettingsCustomHeader, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface ITelemetryMatchSettingsCustomHeader
	{
		/// <remarks>
		/// match_settings: 'TelemetryMatchSettings' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { enemy: "", team: null, tut: "", is_private: "", lobdur: 0, srchdur: 0, quick: "", rand_diff: "", rand_map: "", rand_enemy: "", seas: "", mods: null, diff: "" } in Contact.<br/>
		/// </remarks>
		ITelemetryMatchSettings match_settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
