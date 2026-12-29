///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// PVZCharacterWeaponsComponentData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZCharacterWeaponsComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// AimDir: 'LinearTransform' in PVZGW2.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW2.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in PVZGW2.<br/>
		/// </remarks>
		ILinearTransform AimDir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryWeaponId: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int PrimaryWeaponId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltPrimaryWeaponId: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int AltPrimaryWeaponId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultAimingController: 'SoldierAimingSimulationData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ISoldierAimingSimulationData? DefaultAimingController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatedWeaponBinding: 'AnimatedWeaponBinding' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Deploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Undeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Reload: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadStage: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadShotgun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Overheated: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Fire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSingle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireHoldAndRelease: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSimple: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FirstShotSpawned: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BoltAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PumpAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrow: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrowType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBody: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlwaysAimHead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHanded: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHandedAiming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimingEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LowerGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RflType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PstlType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HgrType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ATType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ShgType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LMGType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BagType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SnpType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Zoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CantedZoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MagnifierSightToggle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBodyWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableZoomToggleWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomParameter: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomScaleFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dispersion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimTargetPosBody: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomOutSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomInSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, UnDeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireModeChanged: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GunDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowSwitchingToWeaponInWater: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NumberOfBulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PercentOfBulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AbortVehicleDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeapon: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeaponSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponActionESIG: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PreparingToBash: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, JustStartedSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackMagnitudeFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackSpeedFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomingTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TriggerZoomGunTwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponClassSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponCostumeChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetY: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAllowFire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAltFireFromAnt: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW2, { ReloadShotgun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadCancelled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Overheated: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Zoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponCostumeChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Reload: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ChargeProgress: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponClassSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HeatLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NumberOfBulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW3.<br/>
		/// </remarks>
		IAnimatedWeaponBinding AnimatedWeaponBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Animated1pOnlyWeaponBinding: 'Animated1pOnlyWeaponBinding' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// Default: { UndeployFinished: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CameraFreeWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Deploy1P: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideWeapon1p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW2.<br/>
		/// </remarks>
		IAnimated1pOnlyWeaponBinding Animated1pOnlyWeaponBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Animated3pOnlyWeaponBinding: 'Animated3pOnlyWeaponBinding' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// Default: { Deploy3P: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideWeapon3p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponAssembled3p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW2.<br/>
		/// </remarks>
		IAnimated3pOnlyWeaponBinding Animated3pOnlyWeaponBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSkeleton: 'SkeletonAsset' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ISkeletonAsset? WeaponSkeleton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SharedAmmoSlots: 'Int32[]' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IList<int> SharedAmmoSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoClipIncreaseMultiplier: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float AmmoClipIncreaseMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrenadeIncrease: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int GrenadeIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnderslungGrenadeIncrease: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int UnderslungGrenadeIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosiveIncreaseMultiplier: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float ExplosiveIncreaseMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverheatingValue: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.8 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverheatingValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PVZWeaponsAnimationBinding: 'PVZWeaponsBinding' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { WeaponPrimingStarted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponFireStarted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TimeSinceFireStarted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponIsFiring: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SpawnedProjectile: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadTimeMultiplier: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ShootSpaceIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW2, { WeaponFireStarted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TimeSinceFireStarted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ShootSpaceIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponPrimingStarted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponIsFiring: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SpawnedProjectile: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadTimeMultiplier: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ChargeShotLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RemainingVolleyIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW3.<br/>
		/// </remarks>
		IPVZWeaponsBinding PVZWeaponsAnimationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchToWeaponId: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int SwitchToWeaponId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseExternalAimDir: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool UseExternalAimDir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlimitedAmmo: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool UnlimitedAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlimitedMags: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool UnlimitedMags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomAllowedDuringReloadSlots: 'Int32[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<int> ZoomAllowedDuringReloadSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileInputRules: 'ProjectileInputRuleInfo[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IProjectileInputRuleInfo> ProjectileInputRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintInputRules: 'SprintInputRuleInfo[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<ISprintInputRuleInfo> SprintInputRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchToWeaponAddAmmoAndFireSlotInfos: 'SwitchToWeaponAddAmmoAndFireSlotInfo[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<ISwitchToWeaponAddAmmoAndFireSlotInfo> SwitchToWeaponAddAmmoAndFireSlotInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponBlockedBuff: 'BuffData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IBuffData? WeaponBlockedBuff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SharedHeatSlots: 'Int32[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<int> SharedHeatSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintStartedByInput: 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1072802250 in PVZGW3.<br/>
		/// </remarks>
		EntryInputAction SprintStartedByInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintOmniThresholdTime: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.3 in PVZGW3.<br/>
		/// </remarks>
		float SprintOmniThresholdTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintOmniThreshold: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float SprintOmniThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileExitInput: 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1018135856 in PVZGW3.<br/>
		/// </remarks>
		EntryInputAction ProjectileExitInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintStoppedByInput: 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1072802250 in PVZGW3.<br/>
		/// </remarks>
		EntryInputAction SprintStoppedByInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintStopInputDisableTime: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.666 in PVZGW3.<br/>
		/// </remarks>
		float SprintStopInputDisableTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponBlockedIdToIgnoreIfBuffActive: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		int WeaponBlockedIdToIgnoreIfBuffActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintForwardThreshold: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.8 in PVZGW3.<br/>
		/// </remarks>
		float SprintForwardThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltPrimaryInput: 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1018302687 in PVZGW3.<br/>
		/// </remarks>
		EntryInputAction AltPrimaryInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckThresholdsToStartSprintTimeLimit: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.5 in PVZGW3.<br/>
		/// </remarks>
		float CheckThresholdsToStartSprintTimeLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileSpeedToggleInput: 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -603049181 in PVZGW3.<br/>
		/// </remarks>
		EntryInputAction ProjectileSpeedToggleInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintForwardThresholdTime: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.3 in PVZGW3.<br/>
		/// </remarks>
		float SprintForwardThresholdTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentWeaponSetIndex: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		int CurrentWeaponSetIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManualReloadResetsSharedAmmo: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool ManualReloadResetsSharedAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool SprintEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableProjectileSpeedToggle: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool EnableProjectileSpeedToggle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePredictiveDisplay: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool EnablePredictiveDisplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableProjectileExit: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool EnableProjectileExit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileSpeedToggleOnHold: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool ProjectileSpeedToggleOnHold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
