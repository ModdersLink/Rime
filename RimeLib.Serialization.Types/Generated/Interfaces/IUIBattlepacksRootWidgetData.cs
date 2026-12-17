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

/// <summary>UIBattlepacksRootWidgetData, in Havana.</summary>
public interface IUIBattlepacksRootWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	string PurchaseFailedPopup_MessageAlreadyOwned { get; set; }
	/// <summary>In Havana.</summary>
	string PurchaseFailedPopup_MessageBackendError { get; set; }
	/// <summary>In Havana.</summary>
	string PurchaseFailedPopup_MessageButtonOK { get; set; }
	/// <summary>In Havana.</summary>
	string PurchaseFailedPopup_MessageGeneral { get; set; }
	/// <summary>In Havana.</summary>
	string PurchaseFailedPopup_MessageInvalidConsumable { get; set; }
	/// <summary>In Havana.</summary>
	string PurchaseFailedPopup_MessageInvalidCurrency { get; set; }
	/// <summary>In Havana.</summary>
	string PurchaseFailedPopup_MessageInvalidItem { get; set; }
	/// <summary>In Havana.</summary>
	string PurchaseFailedPopup_MessageNotEnoughCash { get; set; }
	/// <summary>In Havana.</summary>
	string PurchaseFailedPopup_MessageNotUnlocked { get; set; }
	/// <summary>In Havana.</summary>
	string PurchaseFailedPopup_MessageTimeout { get; set; }
	/// <summary>In Havana.</summary>
	string PurchaseFailedPopup_MessageTitle { get; set; }
	/// <summary>In Havana.</summary>
	string PurchasePopup_ButtonCancel { get; set; }
	/// <summary>In Havana.</summary>
	string PurchasePopup_ButtonUseCash { get; set; }
	/// <summary>In Havana.</summary>
	string PurchasePopup_ButtonUseVoucher { get; set; }
	/// <summary>In Havana.</summary>
	string PurchasePopup_MainMessage { get; set; }
	/// <summary>In Havana.</summary>
	string PurchasePopup_Title { get; set; }
	/// <summary>In Havana.</summary>
	float PurchaseRequestTimeout { get; set; }
}
