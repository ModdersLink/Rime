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
	/// WeaponUpgradeTable, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IWeaponUpgradeTable :
		IDataContainer
	{
		/// <remarks>
		/// Upgrades: 'WeaponUpgradeUnlockAsset[]' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IList<IWeaponUpgradeUnlockAsset?> Upgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualUpgrades: 'WeaponVisualUpgradeUnlockAsset[]' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IList<IWeaponVisualUpgradeUnlockAsset?> VisualUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomizedSkins: 'PVZVisualUnlockAsset[]' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IList<IPVZVisualUnlockAsset?> CustomizedSkins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectableUpgrades: 'WeaponUpgradeUnlockAsset[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IWeaponUpgradeUnlockAsset?> SelectableUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonSelectableUpgrades: 'WeaponUpgradeUnlockAsset[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IWeaponUpgradeUnlockAsset?> NonSelectableUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
