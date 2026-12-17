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

/// <summary>SoldierWeaponsComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierWeaponsComponentData : IComponentData
{
	LinearTransform AimDir { get; set; }
	/// <summary>In Havana.</summary>
	float AimSpeedMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	WeaponSlot AlternateMeleeWeaponSlot { get; set; }
	float AmmoClipIncreaseMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	int AmmoDeployIncrease { get; set; }
	IAnimated1pOnlyWeaponBinding Animated1pOnlyWeaponBinding { get; set; }
	IAnimated3pOnlyWeaponBinding Animated3pOnlyWeaponBinding { get; set; }
	IAnimatedWeaponBinding AnimatedWeaponBinding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISoldierAimingSimulationData> DefaultAimingController { get; set; }
	/// <summary>In Havana.</summary>
	bool DontLoadCustomization { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IPickupEntityAsset> DropWeaponPickup { get; set; }
	float ExplosiveIncreaseMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	bool FastReadyEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForceZoom { get; set; }
	int GrenadeIncrease { get; set; }
	/// <summary>In Havana.</summary>
	WeaponSlot InitialWeaponSlot { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsOwnedByAI { get; set; }
	/// <summary>In Venice.</summary>
	float LockTimeMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	int MedicalDeployIncrease { get; set; }
	/// <summary>In Havana.</summary>
	float MineIncreaseMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	int MissileIncrease { get; set; }
	int PrimaryWeaponId { get; set; }
	/// <summary>In Havana.</summary>
	int PrimaryWeaponMagIncrease { get; set; }
	/// <summary>In Havana.</summary>
	float ReloadSpeedMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float RepairToolMultiplier { get; set; }
	/// <summary>In Warsaw.</summary>
	int SecondaryWeaponId { get; set; }
	/// <summary>In Havana.</summary>
	float SwapSpeedMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float ThrowSpeedMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float TimeToLiveMultiplier { get; set; }
	int UnderslungGrenadeIncrease { get; set; }
	bool UnlimitedAmmo { get; set; }
	bool UnlimitedMags { get; set; }
	bool UseExternalAimDir { get; set; }
	CtrRef<ISkeletonAsset> WeaponSkeleton { get; set; }
}
