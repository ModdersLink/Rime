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

/// <summary>SoundGraphAsset, in Havana, Venice, Warsaw.</summary>
public interface ISoundGraphAsset : ISoundAsset
{
	CtrRef<ISoundGraphData> Graph { get; set; }
	CtrRef<IMixerAsset> Mixer { get; set; }
}
