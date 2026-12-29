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
	/// SoldierWeaponsPreviewComponentData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface ISoldierWeaponsPreviewComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// WeaponSkeleton: 'SkeletonAsset' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ISkeletonAsset? WeaponSkeleton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierWeaponUnlock: 'SoldierWeaponUnlockAsset' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ISoldierWeaponUnlockAsset? SoldierWeaponUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierCustomization: 'SoldierCustomizationAsset' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ISoldierCustomizationAsset? SoldierCustomization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatedWeaponBinding: 'AnimatedWeaponBinding' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { Deploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AltDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Undeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickSwitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Reload: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadStage: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadShotgun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Fire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSingle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireHoldAndRelease: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireSimple: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FirstShotSpawned: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BoltAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PumpAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrow: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, QuickThrowType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimBody: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LowerGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BreathControl: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Zoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CantedZoom: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MagnifierSightToggle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomParameter: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dispersion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomOutSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ZoomInSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireModeChanged: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GunDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowSwitchingToWeaponInWater: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NumberOfBulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BulletsLeftInGun: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AbortVehicleDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponActionESIG: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackMagnitudeFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KickbackSpeedFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetY: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OffsetZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus.<br/>
		/// </remarks>
		IAnimatedWeaponBinding AnimatedWeaponBinding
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
		/// Animated3pOnlyWeaponBinding: 'Animated3pOnlyWeaponBinding' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { Deploy3P: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideWeapon3p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponAssembled3p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus.<br/>
		/// </remarks>
		IAnimated3pOnlyWeaponBinding Animated3pOnlyWeaponBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visible: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
