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

/// <summary>WeaponMagazineModifier, in Havana, Venice, Warsaw.</summary>
public interface IWeaponMagazineModifier : IWeaponModifierBase
{
	/// <summary>In Warsaw.</summary>
	int InitialNumberOfMagazines { get; set; }
	int MagazineCapacity { get; set; }
	int NumberOfMagazines { get; set; }
}
