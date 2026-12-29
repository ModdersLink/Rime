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
	/// ScenarioRepSettings, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IScenarioRepSettings :
		IDataContainer
	{
		/// <remarks>
		/// PrePlay: 'PrePlaySettings' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { PlayArtDefPlayers: null, PlayArtOffPlayers: null, UserControllablePlayers: null, StartingPlayer: 0, Camera: -1, PrePlayTimer: 0.0, TeamSide: 0, SnapReceiverOverridePlayerIndex: -1, AutoSnapTime: 2.0, PlayArtUser: false, DisablePreplay: true, PreplayCamerasEnabled: true, PlayArtDef: false, PlayerLock: false, EnablePlayerMovement: false, ShowFirstDownLine: false, DisablePlaymakerFlip: false, EnableDefAlign: true, PlayArtOff: false, NoSnapSituation: false, ShowPassIconsOnPreplay: true, DisplayBlockingMatchups: false, PlayerLockUntilSnap: true, AutoSnap: true, PrePlayTimerEnabled: false, DrawFieldRestrictions: false, DisplayHatCount: false } in Madden25, { UserControllablePlayers: null, PlayArtDefPlayers: null, PlayArtOffPlayers: null, PrePlayTimer: 0.0, SnapReceiverOverridePlayerIndex: -1, Camera: -1, AutoSnapTime: 2.0, PlayArtUser: false, DrawFieldRestrictions: false, PrePlayTimerEnabled: false, PlayArtDef: false, DisablePreplay: true, ShowFirstDownLine: false, AudibleAnimsAllowed: false, EnableDefAlign: true, PlayArtOff: false, ShowPassIconsOnPreplay: true, ShouldAutoSnapResetPauseOnInput: false, NoSnapSituation: false, DisplayBlockingMatchups: false, PreplayCamerasEnabled: true, EnablePlayerMovement: false, DisablePlaymakerFlip: false, FakeSnapEanbled: false, AutoSnap: true, DisplayHatCount: false, DisableCameraSwitching: false } in Madden26.<br/>
		/// </remarks>
		IPrePlaySettings PrePlay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Playbooks: 'PlaybookSettings' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { DefDisabledPlayers: null, OffDisabledPlayers: null, OffensivePlayDataAsset: null, DefensivePlayDataAsset: null, FlipDefPlay: false, FlipOffPlay: false } in Madden25, { OffensivePlayDataAsset: null, DefDisabledPlayers: null, DefensivePlayDataAsset: null, OffDisabledPlayers: null, DebugIterateThroughOffensivePlays: false, DebugIterateThroughDefensivePlays: false, FlipOffPlay: false, FlipDefPlay: false } in Madden26.<br/>
		/// </remarks>
		IPlaybookSettings Playbooks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimerSettings: 'MiniGameTimerSettings' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { TimerDescription: "", DefaultTime: 0.0, UseTimer: false, PostPlayTimerIsActive: false, PrePlayTimerIsActive: true, IsDecrementing: true, PlayCallTimerIsActive: false, DuringPlayTimerIsAcive: true } in Madden25, { TimerDescription: "", DefaultTime: 0.0, PlayCallTimerIsActive: false, UseTimer: false, PostPlayTimerIsActive: false, PrePlayTimerIsActive: true, IsDecrementing: true, ShowTimeUntilAutoSnap: false, DuringPlayTimerIsAcive: true } in Madden26.<br/>
		/// </remarks>
		IMiniGameTimerSettings TimerSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepCoachTip: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string RepCoachTip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartPositions: 'MiniGameFieldPositionList' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IMiniGameFieldPositionList? StartPositions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QBSettings: 'QuarterbackSettings' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { BallPoolCount: 10, ForcePassMaximumTime: 0.0, BallPropType: -1, CpuPassStrength: -1, ReceiverIndex: -1, ForcePassMinimumTime: 0.0, PassFeedbackOverride: 0, UserNoThrowTime: 0.0, ExcessiveDropbackExploitPrevention: true, CallForBallEnabled: true, QbCanScramble: true, PerfectPass: false, UseMiniGamesBTree: false, UserNoThrowTimerEnabled: false, MultiPassing: false, ForcePassMinimumTimerEnabled: false, EqualizeReceiverOdds: false, QbCanRunBehindLOS: true, DisablePlaymakerDirectRec: false, AllowNormalBtreePassingLogic: true, ForcePassMaximumTimerEnabled: false } in Madden25, { BallPoolCount: 10, BallPropType: -1, CpuPassStrength: -1, ForcePassMinimumTime: 0.0, ReceiverIndex: -1, PassFeedbackOverride: 0, ForcePassMaximumTime: 0.0, UserNoThrowTime: 0.0, MultiPassing: false, ExcessiveDropbackExploitPrevention: true, QbCanRunBehindLOS: true, PerfectPass: false, QbCanScramble: true, CallForBallEnabled: true, UserNoThrowTimerEnabled: false, EqualizeReceiverOdds: false, AllowNormalBtreePassingLogic: true, ForcePassMaximumTimerEnabled: false, DisablePlaymakerDirectRec: false, ForcePassMinimumTimerEnabled: false } in Madden26.<br/>
		/// </remarks>
		IQuarterbackSettings QBSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayData: 'PlayDataSettings' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { OptionDiveRead: 0, DefSecondaryKeyHR: -1, DefPrimaryKey: -1, OptionPitchRead: 0, DefSecondaryKey: -1, DefSecondaryKeyHRRec: -1, DefPrimaryKeyHRRec: -1, OptionDiveKey: -1, OptionPitchKey: -1, DefPrimaryKeyHR: -1, OptionArtDurPlay: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IPlayDataSettings PlayData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DuringPlay: 'DuringPlaySettings' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { PerfectCatch: 0, UserReceieverIsAlwaysIntendedReceiver: false, InfiniteStaminaEnabled: true, EnablePerfectPitching: false, BlowWhistleOnCOP: true, PlayArtOffDuringPlay: false, ForceAbortBlockingAfterEngagement: false, SealBlocks: true, DisableCpuAssist: false, ForceInfinitePassRushMoves: false, ForceKickBlockOpportunity: false, AllowDefensiveDiving: true, AlwaysFake: false, DefMoves: true, CutBlocks: true, UsePersistentCelebrationScoring: false, PlayArtDefDuringPlay: false, UserTackleAlwaysSuccesful: false, ForceCutStickDisabled: false, CpuNeverCatch: false, EnableCpuSpecMoves: true, ForceBlockersResistancesEmpty: false } in Madden25, { TackleBattleForceOption: 0, PerfectCatch: 0, DefMoves: true, ForceAbortBlockingAfterEngagement: false, OverrideCatchChance: true, BlowWhistleOnCOP: true, UserTackleAlwaysSuccesful: false, ForceKickBlockOpportunity: false, ForceCutStickDisabled: false, InfiniteStaminaEnabled: true, CutBlocks: true, EnablePerfectPitching: false, UserReceieverIsAlwaysIntendedReceiver: false, DisableCpuAssist: false, PlayArtOffDuringPlay: false, UsePersistentCelebrationScoring: false, AlwaysFake: false, ForceInfinitePassRushMoves: false, SealBlocks: true, PlayArtDefDuringPlay: false, ForceTackleBattle: false, AllowDefensiveDiving: true, CpuNeverCatch: false, EnableCpuSpecMoves: true, ForceBlockersResistancesEmpty: false } in Madden26.<br/>
		/// </remarks>
		IDuringPlaySettings DuringPlay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Environment: 'EnvironmentSettings' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { MinWindDir: 0.0, MinWindPower: 0.0, MaxWindPower: 0.0, MaxWindDir: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IEnvironmentSettings Environment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldConfiguration: 'FieldSettings' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { SidelineConfig: 0, YdsToSideline: 26.6, RestrictField: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IFieldSettings FieldConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialMoveTrainerRepSettings: 'SpecialMoveTrainerRepSettings' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { TrainingSkillMove: -1 } in Madden25, Madden26.<br/>
		/// </remarks>
		ISpecialMoveTrainerRepSettings SpecialMoveTrainerRepSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HotSpots: 'HotSpotSettings' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { UseDrawOrderRelativeToCamera: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IHotSpotSettings HotSpots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
