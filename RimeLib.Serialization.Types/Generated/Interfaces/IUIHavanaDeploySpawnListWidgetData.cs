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

/// <summary>UIHavanaDeploySpawnListWidgetData, in Havana.</summary>
public interface IUIHavanaDeploySpawnListWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	uint BaseSortValue { get; set; }
	/// <summary>In Havana.</summary>
	string ButtonBarNextLabel { get; set; }
	/// <summary>In Havana.</summary>
	string ButtonBarPrevLabel { get; set; }
	/// <summary>In Havana.</summary>
	int ButtonBarSortOrderNext { get; set; }
	/// <summary>In Havana.</summary>
	int ButtonBarSortOrderPrev { get; set; }
	/// <summary>In Havana.</summary>
	uint CapturePointSortValue { get; set; }
	/// <summary>In Havana.</summary>
	bool GreedySpawnCursorOwnership { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaDeploySpawnListItemStyle ItemStyle_HoveringEnabled { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaDeploySpawnListItemStyle ItemStyle_HoveringSelectedEnabled { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaDeploySpawnListItemStyle ItemStyle_PressingEnabled { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaDeploySpawnListItemStyle ItemStyle_PressingSelectedEnabled { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaDeploySpawnListItemStyle ItemStyle_SelectedDisabled { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaDeploySpawnListItemStyle ItemStyle_SelectedEnabled { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaDeploySpawnListItemStyle ItemStyle_UnselectedDisabled { get; set; }
	/// <summary>In Havana.</summary>
	IUIHavanaDeploySpawnListItemStyle ItemStyle_UnselectedEnabled { get; set; }
	/// <summary>In Havana.</summary>
	float ItemsScrollBarMargin { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ItemsScrollBarStyle { get; set; }
	/// <summary>In Havana.</summary>
	float ItemsScrollBarWidth { get; set; }
	/// <summary>In Havana.</summary>
	string ListElementName { get; set; }
	/// <summary>In Havana.</summary>
	string PlayerDeadIconName { get; set; }
	/// <summary>In Havana.</summary>
	string PlayerHealthIconElementPrefix { get; set; }
	/// <summary>In Havana.</summary>
	float PlayerSuppressedDamageTime { get; set; }
	/// <summary>In Havana.</summary>
	string PlayerSuppressedIconName { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowBase { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowButtonBarNext { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowButtonBarPrev { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowCapturePoints { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowDisabledSpawnPoints { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowEmptySquadmateSlots { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowSpawnBeacons { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowSquadmates { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowVehicles { get; set; }
	/// <summary>In Havana.</summary>
	string SpawnItemBackgroundElementPrefix { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SpawnItemWidgetTemplate { get; set; }
	/// <summary>In Havana.</summary>
	string SpawnNameElementPrefix { get; set; }
	/// <summary>In Havana.</summary>
	UIElementAlignment SpawnNameHorizAlign { get; set; }
	/// <summary>In Havana.</summary>
	UIElementAlignment SpawnNameVertAlign { get; set; }
	/// <summary>In Havana.</summary>
	string SpawnTypeIconElementPrefix { get; set; }
	/// <summary>In Havana.</summary>
	uint SquadmateSortValue { get; set; }
	/// <summary>In Havana.</summary>
	uint VehicleSortValue { get; set; }
}
