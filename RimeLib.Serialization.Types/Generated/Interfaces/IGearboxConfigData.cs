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

/// <summary>GearboxConfigData, in Havana, Venice, Warsaw.</summary>
public interface IGearboxConfigData : IDataContainer
{
	/// <summary>In Venice.</summary>
	float BackwardThrottleLimit { get; set; }
	float ClutchSpeedFactor { get; set; }
	List<float> ForwardGearRatios { get; set; }
	List<float> ForwardGearSpeeds { get; set; }
	float GearChangeTime { get; set; }
	float GearDownSpeedFactor { get; set; }
	int GearboxMode { get; set; }
	int GearboxType { get; set; }
	/// <summary>In Venice.</summary>
	bool LimitBackwardThrottle { get; set; }
	float OppositeDirGearChangeMaxSpeed { get; set; }
	float OppositeDirGearChangeTime { get; set; }
	List<float> ReverseGearRatios { get; set; }
	List<float> ReverseGearSpeeds { get; set; }
	float TransmissionEfficiency { get; set; }
	bool UseAutoClutch { get; set; }
	bool UseClassicGearBoxAutoClutch { get; set; }
	bool UseNeutralGear { get; set; }
}
