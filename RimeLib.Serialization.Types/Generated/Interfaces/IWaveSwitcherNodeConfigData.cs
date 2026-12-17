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

/// <summary>WaveSwitcherNodeConfigData, in Havana, Warsaw.</summary>
public interface IWaveSwitcherNodeConfigData : IAudioGraphNodeConfigData
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<ISoundWaveAsset> Waves { get; set; }
}
