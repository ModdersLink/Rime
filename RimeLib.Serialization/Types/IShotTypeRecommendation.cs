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
	/// ShotTypeRecommendation, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Talladega.<br/>
	/// </remarks>
	public interface IShotTypeRecommendation
	{
		/// <remarks>
		/// LieMaterials: 'GolfLie[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<GolfLie> LieMaterials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotTypeRecommendationCriteriaList: 'ShotTypeRecommendationCriteria[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IShotTypeRecommendationCriteria> ShotTypeRecommendationCriteriaList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
