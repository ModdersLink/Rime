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

/// <summary>AnimatedWeaponBinding, in Havana, Venice, Warsaw.</summary>
public interface IAnimatedWeaponBinding : IEbxSerializable
{
	IAntRef AIAllowFire { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef AIAllowSecondaryDraw { get; set; }
	IAntRef AIAltFireFromAnt { get; set; }
	IAntRef ATType { get; set; }
	IAntRef AbortVehicleDeploy { get; set; }
	IAntRef AimBody { get; set; }
	IAntRef AimBodyWeight { get; set; }
	IAntRef AimTargetPosBody { get; set; }
	IAntRef AimingEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef AllowSwitchingToWeaponInWater { get; set; }
	IAntRef AltDeploy { get; set; }
	IAntRef AlwaysAimHead { get; set; }
	IAntRef AnimType { get; set; }
	IAntRef BagType { get; set; }
	IAntRef BoltAction { get; set; }
	IAntRef BreathControl { get; set; }
	IAntRef BulletsLeftInGun { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef CantedZoom { get; set; }
	/// <summary>In Venice.</summary>
	IAntRef CurrentProjectileIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef CustomizeWeapon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef CustomizeWeaponSwitch { get; set; }
	IAntRef Deploy { get; set; }
	IAntRef DeploySpeed { get; set; }
	IAntRef DisableZoomToggleWeight { get; set; }
	IAntRef Dispersion { get; set; }
	IAntRef Fire { get; set; }
	IAntRef FireHoldAndRelease { get; set; }
	IAntRef FireModeChanged { get; set; }
	IAntRef FireSimple { get; set; }
	IAntRef FireSingle { get; set; }
	IAntRef FirstShotSpawned { get; set; }
	IAntRef GunDown { get; set; }
	IAntRef HgrType { get; set; }
	IAntRef IsSprinting { get; set; }
	IAntRef JustStartedSprinting { get; set; }
	/// <summary>In Venice.</summary>
	IAntRef KickBackInIronSight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef KickbackMagnitudeFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef KickbackSpeedFactor { get; set; }
	IAntRef LMGType { get; set; }
	IAntRef LightEnabled { get; set; }
	IAntRef LowerGun { get; set; }
	/// <summary>In Warsaw.</summary>
	IAntRef MagnifierSightIsUp { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef MagnifierSightToggle { get; set; }
	IAntRef MeleeAttack { get; set; }
	IAntRef NumberOfBulletsLeftInGun { get; set; }
	IAntRef OffsetX { get; set; }
	IAntRef OffsetY { get; set; }
	IAntRef OffsetZ { get; set; }
	IAntRef OneHanded { get; set; }
	IAntRef OneHandedAiming { get; set; }
	/// <summary>In Warsaw.</summary>
	IAntRef PreFiring { get; set; }
	IAntRef PreparingToBash { get; set; }
	IAntRef PstlType { get; set; }
	IAntRef PumpAction { get; set; }
	IAntRef QuickSwitch { get; set; }
	IAntRef QuickThrow { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef QuickThrowFireHoldAndRelease { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef QuickThrowFireSingle { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef QuickThrowSpecificWeapon { get; set; }
	IAntRef QuickThrowType { get; set; }
	IAntRef Reload { get; set; }
	IAntRef ReloadShotgun { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef ReloadStage { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef ReputationDeploySpeed { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef ReputationFastReady { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef ReputationReloadSpeed { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef ReputationUndeploySpeed { get; set; }
	IAntRef RflType { get; set; }
	IAntRef ShgType { get; set; }
	IAntRef SnpType { get; set; }
	IAntRef TriggerZoomGunTwitch { get; set; }
	IAntRef UnDeploySpeed { get; set; }
	IAntRef Undeploy { get; set; }
	IAntRef WeaponActionESIG { get; set; }
	IAntRef WeaponChooserSignal { get; set; }
	IAntRef WeaponClassSignal { get; set; }
	IAntRef Zoom { get; set; }
	IAntRef ZoomInSpeed { get; set; }
	IAntRef ZoomOutSpeed { get; set; }
	IAntRef ZoomParameter { get; set; }
	IAntRef ZoomScaleFactor { get; set; }
	IAntRef ZoomingTime { get; set; }
}
