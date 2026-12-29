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
	/// AimingUpdateContext, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IAimingUpdateContext
	{
		/// <remarks>
		/// AimAssistUpdateContext: 'AimAssistUpdateContext' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { AimingEnvironmentTarget: { SnapCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, StickyInnerCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, StickyCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, Position: { X: 0.0, Y: 0.0, Z: 0.0 }, SnapPosition: { X: 0.0, Y: 0.0, Z: 0.0 }, Velocity: { X: 0.0, Y: 0.0, Z: 0.0 }, Id: 0, TargetOkToggleTimer: 0.0, SnapPriority: 0, IsSticky: false, IsSnap: false, VisibilityCheckCompleted: false, IsVisible: false }, AimingEnvironmentProposedTarget: { SnapCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, StickyInnerCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, StickyCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, Position: { X: 0.0, Y: 0.0, Z: 0.0 }, SnapPosition: { X: 0.0, Y: 0.0, Z: 0.0 }, Velocity: { X: 0.0, Y: 0.0, Z: 0.0 }, Id: 0, TargetOkToggleTimer: 0.0, SnapPriority: 0, IsSticky: false, IsSnap: false, VisibilityCheckCompleted: false, IsVisible: false }, AimAssistTransform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, PitchChangeAttract: 0.0, SoftZoneLambdaYawAttract: 0.0, TimeSinceMouseAimInput: 1000.0, SoftZoneLambdaSlowdown: 0.0, SoftZoneLambdaPitchAttract: 0.0, TimeSinceYawInput: 0.0, TargetDistance: 0.0, YawChangeAttract: 0.0, TimeSincePitchInput: 0.0, UseAimAssist: false, SnapZoomBreakAway: false } in Glacier.<br/>
		/// </remarks>
		IAimAssistUpdateContext AimAssistUpdateContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimerTransform: 'LinearTransform' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform AimerTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastWorldSpaceLockEfficiencyTransform: 'LinearTransform' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform LastWorldSpaceLockEfficiencyTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastHitPosition: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 LastHitPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlickLookUpdateContext: 'FlickLookUpdateContext' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Input: { X: 0.0, Y: 0.0 }, Heading: 0.0, HeadingDelta: 0.0, Magnitude: 0.0 } in Glacier.<br/>
		/// </remarks>
		IFlickLookUpdateContext FlickLookUpdateContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputAccelerationVelocity: 'Vec2' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec2 InputAccelerationVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimVelocity: 'Vec2' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec2 AimVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingInput: 'Vec2' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec2 AimingInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoilOffset: 'Vec2' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec2 RecoilOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputDirection: 'Vec2' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec2 InputDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawInternal: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float YawInternal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3d5e3a68: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint _field_0x3d5e3a68
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastTick: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint LastTick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Acceleration: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float Acceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputMagnitude: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float InputMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationTimer: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float AccelerationTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastApplyAnglesFromSimTick: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint LastApplyAnglesFromSimTick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPadGyroAimingPitch: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IsPadGyroAimingPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPadGyroAimingYaw: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IsPadGyroAimingYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPadTouchAimingPitch: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IsPadTouchAimingPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsMouseAiming: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool IsMouseAiming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPadTouchAimingYaw: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IsPadTouchAimingYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
