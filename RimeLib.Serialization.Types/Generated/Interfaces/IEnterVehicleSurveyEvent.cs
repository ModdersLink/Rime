///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>EnterVehicleSurveyEvent, in Venice, Warsaw.</summary>
public interface IEnterVehicleSurveyEvent : IMetricEvent
{
	/// <summary>In Venice, Warsaw.</summary>
	GUID SurveyMetricLink { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string VehicleName { get; set; }
}
