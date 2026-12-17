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

/// <summary>Animated3pOnlyWeaponBinding, in Havana, Venice, Warsaw.</summary>
public interface IAnimated3pOnlyWeaponBinding : IEbxSerializable
{
	IAntRef Deploy3P { get; set; }
	IAntRef HideWeapon3p { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef WeaponAssembled3p { get; set; }
}
