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

/// <summary>JetEngineConfigData, in Havana, Venice, Warsaw.</summary>
public interface IJetEngineConfigData : IEngineConfigData
{
	float AngleInputPitchMultiplier { get; set; }
	float AngleInputYMultiplier { get; set; }
	uint DirectionVectorIndex { get; set; }
	float ForceMagnitudeMultiplier { get; set; }
	bool IsTurnable { get; set; }
	bool IsWaterJetEngine { get; set; }
	/// <summary>In Havana.</summary>
	float LandForceMagnitudeMultiplier { get; set; }
	float MaxVelocity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OutOfWaterContactRampDownTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OutOfWaterContactThresholdTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PitchForceModifier { get; set; }
	Vec2 PowerFadeOutRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<ISensitivityAtVelocity> SteeringSensitivity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseForcePositionWaterTest { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseHullInWaterTest { get; set; }
}
