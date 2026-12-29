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
	/// FollowObjectSlotConfig, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface IFollowObjectSlotConfig
	{
		/// <remarks>
		/// SlotCount: 'UInt32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 16 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		uint SlotCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalSlotDistance: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 4.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float NormalSlotDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClosestSlotDistance: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 1.75 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float ClosestSlotDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSlotAssignmentDistanceIn: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 12.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float MaxSlotAssignmentDistanceIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSlotAssignmentDistanceOut: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 14.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float MaxSlotAssignmentDistanceOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSlotAssignmentVerticalDistance: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 4.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float MaxSlotAssignmentVerticalDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreferredSlotArcs: 'AIFollowObjectPreferredSlotArc[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<IAIFollowObjectPreferredSlotArc> PreferredSlotArcs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForwardDirectionSmoothing: 'AIFollowObjectDirectionSmoothingData' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { LinearSpeedToAngularSpeedMax: 135.0, LinearSpeedLowerThreshold: 1.0, LinearSpeedUpperThreshold: 4.0, MoveDistanceToAngularSpeedMax: 180.0, MoveDistanceLowerThreshold: 4.0, MoveDistanceUpperThreshold: 8.0 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IAIFollowObjectDirectionSmoothingData ForwardDirectionSmoothing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotScoringData: 'AIFollowObjectSlotScoringData' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// Default: { SlotDistanceAdjustCostCurve: null, FutureOccludedCost: 25.0, FutureCollidingCost: 25.0, PathDistToSlotCostCurve: null, DistanceFromAssignedSlotCostCurve: null, CrossFrontOfTargetCost: 10.0, CrossBehindTargetCost: 5.0 } in Casablanca, { SlotDistanceAdjustCostCurve: null, PathDistToSlotCostCurve: null, DistanceFromAssignedSlotCostCurve: null, FutureOccludedCost: 25.0, FutureCollidingCost: 25.0, CrossFrontOfTargetCost: 10.0, CrossBehindTargetCost: 5.0 } in Incom, Walrus.<br/>
		/// </remarks>
		IAIFollowObjectSlotScoringData SlotScoringData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForbiddenPathRadiusAroundTarget: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 1.5 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float ForbiddenPathRadiusAroundTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForbiddenPathRearWedgeAngle: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float ForbiddenPathRearWedgeAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForbiddenPathRearWedgeRadius: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 2.5 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float ForbiddenPathRearWedgeRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoCrossingPenaltyMaxAngle: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 25.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float NoCrossingPenaltyMaxAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotSwitchingDelayNormal: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float SlotSwitchingDelayNormal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotSwitchingDelayCritical: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0.45 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float SlotSwitchingDelayCritical
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotExtrapolateTargetSpeedFactor: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float SlotExtrapolateTargetSpeedFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotExtrapolateMinDist: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 2.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float SlotExtrapolateMinDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotExtrapolateMaxDist: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 3.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float SlotExtrapolateMaxDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseVelocityForForwardDirection: 'Boolean' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		bool UseVelocityForForwardDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignSlotsWithForwardDirection: 'Boolean' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		bool AlignSlotsWithForwardDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
