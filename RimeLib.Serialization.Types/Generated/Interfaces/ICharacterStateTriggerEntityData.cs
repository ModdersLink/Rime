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

/// <summary>CharacterStateTriggerEntityData, in Havana, Venice, Warsaw.</summary>
public interface ICharacterStateTriggerEntityData : ITriggerEntityData
{
	uint ActiveWeaponSlot { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowRemoteControlledVehicles { get; set; }
	uint AmmoToSet { get; set; }
	CharacterPoseAction CharacterPose { get; set; }
	bool CheckAllWeapons { get; set; }
	bool CheckHealthGreaterOrEqual { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CheckOnlyReadyWeapons { get; set; }
	bool ContinueToCheckIfHoldingWrongWeapon { get; set; }
	bool DisablePhysicsWhenLeavingVehicle { get; set; }
	bool ExcludeConnectedVehicles { get; set; }
	uint HealthToCheck { get; set; }
	uint HealthToSet { get; set; }
	/// <summary>In Warsaw.</summary>
	float ImmortalTime { get; set; }
	/// <summary>In Warsaw.</summary>
	bool InstantDeath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float JumpHeightMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LeaveRemoteVehicles { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LeaveVehicleOnMove { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LookSpeedMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MoveSpeedMultiplier { get; set; }
	float Pitch { get; set; }
	CharacterPoseAction PoseToCheck { get; set; }
	uint SeatIndex { get; set; }
	/// <summary>In Havana.</summary>
	VehicleEntryPose SeatPose { get; set; }
	/// <summary>In Havana.</summary>
	bool SetSeatPoseOnVehicleEntry { get; set; }
	bool ShouldCheckSeatIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISoldierWeaponUnlockAsset> SoldierWeapon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SprintSpeedMultiplier { get; set; }
	bool StayInVehicleOnMove { get; set; }
	bool UseExitPointWhenLeavingVehicle { get; set; }
	/// <summary>In Havana.</summary>
	bool UseFullTransform { get; set; }
	bool UsePitch { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoldierWeaponBlueprint> Weapon { get; set; }
}
