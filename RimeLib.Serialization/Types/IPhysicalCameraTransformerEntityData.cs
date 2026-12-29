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
	/// PhysicalCameraTransformerEntityData, declared in Casablanca, Incom, Kingston, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IPhysicalCameraTransformerEntityData :
		ICameraTransformerEntityData
	{
		/// <summary>
		/// The type of PhysicalCameraTransformerEntityData.FollowDistanceCurve, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioCurve: 'AudioCurve' from Casablanca, Incom, Tunguska, Walrus.<br/>
		/// IFloatCurve?: 'FloatCurve' from Kingston.<br/>
		/// </remarks>
		public union FollowDistanceCurveUnion(IAudioCurve, IFloatCurve?);

		/// <summary>
		/// The type of PhysicalCameraTransformerEntityData.FollowDistanceMaxCurve, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioCurve: 'AudioCurve' from Casablanca, Incom, Tunguska, Walrus.<br/>
		/// IFloatCurve?: 'FloatCurve' from Kingston.<br/>
		/// </remarks>
		public union FollowDistanceMaxCurveUnion(IAudioCurve, IFloatCurve?);

		/// <summary>
		/// The type of PhysicalCameraTransformerEntityData.FollowDistanceChangeSpeedCurve, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioCurve: 'AudioCurve' from Casablanca, Incom, Tunguska, Walrus.<br/>
		/// IFloatCurve?: 'FloatCurve' from Kingston.<br/>
		/// </remarks>
		public union FollowDistanceChangeSpeedCurveUnion(IAudioCurve, IFloatCurve?);

		/// <summary>
		/// The type of PhysicalCameraTransformerEntityData.FollowHeightCurve, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioCurve: 'AudioCurve' from Casablanca, Incom, Tunguska, Walrus.<br/>
		/// IFloatCurve?: 'FloatCurve' from Kingston.<br/>
		/// </remarks>
		public union FollowHeightCurveUnion(IAudioCurve, IFloatCurve?);

		/// <summary>
		/// The type of PhysicalCameraTransformerEntityData.ImpactForceToHeightMultiplierCurve, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioCurve: 'AudioCurve' from Casablanca, Incom, Tunguska, Walrus.<br/>
		/// IFloatCurve?: 'FloatCurve' from Kingston.<br/>
		/// </remarks>
		public union ImpactForceToHeightMultiplierCurveUnion(IAudioCurve, IFloatCurve?);

		/// <summary>
		/// The type of PhysicalCameraTransformerEntityData.AngleToLookCOMWeightCurve, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioCurve: 'AudioCurve' from Casablanca, Incom, Tunguska, Walrus.<br/>
		/// IFloatCurve?: 'FloatCurve' from Kingston.<br/>
		/// </remarks>
		public union AngleToLookCOMWeightCurveUnion(IAudioCurve, IFloatCurve?);

		/// <summary>
		/// The type of PhysicalCameraTransformerEntityData.CameraLookForward, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Tunguska.<br/>
		/// EntryInputAction: 'EntryInputAction' from Kingston.<br/>
		/// </remarks>
		public union CameraLookForwardUnion(int, EntryInputAction);

		/// <summary>
		/// The type of PhysicalCameraTransformerEntityData.CameraLookSide, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Tunguska.<br/>
		/// EntryInputAction: 'EntryInputAction' from Kingston.<br/>
		/// </remarks>
		public union CameraLookSideUnion(int, EntryInputAction);

		/// <summary>
		/// The type of PhysicalCameraTransformerEntityData.CameraLookDelta, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Tunguska.<br/>
		/// EntryInputAction: 'EntryInputAction' from Kingston.<br/>
		/// </remarks>
		public union CameraLookDeltaUnion(int, EntryInputAction);

		/// <summary>
		/// The type of PhysicalCameraTransformerEntityData.CameraLookBack, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Tunguska.<br/>
		/// EntryInputAction: 'EntryInputAction' from Kingston.<br/>
		/// </remarks>
		public union CameraLookBackUnion(int, EntryInputAction);

		/// <remarks>
		/// FollowDistance: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 2.95 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float FollowDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowDistanceMin: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 2.95 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float FollowDistanceMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowDistanceMax: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float FollowDistanceMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAroundPivotTransform: 'LinearTransform' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Incom, Tunguska, Walrus, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Kingston.<br/>
		/// </remarks>
		ILinearTransform LookAroundPivotTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowTargetTransform: 'LinearTransform' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Incom, Tunguska, Walrus, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Kingston.<br/>
		/// </remarks>
		ILinearTransform FollowTargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAtTargetTransform: 'LinearTransform' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Incom, Tunguska, Walrus, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Kingston.<br/>
		/// </remarks>
		ILinearTransform LookAtTargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConvergenceSpeeds: 'Vec3' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { x: 9.0, y: 3.9, z: 4.5 } in Casablanca, Incom, Tunguska, Walrus, { X: 9.0, Y: 3.9, Z: 4.5 } in Kingston.<br/>
		/// </remarks>
		IVec3 ConvergenceSpeeds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MomentumPerAxis: 'Vec3' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Tunguska, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 MomentumPerAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DampingPerAxis: 'Vec3' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Tunguska, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 DampingPerAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LandingConvergenceSpeeds: 'Vec3' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { x: 0.35, y: 0.2, z: 0.95 } in Casablanca, Incom, Tunguska, Walrus, { X: 0.35, Y: 0.2, Z: 0.95 } in Kingston.<br/>
		/// </remarks>
		IVec3 LandingConvergenceSpeeds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LandingMomentumPerAxis: 'Vec3' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { x: 0.6, y: 0.25, z: 0.925 } in Casablanca, Incom, Tunguska, Walrus, { X: 0.6, Y: 0.25, Z: 0.925 } in Kingston.<br/>
		/// </remarks>
		IVec3 LandingMomentumPerAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LandingDampingPerAxis: 'Vec3' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { x: 5.0, y: 5.0, z: 5.0 } in Casablanca, Incom, Tunguska, Walrus, { X: 5.0, Y: 5.0, Z: 5.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 LandingDampingPerAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookTargetOffset: 'Vec3' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { x: 0.0, y: -0.5, z: 7.5 } in Casablanca, Incom, Tunguska, Walrus, { X: 0.0, Y: -0.5, Z: 7.5 } in Kingston.<br/>
		/// </remarks>
		IVec3 LookTargetOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowDistanceChangeSpeed: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 30.0 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float FollowDistanceChangeSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowHeight: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 1.2 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float FollowHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RefMaxSpeed: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 44.0 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float RefMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowDistanceCurve: 'AudioCurve' in Casablanca, Incom, Tunguska, Walrus, 'FloatCurve' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { Points: null, CurveType: 0 } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		FollowDistanceCurveUnion FollowDistanceCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowDistanceMaxCurve: 'AudioCurve' in Casablanca, Incom, Tunguska, Walrus, 'FloatCurve' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { Points: null, CurveType: 0 } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		FollowDistanceMaxCurveUnion FollowDistanceMaxCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowDistanceChangeSpeedCurve: 'AudioCurve' in Casablanca, Incom, Tunguska, Walrus, 'FloatCurve' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { Points: null, CurveType: 0 } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		FollowDistanceChangeSpeedCurveUnion FollowDistanceChangeSpeedCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowHeightCurve: 'AudioCurve' in Casablanca, Incom, Tunguska, Walrus, 'FloatCurve' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { Points: null, CurveType: 0 } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		FollowHeightCurveUnion FollowHeightCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceUpBlendBody: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.02 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float ReferenceUpBlendBody
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceUpBlendWorld: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.02 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float ReferenceUpBlendWorld
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceUpBlendCamera: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.02 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float ReferenceUpBlendCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartReversingSpeedThreshold: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.1 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float StartReversingSpeedThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLandingIntensityThreshold: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float MaxLandingIntensityThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinLandingIntensityThreshold: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 2.0 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float MinLandingIntensityThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LandingParamsDuration: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.35 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float LandingParamsDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactForceToHeightMultiplierCurve: 'AudioCurve' in Casablanca, Incom, Tunguska, Walrus, 'FloatCurve' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { Points: null, CurveType: 0 } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		ImpactForceToHeightMultiplierCurveUnion ImpactForceToHeightMultiplierCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InAirLookCOMWeight: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float InAirLookCOMWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VelocityBasedLookAtMinSpeed: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float VelocityBasedLookAtMinSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VelocityBasedLookAtMaxSpeed: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 45.0 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float VelocityBasedLookAtMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAtBlendBetweenDirectionAndVelocity: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float LookAtBlendBetweenDirectionAndVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookCOMWeight: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float LookCOMWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveTargetFlattening: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.6 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float MoveTargetFlattening
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookLerp: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 7.5 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float LookLerp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngleToLookCOMWeightCurve: 'AudioCurve' in Casablanca, Incom, Tunguska, Walrus, 'FloatCurve' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: { Points: null, CurveType: 0 } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		AngleToLookCOMWeightCurveUnion AngleToLookCOMWeightCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PillMinimumCollisionRadius: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float PillMinimumCollisionRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PillMaximumCollisionRadius: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float PillMaximumCollisionRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PillMinimumCollisionLenght: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.3 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float PillMinimumCollisionLenght
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWorldUpForLookAround: 'Float32' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float UseWorldUpForLookAround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookaroundRawInputYaw: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float LookaroundRawInputYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookaroundRawInputPitch: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float LookaroundRawInputPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraLookForward: 'Int32' in Casablanca, Tunguska, 'EntryInputAction' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: -754024050 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		CameraLookForwardUnion CameraLookForward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraLookSide: 'Int32' in Casablanca, Tunguska, 'EntryInputAction' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 1018573301 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		CameraLookSideUnion CameraLookSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraLookDelta: 'Int32' in Casablanca, Tunguska, 'EntryInputAction' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: -1498592706 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		CameraLookDeltaUnion CameraLookDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraLookBack: 'Int32' in Casablanca, Tunguska, 'EntryInputAction' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 1018302687 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		CameraLookBackUnion CameraLookBack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedControl: 'Boolean' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		bool SpeedControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableInAirLandingLogic: 'Boolean' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		bool EnableInAirLandingLogic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamsOverride: 'Boolean' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		bool ParamsOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAngleToLookCOMWeightCurve: 'Boolean' in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		bool UseAngleToLookCOMWeightCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLookaroundRawInputYaw: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool UseLookaroundRawInputYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLookaroundRawInputPitch: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool UseLookaroundRawInputPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputCameraLookForward: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float InputCameraLookForward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputCameraLookSide: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float InputCameraLookSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputCameraLookDelta: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float InputCameraLookDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputCameraLookBack: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool InputCameraLookBack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputCurves: 'InputCurveData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IInputCurveData?> InputCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPitchAngle: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 35.0 in Kingston.<br/>
		/// </remarks>
		float MaxPitchAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraLookPitchDelta: 'EntryInputAction' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1341426433 in Kingston.<br/>
		/// </remarks>
		EntryInputAction CameraLookPitchDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb318b618: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Kingston.<br/>
		/// </remarks>
		float _field_0xb318b618
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAroundSpeedScale: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Kingston.<br/>
		/// </remarks>
		float LookAroundSpeedScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetCamera: 'EntryInputAction' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1341426433 in Kingston.<br/>
		/// </remarks>
		EntryInputAction ResetCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookaroundLerpSpeed: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 5.0 in Kingston.<br/>
		/// </remarks>
		float LookaroundLerpSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformSpace: 'PhysicalCameraTransformerTransformSpace' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		PhysicalCameraTransformerTransformSpace TransformSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinPitchAngle: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -35.0 in Kingston.<br/>
		/// </remarks>
		float MinPitchAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAroundSpeedCap: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 360.0 in Kingston.<br/>
		/// </remarks>
		float LookAroundSpeedCap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
