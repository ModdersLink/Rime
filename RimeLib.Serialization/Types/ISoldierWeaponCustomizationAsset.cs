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
	/// SoldierWeaponCustomizationAsset, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoldierWeaponCustomizationAsset :
		IDataContainerPolicyAsset,
		ICustomizationAsset,
		IAsset
	{
		/// <remarks>
		/// Customization: 'CustomizationTable' in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ICustomizationTable? Customization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponDefinition: 'MeshDefinition' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IMeshDefinition? WeaponDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blueprint: 'SoldierWeaponBlueprint' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ISoldierWeaponBlueprint? Blueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponData: 'StoredWeaponData' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { AnimBaseSet: 0, WeaponClass: 0, MagCount: 0, MagCapacity: 0, SwitchToPrimaryWhenOutOfAmmo: false } in Kingston.<br/>
		/// </remarks>
		IStoredWeaponData WeaponData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponIdentifier: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		uint WeaponIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
