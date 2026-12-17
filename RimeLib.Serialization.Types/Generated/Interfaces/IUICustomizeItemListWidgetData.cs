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

/// <summary>UICustomizeItemListWidgetData, in Warsaw.</summary>
public interface IUICustomizeItemListWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> CategoryButtonTemplate { get; set; }
	/// <summary>In Warsaw.</summary>
	float CategoryItemsSpacing { get; set; }
	/// <summary>In Warsaw.</summary>
	float CategorySpacing { get; set; }
	/// <summary>In Warsaw.</summary>
	float ItemSpacing { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> ItemTemplate { get; set; }
	/// <summary>In Warsaw.</summary>
	float ItemsScrollbarMargin { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementScrollbarStyle> ItemsScrollbarStyle { get; set; }
	/// <summary>In Warsaw.</summary>
	float ItemsScrollbarWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	int SelectedItemId { get; set; }
	/// <summary>In Warsaw.</summary>
	int SelectedSlot { get; set; }
	/// <summary>In Warsaw.</summary>
	int SelectedState { get; set; }
	/// <summary>In Warsaw.</summary>
	int SelectedTab { get; set; }
}
