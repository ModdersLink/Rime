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

/// <summary>DacNodeData, in Havana, Venice, Warsaw.</summary>
public interface IDacNodeData : IAudioGraphNodeData
{
	ISoundGraphPluginRef DacPlugin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISoundGraphPluginRef DelayPlugin { get; set; }
	ISoundGraphPluginRef GainPlugin { get; set; }
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Venice.</summary>
	IAudioGraphNodePort SampleRate { get; set; }
	IAudioGraphNodePort SpeakerCount { get; set; }
	ISoundGraphPluginRef VuPlugin { get; set; }
}
