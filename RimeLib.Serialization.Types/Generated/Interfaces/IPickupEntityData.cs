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

/// <summary>PickupEntityData, in Havana, Venice, Warsaw.</summary>
public interface IPickupEntityData : IGamePhysicsEntityData
{
	/// <summary>In Havana.</summary>
	bool AllowInteractionIfOccluded { get; set; }
	bool AllowPickup { get; set; }
	/// <summary>In Havana.</summary>
	float Alpha { get; set; }
	bool ContentIsStatic { get; set; }
	bool DisplayInMiniMap { get; set; }
	/// <summary>In Havana.</summary>
	bool DisplayInScanner { get; set; }
	/// <summary>In Havana.</summary>
	PickupScannerType DisplayTypeInScanner { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DisplayWithinRadius { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 DropSpawnOffset { get; set; }
	bool ForceWeaponSlotSelection { get; set; }
	bool HasAutomaticAmmoPickup { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string IconName { get; set; }
	bool IgnoreNullWeaponSlots { get; set; }
	float InteractionRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool KeepAmmoState { get; set; }
	int MaxRandomClipAmmoPercent { get; set; }
	int MaxRandomSpareAmmoPercent { get; set; }
	CtrRef<IMeshAsset> Mesh { get; set; }
	int MinRandomClipAmmoPercent { get; set; }
	int MinRandomSpareAmmoPercent { get; set; }
	CtrRef<IObjectBlueprint> PhysicsBlueprint { get; set; }
	bool PositionIsStatic { get; set; }
	uint PreferredWeaponSlot { get; set; }
	PickupPlayerEnum RandomizeAmmoOnDropForPlayer { get; set; }
	bool RemoveWeaponOnDrop { get; set; }
	bool ReplaceAllContent { get; set; }
	/// <summary>In Venice.</summary>
	bool SendPlayerInEventOnPickup { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowHintIfOccluded { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TacticalRadius { get; set; }
	float TimeToLive { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TimeToShowWeaponMesh { get; set; }
	bool UnspawnOnAmmoPickup { get; set; }
	bool UnspawnOnPickup { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseDisplayWithinRadius { get; set; }
	bool UseWeaponMesh { get; set; }
}
