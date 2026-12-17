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

/// <summary>MixerInputEntry, in Havana, Venice, Warsaw.</summary>
public interface IMixerInputEntry : IAudioGraphNodePortGroup
{
	MixerValueAccumulateMode AccumulateMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool KeepValue { get; set; }
	IAudioGraphNodePort Out { get; set; }
	CtrRef<IAudioGraphParameter> Source { get; set; }
}
