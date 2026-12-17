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

/// <summary>WeaponUnlockPickupData, in Havana, Venice, Warsaw.</summary>
public interface IWeaponUnlockPickupData : IEbxSerializable
{
	int AltWeaponSlot { get; set; }
	/// <summary>In Venice.</summary>
	bool DefaultToFullAmmo { get; set; }
	int LinkedToWeaponSlot { get; set; }
	uint MaxAmmo { get; set; }
	uint MinAmmo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UnlimitedAmmoPickup { get; set; }
	IUnlockWeaponAndSlot UnlockWeaponAndSlot { get; set; }
}
