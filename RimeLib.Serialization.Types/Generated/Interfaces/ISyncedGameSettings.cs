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

/// <summary>SyncedGameSettings, in Havana, Venice, Warsaw.</summary>
public interface ISyncedGameSettings : ISystemSettings
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AimAssistRotationEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AimAssistSlowdownEnabled { get; set; }
	bool AllowClientSideDamageArbitration { get; set; }
	/// <summary>In Warsaw.</summary>
	float BadExperienceIconsHoldTime { get; set; }
	float BulletDamageModifier { get; set; }
	/// <summary>In Warsaw.</summary>
	float CriticalLatency { get; set; }
	/// <summary>In Warsaw.</summary>
	float CriticalLatencyVariation { get; set; }
	/// <summary>In Warsaw.</summary>
	float CriticalPacketLossRatio { get; set; }
	/// <summary>In Warsaw.</summary>
	float DemoteHighFrequencyScore { get; set; }
	uint DifficultyIndex { get; set; }
	bool DisableRegenerateHealth { get; set; }
	bool DisableToggleEntryCamera { get; set; }
	bool EnableFriendlyFire { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceReloadWholeMags { get; set; }
	/// <summary>In Havana.</summary>
	float FrameHistoryTimeSoldiers { get; set; }
	/// <summary>In Warsaw.</summary>
	float HighLatency { get; set; }
	/// <summary>In Warsaw.</summary>
	float HighLatencyVariation { get; set; }
	/// <summary>In Warsaw.</summary>
	float HighPacketLossRatio { get; set; }
	/// <summary>In Warsaw.</summary>
	float LowClientFps { get; set; }
	/// <summary>In Warsaw.</summary>
	float LowMonitorRefresh { get; set; }
	float ManDownTimeModifier { get; set; }
	float MaxAllowedLatency { get; set; }
	/// <summary>In Havana.</summary>
	uint MaxEnqueuedMoveCount { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxLatencyForHighFreq { get; set; }
	/// <summary>In Warsaw.</summary>
	float PromoteHighFrequencyScore { get; set; }
	/// <summary>In Havana.</summary>
	bool RandomStartingMap { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SpecEvent1 { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SpecEvent2 { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SpecEvent3 { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SpecEvent4 { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SpecEvent5 { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TireTrailsEnabled { get; set; }
}
