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

/// <summary>SpawnDirectionData, in Havana, Venice, Warsaw.</summary>
public interface ISpawnDirectionData : IProcessorData
{
	float DirectionFromEmitterOrigin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InheritSpeedAmount { get; set; }
	bool InheritSpeedAndDirectionFromEmitter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InheritSpeedRandomness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InheritSpeedSmoothingFactor { get; set; }
}
