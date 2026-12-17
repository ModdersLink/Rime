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

/// <summary>MixerGraphData, in Havana, Venice, Warsaw.</summary>
public interface IMixerGraphData : IAudioGraphData
{
	/// <summary>In Venice.</summary>
	IList<MixerValueAccumulateMode> AccumulateModes { get; set; }
	RefArray<IAudioGraphParameter> Inputs { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IMixerInputInfo> MixerInputInfos { get; set; }
	RefArray<IAudioGraphParameter> Outputs { get; set; }
}
