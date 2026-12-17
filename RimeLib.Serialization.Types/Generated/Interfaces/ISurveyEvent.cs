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

/// <summary>SurveyEvent, in Venice, Warsaw.</summary>
public interface ISurveyEvent : IMetricEvent
{
	/// <summary>In Venice, Warsaw.</summary>
	int AnswerQuestion1 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int AnswerQuestion2 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int AnswerQuestion3 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int AnswerQuestion4 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int AnswerQuestion5 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string FreeTextField { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	GUID SurveyMetricLink { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string SurveyName { get; set; }
}
