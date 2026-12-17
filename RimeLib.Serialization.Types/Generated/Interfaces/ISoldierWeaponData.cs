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

/// <summary>SoldierWeaponData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierWeaponData : IWeaponEntityData
{
	CtrRef<ISoldierAimingSimulationData> AimingController { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowAiDropCurrent { get; set; }
	bool AllowSwitchingToWeaponInVehicles { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowSwitchingToWeaponInWater { get; set; }
	bool AllowSwitchingToWeaponOutOfAmmo { get; set; }
	bool AllowSwitchingToWeaponReloading { get; set; }
	WeaponAnimBaseSetEnum AnimBaseSet { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IAntPackageAsset> AnimationData { get; set; }
	bool CanBeInSupportedShooting { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoldierWeaponCustomizationAsset> Customization { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ICustomizationAccessoryPivots CustomizationAccessoryPivots { get; set; }
	string DamageGiverName { get; set; }
	bool EnableBreathControl { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FireAndSwitchBackToPrevSupported { get; set; }
	CtrRef<IFirstPersonCameraData> FirstPersonCamera { get; set; }
	bool HideWhenOutOfAmmo { get; set; }
	IHudData Hud { get; set; }
	Vec3 InteractionOffset { get; set; }
	bool IsSilenced { get; set; }
	bool LowerOnOwnTeam { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxRangeMeterDistance { get; set; }
	string PersistenceId { get; set; }
	IPickupSettingsData PickupSettings { get; set; }
	QuickThrowTypeEnum QuickThrowType { get; set; }
	bool RedeployWhenSwitchingWeaponStates { get; set; }
	/// <summary>In Venice.</summary>
	float RenderFov { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int SecondaryActionInputAction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SkipFirstZoomLevel { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<ISocketData> Sockets { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<ISocketData> SocketsInWeapon { get; set; }
	CtrRef<ISoldierWeaponBlueprint> SoldierWeaponBlueprint { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IStreamGroupData> StreamGroup1p { get; set; }
	bool SwitchToPrimaryWhenOutOfAmmo { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SwitchToSecondaryWhenPrimaryOutOfAmmo { get; set; }
	/// <summary>In Venice.</summary>
	EntryInputActionEnum SwitchWeaponStateInputAction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseDetailedRangeMeterQuery { get; set; }
	bool UseQuickThrowOnAutomaticSwitchback { get; set; }
	CtrRef<IEntityVoiceOverInfo> VoiceOverInfo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool WaitForFireBeforeSwitchToPrimaryWhenOutOfAmmo { get; set; }
	float WeaponFloatParam { get; set; }
	List<IWeaponModifierData> WeaponModifierData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IWeaponZoomLevelData> ZoomLevels { get; set; }
	/// <summary>In Venice.</summary>
	float ZoomRenderFov { get; set; }
}
