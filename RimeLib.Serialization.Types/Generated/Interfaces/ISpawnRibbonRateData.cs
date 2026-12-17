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

/// <summary>SpawnRibbonRateData, in Havana, Warsaw.</summary>
public interface ISpawnRibbonRateData : IProcessorData
{
	/// <summary>In Havana, Warsaw.</summary>
	float AngleDeviation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DistributeOverDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpawnRate { get; set; }
}
