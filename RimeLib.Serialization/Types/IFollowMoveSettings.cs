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
	/// FollowMoveSettings, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface IFollowMoveSettings
	{
		/// <remarks>
		/// SpeedControlParams: 'FollowSpeedControlParams' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// Default: { DefaultSpeedSelectionParams: { AlwaysSprintDistance: 16.0, AlwaysRunOrSprintDistance: 12.0, WalkRunTransitionSpeed: 1.8, MinTargetSustainedRunBeforeRunEnabled: 0.0 }, CautiousSpeedSelectionParams: { AlwaysSprintDistance: 16.0, AlwaysRunOrSprintDistance: 12.0, WalkRunTransitionSpeed: 1.8, MinTargetSustainedRunBeforeRunEnabled: 0.0 }, CatchupSpeedScalingCurve: null, SpeedMatchingSpeedScalingCurve: null, RubberbandPID: { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 }, MinRubberbandSpeedMultiplier: 0.5, MaxRubberbandSpeedMultiplier: 1.3 } in Casablanca, { RubberbandPID: { Model: null, P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0, AdaptationRule: 0, Timeslice: 0.33, AdaptationGainPTerm: 0.0005, AdaptationGainITerm: 0.0005, AdaptationGainDTerm: 0.0001, UpdateThresholdPTerm: 0.1, UpdateThresholdITerm: 0.1, UpdateThresholdDTerm: 0.1, AlphaPTerm: 0.0, AlphaITerm: 0.0, AlphaDTerm: 0.0, MinPCoefficient: 0.1, MinICoefficient: 0.1, MinDCoefficient: 0.1, MaxPCoefficient: 10.0, MaxICoefficient: 1.0, MaxDCoefficient: 1.0, UseAdaptivePID: false }, CatchupSpeedScalingCurve: null, SpeedMatchingSpeedScalingCurve: null, DefaultSpeedSelectionParams: { AlwaysSprintDistance: 16.0, AlwaysRunOrSprintDistance: 12.0, WalkRunTransitionSpeed: 1.8, MinTargetSustainedRunBeforeRunEnabled: 0.0 }, CautiousSpeedSelectionParams: { AlwaysSprintDistance: 16.0, AlwaysRunOrSprintDistance: 12.0, WalkRunTransitionSpeed: 1.8, MinTargetSustainedRunBeforeRunEnabled: 0.0 }, MinRubberbandSpeedMultiplier: 0.5, MaxRubberbandSpeedMultiplier: 1.3 } in Incom, { CatchupSpeedScalingCurve: null, SpeedMatchingSpeedScalingCurve: null, RubberbandPID: { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 }, DefaultSpeedSelectionParams: { AlwaysSprintDistance: 16.0, AlwaysRunOrSprintDistance: 12.0, WalkRunTransitionSpeed: 1.8, MinTargetSustainedRunBeforeRunEnabled: 0.0 }, CautiousSpeedSelectionParams: { AlwaysSprintDistance: 16.0, AlwaysRunOrSprintDistance: 12.0, WalkRunTransitionSpeed: 1.8, MinTargetSustainedRunBeforeRunEnabled: 0.0 }, MinRubberbandSpeedMultiplier: 0.5, MaxRubberbandSpeedMultiplier: 1.3 } in Walrus.<br/>
		/// </remarks>
		IFollowSpeedControlParams SpeedControlParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepathParams: 'FollowRepathParams' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { RepathMinTargetMoveDist: 1.0, RepathMaxTargetMoveDist: 5.0, TargetProximityForMaxRepathRate: 5.0, TargetProximityForMinRepathRate: 30.0 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IFollowRepathParams RepathParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseParams: 'FollowPoseParams' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { PoseMatchingMaxDistance: 15.0, PoseMatchMinDelay: 0.5, PoseMatchMaxDelay: 1.5 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IFollowPoseParams PoseParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableCannedTurns: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool DisableCannedTurns
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
