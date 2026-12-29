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
	/// PersistenceConfiguration, declared in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPersistenceConfiguration :
		IAsset
	{
		/// <summary>
		/// The type of PersistenceConfiguration.PersistenceData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPersistenceData?: 'PersistenceData' from Casablanca, Glacier, Kingston.<br/>
		/// IWSPersistenceData?: 'WSPersistenceData' from Incom, Walrus.<br/>
		/// </remarks>
		public union PersistenceDataUnion(IPersistenceData?, IWSPersistenceData?);

		/// <summary>
		/// The type of PersistenceConfiguration.StatCategoryTreeCollection, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStatCategoryTreeCollection?: 'StatCategoryTreeCollection' from Casablanca, Glacier, Incom, Kingston, NFS12, PVZGW3, Venice, Walrus.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union StatCategoryTreeCollectionUnion(IStatCategoryTreeCollection?, IDataContainer?);

		/// <summary>
		/// The type of PersistenceConfiguration.GameSettings, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGameSettingsContainer?: 'GameSettingsContainer' from Casablanca.<br/>
		/// IList&lt;IGameSettingsContainer?&gt;: 'GameSettingsContainer[]' from Walrus.<br/>
		/// </remarks>
		public union GameSettingsUnion(IGameSettingsContainer?, IList<IGameSettingsContainer?>);

		/// <summary>
		/// The type of PersistenceConfiguration.MPProfile, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlayerTypeProfile?: 'PlayerTypeProfile' from Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union MPProfileUnion(IPlayerTypeProfile?, IDataContainer?);

		/// <summary>
		/// The type of PersistenceConfiguration.SPProfile, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlayerTypeProfile?: 'PlayerTypeProfile' from Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union SPProfileUnion(IPlayerTypeProfile?, IDataContainer?);

		/// <summary>
		/// The type of PersistenceConfiguration.CoopProfile, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlayerTypeProfile?: 'PlayerTypeProfile' from Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union CoopProfileUnion(IPlayerTypeProfile?, IDataContainer?);

		/// <summary>
		/// The type of PersistenceConfiguration.PointSystemParams, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPointSystemParamsAsset?: 'PointSystemParamsAsset' from Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union PointSystemParamsUnion(IPointSystemParamsAsset?, IDataContainer?);

		/// <summary>
		/// The type of PersistenceConfiguration.LicenseConfig, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ILicenseConfiguration: 'LicenseConfiguration' from NFS12, Venice.<br/>
		/// </remarks>
		public union LicenseConfigUnion(IDataContainer?, ILicenseConfiguration);

		/// <remarks>
		/// PersistenceData: 'PersistenceData' in Casablanca, Glacier, Kingston, 'WSPersistenceData' in Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		PersistenceDataUnion PersistenceData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Awards: 'AggregatedAwards' in Casablanca, Glacier, Kingston, PVZGW3.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, PVZGW3.<br/>
		/// </remarks>
		IAggregatedAwards? Awards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AggregatedRanks: 'AggregatedRanks' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAggregatedRanks? AggregatedRanks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreboardSyncSystemAsset: 'ScoreboardSyncSystemAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IScoreboardSyncSystemAsset? ScoreboardSyncSystemAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AggregatedDogTags: 'AggregatedDogTags' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAggregatedDogTags? AggregatedDogTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Inventory: 'InventoryData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IInventoryData? Inventory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticUnlocks: 'StaticUnlockList' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IStaticUnlockList? StaticUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatThrottleSettings: 'StatThrottleSettings' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IStatThrottleSettings? StatThrottleSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AggregatedScoring: 'AggregatedScoringData' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IAggregatedScoringData? AggregatedScoring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatCategoryTreeCollection: 'StatCategoryTreeCollection' in Casablanca, Glacier, Incom, Kingston, NFS12, PVZGW3, Venice, Walrus, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, MOHW, NFS12, PVZGW3, Venice, Walrus.<br/>
		/// </remarks>
		StatCategoryTreeCollectionUnion StatCategoryTreeCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceCategorizationCollection: 'PersistenceCategorizationCollection' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IPersistenceCategorizationCollection? PersistenceCategorizationCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeneralCriteriaData: 'GeneralCriteriaData' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IGeneralCriteriaData? GeneralCriteriaData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeneralStatisticsData: 'GeneralStatisticsData' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IGeneralStatisticsData? GeneralStatisticsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatAggregationData: 'StatAggregationData' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IStatAggregationData? StatAggregationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatContextResetGroupCollection: 'StatContextResetGroupCollection' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IStatContextResetGroupCollection? StatContextResetGroupCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CounterResetGroupCollection: 'CounterResetGroupCollection' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		ICounterResetGroupCollection? CounterResetGroupCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CounterTypeCollection: 'CounterTypeCollection' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		ICounterTypeCollection? CounterTypeCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceActivationRules: 'PersistenceActivationRuleCollection' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IPersistenceActivationRuleCollection? PersistenceActivationRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceActivationConditions: 'PersistenceActivationConditionCollection' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IPersistenceActivationConditionCollection? PersistenceActivationConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndOfRoundSummaryStatFilter: 'GameModeStatFilter' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IGameModeStatFilter? EndOfRoundSummaryStatFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrderedUnlockNames: 'CString[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<string> OrderedUnlockNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockInfos: 'BasicUnlockInfo[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBasicUnlockInfo> UnlockInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultUnlockedGuids: 'Guid[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<Guid> DefaultUnlockedGuids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextKeys: 'StatContextKeyCollection' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IStatContextKeyCollection? ContextKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventCollection: 'StatEventCollection' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IStatEventCollection? EventCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XdpExport: 'XdpExportAsset' in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IXdpExportAsset? XdpExport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoringUIMapping: 'ScoringUIMapping' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IScoringUIMapping? ScoringUIMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeStatsInfo: 'RuntimeStatisticsDataContainer' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IRuntimeStatisticsDataContainer? RuntimeStatsInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameSettings: 'GameSettingsContainer' in Casablanca, 'GameSettingsContainer[]' in Walrus.<br/>
		/// Flags: none in Casablanca, Walrus.<br/>
		/// </remarks>
		GameSettingsUnion GameSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomGamesSettingsObjectWriter: 'CustomGamesSettingsObjectWriterData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICustomGamesSettingsObjectWriterData? CustomGamesSettingsObjectWriter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PLATOONGeneralStatisticsData: 'GeneralStatisticsData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IGeneralStatisticsData? PLATOONGeneralStatisticsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TelemetryPersistenceData: 'TelemetryPersistenceData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ITelemetryPersistenceData? TelemetryPersistenceData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AchievementAsset: 'AchievementDataAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAchievementDataAsset? AchievementAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AggregatedStatContextKeys: 'AggregatedStatContextKeys' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAggregatedStatContextKeys? AggregatedStatContextKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AggregatedStatEvents: 'AggregatedStatEvents' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAggregatedStatEvents? AggregatedStatEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModeNames: 'PersistenceGameModeName[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPersistenceGameModeName> GameModeNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamHandlerConfiguration: 'PersistenceStreamHandlerConfiguration' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IPersistenceStreamHandlerConfiguration? StreamHandlerConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreStat: 'Stat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IStat? ScoreStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AggregatedConfirmFeedData: 'AggregatedConfirmFeedData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IAggregatedConfirmFeedData? AggregatedConfirmFeedData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PLATOONGeneralCriteriaData: 'GeneralCriteriaData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IGeneralCriteriaData? PLATOONGeneralCriteriaData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CareerBestStatMappingData: 'CareerBestStatMappingData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICareerBestStatMappingData? CareerBestStatMappingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Catalog: 'CatalogData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ICatalogData? Catalog
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceExpressionEventList: 'PersistenceExpressionEventList' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IPersistenceExpressionEventList? PersistenceExpressionEventList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreStatIndex: 'Int16' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1 in Glacier.<br/>
		/// </remarks>
		short ScoreStatIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MPProfile: 'PlayerTypeProfile' in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		MPProfileUnion MPProfile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SPProfile: 'PlayerTypeProfile' in Havana, PVZGW1, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		SPProfileUnion SPProfile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoopProfile: 'PlayerTypeProfile' in Havana, PVZGW1, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		CoopProfileUnion CoopProfile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PointSystemParams: 'PointSystemParamsAsset' in Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		PointSystemParamsUnion PointSystemParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatReplicationFilterData: 'StatReplicationFilterData' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IStatReplicationFilterData? StatReplicationFilterData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RankData: 'RankData' in Incom, Kingston, Walrus.<br/>
		/// Flags: none in Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IRankData? RankData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scoring: 'ScoringData' in Incom, NFS12, PVZGW3, Walrus.<br/>
		/// Flags: none in Incom, NFS12, PVZGW3, Walrus.<br/>
		/// </remarks>
		IScoringData? Scoring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeData: 'ChallengeData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IChallengeData? ChallengeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PVPAwardDataTree: 'AwardDataTree' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IAwardDataTree? PVPAwardDataTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SPAwardDataTree: 'AwardDataTree' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IAwardDataTree? SPAwardDataTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SharedAwardDataTree: 'AwardDataTree' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IAwardDataTree? SharedAwardDataTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockData: 'UnlockDataCollection' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IUnlockDataCollection? UnlockData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceValueData: 'PersistenceValueData' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IPersistenceValueData? PersistenceValueData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Licenses: 'WSPersistenceLicensesData' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IWSPersistenceLicensesData? Licenses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomMatchConfigData: 'CustomMatchConfigData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICustomMatchConfigData? CustomMatchConfigData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XpModifierStats: 'XpModifierStats' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IXpModifierStats? XpModifierStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x08e261c1: '_type_0x08e261c1' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		I_type_0x08e261c1? _field_0x08e261c1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6e487984: '_type_0x6e487984' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		I_type_0x6e487984? _field_0x6e487984
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x77653f79: '_type_0x77653f79' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		I_type_0x77653f79? _field_0x77653f79
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LicenseConfig: 'DataContainer' in MOHW, 'LicenseConfiguration' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		LicenseConfigUnion LicenseConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SingleplayerAwards: 'AwardDataTree' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IAwardDataTree? SingleplayerAwards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiplayerAwards: 'AwardDataTree' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IAwardDataTree? MultiplayerAwards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiplayerGroupAwards: 'AwardDataTree' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IAwardDataTree? MultiplayerGroupAwards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RankParams: 'RankParamsAsset' in NFS12, PVZGW3.<br/>
		/// Flags: none in NFS12, PVZGW3.<br/>
		/// </remarks>
		IRankParamsAsset? RankParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupRankParams: 'RankParamsAsset' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IRankParamsAsset? GroupRankParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatEvents: 'StatEvents' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IStatEvents? StatEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Statistics: 'AggregatedStatistics' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IAggregatedStatistics? Statistics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreItems: 'StoreItemsAsset' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IStoreItemsAsset? StoreItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PVZPersistenceData: 'PVZPersistenceData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IPVZPersistenceData? PVZPersistenceData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockConfiguration: 'UnlockConfiguration' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IUnlockConfiguration? UnlockConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PVZSaveTree: 'SaveValueDataTree' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		ISaveValueDataTree? PVZSaveTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarketplaceConfig: 'PVZMarketplaceDataTree[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IPVZMarketplaceDataTree?> MarketplaceConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClassRankData: 'ClassRankData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IClassRankData? ClassRankData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoopAwardDataTree: 'AwardDataTree' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IAwardDataTree? CoopAwardDataTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MPAwardDataTree: 'AwardDataTree' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IAwardDataTree? MPAwardDataTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarketplaceCatalog: 'WSPersistenceCatalogData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IWSPersistenceCatalogData? MarketplaceCatalog
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StarLevelData: 'WSStarLevelUnlockData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IWSStarLevelUnlockData? StarLevelData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceCategories: 'WSPersistenceCategories' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IWSPersistenceCategories? PersistenceCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile: 'PlayerTypeProfile' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IPlayerTypeProfile? Profile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
