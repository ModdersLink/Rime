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

/// <summary>MusicPlayerNodeData, in Havana, Warsaw.</summary>
public interface IMusicPlayerNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Amplitude { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMusicBaseAsset> Asset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Buffer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint DefaultStartEventNameHash { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IMusicPlayerEntry> Entries { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort IsBuffered { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort IsFinished { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort OnBar { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort OnBeat { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort OnTransition { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Output { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Overlay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Pitch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IOutputNodeData> PitchSource { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IMusicPlayerPlugins> Plugins { get; set; }
	/// <summary>In Havana.</summary>
	List<IMusicPlayerRoutedVoice> RoutedVoices { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Start { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Stop { get; set; }
}
