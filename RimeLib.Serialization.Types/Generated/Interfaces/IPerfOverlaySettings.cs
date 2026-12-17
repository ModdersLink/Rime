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

/// <summary>PerfOverlaySettings, in Warsaw.</summary>
public interface IPerfOverlaySettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	bool DrawCpuGraph { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawFcat { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawFps { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DrawFpsMethod { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawFrameGraph { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawGpuGraph { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawGraph { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DrawGraphMethod { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Warsaw.</summary>
	float FcatWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	float FpsTimePeriod { get; set; }
	/// <summary>In Warsaw.</summary>
	bool FrameFileLogEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint FrameTimeSource { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec2 GraphPos { get; set; }
	/// <summary>In Warsaw.</summary>
	uint LegendDisplayFormat { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TargetFpsIs60 { get; set; }
}
