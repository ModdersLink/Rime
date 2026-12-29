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
	/// AimAssistUpdateContext, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IAimAssistUpdateContext
	{
		/// <remarks>
		/// AimingEnvironmentTarget: 'AimingEnvironmentTarget' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { SnapCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, StickyInnerCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, StickyCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, Position: { X: 0.0, Y: 0.0, Z: 0.0 }, SnapPosition: { X: 0.0, Y: 0.0, Z: 0.0 }, Velocity: { X: 0.0, Y: 0.0, Z: 0.0 }, Id: 0, TargetOkToggleTimer: 0.0, SnapPriority: 0, IsSticky: false, IsSnap: false, VisibilityCheckCompleted: false, IsVisible: false } in Glacier.<br/>
		/// </remarks>
		IAimingEnvironmentTarget AimingEnvironmentTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingEnvironmentProposedTarget: 'AimingEnvironmentTarget' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { SnapCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, StickyInnerCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, StickyCapsule: { Pos: { X: 0.0, Y: 0.0, Z: 0.0 }, Axis: { X: 0.0, Y: 0.0, Z: 0.0 }, Radius: 0.0 }, Position: { X: 0.0, Y: 0.0, Z: 0.0 }, SnapPosition: { X: 0.0, Y: 0.0, Z: 0.0 }, Velocity: { X: 0.0, Y: 0.0, Z: 0.0 }, Id: 0, TargetOkToggleTimer: 0.0, SnapPriority: 0, IsSticky: false, IsSnap: false, VisibilityCheckCompleted: false, IsVisible: false } in Glacier.<br/>
		/// </remarks>
		IAimingEnvironmentTarget AimingEnvironmentProposedTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssistTransform: 'LinearTransform' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform AimAssistTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchChangeAttract: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float PitchChangeAttract
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftZoneLambdaYawAttract: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float SoftZoneLambdaYawAttract
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeSinceMouseAimInput: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1000.0 in Glacier.<br/>
		/// </remarks>
		float TimeSinceMouseAimInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftZoneLambdaSlowdown: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float SoftZoneLambdaSlowdown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftZoneLambdaPitchAttract: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float SoftZoneLambdaPitchAttract
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeSinceYawInput: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float TimeSinceYawInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetDistance: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float TargetDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawChangeAttract: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float YawChangeAttract
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeSincePitchInput: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float TimeSincePitchInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAimAssist: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UseAimAssist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapZoomBreakAway: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool SnapZoomBreakAway
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
