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

/// <summary>MultiTapParamDelayNodeData, in Havana.</summary>
public interface IMultiTapParamDelayNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Average { get; set; }
	/// <summary>In Havana.</summary>
	float DefaultValue { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Max { get; set; }
	/// <summary>In Havana.</summary>
	int MaxDelayIndex { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Min { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Taps { get; set; }
}
