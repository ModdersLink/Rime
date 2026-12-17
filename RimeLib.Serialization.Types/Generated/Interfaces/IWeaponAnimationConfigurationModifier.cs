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

/// <summary>WeaponAnimationConfigurationModifier, in Venice, Warsaw.</summary>
public interface IWeaponAnimationConfigurationModifier : IWeaponModifierBase
{
	/// <summary>In Venice, Warsaw.</summary>
	AnimatedFireEnum AnimatedFireType { get; set; }
	/// <summary>In Venice.</summary>
	IAnimationConfigurationData AnimationConfiguration { get; set; }
	/// <summary>In Venice.</summary>
	List<float> ZoomInOutMeshTransitionFactors { get; set; }
}
