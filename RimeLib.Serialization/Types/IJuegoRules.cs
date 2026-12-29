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
	/// JuegoRules, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26.<br/>
	/// </remarks>
	public interface IJuegoRules
	{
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
	}
}
