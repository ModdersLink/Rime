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

/// <summary>TimingViewSettings, in Venice, Warsaw.</summary>
public interface ITimingViewSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	string AutolockNameFilter { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float AutolockThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int AverageFrameCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint BarHeight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	double BarMinTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint BarPad { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int BarSyncProcessor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawBarsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawCpuLegendEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawGpuLegendEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawLegendEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool DrawOnlySummaryEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawSpuLegendEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool FilterEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string FilterEventName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint FrameCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint FrameDelayCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int GpuBarFrameOffset { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int LegendColumnWidth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int LegendDisplayMode { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int LegendScreenOffset { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int MaxCpuLegendColumnCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxFrameEventCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int MaxGpuLegendColumnCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int MaxSpuLegendColumnCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SnoopEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string SnoopEventName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SnoopOnly { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SortByTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TimeOffset { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TimeRange { get; set; }
}
