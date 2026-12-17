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

/// <summary>BFServerSettings, in Havana, Venice, Warsaw.</summary>
public interface IBFServerSettings : ISystemSettings
{
	/// <summary>In Havana.</summary>
	bool AggressiveAutoBalance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AlternateEORTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AlwaysAllowedToSpectate { get; set; }
	bool AutoBalance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BackendConnectDelay { get; set; }
	string BannerUrl { get; set; }
	/// <summary>In Havana, Venice.</summary>
	float CTFRoundTimeModifier { get; set; }
	/// <summary>In Havana.</summary>
	bool CommanderKillswitchEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int CommanderRankThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DataSanityCheckEnabled { get; set; }
	int DeathmatchFriendZoneFallbackCount { get; set; }
	VoiceChannel DefaultVoiceChannel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisableBattlePickups { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> DisabledLevels { get; set; }
	/// <summary>In Havana.</summary>
	bool EnableProviderIdCheck { get; set; }
	/// <summary>In Havana.</summary>
	bool ForceConsolePlayerLimits { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ForceSquadForPlayerTag { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ForceSquadForPlayerTagSquad { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ForceTeamAndSquadForPlayers { get; set; }
	string ForceTeamForPlayerTag { get; set; }
	int ForceTeamForPlayerTagTeam { get; set; }
	string GameMod { get; set; }
	uint GameSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint GunMasterWeaponsPresetIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HostEjectionOnMapRotationChangeEnabled { get; set; }
	/// <summary>In Havana.</summary>
	bool InventoryTemplateUpdateKillswitchEnabled { get; set; }
	bool IsKillerCameraEnabled { get; set; }
	bool IsManDownRotationEnabled { get; set; }
	bool KickAPlayerOnVIPJoin { get; set; }
	bool MapSequencerEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MaxNumSoldierCorpses { get; set; }
	uint NoInteractivityBanRoundCount { get; set; }
	float NoInteractivityThresholdLimit { get; set; }
	/// <summary>In Warsaw.</summary>
	int NoInteractivityTimeoutPlayerCountPerc { get; set; }
	float NoInteractivityTimeoutTime { get; set; }
	/// <summary>In Havana.</summary>
	bool NonVirtualAuthoritative { get; set; }
	bool OverrideAutoBalance { get; set; }
	string OverrideServerConfigurationStartTime { get; set; }
	/// <summary>In Venice.</summary>
	string PingSite { get; set; }
	/// <summary>In Venice.</summary>
	bool PremiumStatus { get; set; }
	string PunkBusterVersion { get; set; }
	int RoundLockdownCountdown { get; set; }
	int RoundMaxPlayerCount { get; set; }
	int RoundMinPlayerCount { get; set; }
	/// <summary>In Warsaw.</summary>
	int RoundPlayersReadyBypassTimer { get; set; }
	/// <summary>In Warsaw.</summary>
	int RoundPlayersReadyMinCount { get; set; }
	/// <summary>In Warsaw.</summary>
	int RoundPlayersReadyPercent { get; set; }
	int RoundRestartCountdown { get; set; }
	/// <summary>In Havana.</summary>
	int RoundStartReadyPlayersPercentPatch { get; set; }
	/// <summary>In Havana.</summary>
	int RoundStartReadyPlayersPercentRoundBased { get; set; }
	int RoundWarmupTimeout { get; set; }
	/// <summary>In Havana.</summary>
	int RoundsToWin { get; set; }
	string ServerAdministrationMapRotation { get; set; }
	string ServerAdministrationMapRotationInformation { get; set; }
	/// <summary>In Venice.</summary>
	uint ServerAdministrationRoundsPerMap { get; set; }
	string ServerAdministrationSettings { get; set; }
	int ServerConfigurationRefreshInterval { get; set; }
	string ServerDescription { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ServerExperience { get; set; }
	/// <summary>In Havana.</summary>
	string ServerGameConfigurationOverride { get; set; }
	string ServerMessage { get; set; }
	string ServerPreset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ServerType { get; set; }
	string Spectators { get; set; }
	uint TeamKillCountForKick { get; set; }
	uint TeamKillKickForBan { get; set; }
	float TeamKillValueDecreasePerSecond { get; set; }
	float TeamKillValueForKick { get; set; }
	float TeamKillValueIncrease { get; set; }
	/// <summary>In Havana.</summary>
	float TeamSwitchCooldownTime { get; set; }
	uint TeamSwitchImbalanceLimit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TicketBleedRateModifier { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UseSkillBasedBalancing { get; set; }
}
