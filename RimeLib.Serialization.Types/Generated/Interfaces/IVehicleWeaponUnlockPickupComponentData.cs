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

/// <summary>VehicleWeaponUnlockPickupComponentData, in Havana.</summary>
public interface IVehicleWeaponUnlockPickupComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	bool AllowPickup { get; set; }
	/// <summary>In Havana.</summary>
	bool DisplayInMiniMap { get; set; }
	/// <summary>In Havana.</summary>
	float DisplayWithinRadius { get; set; }
	/// <summary>In Havana.</summary>
	string IconName { get; set; }
	/// <summary>In Havana.</summary>
	float InteractionRadius { get; set; }
	/// <summary>In Havana.</summary>
	int MaxCount { get; set; }
	/// <summary>In Havana.</summary>
	float SpawnTime { get; set; }
	/// <summary>In Havana.</summary>
	float TacticalRadius { get; set; }
	/// <summary>In Havana.</summary>
	List<IWeaponUnlockPickupData> Weapons { get; set; }
}
