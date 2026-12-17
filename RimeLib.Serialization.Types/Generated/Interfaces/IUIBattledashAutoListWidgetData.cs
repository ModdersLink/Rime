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

/// <summary>UIBattledashAutoListWidgetData, in Havana, Warsaw.</summary>
public interface IUIBattledashAutoListWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIAutoListCategoryData> Categories { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DrawHiddenRowsCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> EmptyHeaderInfoWidget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HasRowImages { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> HeaderBackgroundFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> HeaderFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HeaderHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HeaderLeftMargin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HeaderPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIElementAlignment HeaderTextAlignment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HighlightAnimationSpeed { get; set; }
	/// <summary>In Havana.</summary>
	string LegendaryIconPathFormat { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ListPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> ListRowWidget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PinholeMarkerSize { get; set; }
	/// <summary>In Havana.</summary>
	string RankIconPathFormat { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> RowBackgroundFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementScrollbarStyle> ScrollBarStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollbarMargin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollbarWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UseStickyCategories { get; set; }
}
