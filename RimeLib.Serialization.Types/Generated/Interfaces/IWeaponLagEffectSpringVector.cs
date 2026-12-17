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

/// <summary>WeaponLagEffectSpringVector, in Havana, Venice, Warsaw.</summary>
public interface IWeaponLagEffectSpringVector : IEbxSerializable
{
	IWeaponLagEffectSpringData SpringX { get; set; }
	IWeaponLagEffectSpringData SpringY { get; set; }
	IWeaponLagEffectSpringData SpringZ { get; set; }
}
