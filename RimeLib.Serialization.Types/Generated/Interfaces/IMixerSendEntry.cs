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

/// <summary>MixerSendEntry, in Havana, Venice, Warsaw.</summary>
public interface IMixerSendEntry : IAudioGraphNodePortGroup
{
	IAudioGraphNodePort In { get; set; }
	CtrRef<IMixerAsset> Mixer { get; set; }
	CtrRef<IAudioGraphParameter> Target { get; set; }
}
