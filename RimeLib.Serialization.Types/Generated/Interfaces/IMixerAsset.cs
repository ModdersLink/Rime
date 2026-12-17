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

/// <summary>MixerAsset, in Havana, Venice, Warsaw.</summary>
public interface IMixerAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	bool Bypass { get; set; }
	CtrRef<IMixerPreset> DefaultPreset { get; set; }
	CtrRef<IMixerGraphData> Graph { get; set; }
	RefArray<IMixerPreset> Presets { get; set; }
}
