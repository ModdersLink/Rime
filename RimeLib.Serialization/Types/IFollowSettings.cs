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
	/// FollowSettings, declared in Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IFollowSettings :
		IDataContainer
	{
		/// <remarks>
		/// FollowMoveSettings: 'FollowMoveSettings' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// Default: { SpeedControlParams: { RubberbandPID: { Model: null, P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0, AdaptationRule: 0, Timeslice: 0.33, AdaptationGainPTerm: 0.0005, AdaptationGainITerm: 0.0005, AdaptationGainDTerm: 0.0001, UpdateThresholdPTerm: 0.1, UpdateThresholdITerm: 0.1, UpdateThresholdDTerm: 0.1, AlphaPTerm: 0.0, AlphaITerm: 0.0, AlphaDTerm: 0.0, MinPCoefficient: 0.1, MinICoefficient: 0.1, MinDCoefficient: 0.1, MaxPCoefficient: 10.0, MaxICoefficient: 1.0, MaxDCoefficient: 1.0, UseAdaptivePID: false }, CatchupSpeedScalingCurve: null, SpeedMatchingSpeedScalingCurve: null, DefaultSpeedSelectionParams: { AlwaysSprintDistance: 16.0, AlwaysRunOrSprintDistance: 12.0, WalkRunTransitionSpeed: 1.8, MinTargetSustainedRunBeforeRunEnabled: 0.0 }, CautiousSpeedSelectionParams: { AlwaysSprintDistance: 16.0, AlwaysRunOrSprintDistance: 12.0, WalkRunTransitionSpeed: 1.8, MinTargetSustainedRunBeforeRunEnabled: 0.0 }, MinRubberbandSpeedMultiplier: 0.5, MaxRubberbandSpeedMultiplier: 1.3 }, RepathParams: { RepathMinTargetMoveDist: 1.0, RepathMaxTargetMoveDist: 5.0, TargetProximityForMaxRepathRate: 5.0, TargetProximityForMinRepathRate: 30.0 }, PoseParams: { PoseMatchingMaxDistance: 15.0, PoseMatchMinDelay: 0.5, PoseMatchMaxDelay: 1.5 }, DisableCannedTurns: true } in Incom, { SpeedControlParams: { CatchupSpeedScalingCurve: null, SpeedMatchingSpeedScalingCurve: null, RubberbandPID: { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 }, DefaultSpeedSelectionParams: { AlwaysSprintDistance: 16.0, AlwaysRunOrSprintDistance: 12.0, WalkRunTransitionSpeed: 1.8, MinTargetSustainedRunBeforeRunEnabled: 0.0 }, CautiousSpeedSelectionParams: { AlwaysSprintDistance: 16.0, AlwaysRunOrSprintDistance: 12.0, WalkRunTransitionSpeed: 1.8, MinTargetSustainedRunBeforeRunEnabled: 0.0 }, MinRubberbandSpeedMultiplier: 0.5, MaxRubberbandSpeedMultiplier: 1.3 }, RepathParams: { RepathMinTargetMoveDist: 1.0, RepathMaxTargetMoveDist: 5.0, TargetProximityForMaxRepathRate: 5.0, TargetProximityForMinRepathRate: 30.0 }, PoseParams: { PoseMatchingMaxDistance: 15.0, PoseMatchMinDelay: 0.5, PoseMatchMaxDelay: 1.5 }, DisableCannedTurns: true } in Walrus.<br/>
		/// </remarks>
		IFollowMoveSettings FollowMoveSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveSettings: 'MoveSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IMoveSettings? MoveSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StealthCoverQuery: 'CoverQueryData' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ICoverQueryData? StealthCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StealthCoverToCoverAdvanceQuery: 'CoverQueryData' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ICoverQueryData? StealthCoverToCoverAdvanceQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StealthProtectiveQuery: 'CoverQueryData' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ICoverQueryData? StealthProtectiveQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackCoverQuery: 'CoverQueryData' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ICoverQueryData? AttackCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackCoverSettings: 'CoverControlSettings' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ICoverControlSettings? AttackCoverSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowStealthCoverSettings: 'FollowCoverSettings' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { MinTimeInOpenCover: 0.0, MinTimeInProtectedCover: 0.0, MinTimeBetweenCoverRequests: 0.5, MaxDistanceToEnemyToEnableCoverIn: 20.0, MaxDistanceToEnemyToEnableCoverOut: 35.0, MaxDistanceToVisibleEnemyToEnableCover: 150.0, MaxTimeSinceVisibleEnemySeen: 10.0 } in Incom, Walrus.<br/>
		/// </remarks>
		IFollowCoverSettings FollowStealthCoverSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowAttackCoverSettings: 'FollowCoverSettings' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { MinTimeInOpenCover: 0.0, MinTimeInProtectedCover: 0.0, MinTimeBetweenCoverRequests: 0.5, MaxDistanceToEnemyToEnableCoverIn: 20.0, MaxDistanceToEnemyToEnableCoverOut: 35.0, MaxDistanceToVisibleEnemyToEnableCover: 150.0, MaxTimeSinceVisibleEnemySeen: 10.0 } in Incom, Walrus.<br/>
		/// </remarks>
		IFollowCoverSettings FollowAttackCoverSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowStealthAvoidanceSettings: 'FollowStealthAvoidanceSettings' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { MinFollowObjectDistance: 12.0, MaxFollowObjectDistance: 75.0, PathLookAheadDistance: 50.0, EnemyAvoidanceDistance: 20.0 } in Incom, Walrus.<br/>
		/// </remarks>
		IFollowStealthAvoidanceSettings FollowStealthAvoidanceSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistanceFromFollowObjectToRunStealthProtectiveQuery: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 50.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MaxDistanceFromFollowObjectToRunStealthProtectiveQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
