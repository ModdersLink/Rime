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

/// <summary>WeaponPickupData, in Venice.</summary>
public interface IWeaponPickupData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	int AltWeaponSlot { get; set; }
	/// <summary>In Venice.</summary>
	int LinkedToWeaponSlot { get; set; }
	/// <summary>In Venice.</summary>
	uint MaxAmmo { get; set; }
	/// <summary>In Venice.</summary>
	uint MinAmmo { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoldierWeaponBlueprint> Weapon { get; set; }
	/// <summary>In Venice.</summary>
	uint WeaponSlot { get; set; }
}
