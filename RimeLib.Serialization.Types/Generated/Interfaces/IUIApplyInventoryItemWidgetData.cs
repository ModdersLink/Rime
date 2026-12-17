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

/// <summary>UIApplyInventoryItemWidgetData, in Havana.</summary>
public interface IUIApplyInventoryItemWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	List<string> DummyListData { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LabelStyle { get; set; }
	/// <summary>In Havana.</summary>
	string PurchaseFailedPopupMessage { get; set; }
	/// <summary>In Havana.</summary>
	string PurchaseFailedPopupMessageTitle { get; set; }
	/// <summary>In Havana.</summary>
	float PurchaseTimeoutTime { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SlotFillStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TextListFont { get; set; }
}
