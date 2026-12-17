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

/// <summary>MixerEntry, in Venice, Warsaw.</summary>
public interface IMixerEntry : IAudioGraphNodePortGroup
{
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort Amplitude { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISoundGraphPluginRef Plugin { get; set; }
}
