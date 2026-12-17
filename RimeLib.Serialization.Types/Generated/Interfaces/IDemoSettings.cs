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

/// <summary>DemoSettings, in Venice, Warsaw.</summary>
public interface IDemoSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool AllowOverwrite { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ChangePlayerInterval { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ForcedDeltaTickCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string LockToPlayerName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LockToRandomPlayer { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LogPerformance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LoopingDemo { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PauseOnStartup { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string PlaybackDemoFileName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string RecordDemoFileName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ShutdownOnDemoComplete { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint StartProfilingOnFrame { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint StopProfilingOnFrame { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SuppressDebugLog { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TakeScreenshotOnFrame { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string TimeDemo { get; set; }
}
