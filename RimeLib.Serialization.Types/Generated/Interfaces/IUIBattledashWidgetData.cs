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

/// <summary>UIBattledashWidgetData, in Havana, Warsaw.</summary>
public interface IUIBattledashWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float AnimationSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DrawPanesInGame { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIBattledashIndicatorData> Gen3Indicators { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor IconColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor IconHighlightColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IconNumberPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IconPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> IndicatorFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> IndicatorHighlightFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIBattledashIndicatorData> Indicators { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LoadingDisplayUpdateFrequency { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NotificationAnimationTime { get; set; }
	/// <summary>In Havana.</summary>
	float NotificationDisplayMaxTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NotificationDisplayTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NotificationFadeOutTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> NotificationFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NotificationVOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OverrideLabelWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor PaneBackgroundColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PaneSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Rotation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScaleUpSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpinAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartPointX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartPointY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TabContextTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint inGame { get; set; }
}
