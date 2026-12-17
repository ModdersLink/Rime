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

/// <summary>UIPerformanceTestWidgetData, in Havana, Warsaw.</summary>
public interface IUIPerformanceTestWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float SecondsToProbe { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIPerformanceMetricSettings> Settings { get; set; }
}
