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

/// <summary>UIOptionsManagerWidgetData, in Havana, Warsaw.</summary>
public interface IUIOptionsManagerWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float AnimationDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AnimationTargetOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AskBeforeUnsavedLeave { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AutoScrollSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> ButtonStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> ButtonTemplate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MinAllowedResolutionHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint RowHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint RowSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollBarMargin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementScrollbarStyle> ScrollBarStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ScrollBarWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> SelectorTemplate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SelectorTextureMouseOver { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SelectorTextureNormal { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SelectorTextureSelected { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint SliderBackgroundPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> SliderBackgroundStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> SliderStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> SliderTemplate { get; set; }
}
