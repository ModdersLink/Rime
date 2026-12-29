///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// UICommanderAssetStatusWidgetData, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUICommanderAssetStatusWidgetData :
		IBFUIWidgetEntityData
	{
		/// <summary>
		/// The type of UICommanderAssetStatusWidgetData.ObjectiveBackgroundData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFillData?: 'UIElementFillData' from Havana, PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementFillData?: 'BFUILegacyElementFillData' from Tunguska.<br/>
		/// </remarks>
		public union ObjectiveBackgroundDataUnion(IUIElementFillData?, IBFUILegacyElementFillData?);

		/// <summary>
		/// The type of UICommanderAssetStatusWidgetData.AssetBackgroundData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFillData?: 'UIElementFillData' from Havana, PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementFillData?: 'BFUILegacyElementFillData' from Tunguska.<br/>
		/// </remarks>
		public union AssetBackgroundDataUnion(IUIElementFillData?, IBFUILegacyElementFillData?);

		/// <remarks>
		/// OverHeatBarColor: 'UIElementColor' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana.<br/>
		/// </remarks>
		IUIElementColor OverHeatBarColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeatBackFadeInColor: 'UIElementColor' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana.<br/>
		/// </remarks>
		IUIElementColor OverHeatBackFadeInColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeatBackFadeOutColor: 'UIElementColor' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana.<br/>
		/// </remarks>
		IUIElementColor OverHeatBackFadeOutColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceAvailableColor: 'UIElementColor' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana.<br/>
		/// </remarks>
		IUIElementColor InstanceAvailableColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconEnabledColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor IconEnabledColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconWarmupColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor IconWarmupColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconCooldownColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor IconCooldownColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconOverHeatColor: 'UIElementColor' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana.<br/>
		/// </remarks>
		IUIElementColor IconOverHeatColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconRunningColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor IconRunningColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconDisabledColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor IconDisabledColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IcebreakerLineColor: 'UIElementColor' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana.<br/>
		/// </remarks>
		IUIElementColor IcebreakerLineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressbarStyleWarmUp: 'BFUIElement3SliceStatbarAlignedStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IBFUIElement3SliceStatbarAlignedStyle? ProgressbarStyleWarmUp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressbarStyleRunning: 'BFUIElement3SliceStatbarAlignedStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IBFUIElement3SliceStatbarAlignedStyle? ProgressbarStyleRunning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressbarStyleCoolDown: 'BFUIElement3SliceStatbarAlignedStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IBFUIElement3SliceStatbarAlignedStyle? ProgressbarStyleCoolDown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressbarStyleOverHeat: 'BFUIElement3SliceStatbarAlignedStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IBFUIElement3SliceStatbarAlignedStyle? ProgressbarStyleOverHeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontStyleRunning: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? FontStyleRunning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontStyleDisabled: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? FontStyleDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontStyleEnabled: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? FontStyleEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontStyleWarmup: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? FontStyleWarmup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontStyleCooldown: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? FontStyleCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontStyleOverHeat: 'UIElementFontStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementFontStyle? FontStyleOverHeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowSpacing: 'Int32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 2 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		int RowSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowHeight: 'Int32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 32 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		int RowHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextPadding: 'Int32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 4 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		int TextPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedRowHeight: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 32 in Havana.<br/>
		/// </remarks>
		int SelectedRowHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressCircleDiameter: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 28 in Havana.<br/>
		/// </remarks>
		int ProgressCircleDiameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TooltipFontStyleRunning: 'UIElementFontStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementFontStyle? TooltipFontStyleRunning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TooltipFontStyleDisabled: 'UIElementFontStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementFontStyle? TooltipFontStyleDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TooltipFontStyleEnabled: 'UIElementFontStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementFontStyle? TooltipFontStyleEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TooltipFontStyleWarmup: 'UIElementFontStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementFontStyle? TooltipFontStyleWarmup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TooltipFontStyleCooldown: 'UIElementFontStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementFontStyle? TooltipFontStyleCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TooltipFontStyleOverHeat: 'UIElementFontStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementFontStyle? TooltipFontStyleOverHeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressionFooterStyle: 'BFUIElement3SliceStatbarAlignedStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IBFUIElement3SliceStatbarAlignedStyle? ProgressionFooterStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressionFooterWidth: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 32 in Havana.<br/>
		/// </remarks>
		int ProgressionFooterWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceIconTextureName: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "" in Havana.<br/>
		/// </remarks>
		string InstanceIconTextureName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceIconSize: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float InstanceIconSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceIconPadding: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float InstanceIconPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectiveBackgroundData: 'UIElementFillData' in Havana, PVZGW1, Warsaw, 'BFUILegacyElementFillData' in Tunguska.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ObjectiveBackgroundDataUnion ObjectiveBackgroundData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetBackgroundData: 'UIElementFillData' in Havana, PVZGW1, Warsaw, 'BFUILegacyElementFillData' in Tunguska.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		AssetBackgroundDataUnion AssetBackgroundData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetIconBackgroundData: 'UIElementFillData' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementFillData? AssetIconBackgroundData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetIconSize: 'Vec2' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { x: 32.0, y: 32.0 } in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec2 AssetIconSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IcebreakerLineWidth: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float IcebreakerLineWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IcebreakerLineMinSpeed: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.1 in Havana.<br/>
		/// </remarks>
		float IcebreakerLineMinSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IcebreakerLineMaxSpeed: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float IcebreakerLineMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IcebreakerLineSpread: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.5 in Havana.<br/>
		/// </remarks>
		float IcebreakerLineSpread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IcebreakerFeedbackDuration: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: -1.0 in Havana.<br/>
		/// </remarks>
		float IcebreakerFeedbackDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExludedActions: 'CommanderActionType[]' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<CommanderActionType> ExludedActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontEffectRunning: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? FontEffectRunning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontEffectDisabled: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? FontEffectDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontEffectEnabled: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? FontEffectEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontEffectWarmup: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? FontEffectWarmup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontEffectCooldown: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? FontEffectCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
