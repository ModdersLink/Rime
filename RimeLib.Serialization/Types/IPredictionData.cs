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
	/// PredictionData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IPredictionData
	{
		/// <remarks>
		/// AlignmentOffset: 'Vec3' in Beyond.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond.<br/>
		/// </remarks>
		IVec3 AlignmentOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContactProbeSettings: 'PredictionContactProbeData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { NormalOffset: null, Offset: null, Direction: null, NormalRadius: 0.1, Radius: 1.0, Enabled: false, CheckResult: true } in Beyond.<br/>
		/// </remarks>
		IPredictionContactProbeData ContactProbeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirectionCheckSettings: 'PredictionDirectionCheckData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Direction: null, Offset: null, MaxDistance: 1.0, MinDistance: 0.0, UseShapeCast: false, Enabled: false, IsOffsetCharacterRelative: true, CullCharacters: true, CheckResult: true } in Beyond.<br/>
		/// </remarks>
		IPredictionDirectionCheckData DirectionCheckSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeCheckSettings: 'PredictionShapeCheckData' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Position: { Offset: null, OffsetRelativeToPredictiveHitPos: -1, IsOffsetRelative: true }, RadiusScale: 0.95, HeightScale: 0.95, UseRadiusOffset: true, Enabled: false, CheckResult: false } in Beyond, { Position: { Offset: null, OffsetRelativeToPredictiveHitNormal: -1, OffsetRelativeToPredictiveHitPos: -1, IsOffsetRelative: true }, HeightScale: 0.95, RadiusScale: 0.95, InvertResult: true, Enabled: false } in Morrison.<br/>
		/// </remarks>
		IPredictionShapeCheckData ShapeCheckSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeCheckSettings: 'PredictionEdgeCheckData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { OffsetEnd: null, OffsetStart: null, Enabled: false, CheckResult: false } in Beyond.<br/>
		/// </remarks>
		IPredictionEdgeCheckData EdgeCheckSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolCheckSettings: 'PredictionBoolCheckData' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { BoolCheck: null, Enabled: false, CheckResult: true } in Beyond, { BoolCheck: null, InvertResult: false, Enabled: false } in Morrison.<br/>
		/// </remarks>
		IPredictionBoolCheckData BoolCheckSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleCheckSettings: 'PredictionObstacleCheckData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Offset: null, CullCharacters: true, IsOffsetCharacterRelative: true, Enabled: false, CheckResult: false } in Beyond.<br/>
		/// </remarks>
		IPredictionObstacleCheckData ObstacleCheckSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsCheckSettings: 'PredictionPhysicsCheckData' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { States: null, DoNotRunInWorldAppliedVelocity: true, Enabled: false, DoNotRunInPenaltyFall: true } in Beyond, { States: null, DoNotRunInWorldAppliedVelocity: true, Enabled: false } in Morrison.<br/>
		/// </remarks>
		IPredictionPhysicsCheckData PhysicsCheckSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Probes: 'PredictiveProbeData[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<IPredictiveProbeData?> Probes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputCheckSettings: 'PredictionInputCheckData' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, Morrison.<br/>
		/// Default: { QueryDirectionDotInputThreshold: -1.0, InputThreshold: 0.0, RightInputThreshold: 0.0, ForwardInputThreshold: 0.0, LeftInputThreshold: 0.0, BackwardInputThreshold: 0.0 } in Beyond, { BackwardInputThreshold: 0.0, LeftInputThreshold: 0.0, InputThreshold: 0.0, RightInputThreshold: 0.0, ForwardInputThreshold: 0.0 } in Morrison.<br/>
		/// </remarks>
		IPredictionInputCheckData InputCheckSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceCheckSettings: 'PredictionSurfaceAngleCheckData' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { MaxSurfaceRoll: 30.0, MinSurfaceRoll: 0.0, MinSurfacePitch: 0.0, MaxSurfacePitch: 30.0, Enabled: false } in Beyond.<br/>
		/// </remarks>
		IPredictionSurfaceAngleCheckData SurfaceCheckSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignmentDistanceOffset: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float AlignmentDistanceOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PredictionDirection: 'PredictionDirectionType' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		PredictionDirectionType PredictionDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignDistanceOffsetUsingRadius: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool AlignDistanceOffsetUsingRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDirectionalCheckDirection: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool UseDirectionalCheckDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NarrowGeoCheckSettings: 'PredictionNarrowGeoCheckData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Position: { Offset: null, OffsetRelativeToPredictiveHitNormal: -1, OffsetRelativeToPredictiveHitPos: -1, IsOffsetRelative: true }, MinSupportingWidthOverride: -1.0, InvertResult: true, Enabled: false } in Morrison.<br/>
		/// </remarks>
		IPredictionNarrowGeoCheckData NarrowGeoCheckSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerDuration: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? TriggerDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckCanStartPredictionAction: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool CheckCanStartPredictionAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
