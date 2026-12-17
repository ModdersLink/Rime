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

/// <summary>UICommoRoseWidgetData, in Havana, Warsaw.</summary>
public interface IUICommoRoseWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> ActiveFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementRect ActiveRect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor ActiveRectColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUICommoRoseButtonInfo> ButtonInfo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ButtonStickyness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint DeadzoneSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DrawDirectionArrow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FastFadeSeconds { get; set; }
	/// <summary>In Havana.</summary>
	float HackerBrandingBorderWidth { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementRect HackerBrandingDefaultRect { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> HackerBrandingFontStyle { get; set; }
	/// <summary>In Havana.</summary>
	string HackerBrandingIconName { get; set; }
	/// <summary>In Havana.</summary>
	float HackerBrandingIconSize { get; set; }
	/// <summary>In Havana.</summary>
	float HackerBrandingPadding { get; set; }
	/// <summary>In Havana.</summary>
	string HackerBrandingSID { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> HackerBrandingStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HighlightBumpSeconds { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int HighlightBumps { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> InactiveFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementRect InactiveRect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor InactiveRectColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InputReturnDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SlowFadeSeconds { get; set; }
}
