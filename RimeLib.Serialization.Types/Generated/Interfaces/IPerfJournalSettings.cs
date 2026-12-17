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

/// <summary>PerfJournalSettings, in Warsaw.</summary>
public interface IPerfJournalSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	bool AutoJournalEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	int AutoJournalMinFrames { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AutoJournalScreenshot { get; set; }
	/// <summary>In Warsaw.</summary>
	float AutoJournalThresholdMs { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool JournalAllSPU { get; set; }
	/// <summary>In Warsaw.</summary>
	bool JournalExpensiveStats { get; set; }
	/// <summary>In Warsaw.</summary>
	int JournalFrameCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool JournalReportAverage { get; set; }
	/// <summary>In Warsaw.</summary>
	int JournalSampleInterval { get; set; }
}
