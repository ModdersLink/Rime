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
	/// BFCharacterStateTriggerEntityData, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IBFCharacterStateTriggerEntityData :
		ICharacterStateTriggerEntityData
	{
		/// <remarks>
		/// DamageDirection: 'Vec3' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: -1.0, z: 0.0 } in Casablanca, Tunguska, { X: 0.0, Y: -1.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 DamageDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageOrigin: 'Vec3' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Tunguska, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 DamageOrigin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageImpactDirection: 'Vec3' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: -1.0, z: 0.0 } in Casablanca, Tunguska, { X: 0.0, Y: -1.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 DamageImpactDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 1 in Casablanca, Tunguska.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageToGive: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float DamageToGive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageDamagedMaterial: 'MaterialDecl' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Default: { Packed: 0 } in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IMaterialDecl DamageDamagedMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageCollidingMaterial: 'MaterialDecl' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Default: { Packed: 0 } in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IMaterialDecl DamageCollidingMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageShouldForce: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool DamageShouldForce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
