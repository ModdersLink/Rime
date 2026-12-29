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
	/// GolfAICollisionAnalysisComponentData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfAICollisionAnalysisComponentData :
		IGolfAIShotAnalysisComponentData
	{
		/// <remarks>
		/// PenaltyLies: 'LieAnalysisData[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<ILieAnalysisData> PenaltyLies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
