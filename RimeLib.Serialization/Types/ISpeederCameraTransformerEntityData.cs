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
	/// SpeederCameraTransformerEntityData, declared in Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ISpeederCameraTransformerEntityData :
		ICameraTransformerEntityData
	{
		/// <remarks>
		/// FollowDistanceCurve: 'AudioCurve' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { Points: null, CurveType: 0 } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioCurve FollowDistanceCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowDistanceMaxCurve: 'AudioCurve' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { Points: null, CurveType: 0 } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioCurve FollowDistanceMaxCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowDistanceChangeSpeedCurve: 'AudioCurve' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { Points: null, CurveType: 0 } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioCurve FollowDistanceChangeSpeedCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowHeightCurve: 'AudioCurve' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { Points: null, CurveType: 0 } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioCurve FollowHeightCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowDistance: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 2.95 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float FollowDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowDistanceMax: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 10.0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float FollowDistanceMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowTargetTransform: 'LinearTransform' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ILinearTransform FollowTargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAtTargetTransform: 'LinearTransform' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ILinearTransform LookAtTargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConvergenceSpeeds: 'Vec3' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { x: 9.0, y: 3.9, z: 4.5 } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 ConvergenceSpeeds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookTargetOffset: 'Vec3' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: -0.5, z: 7.5 } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 LookTargetOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MomentumPerAxis: 'Vec3' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 MomentumPerAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DampingPerAxis: 'Vec3' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 DampingPerAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowDistanceChangeSpeed: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 30.0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float FollowDistanceChangeSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowHeight: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 1.2 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float FollowHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RefMaxSpeed: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 44.0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float RefMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookCOMWeight: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float LookCOMWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveTargetFlattening: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.6 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float MoveTargetFlattening
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookLerp: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 7.5 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float LookLerp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Momentum: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float Momentum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceUpBlendBody: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.02 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ReferenceUpBlendBody
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceUpBlendWorld: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.02 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ReferenceUpBlendWorld
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceUpBlendCamera: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.02 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ReferenceUpBlendCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedControl: 'Boolean' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool SpeedControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
