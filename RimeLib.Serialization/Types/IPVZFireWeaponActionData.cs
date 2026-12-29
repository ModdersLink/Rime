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
	/// PVZFireWeaponActionData, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2.<br/>
	/// Default of PVZCommanderActionBaseData.ActionType: 3 in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IPVZFireWeaponActionData :
		IPVZCommanderActionBaseData
	{
		/// <summary>
		/// The type of PVZFireWeaponActionData.WeaponAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPVZSoldierWeaponUnlockAsset?: 'PVZSoldierWeaponUnlockAsset' from PVZGW1.<br/>
		/// IPVZCharacterWeaponUnlockAsset?: 'PVZCharacterWeaponUnlockAsset' from PVZGW2.<br/>
		/// </remarks>
		public union WeaponAssetUnion(IPVZSoldierWeaponUnlockAsset?, IPVZCharacterWeaponUnlockAsset?);

		/// <remarks>
		/// WeaponAsset: 'PVZSoldierWeaponUnlockAsset' in PVZGW1, 'PVZCharacterWeaponUnlockAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		WeaponAssetUnion WeaponAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponFiring: 'WeaponFiringData' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IWeaponFiringData? WeaponFiring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomWeaponType: 'WeaponData' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IWeaponData? CustomWeaponType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
