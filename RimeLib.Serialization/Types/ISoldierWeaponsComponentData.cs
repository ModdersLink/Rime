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
	/// SoldierWeaponsComponentData, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoldierWeaponsComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <summary>
		/// The type of SoldierWeaponsComponentData.WeaponSkeleton, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISkeletonAsset?: 'SkeletonAsset' from Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union WeaponSkeletonUnion(ISkeletonAsset?, IDataContainer?);

		/// <remarks>
		/// AimDir: 'LinearTransform' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ILinearTransform AimDir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryWeaponId: 'Int32' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int PrimaryWeaponId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultAimingController: 'SoldierAimingSimulationData' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ISoldierAimingSimulationData? DefaultAimingController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSwitching: 'SoldierWeaponSwitchingData' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		ISoldierWeaponSwitchingData? WeaponSwitching
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatedWeaponBinding: 'AnimatedWeaponBinding' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Incom, Kingston, Walrus, none in Glacier, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { Deploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Undeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Reload: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltReload: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadStage: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadShotgun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadInfoType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadAnimType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Fire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSingle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireHoldAndRelease: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireHoldAndReleaseTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSimple: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireLogicType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FirstShotSpawned: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BoltAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltBoltAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PumpAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrow: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DelayedQuickThrow: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrowType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CancelHoldAndRelease: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RepairToolHitType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ConstructionAnimationType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DefaultConstructionAnimationType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeWeaponId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBody: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlwaysAimHead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHanded: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHandedAiming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimingEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LowerGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BreathControl: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RflType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PstlType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HgrType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ATType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ShgType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LMGType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BagType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SnpType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Zoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CantedZoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SupportedZoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MagnifierSightToggle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBodyWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableZoomToggleWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomParameter: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomScaleFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dispersion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomOutSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomInSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, UnDeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LightEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireModeChanged: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GripType_LH: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GripType_RH: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GunDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowSwitchingToWeaponInWater: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NumberOfBulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AbortVehicleDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeapon: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeaponSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ClipReload: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadOutro: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltMagazine: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SelfSupplyType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponActionESIG: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PreparingToBash: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, JustStartedSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackMagnitudeFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackSpeedFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PushbackFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SupportedHipPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SupportedZoomPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomingTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TriggerZoomGunTwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponClassSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetY: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetRotationX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, YawOffset: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PitchOffset: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponLagPivotOffset: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAllowFire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAllowWeaponSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAltFireFromAnt: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ThrowAtTargetRelativeYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ThrowAtTargetRelativePitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CycleZeroingMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NoAnimationForNextWeaponState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NextWeaponIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ShakeAmount: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CenterofShaking: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Heat: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Overheated: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomGunswayPositionX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomGunswayPositionY: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MagazineCapacity: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { Deploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Undeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Reload: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadStage: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadShotgun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Fire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSingle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireHoldAndRelease: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSimple: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FirstShotSpawned: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BoltAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PumpAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrow: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrowType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBody: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlwaysAimHead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHanded: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHandedAiming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimingEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LowerGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BreathControl: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RflType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PstlType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HgrType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ATType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ShgType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LMGType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BagType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SnpType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Zoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CantedZoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MagnifierSightToggle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBodyWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableZoomToggleWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomParameter: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomScaleFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dispersion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimTargetPosBody: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomOutSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomInSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, UnDeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LightEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireModeChanged: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GunDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowSwitchingToWeaponInWater: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NumberOfBulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AbortVehicleDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeapon: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeaponSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponActionESIG: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PreparingToBash: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, JustStartedSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackMagnitudeFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackSpeedFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomingTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TriggerZoomGunTwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponClassSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetY: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAllowFire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAltFireFromAnt: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact, Whiteshark, { Overheated: { AssetRef: null }, CantedZoom: { AssetRef: null }, BulletPhase: { AssetRef: null }, ZoomParameter: { AssetRef: null }, ReloadOutro: { AssetRef: null }, DeployTriggered: { AssetRef: null }, BoltActionShotsCount: { AssetRef: null }, ZoomMode: { AssetRef: null }, PumpAction: { AssetRef: null }, Reload: { AssetRef: null }, SightTypeEnum: { AssetRef: null }, BoltActionSpeed: { AssetRef: null }, FireHoldAndRelease: { AssetRef: null }, AltDeploy: { AssetRef: null }, FiredOnceThisFrame: { AssetRef: null }, MagCapacity: { AssetRef: null }, NumberOfBulletsLeftInMag: { AssetRef: null }, FireSingle: { AssetRef: null }, Heat: { AssetRef: null }, Deploy: { AssetRef: null }, MagazineCapacity: { AssetRef: null }, KickbackSpeedFactor: { AssetRef: null }, CancelHoldAndRelease: { AssetRef: null }, ReloadShotgun: { AssetRef: null }, Zoom: { AssetRef: null }, _field_0x75e1a199: { AssetRef: null }, ClipReload: { AssetRef: null }, Undeploy: { AssetRef: null }, Fire: { AssetRef: null }, FireModeChanged: { AssetRef: null }, MagnifierSightToggle: { AssetRef: null }, BoltAction: { AssetRef: null }, NumberOfBulletsLeftInGun: { AssetRef: null }, ReloadStage: { AssetRef: null }, BoltActionTime: { AssetRef: null } } in Glacier, { Deploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Undeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Reload: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadStage: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadShotgun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Fire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSingle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireHoldAndRelease: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSimple: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FirstShotSpawned: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BoltAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PumpAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrow: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrowType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrowFireHoldAndRelease: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrowFireSingle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrowSpecificWeapon: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBody: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlwaysAimHead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHanded: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHandedAiming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimingEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LowerGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BreathControl: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RflType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PstlType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HgrType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ATType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ShgType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LMGType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BagType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SnpType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Zoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CantedZoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MagnifierSightToggle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBodyWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableZoomToggleWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomParameter: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomScaleFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dispersion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimTargetPosBody: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomOutSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomInSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, UnDeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LightEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireModeChanged: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GunDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowSwitchingToWeaponInWater: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NumberOfBulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AbortVehicleDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeapon: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeaponSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReputationFastReady: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReputationDeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReputationUndeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReputationReloadSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponActionESIG: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PreparingToBash: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, JustStartedSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackMagnitudeFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackSpeedFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomingTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TriggerZoomGunTwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponClassSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetY: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAllowFire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAltFireFromAnt: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAllowSecondaryDraw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, { Deploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Undeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Reload: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadStage: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadShotgun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Fire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSingle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireHoldAndRelease: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSimple: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FirstShotSpawned: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BoltAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PumpAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrow: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrowType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBody: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LowerGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BreathControl: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Zoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CantedZoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MagnifierSightToggle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomParameter: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dispersion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomOutSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomInSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireModeChanged: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GunDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowSwitchingToWeaponInWater: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NumberOfBulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AbortVehicleDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponActionESIG: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackMagnitudeFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackSpeedFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetY: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus, { Zoom: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Fire: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AnimType: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, FireSingle: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, GripPoseEnable: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, FireSimple: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Deploy: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, FireLogicType: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ZoomMode: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ReloadSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, FireHoldAndRelease: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, FireModeChanged: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Heat: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Undeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, LowerGun: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, QuickThrow: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ClipReload: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, WeaponChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ReloadStage: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BoltActionTime: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BoltAction: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ReloadShotgun: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ZoomParameter: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BreathControl: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Reload: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, KickbackSpeedFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DelayedQuickThrow: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, UnDeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, NumberOfBulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AltDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AllowSwitchingToWeaponInWater: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, FiredOnceThisFrame: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CancelHoldAndRelease: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PumpAction: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CantedZoom: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Overheated: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, MagazineCapacity: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, WeaponType: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ReloadOutro: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, FireHoldAndReleaseTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BoltActionSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, MagnifierSightToggle: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston, { Deploy: { AssetId: -1 }, AltDeploy: { AssetId: -1 }, Undeploy: { AssetId: -1 }, Reload: { AssetId: -1 }, ReloadShotgun: { AssetId: -1 }, Fire: { AssetId: -1 }, FireSingle: { AssetId: -1 }, FireHoldAndRelease: { AssetId: -1 }, FireSimple: { AssetId: -1 }, FirstShotSpawned: { AssetId: -1 }, BoltAction: { AssetId: -1 }, PumpAction: { AssetId: -1 }, MeleeAttack: { AssetId: -1 }, AimBody: { AssetId: -1 }, AlwaysAimHead: { AssetId: -1 }, OneHanded: { AssetId: -1 }, OneHandedAiming: { AssetId: -1 }, AimingEnabled: { AssetId: -1 }, LowerGun: { AssetId: -1 }, BreathControl: { AssetId: -1 }, RflType: { AssetId: -1 }, PstlType: { AssetId: -1 }, HgrType: { AssetId: -1 }, ATType: { AssetId: -1 }, ShgType: { AssetId: -1 }, LMGType: { AssetId: -1 }, BagType: { AssetId: -1 }, SnpType: { AssetId: -1 }, Zoom: { AssetId: -1 }, AimBodyWeight: { AssetId: -1 }, DisableZoomToggleWeight: { AssetId: -1 }, ZoomParameter: { AssetId: -1 }, ZoomScaleFactor: { AssetId: -1 }, Dispersion: { AssetId: -1 }, AimTargetPosBody: { AssetId: -1 }, ZoomOutSpeed: { AssetId: -1 }, ZoomInSpeed: { AssetId: -1 }, UnDeploySpeed: { AssetId: -1 }, DeploySpeed: { AssetId: -1 }, LightEnabled: { AssetId: -1 }, FireModeChanged: { AssetId: -1 }, AnimType: { AssetId: -1 }, GunDown: { AssetId: -1 }, IsSprinting: { AssetId: -1 }, PreparingToBash: { AssetId: -1 }, JustStartedSprinting: { AssetId: -1 }, IsReloading: { AssetId: -1 }, IsReloadingShotgun: { AssetId: -1 }, IsReloadingPossibleShorterReload: { AssetId: -1 }, BulletsLeftInGun: { AssetId: -1 }, UseTwoAnimationReload: { AssetId: -1 }, NumberOfBulletsLeftInGun: { AssetId: -1 }, ShootingTime: { AssetId: -1 }, ShootingWeight: { AssetId: -1 }, IsShooting: { AssetId: -1 }, TriggerPostAutomaticDip: { AssetId: -1 }, ZoomingTime: { AssetId: -1 }, TriggerZoomGunTwitch: { AssetId: -1 }, WeaponChooserSignal: { AssetId: -1 }, WeaponClassSignal: { AssetId: -1 }, OffsetX: { AssetId: -1 }, OffsetY: { AssetId: -1 }, OffsetZ: { AssetId: -1 }, AIAllowFire: { AssetId: -1 }, AIAltFireFromAnt: { AssetId: -1 } } in NFS12, { Deploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Undeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Reload: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadStage: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadShotgun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Fire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSingle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireHoldAndRelease: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSimple: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FirstShotSpawned: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BoltAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PumpAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrow: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrowType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBody: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlwaysAimHead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHanded: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHandedAiming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimingEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LowerGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BreathControl: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RflType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PstlType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HgrType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ATType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ShgType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LMGType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BagType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SnpType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Zoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CantedZoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MagnifierSightToggle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBodyWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableZoomToggleWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomParameter: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomScaleFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dispersion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimTargetPosBody: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomOutSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomInSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, UnDeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LightEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireModeChanged: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GunDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowSwitchingToWeaponInWater: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NumberOfBulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AbortVehicleDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeapon: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeaponSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponActionESIG: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PreparingToBash: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, JustStartedSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackMagnitudeFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackSpeedFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomingTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TriggerZoomGunTwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponClassSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponCostumeChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetY: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAllowFire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAltFireFromAnt: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW1, { Deploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Undeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Reload: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltReload: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadStage: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadShotgun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadInfoType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Fire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSingle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireHoldAndRelease: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireHoldAndReleaseTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSimple: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireLogicType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FirstShotSpawned: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BoltAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltBoltAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PumpAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrow: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrowType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RepairToolHitType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeWeaponId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBody: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlwaysAimHead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHanded: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHandedAiming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimingEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LowerGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BreathControl: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RflType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PstlType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HgrType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ATType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ShgType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LMGType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BagType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SnpType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Zoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CantedZoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MagnifierSightToggle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBodyWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableZoomToggleWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomParameter: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomScaleFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dispersion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomOutSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomInSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, UnDeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LightEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireModeChanged: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GunDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowSwitchingToWeaponInWater: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NumberOfBulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AbortVehicleDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeapon: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeaponSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ClipReload: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadOutro: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltMagazine: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponActionESIG: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PreparingToBash: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, JustStartedSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackMagnitudeFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackSpeedFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomingTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TriggerZoomGunTwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponClassSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetY: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetRotationX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, YawOffset: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PitchOffset: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAllowFire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAltFireFromAnt: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ThrowAtTargetRelativeYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ThrowAtTargetRelativePitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CycleZeroingMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NoAnimationForNextWeaponState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NextWeaponIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ShakeAmount: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CenterofShaking: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Heat: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Overheated: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomGunswayPositionX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomGunswayPositionY: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska, { Deploy: { AssetId: -1 }, AltDeploy: { AssetId: -1 }, Undeploy: { AssetId: -1 }, QuickSwitch: { AssetId: -1 }, Reload: { AssetId: -1 }, ReloadShotgun: { AssetId: -1 }, Fire: { AssetId: -1 }, FireSingle: { AssetId: -1 }, FireHoldAndRelease: { AssetId: -1 }, FireSimple: { AssetId: -1 }, FirstShotSpawned: { AssetId: -1 }, BoltAction: { AssetId: -1 }, PumpAction: { AssetId: -1 }, MeleeAttack: { AssetId: -1 }, QuickThrow: { AssetId: -1 }, QuickThrowType: { AssetId: -1 }, AimBody: { AssetId: -1 }, AlwaysAimHead: { AssetId: -1 }, OneHanded: { AssetId: -1 }, OneHandedAiming: { AssetId: -1 }, AimingEnabled: { AssetId: -1 }, LowerGun: { AssetId: -1 }, BreathControl: { AssetId: -1 }, RflType: { AssetId: -1 }, PstlType: { AssetId: -1 }, HgrType: { AssetId: -1 }, ATType: { AssetId: -1 }, ShgType: { AssetId: -1 }, LMGType: { AssetId: -1 }, BagType: { AssetId: -1 }, SnpType: { AssetId: -1 }, Zoom: { AssetId: -1 }, AimBodyWeight: { AssetId: -1 }, DisableZoomToggleWeight: { AssetId: -1 }, ZoomParameter: { AssetId: -1 }, ZoomScaleFactor: { AssetId: -1 }, Dispersion: { AssetId: -1 }, AimTargetPosBody: { AssetId: -1 }, ZoomOutSpeed: { AssetId: -1 }, ZoomInSpeed: { AssetId: -1 }, UnDeploySpeed: { AssetId: -1 }, DeploySpeed: { AssetId: -1 }, LightEnabled: { AssetId: -1 }, FireModeChanged: { AssetId: -1 }, AnimType: { AssetId: -1 }, GunDown: { AssetId: -1 }, NumberOfBulletsLeftInGun: { AssetId: -1 }, BulletsLeftInGun: { AssetId: -1 }, AbortVehicleDeploy: { AssetId: -1 }, CurrentProjectileIndex: { AssetId: -1 }, WeaponActionESIG: { AssetId: -1 }, IsSprinting: { AssetId: -1 }, PreparingToBash: { AssetId: -1 }, JustStartedSprinting: { AssetId: -1 }, KickBackInIronSight: { AssetId: -1 }, ZoomingTime: { AssetId: -1 }, TriggerZoomGunTwitch: { AssetId: -1 }, WeaponChooserSignal: { AssetId: -1 }, WeaponClassSignal: { AssetId: -1 }, OffsetX: { AssetId: -1 }, OffsetY: { AssetId: -1 }, OffsetZ: { AssetId: -1 }, AIAllowFire: { AssetId: -1 }, AIAltFireFromAnt: { AssetId: -1 } } in Venice, { Deploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Undeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Reload: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadStage: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadShotgun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Fire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSingle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireHoldAndRelease: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSimple: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FirstShotSpawned: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PreFiring: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BoltAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PumpAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrow: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrowType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBody: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlwaysAimHead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHanded: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHandedAiming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimingEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LowerGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BreathControl: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RflType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PstlType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HgrType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ATType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ShgType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LMGType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BagType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SnpType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Zoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CantedZoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MagnifierSightToggle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MagnifierSightIsUp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBodyWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableZoomToggleWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomParameter: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomScaleFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dispersion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimTargetPosBody: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomOutSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomInSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, UnDeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LightEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireModeChanged: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GunDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowSwitchingToWeaponInWater: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NumberOfBulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AbortVehicleDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeapon: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizeWeaponSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponActionESIG: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PreparingToBash: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, JustStartedSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackMagnitudeFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackSpeedFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomingTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TriggerZoomGunTwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponClassSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetY: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAllowFire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAltFireFromAnt: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Warsaw.<br/>
		/// </remarks>
		IAnimatedWeaponBinding AnimatedWeaponBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Animated1pOnlyWeaponBinding: 'Animated1pOnlyWeaponBinding' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Incom, Kingston, Walrus, none in Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { UndeployFinished: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CameraFreeWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Deploy1P: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SkipDeploy1P: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NumberOfBulletsLeftInMag: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MagCapacity: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideWeapon1p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponCharmPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponCharmRelativeCollisionPlanePosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponCharmRotationOffset: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { UndeployFinished: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CameraFreeWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Deploy1P: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideWeapon1p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact, PVZGW1, Warsaw, Whiteshark, { UndeployFinished: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CameraFreeWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Deploy1P: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideWeapon1p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReputationZoomInSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, { UndeployFinished: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Deploy1P: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideWeapon1p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus, { WeaponCharmRotationOffset: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, WeaponCharmRelativeCollisionPlanePosition: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, NumberOfBulletsLeftInMag: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, MagCapacity: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, WeaponCharmPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston, { UndeployFinished: { AssetId: -1 }, CameraFreeWeight: { AssetId: -1 }, Deploy1P: { AssetId: -1 } } in NFS12, { UndeployFinished: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CameraFreeWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Deploy1P: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NumberOfBulletsLeftInMag: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MagCapacity: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideWeapon1p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska, { UndeployFinished: { AssetId: -1 }, CameraFreeWeight: { AssetId: -1 }, Deploy1P: { AssetId: -1 }, HideWeapon1p: { AssetId: -1 } } in Venice.<br/>
		/// </remarks>
		IAnimated1pOnlyWeaponBinding Animated1pOnlyWeaponBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Animated3pOnlyWeaponBinding: 'Animated3pOnlyWeaponBinding' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Incom, Kingston, Walrus, none in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { Deploy3P: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideWeapon3p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponAssembled3p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, { HideWeapon3p: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston, { Deploy3P: { AssetId: -1 }, HideWeapon3p: { AssetId: -1 } } in Venice.<br/>
		/// </remarks>
		IAnimated3pOnlyWeaponBinding Animated3pOnlyWeaponBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimBaseSetToAntWeaponTypeConversion: 'AnimBaseSetToAntWeaponType[]' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IAnimBaseSetToAntWeaponType> AnimBaseSetToAntWeaponTypeConversion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSkeleton: 'SkeletonAsset' in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		WeaponSkeletonUnion WeaponSkeleton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoClipIncreaseMultiplier: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AmmoClipIncreaseMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialAmmoMultiplier: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float InitialAmmoMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrenadeIncrease: 'Int32' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int GrenadeIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnderslungGrenadeIncrease: 'Int32' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int UnderslungGrenadeIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosiveIncreaseMultiplier: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ExplosiveIncreaseMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionValue: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float SuppressionValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeSinceSuppressionIncrease: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float TimeSinceSuppressionIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DropWeaponPickup: 'PickupEntityAsset' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IPickupEntityAsset? DropWeaponPickup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PowerMultiplier: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float PowerMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterStateWeaponControl: 'WeaponControlChannels' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { BlockingZoomChannels: null, BlockingFiringChannels: null, BlockingReloadChannels: null, StayInDeployChannels: null } in Casablanca, { BlockingZoomChannels: null, IsSprintingChannel: null, BlockingFiringCancelHoldAndReleaseChannels: null, BlockingReloadChannels: null, SprintRecoverTimeMultiplierChannel: null, StayInDeployChannels: null, SpecificWeaponChannel: null, IsFiringChannel: null, BlockingPrimaryFiringChannels: null, FireLogicTypeChannel: null, WeaponTypeChannel: null, BlockingFiringChannels: null, BlockingSecondaryFiringChannels: null, WeaponMoveSpeedChannel: null } in Kingston.<br/>
		/// </remarks>
		IWeaponControlChannels CharacterStateWeaponControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableSlot: 'Int32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: -1 in Casablanca, Kingston.<br/>
		/// </remarks>
		int DisableSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoIgnoredWeaponClasses: 'WeaponClassEnum[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<WeaponClassEnum> AmmoIgnoredWeaponClasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoExclusiveForWeaponClasses: 'WeaponClassEnum[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<WeaponClassEnum> AmmoExclusiveForWeaponClasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FiringConstraintsInfo: 'FiringConstraintsInfoData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IFiringConstraintsInfoData? FiringConstraintsInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedWeaponSlotsWhenRestricted: 'WeaponSlot[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<WeaponSlot> AllowedWeaponSlotsWhenRestricted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseExternalAimDir: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseExternalAimDir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlimitedAmmo: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UnlimitedAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlimitedMags: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UnlimitedMags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanPeekOver: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool CanPeekOver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOwnedByAI: 'Boolean' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool IsOwnedByAI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportsWeaponPredictionAndCorrection: 'Boolean' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool SupportsWeaponPredictionAndCorrection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbortReload: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool AbortReload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTargetEntityWhenFiring: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool UseTargetEntityWhenFiring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoModifierDynamicUpdatesEnabled: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool AmmoModifierDynamicUpdatesEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// dropAllWeaponsOnDeath: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool dropAllWeaponsOnDeath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// canDropCurrentWeapon: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool canDropCurrentWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableQuickThrow: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool DisableQuickThrow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyAllowCertainWeaponsWhenRestricted: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool OnlyAllowCertainWeaponsWhenRestricted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAllMeleeWeaponsInVehicles: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool AllowAllMeleeWeaponsInVehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultWeaponAnimation: 'AntRef' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable in Contact, Incom, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, Incom, Walrus.<br/>
		/// </remarks>
		IAntRef DefaultWeaponAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponAnimationSettingsBinding: 'WeaponAnimationSettingsBinding' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { _field_0x0f11e241: { AssetRef: null }, ProcFiringPushbackReturnDelay: { AssetRef: null }, ProcFiringPitchKickAmount: { AssetRef: null }, DynamicPivotRotationWeight: { AssetRef: null }, RecoilDirectionPitchSmoothingInfluence: { AssetRef: null }, DynamicPivotOffset: { AssetRef: null }, ZoomOutSpeed: { AssetRef: null }, ProcFiringPushbackReturnExponent: { AssetRef: null }, RecoilDirectionYawRollSmoothingInfluence: { AssetRef: null }, WeaponCharmRotationOffset: { AssetRef: null }, ProcFiringKickbackSettleCycles: { AssetRef: null }, GripPoseEnable: { AssetRef: null }, ProcRecoilSettleAmplitude: { AssetRef: null }, ProcFiringPushbackExponent: { AssetRef: null }, ProcAnglingSettleStiffness: { AssetRef: null }, ProcFiringPitchKickExponent: { AssetRef: null }, WeaponCharmPosition: { AssetRef: null }, ShakeAmount: { AssetRef: null }, RecoilDirectionInfluence: { AssetRef: null }, RecoilDirectionPitchSmoothing: { AssetRef: null }, ProcRecoilSettlePivotOffset: { AssetRef: null }, ProcFiringKickbackExponent: { AssetRef: null }, ProcFiringPushbackAmount: { AssetRef: null }, AltZoomInSpeed: { AssetRef: null }, ProcAnglingPitchAmount: { AssetRef: null }, ProcFiringYawAmplitude: { AssetRef: null }, KickbackInfluence: { AssetRef: null }, ProcZoomInSettleOffsetZ: { AssetRef: null }, AltZoomOutSpeed: { AssetRef: null }, _field_0xe785b372: { AssetRef: null }, ProcAnglingInitialImpulse: { AssetRef: null }, ProcFiringRollFrequency: { AssetRef: null }, _field_0xdc7538cf: { AssetRef: null }, UndeployTime: { AssetRef: null }, UnDeploySpeed: { AssetRef: null }, ProcWeaponLagAmount: { AssetRef: null }, ProcZoomInSettleDuration: { AssetRef: null }, YawRollPitchRotationInfluence: { AssetRef: null }, ProcFiringPitchKickTime: { AssetRef: null }, _field_0xf00a5d84: { AssetRef: null }, AnglingInfluence: { AssetRef: null }, WeaponCharmRelativeCollisionPlanePosition: { AssetRef: null }, ProcFiringKickbackTime: { AssetRef: null }, RecoilDirectionYawRollSmoothing: { AssetRef: null }, ReloadSpeed: { AssetRef: null }, ProcAnglingYawAmount: { AssetRef: null }, _field_0x98405f44: { AssetRef: null }, ProcAnglingRollAmount: { AssetRef: null }, RecoilDirectionAmount: { AssetRef: null }, DynamicPivotTranslationWeight: { AssetRef: null }, ProcFiringKickbackAmount: { AssetRef: null }, ProcFiringPushbackTime: { AssetRef: null }, PushbackInfluence: { AssetRef: null }, ProcFiringYawFrequency: { AssetRef: null }, ProcFiringRollAmplitude: { AssetRef: null }, ProcZoomInPresetIndex: { AssetRef: null }, ProcRecoilSettleDamping: { AssetRef: null }, ProcAnglingRandomizer: { AssetRef: null }, DeploySpeed: { AssetRef: null }, ProcRecoilSettleFrequency: { AssetRef: null }, AllowFiringWhileSprinting: { AssetRef: null }, ZoomInSpeed: { AssetRef: null }, _field_0xa7afee83: { AssetRef: null }, ProcAnglingSettleDampening: { AssetRef: null }, _field_0x436165e1: { AssetRef: null }, _field_0x1ffc99e6: { AssetRef: null }, DeployTime: { AssetRef: null }, ProcFiringPushbackReturnTime: { AssetRef: null } } in Glacier, { OffsetZ: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ShakeAmount: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, OffsetY: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, KickbackMagnitudeFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ZoomInSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ProcWeaponLagAmount: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, WepFireAnimatedCameraShakeAmount: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, WeaponAnglingRoll: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ProcRecoilSettleTime: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AltZoomOutSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, WeaponLagPivotOffset: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ZoomGunswayPositionY: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PitchOffset: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, OffsetX: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ProcRecoilPivotOffsetZ: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ProcRollRecoilKickSight: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PushbackSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, OffsetRotationX: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, _field_0xc04c2265: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ProcVerticalRecoilKick: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, _field_0x29ce1563: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PushbackFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ProcRecoilSettleAmount: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ZoomOutSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ZoomGunswayPositionX: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, _field_0xe732f89b: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ProcRollRecoilKick: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, WepFireAnimatedCameraShakeSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, _field_0x09fb6415: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, _field_0x4121af89: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, _field_0x29990d58: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, WeaponAnglingAmount: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, YawOffset: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AltZoomInSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ProcHorizontalRecoilKick: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston.<br/>
		/// </remarks>
		IWeaponAnimationSettingsBinding WeaponAnimationSettingsBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatedWeaponActivationBinding: 'AnimatedWeaponActivationBinding' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { BagType: { AssetRef: null }, RflType: { AssetRef: null }, _field_0x062303c1: { AssetRef: null }, FromUnderslung: { AssetRef: null }, PstlType: { AssetRef: null }, ShgType: { AssetRef: null }, WeaponChooserSignal: { AssetRef: null }, SnpType: { AssetRef: null }, ToUnderslung: { AssetRef: null }, AllowSwitchingToWeaponInWater: { AssetRef: null }, ZoomScaleFactor: { AssetRef: null }, HgrType: { AssetRef: null }, ATType: { AssetRef: null }, WeaponOffset: { AssetRef: null }, AnimType: { AssetRef: null }, RecoilDirectionAmount: { AssetRef: null }, WeaponTypeEnum: { AssetRef: null }, WeaponType: { AssetRef: null }, LMGType: { AssetRef: null }, AltDeploy: { AssetRef: null } } in Glacier, { RflType: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ShgType: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, WeaponTypeEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, SnpType: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HgrType: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ZoomScaleFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BagType: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PstlType: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ATType: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, LMGType: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston.<br/>
		/// </remarks>
		IAnimatedWeaponActivationBinding AnimatedWeaponActivationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatedBinding: 'SoldierWeaponsComponentBinding' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { BreathControl: { AssetRef: null }, IsDualWielding: { AssetRef: null }, SwayYaw: { AssetRef: null }, ReskinToWep2: { AssetRef: null }, RecoilCompensationDeltaYaw: { AssetRef: null }, _field_0xc0e13495: { AssetRef: null }, RecoilCompensationVelocity: { AssetRef: null }, _field_0xa8b357c0: { AssetRef: null }, UncompensatedRecoilVelocityYaw: { AssetRef: null }, FovScaleFactor: { AssetRef: null }, AimVelocityPitch: { AssetRef: null }, AimVelocityYaw: { AssetRef: null }, UncompensatedRecoilVelocityPitch: { AssetRef: null }, _field_0xbc8a27e4: { AssetRef: null }, RecoilCompensationDeltaPitch: { AssetRef: null }, SwayPitch: { AssetRef: null }, HideWeapon: { AssetRef: null } } in Glacier.<br/>
		/// </remarks>
		ISoldierWeaponsComponentBinding AnimatedBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionMachineBinding: 'SoldierWeaponMotionMachineBinding' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { IsFiringChannel: null, _field_0x0ad7ad0e: null, FireLogicTypeChannel: null, BlockingZoomChannels: null, BlockingFiringCancelHoldAndReleaseChannels: null, BlockingFiringChannels: null, SprintRecoverTimeMultiplierChannel: null, _field_0xc7b2dc19: null, BlockingSecondaryFiringChannels: null, WeaponMoveSpeedChannel: null, BlockingPrimaryFiringChannels: null, BlockingReloadChannels: null } in Glacier.<br/>
		/// </remarks>
		ISoldierWeaponMotionMachineBinding MotionMachineBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponLightAntiSpam: 'WeaponLightAntiSpamSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0xbf4ab5f8: 5, InitialCooldown: 0.15, _field_0xc5a541fb: 1.2, MaxCooldown: 0.3, ResetTime: 0.5, WeaponLightAntiSpamSettingsAggregateReference: { Item: null } } in Glacier.<br/>
		/// </remarks>
		IWeaponLightAntiSpamSettings WeaponLightAntiSpam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponLightInput: 'WeaponLightInput[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IWeaponLightInput> WeaponLightInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatedShootSpaceOffset: 'DiceBoneId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceBoneId? AnimatedShootSpaceOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MuzzleBone: 'DiceBoneId' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IDiceBoneId? MuzzleBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimBaseSetToAntWeaponTypeConversions: 'AnimBaseSetToAntWeaponTypeList' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IAnimBaseSetToAntWeaponTypeList? AnimBaseSetToAntWeaponTypeConversions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlidingAction: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1 in Glacier.<br/>
		/// </remarks>
		int SlidingAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1a7d0e2b: 'PublicBoolChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicBoolChannelRef _field_0x1a7d0e2b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x173dc613: 'PublicIntChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicIntChannelRef _field_0x173dc613
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3d1df7aa: 'PublicFloatChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicFloatChannelRef _field_0x3d1df7aa
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentSoldierWeaponIndexChannel: 'PublicIntChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicIntChannelRef CurrentSoldierWeaponIndexChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionValueChannel: 'PublicIntChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicIntChannelRef SuppressionValueChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x91b44070: 'PublicBoolChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicBoolChannelRef _field_0x91b44070
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb4776cd7: 'PublicBoolChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicBoolChannelRef _field_0xb4776cd7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1db24276: 'PublicBoolChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicBoolChannelRef _field_0x1db24276
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentSoldierWeaponTypeChannel: 'PublicIntChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicIntChannelRef CurrentSoldierWeaponTypeChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MineIncreaseMultiplier: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float MineIncreaseMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryWeaponMagIncrease: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		int PrimaryWeaponMagIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MedicalDeployIncrease: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		int MedicalDeployIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoDeployIncrease: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		int AmmoDeployIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MissileIncrease: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		int MissileIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepairToolMultiplier: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float RepairToolMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadSpeedMultiplier: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float ReloadSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimSpeedMultiplier: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float AimSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwapSpeedMultiplier: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float SwapSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToLiveMultiplier: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float TimeToLiveMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrowSpeedMultiplier: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float ThrowSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialWeaponSlot: 'WeaponSlot' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		WeaponSlot InitialWeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlternateMeleeWeaponSlot: 'WeaponSlot' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 11 in Havana.<br/>
		/// </remarks>
		WeaponSlot AlternateMeleeWeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FastReadyEnabled: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool FastReadyEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DontLoadCustomization: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool DontLoadCustomization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatedStaticWeaponBinding: 'AnimatedStaticWeaponBinding' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { WeaponChooserSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponClassSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlwaysAimHead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHanded: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OneHandedAiming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimingEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, UnDeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeploySpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomScaleFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RflType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PstlType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HgrType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ATType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ShgType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LMGType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BagType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SnpType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus.<br/>
		/// </remarks>
		IAnimatedStaticWeaponBinding AnimatedStaticWeaponBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponDeploySpeedOverride: 'Float32[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<float> WeaponDeploySpeedOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponDeployTimeOverride: 'Float32[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<float> WeaponDeployTimeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoSwitchWeaponIdWhenPrimaryWeaponOutofAmmo: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int AutoSwitchWeaponIdWhenPrimaryWeaponOutofAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoClipIncrease: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int AmmoClipIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CinematicFiring: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool CinematicFiring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosiveIncrease: 'Int32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		int ExplosiveIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockTimeMultiplier: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 1.0 in Venice.<br/>
		/// </remarks>
		float LockTimeMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryWeaponId: 'Int32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 1 in Warsaw.<br/>
		/// </remarks>
		int SecondaryWeaponId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceZoom: 'Boolean' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: false in Warsaw.<br/>
		/// </remarks>
		bool ForceZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
