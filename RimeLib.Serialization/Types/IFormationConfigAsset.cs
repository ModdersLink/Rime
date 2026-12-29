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
	/// FormationConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IFormationConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// _field_0x5992903c: '_type_0xc5e56b4a' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { FollowerBoundsExpansion: { X: 0.2, Y: 0.2, Z: 0.2 }, PredictFutureBlockingLookAheadTime: 2.0, MinAimCosAngleToEnemy: 1.0, MaxDistanceToFollower: 20.0, MaxAimAngleToEnemy: 25.0, MaxDistanceToEnemy: 50.0, Enabled: true } in Glacier.<br/>
		/// </remarks>
		I_type_0xc5e56b4a _field_0x5992903c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowerMoveParams: 'FormationFollowerMoveParams' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SpeedControlParams: { CatchupSpeedScalingCurve: null, SpeedMatchingSpeedScalingCurve: null, RubberbandPID: { MaxErrorSum: 10.0, ErrorSumDecay: 0.05, P: 1.0, I: 0.0, MaxDTerm: 1.0, MaxOutput: 1.0, MaxPTerm: 1.0, MaxError: 1.0, D: 0.0, MaxITerm: 1.0 }, DefaultSpeedSelectionParams: { WalkRunTransitionSpeed: 1.8, AlwaysSprintDistance: 16.0, _field_0x18b310c0: 0.0, AlwaysRunOrSprintDistance: 12.0, _field_0xf01f653d: 1.5 }, CautiousSpeedSelectionParams: { WalkRunTransitionSpeed: 1.8, AlwaysSprintDistance: 16.0, _field_0x18b310c0: 0.0, AlwaysRunOrSprintDistance: 12.0, _field_0xf01f653d: 1.5 }, MaxRubberbandSpeedMultiplier: 2.0, MinRubberbandSpeedMultiplier: 0.5 }, StanceControlParams: { StanceChannel: null, StanceChannelStandValue: 0, _field_0x4c4ea503: 15.0, _field_0x1e2bb77e: 0.5, ForceCrouchMaxTargetDist: 30.0, StanceChannelCrouchValue: 1, ForceCrouchMaxLeaderSpeed: 4.0, ForceCrouchMaxTimeSinceTargetSeen: 10.0, _field_0x222016a3: 1.5, ForceCrouchMaxLeaderDistance: 20.0 }, MoveSettingsOverride: null, startStopParams: { _field_0x3cd94a77: 1.5, UnassignedClosestDistanceIdle: 4.0, UnassignedClosestDistanceMoving: 3.0, StartMovingMaxDistOutsideFollowRange: 2.0, StartMovingMaxDistFromSlot: 3.0, StartMovingMinDelay: 0.0, ReachedSlotDistance: 1.0, _field_0xacbbe6b0: 1.0, _field_0x0cb171b3: 1.5, UnassignedMaxDistance: 10.0, StartMovingMaxDelay: 0.75, _field_0xa335e4e8: 2.5 }, RepathParams: { _field_0x5a0840af: 5.0, _field_0xfdde9ab1: 30.0, _field_0x73872ba3: 1.0, _field_0x837344ee: 5.0 } } in Glacier.<br/>
		/// </remarks>
		IFormationFollowerMoveParams FollowerMoveParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowerStealthParams: 'FormationFollowerStealthParams' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { CoverParams: { CoverSelectionFar: { ValidationData: null, PositionQuery: null }, CoverSelectionCriticalHide: { ValidationData: null, PositionQuery: null }, CoverSelectionFollow: { ValidationData: null, PositionQuery: null }, _field_0xbc23659b: 5.0, _field_0xb3b15e34: 5.0, FadeOutrankParams: 100.0, _field_0xe6ca03a4: 5.0, _field_0x319be5cf: 3.0 }, _field_0x8d44b27d: null, _field_0xde13677d: 1.0, _field_0xf3e82eac: 1.0, PathLookAheadDistance: 30.0, EnemyAvoidanceDistance: 30.0, _field_0x22a17965: 0.0, _field_0xb2156d37: 10.0, _field_0x5f5dbb6f: 15.0, _field_0x8a4db1f8: 0.0 } in Glacier.<br/>
		/// </remarks>
		IFormationFollowerStealthParams FollowerStealthParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotConfig: 'FormationSlotConfig' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IFormationSlotConfig? SlotConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwarenessReactionConfig: 'AwarenessReactionConfig' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAwarenessReactionConfig? AwarenessReactionConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeaderMoveParams: '_type_0xfdf85aee' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { SustainedMovementParams: { MinSustainTime: 2.5, MinReleaseTime: 2.0, MinMoveSpeedSustain: 2.5, MaxMoveSpeedRelease: 2.25 }, _field_0xa42d7544: { Max: 8.0, Min: 5.0 }, _field_0x8854794d: 7.0, IdleSpeedThreshold: 0.1, _field_0xb74e950d: 4.0 } in Glacier.<br/>
		/// </remarks>
		I_type_0xfdf85aee LeaderMoveParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirectionControlParams: 'FormationDirectionControlParams' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MoveDistanceUpperThreshold: 8.0, LinearSpeedLowerThreshold: 1.0, MoveDistanceLowerThreshold: 4.0, MoveDistanceToAngularSpeedMax: 180.0, LinearSpeedToAngularSpeedMax: 135.0, LinearSpeedUpperThreshold: 4.0, UseVelocityForForwardDirection: true } in Glacier.<br/>
		/// </remarks>
		IFormationDirectionControlParams DirectionControlParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd33db4b6: '_type_0xd33db4b6' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { _field_0xe9e01271: 1.5, _field_0x157b4102: 4.2, _field_0xcb16f8a0: 3.0 } in Glacier.<br/>
		/// </remarks>
		I_type_0xd33db4b6 _field_0xd33db4b6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowerTeleportParams: 'FormationFollowerTeleportParams' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MinFollowerDistToCheckTeleport: 10.0 } in Glacier.<br/>
		/// </remarks>
		IFormationFollowerTeleportParams FollowerTeleportParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
