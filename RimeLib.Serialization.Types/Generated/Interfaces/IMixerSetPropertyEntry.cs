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

/// <summary>MixerSetPropertyEntry, in Havana, Venice, Warsaw.</summary>
public interface IMixerSetPropertyEntry : IAudioGraphNodePortGroup
{
	float AttackTime { get; set; }
	CtrRef<IMixGroup> Group { get; set; }
	IAudioGraphNodePort In { get; set; }
	float ReleaseTime { get; set; }
	uint Target { get; set; }
}
