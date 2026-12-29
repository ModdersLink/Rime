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
	/// SoldierFlyingComponentData, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface ISoldierFlyingComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// CameraOffset: 'Vec3' in PVZGW1.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW1.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in PVZGW1.<br/>
		/// </remarks>
		IVec3 CameraOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingConstraints: 'AimingConstraintsData' in PVZGW1.<br/>
		/// Flags: Blittable in PVZGW1.<br/>
		/// Default: { MinYaw: -180.0, MaxYaw: 180.0, MinPitch: -45.0, MaxPitch: 45.0 } in PVZGW1.<br/>
		/// </remarks>
		IAimingConstraintsData AimingConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LandingImpactExplosion: 'ExplosionEntityData' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IExplosionEntityData? LandingImpactExplosion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
