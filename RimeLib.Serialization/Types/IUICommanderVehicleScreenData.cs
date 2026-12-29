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
	/// UICommanderVehicleScreenData, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUICommanderVehicleScreenData :
		IUIDeployScreenData,
		IBFUICppScreenData
	{
		/// <summary>
		/// The type of UICommanderVehicleScreenData.MenuButtonStyle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementButtonStyle?: 'UIElementButtonStyle' from Havana, PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementButtonStyle?: 'BFUILegacyElementButtonStyle' from Tunguska.<br/>
		/// </remarks>
		public union MenuButtonStyleUnion(IUIElementButtonStyle?, IBFUILegacyElementButtonStyle?);

		/// <summary>
		/// The type of UICommanderVehicleScreenData.MenuButtonDisabledStyle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementButtonStyle?: 'UIElementButtonStyle' from Havana, PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementButtonStyle?: 'BFUILegacyElementButtonStyle' from Tunguska.<br/>
		/// </remarks>
		public union MenuButtonDisabledStyleUnion(IUIElementButtonStyle?, IBFUILegacyElementButtonStyle?);

		/// <summary>
		/// The type of UICommanderVehicleScreenData.MenuButtonProgressStyle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementButtonStyle?: 'UIElementButtonStyle' from Havana, PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementButtonStyle?: 'BFUILegacyElementButtonStyle' from Tunguska.<br/>
		/// </remarks>
		public union MenuButtonProgressStyleUnion(IUIElementButtonStyle?, IBFUILegacyElementButtonStyle?);

		/// <remarks>
		/// CrosshairEnabledColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor CrosshairEnabledColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairDisabledColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor CrosshairDisabledColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedSquadBackgroundColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor SelectedSquadBackgroundColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuIconColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor MenuIconColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuIconDisabledColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor MenuIconDisabledColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuIconHoverColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor MenuIconHoverColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuIconCooldownColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor MenuIconCooldownColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuIconWarmupColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor MenuIconWarmupColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuIconRunningColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor MenuIconRunningColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedSquadFont: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? SelectedSquadFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnselectedSquadFont: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? UnselectedSquadFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedSquadTextPadding: 'Vec2' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec2 SelectedSquadTextPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyObjectiveActions: 'CommanderActionType[]' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<CommanderActionType> EnemyObjectiveActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyObjectiveActions: 'CommanderActionType[]' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<CommanderActionType> FriendlyObjectiveActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyCPActions: 'CommanderActionType[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<CommanderActionType> FriendlyCPActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyExcludingNeutralCPActions: 'CommanderActionType[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<CommanderActionType> EnemyExcludingNeutralCPActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BloodMoneyVaultAndCounterActions: 'CommanderActionType[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<CommanderActionType> BloodMoneyVaultAndCounterActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyActionInstanceActions: 'CommanderActionType[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<CommanderActionType> EnemyActionInstanceActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyBackdoorActions: 'CommanderActionType[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<CommanderActionType> FriendlyBackdoorActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyBackdoorActions: 'CommanderActionType[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<CommanderActionType> EnemyBackdoorActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeutralBackdoorActions: 'CommanderActionType[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<CommanderActionType> NeutralBackdoorActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeutralCPActions: 'CommanderActionType[]' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<CommanderActionType> NeutralCPActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadActions: 'CommanderActionType[]' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<CommanderActionType> SquadActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerActions: 'CommanderActionType[]' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<CommanderActionType> PlayerActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeActions: 'CommanderActionType[]' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<CommanderActionType> FreeActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TopAlignedAssets: 'CommanderActionType[]' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<CommanderActionType> TopAlignedAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightAlignedAssets: 'CommanderActionType[]' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<CommanderActionType> RightAlignedAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BottomAlignedAssets: 'CommanderActionType[]' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<CommanderActionType> BottomAlignedAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftAlignedAssets: 'CommanderActionType[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<CommanderActionType> LeftAlignedAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuEnableAnimSpeed: 'Float32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: 10.0 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		float MenuEnableAnimSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuDisableAnimSpeed: 'Float32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: 5.0 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		float MenuDisableAnimSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuEnableAnimDistance: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 20.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float MenuEnableAnimDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuDisableAnimDistance: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 20.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float MenuDisableAnimDistance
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
		/// MenuButtonPadding: 'Int32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 3 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		int MenuButtonPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuButtonSize: 'Vec2' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { x: 32.0, y: 32.0 } in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec2 MenuButtonSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuButtonStyle: 'UIElementButtonStyle' in Havana, PVZGW1, Warsaw, 'BFUILegacyElementButtonStyle' in Tunguska.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		MenuButtonStyleUnion MenuButtonStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuButtonDisabledStyle: 'UIElementButtonStyle' in Havana, PVZGW1, Warsaw, 'BFUILegacyElementButtonStyle' in Tunguska.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		MenuButtonDisabledStyleUnion MenuButtonDisabledStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuButtonProgressStyle: 'UIElementButtonStyle' in Havana, PVZGW1, Warsaw, 'BFUILegacyElementButtonStyle' in Tunguska.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		MenuButtonProgressStyleUnion MenuButtonProgressStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledButtonFont: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? EnabledButtonFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledButtonFont: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? DisabledButtonFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuIconSize: 'Vec2' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { x: 32.0, y: 32.0 } in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec2 MenuIconSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollThreshold3dView: 'UInt32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 3 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint ScrollThreshold3dView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeThreshold3dView: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float TimeThreshold3dView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinZoomThreshold3dView: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.1 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float MinZoomThreshold3dView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseSpeed3dView: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.1 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float MouseSpeed3dView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionDescriptions: 'ActionDescription[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IActionDescription> ActionDescriptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionHints: 'ActionDescription[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IActionDescription> ActionHints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrosshairEdgePushTranslateSpeed: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.6 in Havana.<br/>
		/// </remarks>
		float CrosshairEdgePushTranslateSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualWidgetType: 'UIVisualWidgetType' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0 in Tunguska.<br/>
		/// </remarks>
		new UIVisualWidgetType VisualWidgetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedSquadEffect: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? SelectedSquadEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapFocusMargins: 'Vec4' in Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Tunguska.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Tunguska.<br/>
		/// </remarks>
		new IVec4 MapFocusMargins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnselectedSquadEffect: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? UnselectedSquadEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledButtonEffect: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? EnabledButtonEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledButtonEffect: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? DisabledButtonEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
