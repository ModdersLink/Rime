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

/// <summary>UITabBarWidgetData, in Havana, Warsaw.</summary>
public interface IUITabBarWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	bool Active { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> BackgroundFillData { get; set; }
	/// <summary>In Havana.</summary>
	float BarPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ButtonSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> ButtonStyle { get; set; }
	/// <summary>In Havana.</summary>
	UIElementAlignment ButtonTextHorizontalAlignment { get; set; }
	/// <summary>In Havana.</summary>
	float ButtonTextOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUITabBarButton> Buttons { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string DefaultIndexProperty { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> DisabledButtonStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DistributeSizeEqually { get; set; }
	/// <summary>In Havana.</summary>
	int ForceHoveredIndex { get; set; }
	/// <summary>In Havana.</summary>
	UIInputAction LeftTabInputAction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MaxVisibleButtons { get; set; }
	/// <summary>In Warsaw.</summary>
	string NavArrowTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NavPadding { get; set; }
	/// <summary>In Havana.</summary>
	TabBarContentIndicatorAlignment NewContentAlignment { get; set; }
	/// <summary>In Havana.</summary>
	float NewContentAlpha { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor NewContentIconColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string NewContentIconName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 NewContentIconPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 NewContentIconScaling { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PCTabButtonLeftStyle { get; set; }
	/// <summary>In Havana.</summary>
	string PCTabButtonLeftText { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PCTabButtonRightStyle { get; set; }
	/// <summary>In Havana.</summary>
	string PCTabButtonRightText { get; set; }
	/// <summary>In Havana.</summary>
	float PCTabButtonSize { get; set; }
	/// <summary>In Havana.</summary>
	UIInputAction RightTabInputAction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int SelectedTab { get; set; }
	/// <summary>In Havana.</summary>
	float TabButtonSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseDPad { get; set; }
	/// <summary>In Havana.</summary>
	bool UseNewContentAlpha { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseStick { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseTabButtons { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VisibilityAnimationSpeed { get; set; }
}
