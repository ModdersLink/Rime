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
	/// ObjectiveFootprintSettings, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IObjectiveFootprintSettings
	{
		/// <remarks>
		/// EncounterType: 'EncounterType' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IEncounterType? EncounterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Prefab: 'PrefabBlueprint' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IPrefabBlueprint? Prefab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GuardSettings: 'ObjectiveGuardSettings' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { MinGuardClusters: 1, MaxGuardClusters: 1, MinGuardRadius: 5.0, MaxGuardRadius: 10.0 } in Casablanca, { MinGuardRadius: 5.0, MaxGuardRadius: 10.0, MinGuardClusters: 1, MaxGuardClusters: 1 } in Glacier, { MaxGuardRadius: 10.0, MinGuardClusters: 1, MaxGuardClusters: 1, MinGuardRadius: 5.0 } in Kingston.<br/>
		/// </remarks>
		IObjectiveGuardSettings GuardSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
