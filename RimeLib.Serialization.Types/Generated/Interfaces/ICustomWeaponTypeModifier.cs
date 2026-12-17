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

/// <summary>CustomWeaponTypeModifier, in Warsaw.</summary>
public interface ICustomWeaponTypeModifier : IWeaponModifierBase
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IWeaponData> CustomWeaponType { get; set; }
}
