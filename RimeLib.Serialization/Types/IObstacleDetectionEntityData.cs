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
	/// ObstacleDetectionEntityData, declared in Casablanca, Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IObstacleDetectionEntityData :
		IEntityData
	{
		/// <remarks>
		/// MaxYawSpeed: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 3.14 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float MaxYawSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Tunguska.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslationOffset: 'Vec3' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IVec3 TranslationOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HalfExtents: 'Vec3' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IVec3 HalfExtents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxJumpHeight: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 2.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float MaxJumpHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ToggleSprintThreshold: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 0.2 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float ToggleSprintThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpCooldown: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 2.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float JumpCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinJumpVelocity: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 7.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float MinJumpVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinMediumJumpVelocity: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 18.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float MinMediumJumpVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinHighJumpVelocity: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 25.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float MinHighJumpVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighJumpHeight: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 1.7 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float HighJumpHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MediumJumpHeight: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 1.2 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float MediumJumpHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowJumpHeight: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 0.7 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float LowJumpHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinJumpHeight: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 0.2 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float MinJumpHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RejectWaterDepth: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 1.2 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float RejectWaterDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionLayer: 'RigidBodyCollisionLayer' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		RigidBodyCollisionLayer CollisionLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleInput: 'Int32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: -1341426433 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		int ThrottleInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrakeInput: 'Int32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: -1341426433 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		int BrakeInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrakeInAirInput: 'Int32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: -1341426433 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		int BrakeInAirInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteerInput: 'Int32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: -1341426433 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		int SteerInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpInput: 'Int32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: -1341426433 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		int JumpInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintInput: 'Int32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: -1341426433 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		int SprintInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveSprint: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool RemoveSprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowJumping: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool AllowJumping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreateAvoidanceForOtherDetectors: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool CreateAvoidanceForOtherDetectors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ToggleSprint: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool ToggleSprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrueToggleSprint: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool TrueToggleSprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
