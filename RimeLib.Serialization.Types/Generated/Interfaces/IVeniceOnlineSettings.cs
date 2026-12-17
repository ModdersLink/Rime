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

/// <summary>VeniceOnlineSettings, in Havana, Venice, Warsaw.</summary>
public interface IVeniceOnlineSettings : ISystemSettings
{
	/// <summary>In Havana, Warsaw.</summary>
	BackendType Backend { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string BattlelogApiUrl { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool BattlelogMidGameReportActive { get; set; }
	/// <summary>In Venice.</summary>
	bool BattlelogReport { get; set; }
	string BattlelogReportURL { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int BlazeClientConnectionTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int BlazeClientTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool BlazeDisableAllStatsDownloading { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool BlazeDisableAssociationLists { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool BlazeDisableDownloadFriendsStats { get; set; }
	int BlazeLogLevel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int BlazeServerConnectionTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int BlazeServerTimeout { get; set; }
	/// <summary>In Havana.</summary>
	ClientConfigDownloadStatus ClientCfgDLStatus { get; set; }
	string ClientGameConfigurationOverride { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ClientIsPresenceEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Country { get; set; }
	int DirtySockLogLevel { get; set; }
	/// <summary>In Havana.</summary>
	bool DirtySockServerHandleICMP { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int DirtySockServerPacketQueueCapacity { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableBeta { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableBetaSharing { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableCompetitive { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisableDurangoVoip { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisableInGameParty { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableLegendary { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisableMiniGameBrowserAutoUpdate { get; set; }
	DTagUploadPolicy DogTagUploadPolicy { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableProgressionUpload { get; set; }
	bool EnableQoS { get; set; }
	bool EnableSnowroller { get; set; }
	/// <summary>In Havana.</summary>
	IEngMgrSettings EngMgrSettings { get; set; }
	RefArray<IEntitlementQuery> EntitlementQueries { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	OnlineEnvironment Environment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FairFightEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string InGamePartyAllowedLicenseList { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsCommander { get; set; }
	/// <summary>In Havana.</summary>
	bool IsNoobOnly { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsSecure { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ILicenseConfiguration> LicenseConfig { get; set; }
	/// <summary>In Havana.</summary>
	uint LoadoutFormat { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LogTransmitterEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LogTransmitterUrl { get; set; }
	/// <summary>In Venice.</summary>
	string MatchFeedDetailsUrlPrefix { get; set; }
	/// <summary>In Venice.</summary>
	string MatchFeedListUrlPrefix { get; set; }
	/// <summary>In Venice.</summary>
	uint MatchFeedMaxFetchAttempts { get; set; }
	/// <summary>In Venice.</summary>
	uint MatchFeedMinimumMillisecondsBetweenMatchReloads { get; set; }
	/// <summary>In Venice.</summary>
	uint MatchFeedMinimumMillisecondsBetweenMatchRequests { get; set; }
	/// <summary>In Venice.</summary>
	uint MatchFeedMinimumMillisecondsBetweenNewRequestAttempt { get; set; }
	/// <summary>In Venice.</summary>
	uint MatchFeedMinimumMillisecondsBetweenRequests { get; set; }
	/// <summary>In Venice.</summary>
	string MatchImagesUrlPrefix { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool MatchmakeImmediately { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MatchmakingMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MatchmakingOptions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MatchmakingToken { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MaxNoobRank { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MinCommanderRank { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IGameModData> ModInfo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint NegativeUserCacheRefreshPeriod { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	BackendType PeerBackend { get; set; }
	uint PingPeriod { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string PingSite { get; set; }
	List<IOnlinePlatformConfiguration> Platforms { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IOnlineProviderAsset> Provider { get; set; }
	bool PunkBusterActivateClient { get; set; }
	bool PunkBusterActivateServer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool PunkBusterKillSwitchActivated { get; set; }
	/// <summary>In Havana.</summary>
	bool PunkBusterRunThreaded { get; set; }
	int QueueCapacityOverride { get; set; }
	/// <summary>In Havana.</summary>
	uint QuickmatchMenuDisableMask { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Region { get; set; }
	/// <summary>In Havana.</summary>
	MatchmakingReputationRequirement ReputationRequirement { get; set; }
	/// <summary>In Warsaw.</summary>
	OnlineEnvironment ResolvedEnvironment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IRichPresenceData> RichPresence { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ServerAllowAnyReputation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ServerIsPresenceEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ServerIsReconfigurable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ServerLoginEmail { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ServerLoginPassword { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ServerLoginPersonaName { get; set; }
	string ServiceNameOverride { get; set; }
	/// <summary>In Venice.</summary>
	float SnowrollerOrphanTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SonarVoipAddress { get; set; }
	/// <summary>In Havana.</summary>
	float StoreFrontCategoryItemsUpdatePeriod { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SupportHostMigration { get; set; }
	/// <summary>In Havana.</summary>
	bool UseEngagementManagerForConsoleNews { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseExternalLoginFlow { get; set; }
	/// <summary>In Venice.</summary>
	bool UseFallback { get; set; }
	/// <summary>In Venice.</summary>
	string WebFeedCountUrlPrefix { get; set; }
	/// <summary>In Venice.</summary>
	uint WebFeedMaxFetchAttempts { get; set; }
	/// <summary>In Venice.</summary>
	uint WebFeedMaxItems { get; set; }
	/// <summary>In Venice.</summary>
	uint WebFeedMillisecondsBetweenNewRequestAttempt { get; set; }
	/// <summary>In Venice.</summary>
	uint WebFeedMinimumMillisecondsBetweenRequests { get; set; }
	/// <summary>In Venice.</summary>
	uint WebFeedUnreadCountFetchPeriod { get; set; }
	/// <summary>In Venice.</summary>
	string WebFeedUrlPrefix { get; set; }
	/// <summary>In Warsaw.</summary>
	bool isNoobOnly { get; set; }
}
