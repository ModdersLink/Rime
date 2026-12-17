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

/// <summary>FlashlightWeaponData, in Havana, Venice, Warsaw.</summary>
public interface IFlashlightWeaponData : IWeaponData
{
	float Angle { get; set; }
	float Range { get; set; }
	float UpdateFrequency { get; set; }
	/// <summary>In Havana.</summary>
	bool UseAutomaticSwitchbackOnly { get; set; }
}
