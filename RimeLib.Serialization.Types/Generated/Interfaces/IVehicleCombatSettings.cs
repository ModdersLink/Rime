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

/// <summary>VehicleCombatSettings, in Havana, Warsaw.</summary>
public interface IVehicleCombatSettings : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	IDistances Distances { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EvadeTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LoseInterestTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NeverLoseInterestDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SixthSenseRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseSimpleBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IVehicleVsSoldier VehicleVsSoldier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IVehicleVsVehicle VehicleVsVehicle { get; set; }
}
