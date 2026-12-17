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

/// <summary>UIScoringWidgetData, in Havana, Warsaw.</summary>
public interface IUIScoringWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float AggregatorAlphaDecreaseSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor AggregatorColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 AggregatorDrawRect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> AggregatorFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AggregatorLifetime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AggregatorScaleSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AggregatorTargetScale { get; set; }
	/// <summary>In Havana.</summary>
	UIElementAlignment AggregatorTextAlignment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AlphaScale { get; set; }
	/// <summary>In Havana.</summary>
	string AppendMoneyFormatSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool BlinkCursor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor BoostIconColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 BoostIconRect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CursorFrameRate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisplayKillInfo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DrawCursor { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor GCIconColor { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 GCIconRect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LineAlphaDecreaseSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LineDisplayTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LineHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> LineMajorFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> LineMinorFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LineScaleSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LineSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LineStartFadeTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LineTargetScale { get; set; }
	/// <summary>In Havana.</summary>
	float MajorEventMinDisplayTime { get; set; }
	/// <summary>In Havana.</summary>
	uint SDTableSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor ScoreAmountColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 ScoreAmountRect { get; set; }
	/// <summary>In Havana.</summary>
	UIElementAlignment ScoreAmountTextAlignment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 ScoreEventRect { get; set; }
	/// <summary>In Havana.</summary>
	UIElementAlignment ScoreEventTextAlignment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor ScoreTextColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShowEventTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SwipeSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 SwipeStartRect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SwipeTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint TableSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor WeaponTextColor { get; set; }
	/// <summary>In Havana.</summary>
	float WeaponVictimTextGap { get; set; }
}
