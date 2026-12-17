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

/// <summary>UnlockWeaponAndSlot, in Havana, Venice, Warsaw.</summary>
public interface IUnlockWeaponAndSlot : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IUnlockAssetBase> CustomizationUnlockAssets { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PassiveGadget { get; set; }
	WeaponSlot Slot { get; set; }
	RefArray<IUnlockAssetBase> UnlockAssets { get; set; }
	CtrRef<ISoldierWeaponUnlockAsset> Weapon { get; set; }
}
