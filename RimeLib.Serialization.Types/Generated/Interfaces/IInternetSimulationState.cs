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

/// <summary>InternetSimulationState, in Warsaw.</summary>
public interface IInternetSimulationState : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	float BandwidthDelayMax { get; set; }
	/// <summary>In Warsaw.</summary>
	float BandwidthMax { get; set; }
	/// <summary>In Warsaw.</summary>
	float CorruptRatio { get; set; }
	/// <summary>In Warsaw.</summary>
	float DropRatio { get; set; }
	/// <summary>In Warsaw.</summary>
	float DuplicateRatio { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Warsaw.</summary>
	float LatencyMax { get; set; }
	/// <summary>In Warsaw.</summary>
	float LatencyMin { get; set; }
	/// <summary>In Warsaw.</summary>
	float ReorderRatio { get; set; }
	/// <summary>In Warsaw.</summary>
	float SizeRatio { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpikeCooldownMax { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpikeCooldownMin { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpikeDurationMax { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpikeDurationMin { get; set; }
}
