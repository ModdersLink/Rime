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
	/// CareerSubSeason, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface ICareerSubSeason :
		IAsset
	{
		/// <remarks>
		/// EventSetPairs: 'CareerEventSetPair[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<ICareerEventSetPair?> EventSetPairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequirementCompleteSeason: 'CareerRequirement' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		ICareerRequirement? RequirementCompleteSeason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequirementCompleteSubSeason: 'CareerRequirement' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		ICareerRequirement? RequirementCompleteSubSeason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequirementCompleteSeasonMidSeason: 'CareerRequirement' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		ICareerRequirement? RequirementCompleteSeasonMidSeason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeId: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int ChallengeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
