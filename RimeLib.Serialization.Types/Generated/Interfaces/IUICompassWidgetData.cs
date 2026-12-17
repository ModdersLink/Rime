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

/// <summary>UICompassWidgetData, in Havana, Warsaw.</summary>
public interface IUICompassWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	uint DirectionMakerCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor DirectionMarkerColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DirectionMarkerLineLength { get; set; }
}
