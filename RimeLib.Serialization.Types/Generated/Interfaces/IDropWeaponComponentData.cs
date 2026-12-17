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

/// <summary>DropWeaponComponentData, in Havana, Venice, Warsaw.</summary>
public interface IDropWeaponComponentData : IComponentData
{
	bool AllowDropWeaponOnAction { get; set; }
	CtrRef<IPickupEntityAsset> DeathPickup { get; set; }
	float DropWeaponAfterTime { get; set; }
	IList<WeaponSlot> ExcludedWeaponSlots { get; set; }
	bool ListenToAnimationWeaponDropSignal { get; set; }
	CtrRef<IPickupEntityAsset> Pickup { get; set; }
	bool RequireWeaponSlotEmpty { get; set; }
	float WeaponDropTime { get; set; }
}
