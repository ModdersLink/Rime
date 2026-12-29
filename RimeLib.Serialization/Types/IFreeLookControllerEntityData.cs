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
	/// FreeLookControllerEntityData, declared in Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IFreeLookControllerEntityData :
		ICinebotControllerEntityData
	{
		/// <remarks>
		/// CollisionArm: 'CinebotSprungArmData' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Minimum: 0.01, Maximum: 1.0, SoftZone: 1.0, HardZone: 0.0, PushSpring: 30.0, PushDamper: 1.0, PushTimer: 1.0, ReturnSpring: 30.0, ReturnDamper: 1.0, ReturnTimer: 1.0 } in Genesis, Jupiter, { ReturnTimer: 1.0, HardZone: 0.0, ReturnDamper: 1.0, SoftZone: 1.0, PushTimer: 1.0, PushDamper: 1.0, Maximum: 1.0, PushSpring: 30.0, ReturnSpring: 30.0, Minimum: 0.01 } in Roboto.<br/>
		/// </remarks>
		ICinebotSprungArmData CollisionArm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SplineTension: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.8 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float SplineTension
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookResetTime: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 3.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookResetTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecenterTime: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float RecenterTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorTransform: 'LinearTransform' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		ILinearTransform AnchorTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorVelocity: 'Vec3' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 AnchorVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadingInput: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float HeadingInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadingDeadZone: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.1 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float HeadingDeadZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingAcceleration: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 30.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookHeadingAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingDeceleration: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 45.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookHeadingDeceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingMaxSpeed: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 5.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookHeadingMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingAutoSteerFadeIn: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookHeadingAutoSteerFadeIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingAutoSteerMinSpeed: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookHeadingAutoSteerMinSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingAutoSteerMaxSpeed: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 5.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookHeadingAutoSteerMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingAutoSteerFactor: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookHeadingAutoSteerFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingDeltaSlop: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 12.5 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookHeadingDeltaSlop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingDeltaSlopTime: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.5 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookHeadingDeltaSlopTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LerpInput: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float LerpInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LerpDeadZone: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.2 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float LerpDeadZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LerpFallOff: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.1 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float LerpFallOff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LerpRecenterFallOff: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.1 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float LerpRecenterFallOff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LerpCenterPosition: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.5 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float LerpCenterPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookLerpAcceleration: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.25 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookLerpAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookLerpDeceleration: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.25 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookLerpDeceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookLerpMaxSpeed: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.03 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookLerpMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookLerpResetAcceleration: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.3 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookLerpResetAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookLerpResetMaxSpeed: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.2 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FreeLookLerpResetMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionBuffer: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float CollisionBuffer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionBufferSpring: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float CollisionBufferSpring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionBufferDamper: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 10.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float CollisionBufferDamper
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFreeLookControls: 'Boolean' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: true in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		bool EnableFreeLookControls
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideCenterPosition: 'Boolean' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: false in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		bool OverrideCenterPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionEnabled: 'Boolean' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: true in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		bool CollisionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
