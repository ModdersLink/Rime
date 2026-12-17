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

/// <summary>UIHavanaCustomizeItemScrollingListItemWidgetData, in Havana.</summary>
public interface IUIHavanaCustomizeItemScrollingListItemWidgetData : IUIHavanaCustomizeSelectionGroupSubWidgetData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BackgroundCanBuyStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BackgroundCantBuyStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BackgroundEquippedStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BackgroundLockedStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> IconBGCanBuyStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> IconBGCantBuyStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> IconBGEquippedStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> IconBGLockedStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> IconBGNormalStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LabelCanBuyStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LabelCantBuyStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LabelEquippedStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LabelLockedStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PriceCanBuyStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PriceCantBuyStyle { get; set; }
	/// <summary>In Havana.</summary>
	string PurchaseSelectString { get; set; }
}
