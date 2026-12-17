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

/// <summary>ShotConfigData, in Havana, Venice, Warsaw.</summary>
public interface IShotConfigData : IEbxSerializable
{
	bool ActiveForceSpawnToCamera { get; set; }
	/// <summary>In Venice.</summary>
	List<IUnlockableProjectile> AlternateProjectiles { get; set; }
	bool ForceSpawnToCamera { get; set; }
	float InheritWeaponSpeedAmount { get; set; }
	Vec3 InitialDirection { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IInitialDirectionScaleByPitchData> InitialDirectionScaleByPitch { get; set; }
	Vec3 InitialPosition { get; set; }
	Vec3 InitialSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IInitialSpeedScaleByPitchData> InitialSpeedScaleByPitch { get; set; }
	CtrRef<IExplosionEntityData> MuzzleExplosion { get; set; }
	uint NumberOfBulletsPerBurst { get; set; }
	uint NumberOfBulletsPerShell { get; set; }
	uint NumberOfBulletsPerShot { get; set; }
	CtrRef<IProjectileBlueprint> Projectile { get; set; }
	CtrRef<IProjectileEntityData> ProjectileData { get; set; }
	/// <summary>In Havana.</summary>
	float QuickSwitchFireDelay { get; set; }
	bool RelativeTargetAiming { get; set; }
	CtrRef<IProjectileBlueprint> SecondaryProjectile { get; set; }
	CtrRef<IProjectileEntityData> SecondaryProjectileData { get; set; }
	float SpawnDelay { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpawnDelayZoomed { get; set; }
	bool SpawnVisualAtWeaponBone { get; set; }
}
