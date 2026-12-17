///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>SoldierWeaponUnlockAsset, in Havana, Venice, Warsaw.</summary>
public interface ISoldierWeaponUnlockAsset : IUnlockAssetBase
{
	/// <summary>In Warsaw.</summary>
	uint Category { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISoldierWeaponCustomizationAsset> Customization { get; set; }
	CtrRef<IUnlockAssetBase> Extra { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBlueprint> NonStreamedBlueprint { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUnlockToBlueprintBundle> UnlockToBlueprintBundle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Value { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoldierWeaponBlueprint> Weapon { get; set; }
	/// <summary>In Havana.</summary>
	IBlueprintBundleReference Weapon1pBlueprintBundleReference { get; set; }
	/// <summary>In Warsaw.</summary>
	string Weapon1pBundleName { get; set; }
	/// <summary>In Havana.</summary>
	IBlueprintBundleReference WeaponBlueprintBundleReference { get; set; }
	/// <summary>In Warsaw.</summary>
	string WeaponBundleName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IStoredWeaponData WeaponData { get; set; }
	uint WeaponIdentifier { get; set; }
}
