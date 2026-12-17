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

/// <summary>AmmoConfigData, in Havana, Venice, Warsaw.</summary>
public interface IAmmoConfigData : IEbxSerializable
{
	int AmmoBagPickupAmount { get; set; }
	float AmmoBagPickupDelayMultiplier { get; set; }
	uint AmmoPickupMaxAmount { get; set; }
	uint AmmoPickupMinAmount { get; set; }
	float AutoReplenishDelay { get; set; }
	bool AutoReplenishMagazine { get; set; }
	int MagazineCapacity { get; set; }
	int NumberOfMagazines { get; set; }
	/// <summary>In Warsaw.</summary>
	bool StartUnloaded { get; set; }
	uint TraceFrequency { get; set; }
}
