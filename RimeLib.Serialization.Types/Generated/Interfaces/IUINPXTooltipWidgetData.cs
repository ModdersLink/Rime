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

/// <summary>UINPXTooltipWidgetData, in Havana, Warsaw.</summary>
public interface IUINPXTooltipWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool BlockedByScreen { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIInputAction CloseAction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ContentAlpha { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CursorBlinkRate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ExpansionTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FullscreenBackgroundFadeInDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FullscreenBackgroundFadeOutDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IconTextOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> IconTextureIds { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> InputEaterFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PaddingAfterButton { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 ParentScreenRect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PostBlinkTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PreBlinkTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUINPXTooltipWidgetLayout> PresetLayouts { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SecondaryBlinkTime { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowAnimationDrop { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShrinkTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TitleBodyFadeTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TitleLowerPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TitleTextRate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TitleTypingAnimationTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WaitingTime { get; set; }
}
