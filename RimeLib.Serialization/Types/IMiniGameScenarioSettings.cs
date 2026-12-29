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
	/// MiniGameScenarioSettings, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IMiniGameScenarioSettings
	{
		/// <remarks>
		/// ScenarioHudSettings: 'ScenarioHudSettings' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { AttemptsRemainingCounterText: "", DisplayHudElementsInPostPlay: true, ShowTugOfWarProgressMeter: false, ShowTugOfWarTeamDisplay: false, DisplayHudElementsInPrePlay: true, ShowScoreMedalsEarned: true, EnableTugOfWarHudElement: false, EnableBowlingHudElement: false, ShowCurrentRep: false, DisplayHudElementsInPlayCall: true, DisplayHudElementsInDuringPlay: true, ShowScoreTrackerTotalScore: true, ShowScoreTrackerMultiplier: true, ShowGenericProgressTrackerTimer: false, DisplayHudElementsDuringInstruction: false, ShowAttemptsRemaining: false, EnableGenericProgressTrackerHudElement: false, ShowScoreHud: true, ShowGenericProgressTrackerCounter: false, EnableGenericSecondaryTimerHudElement: false, ShowScoreTrackerScoreFeed: true, OverrideAttemptCounterDisplayText: false, ShowBowlingAwayTeam: false, ShowBowlingHomeTeam: false, DisplayHudElementsDuringScenarioResults: false, ShowOnScreenPassingFeedbackIndicator: true, ShowGenericSecondaryTimer: false } in Madden25, { AttemptsRemainingCounterText: "", DisplayHudElementsDuringInstruction: false, ShowAttemptsRemaining: false, DisplayHudElementsInDuringPlay: false, EnableTugOfWarHudElement: false, EnableBowlingHudElement: false, DisplayHudElementsDuringScenarioResults: false, ShowScoreTrackerMultiplier: false, DisplayHudElementsInPrePlay: false, ShowGenericProgressTrackerCounter: false, ShowScoreTrackerTotalScore: false, EnableGenericSecondaryTimerHudElement: false, DisplayHudElementsInPostPlay: false, ShowBowlingHomeTeam: false, ShowScoreTrackerScoreFeed: false, ShowTugOfWarTeamDisplay: false, DisplayHudElementsInPlayCall: false, ShowTugOfWarProgressMeter: false, ShowGenericProgressTrackerTimer: false, ShowScoreHud: false, ShowOnScreenPassingFeedbackIndicator: false, ShowFocusedObjective: false, ShowScoreMedalsEarned: false, ShowCurrentRep: false, ShowObjectiveTracker: false, OverrideAttemptCounterDisplayText: false, ShowBowlingAwayTeam: false, EnableGenericProgressTrackerHudElement: false, EnableOFTIndicators: false, ShowGenericSecondaryTimer: false } in Madden26.<br/>
		/// </remarks>
		IScenarioHudSettings ScenarioHudSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenarioProgressSettings: 'ScenarioProgressSettings' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { TimerSettings: { TimerDescription: "", DefaultTime: 0.0, UseTimer: false, PostPlayTimerIsActive: false, PrePlayTimerIsActive: true, IsDecrementing: true, PlayCallTimerIsActive: false, DuringPlayTimerIsAcive: true }, TotalAttempts: 1, UseAttempts: false, FailEarlyOnAttempts: false } in Madden25, { TimerSettings: { TimerDescription: "", DefaultTime: 0.0, PlayCallTimerIsActive: false, UseTimer: false, PostPlayTimerIsActive: false, PrePlayTimerIsActive: false, IsDecrementing: false, ShowTimeUntilAutoSnap: false, DuringPlayTimerIsAcive: false }, TotalAttempts: 0, UseAttempts: false } in Madden26.<br/>
		/// </remarks>
		IScenarioProgressSettings ScenarioProgressSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GauntletSettings: 'GauntletScenarioSettings' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { ScenarioInstructionList: null, InitialRepRangeMax: 0, InitialRepRangeMin: 0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IGauntletScenarioSettings GauntletSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenarioName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string ScenarioName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenarioDescription: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string ScenarioDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenarioDescriptionVerbose: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string ScenarioDescriptionVerbose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SituationalData: 'SituationalSettings' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, none in Madden26.<br/>
		/// Default: { AwayTeamTimeouts: 0, YardsToFirstDown: 10.0, TimeRemaining: 300.0, StartingQuarter: 1, HomeTeamTimeouts: 0, RegularTimeouts: 3, CpuScore: 0, PlayerScore: 0, StartingDown: 1, QuarterLength: 300.0, QuarterClockRunning: false, PlayClockRunning: false, ClockCarryOver: false, AcceleratedClock: false } in Madden25, { DisabledPenaltyTypes: null, RegularTimeouts: 3, CpuScore: 0, QuarterLength: 900.0, TimeRemaining: 900.0, StartingQuarter: 1, StartingDown: 1, AwayTeamTimeouts: 0, HomeTeamTimeouts: 0, YardsToFirstDown: 10.0, PlayerScore: 0, PlayClockRunning: false, PenaltiesEnabled: true, QuarterClockRunning: false, AcceleratedClock: false, NoHuddleEnabled: false, EndScenarioOnQuarterEnd: true, ClockCarryOver: false } in Madden26.<br/>
		/// </remarks>
		ISituationalSettings SituationalData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialMoveTrainerScenarioSettings: 'SpecialMoveTrainerScenarioSettings' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { SpecialMoveAngleAdjustment: 30, NumSpecialMoveIncrements: 0, SpecialMoveThresholdMin: 2.0, ThresholdType: 0, SpecialMoveThresholdMax: 8.0, IsSpecialMoveTrainerEnabled: false, TestMLModel: false } in Madden25, { SpecialMoveAngleAdjustment: 0, NumSpecialMoveIncrements: 0, SpecialMoveThresholdMin: 0.0, ThresholdType: 0, SpecialMoveThresholdMax: 0.0, IsSpecialMoveTrainerEnabled: false, TestMLModel: false } in Madden26.<br/>
		/// </remarks>
		ISpecialMoveTrainerScenarioSettings SpecialMoveTrainerScenarioSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassingSettings: 'PassingSystemSettings' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { FreeFormReticleDistance: 1, ReticleSpeed: 0.0, PassingType: -1, SlowDownFactor: 0, OverrideCPUPassing: false, OverridePlayerPassing: false, MeterVisible: true, UseSkillBasedPassing: false, ReticleVisible: true } in Madden25, { FreeFormReticleDistance: 0, ReticleSpeed: 0.0, PassingType: 0, SlowDownFactor: 0, OverrideCPUPassing: false, OverridePlayerPassing: false, MeterVisible: false, UseSkillBasedPassing: false, ReticleVisible: false } in Madden26.<br/>
		/// </remarks>
		IPassingSystemSettings PassingSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MedalSettings: 'ScenarioMedalSettings' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { GoldThreshold: -1, MedalHandling: 0, BronzeThreshold: -1, SilverThreshold: -1 } in Madden25, { GoldThreshold: 0, MedalHandling: 0, BronzeThreshold: 0, SilverThreshold: 0 } in Madden26.<br/>
		/// </remarks>
		IScenarioMedalSettings MedalSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayCallSettings: 'MiniGamePlayCallSettings' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, none in Madden26.<br/>
		/// Default: { PlayCallType: 0, OffPlayCategory: -1, PlayCallTimerEnabled: false, CpuPlayCallEnabled: true } in Madden25, { OffPlayCategoriesAllowed: null, DefPlayCategoriesAllowed: null, PlayCallType: 0, PlayCallTimerEnabled: false, CpuPlayCallEnabled: false, OverrideAllowedDefPlayCategories: false, OverrideAllowedOffPlayCategories: false } in Madden26.<br/>
		/// </remarks>
		IMiniGamePlayCallSettings PlayCallSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerSkillLevel: 'GameSkillLevelEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 2 in Madden25, 0 in Madden26.<br/>
		/// </remarks>
		GameSkillLevelEnum PlayerSkillLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CpuSkillLevel: 'GameSkillLevelEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 2 in Madden25, 0 in Madden26.<br/>
		/// </remarks>
		GameSkillLevelEnum CpuSkillLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenarioType: 'ScenarioTypeEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, 0 in Madden26.<br/>
		/// </remarks>
		ScenarioTypeEnum ScenarioType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyPassFail: 'Boolean' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool OnlyPassFail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectiveList: 'MiniGameObjectiveDataWrapper[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IMiniGameObjectiveDataWrapper?> ObjectiveList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KickingSettings: 'KickingSystemSettings' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { KickModifier: 0, KickMeterStyle: 0, EnableKickMeterStyleOverride: false } in Madden26.<br/>
		/// </remarks>
		IKickingSystemSettings KickingSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTimeInPostPlay: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden26.<br/>
		/// </remarks>
		float MinTimeInPostPlay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigOverrideSettings: 'MiniGameScenarioConfigOverrideSettings' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { BallHawkEnabled: false, AutoFlipDefPlayEnabled: false, AutoPassEnabled: false } in Madden26.<br/>
		/// </remarks>
		IMiniGameScenarioConfigOverrideSettings ConfigOverrideSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CatchingSettings: 'CatchingSystemSettings' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { OverridePlayerCatching: false, CatchTimingDisabled: false } in Madden26.<br/>
		/// </remarks>
		ICatchingSystemSettings CatchingSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreOutOfPositionRatingsPenalties: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool IgnoreOutOfPositionRatingsPenalties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreEploitRatingsPenalties: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool IgnoreEploitRatingsPenalties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenarioSubstitutionSettings: 'ScenarioSubstitutionSettings' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { SubstitutionsAllowed: false } in Madden26.<br/>
		/// </remarks>
		IScenarioSubstitutionSettings ScenarioSubstitutionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
