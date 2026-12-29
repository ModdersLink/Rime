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
	/// WSSoldierHealthComponentData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWSSoldierHealthComponentData :
		ISoldierHealthComponentData
	{
		/// <remarks>
		/// HitStatePosition: 'Vec3' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 HitStatePosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipDeathFromUnlockGroup: 'UnlockGroup' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IUnlockGroup? SkipDeathFromUnlockGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAliveChannel: 'CharacterStatePublicBoolChannelData' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? IsAliveChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'SoldierHealthModuleBinding' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Incom, Walrus, none in Whiteshark.<br/>
		/// Default: { HeadShot: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftArmHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightArmHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftLegHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightLegHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OnGround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathAnimationTriggered: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomAnimationIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitFront: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DeathHitDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Explosion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dead: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Revived: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomValue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Pose: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForwardSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CriticallyHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InteractiveManDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Health: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		ISoldierHealthModuleBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SPDeathBinding: 'DeathBinding' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { CollisionLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CollisionRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CollisionFront: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CollisionBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollDeath: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus.<br/>
		/// </remarks>
		IDeathBinding SPDeathBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenerationDelay: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 10.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float RegenerationDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenerationRate: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 5.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float RegenerationRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRegenerationAmount: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MaxRegenerationAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArmorMultiplier: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ArmorMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHealthMultiplier: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MaxHealthMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfDamageModifier: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float SelfDamageModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlasterDamageModifier: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float BlasterDamageModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DyingMaxTimeInAir: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 10.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float DyingMaxTimeInAir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitState: 'Int32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		int HitState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnorePotentialHits: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IgnorePotentialHits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableInflictorHitIndication: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: true in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableInflictorHitIndication
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableVictimHitIndication: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: true in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableVictimHitIndication
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendRemoteDamageHitsToInflictor: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool SendRemoteDamageHitsToInflictor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipDyingState: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: true in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool SkipDyingState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemainDyingInAir: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool RemainDyingInAir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BonusHealth: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.0 in Whiteshark.<br/>
		/// </remarks>
		float BonusHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxBonusHealth: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 100.0 in Whiteshark.<br/>
		/// </remarks>
		float MaxBonusHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnorePotentialShots: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: true in Whiteshark.<br/>
		/// </remarks>
		bool IgnorePotentialShots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
