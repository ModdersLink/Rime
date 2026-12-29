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
	/// SpaceTravelComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISpaceTravelComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// CurrentTier1Transform: 'LinearTransform' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Contact.<br/>
		/// </remarks>
		ILinearTransform CurrentTier1Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TravelAccelerationCurve: 'AudioCurve' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Points: null, CurveType: 0 } in Contact.<br/>
		/// </remarks>
		IAudioCurve TravelAccelerationCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TravelDecelerationCurve: 'AudioCurve' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Points: null, CurveType: 0 } in Contact.<br/>
		/// </remarks>
		IAudioCurve TravelDecelerationCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TravelMaxSpeed: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 100.0 in Contact.<br/>
		/// </remarks>
		float TravelMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TravelMaxAccel: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 40.0 in Contact.<br/>
		/// </remarks>
		float TravelMaxAccel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TravelDelay: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float TravelDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecelerationSpeedThreshold: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.5 in Contact.<br/>
		/// </remarks>
		float DecelerationSpeedThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TravelTime: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2.0 in Contact.<br/>
		/// </remarks>
		float TravelTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTargetDistance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 20.0 in Contact.<br/>
		/// </remarks>
		float MaxTargetDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeltaToTargetTolerance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2.0 in Contact.<br/>
		/// </remarks>
		float DeltaToTargetTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TravelOrientationSpeed: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 5.0 in Contact.<br/>
		/// </remarks>
		float TravelOrientationSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectIntent: 'InputTreeIntent' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 262 in Contact.<br/>
		/// </remarks>
		InputTreeIntent SelectIntent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitIntent: 'InputTreeIntent' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 262 in Contact.<br/>
		/// </remarks>
		InputTreeIntent ExitIntent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutopilotRotationAccelerationBlendCurve: 'AudioCurve' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Points: null, CurveType: 0 } in Contact.<br/>
		/// </remarks>
		IAudioCurve AutopilotRotationAccelerationBlendCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutopilotRotationDecelerationBlendCurve: 'AudioCurve' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Points: null, CurveType: 0 } in Contact.<br/>
		/// </remarks>
		IAudioCurve AutopilotRotationDecelerationBlendCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutopilotDefaultAccelerationInterval: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.2 in Contact.<br/>
		/// </remarks>
		float AutopilotDefaultAccelerationInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutopilotDefaultExitDistanceScalar: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.1 in Contact.<br/>
		/// </remarks>
		float AutopilotDefaultExitDistanceScalar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutopilotStartAngleVariance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 30.0 in Contact.<br/>
		/// </remarks>
		float AutopilotStartAngleVariance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutopilotPushMultiplier: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float AutopilotPushMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutopilotNodeWeight: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float AutopilotNodeWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutopilotSphereAccretionFactor: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float AutopilotSphereAccretionFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutopilotPathCurrentTime: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float AutopilotPathCurrentTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Autopilotable: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool Autopilotable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
