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
	/// SupplySphereWeaponData, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISupplySphereWeaponData :
		IBFWeaponData,
		IWeaponData
	{
		/// <remarks>
		/// SupplyData: 'SupplyData' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { Healing: null, Ammo: null, ExclusionTimeout: 0.0, ExcludeDamagedSoldierTime: 0.0, ExcludeSuppressedSoldierTime: 0.0, DelayBetweenSupplies: 0.0, SupplySoldiers: true, SupplyVehicles: false, SupplyOnEventOnly: false, TeamSpecific: true, EnemyTeamSpecific: false, ExcludeSelf: true, ExcludeSoldiersUnderwater: true, ExcludeSoldierIfInMelee: true, TriggerEventOnSoldier: false, SupplyOnSphereQuery: true } in Casablanca, { Healing: null, Ammo: null, ExclusionTimeout: 0.0, SupplySoldiers: true, SupplyVehicles: false, TeamSpecific: true, ExcludeSelf: true } in Contact, Incom, Walrus, Whiteshark, { Categories: null, _field_0x538c62a5: null, Ammo: null, Healing: null, AffectorSupplyLogic: null, LineOfSightCheckMaterial: { Packed: 0 }, ExcludeSuppressedSoldierTime: 0.0, ExclusionTimeout: 0.0, DelayBetweenSupplies: 0.0, ExcludeDamagedSoldierTime: 0.0, SupplyOnEventOnly: false, _field_0x3aec04e5: false, TeamSpecific: true, ExcludeSoldiersUnderwater: true, TriggerEventOnSoldier: false, ExcludeSoldiersInVehicle: true, EnemyTeamSpecific: false, ExcludeSelf: true } in Glacier, { Healing: null, Ammo: null, ExclusionTimeout: 0.0, SupplySoldiers: true, SupplyVehicles: false, SupplySoldiersInVehicles: false, TeamSpecific: true, ExcludeSelf: true } in Havana, { AffectorDuration: { SettingReference: { Item: null }, FallbackValue: -1.0 }, Categories: null, Healing: null, Affectors: null, Ammo: null, AffectorRadius: 4.0, ExcludeDamagedSoldierTime: 0.0, ExclusionTimeout: 0.0, DelayBetweenSupplies: 0.0, ExcludeSuppressedSoldierTime: 0.0, SupplyOnEventOnly: false, SupplyVehicles: false, TeamSpecific: true, SupplySoldiers: true, TriggerEventOnSoldier: false, ExcludeSoldiersInVehicle: true, ExcludeSelf: true, ExcludeSoldiersUnderwater: true, RemoveAffectorOnLeave: false, EnemyTeamSpecific: false, ResetCooldownOnLeave: false, ExcludeSoldierIfInMelee: true } in Kingston, { Healing: { Radius: 4.0, SupplyIncSpeed: 0.0, SupplyPointsCapacity: 0.0, SupplyPointsRefillSpeed: 0.0, InfiniteCapacity: true }, Ammo: { Radius: 4.0, SupplyIncSpeed: 0.0, SupplyPointsCapacity: 0.0, SupplyPointsRefillSpeed: 0.0, InfiniteCapacity: true }, SupplyVehicles: false, SupplySoldiers: true, TeamSpecific: true, ExcludeSelf: true } in NFS12, Venice, { Healing: null, Ammo: null, ExclusionTimeout: 0.0, ExcludeDamagedSoldierTime: 0.0, ExcludeSuppressedSoldierTime: 0.0, SupplySoldiers: true, SupplyVehicles: false, TeamSpecific: true, ExcludeSelf: true, ExcludeSoldiersUnderwater: true, ExcludeSoldierIfInMelee: true, TriggerEventOnSoldier: false } in Tunguska, { Healing: null, Ammo: null, ExclusionTimeout: 0.0, ExcludeDamagedSoldierTime: 0.0, ExcludeSuppressedSoldierTime: 0.0, SupplySoldiers: true, SupplyVehicles: false, TeamSpecific: true, ExcludeSelf: true, ExcludeSoldiersUnderwater: true, ExcludeSoldierIfInMelee: true } in Warsaw.<br/>
		/// </remarks>
		ISupplyData SupplyData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileOffsetsByPose: 'SupplySphereProjectileOffsetByPose[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<ISupplySphereProjectileOffsetByPose> ProjectileOffsetsByPose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
