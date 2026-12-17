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

/// <summary>UIBattlepackInventoryWidgetData, in Havana.</summary>
public interface IUIBattlepackInventoryWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> CategorySelectedItemNonFocusedFill { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> CategorySelectedItemNonFocusedFont { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> InventoryCellTemplate { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SelectedCellStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> StepperEmptyFill { get; set; }
}
