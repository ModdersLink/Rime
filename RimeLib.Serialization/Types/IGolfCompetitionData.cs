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
	/// GolfCompetitionData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Talladega.<br/>
	/// </remarks>
	public interface IGolfCompetitionData
	{
		/// <remarks>
		/// ScoringSystem: 'GolfScoringSystemData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { StatToPointsFactor: 1.0, System: 0, ScoringStat: 0, Comparator: 1 } in Talladega.<br/>
		/// </remarks>
		IGolfScoringSystemData ScoringSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TiebreakSystem: 'GolfScoringSystemData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { StatToPointsFactor: 1.0, System: 0, ScoringStat: 0, Comparator: 1 } in Talladega.<br/>
		/// </remarks>
		IGolfScoringSystemData TiebreakSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entries: 'GolfCompetitionEntry' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { PlayersPerEntry: 0, EntryType: 0, Entries: 0 } in Talladega.<br/>
		/// </remarks>
		IGolfCompetitionEntry Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Competition: 'GolfCompetitionType' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		GolfCompetitionType Competition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
