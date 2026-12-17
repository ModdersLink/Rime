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

/// <summary>VehicleScrapeComponentData, in Havana.</summary>
public interface IVehicleScrapeComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	uint MaxEntitiesToCheck { get; set; }
	/// <summary>In Havana.</summary>
	float MaxRayCastLength { get; set; }
	/// <summary>In Havana.</summary>
	float MinSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float RayCastDuration { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SoundEffect { get; set; }
}
