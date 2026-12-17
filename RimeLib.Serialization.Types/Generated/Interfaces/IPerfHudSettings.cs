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

/// <summary>PerfHudSettings, in Warsaw.</summary>
public interface IPerfHudSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	bool DrawConfigFile { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawCpuEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawGpuEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawSpuEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawUngroupedTimings { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SimpleSummaryMode { get; set; }
	/// <summary>In Warsaw.</summary>
	string TimerCategorySetName { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TimerCategorySetsEnable { get; set; }
}
