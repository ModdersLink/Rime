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

/// <summary>WeaponZeroingModifier, in Havana, Warsaw.</summary>
public interface IWeaponZeroingModifier : IWeaponModifierBase
{
	/// <summary>In Warsaw.</summary>
	float DefaultZeroingDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IWeaponZeroingEntry> Modes { get; set; }
}
