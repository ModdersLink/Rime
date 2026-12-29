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
	/// BoolChangedEventDescriptor, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IBoolChangedEventDescriptor
	{
		/// <remarks>
		/// EventName: 'CString' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: "OnChanged" in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		string EventName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventHash: 'Int32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		int EventHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Criteria: 'BoolChangedEventCriteria' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston, Tunguska.<br/>
		/// Default: { FromComparison: 0, ToComparison: 0, FromComparisonWithCurrentValue: false, ToComparisonWithPreviousValue: false, FromValue: false, ToValue: false } in Casablanca, Tunguska, { ToValueHash: 0, FromValueHash: 0, ToComparison: 0, FromComparison: 0, FromComparisonWithCurrentValue: false, ToComparisonWithPreviousValue: false } in Glacier, { FromComparison: 0, ToComparison: 0, ToValue: false, FromValue: false, ToComparisonWithPreviousValue: false, FromComparisonWithCurrentValue: false } in Kingston.<br/>
		/// </remarks>
		IBoolChangedEventCriteria Criteria
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
