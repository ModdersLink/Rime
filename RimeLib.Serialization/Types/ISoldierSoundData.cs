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
	/// SoldierSoundData, declared in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoldierSoundData :
		ICharacterSoundData,
		IDataContainer
	{
		/// <summary>
		/// The type of SoldierSoundData.Death, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union DeathUnion(ISoundAsset?, IDataContainer?);

		/// <summary>
		/// The type of SoldierSoundData.BulletImpact, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union BulletImpactUnion(ISoundAsset?, IDataContainer?);

		/// <summary>
		/// The type of SoldierSoundData.Healing, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union HealingUnion(ISoundAsset?, IDataContainer?);

		/// <summary>
		/// The type of SoldierSoundData.BreathControl, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union BreathControlUnion(ISoundAsset?, IDataContainer?);

		/// <summary>
		/// The type of SoldierSoundData.HitIndicator, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union HitIndicatorUnion(ISoundAsset?, IDataContainer?);

		/// <summary>
		/// The type of SoldierSoundData.PickupKit, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union PickupKitUnion(ISoundAsset?, IDataContainer?);

		/// <summary>
		/// The type of SoldierSoundData.PickupAmmo, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Contact, Havana, Incom, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union PickupAmmoUnion(ISoundAsset?, IDataContainer?);

		/// <summary>
		/// The type of SoldierSoundData.Movement, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ISoundAsset?: 'SoundAsset' from NFS12, Venice.<br/>
		/// </remarks>
		public union MovementUnion(IDataContainer?, ISoundAsset?);

		/// <remarks>
		/// Death: 'SoundAsset' in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		DeathUnion Death
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BulletImpact: 'SoundAsset' in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		BulletImpactUnion BulletImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Healing: 'SoundAsset' in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		HealingUnion Healing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BreathControl: 'SoundAsset' in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		BreathControlUnion BreathControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitIndicator: 'SoundAsset' in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		HitIndicatorUnion HitIndicator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PickupKit: 'SoundAsset' in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		PickupKitUnion PickupKit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PickupAmmo: 'SoundAsset' in Contact, Havana, Incom, PVZGW1, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, Havana, Incom, MOHW, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		PickupAmmoUnion PickupAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintTimeForRecovery: 'Float32' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 5.0 in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SprintTimeForRecovery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementThreshold: 'Float32' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.1 in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MovementThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinHealSoundTime: 'Float32' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.5 in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MinHealSoundTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeartBeatHighHealth: 'HealthEffect' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IHealthEffect HeartBeatHighHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeartBeatMedHealth: 'HealthEffect' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IHealthEffect HeartBeatMedHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeartBeatLowHealth: 'HealthEffect' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IHealthEffect HeartBeatLowHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeartBeatBrown: 'HealthEffect' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IHealthEffect HeartBeatBrown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BreathLowHealth: 'HealthEffect' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IHealthEffect BreathLowHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BreathLowHealthEnd: 'HealthEffect' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IHealthEffect BreathLowHealthEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GruntHitReactionHealthy: 'HealthEffect' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IHealthEffect GruntHitReactionHealthy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GruntHitReactionInjured: 'HealthEffect' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IHealthEffect GruntHitReactionInjured
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeathBreath: 'HealthEffect' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IHealthEffect DeathBreath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintBreath: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? SprintBreath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintBreathOut: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? SprintBreathOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpairedHearing: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? ImpairedHearing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Movement: 'DataContainer' in MOHW, 'SoundAsset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		new MovementUnion Movement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeImpact: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? MeleeImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GiveAmmo: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? GiveAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallDamageSound: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? FallDamageSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallDeathSound: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? FallDeathSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintTimeBreathIn: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float SprintTimeBreathIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinGiveAmmoSoundTime: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float MinGiveAmmoSoundTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludedWeaponsForPlayerWeaponFireEvents: 'Int32[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<int> ExcludedWeaponsForPlayerWeaponFireEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedBreathControl: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? AdvancedBreathControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosionImpact: 'SoundAsset' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		ISoundAsset? ExplosionImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmackableImpact: 'SoundAsset' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		ISoundAsset? SmackableImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
