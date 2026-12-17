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

/// <summary>WeaponShotModifier, in Havana, Venice, Warsaw.</summary>
public interface IWeaponShotModifier : IWeaponModifierBase
{
	Vec3 InitialSpeed { get; set; }
	int NumberOfBulletsPerShell { get; set; }
}
