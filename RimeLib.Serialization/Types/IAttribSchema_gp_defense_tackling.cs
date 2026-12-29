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
	/// AttribSchema_gp_defense_tackling, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IAttribSchema_gp_defense_tackling :
		IAttribSchema
	{
		/// <summary>
		/// The type of AttribSchema_gp_defense_tackling.Tackle_HardEffortTicksToExit, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from FC25.<br/>
		/// IFloatCurve?: 'FloatCurve' from FC26.<br/>
		/// </remarks>
		public union Tackle_HardEffortTicksToExitUnion(int, IFloatCurve?);

		/// <summary>
		/// The type of AttribSchema_gp_defense_tackling.Tackle_StandEffortTicksToExit, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from FC25.<br/>
		/// IFloatCurve?: 'FloatCurve' from FC26.<br/>
		/// </remarks>
		public union Tackle_StandEffortTicksToExitUnion(int, IFloatCurve?);

		/// <remarks>
		/// Tackle_StandForceTackleTicks: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_StandForceTackleTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_Stand_MaxDistance: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_Stand_MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_HardSlide_InterceptRelevantDistance: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_HardSlide_InterceptRelevantDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_Slide_MinDistance: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_Slide_MinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_Hard_MaxAngle: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_Hard_MaxAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_Slide_MaxDistance: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_Slide_MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_Stand_MinDistance: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_Stand_MinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_Hard_MaxDistance: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_Hard_MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BlockMinimumContactTimeVsAttribute: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BlockMinimumContactTimeVsAttribute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_StealForceTackleTicks: 'FloatCurve' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IFloatCurve? Tackle_StealForceTackleTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_SlideTicksToLookAhead: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_SlideTicksToLookAhead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_SlideLaunchEffortTicks: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_SlideLaunchEffortTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_StandTicksToLookAhead: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_StandTicksToLookAhead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_StealLaunchEffortTicks: 'FloatCurve' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IFloatCurve? Tackle_StealLaunchEffortTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_SlideForceTackleTicks: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_SlideForceTackleTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_OutForCornerScore: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_OutForCornerScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_Slide_MaxAngle: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_Slide_MaxAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_OutForThrowScore: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_OutForThrowScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_Slide_Distance: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_Slide_Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_Stand_MaxAngle: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_Stand_MaxAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_Hard_MinDistance: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_Hard_MinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_OutForGoalKickScore: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_OutForGoalKickScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_AutoTackle_TicksToLookAhead: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_AutoTackle_TicksToLookAhead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_StandLaunchEffortTicks: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_StandLaunchEffortTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_HardSlide_MaxAngle: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_BallOut_HardSlide_MaxAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_SlideDistanceAfterAutoSwitch: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_SlideDistanceAfterAutoSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_AutoTackle_Offset: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_AutoTackle_Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_OutOfPenaltyArea: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_OutOfPenaltyArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_GoalAreaOrDirection: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_GoalAreaOrDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_StandThroughDribbler: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in FC25.<br/>
		/// </remarks>
		float Tackle_BallOut_StandThroughDribbler
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_HardSlide_DistanceCount: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int Tackle_BallOut_HardSlide_DistanceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_HardSlide_TeammateCloserScore: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int Tackle_BallOut_HardSlide_TeammateCloserScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_DistanceFromGoalOutside: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_DistanceFromGoalOutside
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_StopsBall_BestReach: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_StopsBall_BestReach
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_HardSlide_TargetRadius: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_HardSlide_TargetRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_DribblerPath: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in FC25.<br/>
		/// </remarks>
		float Tackle_BallOut_DribblerPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_StandSlowerBall: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in FC25.<br/>
		/// </remarks>
		float Tackle_BallOut_StandSlowerBall
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_SlideLowSpeedDelta: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_SlideLowSpeedDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_DribblerPathAngle: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in FC25.<br/>
		/// </remarks>
		float Tackle_BallOut_DribblerPathAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_Slide_MaxPowerTicks: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in FC25.<br/>
		/// </remarks>
		float Tackle_BallOut_Slide_MaxPowerTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_StandMaxTouchPositionDelta: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_StandMaxTouchPositionDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_InAirEffortDistance: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_InAirEffortDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_SlideFacingThreshold: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_SlideFacingThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_HardSlide_OutForThrowScore: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int Tackle_BallOut_HardSlide_OutForThrowScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_MedianTargetSize: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_MedianTargetSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_InstantEffortMinDistance: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_InstantEffortMinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_AutoTackle_PossessionDisabledTicks: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_AutoTackle_PossessionDisabledTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_HardSlide_MaxDistance: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_HardSlide_MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_AutoTackle_AngleLimit: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in FC25.<br/>
		/// </remarks>
		float Tackle_AutoTackle_AngleLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_OpponentFootAvoidance_AlwaysEnableAttrThreshold_StandTackle: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_OpponentFootAvoidance_AlwaysEnableAttrThreshold_StandTackle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_HookSlideBallOutRotation: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in FC25.<br/>
		/// </remarks>
		float Tackle_HookSlideBallOutRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_FromBehindAngle: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_FromBehindAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_HardModifier_LateLimit: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int Tackle_HardModifier_LateLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_TieringAdj: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_TieringAdj
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_HardEffortTicksToExit: 'Int32' in FC25, 'FloatCurve' in FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		Tackle_HardEffortTicksToExitUnion Tackle_HardEffortTicksToExit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_HardSlide_OutForCornerScore: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int Tackle_BallOut_HardSlide_OutForCornerScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_InAirTackleLookAheadBonus: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_InAirTackleLookAheadBonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_StandThroughDribblerAngle: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in FC25.<br/>
		/// </remarks>
		float Tackle_BallOut_StandThroughDribblerAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_HardModifier_EarlyLimit: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int Tackle_HardModifier_EarlyLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_ForceToGroundMaxHeight: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_ForceToGroundMaxHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_StandEffortTicksToExit: 'Int32' in FC25, 'FloatCurve' in FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		Tackle_StandEffortTicksToExitUnion Tackle_StandEffortTicksToExit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_SlideMaxTouchPositionDelta: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_SlideMaxTouchPositionDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_StopsBall_OppSpeed: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_StopsBall_OppSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_VisionModifierIcon: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_VisionModifierIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_HardSlide_OutForGoalKickScore: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int Tackle_BallOut_HardSlide_OutForGoalKickScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_Threshold: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_Threshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_InstantEffortMaxDistance: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_InstantEffortMaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_EffortToAutoDelay: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int Tackle_EffortToAutoDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_Slide_AngleRange: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_Slide_AngleRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_StandDribblerStumble: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in FC25.<br/>
		/// </remarks>
		float Tackle_BallOut_StandDribblerStumble
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_AutoTackle_MaxMajorRadius: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in FC25.<br/>
		/// </remarks>
		float Tackle_AutoTackle_MaxMajorRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_VisionModifierTrait: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_VisionModifierTrait
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_HardSlide_IntoPenaltyArea: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int Tackle_BallOut_HardSlide_IntoPenaltyArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_AutoTackle_MinorRadius: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in FC25.<br/>
		/// </remarks>
		float Tackle_AutoTackle_MinorRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_HardSlide_MaxRelevantDistance: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_HardSlide_MaxRelevantDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_InstantEffortTouchTime: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_InstantEffortTouchTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_OpponentFootAvoidance_AlwaysEnableAttrThreshold_SlideTackle: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_OpponentFootAvoidance_AlwaysEnableAttrThreshold_SlideTackle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_MinHookSlideContextAngle: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in FC25.<br/>
		/// </remarks>
		float Tackle_MinHookSlideContextAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_SlideTicksAfterAutoSwitch: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int Tackle_SlideTicksAfterAutoSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_IntoPenaltyArea: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_IntoPenaltyArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_Slide_PenaltyMargin: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_Slide_PenaltyMargin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_AutoTackle_PossessionSustainedTicks: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Tackle_AutoTackle_PossessionSustainedTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_FromBehindvsPlayerAttribute: 'FloatCurve' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_FromBehindvsPlayerAttribute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_EnablePhysicsTouchBallClippingLogic: 'Boolean[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<bool> Tackle_EnablePhysicsTouchBallClippingLogic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_AutoTackle_Reach: 'FloatCurve' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IFloatCurve? Tackle_AutoTackle_Reach
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_PersonalityBadDefenderMaxValue: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float Tackle_PersonalityBadDefenderMaxValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_StandBallOverrun: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_StandBallOverrun
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallProtectedAdjEnforcer: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float Tackle_BallProtectedAdjEnforcer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallOut_StopsBall_BallSpeed: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float Tackle_BallOut_StopsBall_BallSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_BallProtectedAdj: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float Tackle_BallProtectedAdj
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_FromBehindMaxApproachAngle: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float Tackle_FromBehindMaxApproachAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_EffortForgiveness_Distance: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float Tackle_EffortForgiveness_Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_PersonalityTopDefenderMinValue: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float Tackle_PersonalityTopDefenderMinValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_EnableAutoOnPhysical: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool Tackle_EnableAutoOnPhysical
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tackle_StandFromBeindConvertToEffort: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool Tackle_StandFromBeindConvertToEffort
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
