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
	/// AIBuddyFollowEntityData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IAIBuddyFollowEntityData :
		IAIParameterEntityData
	{
		/// <remarks>
		/// PreferredSlotArcs: 'BuddyFollowPreferredSlotArc[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<IBuddyFollowPreferredSlotArc> PreferredSlotArcs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForwardDirectionSmoothing: 'BuddyFollowDirectionSmoothingData' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { LinearSpeedToAngularSpeedMax: 90.0, LinearSpeedLowerThreshold: 1.0, LinearSpeedUpperThreshold: 4.0, MoveDistanceToAngularSpeedMax: 180.0, MoveDistanceLowerThreshold: 4.0, MoveDistanceUpperThreshold: 8.0 } in Incom, Walrus.<br/>
		/// </remarks>
		IBuddyFollowDirectionSmoothingData ForwardDirectionSmoothing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotScoringData: 'BuddyFollowSlotScoringData' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { SlotDistanceMaxCost: 5.0, FutureOccludedCost: 10.0, FutureCollidingCost: 10.0, DistanceToSlotCostPerMeter: 1.0, SlotStickynessCost: -1.0 } in Incom, Walrus.<br/>
		/// </remarks>
		IBuddyFollowSlotScoringData SlotScoringData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotCount: 'UInt32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 16 in Incom, Walrus.<br/>
		/// </remarks>
		uint SlotCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowDistance: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 5.0 in Incom, Walrus.<br/>
		/// </remarks>
		float FollowDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClosestDistance: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 2.5 in Incom, Walrus.<br/>
		/// </remarks>
		float ClosestDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartMovingMaxDistOutsideFollowDist: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 2.0 in Incom, Walrus.<br/>
		/// </remarks>
		float StartMovingMaxDistOutsideFollowDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartMovingMaxDistFromSlot: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 5.0 in Incom, Walrus.<br/>
		/// </remarks>
		float StartMovingMaxDistFromSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachedSlotDistance: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float ReachedSlotDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSlotAssignmentDistanceIn: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 12.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MaxSlotAssignmentDistanceIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSlotAssignmentDistanceOut: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 14.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MaxSlotAssignmentDistanceOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSlotAssignmentVerticalDistance: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 4.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MaxSlotAssignmentVerticalDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseMatchingMaxDistance: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 15.0 in Incom, Walrus.<br/>
		/// </remarks>
		float PoseMatchingMaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseMatchMinDelay: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.5 in Incom, Walrus.<br/>
		/// </remarks>
		float PoseMatchMinDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseMatchMaxDelay: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.5 in Incom, Walrus.<br/>
		/// </remarks>
		float PoseMatchMaxDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseVelocityForForwardDirection: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool UseVelocityForForwardDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignSlotsWithForwardDirection: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool AlignSlotsWithForwardDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
