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
	/// JuegoFileData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoFileData :
		IAsset
	{
		/// <remarks>
		/// ScenarioSetup: 'JuegoScenarioSetup' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { ShotData: null, GoalData: null, SubData: null, PlayerData: null, InjuryData: null, HomneTeamData: { TeamSide: -1, PossessionPercentage: 0, CaptainDbId: { Id: 0 }, FieldFlagChanged0: 0 }, AwayTeamData: { TeamSide: -1, PossessionPercentage: 0, CaptainDbId: { Id: 0 }, FieldFlagChanged0: 0 }, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoScenarioSetup ScenarioSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetplaySetup: 'SetplaySetup' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { SetplayRules: null, DefaultHalfStartSetplayRules: { HalfStartSetplayHandler: 2, ShootoutSetplayHandler: 0, FieldFlagChanged0: 0 }, ChoreoEnabledSetplayHandlersData: 0, FieldFlagChanged0: 0, ResetOnOutOfPlay: true } in FC26.<br/>
		/// </remarks>
		ISetplaySetup SetplaySetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropSetup: 'JuegoPropSetupData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { PermanentPropScenes: null, PropScenes: null, PropSceneIndex: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoPropSetupData PropSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnvironmentSetup: 'JuegoEnvironmentSetup' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { PitchSetup: null, WallExclusionZones: null, FieldFlagChanged0: 0, EnablePitchBorderWalls: false } in FC26.<br/>
		/// </remarks>
		IJuegoEnvironmentSetup EnvironmentSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SettingsOverrides: 'JuegoSettingsOverrides' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { FbSettings: null, AardvarkSettings: null } in FC26.<br/>
		/// </remarks>
		IJuegoSettingsOverrides SettingsOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AiObjectives: 'JuegoAiObjectives' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { HomeObjectives: null, AwayObjectives: null } in FC26.<br/>
		/// </remarks>
		IJuegoAiObjectives AiObjectives
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestSetup: 'JuegoTestSetup' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IJuegoTestSetup? TestSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Balls: 'JuegoBall[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IJuegoBall> Balls
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JLTSource: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string JLTSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DbSetup: 'JuegoDatabaseData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IJuegoDatabaseData? DbSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Actors: 'JuegoActor[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IJuegoActor> Actors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestStatus: 'JuegoTestStatus' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IJuegoTestStatus? TestStatus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Filename: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string Filename
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillGameSetup: 'JuegoSkillGameSetupData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IJuegoSkillGameSetupData? SkillGameSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InPlayStateSetup: 'InPlayStateSetup' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { AudioAnticipationSetup: { AnticipationType: -1, PressureOnPlayer: 0.0, Score: 0.0, ShootingScore: 0.0, Team: -1, FieldFlagChanged0: 0 }, LastPossessionPlayerId: { Index: -1, Team: -2, IsStaff: false }, LastTouchPlayerId: { Index: -1, Team: -2, IsStaff: false }, BackPassingTeam: -1, PossessionId: -1, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IInPlayStateSetup InPlayStateSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClockSetup: 'JuegoClockSetup' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { HalfType: 0, ClockUpdateState: 1, MasterClockTick: 0, InjurySeconds: 0, AiClockTick: 0, ClockSeconds: 0, OverrideInjuryTimeScale: 1.0, FieldFlagChanged0: 0, NoTimeLimitInExtraTime: false, NoInjuryTime: false } in FC26.<br/>
		/// </remarks>
		IJuegoClockSetup ClockSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RulesSetup: 'JuegoRulesSetup' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { TeamFirstHalfKickoff: -1, StartInputDelayTick: 0, DisabledGoalTypeHomeData: 0, HomeTeamStartingFieldLengthSide: -2, DisabledGoalTypeAwayData: 0, FieldFlagChanged0: 0, SwapSidesForEachHalf: true } in FC26.<br/>
		/// </remarks>
		IJuegoRulesSetup RulesSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartingSetplaySetup: 'StartingSetplaySetup' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { SetplayTakerId: { Index: -1, Team: -2, IsStaff: false }, StartingSetplayOverride: 0, FieldFlagChanged0: 0, SetplayPositionOverride: false, SetplayStartOnChoreo: false } in FC26.<br/>
		/// </remarks>
		IStartingSetplaySetup StartingSetplaySetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JuegoGameOptions: 'JuegoGameOptions' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { OverridesData: 0, KickErrorOptionsData: 0, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoGameOptions JuegoGameOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandSetup: 'JuegoRandSetup' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { RandomSeed: 123456789, FieldFlagChanged0: 0, FullyRandom: true } in FC26.<br/>
		/// </remarks>
		IJuegoRandSetup RandSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamSetup: 'JuegoTeamSetup' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { OptionsData: 0, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoTeamSetup TeamSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttribulatorDb: 'GameplayAttribDB' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 1 in FC26.<br/>
		/// </remarks>
		GameplayAttribDB AttribulatorDb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttributesData: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		uint AttributesData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JLTVersion: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 5 in FC26.<br/>
		/// </remarks>
		int JLTVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserSetup: 'JuegoUserSetup' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { AllowUserOverride: false, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoUserSetup UserSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
