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
	/// GolfSimulationAIGolferScoreList, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfSimulationAIGolferScoreList :
		IDataContainer
	{
		/// <remarks>
		/// GolferScores: 'GolfSimulationAIGolfersScoreHole[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGolfSimulationAIGolfersScoreHole?> GolferScores
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
