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

/// <summary>UIHavanaEoRProgressionWidgetData, in Havana.</summary>
public interface IUIHavanaEoRProgressionWidgetData : IUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	bool AnimateLeftToRight { get; set; }
	/// <summary>In Havana.</summary>
	float AnimationDuration { get; set; }
	/// <summary>In Havana.</summary>
	float AnimationPauseDuration { get; set; }
	/// <summary>In Havana.</summary>
	float CategorySubItemPauseDuration { get; set; }
	/// <summary>In Havana.</summary>
	float CategorySubItemScaleTime { get; set; }
	/// <summary>In Havana.</summary>
	float CategorySubItemStartAlpha { get; set; }
	/// <summary>In Havana.</summary>
	float CategorySubItemStartScale { get; set; }
	/// <summary>In Havana.</summary>
	float LevelingUpFlashDuration { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor NewScoreColor { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor NonSelectedHoveredItemTint { get; set; }
	/// <summary>In Havana.</summary>
	float NonSelectedItemAlpha { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor NonSelectedItemTint { get; set; }
	/// <summary>In Havana.</summary>
	uint NumLevelUpFlashes { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor OldScoreColor { get; set; }
	/// <summary>In Havana.</summary>
	string PurchasableGadgetsSID { get; set; }
	/// <summary>In Havana.</summary>
	string PurchasableGadgetsTextureId { get; set; }
	/// <summary>In Havana.</summary>
	string PurchasableVehicleAccessoriesSID { get; set; }
	/// <summary>In Havana.</summary>
	string PurchasableVehicleAccessoriesTextureId { get; set; }
	/// <summary>In Havana.</summary>
	string PurchasableWeaponAccessoriesSID { get; set; }
	/// <summary>In Havana.</summary>
	string PurchasableWeaponAccessoriesTextureId { get; set; }
	/// <summary>In Havana.</summary>
	string PurchasableWeaponsSID { get; set; }
	/// <summary>In Havana.</summary>
	string PurchasableWeaponsTextureId { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> RankUpItemButtonStyle { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor RankUpItemLabelColor { get; set; }
	/// <summary>In Havana.</summary>
	float RankUpItemScaleTime { get; set; }
	/// <summary>In Havana.</summary>
	float RankUpItemStartScale { get; set; }
}
