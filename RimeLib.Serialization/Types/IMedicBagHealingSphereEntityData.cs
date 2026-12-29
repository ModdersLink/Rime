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
	/// MedicBagHealingSphereEntityData, declared in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMedicBagHealingSphereEntityData :
		IExplosionPackEntityData
	{
		/// <remarks>
		/// Healer: 'HealingSphereData' in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, PVZGW1, Tunguska, Warsaw, Whiteshark, none in NFS12, Venice.<br/>
		/// Default: { Radius: 4.0, HealthIncSpeed: 20.0 } in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IHealingSphereData Healer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
