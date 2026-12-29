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
	/// DealDamageEntityData, declared in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IDealDamageEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageOrigin: 'Vec3' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Tunguska, Walrus, Whiteshark, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 DamageOrigin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageGiver: 'QueryEntityResult' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Glacier, Kingston, Tunguska, Whiteshark.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Casablanca, Incom, Walrus, { QueryEntityResultUniquID: 0, unused: 0 } in Glacier, Kingston, { PointerCastToInt: 0 } in Tunguska, Whiteshark.<br/>
		/// </remarks>
		IQueryEntityResult DamageGiver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntitiesToDamage: 'QueryEntityResult' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Glacier, Kingston, Tunguska, Whiteshark.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Casablanca, Incom, Walrus, { QueryEntityResultUniquID: 0, unused: 0 } in Glacier, Kingston, { PointerCastToInt: 0 } in Tunguska, Whiteshark.<br/>
		/// </remarks>
		IQueryEntityResult EntitiesToDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DealDamageData: 'DealDamageEntityParameters' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { ImpulseMagnitude: 0.0, Damage: 0.0, HitReactionWeaponType: 2, MaterialPair: { Packed: 0 }, UnlockAsset: null, DealBulletDamage: true } in Casablanca, { UnlockAsset: null, MaterialPair: { Packed: 0 }, ImpulseMagnitude: 0.0, Damage: 0.0, HitReactionWeaponType: 2, _field_0x5c548a47: true, UsePerTeamDamageMultipliers: true, ApplyArmorDamage: true, DealBulletDamage: true, UseMaterialDamageCalculation: true } in Glacier, { UnlockAsset: null, ImpulseMagnitude: 0.0, Damage: 0.0, MaterialPair: { Packed: 0 } } in Incom, Walrus, { UnlockAsset: null, ImpulseMagnitude: 0.0, MaterialPair: { Packed: 0 }, HitReactionWeaponType: 2, Damage: 0.0, UsePerTeamDamageMultipliers: true, DealBulletDamage: true, UseMaterialDamageCalculation: true } in Kingston, { ImpulseMagnitude: 0.0, Damage: 0.0, MaterialPair: { Packed: 0 }, UnlockAsset: null, DealBulletDamage: true } in Tunguska, { ImpulseMagnitude: 0.0, Damage: 0.0, MaterialPair: { Packed: 0 }, UnlockAsset: null } in Whiteshark.<br/>
		/// </remarks>
		IDealDamageEntityParameters DealDamageData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DealDamageDataList: 'DealDamageEntityParameters[]' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IDealDamageEntityParameters> DealDamageDataList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DealDamageDataIndex: 'Int32' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: -1 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		int DealDamageDataIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
