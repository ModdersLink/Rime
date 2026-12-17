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

/// <summary>MasterUnitNodeData, in Havana, Venice, Warsaw.</summary>
public interface IMasterUnitNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Amplitude { get; set; }
	IAudioGraphNodePort CompAttack { get; set; }
	IAudioGraphNodePort CompRatio { get; set; }
	IAudioGraphNodePort CompRelease { get; set; }
	IAudioGraphNodePort CompThreshold { get; set; }
	IAudioGraphNodePort DistClipLevel { get; set; }
	IAudioGraphNodePort FadeTime { get; set; }
	IAudioGraphNodePort HighPassFreq { get; set; }
	IAudioGraphNodePort HighShelfFreq { get; set; }
	IAudioGraphNodePort HighShelfGain { get; set; }
	IAudioGraphNodePort LowShelfFreq { get; set; }
	IAudioGraphNodePort LowShelfGain { get; set; }
	IAudioGraphNodePort MainMixGain { get; set; }
	IAudioGraphNodePort MasterDialogGain { get; set; }
	IAudioGraphNodePort MasterGain { get; set; }
	IAudioGraphNodePort MasterLfeGain { get; set; }
	IAudioGraphNodePort ParallelDistortionGain { get; set; }
	IAudioGraphNodePort PostEffectsGain { get; set; }
	IAudioGraphNodePort ReverbGain { get; set; }
	RefArray<IMasterUnitSettings> Settings { get; set; }
	IAudioGraphNodePort SettingsIndex { get; set; }
}
