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

/// <summary>DebugSurveyEvent, in Venice, Warsaw.</summary>
public interface IDebugSurveyEvent : IMetricEvent
{
	/// <summary>In Venice, Warsaw.</summary>
	string PlayerName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	GUID SurveyMetricLink { get; set; }
}
