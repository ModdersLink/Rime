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
	/// PlayerTypeProfile, declared in Contact, DAI, Havana, Incom, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Havana, Incom, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPlayerTypeProfile :
		IAsset
	{
		/// <summary>
		/// The type of PlayerTypeProfile.Values, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPersistenceData?: 'PersistenceData' from Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ValuesUnion(IPersistenceData?, IDataContainer?);

		/// <summary>
		/// The type of PlayerTypeProfile.Awards, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAwardDataTree?: 'AwardDataTree' from Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union AwardsUnion(IAwardDataTree?, IDataContainer?);

		/// <summary>
		/// The type of PlayerTypeProfile.SpamSettings, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStatSpamSettings?: 'StatSpamSettings' from Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union SpamSettingsUnion(IStatSpamSettings?, IDataContainer?);

		/// <summary>
		/// The type of PlayerTypeProfile.RankParams, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRankParamsAsset?: 'RankParamsAsset' from DAI, Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union RankParamsUnion(IRankParamsAsset?, IDataContainer?);

		/// <summary>
		/// The type of PlayerTypeProfile.Scoring, which differs between games.
		/// </summary>
		/// <remarks>
		/// IScoringData?: 'ScoringData' from DAI, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ScoringUnion(IScoringData?, IDataContainer?);

		/// <summary>
		/// The type of PlayerTypeProfile.StaticUnlocks, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStaticUnlockList?: 'StaticUnlockList' from DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union StaticUnlocksUnion(IStaticUnlockList?, IDataContainer?);

		/// <summary>
		/// The type of PlayerTypeProfile.DogTags, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDogTagsAsset?: 'DogTagsAsset' from Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union DogTagsUnion(IDogTagsAsset?, IDataContainer?);

		/// <summary>
		/// The type of PlayerTypeProfile.Inventory, which differs between games.
		/// </summary>
		/// <remarks>
		/// IInventoryAsset?: 'InventoryAsset' from Havana.<br/>
		/// IInventoryData?: 'InventoryData' from Tunguska.<br/>
		/// </remarks>
		public union InventoryUnion(IInventoryAsset?, IInventoryData?);

		/// <remarks>
		/// Values: 'PersistenceData' in Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ValuesUnion Values
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Awards: 'AwardDataTree' in Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		AwardsUnion Awards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EloParams: 'EloParameters' in Contact, DAI, MOHW, Venice.<br/>
		/// Flags: none in Contact, DAI, MOHW, Venice.<br/>
		/// Default: { KWinner: null, KLoser: null, KNewbie: null, KCompetitor: null, Expected: null } in Contact, DAI, Venice.<br/>
		/// </remarks>
		IEloParameters EloParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpamSettings: 'StatSpamSettings' in Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		SpamSettingsUnion SpamSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RankParams: 'RankParamsAsset' in DAI, Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		RankParamsUnion RankParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scoring: 'ScoringData' in DAI, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Havana, Incom, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ScoringUnion Scoring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticUnlocks: 'StaticUnlockList' in DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		StaticUnlocksUnion StaticUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DogTags: 'DogTagsAsset' in Havana, PVZGW1, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		DogTagsUnion DogTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Investigations: 'HavanaInvestigationSetup' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IHavanaInvestigationSetup? Investigations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Inventory: 'InventoryAsset' in Havana, 'InventoryData' in Tunguska.<br/>
		/// Flags: none in Havana, Tunguska.<br/>
		/// </remarks>
		InventoryUnion Inventory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Battlepacks: 'BattlepackAsset' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IBattlepackAsset? Battlepacks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillLevelParams: 'SkillLevelParameters' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ISkillLevelParameters? SkillLevelParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CuratedUnlocks: 'CuratedUnlocksAsset' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		ICuratedUnlocksAsset? CuratedUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GunBenchSlotUnlocks: 'UnlockAssetBase[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IUnlockAssetBase?> GunBenchSlotUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrderedUnlockNames: 'CString[]' in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<string> OrderedUnlockNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceData: 'WSPersistenceData' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IWSPersistenceData? PersistenceData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RankData: 'RankData' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IRankData? RankData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwardDataTree: 'AwardDataTree' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAwardDataTree? AwardDataTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockData: 'UnlockDataCollection' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IUnlockDataCollection? UnlockData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceValueData: 'PersistenceValueData' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IPersistenceValueData? PersistenceValueData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlocksGrantRankParams: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? UnlocksGrantRankParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CareerUnlocksGrantRankParams: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? CareerUnlocksGrantRankParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KitUnlocksGrantRankParams: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? KitUnlocksGrantRankParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NationPride: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? NationPride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayLists: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? PlayLists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowHudUnlockProgressPercentage: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float ShowHudUnlockProgressPercentage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CardPacks: 'CardPackAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		ICardPackAsset? CardPacks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DailyQuests: 'DailyQuestAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IDailyQuestAsset? DailyQuests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistedLicenses: 'PersistedLicenseAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IPersistedLicenseAsset? PersistedLicenses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserInboxMessages: 'UserInboxMessageAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IUserInboxMessageAsset? UserInboxMessages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreItems: 'StoreItemsAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IStoreItemsAsset? StoreItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InventoryExports: 'InventoryExportAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IInventoryExportAsset? InventoryExports
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bytevault: 'BytevaultAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IBytevaultAsset? Bytevault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PVZSave: 'PVZSaveAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IPVZSaveAsset? PVZSave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Playlist: 'PVZBlazePlaylistAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IPVZBlazePlaylistAsset? Playlist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommunityEvents: 'CommunityEventAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		ICommunityEventAsset? CommunityEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommunityPortal: 'CommunityPortalAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		ICommunityPortalAsset? CommunityPortal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackMarket: 'BlackMarketAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IBlackMarketAsset? BlackMarket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Playlists: 'PlaylistCompilationAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IPlaylistCompilationAsset? Playlists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Editorial: 'EditorialAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IEditorialAsset? Editorial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tournament: 'TournamentAsset' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		ITournamentAsset? Tournament
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Boosts: 'BoostAsset' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IBoostAsset? Boosts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockInfos: 'BasicUnlockInfo[]' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IList<IBasicUnlockInfo> UnlockInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponStatsCategoriesForCustomGames: 'WeaponStatsCategoriesAsset' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IWeaponStatsCategoriesAsset? WeaponStatsCategoriesForCustomGames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameType: 'PersistenceGameType' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		PersistenceGameType GameType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InventoryData: 'InventoryData' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IInventoryData? InventoryData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
