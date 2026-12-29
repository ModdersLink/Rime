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
	/// PVZPrestigeLevelQueryEntityData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZPrestigeLevelQueryEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of PVZPrestigeLevelQueryEntityData.PrimaryWeaponAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPVZCharacterWeaponUnlockAsset?: 'PVZCharacterWeaponUnlockAsset' from PVZGW2.<br/>
		/// IPVZCharacterWeaponAsset?: 'PVZCharacterWeaponAsset' from PVZGW3.<br/>
		/// </remarks>
		public union PrimaryWeaponAssetUnion(IPVZCharacterWeaponUnlockAsset?, IPVZCharacterWeaponAsset?);

		/// <remarks>
		/// Realm: 'Realm' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryWeaponAsset: 'PVZCharacterWeaponUnlockAsset' in PVZGW2, 'PVZCharacterWeaponAsset' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		PrimaryWeaponAssetUnion PrimaryWeaponAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
