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

/// <summary>CustomizeSoldierData, in Havana, Venice, Warsaw.</summary>
public interface ICustomizeSoldierData : ICustomizeCharacterData
{
	WeaponSlot ActiveSlot { get; set; }
	CtrRef<IPickupEntityAsset> DeathPickup { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> DeathPickupPerWeaponList { get; set; }
	bool DisableDeathPickup { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool KeepCurrentActiveSlot { get; set; }
	bool RemoveAllExistingWeapons { get; set; }
	List<IUnlockWeaponAndSlot> Weapons { get; set; }
}
