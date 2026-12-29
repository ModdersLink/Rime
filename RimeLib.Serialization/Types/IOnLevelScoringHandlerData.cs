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
	/// OnLevelScoringHandlerData, declared in Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IOnLevelScoringHandlerData :
		IScoringHandlerData
	{
		/// <remarks>
		/// OnLevelEvents: 'StatEventToOnLevelEvent[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IStatEventToOnLevelEvent> OnLevelEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
