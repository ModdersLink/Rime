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

/// <summary>AimingConstraintEntityCommonData, in Havana, Venice, Warsaw.</summary>
public interface IAimingConstraintEntityCommonData : IAsset
{
	IAimingConstraintsData AimingConstraints { get; set; }
	IAimingConstraintEntityBinding AimingConstraintsBinding { get; set; }
	float ConstraintMoveSpeedMultiplier { get; set; }
	float DisableAimingConstraintsDelay { get; set; }
	float ShuffleAnimationDelay { get; set; }
	float ShuffleAnimationThreshold { get; set; }
}
