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

/// <summary>AmmoSupplyUnitSphereData, in Havana, Warsaw.</summary>
public interface IAmmoSupplyUnitSphereData : ISupplyUnitSphereData, IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	IList<WeaponClassEnum> IgnoredWeaponClasses { get; set; }
	/// <summary>In Havana.</summary>
	bool SupplyAutoDropSlots { get; set; }
}
