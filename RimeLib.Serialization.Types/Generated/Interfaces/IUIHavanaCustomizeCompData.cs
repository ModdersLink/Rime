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

/// <summary>UIHavanaCustomizeCompData, in Havana.</summary>
public interface IUIHavanaCustomizeCompData : IUICustomizationCompData
{
	/// <summary>In Havana.</summary>
	float DataSyncAntiSpamTime { get; set; }
	/// <summary>In Havana.</summary>
	float DataSyncRequestTimeout { get; set; }
	/// <summary>In Havana.</summary>
	float InputDisabledTimeout { get; set; }
	/// <summary>In Havana.</summary>
	bool NewContentAccessorySlotListPulse { get; set; }
	/// <summary>In Havana.</summary>
	bool NewContentItemListPulse { get; set; }
	/// <summary>In Havana.</summary>
	bool NewContentSlotListPulse { get; set; }
	/// <summary>In Havana.</summary>
	bool NewItemPulse { get; set; }
	/// <summary>In Havana.</summary>
	float NewItemPulseFadeInLength { get; set; }
	/// <summary>In Havana.</summary>
	float NewItemPulseFadeOutLength { get; set; }
	/// <summary>In Havana.</summary>
	float NewItemPulseFrequency { get; set; }
	/// <summary>In Havana.</summary>
	float PurchaseReminderPhase1CashRequired { get; set; }
	/// <summary>In Havana.</summary>
	float PurchaseReminderPhase2CashRequired { get; set; }
	/// <summary>In Havana.</summary>
	float PurchaseReminderPhase2Frequency { get; set; }
	/// <summary>In Havana.</summary>
	int PurchaseReminderPhase2Rank { get; set; }
	/// <summary>In Havana.</summary>
	float PurchaseReminderPhase3CashRequired { get; set; }
	/// <summary>In Havana.</summary>
	float PurchaseReminderPhase3Frequency { get; set; }
}
