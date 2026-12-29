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
	/// WeaponLagSpringEffectData, declared in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponLagSpringEffectData :
		IDataContainer
	{
		/// <remarks>
		/// OffsetSprings: 'WeaponLagEffectSpringVector' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark, none in MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { SpringX: { Constant: 50.0, Damping: 0.1 }, SpringY: { Constant: 50.0, Damping: 0.1 }, SpringZ: { Constant: 50.0, Damping: 0.1 } } in Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IWeaponLagEffectSpringVector OffsetSprings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpForces: 'WeaponLagEffectForceData' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark, none in MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { OffsetForce: { x: 0.0, y: 0.0, z: 0.0 }, RotationForce: { x: 0.0, y: 0.0, z: 0.0 } } in Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IWeaponLagEffectForceData JumpForces
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LandForces: 'WeaponLagEffectForceData' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark, none in MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { OffsetForce: { x: 0.0, y: 0.0, z: 0.0 }, RotationForce: { x: 0.0, y: 0.0, z: 0.0 } } in Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IWeaponLagEffectForceData LandForces
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseUpForces: 'WeaponLagEffectForceData' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark, none in MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { OffsetForce: { x: 0.0, y: 0.0, z: 0.0 }, RotationForce: { x: 0.0, y: 0.0, z: 0.0 } } in Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IWeaponLagEffectForceData PoseUpForces
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseDownForces: 'WeaponLagEffectForceData' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark, none in MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { OffsetForce: { x: 0.0, y: 0.0, z: 0.0 }, RotationForce: { x: 0.0, y: 0.0, z: 0.0 } } in Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IWeaponLagEffectForceData PoseDownForces
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationSprings: 'WeaponLagEffectSpringVector' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark, none in MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { SpringX: { Constant: 50.0, Damping: 0.1 }, SpringY: { Constant: 50.0, Damping: 0.1 }, SpringZ: { Constant: 50.0, Damping: 0.1 } } in Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IWeaponLagEffectSpringVector RotationSprings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomForceModifier: 'Float32' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ZoomForceModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
