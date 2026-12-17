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

/// <summary>UIHavanaNetPerfWidgetData, in Havana.</summary>
public interface IUIHavanaNetPerfWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	IUIElementColor BackgroundColor { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor CriticalValueColor { get; set; }
	/// <summary>In Havana.</summary>
	List<INetPerfDataColumn> DataColumns { get; set; }
	/// <summary>In Havana.</summary>
	List<INetPerfDataSeries> DataSeries { get; set; }
	/// <summary>In Havana.</summary>
	INetPerfGraphProperties GraphProperties { get; set; }
}
