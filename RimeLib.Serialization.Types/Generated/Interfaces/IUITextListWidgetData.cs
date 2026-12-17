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

/// <summary>UITextListWidgetData, in Havana, Warsaw.</summary>
public interface IUITextListWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AlwaysShowScrollbar { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint CategoryHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint CellSpacing { get; set; }
	/// <summary>In Havana.</summary>
	UITextListColumnType ColumnType { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DisabledRowFill { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DisabledRowFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> Font { get; set; }
	/// <summary>In Havana.</summary>
	bool IsLooping { get; set; }
	/// <summary>In Havana.</summary>
	UIInputAction NavigateDownAction { get; set; }
	/// <summary>In Havana.</summary>
	UIInputAction NavigateUpAction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint RowHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ScrollbarMargin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollbarWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> SelectedRowFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> SelectedRowFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementTableStyle> TableStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> WidgetTemplate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint XOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint XOffsetRight { get; set; }
}
