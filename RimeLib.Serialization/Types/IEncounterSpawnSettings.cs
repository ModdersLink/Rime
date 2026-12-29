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
	/// EncounterSpawnSettings, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IEncounterSpawnSettings :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ExtendedSpawnSettings: 'EncounterExtendedSpawnSettings' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IEncounterExtendedSpawnSettings? ExtendedSpawnSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BasicSpawnSettings: 'EncounterBasicSpawnSettings' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { GuardEnabled: true, LocatorEnabled: true, ReinforcementEnabled: false } in Casablanca, { ReinforcementEnabled: false, GuardEnabled: true, LocatorEnabled: true } in Glacier, Kingston.<br/>
		/// </remarks>
		IEncounterBasicSpawnSettings BasicSpawnSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
