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

/// <summary>MixerReceiveEntry, in Havana, Venice, Warsaw.</summary>
public interface IMixerReceiveEntry : IAudioGraphNodePortGroup
{
	CtrRef<IMixerAsset> Mixer { get; set; }
	IAudioGraphNodePort Out { get; set; }
	CtrRef<IAudioGraphParameter> Source { get; set; }
}
