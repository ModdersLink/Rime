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
	/// blocking, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface Iblocking :
		IAttribsysDataAsset
	{
		/// <summary>
		/// The type of blocking.defensivemove_prediction_time, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Madden25.<br/>
		/// IFloatCurve?: 'FloatCurve' from Madden26.<br/>
		/// </remarks>
		public union defensivemove_prediction_timeUnion(float, IFloatCurve?);

		/// <summary>
		/// The type of blocking.defensivemove_prediction_time_qb_contain, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Madden25.<br/>
		/// IFloatCurve?: 'FloatCurve' from Madden26.<br/>
		/// </remarks>
		public union defensivemove_prediction_time_qb_containUnion(float, IFloatCurve?);

		/// <summary>
		/// The type of blocking.defensivemove_prediction_time_scrambling, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Madden25.<br/>
		/// IFloatCurve?: 'FloatCurve' from Madden26.<br/>
		/// </remarks>
		public union defensivemove_prediction_time_scramblingUnion(float, IFloatCurve?);

		/// <summary>
		/// The type of blocking.defensivemove_prediction_time_outside_run, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Madden25.<br/>
		/// IFloatCurve?: 'FloatCurve' from Madden26.<br/>
		/// </remarks>
		public union defensivemove_prediction_time_outside_runUnion(float, IFloatCurve?);

		/// <remarks>
		/// defensivemove_runblock_startatloco_initial_timer_allpro: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_runblock_startatloco_initial_timer_allpro
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassBlockSlider_DefMoveChanceBonus: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassBlockSlider_DefMoveChanceBonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassProtection_RBProgressionTime: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassProtection_RBProgressionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRushMechanic_ChanceToAttemptMoveWhenMovesDepleted: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRushMechanic_ChanceToAttemptMoveWhenMovesDepleted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachTackle_MaxTime_DefAwrVsOffStr: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? ReachTackle_MaxTime_DefAwrVsOffStr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_timer_interval_allpro: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_timer_interval_allpro
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachTackle_BrokenChance_DefStrVsBCTruck: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? ReachTackle_BrokenChance_DefStrVsBCTruck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CannedBlockChanceToPlayForDefender: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? CannedBlockChanceToPlayForDefender
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_runblock_initial_timer_allpro: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_runblock_initial_timer_allpro
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingDisengage_RatingDeltaToDisengageAngleRunBlocking: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockingDisengage_RatingDeltaToDisengageAngleRunBlocking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_runblock_startatloco_initial_timer_rookie: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_runblock_startatloco_initial_timer_rookie
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRushMechanic_ChanceToAttackOtherSideOfBlocker: 'IntendedSideMaxResistance' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { IntendedMaxResistance: null } in Madden25, Madden26.<br/>
		/// </remarks>
		IIntendedSideMaxResistance PassRushMechanic_ChanceToAttackOtherSideOfBlocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// blocking_RunBlockUserControlledBonusByDifficultyLevel: 'Float32[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<float> blocking_RunBlockUserControlledBonusByDifficultyLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_passblock_initial_timer_allpro: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_passblock_initial_timer_allpro
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// No_Blockee_Speed: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? No_Blockee_Speed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// blocking_Pass_Disengage_TeamSkillBaseAngle: 'Float32[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<float> blocking_Pass_Disengage_TeamSkillBaseAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// pass_rush_counter_move_window_bonus: 'Float32[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<float> pass_rush_counter_move_window_bonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_timer_interval_allmadden: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_timer_interval_allmadden
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassProtection_CommitTimeForEmptyBlock: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassProtection_CommitTimeForEmptyBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreplayTargeting_BackfieldChanceForEnhancedAwareness: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PreplayTargeting_BackfieldChanceForEnhancedAwareness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassBlockSlider_DefMoveTimerBonus: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassBlockSlider_DefMoveTimerBonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassProtection_CommitTimeForManBlock: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassProtection_CommitTimeForManBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassBlockSlider_CannedChanceBonus: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassBlockSlider_CannedChanceBonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_ChanceToPlayNonEngagedMoveDefBack: 'FloatCurve' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IFloatCurve? PassRush_ChanceToPlayNonEngagedMoveDefBack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_passblock_initial_timer_rookie: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_passblock_initial_timer_rookie
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// user_block_and_release_delay_time_rating_factor: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? user_block_and_release_delay_time_rating_factor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// blocking_Run_Disengage_TeamSkillBaseAngle: 'Float32[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<float> blocking_Run_Disengage_TeamSkillBaseAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_runblock_startatloco_initial_timer_allmadden: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_runblock_startatloco_initial_timer_allmadden
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachTackle_BrokenChanceMod_BlockerStr: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? ReachTackle_BrokenChanceMod_BlockerStr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// sealblock_60_degree_turn_curve_from_disparity: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? sealblock_60_degree_turn_curve_from_disparity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_passblock_initial_timer_allmadden: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_passblock_initial_timer_allmadden
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_ChanceToPlayNonEngagedMove: 'FloatCurve' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IFloatCurve? PassRush_ChanceToPlayNonEngagedMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRushMechanic_MaximumBlockerSideResistance: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRushMechanic_MaximumBlockerSideResistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CannedBlockChanceToPlayForBlocker: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? CannedBlockChanceToPlayForBlocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_runblock_startatloco_initial_timer_pro: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_runblock_startatloco_initial_timer_pro
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_passblock_initial_timer_pro: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_passblock_initial_timer_pro
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRushMechanic_ChanceToConsiderAttackingOtherSideOfBlocker: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRushMechanic_ChanceToConsiderAttackingOtherSideOfBlocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachTackle_AttemptChanceMod_DefStr: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? ReachTackle_AttemptChanceMod_DefStr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRushMechanic_MaximumBlockerTotalResistancePool: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRushMechanic_MaximumBlockerTotalResistancePool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreplayTargeting_LinemanChanceForEnhancedAwareness: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PreplayTargeting_LinemanChanceForEnhancedAwareness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_runblock_initial_timer_pro: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_runblock_initial_timer_pro
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_InitialTimer_StrongBlocker_HardNerfChanceCurve: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_InitialTimer_StrongBlocker_HardNerfChanceCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_passblock_initial_timer_play_action_passing_down_mod: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_passblock_initial_timer_play_action_passing_down_mod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassBlockSlider_PocketTimerBonus: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassBlockSlider_PocketTimerBonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// blocking_CannedAnim_Disengage_TeamSkillBaseAngle: 'Float32[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<float> blocking_CannedAnim_Disengage_TeamSkillBaseAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_passblock_initial_timer_play_action_pass_commit_mod: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_passblock_initial_timer_play_action_pass_commit_mod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// sealblock_45_degree_turn_curve_from_disparity: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? sealblock_45_degree_turn_curve_from_disparity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// No_Blockee_Speed_Y_Modifier: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? No_Blockee_Speed_Y_Modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_timer_interval_rookie: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_timer_interval_rookie
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_timer_interval_pro: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_timer_interval_pro
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachTackle_AttemptChance_DefAwrVsOffStr: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? ReachTackle_AttemptChance_DefAwrVsOffStr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachTackle_UserControl_RatingBoostByDifficultyLevel: 'Float32[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<float> ReachTackle_UserControl_RatingBoostByDifficultyLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassProtection_CommitTimeForSlideBlock: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassProtection_CommitTimeForSlideBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRushMechanic_MaximumDefensiveMoveAttempts: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRushMechanic_MaximumDefensiveMoveAttempts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_runblock_initial_timer_rookie: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_runblock_initial_timer_rookie
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_runblock_initial_timer_allmadden: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_runblock_initial_timer_allmadden
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// sealblock_90_degree_turn_curve_from_disparity: 'FloatCurve' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFloatCurve? sealblock_90_degree_turn_curve_from_disparity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunBlockInitMoveD1Pos: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 RunBlockInitMoveD1Pos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GuardQuickPassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 GuardQuickPassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterQuickPassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 CenterQuickPassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TackleQuickPassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 TackleQuickPassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TackleAnglePassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 TackleAnglePassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TackleVerticalPassSet_WithTE: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 TackleVerticalPassSet_WithTE
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunBlockInitMoveD1Neg: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 RunBlockInitMoveD1Neg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TightEndVerticalPassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 TightEndVerticalPassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunBlockInitMoveD8: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 RunBlockInitMoveD8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterHBScreenPassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 CenterHBScreenPassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionTackleDifference: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 PositionTackleDifference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunBlockInitMoveD3: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 RunBlockInitMoveD3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TightEndQuickPassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 TightEndQuickPassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GuardAnglePassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 GuardAnglePassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GuardVerticalPassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 GuardVerticalPassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GuardHBScreenPassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 GuardHBScreenPassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterVerticalPassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 CenterVerticalPassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionCenterDifference: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 PositionCenterDifference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunBlockInitMoveD7: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 RunBlockInitMoveD7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TackleHBScreenPassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 TackleHBScreenPassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TightEndHBScreenPassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 TightEndHBScreenPassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionGuardDifference: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 PositionGuardDifference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TackleVerticalPassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 TackleVerticalPassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionTightEndDifference: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 PositionTightEndDifference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterAnglePassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 CenterAnglePassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunBlockInitMoveD2: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 RunBlockInitMoveD2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TightEndAnglePassSet: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 TightEndAnglePassSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PocketCenter_DefaultOffset: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PocketCenter_DefaultOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_prediction_time: 'Float32' in Madden25, 'FloatCurve' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: 0.0 in Madden25.<br/>
		/// </remarks>
		defensivemove_prediction_timeUnion defensivemove_prediction_time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassProtection_EmptyProtectionTimeToIgnorePastLOS: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PassProtection_EmptyProtectionTimeToIgnorePastLOS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachTackle_AngleRequiringTieBreaker: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float ReachTackle_AngleRequiringTieBreaker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_user_timer_modifier: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_user_timer_modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerThreatConeDistance: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 20.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float BlockerThreatConeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_runblock_startatloco_initial_timer_fbdive_modifier: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_runblock_startatloco_initial_timer_fbdive_modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeverageThresholdTackle: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.4 in Madden25, Madden26.<br/>
		/// </remarks>
		float LeverageThresholdTackle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_db_rating_dist_x: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_db_rating_dist_x
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerRunIntoBlockerCheckImpactRadius: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.5 in Madden25, Madden26.<br/>
		/// </remarks>
		float BlockerRunIntoBlockerCheckImpactRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blocking_BC_Path_Cross_TimeCheckMinDist: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float Blocking_BC_Path_Cross_TimeCheckMinDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_passblock_initial_timer_elite_blocker_trait: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_passblock_initial_timer_elite_blocker_trait
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingDisengage_PassRushQBPocketCenterXDistToUseScramblingDisengageAngle: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 2.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float BlockingDisengage_PassRushQBPocketCenterXDistToUseScramblingDisengageAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PocketCenter_AngleOffset: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PocketCenter_AngleOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// pass_rush_threat_distance_deep: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float pass_rush_threat_distance_deep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawPassBlockingDownFieldWaitTime: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float DrawPassBlockingDownFieldWaitTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_InitialTimer_WeakBlocker_DefenderWeaker_ScaleModifier: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_InitialTimer_WeakBlocker_DefenderWeaker_ScaleModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactableDistanceToBC: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 5.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float ReactableDistanceToBC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostSnapDelayAdjustment_OC: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.5 in Madden25, Madden26.<br/>
		/// </remarks>
		float PostSnapDelayAdjustment_OC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// leadblock_bonus_previous_target: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float leadblock_bonus_previous_target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeverageThresholdGuard: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.3 in Madden25, Madden26.<br/>
		/// </remarks>
		float LeverageThresholdGuard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerDistanceBehindBC: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float BlockerDistanceBehindBC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cleanthepocket_max_number_of_occurrences_per_play: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int cleanthepocket_max_number_of_occurrences_per_play
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QBContainZoneWidth: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 6.5 in Madden25, Madden26.<br/>
		/// </remarks>
		float QBContainZoneWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// blocking_Disengage_KickReturnMinAngle: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float blocking_Disengage_KickReturnMinAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cutblock_chance_passblock_backfieldblocker_targetislineman: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float cutblock_chance_passblock_backfieldblocker_targetislineman
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachTackle_MinTimeBetweenRandomRolls: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float ReachTackle_MinTimeBetweenRandomRolls
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeadBlock_DistanceToCloseOnTarget: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float LeadBlock_DistanceToCloseOnTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PocketCenter_BackfieldBuffer: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 4.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PocketCenter_BackfieldBuffer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_InitialTimer_StrongBlocker_SoftTimerNerf: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_InitialTimer_StrongBlocker_SoftTimerNerf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_prediction_time_force: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_prediction_time_force
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cutblock_allowed_threshold: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float cutblock_allowed_threshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GetEngage_ObstructedPathWidth: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float GetEngage_ObstructedPathWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cutblock_chance_leadblocker: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float cutblock_chance_leadblocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// punt_turn_speed: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float punt_turn_speed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRushMechanic_AbilityIncreaseBlockerResistanceStartAmount: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1 in Madden25, Madden26.<br/>
		/// </remarks>
		int PassRushMechanic_AbilityIncreaseBlockerResistanceStartAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_beatblocker_max_yards_from_target_before_giveup: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_beatblocker_max_yards_from_target_before_giveup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QB_Runblock_Time: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float QB_Runblock_Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CannedBlockMinimumNumberOfCPURushers: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int CannedBlockMinimumNumberOfCPURushers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_runblock_initial_timer_fullbackdive: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_runblock_initial_timer_fullbackdive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// pass_rush_threat_distance_quick: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float pass_rush_threat_distance_quick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserControlBlocker_EarlyExit_MinAngleDiffDegrees: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float UserControlBlocker_EarlyExit_MinAngleDiffDegrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_prediction_time_qb_contain: 'Float32' in Madden25, 'FloatCurve' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: 0.0 in Madden25.<br/>
		/// </remarks>
		defensivemove_prediction_time_qb_containUnion defensivemove_prediction_time_qb_contain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// pass_rush_threat_upfield_angle: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float pass_rush_threat_upfield_angle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassProtection_PassRushThreatDistanceTimeAfterSnap: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PassProtection_PassRushThreatDistanceTimeAfterSnap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// engaged_handoff_max_handoff_distance: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float engaged_handoff_max_handoff_distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerAwarnessOriginalTargetTimeDiff: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.4 in Madden25, Madden26.<br/>
		/// </remarks>
		float BlockerAwarnessOriginalTargetTimeDiff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_prediction_time_special_teams_conservative: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_prediction_time_special_teams_conservative
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cutblock_chance_passblock_lineman_quickpass: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float cutblock_chance_passblock_lineman_quickpass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cutblock_chance_passblock_backfieldblocker: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float cutblock_chance_passblock_backfieldblocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cutblock_chance_runblock_lineman_targetoutsidebox: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float cutblock_chance_runblock_lineman_targetoutsidebox
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassProtection_PassRushThreatDistanceReduction: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 4.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PassProtection_PassRushThreatDistanceReduction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenBlocking_MaxTurnAngleForTarget: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float ScreenBlocking_MaxTurnAngleForTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// No_Blockee_Behind_Ballcarrier_Threat_Range: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float No_Blockee_Behind_Ballcarrier_Threat_Range
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blocking_BC_Path_Cross_Do_Check_Dist: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float Blocking_BC_Path_Cross_Do_Check_Dist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// punt_turn_distance_squared: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float punt_turn_distance_squared
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blocking_BC_Path_Cross_Front_Buffer: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float Blocking_BC_Path_Cross_Front_Buffer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_movingtowards_blocker_very_near_distance: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_movingtowards_blocker_very_near_distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_beatblocker_facingdiff_before_giveup: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_beatblocker_facingdiff_before_giveup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// No_Blockee_Match_BC_Speed_Dist: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float No_Blockee_Match_BC_Speed_Dist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_InitialTimer_WeakBlocker_DefenderWeaker_Threshold: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int defensivemove_InitialTimer_WeakBlocker_DefenderWeaker_Threshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeadBlock_FutureTimeStep: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float LeadBlock_FutureTimeStep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// pass_rush_lane_sort_pos: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float pass_rush_lane_sort_pos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_InitialTimer_WeakBlocker_DefenderStronger_Threshold: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int defensivemove_InitialTimer_WeakBlocker_DefenderStronger_Threshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// stackedDefenderDistFromBall: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 3.2 in Madden25, Madden26.<br/>
		/// </remarks>
		float stackedDefenderDistFromBall
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_ContainMaxInsideDegreesFromUpfield: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, 15.0 in Madden26.<br/>
		/// </remarks>
		float PassRush_ContainMaxInsideDegreesFromUpfield
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_targetcrossLOS_predictiontime: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.5 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_targetcrossLOS_predictiontime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerRunIntoBlockerCheckTimeThresh: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.3 in Madden25, Madden26.<br/>
		/// </remarks>
		float BlockerRunIntoBlockerCheckTimeThresh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// engaged_handoff_max_handoff_distance_playaction: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float engaged_handoff_max_handoff_distance_playaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// score_last_blocked_player: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float score_last_blocked_player
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blocking_BC_Path_Cross_Back_Buffer: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float Blocking_BC_Path_Cross_Back_Buffer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerThreatConeYOffset: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float BlockerThreatConeYOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerAwarnessConeDistance: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 3.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float BlockerAwarnessConeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeverageThresholdCenter: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.2 in Madden25, Madden26.<br/>
		/// </remarks>
		float LeverageThresholdCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeadBlock_MultiGapSlowDownSpeed: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float LeadBlock_MultiGapSlowDownSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cutblock_bc_distance_threshold: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 4.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float cutblock_bc_distance_threshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// blocking_Pass_Disengage_Angle_QBScrambling: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float blocking_Pass_Disengage_Angle_QBScrambling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_dl_rating_dist_x: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_dl_rating_dist_x
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// edge_contain_user_wait_time: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float edge_contain_user_wait_time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QBContainZoneOffset: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float QBContainZoneOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassProtection_PreplayInvalidationTimeForFullSlide: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PassProtection_PreplayInvalidationTimeForFullSlide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_InitialTimer_HurryUp_NotSetPenalty: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.5 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_InitialTimer_HurryUp_NotSetPenalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// pass_rush_threat_retarget_angle_tackle_bonus: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float pass_rush_threat_retarget_angle_tackle_bonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HatBox_Depth: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 5.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float HatBox_Depth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngleToConsiderDownfield: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 90.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float AngleToConsiderDownfield
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cutblock_chance_passblock_backfieldblocker_playaction: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float cutblock_chance_passblock_backfieldblocker_playaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blocking_BC_Path_Cross_TimeCheckMaxDist: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float Blocking_BC_Path_Cross_TimeCheckMaxDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_user_initial_timer_modifier: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_user_initial_timer_modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_InitialTimer_WeakBlocker_DefenderStronger_ScaleModifier: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_InitialTimer_WeakBlocker_DefenderStronger_ScaleModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// block_and_release_min_distance: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float block_and_release_min_distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// leadblock_bonus_angle: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float leadblock_bonus_angle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// blocking_OutsidePassRush_QBYThreshold: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float blocking_OutsidePassRush_QBYThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// sealblock_y_distance_diff_before_sealing: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float sealblock_y_distance_diff_before_sealing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_lb_rating_dist_x: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_lb_rating_dist_x
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// No_Blockee_Behind_BC_Dist: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float No_Blockee_Behind_BC_Dist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// stackedDefenderRangeY: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 4.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float stackedDefenderRangeY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_targeting_engagement_factor: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.25 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_targeting_engagement_factor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cutblock_chance_passblock_backfieldblocker_squeezeactive: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float cutblock_chance_passblock_backfieldblocker_squeezeactive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_InitialTimer_WeakBlocker_DefenderWeaker_FlatModifier: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_InitialTimer_WeakBlocker_DefenderWeaker_FlatModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeadBlock_DefenderDistanceToGap: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float LeadBlock_DefenderDistanceToGap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChipBlock_ThreatDetectionRadius: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float ChipBlock_ThreatDetectionRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_InitialTimer_StrongBlocker_HardTimerNerf: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_InitialTimer_StrongBlocker_HardTimerNerf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerThreatConeFOV: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 45.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float BlockerThreatConeFOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRushMechanic_DefensiveMoveAttemptsRecoupedTimeout: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int PassRushMechanic_DefensiveMoveAttemptsRecoupedTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_runblock_startatloco_initial_timer_outsidezone_modifier: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_runblock_startatloco_initial_timer_outsidezone_modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreThrowValidPastLOSDistOffset: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 3.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PreThrowValidPastLOSDistOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// pass_rush_threat_distance_medium: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float pass_rush_threat_distance_medium
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenBlocking_MaxBlockTimeBeforeDisengage: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float ScreenBlocking_MaxBlockTimeBeforeDisengage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cutblock_allowed_boxXFromTackles: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 2.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float cutblock_allowed_boxXFromTackles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingDisengage_Ballcarrier_Downfield_Distance_For_Giveup: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 20.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float BlockingDisengage_Ballcarrier_Downfield_Distance_For_Giveup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassBlockSwitch_MaxRunBlockerDownfieldDist: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PassBlockSwitch_MaxRunBlockerDownfieldDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HatBox_CenterWidth_Backfield: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float HatBox_CenterWidth_Backfield
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRushMechanic_DefensiveMoveAttemptsRecoupedHalftime: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int PassRushMechanic_DefensiveMoveAttemptsRecoupedHalftime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blocking_BlowUpBlock_MinDistAwayFromBC: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float Blocking_BlowUpBlock_MinDistAwayFromBC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// sealblock_turning_buffer: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float sealblock_turning_buffer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_movingtowards_blocker_near_distance: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_movingtowards_blocker_near_distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostSnapDelayAdjustment_DC: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.5 in Madden25, Madden26.<br/>
		/// </remarks>
		float PostSnapDelayAdjustment_DC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PocketCenter_VerticalOffset: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PocketCenter_VerticalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// block_and_release_max_defensive_move_timer: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float block_and_release_max_defensive_move_timer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// stackedDefenderRangeX: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 2.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float stackedDefenderRangeX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenBlocking_MaxYDistPullerCanTarget: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float ScreenBlocking_MaxYDistPullerCanTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PocketCenter_DefaultQBWeighting: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PocketCenter_DefaultQBWeighting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cleanthepocket_start_timer: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float cleanthepocket_start_timer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// blocking_Pass_Disengage_MaxTimeBallInAirForDisengage: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float blocking_Pass_Disengage_MaxTimeBallInAirForDisengage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachTackle_DefReachDist: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float ReachTackle_DefReachDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_beatblocker_giveup_timer: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_beatblocker_giveup_timer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BCAngleToEndzone: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float BCAngleToEndzone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_movingtowards_blocker_angle: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_movingtowards_blocker_angle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerAwarnessConeFOV: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 38.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float BlockerAwarnessConeFOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cutblock_chance_passblock_lineman_screen: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float cutblock_chance_passblock_lineman_screen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_movingtowards_blocker_distance: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_movingtowards_blocker_distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvalidateBlockerTargetTimeDiffThresh: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.5 in Madden25, Madden26.<br/>
		/// </remarks>
		float InvalidateBlockerTargetTimeDiffThresh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_runblock_startatloco_initial_timer_iso_modifier: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_runblock_startatloco_initial_timer_iso_modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DoubleTeamID_MinimumTimeInBlock: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float DoubleTeamID_MinimumTimeInBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// pass_rush_threat_predict_time: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float pass_rush_threat_predict_time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_movingtowards_blocker_near_angle: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_movingtowards_blocker_near_angle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_prediction_time_scrambling: 'Float32' in Madden25, 'FloatCurve' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: 0.0 in Madden25.<br/>
		/// </remarks>
		defensivemove_prediction_time_scramblingUnion defensivemove_prediction_time_scrambling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cutblock_chance_runblock_lineman_backside: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float cutblock_chance_runblock_lineman_backside
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_movingtowards_velocity_vs_ball_dir: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_movingtowards_velocity_vs_ball_dir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HatBox_XPad: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float HatBox_XPad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachTackle_RatingDisparityToAttemptReach: 'Float32' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0.0 in Madden25.<br/>
		/// </remarks>
		float ReachTackle_RatingDisparityToAttemptReach
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_preengage_avoid_angle: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_preengage_avoid_angle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QBContainZoneDepth: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 4.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float QBContainZoneDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// passblock_movingtowards_blocker_score_factor: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float passblock_movingtowards_blocker_score_factor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// blocking_RunBlockTimeToIgnoreReadOptionDefender: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float blocking_RunBlockTimeToIgnoreReadOptionDefender
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_initial_timer_no_pass_situation_playaction_trickpass_modifier: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.5 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_initial_timer_no_pass_situation_playaction_trickpass_modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_InitialTimer_WeakBlocker_Threshold: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int defensivemove_InitialTimer_WeakBlocker_Threshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_InitialTimer_WeakBlocker_DefenderStronger_FlatModifier: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_InitialTimer_WeakBlocker_DefenderStronger_FlatModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// leadblock_bonus_in_angle: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float leadblock_bonus_in_angle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_InitialTimer_StrongBlocker_Threshold: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int defensivemove_InitialTimer_StrongBlocker_Threshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRushMechanic_AbilityIncreaseBlockerResistancePool: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1 in Madden25, Madden26.<br/>
		/// </remarks>
		int PassRushMechanic_AbilityIncreaseBlockerResistancePool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PocketCenter_BackfieldBuffer_XClamp: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 2.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PocketCenter_BackfieldBuffer_XClamp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PocketCenter_ShotgunQBWeighting: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PocketCenter_ShotgunQBWeighting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassProtection_PreplayInvalidationTimeForHalfSlide: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.5 in Madden25, Madden26.<br/>
		/// </remarks>
		float PassProtection_PreplayInvalidationTimeForHalfSlide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_prediction_time_outside_run: 'Float32' in Madden25, 'FloatCurve' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: 0.0 in Madden25.<br/>
		/// </remarks>
		defensivemove_prediction_time_outside_runUnion defensivemove_prediction_time_outside_run
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FovUpfieldClamp: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 20.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float FovUpfieldClamp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_preengage_avoid_distance: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float defensivemove_preengage_avoid_distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// cutblock_allowed_boxYFromLOS: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 5.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float cutblock_allowed_boxYFromLOS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawPassBlockingDownFieldAngleTolerance: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float DrawPassBlockingDownFieldAngleTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenderThreatRadius: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1.1 in Madden25, Madden26.<br/>
		/// </remarks>
		float DefenderThreatRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassBlockSwitch_MaxTargetDownfieldDist: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 5.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PassBlockSwitch_MaxTargetDownfieldDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// impactblock_pullblocker_ratingdifference: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 10.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float impactblock_pullblocker_ratingdifference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// pass_rush_threat_retarget_angle: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float pass_rush_threat_retarget_angle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRushMechanic_DefensiveMoveAttemptsRecoupedQuarterEnd: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int PassRushMechanic_DefensiveMoveAttemptsRecoupedQuarterEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeverageThresholdTightEnd: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.4 in Madden25, Madden26.<br/>
		/// </remarks>
		float LeverageThresholdTightEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostSnapDelayAdjustment_HC: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PostSnapDelayAdjustment_HC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PocketCenter_QuickOffset: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PocketCenter_QuickOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HatBox_CenterWidth_Defender: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float HatBox_CenterWidth_Defender
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UntangleTargets: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26.<br/>
		/// </remarks>
		bool UntangleTargets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreplayTargeting_CanLinemanUseEnhancedAwareness: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool PreplayTargeting_CanLinemanUseEnhancedAwareness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// wait_for_timer: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26.<br/>
		/// </remarks>
		bool wait_for_timer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetTargetsOnBCChange: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26.<br/>
		/// </remarks>
		bool ResetTargetsOnBCChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerAwarnessConeEnabled: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26.<br/>
		/// </remarks>
		bool BlockerAwarnessConeEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreplayTargeting_CanBackfieldUseEnhancedAwareness: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool PreplayTargeting_CanBackfieldUseEnhancedAwareness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerRunIntoBlockerCheckEnabled: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26.<br/>
		/// </remarks>
		bool BlockerRunIntoBlockerCheckEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TiltThreatConeEnabled: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26.<br/>
		/// </remarks>
		bool TiltThreatConeEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// shouldDisableRunBlockGiveup: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool shouldDisableRunBlockGiveup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// shouldAllowGapPlay: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26.<br/>
		/// </remarks>
		bool shouldAllowGapPlay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRushMechanic_ChanceToUseEffortPassRushMove: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRushMechanic_ChanceToUseEffortPassRushMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stunt_LooperChanceToPlayNonEngagedMove: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? Stunt_LooperChanceToPlayNonEngagedMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingDisengage_EdgeRusherDefenderOutLeveragedBallCarrierPositionPredictionTimer: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockingDisengage_EdgeRusherDefenderOutLeveragedBallCarrierPositionPredictionTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringTimerDelayNormal_Win: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockSteeringTimerDelayNormal_Win
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingDisengage_AngleBehindDefenderToDisengage: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockingDisengage_AngleBehindDefenderToDisengage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringTimerDelaySuper_Win: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockSteeringTimerDelaySuper_Win
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Punt_ChanceToPlayNonEngagedShed: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? Punt_ChanceToPlayNonEngagedShed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassBlock_TimeForTargetCrossingSwitch: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassBlock_TimeForTargetCrossingSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunFits_SecondaryChanceToPlayNonEngagedMove: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? RunFits_SecondaryChanceToPlayNonEngagedMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringTimerDelaySuper_Loss: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockSteeringTimerDelaySuper_Loss
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveSheds_DefenderMaxDistToBCToShedAgainstRunBlockerMuliplierPerSecond: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? DefensiveSheds_DefenderMaxDistToBCToShedAgainstRunBlockerMuliplierPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenderMovement_GapInfluenceOnDesiredMoveDirectionAgainstPassBlocker: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? DefenderMovement_GapInfluenceOnDesiredMoveDirectionAgainstPassBlocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringQBContainDefenderControlWeightBonus: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockSteeringQBContainDefenderControlWeightBonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveSheds_DefenderMaxDistToBCToNonengageShedAgainstRunBlocker: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? DefensiveSheds_DefenderMaxDistToBCToNonengageShedAgainstRunBlocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveSheds_DefenderMaxDistToBCToShedAgainstRunBlocker: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? DefensiveSheds_DefenderMaxDistToBCToShedAgainstRunBlocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_SecondaryChanceToPlayNonEngagedMove: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRush_SecondaryChanceToPlayNonEngagedMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunFits_LineBackersChanceToPlayNonEngagedMove: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? RunFits_LineBackersChanceToPlayNonEngagedMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringDefenderControlWeightIncreasePerSecond: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockSteeringDefenderControlWeightIncreasePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_DefLinemenChanceToPlayNonEngagedMovePower: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRush_DefLinemenChanceToPlayNonEngagedMovePower
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingDisengage_PassRushDisengageAngleRangeIncreasePerSecond: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockingDisengage_PassRushDisengageAngleRangeIncreasePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutLeveragedDefenderDisengage_DefenderMinDistToBallCarrierToDisengage: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? OutLeveragedDefenderDisengage_DefenderMinDistToBallCarrierToDisengage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// defensivemove_runcommit_against_passplay_initial_timer_delay: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? defensivemove_runcommit_against_passplay_initial_timer_delay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_ChanceToConsiderBullRushMove: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRush_ChanceToConsiderBullRushMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringDefenderControlWeightBasedOnDefenderAdvantage_PassBlock: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockSteeringDefenderControlWeightBasedOnDefenderAdvantage_PassBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_DefLinemenChanceToPlayNonEngagedMove: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRush_DefLinemenChanceToPlayNonEngagedMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingDisengage_DefenderOutLeveragedBallCarrierPositionPredictionTimer: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockingDisengage_DefenderOutLeveragedBallCarrierPositionPredictionTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringTimerDelayInvalid_Win: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockSteeringTimerDelayInvalid_Win
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stunt_PenetratorChanceToPlayNonEngagedMove: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? Stunt_PenetratorChanceToPlayNonEngagedMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingDisengage_DefenderOpenFieldDisengageAngleRange: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockingDisengage_DefenderOpenFieldDisengageAngleRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_ChanceToConsiderHammerMove: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRush_ChanceToConsiderHammerMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunFits_DefLinemenChanceToPlayNonEngagedMovePower: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? RunFits_DefLinemenChanceToPlayNonEngagedMovePower
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveSheds_EdgeRusherDefenderMaxDistToBCToShedAgainstRunBlocker: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? DefensiveSheds_EdgeRusherDefenderMaxDistToBCToShedAgainstRunBlocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_QBContainFacingPercentTowardsBC: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRush_QBContainFacingPercentTowardsBC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenderMovement_EdgeRusherGapInfluenceOnDesiredMoveDirectionAgainstRunBlocker: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? DefenderMovement_EdgeRusherGapInfluenceOnDesiredMoveDirectionAgainstRunBlocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenderMovement_OpenSpaceBetweenDefendersInfluenceOnDesiredMoveDirectionOnPassRush: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? DefenderMovement_OpenSpaceBetweenDefendersInfluenceOnDesiredMoveDirectionOnPassRush
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunFitsMechanic_ChanceToUseEffortDefensiveMove: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? RunFitsMechanic_ChanceToUseEffortDefensiveMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringDefenderControlWeightBasedOnDefenderAdvantage: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockSteeringDefenderControlWeightBasedOnDefenderAdvantage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingDisengage_DefenderInitialDisengageAngleRange: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockingDisengage_DefenderInitialDisengageAngleRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KickOff_ChanceToPlayNonEngagedShed: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? KickOff_ChanceToPlayNonEngagedShed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunFits_DefLinemenChanceToPlayNonEngagedMoveFinesse: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? RunFits_DefLinemenChanceToPlayNonEngagedMoveFinesse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenderMovement_GapInfluenceOnDesiredMoveDirectionAgainstRunBlocker: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? DefenderMovement_GapInfluenceOnDesiredMoveDirectionAgainstRunBlocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveSheds_DefenderWeightPercentForMaxShedDistance: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? DefensiveSheds_DefenderWeightPercentForMaxShedDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_ChanceToConsiderSpinMove: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRush_ChanceToConsiderSpinMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringTimerDelayNormal_Loss: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockSteeringTimerDelayNormal_Loss
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingDisengage_AngleRangeToPreventDisengages: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockingDisengage_AngleRangeToPreventDisengages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunFits_DefLinemenChanceToPlayNonEngagedMove: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? RunFits_DefLinemenChanceToPlayNonEngagedMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerRecognizeStunt_ChanceCurve: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockerRecognizeStunt_ChanceCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveSheds_EdgeRusherDefenderMaxDistToBCToNonengageShedAgainstRunBlocker: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? DefensiveSheds_EdgeRusherDefenderMaxDistToBCToNonengageShedAgainstRunBlocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_LineBackersChanceToPlayNonEngagedMove: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRush_LineBackersChanceToPlayNonEngagedMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_ChanceToConsiderSwimMove: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRush_ChanceToConsiderSwimMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_DefLinemenChanceToPlayNonEngagedMoveFinesse: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? PassRush_DefLinemenChanceToPlayNonEngagedMoveFinesse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteering_MinTimeToAllowControlSwapBasedOffNewControlDifference: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockSteering_MinTimeToAllowControlSwapBasedOffNewControlDifference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenderMovement_EdgeRusherGapInfluenceOnDesiredMoveDirectionAgainstPassBlocker: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? DefenderMovement_EdgeRusherGapInfluenceOnDesiredMoveDirectionAgainstPassBlocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingDisengage_Max_X_DistanceToBallCarrierToAllowOutLeveragedDefenderToDisengage: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? BlockingDisengage_Max_X_DistanceToBallCarrierToAllowOutLeveragedDefenderToDisengage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayAction_MaxBlockerDownfieldDistToSwitchToPassBlock: 'FloatCurve' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IFloatCurve? PlayAction_MaxBlockerDownfieldDistToSwitchToPassBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunFits_MinTimeInDuringPlayForDefenderOnBallToNonengagedShed: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.75 in Madden26.<br/>
		/// </remarks>
		float RunFits_MinTimeInDuringPlayForDefenderOnBallToNonengagedShed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringControlAIBonusForSuper_Win: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.15 in Madden26.<br/>
		/// </remarks>
		float BlockSteeringControlAIBonusForSuper_Win
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingReEngage_MinTimeForBlockerToReEngageDefender: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.3 in Madden26.<br/>
		/// </remarks>
		float BlockingReEngage_MinTimeForBlockerToReEngageDefender
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_FinesseMoveChanceIncreasePerSecond: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.15 in Madden26.<br/>
		/// </remarks>
		float PassRush_FinesseMoveChanceIncreasePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveSheds_StrengthRatingFactor: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.15 in Madden26.<br/>
		/// </remarks>
		float DefensiveSheds_StrengthRatingFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveMoves_ChanceToPlayFinesseMoveWithEliteRating: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.8 in Madden26.<br/>
		/// </remarks>
		float DefensiveMoves_ChanceToPlayFinesseMoveWithEliteRating
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveMoves_RatingsDiffToConsiderElite: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.15 in Madden26.<br/>
		/// </remarks>
		float DefensiveMoves_RatingsDiffToConsiderElite
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_MinTimeToIncreaseFinesseMoveChance: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden26.<br/>
		/// </remarks>
		float PassRush_MinTimeToIncreaseFinesseMoveChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringControlBlockerPlaysideLeverageBonus: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.12 in Madden26.<br/>
		/// </remarks>
		float BlockSteeringControlBlockerPlaysideLeverageBonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveTackleContain_MaxYardsToQBToAllowContain: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 6.5 in Madden26.<br/>
		/// </remarks>
		float DefensiveTackleContain_MaxYardsToQBToAllowContain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringControlMinValue: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.2 in Madden26.<br/>
		/// </remarks>
		float BlockSteeringControlMinValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutLeveragedDefenderDisengage_BallCarrierPositionPredictionTimer: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.3 in Madden26.<br/>
		/// </remarks>
		float OutLeveragedDefenderDisengage_BallCarrierPositionPredictionTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LurkingDefenderBox_DownfieldDistFromLOSY: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 3.0 in Madden26.<br/>
		/// </remarks>
		float LurkingDefenderBox_DownfieldDistFromLOSY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveTackleContain_MaxYardsToFirstOnFinalDownToAllowContain: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 6.0 in Madden26.<br/>
		/// </remarks>
		float DefensiveTackleContain_MaxYardsToFirstOnFinalDownToAllowContain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveSheds_DefenderSnapPosDistFromLosXForOpenFieldShedding: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 10.5 in Madden26.<br/>
		/// </remarks>
		float DefensiveSheds_DefenderSnapPosDistFromLosXForOpenFieldShedding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteering_DefenderDesiredMovementSpeedAgainstPassBlocker_OffWin: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden26.<br/>
		/// </remarks>
		float BlockSteering_DefenderDesiredMovementSpeedAgainstPassBlocker_OffWin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringControlAIBonusForNormal_Win: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.08 in Madden26.<br/>
		/// </remarks>
		float BlockSteeringControlAIBonusForNormal_Win
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_QBContainMovementPathOffsetFromBlockerX: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 2.0 in Madden26.<br/>
		/// </remarks>
		float PassRush_QBContainMovementPathOffsetFromBlockerX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunFits_FinesseShedMaxDistForSheddingToOppositeLeverage: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 2.0 in Madden26.<br/>
		/// </remarks>
		float RunFits_FinesseShedMaxDistForSheddingToOppositeLeverage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenderMovement_QbYDistanceToDefenderToStopSteeringTowardsOpenSpace: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden26.<br/>
		/// </remarks>
		float DefenderMovement_QbYDistanceToDefenderToStopSteeringTowardsOpenSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringControlLeverageBonusPerLevel: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.05 in Madden26.<br/>
		/// </remarks>
		float BlockSteeringControlLeverageBonusPerLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteering_RunBlockerDesiredMovementSpeed_DefWin: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden26.<br/>
		/// </remarks>
		float BlockSteering_RunBlockerDesiredMovementSpeed_DefWin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuperWinBlockSteeringThreshold: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.7 in Madden26.<br/>
		/// </remarks>
		float SuperWinBlockSteeringThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LurkingDefenderBox_UpfieldDistFromLOSY: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 1.25 in Madden26.<br/>
		/// </remarks>
		float LurkingDefenderBox_UpfieldDistFromLOSY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteering_DefenderDesiredMovementSpeedAgainstPassBlocker_DefWin: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden26.<br/>
		/// </remarks>
		float BlockSteering_DefenderDesiredMovementSpeedAgainstPassBlocker_DefWin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringControlDefenderPlaysideLeverageBonus: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.08 in Madden26.<br/>
		/// </remarks>
		float BlockSteeringControlDefenderPlaysideLeverageBonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteering_PassBlockerDesiredMovementSpeed_DefWin: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden26.<br/>
		/// </remarks>
		float BlockSteering_PassBlockerDesiredMovementSpeed_DefWin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveTackleContain_MinYardsToQBToAllowContain: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 1.25 in Madden26.<br/>
		/// </remarks>
		float DefensiveTackleContain_MinYardsToQBToAllowContain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blocking_LeverageMiddleAngleRange: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 25.0 in Madden26.<br/>
		/// </remarks>
		float Blocking_LeverageMiddleAngleRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteering_TimeAdjustmentToSwapPlayerWithControlForHumanControlledDefender: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.35 in Madden26.<br/>
		/// </remarks>
		float BlockSteering_TimeAdjustmentToSwapPlayerWithControlForHumanControlledDefender
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteering_MaxTimeSenseLastControlSwapToAllowTransitions: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.75 in Madden26.<br/>
		/// </remarks>
		float BlockSteering_MaxTimeSenseLastControlSwapToAllowTransitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_QBContainMovementPathOffsetFromBlockerY: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 2.25 in Madden26.<br/>
		/// </remarks>
		float PassRush_QBContainMovementPathOffsetFromBlockerY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteering_TimeAdjustmentToSwapPlayerWithControlForTransition: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.55 in Madden26.<br/>
		/// </remarks>
		float BlockSteering_TimeAdjustmentToSwapPlayerWithControlForTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_PowerMoves_ChanceToBullRush: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.4 in Madden26.<br/>
		/// </remarks>
		float PassRush_PowerMoves_ChanceToBullRush
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_MaxChanceForFinesseMoves: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.8 in Madden26.<br/>
		/// </remarks>
		float PassRush_MaxChanceForFinesseMoves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveSheds_DefenderSnapPosDistFromLosYForOpenFieldShedding: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 3.5 in Madden26.<br/>
		/// </remarks>
		float DefensiveSheds_DefenderSnapPosDistFromLosYForOpenFieldShedding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveDisengages_MinDistToBCToForceDefensiveDisengage: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 17.5 in Madden26.<br/>
		/// </remarks>
		float DefensiveDisengages_MinDistToBCToForceDefensiveDisengage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceFromTargetToConsiderUntangle: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 5.0 in Madden26.<br/>
		/// </remarks>
		float DistanceFromTargetToConsiderUntangle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LurkingDefenderBox_DistFromBallX: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 8.0 in Madden26.<br/>
		/// </remarks>
		float LurkingDefenderBox_DistFromBallX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveSheds_WeightRatingFactor: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.15 in Madden26.<br/>
		/// </remarks>
		float DefensiveSheds_WeightRatingFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerRecognizeStunt_AwarenessFactor: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.4 in Madden26.<br/>
		/// </remarks>
		float BlockerRecognizeStunt_AwarenessFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngleToTargetLeverageAdjustment: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 3.0 in Madden26.<br/>
		/// </remarks>
		float AngleToTargetLeverageAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteering_MinTimeBetweenWinTypeChanges: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.75 in Madden26.<br/>
		/// </remarks>
		float BlockSteering_MinTimeBetweenWinTypeChanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteering_DefenderDesiredMovementSpeedAgainstRunBlocker_DefWin: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden26.<br/>
		/// </remarks>
		float BlockSteering_DefenderDesiredMovementSpeedAgainstRunBlocker_DefWin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineBlockersOnPassPlayUpFieldDistanceMax: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 10.0 in Madden26.<br/>
		/// </remarks>
		float LineBlockersOnPassPlayUpFieldDistanceMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunFits_FinesseShedMinTimeInDuringPlayForSheddingToOppositeLeverage: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 2.0 in Madden26.<br/>
		/// </remarks>
		float RunFits_FinesseShedMinTimeInDuringPlayForSheddingToOppositeLeverage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenderMovement_MaxTimeToKeepAttemptingStuntWhileEngagedAgainstRunBlocker: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 2.85 in Madden26.<br/>
		/// </remarks>
		float DefenderMovement_MaxTimeToKeepAttemptingStuntWhileEngagedAgainstRunBlocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteering_RunBlockerDesiredMovementSpeed_OffWin: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden26.<br/>
		/// </remarks>
		float BlockSteering_RunBlockerDesiredMovementSpeed_OffWin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveMoves_ChanceToPlayPowerMoveWithEliteRating: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.7 in Madden26.<br/>
		/// </remarks>
		float DefensiveMoves_ChanceToPlayPowerMoveWithEliteRating
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenderMovement_MaxTimeToKeepAttemptingStuntWhileEngagedAgainstPassBlocker: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 3.35 in Madden26.<br/>
		/// </remarks>
		float DefenderMovement_MaxTimeToKeepAttemptingStuntWhileEngagedAgainstPassBlocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WinBlockSteeringThreshold: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.575 in Madden26.<br/>
		/// </remarks>
		float WinBlockSteeringThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinWaitTimeToAttemptShedWhenQBUnderCenterForDefendersOnLOS: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.75 in Madden26.<br/>
		/// </remarks>
		float MinWaitTimeToAttemptShedWhenQBUnderCenterForDefendersOnLOS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveSheds_DefenderMaxDistToBCToShedMuliplierPerSecond: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 1.25 in Madden26.<br/>
		/// </remarks>
		float DefensiveSheds_DefenderMaxDistToBCToShedMuliplierPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRushMechanic_MinYardsForFirstDownToUseEffortPassRushMove: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 7.0 in Madden26.<br/>
		/// </remarks>
		float PassRushMechanic_MinYardsForFirstDownToUseEffortPassRushMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwarnessCheckDistanceFromDefendersTargetThresh: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 3.0 in Madden26.<br/>
		/// </remarks>
		float AwarnessCheckDistanceFromDefendersTargetThresh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteering_PassBlockerDesiredMovementSpeed_OffWin: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.5 in Madden26.<br/>
		/// </remarks>
		float BlockSteering_PassBlockerDesiredMovementSpeed_OffWin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveTackleContain_MaxYardsToGoalLineToAllowContain: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 10.0 in Madden26.<br/>
		/// </remarks>
		float DefensiveTackleContain_MaxYardsToGoalLineToAllowContain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunFitsMechanic_MaxYardsForFirstDownToUseEffortDefensiveMove: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 3.0 in Madden26.<br/>
		/// </remarks>
		float RunFitsMechanic_MaxYardsForFirstDownToUseEffortDefensiveMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveSheds_ShedRatingFactor: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.4 in Madden26.<br/>
		/// </remarks>
		float DefensiveSheds_ShedRatingFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachTackle_MaxBlockerRatingAdvantageToAllowDefenderToReachTackle: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.1 in Madden26.<br/>
		/// </remarks>
		float ReachTackle_MaxBlockerRatingAdvantageToAllowDefenderToReachTackle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteering_DefenderDesiredMovementSpeedAgainstRunBlocker_OffWin: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden26.<br/>
		/// </remarks>
		float BlockSteering_DefenderDesiredMovementSpeedAgainstRunBlocker_OffWin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerRecognizeStunt_BaseProtectionChancePenalty: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.1 in Madden26.<br/>
		/// </remarks>
		float BlockerRecognizeStunt_BaseProtectionChancePenalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunFits_NonengagedFinesseShedMaxDistForSheddingToOppositeLeverage: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 3.5 in Madden26.<br/>
		/// </remarks>
		float RunFits_NonengagedFinesseShedMaxDistForSheddingToOppositeLeverage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenderMovement_MaxDistanceToDefenderToSteerTowardsOpenSpaceBetweenPlayers: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 8.0 in Madden26.<br/>
		/// </remarks>
		float DefenderMovement_MaxDistanceToDefenderToSteerTowardsOpenSpaceBetweenPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSteeringDirectionWeightOnFinalPathMoveDistance: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.45 in Madden26.<br/>
		/// </remarks>
		float BlockSteeringDirectionWeightOnFinalPathMoveDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stunt_Looper_Switch_Gap_Timer: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.5 in Madden26.<br/>
		/// </remarks>
		float Stunt_Looper_Switch_Gap_Timer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenderMovement_QbYDistanceToLosToStopSteeringTowardsOpenSpace: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 2.0 in Madden26.<br/>
		/// </remarks>
		float DefenderMovement_QbYDistanceToLosToStopSteeringTowardsOpenSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveMoves_MaxDistToBallCarrierToPreventDefMove: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 2.25 in Madden26.<br/>
		/// </remarks>
		float DefensiveMoves_MaxDistToBallCarrierToPreventDefMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutLeveragedEdgeRusherDefenderDisengage_BallCarrierPositionPredictionTimer: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.85 in Madden26.<br/>
		/// </remarks>
		float OutLeveragedEdgeRusherDefenderDisengage_BallCarrierPositionPredictionTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveSheds_PlayRecRatingFactor: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.3 in Madden26.<br/>
		/// </remarks>
		float DefensiveSheds_PlayRecRatingFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerRecognizeStunt_PassBlockFactor: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.6 in Madden26.<br/>
		/// </remarks>
		float BlockerRecognizeStunt_PassBlockFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stunt_Looper_Exit_Stunt_Modifier: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.1 in Madden26.<br/>
		/// </remarks>
		float Stunt_Looper_Exit_Stunt_Modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassRush_MaxTimeDuringPlayToBullRush: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 2.5 in Madden26.<br/>
		/// </remarks>
		float PassRush_MaxTimeDuringPlayToBullRush
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunFits_NonengagedFinesseShedMinTimeInDuringPlayForSheddingToOppositeLeverage: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 2.75 in Madden26.<br/>
		/// </remarks>
		float RunFits_NonengagedFinesseShedMinTimeInDuringPlayForSheddingToOppositeLeverage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OpenFieldCanBlockDownfieldPreCrossLosAndPass: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool OpenFieldCanBlockDownfieldPreCrossLosAndPass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
