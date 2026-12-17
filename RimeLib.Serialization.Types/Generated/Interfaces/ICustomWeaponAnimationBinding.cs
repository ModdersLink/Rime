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

/// <summary>CustomWeaponAnimationBinding, in Havana.</summary>
public interface ICustomWeaponAnimationBinding : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IAntRef CustomWeaponAnimation1p { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef CustomWeaponAnimation3p { get; set; }
}
