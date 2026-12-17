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

/// <summary>SpawnRateData, in Havana, Venice, Warsaw.</summary>
public interface ISpawnRateData : IProcessorData
{
	bool DistributeOverDistance { get; set; }
	bool DistributeOverTime { get; set; }
	float SpawnRate { get; set; }
	/// <summary>In Venice.</summary>
	float TrailSegmentLength { get; set; }
}
