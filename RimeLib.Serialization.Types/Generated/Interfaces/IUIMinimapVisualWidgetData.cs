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

/// <summary>UIMinimapVisualWidgetData, in Havana, Warsaw.</summary>
public interface IUIMinimapVisualWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor AreaColor { get; set; }
	/// <summary>In Warsaw.</summary>
	float CapturePointAreaAlpha { get; set; }
	/// <summary>In Warsaw.</summary>
	IUIElementColor CapturePointAreaNeutralColor { get; set; }
	/// <summary>In Warsaw.</summary>
	float CapturePointBlinkRate { get; set; }
	/// <summary>In Havana.</summary>
	bool IsPatternScreenRelative { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor JointColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string JointImage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor JointNameColor1 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor JointNameColor2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> JointNameFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string JointNameSequence { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor LineColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LineWidth { get; set; }
	/// <summary>In Havana.</summary>
	float MapAlphaValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MaskName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor MinimapColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NativeViewWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PatternSoftness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PatternWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderCapturePointArea { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RenderCombatArea { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor SecondaryColor { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UseCapturePointAreaNeutralColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseMask { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseStencil { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ViewVelocityExpandFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ViewVelocityMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ViewVelocityMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIVisualWidgetType WidgetType { get; set; }
}
