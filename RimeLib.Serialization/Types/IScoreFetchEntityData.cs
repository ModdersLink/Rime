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
	/// ScoreFetchEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IScoreFetchEntityData :
		IEntityData
	{
		/// <remarks>
		/// GolferIdContainer: 'GolferIdContainer' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Gamertag: "", BlazeId: 0, CapId: "", GolferAnimId: 14, GolferId: 39, GolferSourceType: 0 } in Talladega.<br/>
		/// </remarks>
		IGolferIdContainer GolferIdContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompetitionData: 'GolfCompetitionData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { ScoringSystem: { StatToPointsFactor: 1.0, System: 0, ScoringStat: 0, Comparator: 1 }, TiebreakSystem: { StatToPointsFactor: 1.0, System: 0, ScoringStat: 0, Comparator: 1 }, Entries: { PlayersPerEntry: 0, EntryType: 0, Entries: 0 }, Competition: 0 } in Talladega.<br/>
		/// </remarks>
		IGolfCompetitionData CompetitionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentHole: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 19 in Talladega.<br/>
		/// </remarks>
		int CurrentHole
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserId: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int UserId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoringSystem: 'ScoringSystem' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		ScoringSystem ScoringSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCareer: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool IsCareer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
