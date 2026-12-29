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
	/// LeapCommonParams, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond.<br/>
	/// </remarks>
	public interface ILeapCommonParams
	{
		/// <remarks>
		/// CenterOfMassOffset: 'Vec3' in Beyond.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond.<br/>
		/// </remarks>
		IVec3 CenterOfMassOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrientationParams: 'JumpOrientationParams' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { ShortHopBlendCurve: null, OrientToFlyingBlendCurve: null, OrientToLandingBlendCurve: null, OrientToLandingDuration: 0.5, OrientToFlyingDuration: 0.5 } in Beyond.<br/>
		/// </remarks>
		IJumpOrientationParams OrientationParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpStageParams: 'JumpStageParams' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IJumpStageParams? JumpStageParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeRemainingGameState: 'AntRef' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond.<br/>
		/// </remarks>
		IAntRef TimeRemainingGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsLeapingGameState: 'AntRef' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond.<br/>
		/// </remarks>
		IAntRef IsLeapingGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaunchSpeed: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 10.0 in Beyond.<br/>
		/// </remarks>
		float LaunchSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaunchSpeedZeroG: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 10.0 in Beyond.<br/>
		/// </remarks>
		float LaunchSpeedZeroG
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GravityScale: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 1.0 in Beyond.<br/>
		/// </remarks>
		float GravityScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinLaunchVelocityPitchAngle: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 10.0 in Beyond.<br/>
		/// </remarks>
		float MinLaunchVelocityPitchAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearanceCastRadius: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.2 in Beyond.<br/>
		/// </remarks>
		float ClearanceCastRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTargetPrediction: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool UseTargetPrediction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
