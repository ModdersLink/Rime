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

/// <summary>MultiCrossfaderGroup, in Havana, Venice, Warsaw.</summary>
public interface IMultiCrossfaderGroup : IAudioGraphNodePortGroup
{
	IAudioGraphNodePort Amplitude { get; set; }
	float FadeAmplitude { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort FadeAmplitudeIn { get; set; }
	float FadeBegin { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort FadeBeginIn { get; set; }
	float FadeEnd { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort FadeEndIn { get; set; }
	FaderType FadeType { get; set; }
	IAudioGraphNodePort Start { get; set; }
	IAudioGraphNodePort Stop { get; set; }
}
