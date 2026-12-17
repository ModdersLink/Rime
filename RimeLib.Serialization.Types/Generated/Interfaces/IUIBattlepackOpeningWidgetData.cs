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

/// <summary>UIBattlepackOpeningWidgetData, in Havana, Warsaw.</summary>
public interface IUIBattlepackOpeningWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	IUIElementColor AdvancedItemColor { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> AdvancedItemFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BattlepackOpeningCellPaintHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BattlepackOpeningCellPaintWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CellHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int CellSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> CellTemplate { get; set; }
	/// <summary>In Havana.</summary>
	float CellWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> DescriptionBackgroundFill { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIElementColor DistinguishedItemColor { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> DistinguishedItemFill { get; set; }
	/// <summary>In Warsaw.</summary>
	string HiddenCardTexture { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 IntroAnimTarget { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> NormalFill { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFontStyle> NormalFont { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 OutroAnimTarget { get; set; }
	/// <summary>In Havana.</summary>
	float OutroAnimTime { get; set; }
	/// <summary>In Havana.</summary>
	float OutroScale { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIElementColor PremiumItemColor { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> PremiumItemFill { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> RarityColors { get; set; }
	/// <summary>In Warsaw.</summary>
	string RevealedCardTexture { get; set; }
	/// <summary>In Havana.</summary>
	float SelectAnimTime { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> SelectedFill { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> SelectedLabelFill { get; set; }
	/// <summary>In Havana.</summary>
	float SelectedScale { get; set; }
	/// <summary>In Havana.</summary>
	float ShowItemsProgress { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIElementColor SpecialItemColor { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> SpecialItemFill { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIElementColor StandardItemColor { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> StandardItemFill { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIElementColor SuperiorItemColor { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementFillData> SuperiorItemFill { get; set; }
}
