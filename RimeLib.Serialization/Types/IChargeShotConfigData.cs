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
	/// ChargeShotConfigData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, Blittable | ValueType in PVZGW2, Blittable | Homogeneous | ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IChargeShotConfigData
	{
		/// <remarks>
		/// Shot: 'ShotConfigData' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// Default: { InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, InitialDirection: { x: 0.0, y: 0.0, z: 1.0 }, InitialSpeed: { x: 0.0, y: 0.0, z: 350.0 }, InitialDirectionScaleByPitch: null, InitialSpeedScaleByPitch: null, RaycastDistance: 400.0, InheritWeaponSpeedAmount: 0.0, MuzzleExplosion: null, ProjectileData: null, SecondaryProjectileData: null, Projectile: null, SecondaryProjectile: null, SpawnDelay: 0.0, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, NumberOfBulletsPerBurst: 3, WeaponHitDistanceMinimum: 7.0, WeaponRaycastVerticalOffset: 0.0, WeaponWallTestDist: 0.0, ForceSpawnToCamera: false, SpawnVisualAtWeaponBone: false, ActiveForceSpawnToCamera: true } in PVZGW1.<br/>
		/// </remarks>
		IShotConfigData Shot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargeTime: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float ChargeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialSpeedAddition: 'Vec3' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IVec3 InitialSpeedAddition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileIndex: 'UInt32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		uint ProjectileIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageMultiplier: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float DamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnloadBulletsPerShot: 'UInt32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		uint UnloadBulletsPerShot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideProjectileFireCount: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: -1 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int OverrideProjectileFireCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideProjectileRateOfFire: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: -1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverrideProjectileRateOfFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargingRumble: 'RumbleLoopData' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { LowRumble: 0.0, HighRumble: 0.0, Duration: 0.0, TimeBetweenRumbles: 0.0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IRumbleLoopData ChargingRumble
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargedRumble: 'RumbleTriggerData' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { LowRumble: 0.0, HighRumble: 0.0, Duration: 0.0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IRumbleTriggerData ChargedRumble
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireRumble: 'RumbleTriggerData' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { LowRumble: 0.0, HighRumble: 0.0, Duration: 0.0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IRumbleTriggerData FireRumble
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideProjectileFireCountOverridesProjectilesLoaded: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool OverrideProjectileFireCountOverridesProjectilesLoaded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
