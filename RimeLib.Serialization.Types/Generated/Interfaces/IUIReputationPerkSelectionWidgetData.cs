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

/// <summary>UIReputationPerkSelectionWidgetData, in Havana.</summary>
public interface IUIReputationPerkSelectionWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	IUIElementColor ArrowColor { get; set; }
	/// <summary>In Havana.</summary>
	float ButtonStickyness { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor ContextCircleActiveColor { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor ContextCircleInactiveColor { get; set; }
	/// <summary>In Havana.</summary>
	uint DeadzoneSize { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawDirectionArrow { get; set; }
	/// <summary>In Havana.</summary>
	List<string> HackerUpgradeSelectionSubWidgetNames { get; set; }
	/// <summary>In Havana.</summary>
	float InputReturnDelay { get; set; }
	/// <summary>In Havana.</summary>
	List<string> SelectionSubWidgetNames { get; set; }
}
