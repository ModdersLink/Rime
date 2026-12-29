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
	/// HitReactionComponentData, declared in Beyond, Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IHitReactionComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <remarks>
		/// LimbsToEnum: 'LimbToGameStateEnumValue[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<ILimbToGameStateEnumValue> LimbsToEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerReactions: 'ReactionCollection' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IReactionCollection? ServerReactions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientReactions: 'ReactionCollection' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IReactionCollection? ClientReactions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionComponentBinding: 'ReactionComponentBinding' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { LimbGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ForceGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RelativeHorizontalPushAngleGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RelativeVerticalPushAngleGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AvailableDisplacementDistanceGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond.<br/>
		/// </remarks>
		IReactionComponentBinding ReactionComponentBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNavmeshProbeDistance: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float MaxNavmeshProbeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CumulateDamageUnmodified: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool CumulateDamageUnmodified
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitReactionBinding: 'HitReactionComponentBinding' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Incom, Kingston, Walrus, none in Glacier, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Hit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Damage: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitByAIPlayer: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowKillFromAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Direction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FiringDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BoneType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ImpactType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Immortal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomAnimationIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitExplosion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitExplosionDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitExplosionBlastImpulse: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitExplosionShockwaveImpulse: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { Hit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitByAIPlayer: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowKillFromAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Direction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FiringDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BoneType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ImpactType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Immortal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomAnimationIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact, Havana, Tunguska, Warsaw, Whiteshark, { Hit: { AssetRef: null }, Immortal: { AssetRef: null }, HitByAIPlayer: { AssetRef: null }, HitExplosion: { AssetRef: null }, Direction: { AssetRef: null }, BoneType: { AssetRef: null }, HitExplosionShockwaveImpulse: { AssetRef: null }, Damage: { AssetRef: null }, HitExplosionBlastImpulse: { AssetRef: null }, HitPosition: { AssetRef: null }, RandomAnimationIndex: { AssetRef: null }, FiringDistance: { AssetRef: null }, HitDirection: { AssetRef: null }, AllowKillFromAnimation: { AssetRef: null }, ImpactType: { AssetRef: null } } in Glacier, { Hit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitByAIPlayer: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowKillFromAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Direction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FiringDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BoneType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ImpactType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Immortal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomAnimationIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionNearby: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionNearbyAIPlayer: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExplosionDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus, { Immortal: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HitPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Hit: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HitExplosionShockwaveImpulse: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Damage: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ImpactType: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HitExplosionDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, BoneType: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HitExplosionBlastImpulse: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HitByAIPlayer: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Direction: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HitExplosion: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HitDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AllowKillFromAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, FiringDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RandomAnimationIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston, { Hit: { AssetId: -1 }, Direction: { AssetId: -1 }, FiringDistance: { AssetId: -1 }, BoneType: { AssetId: -1 }, ImpactType: { AssetId: -1 }, Immortal: { AssetId: -1 } } in NFS12, { Hit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitReactionWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitByAIPlayer: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowKillFromAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Direction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FiringDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BoneType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ImpactType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Immortal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomAnimationIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW1, PVZGW2, { HitReactionWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitByAIPlayer: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowKillFromAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BoneType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Hit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Direction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ImpactType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FiringDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Immortal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RandomAnimationIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW3, { Hit: { AssetId: -1 }, AllowKillFromAnimation: { AssetId: -1 }, Direction: { AssetId: -1 }, FiringDistance: { AssetId: -1 }, BoneType: { AssetId: -1 }, ImpactType: { AssetId: -1 }, Immortal: { AssetId: -1 }, RandomAnimationIndex: { AssetId: -1 } } in Venice.<br/>
		/// </remarks>
		IHitReactionComponentBinding HitReactionBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManuallyTriggeredHitReactionType: 'AntHitReactionWeaponType' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		AntHitReactionWeaponType ManuallyTriggeredHitReactionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionMachineBinding: 'HitReactionComponentMotionMachineBinding' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { HitExplosionDirectionChannel: null } in Glacier.<br/>
		/// </remarks>
		IHitReactionComponentMotionMachineBinding MotionMachineBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Settings: 'HitReactionSettings' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { TriggerOnFriendly: true, TriggerOnOwnDamage: true, TriggerOnNonFriendly: true, IgnoreShockwave: true } in Incom, Walrus.<br/>
		/// </remarks>
		IHitReactionSettings Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlayerControlledSettings: 'HitReactionSettings' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { TriggerOnFriendly: true, TriggerOnOwnDamage: true, TriggerOnNonFriendly: true, IgnoreShockwave: true } in Incom, Walrus.<br/>
		/// </remarks>
		IHitReactionSettings LocalPlayerControlledSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideSettingsForLocalPlayer: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool OverrideSettingsForLocalPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreFriendlyFire: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool IgnoreFriendlyFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinHitReactionWeight: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.4 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MinHitReactionWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinHitReactionWeightDamage: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 5.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MinHitReactionWeightDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHitReactionWeightDamage: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 50.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MaxHitReactionWeightDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
