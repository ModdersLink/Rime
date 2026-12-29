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
	/// SharedAmmoList, declared in Casablanca, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier.<br/>
	/// </remarks>
	public interface ISharedAmmoList :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Pouches: 'AmmoPouch[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IAmmoPouch> Pouches
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxWeight: 'Float32' in Casablanca, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Blittable in Glacier.<br/>
		/// Default: 1000.0 in Casablanca, 500.0 in Glacier.<br/>
		/// </remarks>
		float MaxWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponAmmos: 'SharedWeaponAmmoDefinition[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<ISharedWeaponAmmoDefinition> WeaponAmmos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleAmmos: 'VehicleAmmoTypeDefinition[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IVehicleAmmoTypeDefinition> VehicleAmmos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GadgetLimits: 'GadgetLimitDefinition[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IGadgetLimitDefinition> GadgetLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// pouches: 'AmmoPouch[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAmmoPouch> pouches
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
