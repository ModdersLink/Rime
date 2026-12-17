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

/// <summary>AudioDistanceTuningAsset, in Havana.</summary>
public interface IAudioDistanceTuningAsset : IAsset
{
	/// <summary>In Havana.</summary>
	IMultiPointLine CinematicDistanceGainCurve { get; set; }
	/// <summary>In Havana.</summary>
	IMultiPointLine DistanceEffectCurve { get; set; }
	/// <summary>In Havana.</summary>
	IMultiPointLine DistanceGainCurve { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DistanceScaling { get; set; }
	/// <summary>In Havana.</summary>
	float GroundReflectionFrequencyScale { get; set; }
	/// <summary>In Havana.</summary>
	float GroundReflectionGainClose { get; set; }
	/// <summary>In Havana.</summary>
	float GroundReflectionGainFar { get; set; }
	/// <summary>In Havana.</summary>
	float GroundReflectionListenerY { get; set; }
	/// <summary>In Havana.</summary>
	float HighAllpassDelayJitterFrequency { get; set; }
	/// <summary>In Havana.</summary>
	float HighAllpassDelayJitterMax { get; set; }
	/// <summary>In Havana.</summary>
	float HighAllpassDelayJitterMin { get; set; }
	/// <summary>In Havana.</summary>
	float HighAllpassGainClose { get; set; }
	/// <summary>In Havana.</summary>
	float HighAllpassGainFarJitterFrequency { get; set; }
	/// <summary>In Havana.</summary>
	float HighAllpassGainFarJitterMax { get; set; }
	/// <summary>In Havana.</summary>
	float HighAllpassGainFarJitterMin { get; set; }
	/// <summary>In Havana.</summary>
	float HighAllpassGainFarThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float LowAllpassDelayCloseJitterFrequency { get; set; }
	/// <summary>In Havana.</summary>
	float LowAllpassDelayCloseJitterMax { get; set; }
	/// <summary>In Havana.</summary>
	float LowAllpassDelayCloseJitterMin { get; set; }
	/// <summary>In Havana.</summary>
	float LowAllpassDelayCloseThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float LowAllpassDelayFarJitterFrequency { get; set; }
	/// <summary>In Havana.</summary>
	float LowAllpassDelayFarJitterMax { get; set; }
	/// <summary>In Havana.</summary>
	float LowAllpassDelayFarJitterMin { get; set; }
	/// <summary>In Havana.</summary>
	float LowAllpassDelayFarThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float LowAllpassGainCloseJitterMax { get; set; }
	/// <summary>In Havana.</summary>
	float LowAllpassGainCloseThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float LowAllpassGainFarJitterMax { get; set; }
	/// <summary>In Havana.</summary>
	float LowAllpassGainFarThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float LowAllpassGainJitterFrequency { get; set; }
	/// <summary>In Havana.</summary>
	float LowAllpassGainJitterMin { get; set; }
	/// <summary>In Havana.</summary>
	float LowpassJitterCloseMax { get; set; }
	/// <summary>In Havana.</summary>
	float LowpassJitterCloseMin { get; set; }
	/// <summary>In Havana.</summary>
	float LowpassJitterFarMax { get; set; }
	/// <summary>In Havana.</summary>
	float LowpassJitterFarMin { get; set; }
	/// <summary>In Havana.</summary>
	float LowpassJitterFrequency { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> NonLocalDistanceScaling { get; set; }
	/// <summary>In Havana.</summary>
	IMultiPointLine NonLocalDistanceScalingMap { get; set; }
	/// <summary>In Havana.</summary>
	float PhaseGainClose { get; set; }
	/// <summary>In Havana.</summary>
	float PhaseGainCloseThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float PhaseGainFarJitterFrequency { get; set; }
	/// <summary>In Havana.</summary>
	float PhaseGainFarJitterMax { get; set; }
	/// <summary>In Havana.</summary>
	float PhaseGainFarJitterMin { get; set; }
	/// <summary>In Havana.</summary>
	float PhaseGainFarThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float ProximityHighpassClose { get; set; }
	/// <summary>In Havana.</summary>
	float ProximityHighpassFar { get; set; }
	/// <summary>In Havana.</summary>
	float SlapbackDelayClose { get; set; }
	/// <summary>In Havana.</summary>
	float SlapbackDelayFar { get; set; }
	/// <summary>In Havana.</summary>
	float SlapbackDelayFarThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float SlapbackDelayInterior { get; set; }
	/// <summary>In Havana.</summary>
	float SlapbackGainInterior { get; set; }
}
