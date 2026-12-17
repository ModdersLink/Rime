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

/// <summary>FramerateHistogramPerformanceEvent, in Venice, Warsaw.</summary>
public interface IFramerateHistogramPerformanceEvent : IMetricEvent
{
	/// <summary>In Venice, Warsaw.</summary>
	float Above60 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Below10 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Below15 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Below20 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Below25 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Below30 { get; set; }
	/// <summary>In Warsaw.</summary>
	float Below35 { get; set; }
	/// <summary>In Warsaw.</summary>
	float Below40 { get; set; }
	/// <summary>In Warsaw.</summary>
	float Below45 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Below5 { get; set; }
	/// <summary>In Warsaw.</summary>
	float Below50 { get; set; }
	/// <summary>In Warsaw.</summary>
	float Below55 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Below60 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	GUID PerformanceLink { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SpikeAverage { get; set; }
}
