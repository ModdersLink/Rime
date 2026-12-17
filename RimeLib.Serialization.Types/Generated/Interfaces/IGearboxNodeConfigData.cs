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

/// <summary>GearboxNodeConfigData, in Havana.</summary>
public interface IGearboxNodeConfigData : IAudioGraphNodeConfigData
{
	/// <summary>In Havana.</summary>
	float DeadZone { get; set; }
	/// <summary>In Havana.</summary>
	List<float> GearRatios { get; set; }
	/// <summary>In Havana.</summary>
	GearboxOverloadMode OverloadMode { get; set; }
}
