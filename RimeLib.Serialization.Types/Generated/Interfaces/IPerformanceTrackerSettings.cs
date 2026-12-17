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

/// <summary>PerformanceTrackerSettings, in Havana, Venice, Warsaw.</summary>
public interface IPerformanceTrackerSettings : ISystemSettings
{
	bool Enabled { get; set; }
	float Interval { get; set; }
	bool JuiceLogPerformance { get; set; }
	bool SupressPerformanceStatsOnIdle { get; set; }
	bool SupressPerformanceStatsUntilSpawned { get; set; }
}
