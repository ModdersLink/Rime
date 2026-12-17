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

/// <summary>InputRestrictionEntityData, in Havana, Venice, Warsaw.</summary>
public interface IInputRestrictionEntityData : IEntityData
{
	bool AltFire { get; set; }
	bool ApplyRestrictionsToSpecificPlayer { get; set; }
	bool Brake { get; set; }
	bool ChangeEntry { get; set; }
	bool ChangePose { get; set; }
	bool ChangeVehicle { get; set; }
	bool ChangeWeapon { get; set; }
	bool Clutch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CommoRose { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CycleFireMode { get; set; }
	bool CycleRadioChannel { get; set; }
	bool DynamicGadget1 { get; set; }
	bool DynamicGadget2 { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	bool Fire { get; set; }
	bool FireCountermeasure { get; set; }
	bool GearDown { get; set; }
	bool GearUp { get; set; }
	bool GiveOrder { get; set; }
	bool GrenadeLauncher { get; set; }
	bool HandBrake { get; set; }
	/// <summary>In Havana.</summary>
	bool Interact { get; set; }
	bool Jump { get; set; }
	bool MapZoom { get; set; }
	bool MeleeAttack { get; set; }
	bool OverridePreviousInputRestriction { get; set; }
	bool Pitch { get; set; }
	bool Prone { get; set; }
	bool Reload { get; set; }
	bool Roll { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	bool ScoreboardMenu { get; set; }
	bool SelectMeleeWeapon { get; set; }
	bool SelectWeapon1 { get; set; }
	bool SelectWeapon2 { get; set; }
	bool SelectWeapon3 { get; set; }
	bool SelectWeapon4 { get; set; }
	bool SelectWeapon5 { get; set; }
	bool SelectWeapon6 { get; set; }
	bool SelectWeapon7 { get; set; }
	bool SelectWeapon8 { get; set; }
	bool SelectWeapon9 { get; set; }
	bool Sprint { get; set; }
	bool StaticGadget { get; set; }
	bool Strafe { get; set; }
	bool SwitchPrimaryInventory { get; set; }
	bool SwitchPrimaryWeapon { get; set; }
	bool ThreeDimensionalMap { get; set; }
	bool Throttle { get; set; }
	/// <summary>In Havana.</summary>
	bool ThrowDistraction { get; set; }
	bool ThrowGrenade { get; set; }
	bool ToggleCamera { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ToggleLight { get; set; }
	bool ToggleParachute { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
	/// <summary>In Havana.</summary>
	bool VehiclePoseSwitch { get; set; }
	bool Yaw { get; set; }
	bool Zoom { get; set; }
}
