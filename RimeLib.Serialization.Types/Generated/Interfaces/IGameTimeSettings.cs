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

/// <summary>GameTimeSettings, in Havana, Venice, Warsaw.</summary>
public interface IGameTimeSettings : ISystemSettings
{
	/// <summary>In Havana.</summary>
	float AddClampStallTickDelay { get; set; }
	/// <summary>In Havana.</summary>
	int AddClampStallTicks { get; set; }
	int ClampTicks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DebugFrameDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DoubleNoTickWait { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableSinglePlayerFixedTick { get; set; }
	int ForceDeltaTickCount { get; set; }
	float ForceDeltaTime { get; set; }
	bool ForceMultiplayerOneTickMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint ForceSimRate { get; set; }
	bool ForceSinglePlayerFixedTick { get; set; }
	bool ForceUseSleepTimer { get; set; }
	float JoinJobsTimeLimit { get; set; }
	float MaxInactiveVariableFps { get; set; }
	float MaxSimFps { get; set; }
	float MaxVariableFps { get; set; }
	float TimeScale { get; set; }
	bool UseWaitableTimers { get; set; }
	/// <summary>In Venice.</summary>
	float VSyncSubtractTime { get; set; }
	bool VariableSimTickTimeEnable { get; set; }
	int YieldTime { get; set; }
	float YieldTimeLimit { get; set; }
}
