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

/// <summary>SamplerNodeData, in Havana, Venice, Warsaw.</summary>
public interface ISamplerNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Amplitude { get; set; }
	/// <summary>In Venice.</summary>
	float BasePitch { get; set; }
	IAudioGraphNodePort Buffer { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort BufferTimedout { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort BufferTimeout { get; set; }
	IAudioGraphNodePort Buffered { get; set; }
	IAudioGraphNodePort Delay { get; set; }
	IAudioGraphNodePort EnableStep { get; set; }
	IAudioGraphNodePort ExternalWave { get; set; }
	IAudioGraphNodePort Finished { get; set; }
	LoopType Loop { get; set; }
	IAudioGraphNodePort Offset { get; set; }
	IAudioGraphNodePort Output { get; set; }
	IAudioGraphNodePort Pitch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IOutputNodeData> PitchSource { get; set; }
	List<ISamplerPlugins> Plugins { get; set; }
	IAudioGraphNodePort Position { get; set; }
	IAudioGraphNodePort Release { get; set; }
	IAudioGraphNodePort Step { get; set; }
	IAudioGraphNodePort Trigger { get; set; }
	IAudioGraphNodePort Variation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	SamplerNodeVersion Version { get; set; }
	CtrRef<ISoundWaveAsset> Wave { get; set; }
}
