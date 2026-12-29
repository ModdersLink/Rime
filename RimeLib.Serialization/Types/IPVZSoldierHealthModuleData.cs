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
	/// PVZSoldierHealthModuleData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZSoldierHealthModuleData :
		ISoldierHealthModuleData
	{
		/// <summary>
		/// The type of PVZSoldierHealthModuleData.ManDownConsumableReviveInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from PVZGW1, PVZGW2.<br/>
		/// EntryInputAction: 'EntryInputAction' from PVZGW3.<br/>
		/// </remarks>
		public union ManDownConsumableReviveInputActionUnion(int, EntryInputAction);

		/// <summary>
		/// The type of PVZSoldierHealthModuleData.AbortSpawnImmortalityInputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from PVZGW1, PVZGW2.<br/>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from PVZGW3.<br/>
		/// </remarks>
		public union AbortSpawnImmortalityInputsUnion(IList<int>, IList<EntryInputAction>);

		/// <remarks>
		/// TimeForCorpse: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 20.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float TimeForCorpse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveManDownThreshold: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 10.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float InteractiveManDownThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownStateTime: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 25.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float ManDownStateTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownDelayInputAction: 'Int32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 1017734666 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		int ManDownDelayInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownSlowDownTimeMultiplier: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.5 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float ManDownSlowDownTimeMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownSlowdownIncreasePerPress: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.1 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float ManDownSlowdownIncreasePerPress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownTimeBetweenPressToSustainDelay: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.5 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float ManDownTimeBetweenPressToSustainDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownSlowdownDecreaseWithoutPress: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.3 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float ManDownSlowdownDecreaseWithoutPress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownStateHealthPoints: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 200.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float ManDownStateHealthPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownConsumableReviveInputAction: 'Int32' in PVZGW1, PVZGW2, 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 1942541400 in PVZGW1, 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ManDownConsumableReviveInputActionUnion ManDownConsumableReviveInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownConsumableReviveKey: 'CString' in PVZGW1.<br/>
		/// Flags: LayoutImmutable in PVZGW1.<br/>
		/// Default: "selfrevive" in PVZGW1.<br/>
		/// </remarks>
		string ManDownConsumableReviveKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImmortalTimeAfterSpawn: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float ImmortalTimeAfterSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImmortalTimeAfterRevive: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float ImmortalTimeAfterRevive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImmortalTimeAfterTeleport: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float ImmortalTimeAfterTeleport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbortSpawnImmortalityInputs: 'Int32[]' in PVZGW1, PVZGW2, 'EntryInputAction[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		AbortSpawnImmortalityInputsUnion AbortSpawnImmortalityInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostReviveResponseTime: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 5.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float PostReviveResponseTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenerationDelay: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 5.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float RegenerationDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenerationRate: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float RegenerationRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRegenerationHealth: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MaxRegenerationHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostReviveRegenerationDelay: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float PostReviveRegenerationDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostReviveRegenerationRate: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 20.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float PostReviveRegenerationRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostReviveRegenerationTime: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 5.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float PostReviveRegenerationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalFakeImmortalTime: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float CriticalFakeImmortalTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintDisabledWhenDamagedTime: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0.0 in PVZGW1.<br/>
		/// </remarks>
		float SprintDisabledWhenDamagedTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintDisabledDamageThreshold: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0.0 in PVZGW1.<br/>
		/// </remarks>
		float SprintDisabledDamageThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownRotate: 'PVZRotateToHitData' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { RotationSpeedFactor: 5.0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IPVZRotateToHitData ManDownRotate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DismembermentTriggers: 'DismembermentTrigger[]' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IList<IDismembermentTrigger> DismembermentTriggers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'SoldierHealthModuleBinding' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { HeadShot: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftArmHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightArmHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftLegHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightLegHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OnGround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathAnimationTriggered: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomAnimationIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitFront: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathHitDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Explosion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Revived: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomValue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Pose: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForwardSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CriticallyHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InteractiveManDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Health: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW1, PVZGW2, { HitBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomAnimationIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathHitDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftArmHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftLegHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathAnimationTriggered: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CriticallyHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightLegHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Pose: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OnGround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitFront: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForwardSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightArmHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomValue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HeadShot: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Explosion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Revived: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Health: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW3.<br/>
		/// </remarks>
		ISoldierHealthModuleBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PvZBinding: 'PVZHealthBinding' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { DismembermentLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideFaceProp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideHeadProp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideHead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideBodyProp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideHipsProp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideLeftArm: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideLeftHandProp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideRightArm: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideRightHandProp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSpawning: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathAnimationTriggerEnded: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionForce: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionFacingAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionAngleTo: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionDistanceTo: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceUIStatic: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsStreaming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW1, { AnimationId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSpawning: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsAI: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SpawningTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathAnimationTriggerEnded: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionForce: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionFacingAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionAngleTo: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionDistanceTo: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceUIStatic: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ScreenshotEnable: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsStreaming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW2, { IsAI: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceUIStatic: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionForce: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TimeInDying: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SpawningTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionFacingAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSpawning: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ScreenshotEnable: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimationId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionAngleTo: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsLocalPlayer: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionDistanceTo: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsStreaming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsTeleportingOut: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW3.<br/>
		/// </remarks>
		IPVZHealthBinding PvZBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeUntilRevivable: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float TimeUntilRevivable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserInputDelay: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 9.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float UserInputDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnAnimationTime: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 2.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float SpawnAnimationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSelfRevive: 'Int32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 3 in PVZGW1.<br/>
		/// </remarks>
		int MaxSelfRevive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveManDown: 'Boolean' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: false in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool InteractiveManDown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TakeDamageInInteractiveMandown: 'Boolean' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: true in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool TakeDamageInInteractiveMandown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveManDownPoseConstraints: 'PoseConstraintsData' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2.<br/>
		/// Default: { StandPose: true, CrouchPose: true, PronePose: true } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IPoseConstraintsData InteractiveManDownPoseConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetRegenTimerOnWeaponFire: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool ResetRegenTimerOnWeaponFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenerationRateToFullHealth: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float RegenerationRateToFullHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationId: 'AntEnumeration' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAntEnumeration? AnimationId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnInputRestrictionTime: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 2.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float SpawnInputRestrictionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenerateToFullHealth: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool RegenerateToFullHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSpawningWhileStreaming: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool AllowSpawningWhileStreaming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
