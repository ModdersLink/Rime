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

/// <summary>DivisibleLoopPlayerNodeData, in Havana, Venice, Warsaw.</summary>
public interface IDivisibleLoopPlayerNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Amplitude { get; set; }
	float CrossFadeLength { get; set; }
	IAudioGraphNodePort ExternalWave { get; set; }
	IAudioGraphNodePort FreezeSegment { get; set; }
	IAudioGraphNodePort Output { get; set; }
	List<IDivisibleLoopPlayerPlugins> Plugins { get; set; }
	IAudioGraphNodePort Start { get; set; }
	bool StartAtRandomPosition { get; set; }
	IAudioGraphNodePort Stop { get; set; }
	CtrRef<ISoundWaveAsset> Wave { get; set; }
}
