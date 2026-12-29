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
	/// BFSpectatorCollidableFreeCameraData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IBFSpectatorCollidableFreeCameraData :
		ICameraData
	{
		/// <remarks>
		/// MaxBounceVelocity: 'Vec3' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { x: 100.0, y: 100.0, z: 100.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IVec3 MaxBounceVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionRadius: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.364 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float CollisionRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotateYLimit: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: -0.26 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float RotateYLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstraintDynamicFriction: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float ConstraintDynamicFriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstraintVelocityMultiplier: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float ConstraintVelocityMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAtInfo: 'BFSpectatorCameraLookAtInfo' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { MaxPitch: 80.0, MinDistanceFromTarget: 5.0, SmoothingMaxSpeed: 180.0, SmoothingEaseInTime: 0.5, SmoothingEaseOutTime: 0.5, SmoothingCatchUpSnapAngle: 1.0, SmoothingCatchUpDuration: 1.0 } in Casablanca.<br/>
		/// </remarks>
		IBFSpectatorCameraLookAtInfo LookAtInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCameraFieldOfView: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 15.0 in Casablanca.<br/>
		/// </remarks>
		float MinCameraFieldOfView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCameraFieldOfView: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 105.0 in Casablanca.<br/>
		/// </remarks>
		float MaxCameraFieldOfView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
