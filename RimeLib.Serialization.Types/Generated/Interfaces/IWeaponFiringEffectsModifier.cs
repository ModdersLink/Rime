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

/// <summary>WeaponFiringEffectsModifier, in Havana, Venice, Warsaw.</summary>
public interface IWeaponFiringEffectsModifier : IWeaponModifierBase
{
	List<IFireEffectData> FireEffects1p { get; set; }
	List<IFireEffectData> FireEffects3p { get; set; }
}
