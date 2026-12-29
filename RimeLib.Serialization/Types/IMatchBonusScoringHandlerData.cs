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
	/// MatchBonusScoringHandlerData, declared in Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Tunguska.<br/>
	/// </remarks>
	public interface IMatchBonusScoringHandlerData :
		IScoringHandlerData
	{
		/// <remarks>
		/// MultiplierSets: 'MultiplierSet[]' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IList<IMultiplierSet?> MultiplierSets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
