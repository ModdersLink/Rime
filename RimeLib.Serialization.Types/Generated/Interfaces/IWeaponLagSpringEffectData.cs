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

/// <summary>WeaponLagSpringEffectData, in Havana, Venice, Warsaw.</summary>
public interface IWeaponLagSpringEffectData : IDataContainer
{
	IWeaponLagEffectForceData JumpForces { get; set; }
	IWeaponLagEffectForceData LandForces { get; set; }
	IWeaponLagEffectSpringVector OffsetSprings { get; set; }
	IWeaponLagEffectForceData PoseDownForces { get; set; }
	IWeaponLagEffectForceData PoseUpForces { get; set; }
	IWeaponLagEffectSpringVector RotationSprings { get; set; }
	float ZoomForceModifier { get; set; }
}
