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
	/// TabletServiceStarProgression, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana.<br/>
	/// </remarks>
	public interface ITabletServiceStarProgression
	{
		/// <remarks>
		/// ServiceStarAwardData: 'TabletAwardData' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { AwardCode: "", Name: "", Description: "", ImageName: "", Score: 0.0, TimesTakenCount: 0, Group: 0 } in Havana.<br/>
		/// </remarks>
		ITabletAwardData ServiceStarAwardData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Criteria: 'TabletAwardCriteria' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Description: "", CompletionValue: 0.0, OriginalValue: 0.0, AbsoluteValue: 0.0 } in Havana.<br/>
		/// </remarks>
		ITabletAwardCriteria Criteria
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
