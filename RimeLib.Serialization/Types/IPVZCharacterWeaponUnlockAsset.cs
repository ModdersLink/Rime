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
	/// PVZCharacterWeaponUnlockAsset, declared in PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZCharacterWeaponUnlockAsset :
		IWeaponUnlockAsset
	{
		/// <remarks>
		/// WeaponBlueprintBundleReference: 'BlueprintBundleReference' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// Default: { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" } }, Parents: null, ContainsControllable: false } in PVZGW2.<br/>
		/// </remarks>
		IBlueprintBundleReference WeaponBlueprintBundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weapon1pBlueprintBundleReference: 'BlueprintBundleReference' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// Default: { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" } }, Parents: null, ContainsControllable: false } in PVZGW2.<br/>
		/// </remarks>
		IBlueprintBundleReference Weapon1pBlueprintBundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonStreamedBlueprint: 'Blueprint' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IBlueprint? NonStreamedBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Extra: 'UnlockAssetBase' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IUnlockAssetBase? Extra
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponIdentifier: 'UInt32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 0 in PVZGW2.<br/>
		/// </remarks>
		uint WeaponIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'UInt32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 0 in PVZGW2.<br/>
		/// </remarks>
		uint Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponData: 'StoredWeaponData' in PVZGW2.<br/>
		/// Flags: Blittable in PVZGW2.<br/>
		/// Default: { WeaponClass: 0, MagCount: 0, MagCapacity: 0, SwitchToPrimaryWhenOutOfAmmo: false } in PVZGW2.<br/>
		/// </remarks>
		IStoredWeaponData WeaponData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockToBlueprintBundle: 'UnlockToBlueprintBundle[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IUnlockToBlueprintBundle> UnlockToBlueprintBundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponUpgrades: 'WeaponUpgradeTable' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IWeaponUpgradeTable? WeaponUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoiceOverLabel: 'VoiceOverLabel' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IVoiceOverLabel? VoiceOverLabel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
