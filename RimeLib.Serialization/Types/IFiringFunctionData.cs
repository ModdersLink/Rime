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
	/// FiringFunctionData, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IFiringFunctionData :
		IGameDataContainer
	{
		/// <summary>
		/// The type of FiringFunctionData.WeaponDispersion, which differs between games.
		/// </summary>
		/// <remarks>
		/// IWeaponDispersion: 'WeaponDispersion' from Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// ISoldierWeaponDispersion: 'SoldierWeaponDispersion' from MOHW, NFS12, Venice.<br/>
		/// </remarks>
		public union WeaponDispersionUnion(IWeaponDispersion, ISoldierWeaponDispersion);

		/// <summary>
		/// The type of FiringFunctionData.Sound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Casablanca, Contact, DAI, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Glacier, Kingston, PVZGW3.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union SoundUnion(ISoundAsset?, ILegacyBaseSoundAsset?, IDataContainer?);

		/// <summary>
		/// The type of FiringFunctionData.SoundRemotePlayer, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Casablanca, Pamplona, Tunguska.<br/>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Glacier, Kingston.<br/>
		/// </remarks>
		public union SoundRemotePlayerUnion(ISoundAsset?, ILegacyBaseSoundAsset?);

		/// <summary>
		/// The type of FiringFunctionData.Sound1p, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from PVZGW1, PVZGW2.<br/>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from PVZGW3.<br/>
		/// </remarks>
		public union Sound1pUnion(ISoundAsset?, ILegacyBaseSoundAsset?);

		/// <remarks>
		/// WeaponDispersion: 'WeaponDispersion' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, 'SoldierWeaponDispersion' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Contact, DAI, Glacier, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, PVZGW3, Venice.<br/>
		/// Default: { StandDispersion: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, NumSubdividesForUniformDispersion: 4, NumInnerCirclesForUniformDispersion: 1, EnableUniformDispersion: false }, CrouchDispersion: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, NumSubdividesForUniformDispersion: 4, NumInnerCirclesForUniformDispersion: 1, EnableUniformDispersion: false }, ProneDispersion: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, NumSubdividesForUniformDispersion: 4, NumInnerCirclesForUniformDispersion: 1, EnableUniformDispersion: false }, JumpDispersionAngle: 0.0, ProneTransitionDispersionAngle: 0.0, MoveDispersionAngle: 0.0, MoveZoomedDispersionAngle: 0.0, DecreasePerSecond: 5.0 } in Casablanca, Tunguska, { StandDispersion: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0 }, CrouchDispersion: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0 }, ProneDispersion: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0 }, JumpDispersionAngle: 0.0, ProneTransitionDispersionAngle: 0.0, MoveDispersionAngle: 0.0, MoveZoomedDispersionAngle: 0.0, DecreasePerSecond: 5.0 } in Contact, DAI, Havana, Incom, Jupiter, NFS12, Pamplona, Venice, Walrus, Warsaw, Whiteshark, { StandDispersion: { MinAngle: 0.0, NumInnerCirclesForUniformDispersion: 1, IncreasePerShot: 0.0, NumSubdividesForUniformDispersion: 4, MaxAngle: 0.0, DecreasePerSecond: 5.0, EnableUniformDispersion: false }, ProneDispersion: { MinAngle: 0.0, NumInnerCirclesForUniformDispersion: 1, IncreasePerShot: 0.0, NumSubdividesForUniformDispersion: 4, MaxAngle: 0.0, DecreasePerSecond: 5.0, EnableUniformDispersion: false }, CrouchDispersion: { MinAngle: 0.0, NumInnerCirclesForUniformDispersion: 1, IncreasePerShot: 0.0, NumSubdividesForUniformDispersion: 4, MaxAngle: 0.0, DecreasePerSecond: 5.0, EnableUniformDispersion: false }, MoveZoomedDispersionAngle: 0.0, ProneTransitionDispersionAngle: 0.0, DecreasePerSecond: 5.0, MoveDispersionAngle: 0.0, JumpDispersionAngle: 0.0 } in Glacier, { StandDispersion: { NumInnerCirclesForUniformDispersion: 1, MinAngle: 0.0, NumSubdividesForUniformDispersion: 4, DecreasePerSecond: 5.0, MaxAngle: 0.0, IncreasePerShot: 0.0, EnableUniformDispersion: false }, CrouchDispersion: { NumInnerCirclesForUniformDispersion: 1, MinAngle: 0.0, NumSubdividesForUniformDispersion: 4, DecreasePerSecond: 5.0, MaxAngle: 0.0, IncreasePerShot: 0.0, EnableUniformDispersion: false }, ProneDispersion: { NumInnerCirclesForUniformDispersion: 1, MinAngle: 0.0, NumSubdividesForUniformDispersion: 4, DecreasePerSecond: 5.0, MaxAngle: 0.0, IncreasePerShot: 0.0, EnableUniformDispersion: false }, MoveZoomedDispersionAngle: 0.0, MoveDispersionAngle: 0.0, JumpDispersionAngle: 0.0, DecreasePerSecond: 5.0, ProneTransitionDispersionAngle: 0.0 } in Kingston, { StandDispersion: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, YawMultiplier: 1.0, PitchMultiplier: 1.0 }, CrouchDispersion: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, YawMultiplier: 1.0, PitchMultiplier: 1.0 }, ProneDispersion: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, YawMultiplier: 1.0, PitchMultiplier: 1.0 }, JumpDispersionAngle: 0.0, ProneTransitionDispersionAngle: 0.0, MoveDispersionAngle: 0.0, MoveZoomedDispersionAngle: 0.0, DecreasePerSecond: 5.0 } in PVZGW1, { StandDispersion: { DispersionMode: 0, MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, YawMultiplier: 1.0, PitchMultiplier: 1.0 }, CrouchDispersion: { DispersionMode: 0, MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, YawMultiplier: 1.0, PitchMultiplier: 1.0 }, ProneDispersion: { DispersionMode: 0, MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, YawMultiplier: 1.0, PitchMultiplier: 1.0 }, JumpDispersionAngle: 0.0, ProneTransitionDispersionAngle: 0.0, MoveDispersionAngle: 0.0, MoveZoomedDispersionAngle: 0.0, DecreasePerSecond: 5.0 } in PVZGW2, { StandDispersion: { AlternateShapeDisplacementPairs: null, ShapeDisplacementPairs: null, MinAngle: 0.0, ShapeDisplacementPitchMult: 1.0, PitchMultiplier: 1.0, ShapeDisplacementYawMult: 1.0, FocusTargetMultiplier: 1.0, ShapeDisplacementLoopStart: 0, ShapeDisplacementLoopEnd: -1, DispersionRotationPerShot: 0.0, IncreasePerShot: 0.0, YawMultiplier: 1.0, DispersionMode: 0, MaxAngle: 0.0, FocusIncreasePerSecond: 0.0, DecreasePerSecond: 5.0, FocusTargetExponent: 1, FocusDecreasePerSecond: 0.0, DispersionRequiresHomingTarget: false, RandomDispersionEnabledForAI: false, ShapeDisplacementIndexResetByFiringStarted: true }, JumpDispersionAngle: 0.0, MoveDispersionAngle: 0.0, MoveZoomedDispersionAngle: 0.0, DecreasePerSecond: 5.0 } in PVZGW3.<br/>
		/// </remarks>
		WeaponDispersionUnion WeaponDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shot: 'ShotConfigData' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, InitialDirection: { x: 0.0, y: 0.0, z: 1.0 }, InitialSpeed: { x: 0.0, y: 0.0, z: 350.0 }, CameraSpawnOffset: { x: 0.0, y: 0.0, z: 0.0 }, InitialPositionAdjustedByPitch: null, InitialDirectionScaleByPitch: null, InitialSpeedScaleByPitch: null, InheritedWeaponSpeedAmount: { Forward: 0.0, Left: 0.0, Up: 0.0 }, InheritedWeaponSpeedScalarThreshold: -1.0, InheritedWeaponSpeedScalar: 0.0, MuzzleExplosion: null, ProjectileData: null, SecondaryProjectileData: null, Projectile: null, SecondaryProjectile: null, SpawnDelay: 0.0, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, NumberOfBulletsPerBurst: 3, SpawnCollisionEffectsForBulletsPercentage: 1.0, UseSpawnDelayForQuickSwitch: false, RelativeTargetAiming: false, ForceSpawnToCamera: false, SpawnVisualAtWeaponBone: false, ActiveForceSpawnToCamera: true, EnableTargetAiming: false } in Casablanca, { InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, InitialDirection: { x: 0.0, y: 0.0, z: 1.0 }, InitialSpeed: { x: 0.0, y: 0.0, z: 350.0 }, InitialDirectionScaleByPitch: null, InitialSpeedScaleByPitch: null, InheritWeaponSpeedAmount: 0.0, MuzzleExplosion: null, ProjectileData: null, SecondaryProjectileData: null, Projectile: null, SecondaryProjectile: null, SpawnDelay: 0.0, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, NumberOfBulletsPerBurst: 3, RelativeTargetAiming: false, ForceSpawnToCamera: false, SpawnVisualAtWeaponBone: false, ActiveForceSpawnToCamera: true } in Contact, DAI, Pamplona, Whiteshark, { InitialPosition: { X: 0.0, Y: 0.0, Z: 0.0 }, InitialRotation: { X: 0.0, Y: 0.0, Z: 0.0 }, InitialPositionAdjustedByPitch: null, InitialDirection: { X: 0.0, Y: 0.0, Z: 1.0 }, InitialDirectionScaleByPitch: null, InitialSpeed: { X: 0.0, Y: 0.0, Z: 350.0, TweakableVec3AggregateReference: { Item: null } }, InitialSpeedVariation: 0.0, zeroing: { RangeFinder: false, RangeFindingInAdsOnly: false, CustomZeroing: false, MinimumCustomZeroingDistance: -1, MaximumCustomZeroingDistance: -1, ZeroingDistances: null, TriggerCustomWeaponZeroingInput: -1341426433, CycleWeaponZeroingRangeInput: -1341426433, CustomZeroingDelay: 0.01, ZeroingAggregateReference: { Item: null } }, InitialSpeedScaleByPitch: null, InheritedWeaponSpeedAmount: { UpSpeedCurve: null, LeftSpeedCurve: null, ForwardSpeedCurve: null, Forward: 0.0, Left: 0.0, Up: 0.0 }, MuzzleExplosion: null, ProjectileData: null, SecondaryProjectileData: null, Projectile: null, SecondaryProjectile: null, SpawnDelay: 0.0, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, NumberOfBulletsPerBurst: 3, SpawnCollisionEffectsForBulletsPercentage: 1.0, RelativeTargetAiming: false, _field_0x940b7d87: false, ForceSpawnToCamera: false, SpawnVisualAtWeaponBone: false, CameraSpawnOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, DisregardPitchForCameraSpawnOffset: false, EnableTargetAiming: false, ProjectileRayCastExclusionMask: 7, HealthGenerationDelayAddition: 0.0, HeadshotKillIsUnrevivable: false, DamagePenetrationMultiplierIndex: -1, DamageProtectionMultiplierIndex: -1, ShotConfigDataAggregateReference: { Item: null } } in Glacier, { InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, InitialDirection: { x: 0.0, y: 0.0, z: 1.0 }, InitialSpeed: { x: 0.0, y: 0.0, z: 350.0 }, InitialDirectionScaleByPitch: null, InitialSpeedScaleByPitch: null, InheritWeaponSpeedAmount: 0.0, MuzzleExplosion: null, ProjectileData: null, SecondaryProjectileData: null, Projectile: null, SecondaryProjectile: null, SpawnDelay: 0.0, QuickSwitchFireDelay: 0.15, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, NumberOfBulletsPerBurst: 3, RelativeTargetAiming: false, ForceSpawnToCamera: false, SpawnVisualAtWeaponBone: false, ActiveForceSpawnToCamera: true } in Havana, { InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, InitialDirection: { x: 0.0, y: 0.0, z: 1.0 }, InitialSpeed: { x: 0.0, y: 0.0, z: 350.0 }, InitialDirectionScaleByPitch: null, InitialSpeedScaleByPitch: null, MuzzleExplosion: null, ProjectileData: null, SecondaryProjectileData: null, Projectile: null, SecondaryProjectile: null, InheritWeaponSpeedAmount: 0.0, SpawnDelay: 0.0, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, NumberOfBulletsPerBurst: 3, RelativeTargetAiming: false, ForceSpawnToCamera: false, SpawnVisualAtWeaponBone: false, ActiveForceSpawnToCamera: true } in Incom, { InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, InitialDirection: { x: 0.0, y: 0.0, z: 1.0 }, InitialSpeed: { x: 0.0, y: 0.0, z: 350.0 }, InheritWeaponSpeedAmount: 0.0, MuzzleExplosion: null, ProjectileData: null, SecondaryProjectileData: null, Projectile: null, SecondaryProjectile: null, SpawnDelay: 0.0, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, NumberOfBulletsPerBurst: 3, RelativeTargetAiming: false, ForceSpawnToCamera: false, SpawnVisualAtWeaponBone: false, ActiveForceSpawnToCamera: true } in Jupiter, { InitialRotation: { X: 0.0, Y: 0.0, Z: 0.0 }, InitialDirection: { X: 0.0, Y: 0.0, Z: 1.0 }, InitialPosition: { X: 0.0, Y: 0.0, Z: 0.0 }, CameraSpawnOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, InheritedWeaponSpeedAmount: { UpSpeedCurve: null, LeftSpeedCurve: null, ForwardSpeedCurve: null, Up: 0.0, Forward: 0.0, Left: 0.0 }, InitialSpeed: { TweakableVec3AggregateReference: { Item: null }, X: 0.0, Y: 0.0, Z: 350.0 }, InitialPositionAdjustedByPitch: null, InitialDirectionScaleByPitch: null, ShotConfigDataAggregateReference: { Item: null }, Projectile: null, SecondaryProjectileData: null, InitialSpeedScaleByPitch: null, SecondaryProjectile: null, MuzzleExplosion: null, ProjectileData: null, SpawnCollisionEffectsForBulletsPercentage: 1.0, SpawnDelay: 0.0, NumberOfBulletsPerBurst: 3, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, RelativeTargetAiming: false, ForceSpawnToCamera: false, EnableTargetAiming: false, DisregardPitchForCameraSpawnOffset: false, ActiveForceSpawnToCamera: true, SpawnVisualAtWeaponBone: false } in Kingston, { InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, InitialDirection: { x: 0.0, y: 0.0, z: 1.0 }, InitialSpeed: { x: 0.0, y: 0.0, z: 350.0 }, InheritWeaponSpeedAmount: 0.0, MuzzleExplosion: null, ProjectileData: null, SecondaryProjectileData: null, Projectile: null, SecondaryProjectile: null, SpawnDelay: 0.0, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, NumberOfBulletsPerBurst: 3, RelativeTargetAiming: false, ForceSpawnToCamera: false, ActiveForceSpawnToCamera: true } in NFS12, { InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, InitialDirection: { x: 0.0, y: 0.0, z: 1.0 }, InitialSpeed: { x: 0.0, y: 0.0, z: 350.0 }, InitialDirectionScaleByPitch: null, InitialSpeedScaleByPitch: null, RaycastDistance: 400.0, InheritWeaponSpeedAmount: 0.0, MuzzleExplosion: null, ProjectileData: null, SecondaryProjectileData: null, Projectile: null, SecondaryProjectile: null, SpawnDelay: 0.0, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, NumberOfBulletsPerBurst: 3, WeaponHitDistanceMinimum: 7.0, WeaponRaycastVerticalOffset: 0.0, WeaponWallTestDist: 0.0, ForceSpawnToCamera: false, SpawnVisualAtWeaponBone: false, ActiveForceSpawnToCamera: true } in PVZGW1, { InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, InitialPositionNoBone: { x: 0.0, y: 0.0, z: 0.0 }, InitialPositionNoBone_Second: { x: 0.0, y: 0.0, z: 0.0 }, InitialPositionNoBone_Third: { x: 0.0, y: 0.0, z: 0.0 }, InitialSpeed: { x: 0.0, y: 0.0, z: 350.0 }, RaycastDistance: 400.0, InheritWeaponSpeedAmount: 0.0, MuzzleExplosion: null, SpawnDelay: 0.0, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, NumberOfBulletsPerBurst: 3, UnloadBulletsPerShot: 1, RemainingBulletModifiers: null, ForceSpawnToBoneAutoAimAngle: 0.0, ForceSpawnToBoneAutoAimDistance: 15.0, WeaponHitDistanceMinimum: 7.0, WeaponDotTestMax: 0.0, WeaponRaycastVerticalOffset: 0.0, WeaponWallTestDist: 0.0, CloseCharacterTestDist: 3.0, AllowAIClientShootBoneLookup: true, AllowAIServerShootBoneLookup: false, ForceSpawnToBone: false, ForceSpawnToCamera: false, DualShootspace: false, TripleShootspace: false } in PVZGW2, { WeaponRaycastLocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, ForceSpawnToBoneRotation: { x: 0.0, y: 0.0, z: 0.0 }, InitialSpeed: { x: 0.0, y: 0.0, z: 350.0 }, ProjectileSpawnProceduralOffsets: null, ProjectileSpawnBones: null, RemainingBulletModifiers: null, ProjectileSpawnBoneAlts: null, ProjectileShootSpaceTranslationOffsets: null, LaserVisuals: null, PredictiveDisplay: null, ProjectileSpawnBoneOffsets: null, OverrideFireEffectSpawnBones: null, ForceSpawnToBoneAutoAimDistance: 15.0, NumberOfBulletsPerShell: 1, SpawnDelay: 0.0, NumberOfBulletsPerBurst: 3, WeaponHitDistanceMinimum: 7.0, ShotGroupingType: 0, ForceSpawnToBoneCharacterRelativePitchAngle: 0.0, WeaponDotTestMax: 0.0, WeaponRaycastVerticalOffset: 0.0, RaycastDistance: 400.0, ShootspaceCount: 1, NumberOfBulletsPerShot: 1, UnloadBulletsPerShot: 1, ForceSpawnToBoneAutoAimAngle: 0.0, InheritWeaponSpeedAmount: 0.0, WeaponWallTestDist: 0.0, CloseCharacterTestDist: 3.0, SpawnedProjectilesExcludeAllTeams: false, AllowAIClientShootBoneLookup: true, ForceSpawnToBoneCharacterRelative: false, SpawnedProjectilesExcludeOwnerTeam: true, ForceSpawnToBone: false, IncrementProjectileIndexAfterEachShot: false, ResetProjectileIndexWhenIncrementShotExceedsCount: true, CloseCharacterUpperTestOnly: false, ForceSpawnToCamera: false, IncrementProjectileIndexAfterEachShell: false, AllowAIServerShootBoneLookup: false, ResetProjectileIndexByFiringStarted: false } in PVZGW3, { InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, InitialDirection: { x: 0.0, y: 0.0, z: 1.0 }, InitialSpeed: { x: 0.0, y: 0.0, z: 350.0 }, CameraSpawnOffset: { x: 0.0, y: 0.0, z: 0.0 }, InitialDirectionScaleByPitch: null, InitialSpeedScaleByPitch: null, InheritWeaponSpeedAmount: 0.0, MuzzleExplosion: null, ProjectileData: null, SecondaryProjectileData: null, Projectile: null, SecondaryProjectile: null, SpawnDelay: 0.0, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, NumberOfBulletsPerBurst: 3, UseSpawnDelayForQuickSwitch: false, RelativeTargetAiming: false, ForceSpawnToCamera: false, SpawnVisualAtWeaponBone: false, ActiveForceSpawnToCamera: true } in Tunguska, { InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, InitialDirection: { x: 0.0, y: 0.0, z: 1.0 }, InitialSpeed: { x: 0.0, y: 0.0, z: 350.0 }, InheritWeaponSpeedAmount: 0.0, MuzzleExplosion: null, ProjectileData: null, SecondaryProjectileData: null, Projectile: null, SecondaryProjectile: null, AlternateProjectiles: null, SpawnDelay: 0.0, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, NumberOfBulletsPerBurst: 3, RelativeTargetAiming: false, ForceSpawnToCamera: false, SpawnVisualAtWeaponBone: false, ActiveForceSpawnToCamera: true } in Venice, { InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, InitialDirection: { x: 0.0, y: 0.0, z: 1.0 }, InitialSpeed: { x: 0.0, y: 0.0, z: 350.0 }, InitialDirectionScaleByPitch: null, InitialSpeedScaleByPitch: null, MuzzleExplosion: null, ProjectileData: null, SecondaryProjectileData: null, Projectile: null, SecondaryProjectile: null, InheritWeaponSpeedAmount: 0.0, SpawnDelay: 0.0, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, NumberOfBulletsPerBurst: 3, WeaponBone: 12, RelativeTargetAiming: false, ForceSpawnToCamera: false, SpawnVisualAtWeaponBone: false, ActiveForceSpawnToCamera: true } in Walrus, { InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, InitialDirection: { x: 0.0, y: 0.0, z: 1.0 }, InitialSpeed: { x: 0.0, y: 0.0, z: 350.0 }, InitialDirectionScaleByPitch: null, InitialSpeedScaleByPitch: null, InheritWeaponSpeedAmount: 0.0, MuzzleExplosion: null, ProjectileData: null, SecondaryProjectileData: null, Projectile: null, SecondaryProjectile: null, SpawnDelay: 0.0, SpawnDelayZoomed: -1.0, NumberOfBulletsPerShell: 1, NumberOfBulletsPerShot: 1, NumberOfBulletsPerBurst: 3, RelativeTargetAiming: false, ForceSpawnToCamera: false, SpawnVisualAtWeaponBone: false, ActiveForceSpawnToCamera: true } in Warsaw.<br/>
		/// </remarks>
		IShotConfigData Shot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeat: 'OverHeatData' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { OverHeatEffect: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, EffectForFriendlies: null, UseZoomOffset: false, UseShootSpaceRotation: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false }, OverHeatEffect1p: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, EffectForFriendlies: null, UseZoomOffset: false, UseShootSpaceRotation: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false }, HeatPerBullet: 0.0, HeatDropPerSecond: 0.2, OverHeatDropDelay: 0.0, OverHeatPenaltyTime: 3.0, OverHeatThreshold: 0.8, RoFPenaltyMultiplierCurve: null, StopZoomWhenOverheated: false } in Casablanca, { OverHeatEffect: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, UseZoomOffset: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false }, HeatPerBullet: 0.0, HeatDropPerSecond: 0.2, OverHeatPenaltyTime: 3.0, OverHeatThreshold: 0.8 } in Contact, DAI, Jupiter, Warsaw, { HeatPerBullet: 0.0, HeatDropPerSecond: 0.2, OverHeatDropDelayMatchRateOfFire: false, OverHeatDropDelay: 0.0, OverHeatPenaltyTime: 3.0, OverHeatThreshold: 0.8, StopZoomWhenOverheated: false, OverHeatEffect: { ZoomOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, ZoomRotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Offset: { X: 0.0, Y: 0.0, Z: 0.0 }, AttachBone: { SkeletonID: null, Bone: null }, Effect: null, EffectForFriendlies: null, UpdateTransform: false, StopLoopingEffects: false, DisableDuringZoom: false, UseShootSpaceRotation: false, UseZoomRotation: false, UseZoomOffset: false }, OverHeatEffect1p: { ZoomOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, ZoomRotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Offset: { X: 0.0, Y: 0.0, Z: 0.0 }, AttachBone: { SkeletonID: null, Bone: null }, Effect: null, EffectForFriendlies: null, UpdateTransform: false, StopLoopingEffects: false, DisableDuringZoom: false, UseShootSpaceRotation: false, UseZoomRotation: false, UseZoomOffset: false }, RoFPenaltyMultiplierCurve: null, DamageMultiplierCurve: null, OverHeatDataAggregateReference: { Item: null } } in Glacier, { OverHeatEffect: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, UseZoomOffset: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false, UseAsMuzzleOffset: false }, HeatPerBullet: 0.0, HeatDropPerSecond: 0.2, OverHeatPenaltyTime: 3.0, OverHeatThreshold: 0.8, DropHeatWhileFiring: true } in Havana, { OverHeatEffect: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, UseZoomOffset: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false }, HeatPerBullet: 0.0, HeatDropPerSecond: 0.2, HeatIncreasePerSecond: 0.0, OverHeatDropDelay: 0.0, OverHeatPenaltyTime: 3.0, OverHeatThreshold: 0.8 } in Incom, Walrus, { OverHeatEffect1p: { ZoomRotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Offset: { X: 0.0, Y: 0.0, Z: 0.0 }, ZoomOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, Effect: null, EffectForFriendlies: null, UseZoomOffset: false, UpdateTransform: false, DisableDuringZoom: false, UseZoomRotation: false, StopLoopingEffects: false, UseShootSpaceRotation: false }, OverHeatEffect: { ZoomRotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Offset: { X: 0.0, Y: 0.0, Z: 0.0 }, ZoomOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, Effect: null, EffectForFriendlies: null, UseZoomOffset: false, UpdateTransform: false, DisableDuringZoom: false, UseZoomRotation: false, StopLoopingEffects: false, UseShootSpaceRotation: false }, DamageMultiplierCurve: null, RoFPenaltyMultiplierCurve: null, OverHeatDataAggregateReference: { Item: null }, HeatPerBullet: 0.0, OverHeatThreshold: 0.8, OverHeatDropDelay: 0.0, HeatDropPerSecond: 0.2, OverHeatPenaltyTime: 3.0, StopZoomWhenOverheated: false, OverHeatDropDelayMatchRateOfFire: false } in Kingston, { HeatPerBullet: 0.0, HeatDropPerSecond: 0.2, OverHeatPenaltyTime: 3.0, OverHeatThreshold: 0.8, OverHeatEffect: { Rotation: { x: 0.0, y: 0.0, z: 0.0 }, Offset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, UseZoomOffset: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false } } in NFS12, Venice, { OverHeatEffect: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, ChargingEffect: null, ChargeEffects: null, UseZoomOffset: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false }, HeatPerBullet: 0.0, HeatDropPerSecond: 0.2, OverHeatPenaltyTime: 3.0, OverHeatThreshold: 0.8 } in PVZGW1, { OverHeatEffect: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, ChargingEffect: null, ChargeEffects: null, UseZoomOffset: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false }, HeatPerBullet: 0.0, HeatIncPerSecond: 0.0, HeatDropPerSecond: 0.2, HeatRateOfFireIncreaseMultiplier: 0.0, OverHeatPenaltyTime: 3.0, OverHeatThreshold: 0.8, OverHeatEffectPersists: false } in PVZGW2, { OverHeatEffect: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, ChargeEffects: null, ChargingEffect: null, Effect: null, UseZoomRotation: false, UseZoomOffset: false, UpdateTransform: false, DisableDuringZoom: false, StopLoopingEffects: false }, HeatIncPerSecond: 0.0, HeatDropPerSecond: 0.2, OverHeatThreshold: 0.8, HeatPerBullet: 0.0, HeatDropDelay: 0.0, HeatRateOfFireIncreaseMultiplier: 0.0, OverHeatPenaltyTime: 3.0, OverHeatEffectPersists: false } in PVZGW3, { OverHeatEffect: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, UseZoomOffset: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false }, HeatPerBullet: 0.0, HeatDropPerSecond: 0.2, OverHeatDropDelay: 0.0, OverHeatPenaltyTime: 3.0, OverHeatThreshold: 0.8 } in Pamplona, Whiteshark, { OverHeatEffect: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, UseZoomOffset: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false }, HeatPerBullet: 0.0, HeatDropPerSecond: 0.2, OverHeatDropDelay: 0.0, OverHeatPenaltyTime: 3.0, OverHeatThreshold: 0.8, StopZoomWhenOverheated: false } in Tunguska.<br/>
		/// </remarks>
		IOverHeatData OverHeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreFireEffects1p: 'FireEffectData[]' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<IFireEffectData> PreFireEffects1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreFireEffects3p: 'FireEffectData[]' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<IFireEffectData> PreFireEffects3p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireEffects1p: 'FireEffectData[]' in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IFireEffectData> FireEffects1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireEffects3p: 'FireEffectData[]' in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IFireEffectData> FireEffects3p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sound: 'SoundAsset' in Casablanca, Contact, DAI, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'LegacyBaseSoundAsset' in Glacier, Kingston, PVZGW3, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		SoundUnion Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundRemotePlayer: 'SoundAsset' in Casablanca, Pamplona, Tunguska, 'LegacyBaseSoundAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// </remarks>
		SoundRemotePlayerUnion SoundRemotePlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireLogic: 'FireLogicData' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { HoldAndRelease: { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true, PreciseReplicatedPowerModifier: false, SecondaryActionCancelHoldAndRelease: false, OnlyTriggerPrimaryFireIfReleasedBeforeDelay: false, OnlyTriggerPrimaryFireIfHeldUntilEnd: false, TriggerSecondaryFireWhenMaxHoldTimePass: false }, BoltAction: { BoltActionDelay: 0.5, SuppressionBoltActionDelay: 0.0, BoltActionTime: 1.0, BoltActionTimeCompletedFraction: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true, TriggerBoltActionWhenOutOfAmmo: false }, Recoil: { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, MaxRecoilPositionOffsetX: 0.0, MinRecoilPositionOffsetX: 0.0, MaxRecoilPositionOffsetY: 0.0, MinRecoilPositionOffsetY: 0.0, MaxRecoilPositionOffsetZ: 0.0, MinRecoilPositionOffsetZ: 0.0, RecoilFollowsDispersion: true }, FireInputAction: 1018135856, ReloadInputAction: 1131457753, CycleFireModeInputAction: -1145593149, TriggerPullWeight: 0.1, RateOfFire: 550.0, RateOfFireForBurst: 550.0, RateOfFireForSingleFire: -1.0, BurstsPerMinute: 0.0, ClientFireRateMultiplier: 1.0, PreFireDelay: 0.0, PendingFireWindow: 0.0, AutomaticDelay: 0.0, FireLogicType: 2, FireLogicTypeArray: null, ReloadInfoArray: null, ReloadLogic: 0, FireLogicSwitchOnZoom: false, ReloadInfoIgnoreAmmoToFillMagCheck: false, OnlyReloadStripperClipSize: false, HoldOffReloadUntilFireRelease: false, HoldOffReloadUntilZoomRelease: false, ForceReloadActionOnFireTrigger: false, AlwaysAutoReload: true, AutoReloadIgnoreFireTriggerPressed: true, ClosedBolt: true } in Casablanca, { HoldAndRelease: { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true }, BoltAction: { BoltActionDelay: 0.5, BoltActionTime: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true }, Recoil: { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, RecoilFollowsDispersion: true }, FireInputAction: 1018135856, ReloadInputAction: 1131457753, CycleFireModeInputAction: -1145593149, TriggerPullWeight: 0.1, RateOfFire: 550.0, RateOfFireForBurst: 550.0, ClientFireRateMultiplier: 0.67, ReloadDelay: 0.0, ReloadTime: 3.6, ReloadTimerArray: null, ReloadTimeBulletsLeft: -1.0, ReloadThreshold: 0.75, PreFireDelay: 0.0, AutomaticDelay: 0.0, ReloadLogic: 0, ReloadType: 1, FireLogicType: 2, FireLogicTypeArray: null, HoldOffReloadUntilFireRelease: false, HoldOffReloadUntilZoomRelease: false, ForceReloadActionOnFireTrigger: false, AlwaysAutoReload: true } in Contact, DAI, Jupiter, { HoldAndRelease: { MaxHoldTime: 10.0, MaxPowerModifier: 2.0, _field_0x690c9dd7: -1.0, MinPowerModifier: 1.0, KilledHoldingPowerModifier: 0.0, BinaryPowerModifierThreshold: 0.1, PowerIncreasePerSecond: 0.1, Delay: 0.0, UseBinaryPowerModifier: false, OnlyTriggerPrimaryFireIfReleasedBeforeDelay: false, TriggerSecondaryFireWhenMaxHoldTimePass: false, OnlyTriggerPrimaryFireIfHeldUntilEnd: false, ForceFireWhenKilledHolding: true, SecondaryActionCancelHoldAndRelease: false }, BoltAction: { BoltActionDelay: 0.5, SuppressionBoltActionDelay: 0.0, BoltActionTime: 1.0, BoltActionTimeCompletedFraction: 1.0, BoltActionTimeCompletedFractionZoom: 1.0, BoltActionSpeed: 1.0, HoldBoltActionUntilFireRelease: true, _field_0xdbfa8aaf: false, _field_0x168e57d5: true, _field_0x65310f94: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, _field_0xa60870ff: true, _field_0x3ff462cc: true, TriggerBoltActionWhenOutOfAmmo: false, ChamberReloadExtractsUnspent: false, BoltActionDataAggregateReference: { Item: null } }, Recoil: { MaxRecoilAngleX: 0.0, MaxRecoilPositionOffsetX: 0.0, MaxRecoilAngleY: 0.0, MaxRecoilPositionOffsetZ: 0.0, MaxRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilAngleX: 0.0, MinRecoilPositionOffsetZ: 0.0, MaxRecoilPositionOffsetY: 0.0, MinRecoilPositionOffsetX: 0.0, MinRecoilAngleZ: 0.0, MinRecoilPositionOffsetY: 0.0, MinRecoilAngleY: 0.0, MinRecoilFov: 0.0, RecoilFollowsDispersion: true }, FireInputAction: 1018135856, ReloadInputAction: 1131457753, CycleFireModeInputAction: -1145593149, DualFiringInput: null, TriggerPullWeight: 0.1, ForgivingTriggerPullWeight: 0.95, RateOfFire: 550.0, RateOfFireForBurst: 550.0, RateOfFireForSingleFire: -1.0, BurstsPerMinute: 0.0, ClientFireRateMultiplier: 1.0, PreFireDelay: 0.0, ResetPreFireWaitOnRelease: false, UseChargeUpLogic: false, ChargeUpIncrease: 1.0, ChargeUpDecrease: 1.0, ResetChargeUpOnFireEnd: false, _field_0x6fc68886: false, PendingFireWindow: 0.0, _field_0x802ac8be: false, AutomaticDelay: 0.0, FireLogicSwitchOnZoom: false, FireLogicType: 2, FireLogicTypeArray: null, RepeatSingleFireOnTriggerHold: false, BinaryTrigger: false, PendingReloadWindow: 0.0, ReloadInfoArray: null, ReloadLogic: 0, ReloadInfoIgnoreAmmoToFillMagCheck: false, OnlyReloadStripperClipSize: false, QuickStripperClipReloadAbort: false, HoldOffReloadUntilFireRelease: false, HoldOffReloadUntilZoomRelease: false, CanReloadWhileZooming: false, ForceReloadActionOnFireTrigger: false, AlwaysAutoReload: true, AutoReloadIgnoreFireTriggerPressed: true, ClosedBolt: true, ChamberCapacity: 1, HyperburstEnabled: false, HyperburstRateOfFire: 1200.0, FireLogicDataAggregateReference: { Item: null } } in Glacier, { HoldAndRelease: { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true }, BoltAction: { BoltActionDelay: 0.5, BoltActionTime: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true }, Recoil: { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, RecoilFollowsDispersion: true }, FireInputAction: 1018135856, ReloadInputAction: 1131457753, CycleFireModeInputAction: -1145593149, TriggerPullWeight: 0.1, RateOfFire: 550.0, RateOfFireForBurst: 550.0, QuickSwitchBackDelay: 0.25, ClientFireRateMultiplier: 0.67, ReloadDelay: 0.0, ReloadTime: 3.6, ReloadTimerArray: null, ReloadTimeBulletsLeft: -1.0, ReloadThreshold: 0.75, PreFireDelay: 0.0, AutomaticDelay: 0.0, ReloadLogic: 0, ReloadType: 1, FireLogicType: 2, FireLogicTypeArray: null, HoldOffReloadUntilFireRelease: false, HoldOffReloadUntilZoomRelease: false, ForceReloadActionOnFireTrigger: false, AlwaysAutoReload: true } in Havana, { ReloadTimerArray: null, FireLogicTypeArray: null, Recoil: { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, RecoilFollowsDispersion: true }, HoldAndRelease: { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true, PreciseReplicatedPowerModifier: false, SecondaryActionCancelHoldAndRelease: false, HoldAndReleaseWhenZooming: false, HoldUntilFireRelease: true }, BoltAction: { BoltActionDelay: 0.5, BoltActionTime: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true }, FireInputAction: 1018135856, ReloadInputAction: 1131457753, CycleFireModeInputAction: -1145593149, TriggerPullWeight: 0.1, RateOfFire: 550.0, RateOfFireForBurst: 550.0, BurstsPerMinute: 0.0, ClientFireRateMultiplier: 0.67, ReloadDelay: 0.0, ReloadTime: 3.6, ReloadTimeBulletsLeft: -1.0, ReloadThreshold: 0.75, PreFireDelay: 0.0, PendingFireWindow: 0.0, PendingFireIgnoreFireRateWindow: 0.0, ChargeUpIncrease: 1.0, ChargeUpDecrease: 1.0, AutomaticDelay: 0.0, ReloadLogic: 0, ReloadType: 1, FireLogicType: 2, CorrectedAutomaticFireReplication: false, HoldOffReloadUntilFireRelease: false, HoldOffReloadUntilZoomRelease: false, ForceReloadActionOnFireTrigger: false, ResetPreFireWaitOnRelease: false, UseChargeUpLogic: false, AlwaysAutoReload: true, AutoReloadIgnoreFireTriggerPressed: true } in Incom, { FireLogicTypeArray: null, FireLogicDataAggregateReference: { Item: null }, ReloadInfoArray: null, Recoil: { MinRecoilPositionOffsetX: 0.0, MaxRecoilAngleX: 0.0, MaxRecoilPositionOffsetZ: 0.0, MinRecoilAngleX: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, MinRecoilPositionOffsetZ: 0.0, MaxRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilPositionOffsetY: 0.0, MaxRecoilPositionOffsetY: 0.0, MinRecoilAngleY: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilPositionOffsetX: 0.0, RecoilFollowsDispersion: true }, HoldAndRelease: { MaxHoldTime: 10.0, KilledHoldingPowerModifier: 0.0, PowerIncreasePerSecond: 0.1, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, Delay: 0.0, ForceFireWhenKilledHolding: true, OnlyTriggerPrimaryFireIfHeldUntilEnd: false, OnlyTriggerPrimaryFireIfReleasedBeforeDelay: false, SecondaryActionCancelHoldAndRelease: false, TriggerSecondaryFireWhenMaxHoldTimePass: false, PreciseReplicatedPowerModifier: false }, BoltAction: { BoltActionSpeed: 1.0, BoltActionDelay: 0.5, SuppressionBoltActionDelay: 0.0, BoltActionTime: 1.0, BoltActionTimeCompletedFraction: 1.0, ReturnToZoomAfterBoltAction: true, HoldBoltActionUntilFireRelease: true, UnZoomOnBoltAction: true, TriggerBoltActionWhenOutOfAmmo: false, ForceBoltActionOnFireTrigger: false, HoldBoltActionUntilZoomRelease: true }, RateOfFireForSingleFire: -1.0, ForgivingTriggerPullWeight: 0.95, ClientFireRateMultiplier: 1.0, TriggerPullWeight: 0.1, ReloadLogic: 0, HyperburstRateOfFire: 1200.0, AutomaticDelay: 0.0, ReloadInputAction: 1131457753, PreFireDelay: 0.0, CycleFireModeInputAction: -1145593149, ChargeUpDecrease: 1.0, PendingFireWindow: 0.0, FireInputAction: 1018135856, RateOfFire: 550.0, ChargeUpIncrease: 1.0, PendingReloadWindow: 0.0, BurstsPerMinute: 0.0, FireLogicType: 2, RateOfFireForBurst: 550.0, ClosedBolt: true, FireLogicSwitchOnZoom: false, ForceReloadActionOnFireTrigger: false, ReloadInfoIgnoreAmmoToFillMagCheck: false, HoldOffReloadUntilZoomRelease: false, OnlyReloadStripperClipSize: false, HoldOffReloadUntilFireRelease: false, QuickStripperClipReloadAbort: false, ResetChargeUpOnFireEnd: false, AlwaysAutoReload: true, HyperburstEnabled: false, UseChargeUpLogic: false, AutoReloadIgnoreFireTriggerPressed: true, CanReloadWhileZooming: false, ResetPreFireWaitOnRelease: false, RepeatSingleFireOnTriggerHold: false } in Kingston, { HoldAndRelease: { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true }, BoltAction: { BoltActionDelay: 0.5, BoltActionTime: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: false, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true }, Recoil: { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, RecoilFollowsDispersion: true }, FireInputAction: 7, ReloadInputAction: 15, CycleFireModeInputAction: 34, TriggerPullWeight: 0.1, RateOfFire: 550.0, RateOfFireForBurst: 550.0, ClientFireRateMultiplier: 0.67, ReloadDelay: 0.0, FireLogicTypeArray: null, ReloadThreshold: 0.75, PreFireDelay: 0.0, ReloadTime: 3.6, ReloadTimeBulletsLeft: 3.6, FireLogicType: 2, ReloadLogic: 0, AutomaticDelay: 0.0, ReloadType: 1, HoldOffReloadUntilZoomRelease: false, ForceReloadActionOnFireTrigger: false, HoldOffReloadUntilFireRelease: false, AlwaysAutoReload: true } in NFS12, { HoldAndRelease: { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ChargeDelay: 0.0, ForceFireWhenKilledHolding: true }, BoltAction: { BoltActionDelay: 0.5, BoltActionTime: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true }, Recoil: { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, RecoilRecoveryTime: 0.01, RecoilFollowsDispersion: true }, FireInputAction: 1018135856, ReloadInputAction: 1131457753, CycleFireModeInputAction: -1145593149, TriggerPullWeight: 0.1, RateOfFire: 550.0, RateOfFireForBurst: 550.0, ClientFireRateMultiplier: 0.67, ReloadDelay: 0.0, ReloadTime: 3.6, FirstReloadTimeOverride: 0.0, ReloadTimerArray: null, ReloadTimeBulletsLeft: -1.0, ReloadThreshold: 0.75, PreFireDelay: 0.0, AutomaticDelay: 0.0, ReloadLogic: 0, ReloadType: 1, FireLogicType: 2, FireLogicTypeArray: null, AutomaticFirePrimingTime: 0.0, PrimingFireInputAction: 1018302687, HoldOffReloadUntilFireRelease: false, HoldOffReloadUntilZoomRelease: false, ForceReloadActionOnFireTrigger: false, AlwaysAutoReload: true } in PVZGW1, { PunchComboBehavior: null, HoldAndRelease: { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ChargeDelay: 0.0, ForceFireWhenKilledHolding: true }, BoltAction: { BoltActionDelay: 0.5, BoltActionTime: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true }, Recoil: { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, RecoilRecoveryTime: 0.01, RecoilFollowsDispersion: true }, FireInputAction: 1018135856, ReloadInputAction: 1131457753, CycleFireModeInputAction: -1145593149, TriggerDetonateRumble: { LowRumble: 0.0, HighRumble: 0.0, Duration: 0.0 }, TriggerPullWeight: 0.1, RateOfFire: 550.0, RateOfFireForBurst: 550.0, RateOfFireIncreasePerAutomaticShot: 0.0, RateOfFireIncreaseMaximum: 0.0, ClientFireRateMultiplier: 0.67, ReloadDelay: 0.0, ReloadTime: 3.6, ReloadTimeMultiplier: 1.0, FirstReloadTimeOverride: 0.0, ReloadTimerArray: null, ReloadTimeBulletsLeft: -1.0, ReloadThreshold: 0.75, PreFireDelay: 0.0, AutomaticDelay: 0.0, ReloadLogic: 0, ReloadType: 1, FireLogicType: 2, FireLogicTypeArray: null, AutomaticFirePrimingTime: 0.0, PrimingFireInputAction: 1018302687, AlternateFireAndDetonate: false, HoldOffReloadUntilFireRelease: false, HoldOffReloadUntilZoomRelease: false, ForceReloadActionOnFireTrigger: false, AlwaysAutoReload: true } in PVZGW2, { HoldAndRelease: { CancelInputActions: null, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, MaxHoldTime: 10.0, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ChargeDelay: 0.0, FireOnTriggerRelease: true, WaitForTriggerReleaseToCharge: false }, ReloadTimerArray: null, PunchComboBehavior: null, FireLogicTypeArray: null, Recoil: { MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MaxRecoilFov: 0.0, MaxRecoilAngleX: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MinRecoilFov: 0.0, RecoilRecoveryTime: 0.01 }, BoltAction: { BoltActionTime: 1.0, BoltActionDelay: 0.5, HoldBoltActionUntilFireRelease: true, ForceBoltActionOnFireTrigger: false, HoldBoltActionUntilZoomRelease: true, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true }, TriggerDetonateRumble: { LowRumble: 0.0, HighRumble: 0.0, Duration: 0.0 }, ReloadTimeBulletsLeft: -1.0, TriggerPullWeight: 0.1, FireInputAction: 1018135856, ClientFireRateMultiplier: 0.67, ReloadDelay: 0.0, RateOfFire: 550.0, FireLogicType: 2, ReloadTimeMultiplier: 1.0, RateOfFireIncreaseMaximum: 0.0, RateOfFireIncreasePerAutomaticShot: 0.0, AutomaticFirePrimingTime: 0.0, FirstReloadTimeOverride: 0.0, ReloadType: 1, AutomaticDelay: 0.0, PreFireDelay: 0.0, ReloadTime: 3.6, ReloadLogic: 0, RateOfFireForBurst: 550.0, CycleFireModeInputAction: -1145593149, ReloadInputAction: 1131457753, ReloadThreshold: 0.75, ChargedPunchReleaseRecoveryTime: 0.6, PrimingFireInputAction: 1018302687, ForceReloadActionOnFireTrigger: false, AlwaysAutoReload: true, DestroyTrackedProjectilesOnWeaponDestroy: false, AlternateFireAndDetonate: false, TrackProjectiles: false, HoldOffReloadUntilFireRelease: false, PreFireDelayCompleteImmediate: true, InstantRateOfFire: false, ManualFirePriming: false, HoldOffReloadUntilZoomRelease: false, PreFireDelayHandlesRelease: false } in PVZGW3, { HoldAndRelease: { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true }, BoltAction: { BoltActionDelay: 0.5, BoltActionTime: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true }, Recoil: { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, RecoilFollowsDispersion: true }, FireInputAction: 1018135856, ReloadInputAction: 1131457753, CycleFireModeInputAction: -1145593149, TriggerPullWeight: 0.1, RateOfFire: 550.0, RateOfFireForBurst: 550.0, ClientFireRateMultiplier: 0.67, ReloadDelay: 0.0, PostReloadDelay: 0.0, BridgeDelay: 0.0, ReloadTime: 3.6, ReloadTimerArray: null, ReloadTimeBulletsLeft: -1.0, ReloadThreshold: 0.75, PreFireDelay: 0.0, AutomaticDelay: 0.0, ReloadLogic: 0, ReloadType: 1, FireLogicType: 2, FireLogicTypeArray: null, CorrectedAutomaticFireReplication: false, HoldOffReloadUntilFireRelease: false, HoldOffReloadUntilZoomRelease: false, ForceReloadActionOnFireTrigger: false, AlwaysAutoReload: true } in Pamplona, { HoldAndRelease: { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true, PreciseReplicatedPowerModifier: false, SecondaryActionCancelHoldAndRelease: false }, BoltAction: { BoltActionDelay: 0.5, BoltActionTime: 1.0, BoltActionTimeCompletedFraction: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true, TriggerBoltActionWhenOutOfAmmo: false }, Recoil: { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, RecoilFollowsDispersion: true }, FireInputAction: 1018135856, ReloadInputAction: 1131457753, CycleFireModeInputAction: -1145593149, TriggerPullWeight: 0.1, RateOfFire: 550.0, RateOfFireForBurst: 550.0, BurstsPerMinute: 0.0, ClientFireRateMultiplier: 0.67, PreFireDelay: 0.0, PendingFireWindow: 0.0, AutomaticDelay: 0.0, FireLogicType: 2, FireLogicTypeArray: null, ReloadInfoArray: null, ReloadLogic: 0, CorrectedAutomaticFireReplication: false, FireLogicSwitchOnZoom: false, ReloadInfoIgnoreAmmoToFillMagCheck: false, OnlyReloadStripperClipSize: false, HoldOffReloadUntilFireRelease: false, HoldOffReloadUntilZoomRelease: false, ForceReloadActionOnFireTrigger: false, AlwaysAutoReload: true, AutoReloadIgnoreFireTriggerPressed: true, ClosedBolt: true } in Tunguska, { HoldAndRelease: { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true }, BoltAction: { BoltActionDelay: 0.5, BoltActionTime: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true }, Recoil: { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, RecoilFollowsDispersion: true }, FireInputAction: 7, ReloadInputAction: 15, CycleFireModeInputAction: 34, TriggerPullWeight: 0.1, RateOfFire: 550.0, RateOfFireForBurst: 550.0, ClientFireRateMultiplier: 0.67, ReloadDelay: 0.0, FireLogicTypeArray: null, ReloadThreshold: 0.75, PreFireDelay: 0.0, ReloadTime: 3.6, ReloadTimeBulletsLeft: -1.0, FireLogicType: 2, ReloadLogic: 0, AutomaticDelay: 0.0, ReloadType: 1, HoldOffReloadUntilZoomRelease: false, ForceReloadActionOnFireTrigger: false, HoldOffReloadUntilFireRelease: false, AlwaysAutoReload: true } in Venice, { ReloadTimerArray: null, FireLogicTypeArray: null, Recoil: { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, RecoilFollowsDispersion: true }, HoldAndRelease: { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true, PreciseReplicatedPowerModifier: false, SecondaryActionCancelHoldAndRelease: false, HoldAndReleaseWhenZooming: false, HoldUntilFireRelease: true }, BoltAction: { BoltActionDelay: 0.5, BoltActionTime: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true }, FireInputAction: 1018135856, ReloadInputAction: 1131457753, CycleFireModeInputAction: -1145593149, ChargeInputAction: -1341426433, TriggerPullWeight: 0.1, RateOfFire: 550.0, RateOfFireForBurst: 550.0, BurstsPerMinute: 0.0, ClientFireRateMultiplier: 0.67, ReloadDelay: 0.0, ReloadTime: 3.6, ReloadTimeBulletsLeft: -1.0, ReloadThreshold: 0.75, PreFireDelay: 0.0, PendingFireWindow: 0.0, PendingFireIgnoreFireRateWindow: 0.0, ChargeUpIncrease: 1.0, ChargeUpDecrease: 1.0, AutomaticDelay: 0.0, ReloadLogic: 0, ReloadType: 1, FireLogicType: 2, CorrectedAutomaticFireReplication: false, HoldOffReloadUntilFireRelease: false, HoldOffReloadUntilZoomRelease: false, ForceReloadActionOnFireTrigger: false, ResetPreFireWaitOnRelease: false, UseChargeUpLogic: false, AlwaysAutoReload: true, AutoReloadIgnoreFireTriggerPressed: true } in Walrus, { HoldAndRelease: { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true }, BoltAction: { BoltActionDelay: 0.5, BoltActionTime: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true }, Recoil: { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, RecoilFollowsDispersion: true }, FireInputAction: 1018135856, ReloadInputAction: 1131457753, CycleFireModeInputAction: -1145593149, TriggerPullWeight: 0.1, RateOfFire: 550.0, RateOfFireForBurst: 550.0, DelayBetweenBursts: -1.0, ClientFireRateMultiplier: 0.67, ReloadDelay: 0.0, ReloadTime: 3.6, ReloadTimerArray: null, ReloadTimeBulletsLeft: -1.0, ReloadThreshold: 0.75, PreFireDelay: 0.0, PreFireDelayZoomed: -1.0, PreFireRequireHold: 1.0, AutomaticDelay: 0.0, ReloadLogic: 0, ReloadType: 1, FireLogicType: 2, FireLogicTypeArray: null, HoldOffReloadUntilFireRelease: false, HoldOffReloadUntilZoomRelease: false, ForceReloadActionOnFireTrigger: false, AlwaysAutoReload: true, ZoomTransitionDisableFire: false } in Warsaw, { HoldAndRelease: { MaxHoldTime: 10.0, MinPowerModifier: 1.0, MaxPowerModifier: 2.0, PowerIncreasePerSecond: 0.1, Delay: 0.0, KilledHoldingPowerModifier: 0.0, ForceFireWhenKilledHolding: true, PreciseReplicatedPowerModifier: false, SecondaryActionCancelHoldAndRelease: false }, BoltAction: { BoltActionDelay: 0.5, BoltActionTime: 1.0, HoldBoltActionUntilFireRelease: true, HoldBoltActionUntilZoomRelease: true, ForceBoltActionOnFireTrigger: false, UnZoomOnBoltAction: true, ReturnToZoomAfterBoltAction: true }, Recoil: { MaxRecoilAngleX: 0.0, MinRecoilAngleX: 0.0, MaxRecoilAngleY: 0.0, MinRecoilAngleY: 0.0, MaxRecoilAngleZ: 0.0, MinRecoilAngleZ: 0.0, MaxRecoilFov: 0.0, MinRecoilFov: 0.0, RecoilFollowsDispersion: true }, FireInputAction: 1018135856, ReloadInputAction: 1131457753, CycleFireModeInputAction: -1145593149, TriggerPullWeight: 0.1, RateOfFire: 550.0, RateOfFireForBurst: 550.0, BurstsPerMinute: 0.0, ClientFireRateMultiplier: 0.67, ReloadDelay: 0.0, ReloadTime: 3.6, ReloadTimerArray: null, ReloadTimeBulletsLeft: -1.0, ReloadThreshold: 0.75, PreFireDelay: 0.0, AutomaticDelay: 0.0, ReloadLogic: 0, ReloadType: 1, FireLogicType: 2, FireLogicTypeArray: null, CorrectedAutomaticFireReplication: false, HoldOffReloadUntilFireRelease: false, HoldOffReloadUntilZoomRelease: false, ForceReloadActionOnFireTrigger: false, AlwaysAutoReload: true, AutoReloadIgnoreFireTriggerPressed: true } in Whiteshark.<br/>
		/// </remarks>
		IFireLogicData FireLogic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ammo: 'AmmoConfigData' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus, Blittable in Contact, DAI, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark, none in Glacier, Kingston, MOHW, NFS12, Tunguska, Venice.<br/>
		/// Default: { MagazineCapacity: 30, NumberOfMagazines: 6, InitialAmmo: -1, StripperClipSize: -1, TraceFrequency: 1, AmmoPickupMinAmount: 0, AmmoPickupMaxAmount: 0, AutoReplenishDelay: 5.0, AutoReplenishSpeedupFactor: 1.0, AutoReplenishSuppressionTime: 0.0, AutoReplenishSuppressionFactor: 1.0, AutoReplenishSuppressionSpeedupFactor: 1.0, AutoReplenishMagazinesForPassiveReplenish: -1, AutoReplenishExtraMagazinesForActiveReplenish: 0, AmmoBagPickupDelayMultiplier: 1.0, AmmoBagPickupAmount: -1, SpawnWithoutAmmo: false, FirstBulletIsTracer: true, AutoReplenishMagazine: false, AutoReplenishWhenInactive: true, AllowFullReplenishIfPrimaryIsEmpty: false } in Casablanca, { MagazineCapacity: 30, NumberOfMagazines: 6, TraceFrequency: 1, AmmoPickupMinAmount: 0, AmmoPickupMaxAmount: 0, AutoReplenishDelay: 5.0, AmmoBagPickupDelayMultiplier: 1.0, AmmoBagPickupAmount: -1, AutoReplenishMagazine: false } in Contact, DAI, Havana, Jupiter, { MagazineCapacity: 30, NumberOfMagazines: 6, SpawnWithoutAmmo: false, InitialAmmo: -1, StripperClipSize: -1, _field_0xd3385e74: 1, _field_0x507f1b88: 1, FirstBulletIsTracer: true, AllowInMagsAmmoToReplenishToMaxAmmo: false, AutoReplenishMagazine: false, AutoReplenishMagazinesOnMissingInMagsAmmo: false, AutoReplenishMagazinesOnMissingLoadedAmmo: false, AutoReplenishRounds: -1, AutoReplenishWhenInactive: true, AutoReplenishDuringFire: 0, AutoReplenishDelay: 5.0, AutoReplenishDelayMultiplier: { SettingReference: { Item: null }, FallbackValue: 1.0 }, AutoReplenishSpeedupFactor: 1.0, AutoReplenishSuppressionTime: 0.0, AutoReplenishSuppressionFactor: 1.0, AutoReplenishSuppressionSpeedupFactor: 1.0, AutoReplenishMagazinesForPassiveReplenish: -1, AutoReplenishExtraMagazinesForActiveReplenish: 0, AllowFullReplenishIfPrimaryIsEmpty: false, AutoReplenishAutoReload: 0, AmmoBagPickupDelayMultiplier: 1.0, AmmoBagPickupAmount: -1, _field_0xb06210cc: true, AmmoConfigDataAggregateReference: { Item: null } } in Glacier, { MagazineCapacity: 30, NumberOfMagazines: 6, TraceFrequency: 1, AmmoPickupMinAmount: 0, AmmoPickupMaxAmount: 0, AutoReplenishDelay: 5.0, AmmoBagPickupDelayMultiplier: 1.0, AmmoBagPickupAmount: -1, SpawnWithoutAmmo: false, AutoReplenishMagazine: false } in Incom, Walrus, Whiteshark, { AutoReplenishDelayMultiplier: { SettingReference: { Item: null }, FallbackValue: 1.0 }, AmmoConfigDataAggregateReference: { Item: null }, StripperClipSize: -1, AutoReplenishDuringFire: 0, AutoReplenishSpeedupFactor: 1.0, AutoReplenishSuppressionTime: 0.0, AmmoPickupMinAmount: 0, NumberOfMagazines: 6, InitialAmmo: -1, AutoReplenishSuppressionFactor: 1.0, AmmoPickupMaxAmount: 0, MagazineCapacity: 30, AmmoBagPickupDelayMultiplier: 1.0, AmmoBagPickupAmount: -1, AutoReplenishMagazinesForPassiveReplenish: -1, TraceFrequency: 1, AutoReplenishExtraMagazinesForActiveReplenish: 0, AutoReplenishSuppressionSpeedupFactor: 1.0, AutoReplenishDelay: 5.0, AutoReplenishMagazinesOnMissingInMagsAmmo: false, SpawnWithoutAmmo: false, AutoReplenishWhenInactive: true, AllowFullReplenishIfPrimaryIsEmpty: false, AutoReplenishMagazinesOnMissingLoadedAmmo: false, AutoReplenishRound: false, AllowInMagsAmmoToReplenishToMaxAmmo: false, FirstBulletIsTracer: true, AutoReplenishMagazine: false } in Kingston, { MagazineCapacity: 30, NumberOfMagazines: 6, TraceFrequency: 1, AmmoPickupMinAmount: 0, AmmoPickupMaxAmount: 0, AutoReplenishDelay: 5.0, AmmoBagPickupAmount: -1, AmmoBagPickupDelayMultiplier: 1.0, AutoReplenishMagazine: false } in NFS12, Venice, { MagazineCapacity: 30, NumberOfMagazines: 6, TraceFrequency: 1, AmmoPickupMinAmount: 0, AmmoPickupMaxAmount: 0, AutoReplenishDelay: 5.0, AmmoBagPickupDelayMultiplier: 1.0, AmmoBagPickupAmount: -1, AutoReplenishMagazine: false, ReplenishAtProjectileLimit: true, ReplenishOnDeactivate: false } in PVZGW1, { MagazineCapacity: 30, InitialNumberOfMagazines: -1, NumberOfMagazines: 6, TraceFrequency: 1, AutoReplenishDelay: 5.0, AmmoBagPickupAmount: -1, AutoReplenishMagazine: false, ReplenishAtProjectileLimit: true, ReplenishToInitialNumberOfMagazines: false, ReplenishOnDeactivate: false } in PVZGW2, { NumberOfMagazines: 6, InitialNumberOfMagazines: -1, MagazineCapacity: 30, TraceFrequency: 1, AutoReplenishDelay: 5.0, AmmoBagPickupAmount: -1, UIShowsAmmoReplenishStatusDuringCooldown: false, ReplenishAtProjectileLimit: true, UIShowsAmmoCount: true, AutoReplenishMagazine: false, ReplenishOnDeactivate: false, ReplenishToInitialNumberOfMagazines: false, CooldownRelatedToAmmoToReplenish: false } in PVZGW3, { MagazineCapacity: 30, NumberOfMagazines: 6, StripperClipSize: -1, TraceFrequency: 1, AmmoPickupMinAmount: 0, AmmoPickupMaxAmount: 0, AutoReplenishDelay: 5.0, AmmoBagPickupDelayMultiplier: 1.0, AmmoBagPickupAmount: -1, SpawnWithoutAmmo: false, AutoReplenishMagazine: false } in Pamplona, { MagazineCapacity: 30, NumberOfMagazines: 6, StripperClipSize: -1, TraceFrequency: 1, AmmoPickupMinAmount: 0, AmmoPickupMaxAmount: 0, AutoReplenishDelay: 5.0, AutoReplenishSpeedupFactor: 1.0, AutoReplenishSuppressionTime: 0.0, AutoReplenishSuppressionFactor: 1.0, AutoReplenishSuppressionSpeedupFactor: 1.0, AutoReplenishMagazinesForPassiveReplenish: -1, AutoReplenishExtraMagazinesForActiveReplenish: 0, AmmoBagPickupDelayMultiplier: 1.0, AmmoBagPickupAmount: -1, PersistentAmmoSettings: null, SpawnWithoutAmmo: false, AutoReplenishMagazine: false, AutoReplenishWhenInactive: true, AllowFullReplenishIfPrimaryIsEmpty: false } in Tunguska, { MagazineCapacity: 30, NumberOfMagazines: 6, TraceFrequency: 1, AmmoPickupMinAmount: 0, AmmoPickupMaxAmount: 0, AutoReplenishDelay: 5.0, AmmoBagPickupDelayMultiplier: 1.0, AmmoBagPickupAmount: -1, AutoReplenishMagazine: false, StartUnloaded: false } in Warsaw.<br/>
		/// </remarks>
		IAmmoConfigData Ammo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfHealTimeWhenDeployed: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SelfHealTimeWhenDeployed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePrimaryAmmo: 'Boolean' in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UsePrimaryAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlimitedAmmoForAI: 'Boolean' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UnlimitedAmmoForAI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPassiveWeapon: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool IsPassiveWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Dispersion: 'FiringDispersionData[]' in Contact, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IFiringDispersionData> Dispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireEffectsArrayDefaultIndex: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint FireEffectsArrayDefaultIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireEffectsArray: 'FireEffectsArrayElement[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IFireEffectsArrayElement> FireEffectsArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FiringFunctionDataAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt FiringFunctionDataAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSounds: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? WeaponSounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoCrateReloadDelay: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 0.0 in NFS12, Venice.<br/>
		/// </remarks>
		float AmmoCrateReloadDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressorToggleTime: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float SuppressorToggleTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StockToggleTime: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float StockToggleTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sound1p: 'SoundAsset' in PVZGW1, PVZGW2, 'LegacyBaseSoundAsset' in PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		Sound1pUnion Sound1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargeShots: 'ChargeShotConfigData[]' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IList<IChargeShotConfigData> ChargeShots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargingEffectDelay: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float ChargingEffectDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileSpawnBone: 'GameplayBones' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 5 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		GameplayBones ProjectileSpawnBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileSpawnBoneAlt: 'GameplayBones' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: -1 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		GameplayBones ProjectileSpawnBoneAlt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileGraphicEffectsSpawnBone: 'GameplayBones' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 5 in PVZGW1.<br/>
		/// </remarks>
		GameplayBones ProjectileGraphicEffectsSpawnBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileGraphicEffectsSpawnBone_Alt: 'GameplayBones' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: -1 in PVZGW1.<br/>
		/// </remarks>
		GameplayBones ProjectileGraphicEffectsSpawnBone_Alt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reload: 'ReloadData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// Default: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, Bone: -1, Effect: null } in PVZGW2, { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, Bone: -1 } in PVZGW3.<br/>
		/// </remarks>
		IReloadData Reload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PredictionLineEffect: 'EffectBlueprint' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IEffectBlueprint? PredictionLineEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PredictionEndEffect: 'EffectBlueprint' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IEffectBlueprint? PredictionEndEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargingRumbleWhenFull: 'RumbleLoopData' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { LowRumble: 0.0, HighRumble: 0.0, Duration: 0.0, TimeBetweenRumbles: 0.0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IRumbleLoopData ChargingRumbleWhenFull
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Projectiles: 'ProjectileConfigData[]' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IList<IProjectileConfigData> Projectiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileSpawnBone_Second: 'GameplayBones' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 8 in PVZGW2.<br/>
		/// </remarks>
		GameplayBones ProjectileSpawnBone_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileSpawnBone_Third: 'GameplayBones' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 8 in PVZGW2.<br/>
		/// </remarks>
		GameplayBones ProjectileSpawnBone_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileSpawnBoneAlt_Second: 'GameplayBones' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: -1 in PVZGW2.<br/>
		/// </remarks>
		GameplayBones ProjectileSpawnBoneAlt_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileSpawnBoneAlt_Third: 'GameplayBones' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: -1 in PVZGW2.<br/>
		/// </remarks>
		GameplayBones ProjectileSpawnBoneAlt_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideFireEffectSpawnBone: 'GameplayBones' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: -1 in PVZGW2.<br/>
		/// </remarks>
		GameplayBones OverrideFireEffectSpawnBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideFireEffectSpawnBone_Second: 'GameplayBones' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: -1 in PVZGW2.<br/>
		/// </remarks>
		GameplayBones OverrideFireEffectSpawnBone_Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideFireEffectSpawnBone_Third: 'GameplayBones' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: -1 in PVZGW2.<br/>
		/// </remarks>
		GameplayBones OverrideFireEffectSpawnBone_Third
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyCharacterScale: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool ApplyCharacterScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireSequence: 'FireSequenceData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// Default: { Events: null, BPM: 240, LoopStart: 0, PPQ: 96, LoopEnd: -1, UseFireSequence: false } in PVZGW3.<br/>
		/// </remarks>
		IFireSequenceData FireSequence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlternateProjectiles: 'ProjectileListConfigData[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IProjectileListConfigData> AlternateProjectiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireEffectParentingBone: 'GameplayBones' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		GameplayBones FireEffectParentingBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargeTimeDropPerSecond: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1.0 in PVZGW3.<br/>
		/// </remarks>
		float ChargeTimeDropPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargeViaZoom: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool ChargeViaZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HomingPaintOnDamageToHealth: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool HomingPaintOnDamageToHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
