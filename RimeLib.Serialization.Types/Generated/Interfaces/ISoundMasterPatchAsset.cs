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

/// <summary>SoundMasterPatchAsset, in Havana, Venice, Warsaw.</summary>
public interface ISoundMasterPatchAsset : IAsset
{
	RefArray<ISoundBusData> Busses { get; set; }
	CtrRef<ISoundGraphData> Graph { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IMixerAsset> Mixer { get; set; }
	CtrRef<ISoundBusData> RwMovieBus { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundScopeData> Scope { get; set; }
}
