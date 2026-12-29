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
	/// BWScatterContentEncounterEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWScatterContentEncounterEntityData :
		IBWEncounterEntityData
	{
		/// <remarks>
		/// ScatterContentSettings: 'ScatterContentSettings' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Category: -1, TuningOverride: null, ShouldPersist: true } in DAI.<br/>
		/// </remarks>
		IScatterContentSettings ScatterContentSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
