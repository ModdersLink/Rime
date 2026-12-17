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

/// <summary>GameSettings, in Havana, Venice, Warsaw.</summary>
public interface IGameSettings : ISystemSettings
{
	bool AdjustVehicleCenterOfMass { get; set; }
	bool AimAssistEnabled { get; set; }
	bool AimAssistUsePolynomials { get; set; }
	bool AllowDestructionOutsideCombatArea { get; set; }
	bool AutoAimEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CoreParallelDispatchJobsEnabled { get; set; }
	SKU CurrentSKU { get; set; }
	string DefaultLayerInclusion { get; set; }
	TeamId DefaultTeamId { get; set; }
	int DifficultyIndex { get; set; }
	CtrRef<IDifficultyDatas> DifficultySettings { get; set; }
	/// <summary>In Venice.</summary>
	bool EnableLoadingProfile { get; set; }
	/// <summary>In Havana.</summary>
	bool EnableServerFpsTracking { get; set; }
	bool ForceDisableFreeStreaming { get; set; }
	bool ForceFreeStreaming { get; set; }
	bool GameAdministrationEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IGameSettingsComponent> GameSettingsComponents { get; set; }
	bool HasUnlimitedAmmo { get; set; }
	bool HasUnlimitedMags { get; set; }
	RefArray<IInputConfigurationAsset> InputConfiguration { get; set; }
	bool IsGodMode { get; set; }
	bool IsJesusMode { get; set; }
	bool IsJesusModeAi { get; set; }
	CtrRef<ISubWorldInclusion> LayerInclusionTable { get; set; }
	string Level { get; set; }
	float LevelWarmUpTime { get; set; }
	LogFileCollisionMode LogFileCollisionMode { get; set; }
	bool LogFileEnable { get; set; }
	uint LogFileRotationHistoryLength { get; set; }
	uint LogHistory { get; set; }
	uint MaxPlayerCount { get; set; }
	uint MaxSpectatorCount { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IBlueprintBundleMetadataContainer> MetadataContainers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MinPlayerCountElimination { get; set; }
	uint PS3ContentRatingAge { get; set; }
	CtrRef<IPlayerData> Player { get; set; }
	bool ResourceRefreshAlwaysAllowed { get; set; }
	bool RotateLogs { get; set; }
	/// <summary>In Havana.</summary>
	float ServerFpsLowThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float ServerFpsStallThreshold { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoldierWeaponSwitchingData> SoldierWeaponSwitching { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string StartPoint { get; set; }
	float TimeBeforeSpawnIsAllowed { get; set; }
	float TimeToWaitForQuitTaskCompletion { get; set; }
	bool UseSingleWeaponSelector { get; set; }
	bool UseSpeedBasedDetailedCollision { get; set; }
	CtrRef<IVersionData> Version { get; set; }
}
