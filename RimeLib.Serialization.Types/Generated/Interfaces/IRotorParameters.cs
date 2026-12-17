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

/// <summary>RotorParameters, in Havana, Venice, Warsaw.</summary>
public interface IRotorParameters : IDataContainer
{
	float AdditionalGravityModifier { get; set; }
	List<Vec2> AngleOfAttack { get; set; }
	float CollectiveBrakeInputScale { get; set; }
	float CollectiveInputIdle { get; set; }
	float CollectiveThrottleInputScale { get; set; }
	float CyclicFadeOutOffset { get; set; }
	float CyclicInputScalePitch { get; set; }
	float CyclicInputScaleRoll { get; set; }
	bool EnableHorisontalMinEffect { get; set; }
	float HorisontalMinEffectMod { get; set; }
	float HorisontalMinEffectVelocity { get; set; }
	float HorizontalForceModifier { get; set; }
	bool ReverseThrottle { get; set; }
}
