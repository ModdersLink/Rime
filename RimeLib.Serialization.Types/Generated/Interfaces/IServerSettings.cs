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

/// <summary>ServerSettings, in Havana, Venice, Warsaw.</summary>
public interface IServerSettings : ISystemSettings
{
	bool AILooksIntoCamera { get; set; }
	bool AdministrationEnabled { get; set; }
	bool AdministrationEventsEnabled { get; set; }
	bool AdministrationLogEnabled { get; set; }
	string AdministrationPassword { get; set; }
	bool AdministrationServerNameRestricted { get; set; }
	bool AdministrationTimeStampLogNames { get; set; }
	/// <summary>In Venice.</summary>
	bool AllowIndestructibleParts { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowOverrideInternetSimulation { get; set; }
	bool AutoUnspawnBangers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ICongestionControlSettings CongestionCtrl { get; set; }
	/// <summary>In Venice.</summary>
	float CorruptionChance { get; set; }
	bool DeathmatchDebugInfo { get; set; }
	bool DebrisClusterEnabled { get; set; }
	string DebugMenuClick { get; set; }
	int DedicatedServerCpu { get; set; }
	bool DisableCutscenes { get; set; }
	bool DrawActivePhysicsObjects { get; set; }
	/// <summary>In Venice.</summary>
	float DropSpikeChance { get; set; }
	/// <summary>In Venice.</summary>
	float DuplicationChance { get; set; }
	bool EnableAnimationCulling { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableServerFpsTracking { get; set; }
	bool FallBackToSquadSpawn { get; set; }
	/// <summary>In Havana.</summary>
	bool FastReplicationStatesEnabled { get; set; }
	bool ForcePlaylist { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FrameHistoryTime { get; set; }
	/// <summary>In Warsaw.</summary>
	float FrameHistoryTimeSoldiers { get; set; }
	bool HavokCaptureToFile { get; set; }
	bool HavokVisualDebugger { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HighFrequencyUpdateAllowedOnGen3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HighFrequencyUpdateEnabled { get; set; }
	float HumanHealthMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IInternetSimulationSettings IncomingInternetSimulation { get; set; }
	uint IncomingRate { get; set; }
	float IngameTimeout { get; set; }
	string InstancePath { get; set; }
	bool IsAiEnabled { get; set; }
	bool IsDesertingAllowed { get; set; }
	bool IsDestructionEnabled { get; set; }
	/// <summary>In Venice.</summary>
	bool IsInternetSimulationEnabled { get; set; }
	bool IsNetworkStatsEnabled { get; set; }
	/// <summary>In Venice.</summary>
	bool IsPresenceEnabled { get; set; }
	bool IsRanked { get; set; }
	/// <summary>In Venice.</summary>
	bool IsReconfigurable { get; set; }
	bool IsRenderDamageEvents { get; set; }
	bool IsSoldierAnimationEnabled { get; set; }
	bool IsSoldierDetailedCollisionEnabled { get; set; }
	bool IsStatsEnabled { get; set; }
	/// <summary>In Venice.</summary>
	bool IsTreeDestructionEnabled { get; set; }
	bool JobEnable { get; set; }
	bool LoadSavePoint { get; set; }
	float LoadingTimeout { get; set; }
	/// <summary>In Venice.</summary>
	float MaxDropDuration { get; set; }
	/// <summary>In Venice.</summary>
	float MaxLatency { get; set; }
	/// <summary>In Venice.</summary>
	uint MaxQueriesPerSecond { get; set; }
	/// <summary>In Venice.</summary>
	float MinDropDuration { get; set; }
	/// <summary>In Venice.</summary>
	float MinLatency { get; set; }
	float OutgoingFrequency { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OutgoingHighFrequency { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint OutgoingHighFrequencyRate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OutgoingHighFrequencyRconCap { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IInternetSimulationSettings OutgoingInternetSimulation { get; set; }
	uint OutgoingRate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OverrideRemoteInternetSimulation { get; set; }
	/// <summary>In Venice.</summary>
	float PacketDrops { get; set; }
	uint PlayerCountNeededForMultiplayer { get; set; }
	string Playlist { get; set; }
	/// <summary>In Venice.</summary>
	bool QueryProviderEnabled { get; set; }
	bool RegulatedAIThrottle { get; set; }
	string RemoteAdministrationPort { get; set; }
	uint RemoteControlPort { get; set; }
	/// <summary>In Venice.</summary>
	float ReorderingChance { get; set; }
	bool RespawnOnDeathPosition { get; set; }
	float RespawnTimeModifier { get; set; }
	uint SaveGameVersion { get; set; }
	string SavePoint { get; set; }
	bool ScoringLogEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	float ServerFpsLowThresholdCritPerc { get; set; }
	/// <summary>In Warsaw.</summary>
	float ServerFpsLowThresholdPerc { get; set; }
	/// <summary>In Warsaw.</summary>
	float ServerFpsStallThreshold { get; set; }
	string ServerName { get; set; }
	string ServerPassword { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ServerSidePatchingEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ServerStallSmoothingEnabled { get; set; }
	bool ShowTriggerDebugText { get; set; }
	/// <summary>In Venice.</summary>
	bool ThreadedLoadingEnable { get; set; }
	bool ThreadingEnable { get; set; }
	bool TimeoutGame { get; set; }
	float TimeoutTime { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TrialAccountOnUnofficialKick { get; set; }
	bool UnlockResolver { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseDebugSocket { get; set; }
	bool VegetationEnabled { get; set; }
	bool VehicleSpawnAllowed { get; set; }
	float VehicleSpawnDelayModifier { get; set; }
	bool WaterPhysicsEnabled { get; set; }
}
