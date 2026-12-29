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
	/// EorRoundOutcome, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Kingston.<br/>
	/// </remarks>
	public interface IEorRoundOutcome
	{
		/// <remarks>
		/// _field_0x170760f3: 'EorStandoutStat[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IEorStandoutStat> _field_0x170760f3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundInfo: 'RoundInfo' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { EndOfRoundOutcome: 3, RoundDuration: 0, EnemyTickets: 0, FriendlyTickets: 0, LevelName: 0, NextRoundRotationBehavior: 4, NextMap: 0, totalRounds: 0, GameMode: 0, CurrentRound: 0, _field_0xfb1f3e22: 0, _field_0x9c4ef64a: 0, EnemyTeamId: 0, FriendlyTeamId: 0 } in Kingston.<br/>
		/// </remarks>
		IRoundInfo RoundInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
