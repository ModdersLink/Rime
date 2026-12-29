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
	/// FollowSpeedControlParams, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface IFollowSpeedControlParams
	{
		/// <remarks>
		/// DefaultSpeedSelectionParams: 'FollowMoveSpeedSelectionParams' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { AlwaysSprintDistance: 16.0, AlwaysRunOrSprintDistance: 12.0, WalkRunTransitionSpeed: 1.8, MinTargetSustainedRunBeforeRunEnabled: 0.0 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IFollowMoveSpeedSelectionParams DefaultSpeedSelectionParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CautiousSpeedSelectionParams: 'FollowMoveSpeedSelectionParams' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { AlwaysSprintDistance: 16.0, AlwaysRunOrSprintDistance: 12.0, WalkRunTransitionSpeed: 1.8, MinTargetSustainedRunBeforeRunEnabled: 0.0 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IFollowMoveSpeedSelectionParams CautiousSpeedSelectionParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CatchupSpeedScalingCurve: 'FloatCurve' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IFloatCurve? CatchupSpeedScalingCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedMatchingSpeedScalingCurve: 'FloatCurve' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IFloatCurve? SpeedMatchingSpeedScalingCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RubberbandPID: 'PID' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Walrus, none in Incom.<br/>
		/// Default: { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 } in Casablanca, Walrus, { Model: null, P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0, AdaptationRule: 0, Timeslice: 0.33, AdaptationGainPTerm: 0.0005, AdaptationGainITerm: 0.0005, AdaptationGainDTerm: 0.0001, UpdateThresholdPTerm: 0.1, UpdateThresholdITerm: 0.1, UpdateThresholdDTerm: 0.1, AlphaPTerm: 0.0, AlphaITerm: 0.0, AlphaDTerm: 0.0, MinPCoefficient: 0.1, MinICoefficient: 0.1, MinDCoefficient: 0.1, MaxPCoefficient: 10.0, MaxICoefficient: 1.0, MaxDCoefficient: 1.0, UseAdaptivePID: false } in Incom.<br/>
		/// </remarks>
		IPID RubberbandPID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRubberbandSpeedMultiplier: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float MinRubberbandSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRubberbandSpeedMultiplier: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 1.3 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float MaxRubberbandSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
