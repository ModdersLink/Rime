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

/// <summary>HudTrackerData, in Venice.</summary>
public interface IHudTrackerData : IUIPartData
{
	/// <summary>In Venice.</summary>
	bool DisplayExtraInfo { get; set; }
	/// <summary>In Venice.</summary>
	float DistanceTextOffsetY { get; set; }
	/// <summary>In Venice.</summary>
	float FadeMinAlpha { get; set; }
	/// <summary>In Venice.</summary>
	float IconSize { get; set; }
	/// <summary>In Venice.</summary>
	float MaxDistance { get; set; }
	/// <summary>In Venice.</summary>
	float SecondFadeDistance { get; set; }
	/// <summary>In Venice.</summary>
	bool ShowDistance { get; set; }
	/// <summary>In Venice.</summary>
	float StartFadeDistance { get; set; }
	/// <summary>In Venice.</summary>
	float TrackerHudRadiusX { get; set; }
	/// <summary>In Venice.</summary>
	float TrackerHudRadiusY { get; set; }
}
