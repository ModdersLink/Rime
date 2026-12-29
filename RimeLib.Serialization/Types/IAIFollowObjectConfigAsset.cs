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
	/// AIFollowObjectConfigAsset, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface IAIFollowObjectConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SlotConfig: 'FollowObjectSlotConfig' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// Default: { SlotCount: 16, NormalSlotDistance: 4.0, ClosestSlotDistance: 1.75, MaxSlotAssignmentDistanceIn: 12.0, MaxSlotAssignmentDistanceOut: 14.0, MaxSlotAssignmentVerticalDistance: 4.0, PreferredSlotArcs: null, ForwardDirectionSmoothing: { LinearSpeedToAngularSpeedMax: 135.0, LinearSpeedLowerThreshold: 1.0, LinearSpeedUpperThreshold: 4.0, MoveDistanceToAngularSpeedMax: 180.0, MoveDistanceLowerThreshold: 4.0, MoveDistanceUpperThreshold: 8.0 }, SlotScoringData: { SlotDistanceAdjustCostCurve: null, FutureOccludedCost: 25.0, FutureCollidingCost: 25.0, PathDistToSlotCostCurve: null, DistanceFromAssignedSlotCostCurve: null, CrossFrontOfTargetCost: 10.0, CrossBehindTargetCost: 5.0 }, ForbiddenPathRadiusAroundTarget: 1.5, ForbiddenPathRearWedgeAngle: 10.0, ForbiddenPathRearWedgeRadius: 2.5, NoCrossingPenaltyMaxAngle: 25.0, SlotSwitchingDelayNormal: 1.0, SlotSwitchingDelayCritical: 0.45, SlotExtrapolateTargetSpeedFactor: 0.5, SlotExtrapolateMinDist: 2.0, SlotExtrapolateMaxDist: 3.0, UseVelocityForForwardDirection: false, AlignSlotsWithForwardDirection: false } in Casablanca, { SlotScoringData: { SlotDistanceAdjustCostCurve: null, PathDistToSlotCostCurve: null, DistanceFromAssignedSlotCostCurve: null, FutureOccludedCost: 25.0, FutureCollidingCost: 25.0, CrossFrontOfTargetCost: 10.0, CrossBehindTargetCost: 5.0 }, PreferredSlotArcs: null, ForwardDirectionSmoothing: { LinearSpeedToAngularSpeedMax: 135.0, LinearSpeedLowerThreshold: 1.0, LinearSpeedUpperThreshold: 4.0, MoveDistanceToAngularSpeedMax: 180.0, MoveDistanceLowerThreshold: 4.0, MoveDistanceUpperThreshold: 8.0 }, SlotCount: 16, NormalSlotDistance: 4.0, ClosestSlotDistance: 1.75, MaxSlotAssignmentDistanceIn: 12.0, MaxSlotAssignmentDistanceOut: 14.0, MaxSlotAssignmentVerticalDistance: 4.0, ForbiddenPathRadiusAroundTarget: 1.5, ForbiddenPathRearWedgeAngle: 10.0, ForbiddenPathRearWedgeRadius: 2.5, NoCrossingPenaltyMaxAngle: 25.0, SlotSwitchingDelayNormal: 1.0, SlotSwitchingDelayCritical: 0.45, SlotExtrapolateTargetSpeedFactor: 0.5, SlotExtrapolateMinDist: 2.0, SlotExtrapolateMaxDist: 3.0, UseVelocityForForwardDirection: false, AlignSlotsWithForwardDirection: false } in Incom, Walrus.<br/>
		/// </remarks>
		IFollowObjectSlotConfig SlotConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveParams: 'FollowObjectMoveParams' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { StartMovingMaxDistOutsideFollowRange: 2.0, StartMovingMaxDistFromSlot: 3.0, StartMovingMinDelay: 0.0, StartMovingMaxDelay: 0.75, MinTimeFollowObjectNotMovingForIdle: 1.0, ReachedSlotDistance: 1.0, UnassignedMaxDistance: 10.0, UnassignedClosestDistanceIdle: 4.0, UnassignedClosestDistanceMoving: 3.0, ForceCrouchMaxFollowObjectSpeed: 4.0, ForceCrouchMaxFollowObjectDistance: 20.0, ForceCrouchMaxTargetDist: 30.0, ForceCrouchMaxTimeSinceTargetSeen: 10.0, TargetMinSpeedForRun: 1.5 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IFollowObjectMoveParams MoveParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SustainedMovementParams: 'FollowObjectSustainedMovementParams' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { MinMoveSpeedSustain: 2.5, MaxMoveSpeedRelease: 2.25, MinSustainTime: 2.5, MinReleaseTime: 2.0 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IFollowObjectSustainedMovementParams SustainedMovementParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinFollowerDistToCheckTeleport: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float MinFollowerDistToCheckTeleport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReticleAvoidanceParams: 'FollowObjectReticleAvoidanceParams' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { FollowerBoundsExpansion: { x: 0.2, y: 0.2, z: 0.2 }, MaxAimAngleToEnemy: 25.0, MinAimCosAngleToEnemy: 1.0, MaxDistanceToEnemy: 50.0, MaxDistanceToFollower: 20.0, PredictFutureBlockingLookAheadTime: 2.0, Enabled: true } in Incom, Walrus.<br/>
		/// </remarks>
		IFollowObjectReticleAvoidanceParams ReticleAvoidanceParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
