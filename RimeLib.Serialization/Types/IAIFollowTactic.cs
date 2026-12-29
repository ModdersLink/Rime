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
	/// AIFollowTactic, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IAIFollowTactic :
		ICoverTactic
	{
		/// <remarks>
		/// StealthCoverQuery: 'CoverQueryData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICoverQueryData? StealthCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowMoveSettings: 'FollowMoveSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { SpeedControlParams: { DefaultSpeedSelectionParams: { AlwaysSprintDistance: 16.0, AlwaysRunOrSprintDistance: 12.0, WalkRunTransitionSpeed: 1.8, MinTargetSustainedRunBeforeRunEnabled: 0.0 }, CautiousSpeedSelectionParams: { AlwaysSprintDistance: 16.0, AlwaysRunOrSprintDistance: 12.0, WalkRunTransitionSpeed: 1.8, MinTargetSustainedRunBeforeRunEnabled: 0.0 }, CatchupSpeedScalingCurve: null, SpeedMatchingSpeedScalingCurve: null, RubberbandPID: { P: 0.02, I: 0.01, D: 0.01, MaxError: 45.0, MaxPTerm: 1.0, MaxITerm: 1.0, MaxDTerm: 1.0, MaxSumError: 45.0 }, MinRubberbandSpeedMultiplier: 0.5, MaxRubberbandSpeedMultiplier: 1.3 }, RepathParams: { RepathMinTargetMoveDist: 1.0, RepathMaxTargetMoveDist: 5.0, TargetProximityForMaxRepathRate: 5.0, TargetProximityForMinRepathRate: 30.0 }, PoseParams: { PoseMatchingMaxDistance: 15.0, PoseMatchMinDelay: 0.5, PoseMatchMaxDelay: 1.5 } } in Casablanca.<br/>
		/// </remarks>
		IFollowMoveSettings FollowMoveSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowStealthCoverSettings: 'FollowCoverSettings' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { MinTimeInOpenCover: 0.0, MinTimeInProtectedCover: 0.0, MaxDistanceToEnemyToEnableCover: 20.0, MaxDistanceToVisibleEnemyToEnableCover: 150.0, MaxTimeSinceVisibleEnemySeen: 10.0 } in Casablanca.<br/>
		/// </remarks>
		IFollowCoverSettings FollowStealthCoverSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackCoverQuery: 'CoverQueryData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICoverQueryData? AttackCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowAttackCoverSettings: 'FollowCoverSettings' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { MinTimeInOpenCover: 0.0, MinTimeInProtectedCover: 0.0, MaxDistanceToEnemyToEnableCover: 20.0, MaxDistanceToVisibleEnemyToEnableCover: 150.0, MaxTimeSinceVisibleEnemySeen: 10.0 } in Casablanca.<br/>
		/// </remarks>
		IFollowCoverSettings FollowAttackCoverSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
