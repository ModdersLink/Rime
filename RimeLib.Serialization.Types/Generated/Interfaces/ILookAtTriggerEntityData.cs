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

/// <summary>LookAtTriggerEntityData, in Havana, Venice, Warsaw.</summary>
public interface ILookAtTriggerEntityData : ITriggerEventEntityData
{
	bool CheckOcclusion { get; set; }
	float FOV { get; set; }
	float MaxDistanceToObject { get; set; }
	float MinDistanceToObject { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISoldierWeaponUnlockAsset> SoldierWeapon { get; set; }
	bool StartTriggerLookingAt { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseEntityDirection { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoldierWeaponBlueprint> Weapon { get; set; }
	uint ZoomLevel { get; set; }
}
