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
	/// FormationFollowerMoveParams, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IFormationFollowerMoveParams
	{
		/// <remarks>
		/// SpeedControlParams: '_type_0x7bf9073a' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { CatchupSpeedScalingCurve: null, SpeedMatchingSpeedScalingCurve: null, RubberbandPID: { MaxErrorSum: 10.0, ErrorSumDecay: 0.05, P: 1.0, I: 0.0, MaxDTerm: 1.0, MaxOutput: 1.0, MaxPTerm: 1.0, MaxError: 1.0, D: 0.0, MaxITerm: 1.0 }, DefaultSpeedSelectionParams: { WalkRunTransitionSpeed: 1.8, AlwaysSprintDistance: 16.0, _field_0x18b310c0: 0.0, AlwaysRunOrSprintDistance: 12.0, _field_0xf01f653d: 1.5 }, CautiousSpeedSelectionParams: { WalkRunTransitionSpeed: 1.8, AlwaysSprintDistance: 16.0, _field_0x18b310c0: 0.0, AlwaysRunOrSprintDistance: 12.0, _field_0xf01f653d: 1.5 }, MaxRubberbandSpeedMultiplier: 2.0, MinRubberbandSpeedMultiplier: 0.5 } in Glacier.<br/>
		/// </remarks>
		I_type_0x7bf9073a SpeedControlParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StanceControlParams: '_type_0x3015e3bb' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { StanceChannel: null, StanceChannelStandValue: 0, _field_0x4c4ea503: 15.0, _field_0x1e2bb77e: 0.5, ForceCrouchMaxTargetDist: 30.0, StanceChannelCrouchValue: 1, ForceCrouchMaxLeaderSpeed: 4.0, ForceCrouchMaxTimeSinceTargetSeen: 10.0, _field_0x222016a3: 1.5, ForceCrouchMaxLeaderDistance: 20.0 } in Glacier.<br/>
		/// </remarks>
		I_type_0x3015e3bb StanceControlParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveSettingsOverride: 'AIMoveSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAIMoveSettings? MoveSettingsOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// startStopParams: '_type_0x71485d55' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { _field_0x3cd94a77: 1.5, UnassignedClosestDistanceIdle: 4.0, UnassignedClosestDistanceMoving: 3.0, StartMovingMaxDistOutsideFollowRange: 2.0, StartMovingMaxDistFromSlot: 3.0, StartMovingMinDelay: 0.0, ReachedSlotDistance: 1.0, _field_0xacbbe6b0: 1.0, _field_0x0cb171b3: 1.5, UnassignedMaxDistance: 10.0, StartMovingMaxDelay: 0.75, _field_0xa335e4e8: 2.5 } in Glacier.<br/>
		/// </remarks>
		I_type_0x71485d55 startStopParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepathParams: 'FormationFollowerRepathParams' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { _field_0x5a0840af: 5.0, _field_0xfdde9ab1: 30.0, _field_0x73872ba3: 1.0, _field_0x837344ee: 5.0 } in Glacier.<br/>
		/// </remarks>
		IFormationFollowerRepathParams RepathParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
