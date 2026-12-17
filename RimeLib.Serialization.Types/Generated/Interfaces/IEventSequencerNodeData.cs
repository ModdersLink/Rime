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

/// <summary>EventSequencerNodeData, in Havana, Warsaw.</summary>
public interface IEventSequencerNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool IgnoreFirstInterval { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Interval { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort IntervalVariation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IEventSequencerOutEvent> OutEvents { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	EventSequencerPlayback Playback { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Repeat { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort RepeatVariation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Start { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Stop { get; set; }
}
