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
	/// JuegoTeamDatabaseData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26.<br/>
	/// </remarks>
	public interface IJuegoTeamDatabaseData
	{
		/// <remarks>
		/// PlayerDatabaseData: 'JuegoPlayerDatabaseData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IJuegoPlayerDatabaseData> PlayerDatabaseData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TacticsData: 'TeamTacticsData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { TeamCoachMasteries: { Att: 0, Gk: 0, Def: 0, Mid: 0, FieldFlagChange0: 0 }, TeamPlaystyles: { Att: 0, Gk: 0, Def: 0, Mid: 0, FieldFlagChange0: 0 }, OffensiveDepth: 51, BuildUpStyle: 0, PlayerInBox_Offense: 5, LineHeight: 51, PlayerInBox_FreeKicks: 2, OffensiveWidth: 51, DefensiveWidth: 51, PlayerInBox_Corner: 2, FieldFlagChange0: 0 } in FC26.<br/>
		/// </remarks>
		ITeamTacticsData TacticsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamSide: 'TeamSide' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		TeamSide TeamSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverallSkill: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float OverallSkill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffensiveRate: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0.0 in FC26.<br/>
		/// </remarks>
		float OffensiveRate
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
