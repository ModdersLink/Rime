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
	/// TabletCommanderServiceStarProgression, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ITabletCommanderServiceStarProgression
	{
		/// <remarks>
		/// ServiceStarAwardData: 'TabletCommanderAwardData' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { AwardCode: "", Name: "", Description: "", ImageName: "", Score: 0.0, TimesTakenCount: 0, Group: 0 } in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ITabletCommanderAwardData ServiceStarAwardData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Criteria: 'TabletCommanderAwardCriteria' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { Description: "", CompletionValue: 0.0, OriginalValue: 0.0, AbsoluteValue: 0.0 } in PVZGW1, Warsaw, { Description: "", CompletionValue: 0.0, OriginalValue: 0.0, Value: 0.0 } in Tunguska.<br/>
		/// </remarks>
		ITabletCommanderAwardCriteria Criteria
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
