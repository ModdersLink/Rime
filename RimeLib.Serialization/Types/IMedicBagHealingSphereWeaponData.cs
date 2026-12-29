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
	/// MedicBagHealingSphereWeaponData, declared in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMedicBagHealingSphereWeaponData :
		IBFWeaponData,
		IWeaponData
	{
		/// <remarks>
		/// Healer: 'HealingSphereData' in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Contact, Havana, Tunguska, Warsaw, Whiteshark, none in NFS12, Venice.<br/>
		/// Default: { Radius: 4.0, HealthIncSpeed: 20.0 } in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IHealingSphereData Healer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthPointsRefillSpeed: 'Float32' in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 5.0 in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float HealthPointsRefillSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthPointsPerBag: 'Float32' in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 100.0 in Casablanca, Contact, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float HealthPointsPerBag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
