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
	/// CoverSelectData, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface ICoverSelectData :
		IDataContainer
	{
		/// <remarks>
		/// SpatialFilter: 'CoverQuerySpatialBase' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		ICoverQuerySpatialBase? SpatialFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackSpatialFilter: 'CoverQuerySpatialBase' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICoverQuerySpatialBase? FallbackSpatialFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommonScores: 'CoverScoreAsset' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		ICoverScoreAsset? CommonScores
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scores: 'CoverScoreDataBase[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<ICoverScoreDataBase?> Scores
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExecutionParams: 'CoverScoreExecutionParams' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// Default: { FactMask: 0, PathSpecTypeMask: 0, PathSpecs: null, PostPathRequestStartIdx: 0, HighCostScorerStartIdx: 0, MaxScoreFromHighCostScorers: 0.0, HasLineOfFireRejection: false } in Casablanca, { PathSpecs: null, FactMask: 0, PathSpecTypeMask: 0, PostPathRequestStartIdx: 0, HighCostScorerStartIdx: 0, MaxScoreFromHighCostScorers: 0.0, HasLineOfFireRejection: false } in Incom, Walrus.<br/>
		/// </remarks>
		ICoverScoreExecutionParams ExecutionParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestrictToDefendArea: 'Boolean' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		bool RestrictToDefendArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeFullyBlockedCovers: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool IncludeFullyBlockedCovers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
