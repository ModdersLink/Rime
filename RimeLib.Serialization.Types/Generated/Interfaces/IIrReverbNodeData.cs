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

/// <summary>IrReverbNodeData, in Havana, Venice, Warsaw.</summary>
public interface IIrReverbNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Amplitude0 { get; set; }
	IAudioGraphNodePort Amplitude1 { get; set; }
	IAudioGraphNodePort In { get; set; }
	float MaxReverbLength { get; set; }
	IAudioGraphNodePort Out { get; set; }
	IAudioGraphNodePort Reverb0 { get; set; }
	IAudioGraphNodePort Reverb1 { get; set; }
	ISoundGraphPluginRef ReverbPlugin { get; set; }
}
