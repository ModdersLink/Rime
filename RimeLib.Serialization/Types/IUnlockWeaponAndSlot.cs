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
	/// UnlockWeaponAndSlot, declared in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IUnlockWeaponAndSlot
	{
		/// <summary>
		/// The type of UnlockWeaponAndSlot.Weapon, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoldierWeaponUnlockAsset?: 'SoldierWeaponUnlockAsset' from Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IPVZCharacterWeaponUnlockAsset?: 'PVZCharacterWeaponUnlockAsset' from PVZGW2.<br/>
		/// </remarks>
		public union WeaponUnion(ISoldierWeaponUnlockAsset?, IDataContainer?, IPVZCharacterWeaponUnlockAsset?);

		/// <summary>
		/// The type of UnlockWeaponAndSlot.UnlockAssets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUnlockAssetBase?&gt;: 'UnlockAssetBase[]' from Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union UnlockAssetsUnion(IList<IUnlockAssetBase?>, IList<IDataContainer?>);

		/// <remarks>
		/// Weapon: 'SoldierWeaponUnlockAsset' in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW, 'PVZCharacterWeaponUnlockAsset' in PVZGW2.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		WeaponUnion Weapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slot: 'WeaponSlot' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: 14 in Casablanca, 11 in Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		WeaponSlot Slot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomizationUnlockAssets: 'UnlockAssetBase[]' in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IUnlockAssetBase?> CustomizationUnlockAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockAssets: 'UnlockAssetBase[]' in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		UnlockAssetsUnion UnlockAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassiveGadget: 'ValueUnlockAsset' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IValueUnlockAsset? PassiveGadget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomUnlocks: 'PartList[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IPartList> RandomUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
