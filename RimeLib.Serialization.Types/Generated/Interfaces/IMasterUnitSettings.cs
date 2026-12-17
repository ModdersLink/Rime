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

/// <summary>MasterUnitSettings, in Havana, Venice, Warsaw.</summary>
public interface IMasterUnitSettings : IDataContainer
{
	CtrRef<ICompressorSettings> Compressor { get; set; }
	float DistortionClipLevel { get; set; }
	CtrRef<IEqualizerSettings> Equalizer { get; set; }
	float FadeTime { get; set; }
	float MainMixVolume { get; set; }
	float MasterDialogGain { get; set; }
	float MasterLfeGain { get; set; }
	float MasterVolume { get; set; }
	string Name { get; set; }
	float ParallelDistortionGain { get; set; }
	float PostEffectsGain { get; set; }
	float ReverbVolume { get; set; }
}
