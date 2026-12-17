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

/// <summary>NestedList, in Havana, Venice, Warsaw.</summary>
public interface INestedList : IEbxSerializable
{
	IDefaultSelectionItem DefaultHighlighted { get; set; }
	IUIDataSourceInfo DynamicShowList { get; set; }
	bool HiddenOnPC { get; set; }
	bool HiddenOnXenon { get; set; }
	bool HighLightOnUpdate { get; set; }
	string Index { get; set; }
	string Label { get; set; }
	IUIDataSourceInfo ListDataSource { get; set; }
	UIListRowType RowType { get; set; }
	List<string> StaticItems { get; set; }
	bool UseAsNormalListRows { get; set; }
}
