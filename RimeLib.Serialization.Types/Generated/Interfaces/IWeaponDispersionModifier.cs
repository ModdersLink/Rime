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

/// <summary>WeaponDispersionModifier, in Havana, Warsaw.</summary>
public interface IWeaponDispersionModifier : IWeaponModifierBase
{
	/// <summary>In Havana, Warsaw.</summary>
	float HorizontalModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VerticalModifier { get; set; }
}
