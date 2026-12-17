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

/// <summary>WaveSwitcherNodeData, in Havana, Venice, Warsaw.</summary>
public interface IWaveSwitcherNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Advance { get; set; }
	float DefaultIndex { get; set; }
	IAudioGraphNodePort Index { get; set; }
	IAudioGraphNodePort IndexChanged { get; set; }
	bool IsRandom { get; set; }
	bool RandomStartIndex { get; set; }
	IAudioGraphNodePort Wave { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort WaveCount { get; set; }
	RefArray<ISoundWaveAsset> Waves { get; set; }
}
