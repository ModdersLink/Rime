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

/// <summary>Boost, in Havana, Venice, Warsaw.</summary>
public interface IBoost : IEbxSerializable
{
	float AccelerationScale { get; set; }
	float CrawlStrength { get; set; }
	float DissipationTime { get; set; }
	float ForwardStrength { get; set; }
	/// <summary>In Havana.</summary>
	float MaxSpeed { get; set; }
	float RecoveryTime { get; set; }
	float ReverseStrength { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ToggleIfOnPress { get; set; }
}
