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
	/// EncounterExtendedSpawnSettings, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IEncounterExtendedSpawnSettings :
		IDataContainer
	{
		/// <remarks>
		/// GuardClusterSettings: 'SpawnClusterSetting' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { MinClusterSize: 1, MaxClusterSize: 1, MinClusterRadius: 1.0, MaxClusterRadius: 2.0 } in Casablanca, { MinClusterRadius: 1.0, MaxClusterRadius: 2.0, MinClusterSize: 1, MaxClusterSize: 1 } in Glacier, { MaxClusterRadius: 2.0, MinClusterSize: 1, MaxClusterSize: 1, MinClusterRadius: 1.0 } in Kingston.<br/>
		/// </remarks>
		ISpawnClusterSetting GuardClusterSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocatorClusterSettings: 'SpawnClusterSetting' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { MinClusterSize: 1, MaxClusterSize: 1, MinClusterRadius: 1.0, MaxClusterRadius: 2.0 } in Casablanca, { MinClusterRadius: 1.0, MaxClusterRadius: 2.0, MinClusterSize: 1, MaxClusterSize: 1 } in Glacier, { MaxClusterRadius: 2.0, MinClusterSize: 1, MaxClusterSize: 1, MinClusterRadius: 1.0 } in Kingston.<br/>
		/// </remarks>
		ISpawnClusterSetting LocatorClusterSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomPointClusterSettings: 'SpawnClusterSetting' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { MinClusterSize: 1, MaxClusterSize: 1, MinClusterRadius: 1.0, MaxClusterRadius: 2.0 } in Casablanca, { MinClusterRadius: 1.0, MaxClusterRadius: 2.0, MinClusterSize: 1, MaxClusterSize: 1 } in Glacier, { MaxClusterRadius: 2.0, MinClusterSize: 1, MaxClusterSize: 1, MinClusterRadius: 1.0 } in Kingston.<br/>
		/// </remarks>
		ISpawnClusterSetting RandomPointClusterSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReinforcementClusterSettings: 'SpawnClusterSetting' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { MinClusterSize: 1, MaxClusterSize: 1, MinClusterRadius: 1.0, MaxClusterRadius: 2.0 } in Casablanca, { MinClusterRadius: 1.0, MaxClusterRadius: 2.0, MinClusterSize: 1, MaxClusterSize: 1 } in Glacier, { MaxClusterRadius: 2.0, MinClusterSize: 1, MaxClusterSize: 1, MinClusterRadius: 1.0 } in Kingston.<br/>
		/// </remarks>
		ISpawnClusterSetting ReinforcementClusterSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
