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

/// <summary>ClientSettings, in Havana, Venice, Warsaw.</summary>
public interface IClientSettings : ISystemSettings
{
	float AimScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowOverrideInternetSimulation { get; set; }
	bool AsyncClientBulletEntity { get; set; }
	bool AutoUnspawnDynamicObjects { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ConsoleInputEmulation { get; set; }
	/// <summary>In Venice.</summary>
	float CorruptionChance { get; set; }
	bool DebrisClusterEnabled { get; set; }
	bool DebugMenuOnLThumb { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DebugTrackAllPlayersInSpawnScreen { get; set; }
	/// <summary>In Venice.</summary>
	float DropSpikeChance { get; set; }
	/// <summary>In Venice.</summary>
	float DuplicationChance { get; set; }
	bool EffectsEnabled { get; set; }
	bool EmittersEnabled { get; set; }
	bool EnableRestTool { get; set; }
	bool ExtractPersistenceInformation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceEnabled { get; set; }
	/// <summary>In Havana.</summary>
	bool FrameInterpolationAudioUpdate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string GamepadGuid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Gen4aGamepadDeadZoneAxis { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Gen4aGamepadDeadZoneCenter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Gen4aGamepadDeadZoneOffsetAxis { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Gen4bGamepadDeadZoneAxis { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Gen4bGamepadDeadZoneCenter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Gen4bGamepadDeadZoneOffsetAxis { get; set; }
	bool HavokCaptureToFile { get; set; }
	bool HavokVDBShowsEffectsWorld { get; set; }
	/// <summary>In Havana.</summary>
	bool HavokVDBShowsRaycastWorld { get; set; }
	bool HavokVisualDebugger { get; set; }
	bool IgnoreClientFireRateMultiplier { get; set; }
	float IncomingFrequency { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IncomingHighFrequency { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint IncomingHighFrequencyRate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IInternetSimulationSettings IncomingInternetSimulation { get; set; }
	uint IncomingRate { get; set; }
	float IngameTimeout { get; set; }
	bool InputEnable { get; set; }
	bool InvertFreeCamera { get; set; }
	bool InvertPadPcRightStick { get; set; }
	bool InvertPitch { get; set; }
	bool InvertYaw { get; set; }
	/// <summary>In Venice.</summary>
	bool IsInternetSimulationEnabled { get; set; }
	/// <summary>In Venice.</summary>
	bool IsPresenceEnabled { get; set; }
	bool IsSpectator { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float JuiceDistanceThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool JuicePlayerReportPositionEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float JuiceTimeThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float JuiceVehicleDistanceThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float JuiceVehicleTimeThreshold { get; set; }
	bool LipSyncEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LoadMenu { get; set; }
	/// <summary>In Venice.</summary>
	bool LoadMenuA { get; set; }
	float LoadedTimeout { get; set; }
	float LoadingTimeout { get; set; }
	bool LocalVehicleSimulationEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LuaOptionSetEnable { get; set; }
	/// <summary>In Venice.</summary>
	float MaxDropDuration { get; set; }
	/// <summary>In Venice.</summary>
	float MaxIncomingLatency { get; set; }
	/// <summary>In Venice.</summary>
	float MaxLatency { get; set; }
	/// <summary>In Venice.</summary>
	float MinDropDuration { get; set; }
	/// <summary>In Venice.</summary>
	float MinIncomingLatency { get; set; }
	/// <summary>In Venice.</summary>
	float MinLatency { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MouseSensitivityFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MouseSensitivityMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MouseSensitivityPower { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MouseSensitivitySliderRange { get; set; }
	/// <summary>In Venice.</summary>
	bool OccludersEnabled { get; set; }
	bool OnDamageSpottingEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IInternetSimulationSettings OutgoingInternetSimulation { get; set; }
	uint OutgoingRate { get; set; }
	bool OvergrowthEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OverrideRemoteInternetSimulation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PCGamepadDeadZoneAxis { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PCGamepadDeadZoneCenter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PCGamepadDeadZoneOffsetAxis { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PS3GamepadDeadZoneAxis { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PS3GamepadDeadZoneCenter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PS3GamepadDeadZoneOffsetAxis { get; set; }
	/// <summary>In Venice.</summary>
	float PacketDrops { get; set; }
	bool PadRumbleEnabled { get; set; }
	bool PauseGameOnStartUp { get; set; }
	bool QuitGameOnServerDisconnect { get; set; }
	bool RenderTags { get; set; }
	/// <summary>In Venice.</summary>
	float ReorderingChance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SampleInputEveryVisualFrame { get; set; }
	bool Scheme0FlipY { get; set; }
	bool Scheme1FlipY { get; set; }
	bool Scheme2FlipY { get; set; }
	string ScreenshotFilename { get; set; }
	string ScreenshotSuffix { get; set; }
	bool ScreenshotToFile { get; set; }
	string SecondaryServerIp { get; set; }
	string ServerIp { get; set; }
	bool ShowBuildId { get; set; }
	bool SkipFastLevelLoad { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SkipFirstFastLevelLoad { get; set; }
	int SpawnPointIndex { get; set; }
	uint Team { get; set; }
	bool TerrainEnabled { get; set; }
	/// <summary>In Venice.</summary>
	bool ThreadedLoadingEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseDebugSocket { get; set; }
	bool UseGlobalGamePadInput { get; set; }
	bool UseMouseAndKeyboardSystem { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseOldKillerCamera { get; set; }
	bool VegetationEnabled { get; set; }
	bool VisualFrameInterpolation { get; set; }
	/// <summary>In Havana.</summary>
	bool VsyncDuringLoadingScreenEnable { get; set; }
	bool VsyncEnable { get; set; }
	bool WaterPhysicsEnabled { get; set; }
	bool WorldRenderEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float XenonGamepadDeadZoneAxis { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float XenonGamepadDeadZoneCenter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float XenonGamepadDeadZoneOffsetAxis { get; set; }
}
