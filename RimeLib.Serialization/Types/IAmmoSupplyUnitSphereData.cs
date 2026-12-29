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
	/// AmmoSupplyUnitSphereData, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAmmoSupplyUnitSphereData :
		ISupplyUnitSphereData
	{
		/// <remarks>
		/// IgnoredWeaponClasses: 'WeaponClassEnum[]' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<WeaponClassEnum> IgnoredWeaponClasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusiveForWeaponClasses: 'WeaponClassEnum[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<WeaponClassEnum> ExclusiveForWeaponClasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupplyLimitedClasses: 'WeaponClassSupplyLimit[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IWeaponClassSupplyLimit?> SupplyLimitedClasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupplyMethod: 'SupplyMethod' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		SupplyMethod SupplyMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedUpAutoReplenish: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool SpeedUpAutoReplenish
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSupplyIndividualBullets: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool ForceSupplyIndividualBullets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSupplyMethod: 'WeaponSupplyMethod' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		WeaponSupplyMethod WeaponSupplyMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupplyAutoDropSlots: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool SupplyAutoDropSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
