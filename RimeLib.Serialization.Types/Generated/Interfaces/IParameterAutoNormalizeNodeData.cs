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

/// <summary>ParameterAutoNormalizeNodeData, in Havana.</summary>
public interface IParameterAutoNormalizeNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	float AdaptiveDeadzone { get; set; }
	/// <summary>In Havana.</summary>
	bool Bipolar { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort High { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Havana.</summary>
	float InitHigh { get; set; }
	/// <summary>In Havana.</summary>
	float InitLow { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Low { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Max { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Min { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Reset { get; set; }
	/// <summary>In Havana.</summary>
	float WeightMax { get; set; }
	/// <summary>In Havana.</summary>
	float WeightMin { get; set; }
}
