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

/// <summary>UIListDataBinding, in Havana, Venice, Warsaw.</summary>
public interface IUIListDataBinding : IUIDataBinding
{
	bool ClearListAtNavigationEvent { get; set; }
	bool DataIncludesButtonLayout { get; set; }
	IDefaultSelectionItem DefaultHighlightedRow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisableItemCaching { get; set; }
	string DisabledRows { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisplayDisabledItems { get; set; }
	UIListEmptyRowType EmptyRowType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableScaleToText { get; set; }
	bool FireHighlightOnMouseOut { get; set; }
	bool HighLightOnUpdate { get; set; }
	/// <summary>In Venice.</summary>
	bool KeepScrollOffset { get; set; }
	int ListIndex { get; set; }
	IUIDataSourceInfo ListQuery { get; set; }
	UIListNavigationType NavigationType { get; set; }
	IUIDataSourceInfo NavigationTypeSource { get; set; }
	int RowSpacing { get; set; }
	UIListRowType RowType { get; set; }
	bool ScreenRotationEnabled { get; set; }
	bool SendIndexWithEvent { get; set; }
	bool SpinnerEnabled { get; set; }
	List<IStaticListItem> StaticItems { get; set; }
	UIListUnFocusMode UnFocusMode { get; set; }
	bool Use3DSelection { get; set; }
	bool UseScrollBar { get; set; }
	bool Visible { get; set; }
}
