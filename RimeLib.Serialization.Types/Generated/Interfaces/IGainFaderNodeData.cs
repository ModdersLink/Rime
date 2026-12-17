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

/// <summary>GainFaderNodeData, in Havana, Venice, Warsaw.</summary>
public interface IGainFaderNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Amplitude { get; set; }
	IAudioGraphNodePort FadeTime { get; set; }
	GainFaderFadeType FadeType { get; set; }
	IAudioGraphNodePort In { get; set; }
	IAudioGraphNodePort Out { get; set; }
	ISoundGraphPluginRef Plugin { get; set; }
	IAudioGraphNodePort Start { get; set; }
	IAudioGraphNodePort StartTime { get; set; }
}
