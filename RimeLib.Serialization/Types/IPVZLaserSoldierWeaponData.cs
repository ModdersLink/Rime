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
	/// PVZLaserSoldierWeaponData, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IPVZLaserSoldierWeaponData :
		IPVZSoldierWeaponData
	{
		/// <remarks>
		/// BeamOffset: 'Vec3' in PVZGW1.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW1.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in PVZGW1.<br/>
		/// </remarks>
		IVec3 BeamOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaserTargetInterpolationTime: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0.0 in PVZGW1.<br/>
		/// </remarks>
		float LaserTargetInterpolationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeamImpactEffect: 'EffectBlueprint' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IEffectBlueprint? BeamImpactEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientVisualProjectileSpawnBone: 'GameplayBones' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: -1 in PVZGW1.<br/>
		/// </remarks>
		GameplayBones ClientVisualProjectileSpawnBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
