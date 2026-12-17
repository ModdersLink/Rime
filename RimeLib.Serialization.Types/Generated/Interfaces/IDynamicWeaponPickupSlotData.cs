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

/// <summary>DynamicWeaponPickupSlotData, in Havana, Venice, Warsaw.</summary>
public interface IDynamicWeaponPickupSlotData : IEbxSerializable
{
	int AltWeaponSlot { get; set; }
	int LinkedToWeaponSlot { get; set; }
	uint WeaponSlot { get; set; }
}
