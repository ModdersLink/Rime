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

/// <summary>UIPerformanceMetricSettings, in Havana, Warsaw.</summary>
public interface IUIPerformanceMetricSettings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string BadHeaderSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string BadSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string GoodHeaderSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string GoodSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HighThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LessIsBetter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LowThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MediumHeaderSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MediumSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIPerformanceMetric MetricType { get; set; }
}
