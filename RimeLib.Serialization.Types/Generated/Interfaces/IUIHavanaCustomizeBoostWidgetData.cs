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

/// <summary>UIHavanaCustomizeBoostWidgetData, in Havana.</summary>
public interface IUIHavanaCustomizeBoostWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	float ActivatingBoostTimeout { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowTopLevelBackOut { get; set; }
	/// <summary>In Havana.</summary>
	string BoostInfoLayerName { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaCustomizeBoostItemStyle BoostItemStyle_Hovering { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaCustomizeBoostItemStyle BoostItemStyle_Normal { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaCustomizeBoostItemStyle BoostItemStyle_Pressing { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaCustomizeBoostItemStyle BoostItemStyle_Selected { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BoostItemWidgetTemplate { get; set; }
	/// <summary>In Havana.</summary>
	float BoostItemsScrollBarMargin { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BoostItemsScrollBarStyle { get; set; }
	/// <summary>In Havana.</summary>
	float BoostItemsScrollBarWidth { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaCustomizeBoostClassItemStyle ClassItemStyle_Hovering { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaCustomizeBoostClassItemStyle ClassItemStyle_Normal { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaCustomizeBoostClassItemStyle ClassItemStyle_Pressing { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaCustomizeBoostClassItemStyle ClassItemStyle_Selected { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ClassItemWidgetTemplate { get; set; }
	/// <summary>In Havana.</summary>
	float MinActivatingBoostPopUpTime { get; set; }
	/// <summary>In Havana.</summary>
	string PopupBtnSid_AreYouSure_No { get; set; }
	/// <summary>In Havana.</summary>
	string PopupBtnSid_AreYouSure_Yes { get; set; }
	/// <summary>In Havana.</summary>
	string PopupBtnSid_Info_Ok { get; set; }
}
