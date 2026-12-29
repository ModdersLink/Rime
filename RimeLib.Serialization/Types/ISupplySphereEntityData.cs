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
	/// SupplySphereEntityData, declared in Casablanca, Glacier, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISupplySphereEntityData :
		ISpatialEntityData,
		IExplosionPackEntityData
	{
		/// <remarks>
		/// InteractionOffset: 'Vec3' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 InteractionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconOffset: 'Vec3' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, { X: 0.0, Y: 0.0, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 IconOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupplyData: 'SupplyData' in Casablanca, Glacier, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Glacier, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { Healing: null, Ammo: null, ExclusionTimeout: 0.0, ExcludeDamagedSoldierTime: 0.0, ExcludeSuppressedSoldierTime: 0.0, DelayBetweenSupplies: 0.0, SupplySoldiers: true, SupplyVehicles: false, SupplyOnEventOnly: false, TeamSpecific: true, EnemyTeamSpecific: false, ExcludeSelf: true, ExcludeSoldiersUnderwater: true, ExcludeSoldierIfInMelee: true, TriggerEventOnSoldier: false, SupplyOnSphereQuery: true } in Casablanca, { Categories: null, _field_0x538c62a5: null, Ammo: null, Healing: null, AffectorSupplyLogic: null, LineOfSightCheckMaterial: { Packed: 0 }, ExcludeSuppressedSoldierTime: 0.0, ExclusionTimeout: 0.0, DelayBetweenSupplies: 0.0, ExcludeDamagedSoldierTime: 0.0, SupplyOnEventOnly: false, _field_0x3aec04e5: false, TeamSpecific: true, ExcludeSoldiersUnderwater: true, TriggerEventOnSoldier: false, ExcludeSoldiersInVehicle: true, EnemyTeamSpecific: false, ExcludeSelf: true } in Glacier, { Healing: null, Ammo: null, ExclusionTimeout: 0.0, SupplySoldiers: true, SupplyVehicles: false, SupplySoldiersInVehicles: false, TeamSpecific: true, ExcludeSelf: true } in Havana, { AffectorDuration: { SettingReference: { Item: null }, FallbackValue: -1.0 }, Categories: null, Healing: null, Affectors: null, Ammo: null, AffectorRadius: 4.0, ExcludeDamagedSoldierTime: 0.0, ExclusionTimeout: 0.0, DelayBetweenSupplies: 0.0, ExcludeSuppressedSoldierTime: 0.0, SupplyOnEventOnly: false, SupplyVehicles: false, TeamSpecific: true, SupplySoldiers: true, TriggerEventOnSoldier: false, ExcludeSoldiersInVehicle: true, ExcludeSelf: true, ExcludeSoldiersUnderwater: true, RemoveAffectorOnLeave: false, EnemyTeamSpecific: false, ResetCooldownOnLeave: false, ExcludeSoldierIfInMelee: true } in Kingston, { Healing: { Radius: 4.0, SupplyIncSpeed: 0.0, SupplyPointsCapacity: 0.0, SupplyPointsRefillSpeed: 0.0, InfiniteCapacity: true }, Ammo: { Radius: 4.0, SupplyIncSpeed: 0.0, SupplyPointsCapacity: 0.0, SupplyPointsRefillSpeed: 0.0, InfiniteCapacity: true }, SupplyVehicles: false, SupplySoldiers: true, TeamSpecific: true, ExcludeSelf: true } in NFS12, Venice, { Healing: null, Ammo: null, ExclusionTimeout: 0.0, SupplySoldiers: true, SupplyVehicles: false, TeamSpecific: true, ExcludeSelf: true } in PVZGW1, Whiteshark, { Healing: null, Ammo: null, ExclusionTimeout: 0.0, ExcludeDamagedSoldierTime: 0.0, ExcludeSuppressedSoldierTime: 0.0, SupplySoldiers: true, SupplyVehicles: false, TeamSpecific: true, ExcludeSelf: true, ExcludeSoldiersUnderwater: true, ExcludeSoldierIfInMelee: true, TriggerEventOnSoldier: false } in Tunguska, { Healing: null, Ammo: null, ExclusionTimeout: 0.0, ExcludeDamagedSoldierTime: 0.0, ExcludeSuppressedSoldierTime: 0.0, SupplySoldiers: true, SupplyVehicles: false, TeamSpecific: true, ExcludeSelf: true, ExcludeSoldiersUnderwater: true, ExcludeSoldierIfInMelee: true } in Warsaw.<br/>
		/// </remarks>
		ISupplyData SupplyData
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
		/// Team: 'TeamId' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		TeamId Team
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconName: 'CString' in Casablanca, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: "" in Casablanca, Kingston.<br/>
		/// </remarks>
		new string IconName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconBehavior: 'UIWorldIconBehavior' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		new IUIWorldIconBehavior? IconBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayWithinRadius: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 15.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float DisplayWithinRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		new bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckOcclusionForInteraction: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool CheckOcclusionForInteraction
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
		/// UseDisplayWithinRadius: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: true in Casablanca, Kingston.<br/>
		/// </remarks>
		bool UseDisplayWithinRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6cbd87fd: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x6cbd87fd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceUnspawnIfTargeted: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: true in Tunguska.<br/>
		/// </remarks>
		bool ForceUnspawnIfTargeted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
