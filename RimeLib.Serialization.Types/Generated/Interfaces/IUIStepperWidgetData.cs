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

/// <summary>UIStepperWidgetData, in Havana, Warsaw.</summary>
public interface IUIStepperWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor ArrowColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ArrowHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ArrowWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int CellSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int CellWidth { get; set; }
	/// <summary>In Havana.</summary>
	UIInputAction NavigateLeftAction { get; set; }
	/// <summary>In Havana.</summary>
	UIInputAction NavigateRightAction { get; set; }
}
