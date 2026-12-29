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
	/// PVZOnlineSettings, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZOnlineSettings :
		IOnlineSettings
	{
		/// <remarks>
		/// ClientGameConfigurationOverride: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		new string ClientGameConfigurationOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntitlementQueries: 'EntitlementQuery[]' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		new IList<IEntitlementQuery?> EntitlementQueries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequestedSettings: 'CString' in PVZGW2.<br/>
		/// Flags: LayoutImmutable in PVZGW2.<br/>
		/// Default: "" in PVZGW2.<br/>
		/// </remarks>
		string RequestedSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueueCapacityOverride: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: -1 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		new int QueueCapacityOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PingPeriod: 'UInt32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 10 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		new uint PingPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BugSentrySettings: 'BugSentryOnlineSettings' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// Default: { EnableKillswitchForCrashDumpsLicenseName: "", ForceProdModeLicenseName: "", CrashTimerInSeconds: -1, CrashTimerLicenseName: "", EnableKillswitchForCrashDumps: false, EnableCrashDumps: true, ForceProdMode: false, CrashTimerDoDummyCrash: false, EnablePinTelemetry: false } in PVZGW2, { EnableKillswitchForCrashDumpsLicenseName: "", CrashTimerLicenseName: "", ForceProdModeLicenseName: "", CrashTimerInSeconds: -1, EnableCrashDumps: true, EnableKillswitchForCrashDumps: false, ForceProdMode: false, CrashTimerDoDummyCrash: false, EnablePinTelemetry: false } in PVZGW3.<br/>
		/// </remarks>
		IBugSentryOnlineSettings BugSentrySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TelemetrySettings: 'TelemetryOnlineSettings' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// Default: { DownloadSettingsLicenseOverride: "", EnableTelemetryLicenseOverride: "", MetricsSettings: { EnabledRealms: null, EnabledDisabledEvents: null, EnableTelemetry: false }, TransactionLogSettingsPrefix: "", PeerHostedServerTransactionSettings: { EnableTelemetryLicenseOverride: "", EnableNonPlayerEventsLicenseOverride: "", EnablePlayerEventsLicenseOverride: "", EnablePlayerStatesLicenseOverride: "", EnabledCategories: null, DisabledEvents: null, EnableTelemetry: false, EnableNonPlayerEvents: true, EnablePlayerEvents: true, EnablePlayerStates: true }, DedicatedServerTransactionSettings: { EnableTelemetryLicenseOverride: "", EnableNonPlayerEventsLicenseOverride: "", EnablePlayerEventsLicenseOverride: "", EnablePlayerStatesLicenseOverride: "", EnabledCategories: null, DisabledEvents: null, EnableTelemetry: false, EnableNonPlayerEvents: true, EnablePlayerEvents: true, EnablePlayerStates: true }, NumSecondsBetweenMemoryMetricUpdates: 600, DownloadSettings: true, EnableTelemetry: false, CompressTransactions: true } in PVZGW2, { PeerHostedServerTransactionSettings: { EnabledCategories: null, DisabledEvents: null, EnableTelemetryLicenseOverride: "", EnableNonPlayerEventsLicenseOverride: "", EnablePlayerStatesLicenseOverride: "", EnablePlayerEventsLicenseOverride: "", EnableNonPlayerEvents: true, EnablePlayerStates: true, EnableTelemetry: false, EnablePlayerEvents: true }, DedicatedServerTransactionSettings: { EnabledCategories: null, DisabledEvents: null, EnableTelemetryLicenseOverride: "", EnableNonPlayerEventsLicenseOverride: "", EnablePlayerStatesLicenseOverride: "", EnablePlayerEventsLicenseOverride: "", EnableNonPlayerEvents: true, EnablePlayerStates: true, EnableTelemetry: false, EnablePlayerEvents: true }, MetricsSettings: { EnabledRealms: null, EnabledDisabledEvents: null, EnableTelemetry: false }, DownloadSettingsLicenseOverride: "", EnableTelemetryLicenseOverride: "", TransactionLogSettingsPrefix: "", NumSecondsBetweenMemoryMetricUpdates: 600, TelemetryContextRefreshPeriodSeconds: 300, EnableTelemetry: false, DownloadSettings: true, CompressTransactions: true } in PVZGW3.<br/>
		/// </remarks>
		ITelemetryOnlineSettings TelemetrySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameReportInterval: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 300 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int GameReportInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlineGameInteractionKillSwitchList: 'GameInteractionKillSwitch[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IGameInteractionKillSwitch> OnlineGameInteractionKillSwitchList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PingSiteSettings: 'PingSiteSettings' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, none in PVZGW3.<br/>
		/// Default: { GoodPingThreshold: 50, OkayPingThreshold: 100 } in PVZGW2, { PingSiteNamePairs: null, GoodPingThreshold: 50, OkayPingThreshold: 100 } in PVZGW3.<br/>
		/// </remarks>
		IPingSiteSettings PingSiteSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameBrowser: 'GameBrowserConfig' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, none in PVZGW3.<br/>
		/// Default: { MinimumInterval: 15.0, RefreshInterval: 300.0, RefreshEnabled: true } in PVZGW2, { MinimumInterval: 15.0, RefreshInterval: 300.0, GameGroupConfig: "gameGroupList", AnyGameConfig: "anyGameList", GameSessionConfig: "gameSessionList", GameGroupListConfig: "worldOptionsList", RefreshEnabled: true } in PVZGW3.<br/>
		/// </remarks>
		IGameBrowserConfig GameBrowser
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PurchaseCoinsButtonLicenseOverride: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string PurchaseCoinsButtonLicenseOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrialModePurchaseId: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string TrialModePurchaseId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTrialTime: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 36000.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MaxTrialTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrialTimeDataPollTime: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 60.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float TrialTimeDataPollTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrialTimeDataStartTime: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1800.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float TrialTimeDataStartTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrialModeExpiredLicenseString: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "gw2_trial_exp" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string TrialModeExpiredLicenseString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrialModeTimeModifier: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float TrialModeTimeModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TelemetryPinSettings: 'TelemetryPinSettings' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// Default: { ServerAddress: "", ServerPort: 0, Environment: "", TitleIdType: "sku", TitleId: "PVZGW2", ReleaseType: "prod", EnableEventType: null, EnableTelemetry: false } in PVZGW2, { EnableEventType: null, TitleIdType: "sku", FpsThreshold: 0.0, Environment: "", ReleaseType: "prod", TitleId: "PVZGW3", FpsCoolDownInterval: 10.0, ServerPort: 0, PlayerHealthAbsoluteThreshold: 5.0, ServerAddress: "", PlayerTickInterval: 0.0, UIInteractMinModeDurSec: 3, FpsSplitScreenThreshold: 0.0, TimerEventInterval: 30, EnableTelemetry: false, EnableKillSwitchforPlayerStatTelemetry: false } in PVZGW3.<br/>
		/// </remarks>
		ITelemetryPinSettings TelemetryPinSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MandatedVersion: 'MandatedVersionSettings' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Current: 0, Required: 0, ExactMatch: true } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IMandatedVersionSettings MandatedVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientBlackMarketManager: 'BlazeClientBlackMarketManagerSettings' in PVZGW2.<br/>
		/// Flags: Blittable in PVZGW2.<br/>
		/// Default: { MinimumForceOverdueNotificationDelaySeconds: -1, MaximumForceOverdueNotificationDelaySeconds: -1, MaximumNotificationHandlingAttempts: 3 } in PVZGW2.<br/>
		/// </remarks>
		IBlazeClientBlackMarketManagerSettings BlazeClientBlackMarketManager
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientNotificationManager: 'BlazeClientNotificationManagerSettings' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { ForceNotificationCooldownSeconds: 15, MinimumForceOverdueFeatureStateNotificationDelaySeconds: 60, MaximumForceOverdueFeatureStateNotificationDelaySeconds: 70, ForceRepeatFeatureStateNotificationIntervalSeconds: 30 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IBlazeClientNotificationManagerSettings BlazeClientNotificationManager
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FairFightEnabled: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool FairFightEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableMiniGameBrowserAutoUpdate: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool DisableMiniGameBrowserAutoUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PackExternalPurchasesKillSwitch: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool PackExternalPurchasesKillSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KickPlayerOnStatsDownloadFailure: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool KickPlayerOnStatsDownloadFailure
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlineGameInteractionMasterKillSwitch: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool OnlineGameInteractionMasterKillSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PurchaseCoinsButtonEnabled: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool PurchaseCoinsButtonEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceDisableTrial: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool ForceDisableTrial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceEndTrial: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool ForceEndTrial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrialComingSoon: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool TrialComingSoon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingDataCacheSizePerWrite: 'Int64' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 131072 in PVZGW3.<br/>
		/// </remarks>
		long StreamingDataCacheSizePerWrite
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattleArenaSeasonInfos: 'BattleArenaSeasonInfo[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IBattleArenaSeasonInfo> BattleArenaSeasonInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingDataCacheMaxAgeSeconds: 'Int64' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 3600 in PVZGW3.<br/>
		/// </remarks>
		long StreamingDataCacheMaxAgeSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattleArenaMaxPenalty: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 14400.0 in PVZGW3.<br/>
		/// </remarks>
		float BattleArenaMaxPenalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SocialSpaceDSubName: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "Levels/DSub_SocialSpace/DSub_SocialSpace" in PVZGW3.<br/>
		/// </remarks>
		string SocialSpaceDSubName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingDataCacheMaxSizeMb: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 100 in PVZGW3.<br/>
		/// </remarks>
		uint StreamingDataCacheMaxSizeMb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingTokenPatchSuffix: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		new string MatchmakingTokenPatchSuffix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SocialSpaceStartPoint: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "StartPoint_SocialSpace" in PVZGW3.<br/>
		/// </remarks>
		string SocialSpaceStartPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattleArenaPenaltyExpiryStatId: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "c_gmeBAPEx__gmex_gg" in PVZGW3.<br/>
		/// </remarks>
		string BattleArenaPenaltyExpiryStatId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameConfigurationUrl: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string GameConfigurationUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectionLevel: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string ConnectionLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreRefreshRetryMaxDelay: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 120 in PVZGW3.<br/>
		/// </remarks>
		int StoreRefreshRetryMaxDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreditsPath: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string CreditsPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EditorialRootUrl: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string EditorialRootUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreRefreshRetryDelay: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 2 in PVZGW3.<br/>
		/// </remarks>
		int StoreRefreshRetryDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RpcRetryMaxDelay: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 120 in PVZGW3.<br/>
		/// </remarks>
		int RpcRetryMaxDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreInterruptedPurchaseRetries: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 3 in PVZGW3.<br/>
		/// </remarks>
		int StoreInterruptedPurchaseRetries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattleArenaPointsBetweenRanks: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1000 in PVZGW3.<br/>
		/// </remarks>
		int BattleArenaPointsBetweenRanks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlinePeerGameReserveTimeOut: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 60.0 in PVZGW3.<br/>
		/// </remarks>
		float OnlinePeerGameReserveTimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientStartedAndWaitingFailSafeTimer: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 10.0 in PVZGW3.<br/>
		/// </remarks>
		float ClientStartedAndWaitingFailSafeTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupReserveWaitForJoiningSessionTimeout: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 2 in PVZGW3.<br/>
		/// </remarks>
		int GroupReserveWaitForJoiningSessionTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdatePermissionsTimeOut: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 2.0 in PVZGW3.<br/>
		/// </remarks>
		float UpdatePermissionsTimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PodiumDSubName: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "Levels/DSub_PodiumCelebration/DSub_PodiumCelebration" in PVZGW3.<br/>
		/// </remarks>
		string PodiumDSubName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RespawnDelayTimeoutSeconds: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 30.0 in PVZGW3.<br/>
		/// </remarks>
		float RespawnDelayTimeoutSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientStoreEntityRefreshDelaySeconds: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		int ClientStoreEntityRefreshDelaySeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginProfileRefreshPeriodSeconds: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1 in PVZGW3.<br/>
		/// </remarks>
		int OriginProfileRefreshPeriodSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreRefreshPeriodSeconds: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 300 in PVZGW3.<br/>
		/// </remarks>
		int StoreRefreshPeriodSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RpcRetryDelay: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 2 in PVZGW3.<br/>
		/// </remarks>
		int RpcRetryDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeClientSettingsRetryTime: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 5 in PVZGW3.<br/>
		/// </remarks>
		new int BlazeClientSettingsRetryTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreInterruptedPurchaseBusySeconds: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 5 in PVZGW3.<br/>
		/// </remarks>
		int StoreInterruptedPurchaseBusySeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SocialSpaceGameModeInclusion: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "GameMode=Mode_SocialSpace" in PVZGW3.<br/>
		/// </remarks>
		string SocialSpaceGameModeInclusion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RpcRandomOffsetMaxDelay: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 10 in PVZGW3.<br/>
		/// </remarks>
		int RpcRandomOffsetMaxDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisconnectFailSafeTimer: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 30.0 in PVZGW3.<br/>
		/// </remarks>
		float DisconnectFailSafeTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrivilegeCacheTimeOut: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 30.0 in PVZGW3.<br/>
		/// </remarks>
		float PrivilegeCacheTimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentBaseUrl: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string ContentBaseUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelRootName: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "Levels/Level_Picnic_Root/Level_Picnic_Root" in PVZGW3.<br/>
		/// </remarks>
		string LevelRootName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientStoreEntityTimerExpiredRefreshDelaySeconds: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		int ClientStoreEntityTimerExpiredRefreshDelaySeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingTokenSuffix: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		new string MatchmakingTokenSuffix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingDataCacheSubDir: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "PVZCache" in PVZGW3.<br/>
		/// </remarks>
		string StreamingDataCacheSubDir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupSwitchTimeOut: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 30.0 in PVZGW3.<br/>
		/// </remarks>
		float GroupSwitchTimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupReservationRenewPeriodWhileQueued: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 30 in PVZGW3.<br/>
		/// </remarks>
		int GroupReservationRenewPeriodWhileQueued
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectionLevelLayerInclusion: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string ConnectionLevelLayerInclusion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientStoreEntityRefreshEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool ClientStoreEntityRefreshEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowMissionActiveJoin: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool AllowMissionActiveJoin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestrictSplitscreenLeaders: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool RestrictSplitscreenLeaders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalMatchmaking: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool GlobalMatchmaking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowFirstPartyGuestUser: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool AllowFirstPartyGuestUser
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StorePurchaseNotActiveRefreshEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool StorePurchaseNotActiveRefreshEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RichPresenceEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool RichPresenceEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TelemetryPCKillSwitch: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool TelemetryPCKillSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TelemetryXBoneKillSwitch: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool TelemetryXBoneKillSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoPrivilegeMatchmaking: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool NoPrivilegeMatchmaking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTrialMode: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		new bool IsTrialMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreFailedRefreshEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool StoreFailedRefreshEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StorePurchaseFailRefreshEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool StorePurchaseFailRefreshEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientStoreEntityTimerExpiredRefreshEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool ClientStoreEntityTimerExpiredRefreshEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GuestUserSharesUnlocksEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool GuestUserSharesUnlocksEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingDataCacheEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool StreamingDataCacheEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreRefreshEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool StoreRefreshEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TelemetryPS4KillSwitch: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool TelemetryPS4KillSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrivilegeCheckEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool PrivilegeCheckEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
