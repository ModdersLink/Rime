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

/// <summary>MixerEntryConfig, in Warsaw.</summary>
public interface IMixerEntryConfig : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IAudioGraphParameter> GraphParameter { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IMixerAsset> Mixer { get; set; }
}
