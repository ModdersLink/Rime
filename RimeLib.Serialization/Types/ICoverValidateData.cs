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
	/// CoverValidateData, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface ICoverValidateData :
		IDataContainer
	{
		/// <remarks>
		/// Validators: 'CoverValidationScoreData[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<ICoverValidationScoreData?> Validators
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
	}
}
