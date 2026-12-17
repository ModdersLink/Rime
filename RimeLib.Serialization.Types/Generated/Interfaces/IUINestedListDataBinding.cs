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

/// <summary>UINestedListDataBinding, in Havana, Venice, Warsaw.</summary>
public interface IUINestedListDataBinding : IUIDataBinding
{
	bool ClearListAtNavigationEvent { get; set; }
	bool DataIncludesButtonLayout { get; set; }
	IDefaultSelectionItem DefaultHighlightedRow { get; set; }
	UIListEmptyRowType EmptyRowType { get; set; }
	bool HighLightOnUpdate { get; set; }
	bool InvertVisible { get; set; }
	/// <summary>In Venice.</summary>
	bool KeepScrollOffset { get; set; }
	int ListIndex { get; set; }
	UIListNavigationType NavigationType { get; set; }
	List<INestedList> NestedLists { get; set; }
	int RowSpacing { get; set; }
	UIListRowType RowType { get; set; }
	bool ScreenRotationEnabled { get; set; }
	int SelectorWidth { get; set; }
	bool SendIndexWithEvent { get; set; }
	bool Use3DSelection { get; set; }
	bool UseScrollBar { get; set; }
	IUIDataSourceInfo Visibility { get; set; }
	bool Visible { get; set; }
}
