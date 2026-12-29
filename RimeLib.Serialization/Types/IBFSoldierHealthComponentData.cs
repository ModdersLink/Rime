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
	/// BFSoldierHealthComponentData, declared in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
	/// Default of CharacterHealthComponentData.TimeForCorpse: 20.0 in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFSoldierHealthComponentData :
		ISoldierHealthComponentData
	{
		/// <summary>
		/// The type of BFSoldierHealthComponentData.SpawnProtectionDisabledInputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from Casablanca, Tunguska.<br/>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from Glacier, Kingston.<br/>
		/// </remarks>
		public union SpawnProtectionDisabledInputsUnion(IList<int>, IList<EntryInputAction>);

		/// <summary>
		/// The type of BFSoldierHealthComponentData.SpawnProtectionEnabledEarlyInputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from Casablanca.<br/>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from Glacier, Kingston.<br/>
		/// </remarks>
		public union SpawnProtectionEnabledEarlyInputsUnion(IList<int>, IList<EntryInputAction>);

		/// <summary>
		/// The type of BFSoldierHealthComponentData.IgnoreDamageTypesForHealing, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUnlockAssetBase?&gt;: 'UnlockAssetBase[]' from Casablanca.<br/>
		/// IList&lt;IUnlockAsset?&gt;: 'UnlockAsset[]' from Glacier, Kingston.<br/>
		/// </remarks>
		public union IgnoreDamageTypesForHealingUnion(IList<IUnlockAssetBase?>, IList<IUnlockAsset?>);

		/// <summary>
		/// The type of BFSoldierHealthComponentData.RegenerationDelay, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Casablanca.<br/>
		/// ITweakableFloat: 'TweakableFloat' from Glacier, Kingston.<br/>
		/// </remarks>
		public union RegenerationDelayUnion(float, ITweakableFloat);

		/// <summary>
		/// The type of BFSoldierHealthComponentData.RegenerationRate, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Casablanca.<br/>
		/// ITweakableFloat: 'TweakableFloat' from Glacier, Kingston.<br/>
		/// </remarks>
		public union RegenerationRateUnion(float, ITweakableFloat);

		/// <summary>
		/// The type of BFSoldierHealthComponentData.RegenerationAmount, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Casablanca.<br/>
		/// ITweakableFloat: 'TweakableFloat' from Glacier, Kingston.<br/>
		/// </remarks>
		public union RegenerationAmountUnion(float, ITweakableFloat);

		/// <remarks>
		/// ManDownAimingConstraints: 'AimingConstraintsData' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { MinYaw: -180.0, MaxYaw: 180.0, MinPitch: -45.0, MaxPitch: 45.0 } in Casablanca, { MaxPitch: 45.0, MinYaw: -180.0, MaxYaw: 180.0, MinPitch: -45.0 } in Kingston.<br/>
		/// </remarks>
		IAimingConstraintsData ManDownAimingConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownAimingConstraintsPriority: 'Int32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0 in Casablanca, Kingston.<br/>
		/// </remarks>
		int ManDownAimingConstraintsPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProtectionDuration: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float SpawnProtectionDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProtectionDisabledInputs: 'Int32[]' in Casablanca, Tunguska, 'EntryInputAction[]' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		SpawnProtectionDisabledInputsUnion SpawnProtectionDisabledInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProtectionEnabledEarlyTime: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float SpawnProtectionEnabledEarlyTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProtectionEnabledEarlyInputs: 'Int32[]' in Casablanca, 'EntryInputAction[]' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		SpawnProtectionEnabledEarlyInputsUnion SpawnProtectionEnabledEarlyInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisablePhysicsDelay: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float DisablePhysicsDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageOverTimeUpdateInterval: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float DamageOverTimeUpdateInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageMultiplier: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float DamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownAcceleratedBleedOutRate: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 5.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float ManDownAcceleratedBleedOutRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreDamageTypesForHealing: 'UnlockAssetBase[]' in Casablanca, 'UnlockAsset[]' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IgnoreDamageTypesForHealingUnion IgnoreDamageTypesForHealing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImmortalTimeWhenDowned: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 3.0 in Casablanca.<br/>
		/// </remarks>
		float ImmortalTimeWhenDowned
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BleedOutRateMultiplierWhenActive: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1.25 in Casablanca.<br/>
		/// </remarks>
		float BleedOutRateMultiplierWhenActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BleedOutRateMultiplierPerRevive: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 2.0 in Casablanca.<br/>
		/// </remarks>
		float BleedOutRateMultiplierPerRevive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DownedCooldownTime: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: -1.0 in Casablanca.<br/>
		/// </remarks>
		float DownedCooldownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfirmedHealthChangedThreshold: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float ConfirmedHealthChangedThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PauseHealOverTimeWhenHealedTime: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.5 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float PauseHealOverTimeWhenHealedTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeForCorpse: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 20.0 in Casablanca.<br/>
		/// </remarks>
		new float TimeForCorpse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownStateTime: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 15.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float ManDownStateTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownStateHealthPoints: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 200.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float ManDownStateHealthPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillCameraDelay: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float KillCameraDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BledOutDelay: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float BledOutDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReviveQueryDelay: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 2.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float ReviveQueryDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReviveQueryDuration: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 10.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float ReviveQueryDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReviveQueryHealth: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 10.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float ReviveQueryHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostReviveResponseTime: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 5.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float PostReviveResponseTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenerationDelay: 'Float32' in Casablanca, 'TweakableFloat' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: 5.0 in Casablanca, { SettingReference: { Item: null }, FallbackValue: 5.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		RegenerationDelayUnion RegenerationDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenerationRate: 'Float32' in Casablanca, 'TweakableFloat' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: 10.0 in Casablanca, { SettingReference: { Item: null }, FallbackValue: 10.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		RegenerationRateUnion RegenerationRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenerationLimit: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float RegenerationLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenerationAmount: 'Float32' in Casablanca, 'TweakableFloat' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: 30.0 in Casablanca, { SettingReference: { Item: null }, FallbackValue: 30.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		RegenerationAmountUnion RegenerationAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostReviveRegenerationDelay: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1.0 in Casablanca.<br/>
		/// </remarks>
		float PostReviveRegenerationDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostReviveRegenerationRate: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 20.0 in Casablanca.<br/>
		/// </remarks>
		float PostReviveRegenerationRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostReviveRegenerationTime: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 5.0 in Casablanca.<br/>
		/// </remarks>
		float PostReviveRegenerationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalFakeImmortalTime: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float CriticalFakeImmortalTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintDisabledWhenDamagedTime: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float SprintDisabledWhenDamagedTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintDisabledDamageThreshold: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float SprintDisabledDamageThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeadStateInvalidationThreshold: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 5.0 in Casablanca.<br/>
		/// </remarks>
		float DeadStateInvalidationThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'SoldierHealthModuleBinding' in Casablanca, Kingston.<br/>
		/// Flags: Blittable in Casablanca, Kingston.<br/>
		/// Default: { HeadShot: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftArmHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightArmHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftLegHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightLegHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OnGround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathAnimationTriggered: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomAnimationIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitFront: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathHitDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitReactionWeaponType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Explosion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathDamageType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Revived: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomValue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Pose: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForwardSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CriticallyHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Health: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceDeathAnimationFromCulledState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DamageDealt: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ManDownTimer: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TimeAsDead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HasBledOut: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { RandomValue: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Explosion: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HeadShot: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DeathHitDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HitReactionWeaponType: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston.<br/>
		/// </remarks>
		ISoldierHealthModuleBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterStateBinding: 'CharacterStateHealthBinding' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { IsDownedChannel: null, IsManDownChannel: null, HitBodyPartChannel: null, HitDirectionChannel: null, HitByWeaponTypeChannel: null, HitByDamageTypeChannel: null, IsMeleeVictimChannel: null, HealthStateChannel: null, ImpulseOrigin: null, IsExplosionDamageChannel: null, RandomValueChannel: null } in Casablanca, { OverHealth: null, IsExplosionDamageChannel: null, RandomValueChannel: null, CurrentHealthNormalized: null, IsMeleeVictimChannel: null, DeathImpulse: null, IsBledoutChannel: null, TakeDamageInMandownChannel: null, HealthValueChannel: null, MaxHealth: null, HitByWeaponTypeChannel: null, HitDirectionChannel: null, CurrentArmorNormalized: null, HealthStateChannel: null, BleedoutProgressChannel: null, CurrentArmor: null, HitBodyPartChannel: null, MaxArmor: null, ReviveStateChannel: null, HitByDamageTypeChannel: null, ReviverPlayerIdChannel: null, KillerPlayerIdChannel: null, SkipMandownChannel: null, IsAcceleratedBleedoutChannel: null, OverhealthCurrentlyUsed: null, DamageInfoAvailableChannel: null, ImpulseOrigin: null } in Kingston.<br/>
		/// </remarks>
		ICharacterStateHealthBinding CharacterStateBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipManDownOnDying: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool SkipManDownOnDying
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceManDownOnDead: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool ForceManDownOnDead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProtectionEnabled: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool SpawnProtectionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProtectionHidesCharacter: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool SpawnProtectionHidesCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseExternalManDownTimer: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool UseExternalManDownTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSquadSpawnSelection: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool AllowSquadSpawnSelection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipManDownWhenSquadWiped: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool SkipManDownWhenSquadWiped
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAlternativeDownedState: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool UseAlternativeDownedState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowHealingToStack: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool AllowHealingToStack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowKillCamera: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool AllowKillCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDeadStateValidation: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool EnableDeadStateValidation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionMachineBinding: 'MotionMachineHealthBinding' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { CurrentArmor: null, HealthValueChannel: null, IsBledoutChannel: null, CurrentHealthNormalized: null, OverHealth: null, HitBodyPartChannel: null, CurrentArmorNormalized: null, ImpulseOrigin: null, _field_0x43a043f6: null, _field_0xf40b59f6: null, HitDirectionChannel: null, HealthStateChannel: null, TakeDamageInMandownChannel: null, IsExplosionDamageChannel: null, MaxHealth: null, RandomValueChannel: null, HitByWeaponTypeChannel: null, HitImpulse: null, IsHealingChannel: null, Hit: null, KillerPlayerIdChannel: null, ReviverPlayerIdChannel: null, OverhealthCurrentlyUsed: null, DamageInfoAvailableChannel: null, SkipMandownChannel: null, IsAcceleratedBleedoutChannel: null, HitByDamageTypeChannel: null, BleedoutProgressChannel: null, MaxArmor: null, ReviveStateChannel: null } in Glacier.<br/>
		/// </remarks>
		IMotionMachineHealthBinding MotionMachineBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageBuckets: '_type_0xcd738a6a' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0xcd738a6a? DamageBuckets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TakeDownUnlock: 'UnlockAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IUnlockAsset? TakeDownUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipManDownDamage: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 500.0 in Glacier.<br/>
		/// </remarks>
		float SkipManDownDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipManDownAfterReviveTime: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float SkipManDownAfterReviveTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArmorMaterialPair: 'MaterialDecl' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Packed: 0 } in Glacier.<br/>
		/// </remarks>
		IMaterialDecl ArmorMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIManDownStateTime: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 10.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float AIManDownStateTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd74d7ef2: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0xd74d7ef2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb0ce54eb: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0xb0ce54eb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageBleedOverToMandown: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool DamageBleedOverToMandown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasArmorMaterial: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool HasArmorMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TakeDamageInMandown: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool TakeDamageInMandown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenerationDelayedBySuppression: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool RegenerationDelayedBySuppression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurvivalistSelfRevivalTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float SurvivalistSelfRevivalTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurvivalistSelfRevivalImmortalTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 3.0 in Havana.<br/>
		/// </remarks>
		float SurvivalistSelfRevivalImmortalTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EpipenHypo: 'UnlockAssetBase' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUnlockAssetBase? EpipenHypo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EpiPenMesh: 'ObjectBlueprint' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IObjectBlueprint? EpiPenMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurvivalistReviveProhibitedTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 600.0 in Havana.<br/>
		/// </remarks>
		float SurvivalistReviveProhibitedTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClassicReviveProhibitedTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 300.0 in Havana.<br/>
		/// </remarks>
		float ClassicReviveProhibitedTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurvivalistDeathAnimTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.5 in Havana.<br/>
		/// </remarks>
		float SurvivalistDeathAnimTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurvivalistEpiPenAnimTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 4.16 in Havana.<br/>
		/// </remarks>
		float SurvivalistEpiPenAnimTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonLethalTakedownDuration: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 4.0 in Havana.<br/>
		/// </remarks>
		float NonLethalTakedownDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterrogationDuration: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 4.0 in Havana.<br/>
		/// </remarks>
		float InterrogationDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterrogationDurationSP: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 20.0 in Havana.<br/>
		/// </remarks>
		float InterrogationDurationSP
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CorpsePriority: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 10 in Havana.<br/>
		/// </remarks>
		int CorpsePriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurvivalistBulletDamage: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool SurvivalistBulletDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurvivalistExplosiveDamage: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool SurvivalistExplosiveDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurvivalistRoadKillDamage: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool SurvivalistRoadKillDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClassicReviveBulletDamage: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool ClassicReviveBulletDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClassicReviveExplosiveDamage: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool ClassicReviveExplosiveDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClassicReviveRoadKillDamage: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool ClassicReviveRoadKillDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurvivalistManDownPoseConstraints: 'PoseConstraintsData' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { StandPose: true, CrouchPose: true, PronePose: true } in Havana.<br/>
		/// </remarks>
		IPoseConstraintsData SurvivalistManDownPoseConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfeefa271: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Kingston.<br/>
		/// </remarks>
		float _field_0xfeefa271
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LanceImpaleDamageImpulse: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 845.0 in Tunguska.<br/>
		/// </remarks>
		float LanceImpaleDamageImpulse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
