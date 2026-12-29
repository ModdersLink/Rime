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
	/// WeaponLagEffectForceData, declared in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark, ValueType in MOHW, NFS12, Venice, Blittable | Homogeneous | ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IWeaponLagEffectForceData
	{
		/// <remarks>
		/// OffsetForce: 'Vec3' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IVec3 OffsetForce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationForce: 'Vec3' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IVec3 RotationForce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
