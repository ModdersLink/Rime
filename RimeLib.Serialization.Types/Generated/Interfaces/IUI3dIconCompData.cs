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

/// <summary>UI3dIconCompData, in Venice.</summary>
public interface IUI3dIconCompData : IUIComponentData
{
	/// <summary>In Venice.</summary>
	bool CircularSnap { get; set; }
	/// <summary>In Venice.</summary>
	float DrawDistance { get; set; }
	/// <summary>In Venice.</summary>
	float FadeDistance { get; set; }
	/// <summary>In Venice.</summary>
	float FadeEndDistance { get; set; }
	/// <summary>In Venice.</summary>
	float HorisontalOffset { get; set; }
	/// <summary>In Venice.</summary>
	float IconSize { get; set; }
	/// <summary>In Venice.</summary>
	float MaxCloseFade { get; set; }
	/// <summary>In Venice.</summary>
	float MaxFarFade { get; set; }
	/// <summary>In Venice.</summary>
	float MaxLookAtThreshold { get; set; }
	/// <summary>In Venice.</summary>
	float MaxScaleMod { get; set; }
	/// <summary>In Venice.</summary>
	int MaxTagUpdatesPerFrame { get; set; }
	/// <summary>In Venice.</summary>
	float MaxXRotation { get; set; }
	/// <summary>In Venice.</summary>
	float MaxYRotation { get; set; }
	/// <summary>In Venice.</summary>
	float MinLookAtThreshold { get; set; }
	/// <summary>In Venice.</summary>
	float MinLookAtThresholdDistance { get; set; }
	/// <summary>In Venice.</summary>
	float MinimumDrawDistance { get; set; }
	/// <summary>In Venice.</summary>
	float MinimumFadeDistance { get; set; }
	/// <summary>In Venice.</summary>
	bool OnlyShowSnapped { get; set; }
	/// <summary>In Venice.</summary>
	Vec2 PixelOffset { get; set; }
	/// <summary>In Venice.</summary>
	float ScaleDistance { get; set; }
	/// <summary>In Venice.</summary>
	float ShowEngineerArmorThreshold { get; set; }
	/// <summary>In Venice.</summary>
	float ShowLabelRange { get; set; }
	/// <summary>In Venice.</summary>
	float ShowMedicHealthThreshold { get; set; }
	/// <summary>In Venice.</summary>
	float ShowSupportAmmoThreshold { get; set; }
	/// <summary>In Venice.</summary>
	float ShrinkSnapAnimationTime { get; set; }
	/// <summary>In Venice.</summary>
	float SnapCenterYOffset { get; set; }
	/// <summary>In Venice.</summary>
	bool SnapIcons { get; set; }
	/// <summary>In Venice.</summary>
	float SnapSafeZone { get; set; }
	/// <summary>In Venice.</summary>
	float TeamRadioDistance { get; set; }
	/// <summary>In Venice.</summary>
	float TrackerHudRadiusX { get; set; }
	/// <summary>In Venice.</summary>
	float TrackerHudRadiusY { get; set; }
	/// <summary>In Venice.</summary>
	float VerticalOffset { get; set; }
	/// <summary>In Venice.</summary>
	float VerticalOffsetMaxOffset { get; set; }
	/// <summary>In Venice.</summary>
	float VerticalOffsetScaleFactor { get; set; }
}
