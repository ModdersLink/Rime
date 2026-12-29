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
	/// JuegoScenarioSetup, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26.<br/>
	/// </remarks>
	public interface IJuegoScenarioSetup
	{
		/// <remarks>
		/// ShotData: 'JuegoScenario_FailedShotData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IJuegoScenario_FailedShotData> ShotData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GoalData: 'JuegoScenario_GoalData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IJuegoScenario_GoalData> GoalData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubData: 'JuegoScenario_SubData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IJuegoScenario_SubData> SubData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerData: 'JuegoScenario_PlayerData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IJuegoScenario_PlayerData> PlayerData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InjuryData: 'JuegoScenario_InjuryData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IJuegoScenario_InjuryData> InjuryData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HomneTeamData: 'JuegoScenario_TeamData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { TeamSide: -1, PossessionPercentage: 0, CaptainDbId: { Id: 0 }, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoScenario_TeamData HomneTeamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwayTeamData: 'JuegoScenario_TeamData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { TeamSide: -1, PossessionPercentage: 0, CaptainDbId: { Id: 0 }, FieldFlagChanged0: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoScenario_TeamData AwayTeamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
