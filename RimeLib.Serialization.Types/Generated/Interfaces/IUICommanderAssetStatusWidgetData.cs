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

/// <summary>UICommanderAssetStatusWidgetData, in Havana, Warsaw.</summary>
public interface IUICommanderAssetStatusWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> AssetBackgroundData { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> AssetIconBackgroundData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 AssetIconSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<CommanderActionType> ExludedActions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> FontStyleCooldown { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> FontStyleDisabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> FontStyleEnabled { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> FontStyleOverHeat { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> FontStyleRunning { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> FontStyleWarmup { get; set; }
	/// <summary>In Havana.</summary>
	float IcebreakerFeedbackDuration { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor IcebreakerLineColor { get; set; }
	/// <summary>In Havana.</summary>
	float IcebreakerLineMaxSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float IcebreakerLineMinSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float IcebreakerLineSpread { get; set; }
	/// <summary>In Havana.</summary>
	float IcebreakerLineWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor IconCooldownColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor IconDisabledColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor IconEnabledColor { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor IconOverHeatColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor IconRunningColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor IconWarmupColor { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor InstanceAvailableColor { get; set; }
	/// <summary>In Havana.</summary>
	float InstanceIconPadding { get; set; }
	/// <summary>In Havana.</summary>
	float InstanceIconSize { get; set; }
	/// <summary>In Havana.</summary>
	string InstanceIconTextureName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> ObjectiveBackgroundData { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor OverHeatBackFadeInColor { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor OverHeatBackFadeOutColor { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor OverHeatBarColor { get; set; }
	/// <summary>In Havana.</summary>
	int ProgressCircleDiameter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFUIElement3SliceStatbarAlignedStyle> ProgressbarStyleCoolDown { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ProgressbarStyleOverHeat { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFUIElement3SliceStatbarAlignedStyle> ProgressbarStyleRunning { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFUIElement3SliceStatbarAlignedStyle> ProgressbarStyleWarmUp { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ProgressionFooterStyle { get; set; }
	/// <summary>In Havana.</summary>
	int ProgressionFooterWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int RowHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int RowSpacing { get; set; }
	/// <summary>In Havana.</summary>
	int SelectedRowHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int TextPadding { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TooltipFontStyleCooldown { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TooltipFontStyleDisabled { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TooltipFontStyleEnabled { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TooltipFontStyleOverHeat { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TooltipFontStyleRunning { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TooltipFontStyleWarmup { get; set; }
}
