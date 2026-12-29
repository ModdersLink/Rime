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
	/// PredictionActionData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IPredictionActionData
	{
		/// <remarks>
		/// Prediction: 'PredictionData' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { AlignmentOffset: { x: 0.0, y: 0.0, z: 0.0 }, ContactProbeSettings: { NormalOffset: null, Offset: null, Direction: null, NormalRadius: 0.1, Radius: 1.0, Enabled: false, CheckResult: true }, DirectionCheckSettings: { Direction: null, Offset: null, MaxDistance: 1.0, MinDistance: 0.0, UseShapeCast: false, Enabled: false, IsOffsetCharacterRelative: true, CullCharacters: true, CheckResult: true }, ShapeCheckSettings: { Position: { Offset: null, OffsetRelativeToPredictiveHitPos: -1, IsOffsetRelative: true }, RadiusScale: 0.95, HeightScale: 0.95, UseRadiusOffset: true, Enabled: false, CheckResult: false }, EdgeCheckSettings: { OffsetEnd: null, OffsetStart: null, Enabled: false, CheckResult: false }, BoolCheckSettings: { BoolCheck: null, Enabled: false, CheckResult: true }, ObstacleCheckSettings: { Offset: null, CullCharacters: true, IsOffsetCharacterRelative: true, Enabled: false, CheckResult: false }, PhysicsCheckSettings: { States: null, DoNotRunInWorldAppliedVelocity: true, Enabled: false, DoNotRunInPenaltyFall: true }, Probes: null, InputCheckSettings: { QueryDirectionDotInputThreshold: -1.0, InputThreshold: 0.0, RightInputThreshold: 0.0, ForwardInputThreshold: 0.0, LeftInputThreshold: 0.0, BackwardInputThreshold: 0.0 }, SurfaceCheckSettings: { MaxSurfaceRoll: 30.0, MinSurfaceRoll: 0.0, MinSurfacePitch: 0.0, MaxSurfacePitch: 30.0, Enabled: false }, AlignmentDistanceOffset: 0.0, PredictionDirection: 0, AlignDistanceOffsetUsingRadius: false, UseDirectionalCheckDirection: true } in Beyond, { ShapeCheckSettings: { Position: { Offset: null, OffsetRelativeToPredictiveHitNormal: -1, OffsetRelativeToPredictiveHitPos: -1, IsOffsetRelative: true }, HeightScale: 0.95, RadiusScale: 0.95, InvertResult: true, Enabled: false }, NarrowGeoCheckSettings: { Position: { Offset: null, OffsetRelativeToPredictiveHitNormal: -1, OffsetRelativeToPredictiveHitPos: -1, IsOffsetRelative: true }, MinSupportingWidthOverride: -1.0, InvertResult: true, Enabled: false }, BoolCheckSettings: { BoolCheck: null, InvertResult: false, Enabled: false }, PhysicsCheckSettings: { States: null, DoNotRunInWorldAppliedVelocity: true, Enabled: false }, TriggerDuration: null, Probes: null, InputCheckSettings: { BackwardInputThreshold: 0.0, LeftInputThreshold: 0.0, InputThreshold: 0.0, RightInputThreshold: 0.0, ForwardInputThreshold: 0.0 }, CheckCanStartPredictionAction: true } in Morrison.<br/>
		/// </remarks>
		IPredictionData Prediction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugName: 'CString' in Beyond, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: "" in Beyond, Morrison.<br/>
		/// </remarks>
		string DebugName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		int Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'PredictionActionPriority' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		PredictionActionPriority Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Disabled: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool Disabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionIdentifier: 'ActionIdentifier' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: { Tags: null }, SourceEntity: 0, ActionBundleGuid: "00000000-0000-0000-0000-000000000000", Alias: { Hash: 0 }, ActionIndex: -1, IgnoreConcurrentActions: false, IgnoreNoInputActions: false } in Morrison.<br/>
		/// </remarks>
		IActionIdentifier ActionIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PredictiveHitPositionForPreviewTransform: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: -1 in Morrison.<br/>
		/// </remarks>
		int PredictiveHitPositionForPreviewTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
