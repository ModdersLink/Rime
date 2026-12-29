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
	/// VeniceSoldierHealthModuleData, declared in Havana, MOHW, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IVeniceSoldierHealthModuleData :
		ISoldierHealthModuleData
	{
		/// <summary>
		/// The type of VeniceSoldierHealthModuleData.AbortSpawnImmortalityInputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from Havana, MOHW, Warsaw.<br/>
		/// IList&lt;EntryInputActionEnum&gt;: 'EntryInputActionEnum[]' from Venice.<br/>
		/// </remarks>
		public union AbortSpawnImmortalityInputsUnion(IList<int>, IList<EntryInputActionEnum>);

		/// <remarks>
		/// TimeForCorpse: 'Float32' in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 20.0 in Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float TimeForCorpse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveManDownThreshold: 'Float32' in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 10.0 in Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float InteractiveManDownThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownStateTime: 'Float32' in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 15.0 in Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ManDownStateTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownStateHealthPoints: 'Float32' in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 200.0 in Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ManDownStateHealthPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReviveQueryDelay: 'Float32' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: 2.0 in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float ReviveQueryDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReviveQueryDuration: 'Float32' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: 10.0 in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float ReviveQueryDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReviveQueryHealth: 'Float32' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: 10.0 in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float ReviveQueryHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImmortalTimeAfterSpawn: 'Float32' in Havana, MOHW, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Venice, Warsaw.<br/>
		/// Default: 0.0 in Havana, Venice, Warsaw.<br/>
		/// </remarks>
		float ImmortalTimeAfterSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbortSpawnImmortalityInputs: 'Int32[]' in Havana, MOHW, Warsaw, 'EntryInputActionEnum[]' in Venice.<br/>
		/// Flags: none in Havana, MOHW, Venice, Warsaw.<br/>
		/// </remarks>
		AbortSpawnImmortalityInputsUnion AbortSpawnImmortalityInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostReviveResponseTime: 'Float32' in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 5.0 in Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float PostReviveResponseTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenerationDelay: 'Float32' in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 5.0 in Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float RegenerationDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenerationRate: 'Float32' in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1.0 in Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float RegenerationRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostReviveRegenerationDelay: 'Float32' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float PostReviveRegenerationDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostReviveRegenerationRate: 'Float32' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: 20.0 in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float PostReviveRegenerationRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostReviveRegenerationTime: 'Float32' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: 5.0 in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float PostReviveRegenerationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalFakeImmortalTime: 'Float32' in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float CriticalFakeImmortalTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintDisabledWhenDamagedTime: 'Float32' in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float SprintDisabledWhenDamagedTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintDisabledDamageThreshold: 'Float32' in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float SprintDisabledDamageThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownRotate: 'RotateToHitData' in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Havana, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { RotationSpeedFactor: 5.0 } in Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IRotateToHitData ManDownRotate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'SoldierHealthModuleBinding' in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: { HeadShot: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftArmHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightArmHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftLegHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightLegHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OnGround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathAnimationTriggered: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomAnimationIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitFront: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathHitDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Explosion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Revived: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomValue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Pose: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForwardSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CriticallyHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InteractiveManDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SurvivalistManDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SurvivalistReviveAccepted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SurvivalistManDownCycle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RangedNonLethalReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InterrogationMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FreezeNoBadge: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InFreeze: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Health: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, { HeadShot: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftArmHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightArmHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftLegHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightLegHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OnGround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathAnimationTriggered: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomAnimationIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitFront: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathHitDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Explosion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Revived: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomValue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Pose: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForwardSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CriticallyHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InteractiveManDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Health: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceDeathAnimationFromCulledState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska, { HeadShot: { AssetId: -1 }, LeftArmHit: { AssetId: -1 }, RightArmHit: { AssetId: -1 }, LeftLegHit: { AssetId: -1 }, RightLegHit: { AssetId: -1 }, OnGround: { AssetId: -1 }, DeathAnimationTriggered: { AssetId: -1 }, RandomAnimationIndex: { AssetId: -1 }, Sprinting: { AssetId: -1 }, HitLeft: { AssetId: -1 }, HitRight: { AssetId: -1 }, HitFront: { AssetId: -1 }, HitBack: { AssetId: -1 }, DeathHitDirection: { AssetId: -1 }, Explosion: { AssetId: -1 }, Dead: { AssetId: -1 }, Revived: { AssetId: -1 }, RandomValue: { AssetId: -1 }, Pose: { AssetId: -1 }, RightSpeed: { AssetId: -1 }, ForwardSpeed: { AssetId: -1 }, CriticallyHit: { AssetId: -1 }, InteractiveManDown: { AssetId: -1 } } in Venice, { HeadShot: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftArmHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightArmHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftLegHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightLegHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OnGround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathAnimationTriggered: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomAnimationIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitFront: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathHitDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Explosion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Revived: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomValue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Pose: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForwardSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CriticallyHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InteractiveManDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Health: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Warsaw.<br/>
		/// </remarks>
		ISoldierHealthModuleBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveManDown: 'Boolean' in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool InteractiveManDown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TakeDamageInInteractiveMandown: 'Boolean' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: true in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool TakeDamageInInteractiveMandown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveManDownPoseConstraints: 'PoseConstraintsData' in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Havana, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { StandPose: true, CrouchPose: true, PronePose: true } in Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IPoseConstraintsData InteractiveManDownPoseConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostReviveHealth: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 10.0 in Venice.<br/>
		/// </remarks>
		float PostReviveHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditiveRegenerationPower: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float AdditiveRegenerationPower
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditiveRegenerationRate: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float AdditiveRegenerationRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinFakeImmortalHealthPct: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float MinFakeImmortalHealthPct
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthStates: 'CDEHealthState[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<ICDEHealthState> HealthStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageLevels: 'WeaponClassDamageLevel[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IWeaponClassDamageLevel> DamageLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MpSpecificAnimation: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool MpSpecificAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillCameraDelay: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0.0 in Tunguska.<br/>
		/// </remarks>
		float KillCameraDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
