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

/// <summary>CongestionControlSettings, in Havana, Warsaw.</summary>
public interface ICongestionControlSettings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float AdaptionStepCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ConnectionGradeBad { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ConnectionGradeGood { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FreqDistScaleBaseMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FreqDistScaleHFMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LatencyIncrJitter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LatencyIncrPercMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LatencyIncrThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LatencyMsMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxBwUtilForIncrease { get; set; }
	/// <summary>In Havana.</summary>
	uint MoveFrequencyDividerBest { get; set; }
	/// <summary>In Havana.</summary>
	uint MoveFrequencyDividerWorst { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PacketLossMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PacketLossMin { get; set; }
}
