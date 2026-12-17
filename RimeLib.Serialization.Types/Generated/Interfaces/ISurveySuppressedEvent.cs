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

/// <summary>SurveySuppressedEvent, in Venice, Warsaw.</summary>
public interface ISurveySuppressedEvent : IMetricEvent
{
	/// <summary>In Venice, Warsaw.</summary>
	string SuppressReason { get; set; }
}
