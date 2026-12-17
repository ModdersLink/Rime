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

/// <summary>InternetSimulationSettings, in Havana, Warsaw.</summary>
public interface IInternetSimulationSettings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float BandwidthDelayMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BandwidthMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CorruptRatioMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CorruptRatioMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DropRatioMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DropRatioMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DuplicateRatioMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DuplicateRatioMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LatencyMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LatencyMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LatencyVariance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ReorderRatioMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ReorderRatioMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SizeRatioMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SizeRatioMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpikeCooldownMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpikeCooldownMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpikeCooldownVariance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpikeDurationMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpikeDurationMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpikeDurationVariance { get; set; }
}
