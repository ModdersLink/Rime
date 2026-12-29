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
	/// BannerPlayoffRoundTeamInfo, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IBannerPlayoffRoundTeamInfo
	{
		/// <remarks>
		/// TeamInfo: 'BannerTeamInfo' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { LocationName: "", DivisionRecord: "", Division: "", TeamName: "", OverallRecord: "", TeamId: 0, ClinchedConference: false, ClinchedDivision: false, ClinchedWildcard: false, ClinchedPlayoffs: false } in Madden25, { LocationName: "", TeamName: "", OverallRecord: "", Division: "", DivisionRecord: "", TeamId: 0, LogoId: 0, SecondaryColor: 0, PrimaryColor: 0, ClinchedDivision: false, ClinchedConference: false, ClinchedWildcard: false, ClinchedPlayoffs: false } in Madden26.<br/>
		/// </remarks>
		IBannerTeamInfo TeamInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameOutcome: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string GameOutcome
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayoffRanking: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int PlayoffRanking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAwayTeam: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IsAwayTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
