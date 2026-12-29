///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// VeniceOnlineSettings, declared in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// Default of SystemSettings.Name: "VeniceOnline" in Venice.<br/>
	/// </remarks>
	public interface IVeniceOnlineSettings :
		IOnlineSettings,
		ISystemSettings
	{
		/// <summary>
		/// The type of VeniceOnlineSettings.EntitlementQueries, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IEntitlementQuery?&gt;: 'EntitlementQuery[]' from Havana, PVZGW1, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union EntitlementQueriesUnion(IList<IEntitlementQuery?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of VeniceOnlineSettings.ModInfo, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBFAllGameModsAsset?: 'BFAllGameModsAsset' from Havana.<br/>
		/// IGameModData?: 'GameModData' from Warsaw.<br/>
		/// </remarks>
		public union ModInfoUnion(IBFAllGameModsAsset?, IGameModData?);

		/// <remarks>
		/// ClientGameConfigurationOverride: 'CString' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		new string ClientGameConfigurationOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntitlementConfig: 'EntitlementConfigData' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// Default: { Groups: null, PageSize: 100 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IEntitlementConfigData EntitlementConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SonarVoipAddress: 'CString' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string SonarVoipAddress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueueCapacityOverride: 'Int32' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: -1 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		new int QueueCapacityOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DogTagUploadPolicy: 'DTagUploadPolicy' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: 0 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		DTagUploadPolicy DogTagUploadPolicy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PingPeriod: 'UInt32' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 10 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		new uint PingPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockBlazeGameRetryTimeout: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 5.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float UnlockBlazeGameRetryTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerJoinDelay: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float ServerJoinDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerLatencyUpdateInterval: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 5.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float ServerLatencyUpdateInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerLatencyLockInterval: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 10.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float ServerLatencyLockInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLicenseExemptExperiences: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string DefaultLicenseExemptExperiences
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedLicenseExemptExperiences: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string ForcedLicenseExemptExperiences
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerMixId: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "" in Casablanca.<br/>
		/// </remarks>
		string ServerMixId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlineProviderEnvironmentType: 'OnlineProviderEnvironmentType' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		OnlineProviderEnvironmentType OnlineProviderEnvironmentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeEnvironmentConfigPrefix: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "Endpoints" in Casablanca.<br/>
		/// </remarks>
		string BlazeEnvironmentConfigPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnitchLanIPOverride: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "127.0.0.1" in Casablanca.<br/>
		/// </remarks>
		string SnitchLanIPOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCommander: 'Boolean' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool IsCommander
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableProgressionUpload: 'Boolean' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool EnableProgressionUpload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeDisableDownloadFriendsStats: 'Boolean' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool BlazeDisableDownloadFriendsStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeDisableAssociationLists: 'Boolean' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool BlazeDisableAssociationLists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeDisableAllStatsDownloading: 'Boolean' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool BlazeDisableAllStatsDownloading
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableMiniGameBrowserAutoUpdate: 'Boolean' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool DisableMiniGameBrowserAutoUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableVoip: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool EnableVoip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DownloadFrontEndStats: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool DownloadFrontEndStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DownloadFrontEndInventory: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool DownloadFrontEndInventory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UploadFrontEndProgression: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool UploadFrontEndProgression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockBlazeGameWhenUpdatingRolesAndTeams: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool LockBlazeGameWhenUpdatingRolesAndTeams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportHostRecreation: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool SupportHostRecreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugQueueProcessing: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool DebugQueueProcessing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableStorageHandler: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool DisableStorageHandler
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableQuestHandler: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool DisableQuestHandler
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableInventoryHandler: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool DisableInventoryHandler
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableRoundsPerMapFromMix: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool DisableRoundsPerMapFromMix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntitlementQueries: 'EntitlementQuery[]' in Havana, PVZGW1, Venice, Warsaw, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		new EntitlementQueriesUnion EntitlementQueries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModInfo: 'BFAllGameModsAsset' in Havana, 'GameModData' in Warsaw.<br/>
		/// Flags: none in Havana, Warsaw.<br/>
		/// </remarks>
		ModInfoUnion ModInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattlelogReportURL: 'CString' in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		string BattlelogReportURL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattlelogApiUrl: 'CString' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		string BattlelogApiUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientCfgDLStatus: 'ClientConfigDownloadStatus' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		ClientConfigDownloadStatus ClientCfgDLStatus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InGamePartyAllowedLicenseList: 'CString' in Havana, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: "" in Havana, Warsaw.<br/>
		/// </remarks>
		string InGamePartyAllowedLicenseList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCommanderRank: 'UInt32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: 0 in Havana, 10 in PVZGW1, Warsaw.<br/>
		/// </remarks>
		uint MinCommanderRank
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LogTransmitterUrl: 'CString' in Havana, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: "https://contact.test.battlelog.com" in Havana, "https://contact.battlelog.com" in Warsaw.<br/>
		/// </remarks>
		string LogTransmitterUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNoobRank: 'UInt32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 10 in Havana, Warsaw.<br/>
		/// </remarks>
		uint MaxNoobRank
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuickmatchMenuDisableMask: 'UInt32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		uint QuickmatchMenuDisableMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngMgrSettings: 'EngMgrSettings' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { EngMgrApiBaseUrls: { Urls: null }, EngMgrGameClientId: "", PlatformSettings: null, EngMgrDstIdConsoleNewsTopStory: "", EngMgrDstIdConsoleNewsTopStoryExpanded: "", EngMgrDstIdConsoleNewsXpEvents: "", EngMgrDstIdConsoleNewsEmergencyTicker: "", EngMgrDstIdConsoleNewsCommerce: "", EngMgrImpressionEventPostInterval: 150, EngMgrClickEventPostInterval: 150 } in Havana.<br/>
		/// </remarks>
		IEngMgrSettings EngMgrSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreFrontCategoryItemsUpdatePeriod: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: -1.0 in Havana.<br/>
		/// </remarks>
		float StoreFrontCategoryItemsUpdatePeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableSnowroller: 'Boolean' in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool EnableSnowroller
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PunkBusterActivateClient: 'Boolean' in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		bool PunkBusterActivateClient
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PunkBusterActivateServer: 'Boolean' in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		bool PunkBusterActivateServer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PunkBusterKillSwitchActivated: 'Boolean' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		bool PunkBusterKillSwitchActivated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PunkBusterRunThreaded: 'Boolean' in Havana.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool PunkBusterRunThreaded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FairFightEnabled: 'Boolean' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		bool FairFightEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattlelogMidGameReportActive: 'Boolean' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: true in Havana, Warsaw.<br/>
		/// </remarks>
		bool BattlelogMidGameReportActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableDurangoVoip: 'Boolean' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: true in Havana, Warsaw.<br/>
		/// </remarks>
		bool DisableDurangoVoip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableInGameParty: 'Boolean' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: false in Havana, Warsaw.<br/>
		/// </remarks>
		bool DisableInGameParty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableBeta: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool DisableBeta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableBetaSharing: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool DisableBetaSharing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableLegendary: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool DisableLegendary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableCompetitive: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool DisableCompetitive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LogTransmitterEnabled: 'Boolean' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: true in Havana, Warsaw.<br/>
		/// </remarks>
		bool LogTransmitterEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsNoobOnly: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool IsNoobOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseEngagementManagerForConsoleNews: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool UseEngagementManagerForConsoleNews
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFallback: 'Boolean' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		new bool UseFallback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Platforms: 'OnlinePlatformConfiguration[]' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		new IList<IOnlinePlatformConfiguration> Platforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServiceNameOverride: 'CString' in MOHW, Venice.<br/>
		/// Flags: LayoutImmutable in MOHW, Venice.<br/>
		/// Default: "" in MOHW, Venice.<br/>
		/// </remarks>
		new string ServiceNameOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeLogLevel: 'Int32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 0 in Venice.<br/>
		/// </remarks>
		new int BlazeLogLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtySockLogLevel: 'Int32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 0 in Venice.<br/>
		/// </remarks>
		new int DirtySockLogLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableQoS: 'Boolean' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: true in Venice.<br/>
		/// </remarks>
		new bool EnableQoS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOrigin: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool EnableOrigin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnowrollerOrphanTimeout: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 0.0 in Venice.<br/>
		/// </remarks>
		float SnowrollerOrphanTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WebFeedUnreadCountFetchPeriod: 'UInt32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 300000 in Venice.<br/>
		/// </remarks>
		new uint WebFeedUnreadCountFetchPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WebFeedMaxFetchAttempts: 'UInt32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 3 in Venice.<br/>
		/// </remarks>
		new uint WebFeedMaxFetchAttempts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WebFeedMaxItems: 'UInt32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 64 in Venice.<br/>
		/// </remarks>
		new uint WebFeedMaxItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WebFeedMinimumMillisecondsBetweenRequests: 'UInt32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 10000 in Venice.<br/>
		/// </remarks>
		new uint WebFeedMinimumMillisecondsBetweenRequests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WebFeedMillisecondsBetweenNewRequestAttempt: 'UInt32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 10000 in Venice.<br/>
		/// </remarks>
		new uint WebFeedMillisecondsBetweenNewRequestAttempt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WebFeedUrlPrefix: 'CString' in MOHW, Venice.<br/>
		/// Flags: LayoutImmutable in MOHW, Venice.<br/>
		/// Default: "" in MOHW, "/consolefeed/feed/" in Venice.<br/>
		/// </remarks>
		new string WebFeedUrlPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WebFeedCountUrlPrefix: 'CString' in MOHW, Venice.<br/>
		/// Flags: LayoutImmutable in MOHW, Venice.<br/>
		/// Default: "" in MOHW, "/consolefeed/feedcount/" in Venice.<br/>
		/// </remarks>
		new string WebFeedCountUrlPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsoleNewsTickerUrlBase: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string ConsoleNewsTickerUrlBase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsoleNewsTickerUrlPrefix: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string ConsoleNewsTickerUrlPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsoleNewsTickerGameName: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string ConsoleNewsTickerGameName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsoleNewsTickerMaxItems: 'UInt32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		uint ConsoleNewsTickerMaxItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinClubMatchSize: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int MinClubMatchSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxClubMatchSize: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int MaxClubMatchSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeMatchmakeResetProbability: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0.0 in PVZGW1.<br/>
		/// </remarks>
		float BlazeMatchmakeResetProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TelemetrySettings: 'TelemetryOnlineSettings' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// Default: { MetricsSettings: { EnabledRealms: null, EnabledDisabledEvents: null, EnableTelemetry: false }, PeerHostedServerTransactionSettings: { EnabledCategories: null, DisabledEvents: null, EnableTelemetry: false, EnableNonPlayerEvents: true, EnablePlayerEvents: true, EnablePlayerStates: true }, DedicatedServerTransactionSettings: { EnabledCategories: null, DisabledEvents: null, EnableTelemetry: false, EnableNonPlayerEvents: true, EnablePlayerEvents: true, EnablePlayerStates: true }, DownloadSettings: true, EnableTelemetry: false } in PVZGW1.<br/>
		/// </remarks>
		ITelemetryOnlineSettings TelemetrySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattlelogReport: 'Boolean' in PVZGW1, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Venice.<br/>
		/// Default: false in PVZGW1, Venice.<br/>
		/// </remarks>
		bool BattlelogReport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeDisablePartyMatchmaking: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: true in PVZGW1.<br/>
		/// </remarks>
		bool BlazeDisablePartyMatchmaking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PackExternalPurchasesKillSwitch: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: true in PVZGW1.<br/>
		/// </remarks>
		bool PackExternalPurchasesKillSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KickPlayerOnStatsDownloadFailure: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: false in PVZGW1.<br/>
		/// </remarks>
		bool KickPlayerOnStatsDownloadFailure
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientHostMigrationRejoinTimeout: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 60.0 in Tunguska.<br/>
		/// </remarks>
		float ClientHostMigrationRejoinTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrefersToPlayInSquad: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool PrefersToPlayInSquad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpartaOperationsMatchmaking: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool SpartaOperationsMatchmaking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchFeedMaxFetchAttempts: 'UInt32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 3 in Venice.<br/>
		/// </remarks>
		uint MatchFeedMaxFetchAttempts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchImagesUrlPrefix: 'CString' in Venice.<br/>
		/// Flags: LayoutImmutable in Venice.<br/>
		/// Default: "/platoonbattle/matchapi/" in Venice.<br/>
		/// </remarks>
		string MatchImagesUrlPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchFeedMinimumMillisecondsBetweenRequests: 'UInt32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 5000 in Venice.<br/>
		/// </remarks>
		uint MatchFeedMinimumMillisecondsBetweenRequests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchFeedMinimumMillisecondsBetweenMatchRequests: 'UInt32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 200 in Venice.<br/>
		/// </remarks>
		uint MatchFeedMinimumMillisecondsBetweenMatchRequests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchFeedMinimumMillisecondsBetweenNewRequestAttempt: 'UInt32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 10000 in Venice.<br/>
		/// </remarks>
		uint MatchFeedMinimumMillisecondsBetweenNewRequestAttempt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchFeedDetailsUrlPrefix: 'CString' in Venice.<br/>
		/// Flags: LayoutImmutable in Venice.<br/>
		/// Default: "/platoonbattle/matchapi/" in Venice.<br/>
		/// </remarks>
		string MatchFeedDetailsUrlPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchFeedListUrlPrefix: 'CString' in Venice.<br/>
		/// Flags: LayoutImmutable in Venice.<br/>
		/// Default: "/platoonbattle/matchapi/" in Venice.<br/>
		/// </remarks>
		string MatchFeedListUrlPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchFeedMinimumMillisecondsBetweenMatchReloads: 'UInt32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 5000 in Venice.<br/>
		/// </remarks>
		uint MatchFeedMinimumMillisecondsBetweenMatchReloads
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattlelogPingPeriod: 'Float32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 30.0 in Warsaw.<br/>
		/// </remarks>
		float BattlelogPingPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// isNoobOnly: 'Boolean' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: false in Warsaw.<br/>
		/// </remarks>
		bool isNoobOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
