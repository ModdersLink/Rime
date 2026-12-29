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
	/// SoldierWeaponUnlockAsset, declared in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoldierWeaponUnlockAsset :
		IWeaponUnlockAsset,
		IUnlockAssetBase
	{
		/// <summary>
		/// The type of SoldierWeaponUnlockAsset.Extra, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUnlockAssetBase?: 'UnlockAssetBase' from Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ExtraUnion(IUnlockAssetBase?, IDataContainer?);

		/// <summary>
		/// The type of SoldierWeaponUnlockAsset.Weapon, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ISoldierWeaponBlueprint?: 'SoldierWeaponBlueprint' from NFS12, Venice.<br/>
		/// </remarks>
		public union WeaponUnion(IDataContainer?, ISoldierWeaponBlueprint?);

		/// <remarks>
		/// WeaponBlueprintBundleReference: 'BlueprintBundleReference' in Casablanca, Contact, Havana, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" } }, Parents: null, ContainsControllable: false } in Casablanca, Tunguska, Whiteshark, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Parents: null, ContainsControllable: false } in Contact, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0 } }, Parents: null, ContainsControllable: false } in Havana, { Parents: null, Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Name: "", ContainsControllable: false } in Incom, Walrus.<br/>
		/// </remarks>
		IBlueprintBundleReference WeaponBlueprintBundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weapon1pBlueprintBundleReference: 'BlueprintBundleReference' in Casablanca, Contact, Havana, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" } }, Parents: null, ContainsControllable: false } in Casablanca, Tunguska, Whiteshark, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Parents: null, ContainsControllable: false } in Contact, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0 } }, Parents: null, ContainsControllable: false } in Havana, { Parents: null, Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Name: "", ContainsControllable: false } in Incom, Walrus.<br/>
		/// </remarks>
		IBlueprintBundleReference Weapon1pBlueprintBundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonStreamedBlueprint: 'Blueprint' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IBlueprint? NonStreamedBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Customization: 'SoldierWeaponCustomizationAsset' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ISoldierWeaponCustomizationAsset? Customization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Extra: 'UnlockAssetBase' in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ExtraUnion Extra
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponClass: 'DataContainerPolicyAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IDataContainerPolicyAsset? WeaponClass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockToApplyToCloneWeapon: 'UnlockAssetBase' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IUnlockAssetBase? UnlockToApplyToCloneWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloneWeaponRequiredUnlock: 'UnlockAssetBase' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IUnlockAssetBase? CloneWeaponRequiredUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AddCloneWeaponToSlot: 'Int32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: -1 in Casablanca, Tunguska.<br/>
		/// </remarks>
		int AddCloneWeaponToSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponIdentifier: 'UInt32' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint WeaponIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'UInt32' in Casablanca, Contact, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponData: 'StoredWeaponData' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Contact, PVZGW1, Tunguska, Warsaw, Whiteshark, none in Havana.<br/>
		/// Default: { WeaponClass: 0, MagCount: 0, MagCapacity: 0, AnimBaseSet: 0, SwitchToPrimaryWhenOutOfAmmo: false } in Casablanca, Incom, Tunguska, Whiteshark, { WeaponClass: 0, MagCount: 0, MagCapacity: 0, SwitchToPrimaryWhenOutOfAmmo: false } in Contact, PVZGW1, Warsaw, { SuppressionData: null, WeaponClass: 0, MagCount: 0, MagCapacity: 0, SpecialWeaponFlags: 0, SwitchToPrimaryWhenOutOfAmmo: false } in Havana, { WeaponClass: 0, MagCount: 0, MagCapacity: 0, AnimBaseSet: 0, UndeployTime: -1.0, SwitchToPrimaryWhenOutOfAmmo: false } in Walrus.<br/>
		/// </remarks>
		IStoredWeaponData WeaponData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockToBlueprintBundle: 'UnlockToBlueprintBundle[]' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IUnlockToBlueprintBundle> UnlockToBlueprintBundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelatedWeaponParts: 'UnlocksToUnlock[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IUnlocksToUnlock> RelatedWeaponParts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockRemappings: 'SoldierWeaponUnlockRemappingData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<ISoldierWeaponUnlockRemappingData> UnlockRemappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OtherWeaponUnlockMappings: 'OtherSoldierWeaponUnlockMappingData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IOtherSoldierWeaponUnlockMappingData> OtherWeaponUnlockMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'ValueUnlockAsset' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IValueUnlockAsset? Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weapon: 'DataContainer' in MOHW, 'SoldierWeaponBlueprint' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		WeaponUnion Weapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubCategory: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? SubCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Manufacturer: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? Manufacturer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponBundleName: 'CString' in PVZGW1, Warsaw.<br/>
		/// Flags: LayoutImmutable in PVZGW1, Warsaw.<br/>
		/// Default: "" in PVZGW1, Warsaw.<br/>
		/// </remarks>
		string WeaponBundleName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weapon1pBundleName: 'CString' in PVZGW1, Warsaw.<br/>
		/// Flags: LayoutImmutable in PVZGW1, Warsaw.<br/>
		/// Default: "" in PVZGW1, Warsaw.<br/>
		/// </remarks>
		string Weapon1pBundleName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
