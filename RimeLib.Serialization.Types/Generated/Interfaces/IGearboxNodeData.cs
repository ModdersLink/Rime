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

/// <summary>GearboxNodeData, in Havana.</summary>
public interface IGearboxNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	float DeadZone { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Gear { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort GearProgress { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort GearRatio { get; set; }
	/// <summary>In Havana.</summary>
	GearboxGearRatioOutputMode GearRatioOutputMode { get; set; }
	/// <summary>In Havana.</summary>
	List<float> GearRatios { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort HoldMaxRpm { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort HoldMinRpm { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort HoldOnGear { get; set; }
	/// <summary>In Havana.</summary>
	int MaxAllowedGears { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort MaxGears { get; set; }
	/// <summary>In Havana.</summary>
	GearboxOverloadMode OverloadMode { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort ProgressIn { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort RpmRatio { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort ShiftPointDownIn { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort ShiftPointIn { get; set; }
}
