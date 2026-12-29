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
	/// SupplySphereComponentData, declared in Casablanca, Glacier, Havana, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ISupplySphereComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <remarks>
		/// SupplyingPlayer: 'QueryEntityResult' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Casablanca.<br/>
		/// </remarks>
		IQueryEntityResult SupplyingPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupplyData: 'SupplyData' in Casablanca, Glacier, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, Glacier, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: { Healing: null, Ammo: null, ExclusionTimeout: 0.0, ExcludeDamagedSoldierTime: 0.0, ExcludeSuppressedSoldierTime: 0.0, DelayBetweenSupplies: 0.0, SupplySoldiers: true, SupplyVehicles: false, SupplyOnEventOnly: false, TeamSpecific: true, EnemyTeamSpecific: false, ExcludeSelf: true, ExcludeSoldiersUnderwater: true, ExcludeSoldierIfInMelee: true, TriggerEventOnSoldier: false, SupplyOnSphereQuery: true } in Casablanca, { Categories: null, _field_0x538c62a5: null, Ammo: null, Healing: null, AffectorSupplyLogic: null, LineOfSightCheckMaterial: { Packed: 0 }, ExcludeSuppressedSoldierTime: 0.0, ExclusionTimeout: 0.0, DelayBetweenSupplies: 0.0, ExcludeDamagedSoldierTime: 0.0, SupplyOnEventOnly: false, _field_0x3aec04e5: false, TeamSpecific: true, ExcludeSoldiersUnderwater: true, TriggerEventOnSoldier: false, ExcludeSoldiersInVehicle: true, EnemyTeamSpecific: false, ExcludeSelf: true } in Glacier, { Healing: null, Ammo: null, ExclusionTimeout: 0.0, SupplySoldiers: true, SupplyVehicles: false, SupplySoldiersInVehicles: false, TeamSpecific: true, ExcludeSelf: true } in Havana, { Healing: null, Ammo: null, ExclusionTimeout: 0.0, SupplySoldiers: true, SupplyVehicles: false, TeamSpecific: true, ExcludeSelf: true } in PVZGW1, { Healing: null, Ammo: null, ExclusionTimeout: 0.0, ExcludeDamagedSoldierTime: 0.0, ExcludeSuppressedSoldierTime: 0.0, SupplySoldiers: true, SupplyVehicles: false, TeamSpecific: true, ExcludeSelf: true, ExcludeSoldiersUnderwater: true, ExcludeSoldierIfInMelee: true, TriggerEventOnSoldier: false } in Tunguska, { Healing: { Radius: 4.0, SupplyIncSpeed: 0.0, SupplyPointsCapacity: 0.0, SupplyPointsRefillSpeed: 0.0, InfiniteCapacity: true }, Ammo: { Radius: 4.0, SupplyIncSpeed: 0.0, SupplyPointsCapacity: 0.0, SupplyPointsRefillSpeed: 0.0, InfiniteCapacity: true }, SupplyVehicles: false, SupplySoldiers: true, TeamSpecific: true, ExcludeSelf: true } in Venice, { Healing: null, Ammo: null, ExclusionTimeout: 0.0, ExcludeDamagedSoldierTime: 0.0, ExcludeSuppressedSoldierTime: 0.0, SupplySoldiers: true, SupplyVehicles: false, TeamSpecific: true, ExcludeSelf: true, ExcludeSoldiersUnderwater: true, ExcludeSoldierIfInMelee: true } in Warsaw.<br/>
		/// </remarks>
		ISupplyData SupplyData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockAsset: 'UnlockAssetBase' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IUnlockAssetBase? UnlockAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayBetweenSuppliesOverride: 'Float32' in Casablanca, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Glacier.<br/>
		/// </remarks>
		float DelayBetweenSuppliesOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Glacier, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionOffset: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 InteractionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsHealth: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IsHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAmmo: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IsAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
