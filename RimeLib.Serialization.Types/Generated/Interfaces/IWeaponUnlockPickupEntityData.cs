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

/// <summary>WeaponUnlockPickupEntityData, in Havana, Venice, Warsaw.</summary>
public interface IWeaponUnlockPickupEntityData : IPickupEntityData
{
	/// <summary>In Venice.</summary>
	bool RandomlySelectOneWeapon { get; set; }
	bool UseForPersistence { get; set; }
	List<IWeaponUnlockPickupData> Weapons { get; set; }
}
