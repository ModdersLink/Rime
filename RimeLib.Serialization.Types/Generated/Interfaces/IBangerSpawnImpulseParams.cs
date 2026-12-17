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

/// <summary>BangerSpawnImpulseParams, in Havana, Venice, Warsaw.</summary>
public interface IBangerSpawnImpulseParams : IDataContainer
{
	float AngularDamping { get; set; }
	float LinearDamping { get; set; }
	float MaxHorizontalAngle { get; set; }
	float MaxStrength { get; set; }
	float MaxVerticalAngle { get; set; }
	float MinHorizontalAngle { get; set; }
	float MinStrength { get; set; }
	float MinVerticalAngle { get; set; }
	float WaterStrengthModifier { get; set; }
}
