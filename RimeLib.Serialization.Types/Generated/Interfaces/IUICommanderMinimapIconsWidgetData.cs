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

/// <summary>UICommanderMinimapIconsWidgetData, in Havana, Warsaw.</summary>
public interface IUICommanderMinimapIconsWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AirRadarMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SatelliteMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShowAllSquadOrders { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIVisualWidgetType VisualWidgetType { get; set; }
}
