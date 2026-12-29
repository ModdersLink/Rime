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
	/// PreferredPlayerSpawnSettings, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IPreferredPlayerSpawnSettings
	{
		/// <remarks>
		/// Default: 'PlayerSpawnSearchSettings' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { MinRadius: 0.0, MaxRadius: 50.0 } in Casablanca, Kingston, { MaxRadius: 50.0, MinRadius: 0.0 } in Glacier.<br/>
		/// </remarks>
		IPlayerSpawnSearchSettings Default
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modifiers: 'PlayerSpawnSearchModifier[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IPlayerSpawnSearchModifier> Modifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
