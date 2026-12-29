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
	/// DynamicEncounterSettings, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IDynamicEncounterSettings :
		ISystemSettings
	{
		/// <remarks>
		/// EncounterRarities: 'DynamnicEncounterRarities' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable in Beyond, Glacier, Morrison.<br/>
		/// Default: { UltraRare: 0.1, Common: 1.0, Uncommon: 0.7, Rare: 0.4 } in Beyond, { Rare: 0.4, UltraRare: 0.1, Common: 1.0, Uncommon: 0.7 } in Glacier, { Uncommon: 0.7, UltraRare: 0.1, Rare: 0.4, Common: 1.0 } in Morrison.<br/>
		/// </remarks>
		IDynamnicEncounterRarities EncounterRarities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
