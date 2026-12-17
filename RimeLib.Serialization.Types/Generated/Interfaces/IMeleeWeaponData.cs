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

/// <summary>MeleeWeaponData, in Havana, Venice, Warsaw.</summary>
public interface IMeleeWeaponData : IWeaponData
{
	/// <summary>In Havana.</summary>
	MeleeVariationEnum MeleeVariation { get; set; }
	bool UseCannedAnimation { get; set; }
	bool UseSphereDamage { get; set; }
}
