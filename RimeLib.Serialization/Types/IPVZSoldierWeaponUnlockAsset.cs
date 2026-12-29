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
	/// PVZSoldierWeaponUnlockAsset, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IPVZSoldierWeaponUnlockAsset :
		ISoldierWeaponUnlockAsset
	{
		/// <remarks>
		/// WeaponUpgrades: 'WeaponUpgradeTable' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IWeaponUpgradeTable? WeaponUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
