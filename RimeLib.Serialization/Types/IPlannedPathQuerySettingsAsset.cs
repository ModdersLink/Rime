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
	/// PlannedPathQuerySettingsAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IPlannedPathQuerySettingsAsset :
		IAntAsset
	{
		/// <remarks>
		/// PPContactGroup: 'PreviewPlannedPathContactGroup' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { YawBallInAngle_X000: 0.0, YawBallInAngle_X001: 0.0, YawContactAngle_X000: 0.0, YawContactAngle_X001: 0.0, YawBallOutAngle_X000: 0.0, YawBallOutAngle_X001: 0.0, PitchContactAngle_X000: 0.0, PitchContactAngle_X001: 0.0, YawVel_X000: 0.0, YawVel_X001: 0.0, PitchVel_X000: 0.0, PitchVel_X001: 0.0, NormVel_X000: 0.0, NormVel_X001: 0.0, BallInCategory: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IPreviewPlannedPathContactGroup PPContactGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PPContactPartGroup: 'PreviewPlannedPathContactPartGroup' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { ContactParts: 0, ContactPartDetails: 0, ContactHeight_X000: 0.0, ContactHeight_X001: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IPreviewPlannedPathContactPartGroup PPContactPartGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PPContextGroup: 'PreviewPlannedPathContextGroup' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { SituationType: 0, IntentionType: 0, TrajectoryType: 0, LocomotionType: 0, DifficultyScore_X000: 0.0, DifficultyScore_X001: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IPreviewPlannedPathContextGroup PPContextGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PPAttributeGroup: 'PreviewPlannedPathPlayerAttributeGroup' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { mAgilityScore_X000: 0.0, mAgilityScore_X001: 0.0, mFancyScore_X000: 0.0, mFancyScore_X001: 0.0, mJumpingScore_X000: 0.0, mJumpingScore_X001: 0.0, mBalanceScore_X000: 0.0, mBalanceScore_X001: 0.0, mStarSpecific: 0, mBallControlScore_X000: 0.0, mBallControlScore_X001: 0.0, mGender: 0, mPlaystyleTrait: 0 } in FC25, { mAgilityScore_X000: 0.0, mAgilityScore_X001: 0.0, mFancyScore_X000: 0.0, mFancyScore_X001: 0.0, mJumpingScore_X000: 0.0, mJumpingScore_X001: 0.0, mBalanceScore_X000: 0.0, mBalanceScore_X001: 0.0, mStarSpecific: 0, mStarSpecificForScoring: 0, mBallControlScore_X000: 0.0, mBallControlScore_X001: 0.0, mGender: 0 } in FC26.<br/>
		/// </remarks>
		IPreviewPlannedPathPlayerAttributeGroup PPAttributeGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PPOpponentGroup: 'PreviewPlannedPathOpponentGroup' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { mOpponentAngle_X000: 0.0, mOpponentAngle_X001: 0.0, mOpponentInteraction: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IPreviewPlannedPathOpponentGroup PPOpponentGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PPMoveOutGroup: 'PreviewPlannedPathMoveOutGroup' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { mMoveAngle_X000: 0.0, mMoveAngle_X001: 0.0, mMoveSpeed_X000: 0.0, mMoveSpeed_X001: 0.0, mFaceAngle_X000: 0.0, mFaceAngle_X001: 0.0, mInterestAngle_X000: 0.0, mInterestAngle_X001: 0.0, mRequestedSpeed: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IPreviewPlannedPathMoveOutGroup PPMoveOutGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PPMoveGroup: 'PreviewPlannedPathMoveGroup' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { mMoveSpeed_X000: 0.0, mMoveSpeed_X001: 0.0, mFaceAngle_X000: 0.0, mFaceAngle_X001: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IPreviewPlannedPathMoveGroup PPMoveGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PPOtherGroup: 'PreviewPlannedPathOtherGroup' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { TouchDistanceX_X000: 0.0, TouchDistanceX_X001: 0.0, TouchDistanceZ_X000: 0.0, TouchDistanceZ_X001: 0.0, TouchDistanceY_X000: 0.0, TouchDistanceY_X001: 0.0 } in FC25, { TouchDistanceX_X000: 0.0, TouchDistanceX_X001: 0.0, TouchDistanceZ_X000: 0.0, TouchDistanceZ_X001: 0.0, TouchDistanceY_X000: 0.0, TouchDistanceY_X001: 0.0, HideMirrored: false, ShouldShade: false, MaxNumberOfSamples: -1.0, UseMBWarpDefaultControlParameters: false, ContactMBIdealRangeScale: 1.0 } in FC26.<br/>
		/// </remarks>
		IPreviewPlannedPathOtherGroup PPOtherGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PPInteractionGroup: 'PreviewPlannedPathInteractionGroup' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { mTouchTypes: 0, mPhysicsTypes: 0, mContactPositions: 0, mUrgencies: 0, mEffortTypes: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IPreviewPlannedPathInteractionGroup PPInteractionGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MBWCoverageState: 'PreviewMBWarpCoverageState' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { MoveAngle: 0.0, FaceAngle: 0.0, MoveSpeed: 0.0, AccelerationAbility: 0.0, MaxJumpHeight: 0.0, MaxStandJumpHeight: 0.0, AssetStartTimeWindow: 0.0, AssetStartTimeDeltaTicks: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IPreviewMBWarpCoverageState MBWCoverageState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PPContactPartitionGroup: 'PreviewPlannedPathContactPartitionGroup' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Height_X000: 0.0, Height_X001: 0.0, NormVel_X000: 0.0, NormVel_X001: 0.0, MoveSpeed_X000: 0.0, MoveSpeed_X001: 0.0, ContactParts: 0, IsStanding: false, IsMultiplayer: false, PhysicsType: 0, GameModeType: 0, SituationType: 0 } in FC26.<br/>
		/// </remarks>
		IPreviewPlannedPathContactPartitionGroup PPContactPartitionGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
