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
	/// DingoOnlineSettings, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoOnlineSettings :
		ISystemSettings
	{
		/// <remarks>
		/// GameBrowser: 'GameBrowser' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { GroupBrowserScenario: "groupBrowserGames", GameSessionConfig: "gameSessionList", GroupParkBrowserScenario: "groupParkBrowserGames", AnyGameConfig: "anyGameList", DedicatedBrowserScenario: "dedicatedServerBrowserGames", ServerSelectMaxListItems: 25 } in Dingo, { GroupBrowserScenario: "groupBrowserGames", GroupParkBrowserScenario: "groupParkBrowserGames", AnyGameConfig: "anyGameList", DedicatedBrowserScenario: "dedicatedServerBrowserGames", GameSessionConfig: "gameSessionList", ServerSelectMaxListItems: 25 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IGameBrowser GameBrowser
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreateGameTemplate: 'CreateGameTemplate' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { PeerHosted: "peerHosted", CreateDedicated: "createDedicatedDsub", GameGroup: "gameGroup", _field_0x06212433: "", _field_0x25992b61: "" } in Dingo, { GameGroupDebug: "", CreateDedicated: "createDedicatedDsub", GameGroup: "gameGroup", PeerHosted: "peerHosted", PeerHostedDebug: "" } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		ICreateGameTemplate CreateGameTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideMaxPlayerCapacity: 'OverrideMaxPlayerCapcity' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Homogeneous in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { DedicatedOverrideModeBase: "dedicated", PeerOverrideModeBase: "peer", PublicSlot: -1, DedicatedServer: 0, PrivateSlot: -1, PeerHosted: 0 } in Dingo, { DedicatedOverrideModeBase: "dedicated", PeerOverrideModeBase: "peer", PublicSlot: -1, PrivateSlot: -1, DedicatedServer: 0, PeerHosted: 0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IOverrideMaxPlayerCapcity OverrideMaxPlayerCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendCode: 'DingoFriendCode' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { WelcomeMessageIsNewId: "friendCode_welcome_message", WelcomeMessageIsNewContext: "friendCode_welcome_message_context", GenerateCodeCooldownSeconds: 10.0, Enabled: true } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoFriendCode FriendCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Achievements: 'DingoAchievementsSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { TestEaAppAchievementsSecret: "", ProdEaAppAchievementsSecret: "", EnableAchievementsService: true } in Dingo, { ProdEaAppAchievementsSecret: "", TestEaAppAchievementsSecret: "", EnableAchievementsService: true } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoAchievementsSettings Achievements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Founders: 'DingoFounders' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Names: "ID_NPC_VEE,ID_NPC_SLAPPY,ID_NPC_SHINGO,ID_NPC_SAMMY,ID_NPC_IZZY", MinNames: 15, MaxNames: 999, Enabled: true } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoFounders Founders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalGameSessionOverride: 'LocalGameSessionOverride' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Homogeneous in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Level: "", DSub: "", StartPoint: "" } in Dingo, { DSub: "", Level: "", StartPoint: "" } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		ILocalGameSessionOverride LocalGameSessionOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeServiceNameOverride: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string BlazeServiceNameOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultIntAmpHostname: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string DefaultIntAmpHostname
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CdnBaseUrl: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string CdnBaseUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x92c0af01: 'CString' in Dingo.<br/>
		/// Flags: Homogeneous in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0x92c0af01
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FtueDsubLevelName: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "levels/game/DingoLevel_FTUE_Island/DingoLevel_FTUE_Island" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string FtueDsubLevelName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingChangelist: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string MatchmakingChangelist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EadpGameStatePersonaNamespace: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "gsp-dingo" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string EadpGameStatePersonaNamespace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakeAttributes: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string MatchmakeAttributes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingPatch: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string MatchmakingPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLevelName: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "Levels/Game/DingoLevel_Splash/DingoLevel_Splash" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string DefaultLevelName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProfileLoadoutId: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "profile" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string ProfileLoadoutId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultRootLevelName: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "Levels/Game/DingoLevel_Root/DingoLevel_Root" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string DefaultRootLevelName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultCityLevelName: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "levels/game/BAM_LevelRoot/BAM_LevelRoot" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string DefaultCityLevelName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakeScenario: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string MatchmakeScenario
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x12b45f41: 'CString' in Dingo.<br/>
		/// Flags: Homogeneous in Dingo.<br/>
		/// Default: "" in Dingo.<br/>
		/// </remarks>
		string _field_0x12b45f41
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EadpProductId: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "bac09556-69ee-f89c-238e-9710ba93641a" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string EadpProductId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EadpAuthenticationEncryptionSeed: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string EadpAuthenticationEncryptionSeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPrecertAmpHostname: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "game.precert.dingo.ea.com:443" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string DefaultPrecertAmpHostname
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdentityData: 'IdentityData[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IIdentityData> IdentityData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPrivateLevelName: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "levels/game/FF_level_PrivatePark/FF_level_PrivatePark" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string DefaultPrivateLevelName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingToken: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string MatchmakingToken
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EadpClientId: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string EadpClientId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JwtExpiredErrorReason: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "jwt%20expired" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string JwtExpiredErrorReason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Events: 'DingoEventsSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { RerollTasksDelaySeconds: 5, ActivateTimerSeconds: 800, EventTaskFetchCooldownMs: 2000, FetchTaskTimerSeconds: 300, TaskUpdateDelayMs: 25000, GrantMissingTaskTimerSeconds: 300, Enabled: true, ValidateTasks: false } in Dingo, { GrantMissingTaskTimerSeconds: 300, FetchTaskTimerSeconds: 300, CompletedTaskFetchCooldownMs: 1000, ActivateTimerSeconds: 800, TaskUpdateDelayMs: 25000, RerollTasksDelaySeconds: 5, Enabled: true, ValidateTasks: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoEventsSettings Events
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SaveManager: 'SaveManager' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { MaxSaveTimerSeconds: 30.0, SaveTimerRetryMultiplier: 2.0, SaveTimerSeconds: 2.0, LoadRetryTimerSeconds: 2.0, MaxSaveRetries: 5, MaxLoadRetries: 5 } in Dingo, { MaxSaveTimerSeconds: 30.0, SaveTimerSeconds: 2.0, LoadRetryTimerSeconds: 2.0, SaveTimerRetryMultiplier: 2.0, MaxSaveRetries: 5, MaxLoadRetries: 5 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		ISaveManager SaveManager
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmpBrowser: 'AmpBrowser' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { ListStorageItemNewLimit: 100, ListStorageItemRecentLimit: 50, ListStorageItemBookmarkLimit: 200, ListStorageItemPublishLimit: 100, ListStorageItemSetLimits: true } in Dingo, { ListStorageItemBookmarkLimit: 200, ListStorageItemRecentLimit: 50, ListStorageItemNewLimit: 100, ListStorageItemPublishLimit: 100, ListStorageItemSetLimits: true } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IAmpBrowser AmpBrowser
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Quests: 'DingoQuestsSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { MaxGetStatusDelaySeconds: 1.0, QuestEndBufferSeconds: 1800, GrantTimerSeconds: 800, AutoResetInvalidQuests: false } in Dingo, { QuestEndBufferSeconds: 1800, MaxGetStatusDelaySeconds: 1.0, GrantTimerSeconds: 800, AutoResetInvalidQuests: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoQuestsSettings Quests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stats: 'DingoStatsSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { StatReportUpdateTimerSeconds: 30.0, StatReportMaxEventsPerRequest: 100, StatReportBacklogTimerSeconds: 2.0, StatReportEnabled: true } in Dingo, { StatReportUpdateTimerSeconds: 30.0, StatReportEnabled: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoStatsSettings Stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProfileManager: 'ProfileManagerSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { RetryPendingRequestIntervalMs: 3000, MaxRetryCount: 3, CacheEntryTTLMs: 60000, PendingRequestDelayMs: 500 } in Dingo, { RetryPendingRequestIntervalMs: 3000, CacheEntryTTLMs: 60000, MaxRetryCount: 3, PendingRequestDelayMs: 500 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IProfileManagerSettings ProfileManager
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmpRpcRetryPolicy: 'DingoRpcRetryPolicy' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { MaxBackoffSeconds: 2, InitialBackoffMs: 500, MaxRetries: 4, BackoffMultiplier: 1.6 } in Dingo, { MaxBackoffSeconds: 2, MaxRetries: 4, InitialBackoffMs: 500, BackoffMultiplier: 1.6 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoRpcRetryPolicy AmpRpcRetryPolicy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Invites: 'DingoInvites' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { ClientGameInviteRespExpSec: 10, ClientThrowdownGameInviteRespExpSec: 10, ClientFriendInviteRespExpSec: 10 } in Dingo, { ClientThrowdownGameInviteRespExpSec: 10, ClientGameInviteRespExpSec: 10, ClientFriendInviteRespExpSec: 10 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoInvites Invites
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ownables: 'DingoOwnables' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { UpdateNewOwnablesDelaySeconds: 3, OwnableWearDelaySeconds: 60, EnableOwnablesValidation: true } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoOwnables Ownables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Breadcrumbs: 'DingoBreadcrumbsSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { MaxPendingBreadcrumbs: 3, MaxPendingBreadcrumbSeconds: 20, MinDistanceBetweenBreadcrumbs: 10.0 } in Dingo, { MaxPendingBreadcrumbSeconds: 20, MaxPendingBreadcrumbs: 3, MinDistanceBetweenBreadcrumbs: 10.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoBreadcrumbsSettings Breadcrumbs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tags: 'DingoTagsSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { EmitTagsDelayMs: 2500, AllowImportantTagFlush: true } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoTagsSettings Tags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DingoGamestore: 'DingoGamestoreSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { MaxPurchaseCount: 50, StoreFreeItemBadging: true } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoGamestoreSettings DingoGamestore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InactivityTimeOutSeconds: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1200 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint InactivityTimeOutSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlinePeerGameReserveTimeOut: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 60.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float OnlinePeerGameReserveTimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InactivityFlagTimeSeconds: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 60 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint InactivityFlagTimeSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinPartySpawnTargetDistance: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 25.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float MinPartySpawnTargetDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AsyncPrepareTimeout: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 10.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float AsyncPrepareTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalLatency: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.16 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float CriticalLatency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowMonitorRefresh: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.98 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float LowMonitorRefresh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x49a7bfe8: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x49a7bfe8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowClientFps: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.95 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float LowClientFps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnterLevelFallbackTimeoutSec: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 8.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float EnterLevelFallbackTimeoutSec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighLatencyVariation: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.008 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float HighLatencyVariation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CacheFlushMinSeconds: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 5.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float CacheFlushMinSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientStartedAndWaitingFailSafeTimer: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 30.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float ClientStartedAndWaitingFailSafeTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakeFallbackTimeoutSec: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 15.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float MatchmakeFallbackTimeoutSec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerFpsLowThresholdCritPerc: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.88 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float ServerFpsLowThresholdCritPerc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientPollBlockListIntervalSeconds: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1800 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint ClientPollBlockListIntervalSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JoinRetryInviteDelaySeconds: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 2 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint JoinRetryInviteDelaySeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EadpOverrideEnvironment: 'EADPEnvironment' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEADPEnvironment EadpOverrideEnvironment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Progression: 'DingoProgression' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { PlayEventSendDelayMs: 150 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoProgression Progression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalPacketLossRatio: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.05 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float CriticalPacketLossRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LikedMusicUpdateTimerSeconds: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float LikedMusicUpdateTimerSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalLatencyVariation: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.02 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float CriticalLatencyVariation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoginMaxRetryCount: 'Int32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 3 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		int LoginMaxRetryCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientLoginTimeoutSeconds: 'Int32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 30 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		int ClientLoginTimeoutSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerFpsLowThresholdPerc: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.98 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float ServerFpsLowThresholdPerc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientOnResumeJoinBlockFlagDelaySeconds: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint ClientOnResumeJoinBlockFlagDelaySeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResumeNetworkWaitSeconds: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 4.0 in Dingo.<br/>
		/// </remarks>
		float ResumeNetworkWaitSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EadpLoggingType: 'EadpLoggingType' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | Homogeneous in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		EadpLoggingType EadpLoggingType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionUpdateTimerSeconds: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 2.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float ReactionUpdateTimerSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameGroupSwitchTimeOut: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 30.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float GameGroupSwitchTimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighLatency: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.09 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float HighLatency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsNewUpdateTimerSeconds: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 600.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float IsNewUpdateTimerSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighPacketLossRatio: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.02 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float HighPacketLossRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyHostJoinsWithGroup: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool OnlyHostJoinsWithGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InactivityTimeOutEnabled: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool InactivityTimeOutEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4cc3a2bd: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x4cc3a2bd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingTokenLiveEditFlagEnabled: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool MatchmakingTokenLiveEditFlagEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa22b5c81: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xa22b5c81
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CopyMigratedUserSettingsValues: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool CopyMigratedUserSettingsValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xefba86bb: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xefba86bb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x60a4343c: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x60a4343c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf8ec8172: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xf8ec8172
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa7890457: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xa7890457
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf98e77d5: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xf98e77d5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MobileForceOriginLogin: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool MobileForceOriginLogin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAnonymousLoginAllowed: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool IsAnonymousLoginAllowed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAmpLoginQueue: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool EnableAmpLoginQueue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MobileAllowRetailIntegration: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool MobileAllowRetailIntegration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientEmptyServerMatchmakeEnabled: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool ClientEmptyServerMatchmakeEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x99193c0c: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x99193c0c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | Homogeneous in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableServerFpsTracking: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool EnableServerFpsTracking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Skatepass: 'DingoSkatepassSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Enabled: false } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoSkatepassSettings Skatepass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x019ea796: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x019ea796
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc1d168e3: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xc1d168e3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientDisconnectLevelLoadEnabled: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool ClientDisconnectLevelLoadEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowServerSelect: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool AllowServerSelect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x05d4a97a: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x05d4a97a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MobileHideCreateButton: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool MobileHideCreateButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientMatchmakingEnabled: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool ClientMatchmakingEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientAutoLoginEnabled: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool ClientAutoLoginEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6a90d3bb: 'CString' in Dingo_1.0.32.5.<br/>
		/// Flags: Homogeneous in Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo_1.0.32.5.<br/>
		/// </remarks>
		string _field_0x6a90d3bb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchmakingTokenSuffix: 'CString' in Dingo_1.0.32.5.<br/>
		/// Flags: Homogeneous in Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo_1.0.32.5.<br/>
		/// </remarks>
		string MatchmakingTokenSuffix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2159ce09: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | Homogeneous in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint _field_0x2159ce09
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xda4e237e: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | Homogeneous in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0xda4e237e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x442217db: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | Homogeneous in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x442217db
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDebugOverlay: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | Homogeneous in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool EnableDebugOverlay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x43a72679: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | Homogeneous in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x43a72679
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableInLiveEdit: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | Homogeneous in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool EnableInLiveEdit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcd6fb7f2: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | Homogeneous in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0xcd6fb7f2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3686aa29: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | Homogeneous in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x3686aa29
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8f573bb9: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | Homogeneous in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x8f573bb9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3835fc98: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | Homogeneous in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x3835fc98
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x43666ff4: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | Homogeneous in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x43666ff4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe9d56814: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | Homogeneous in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0xe9d56814
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
