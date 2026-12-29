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
	/// TelemetryGameEndCustomHeader, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface ITelemetryGameEndCustomHeader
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

		/// <remarks>
		/// match_results: 'TelemetryMatchResults' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { result: "", wave_reached: 0, deaths: null } in Contact.<br/>
		/// </remarks>
		ITelemetryMatchResults match_results
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// wave_objectives: 'TelemetryWaveObjective[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ITelemetryWaveObjective> wave_objectives
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// map: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string map
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
