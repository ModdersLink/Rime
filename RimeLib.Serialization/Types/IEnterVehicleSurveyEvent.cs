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
	/// EnterVehicleSurveyEvent, declared in Havana, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IEnterVehicleSurveyEvent :
		IMetricEvent
	{
		/// <remarks>
		/// VehicleName: 'CString' in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string VehicleName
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
