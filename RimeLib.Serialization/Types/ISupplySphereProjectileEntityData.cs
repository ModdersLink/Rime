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
	/// SupplySphereProjectileEntityData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISupplySphereProjectileEntityData :
		IExplosionPackEntityData
	{
		/// <remarks>
		/// SupplyData: 'SupplyData' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// Default: { Healing: null, Ammo: null, ExclusionTimeout: 0.0, ExcludeDamagedSoldierTime: 0.0, ExcludeSuppressedSoldierTime: 0.0, DelayBetweenSupplies: 0.0, SupplySoldiers: true, SupplyVehicles: false, SupplyOnEventOnly: false, TeamSpecific: true, EnemyTeamSpecific: false, ExcludeSelf: true, ExcludeSoldiersUnderwater: true, ExcludeSoldierIfInMelee: true, TriggerEventOnSoldier: false, SupplyOnSphereQuery: true } in Casablanca, { Categories: null, _field_0x538c62a5: null, Ammo: null, Healing: null, AffectorSupplyLogic: null, LineOfSightCheckMaterial: { Packed: 0 }, ExcludeSuppressedSoldierTime: 0.0, ExclusionTimeout: 0.0, DelayBetweenSupplies: 0.0, ExcludeDamagedSoldierTime: 0.0, SupplyOnEventOnly: false, _field_0x3aec04e5: false, TeamSpecific: true, ExcludeSoldiersUnderwater: true, TriggerEventOnSoldier: false, ExcludeSoldiersInVehicle: true, EnemyTeamSpecific: false, ExcludeSelf: true } in Glacier, { AffectorDuration: { SettingReference: { Item: null }, FallbackValue: -1.0 }, Categories: null, Healing: null, Affectors: null, Ammo: null, AffectorRadius: 4.0, ExcludeDamagedSoldierTime: 0.0, ExclusionTimeout: 0.0, DelayBetweenSupplies: 0.0, ExcludeSuppressedSoldierTime: 0.0, SupplyOnEventOnly: false, SupplyVehicles: false, TeamSpecific: true, SupplySoldiers: true, TriggerEventOnSoldier: false, ExcludeSoldiersInVehicle: true, ExcludeSelf: true, ExcludeSoldiersUnderwater: true, RemoveAffectorOnLeave: false, EnemyTeamSpecific: false, ResetCooldownOnLeave: false, ExcludeSoldierIfInMelee: true } in Kingston.<br/>
		/// </remarks>
		ISupplyData SupplyData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealInstantRefillOverride: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float HealInstantRefillOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealSupplyPointsCapacityOverride: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float HealSupplyPointsCapacityOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoInstantRefillOverride: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float AmmoInstantRefillOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoSupplyPointsCapacityOverride: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float AmmoSupplyPointsCapacityOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayBetweenSuppliesOverride: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float DelayBetweenSuppliesOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceUnspawnIfTargeted: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool ForceUnspawnIfTargeted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyRenderForTeamAllowedToInteract: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool OnlyRenderForTeamAllowedToInteract
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAmmo: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool IsAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsHealth: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool IsHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerOnInteractPerPlayer: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool TriggerOnInteractPerPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupplySphereProjectileEntityDataAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt SupplySphereProjectileEntityDataAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
