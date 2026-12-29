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
	/// ReceivedAwardSurveyEvent, declared in Havana, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IReceivedAwardSurveyEvent :
		IMetricEvent
	{
		/// <remarks>
		/// AwardName: 'CString' in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string AwardName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurveyMetricLink: 'Guid' in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		Guid SurveyMetricLink
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
