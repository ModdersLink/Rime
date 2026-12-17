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

/// <summary>MixerReceiveNodeConfigData, in Warsaw.</summary>
public interface IMixerReceiveNodeConfigData : IAudioGraphNodeConfigData
{
	/// <summary>In Warsaw.</summary>
	RefArray<IMixerEntryConfig> EntryConfigs { get; set; }
}
