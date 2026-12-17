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

/// <summary>WeaponStateEntityData, in Havana, Venice, Warsaw.</summary>
public interface IWeaponStateEntityData : IEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	int Ammo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int AmmoInMags { get; set; }
	Realm Realm { get; set; }
	int WeaponSlot { get; set; }
}
