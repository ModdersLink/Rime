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

/// <summary>SoundPatchAsset, in Havana, Venice, Warsaw.</summary>
public interface ISoundPatchAsset : ISoundGraphAsset
{
	float AILoudness { get; set; }
	/// <summary>In Havana.</summary>
	bool CheckUnderWater { get; set; }
	CtrRef<IAudioGraphEvent> DefaultEnterScopeEvent { get; set; }
	CtrRef<IAudioGraphEvent> DefaultForceInitEvent { get; set; }
	CtrRef<IAudioGraphEvent> DefaultStartEvent { get; set; }
	CtrRef<IAudioGraphEvent> DefaultStopEvent { get; set; }
	/// <summary>In Havana.</summary>
	bool DoNotExpel { get; set; }
	float DopplerFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IncludeMeasuredGain { get; set; }
	bool IsLooping { get; set; }
	bool IsPersistent { get; set; }
	float Loudness { get; set; }
	float MasterPitch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxAllowableDucking { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxObstructionValue { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinObstructionValue { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IMixGroup> MixGroup { get; set; }
	/// <summary>In Havana.</summary>
	bool OutputNodeObstruction { get; set; }
	RefArray<IAudioGraphNodeData> OutputNodes { get; set; }
	float Radius { get; set; }
	/// <summary>In Warsaw.</summary>
	float RadiusFalloffScalar { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UpdateHdr { get; set; }
}
