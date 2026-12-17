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

/// <summary>RetriggerNodeData, in Havana.</summary>
public interface IRetriggerNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	bool ImmediateStart { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Interval { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort IntervalVariation { get; set; }
	/// <summary>In Havana.</summary>
	RetriggerPlayback Playback { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Repeat { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort RepeatVariation { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> RetriggerGroups { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Stop { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort TriggerIn { get; set; }
}
