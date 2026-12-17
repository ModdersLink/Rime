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

/// <summary>UIHudBackgroundWidgetData, in Havana, Warsaw.</summary>
public interface IUIHudBackgroundWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	IUIElementColor BackgroundColor { get; set; }
	/// <summary>In Warsaw.</summary>
	float ColorScanlineAlpha { get; set; }
	/// <summary>In Warsaw.</summary>
	float ColorScanlineSpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	float ColorScanlineUVWrap { get; set; }
	/// <summary>In Warsaw.</summary>
	float CutoffMargin { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec2 Expand { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderDummiesSeparately { get; set; }
	/// <summary>In Warsaw.</summary>
	float ScanlineAlpha { get; set; }
	/// <summary>In Warsaw.</summary>
	float ScanlineSpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	float ScanlineUVWrap { get; set; }
	/// <summary>In Warsaw.</summary>
	string ShapeId { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementGenericStyle> Style { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseOpacitySetting { get; set; }
	/// <summary>In Warsaw.</summary>
	string UseOpacitySettingProfileOption { get; set; }
}
