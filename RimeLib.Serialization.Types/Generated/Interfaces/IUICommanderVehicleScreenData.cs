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

/// <summary>UICommanderVehicleScreenData, in Havana, Warsaw.</summary>
public interface IUICommanderVehicleScreenData : IUIDeployScreenData
{
	/// <summary>In Havana.</summary>
	List<IActionDescription> ActionDescriptions { get; set; }
	/// <summary>In Havana.</summary>
	List<IActionDescription> ActionHints { get; set; }
	/// <summary>In Havana.</summary>
	List<int> BloodMoneyVaultAndCounterActions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<CommanderActionType> BottomAlignedAssets { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor CrosshairDisabledColor { get; set; }
	/// <summary>In Havana.</summary>
	float CrosshairEdgePushTranslateSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor CrosshairEnabledColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> DisabledButtonFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> EnabledButtonFont { get; set; }
	/// <summary>In Havana.</summary>
	List<int> EnemyActionInstanceActions { get; set; }
	/// <summary>In Havana.</summary>
	List<int> EnemyBackdoorActions { get; set; }
	/// <summary>In Havana.</summary>
	List<int> EnemyExcludingNeutralCPActions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<CommanderActionType> EnemyObjectiveActions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<CommanderActionType> FreeActions { get; set; }
	/// <summary>In Havana.</summary>
	List<int> FriendlyBackdoorActions { get; set; }
	/// <summary>In Havana.</summary>
	List<int> FriendlyCPActions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<CommanderActionType> FriendlyObjectiveActions { get; set; }
	/// <summary>In Havana.</summary>
	List<int> LeftAlignedAssets { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> MenuButtonDisabledStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MenuButtonPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> MenuButtonProgressStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 MenuButtonSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> MenuButtonStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MenuDisableAnimDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MenuDisableAnimSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MenuEnableAnimDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MenuEnableAnimSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor MenuIconColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor MenuIconCooldownColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor MenuIconDisabledColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor MenuIconHoverColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor MenuIconRunningColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 MenuIconSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor MenuIconWarmupColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinZoomThreshold3dView { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MouseSpeed3dView { get; set; }
	/// <summary>In Havana.</summary>
	List<int> NeutralBackdoorActions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<CommanderActionType> NeutralCPActions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<CommanderActionType> PlayerActions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFUIElement3SliceStatbarAlignedStyle> ProgressbarStyleCoolDown { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ProgressbarStyleOverHeat { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFUIElement3SliceStatbarAlignedStyle> ProgressbarStyleRunning { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFUIElement3SliceStatbarAlignedStyle> ProgressbarStyleWarmUp { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<CommanderActionType> RightAlignedAssets { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollThreshold3dView { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor SelectedSquadBackgroundColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> SelectedSquadFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 SelectedSquadTextPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<CommanderActionType> SquadActions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TimeThreshold3dView { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IList<CommanderActionType> TopAlignedAssets { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> UnselectedSquadFont { get; set; }
}
