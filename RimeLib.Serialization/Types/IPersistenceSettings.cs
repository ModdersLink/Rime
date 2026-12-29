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
	/// PersistenceSettings, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "Persistence" in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPersistenceSettings :
		ISystemSettings
	{
		/// <summary>
		/// The type of PersistenceSettings.StatCategoryTreeCollection, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStatCategoryTreeCollection?: 'StatCategoryTreeCollection' from Contact, DAI, NFS12, Venice.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union StatCategoryTreeCollectionUnion(IStatCategoryTreeCollection?, IDataContainer?);

		/// <summary>
		/// The type of PersistenceSettings.MPProfile, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlayerTypeProfile?: 'PlayerTypeProfile' from Contact, DAI, Venice.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union MPProfileUnion(IPlayerTypeProfile?, IDataContainer?);

		/// <summary>
		/// The type of PersistenceSettings.SPProfile, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlayerTypeProfile?: 'PlayerTypeProfile' from Contact, DAI, Venice.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union SPProfileUnion(IPlayerTypeProfile?, IDataContainer?);

		/// <summary>
		/// The type of PersistenceSettings.CoopProfile, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlayerTypeProfile?: 'PlayerTypeProfile' from Contact, DAI, Venice.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union CoopProfileUnion(IPlayerTypeProfile?, IDataContainer?);

		/// <summary>
		/// The type of PersistenceSettings.LicenseConfig, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILicenseConfiguration: 'LicenseConfiguration' from Contact, DAI, NFS12, Venice.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union LicenseConfigUnion(ILicenseConfiguration, IDataContainer?);

		/// <summary>
		/// The type of PersistenceSettings.PointSystemParams, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPointSystemParamsAsset?: 'PointSystemParamsAsset' from Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union PointSystemParamsUnion(IPointSystemParamsAsset?, IDataContainer?);

		/// <remarks>
		/// ScoringMultiplier: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float ScoringMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableStatEvents: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool EnableStatEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleStatStream: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool ThrottleStatStream
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatCategoryTreeCollection: 'StatCategoryTreeCollection' in Contact, DAI, NFS12, Venice, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, MOHW, NFS12, Venice.<br/>
		/// </remarks>
		StatCategoryTreeCollectionUnion StatCategoryTreeCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MPProfile: 'PlayerTypeProfile' in Contact, DAI, Venice, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, MOHW, Venice.<br/>
		/// </remarks>
		MPProfileUnion MPProfile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SPProfile: 'PlayerTypeProfile' in Contact, DAI, Venice, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, MOHW, Venice.<br/>
		/// </remarks>
		SPProfileUnion SPProfile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoopProfile: 'PlayerTypeProfile' in Contact, DAI, Venice, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, MOHW, Venice.<br/>
		/// </remarks>
		CoopProfileUnion CoopProfile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LicenseConfig: 'LicenseConfiguration' in Contact, DAI, NFS12, Venice, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, MOHW, NFS12, Venice.<br/>
		/// </remarks>
		LicenseConfigUnion LicenseConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreLocaleOverride: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Glacier, Kingston.<br/>
		/// </remarks>
		string StoreLocaleOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreGDKIdentifier: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "9P0T51BDDWVT" in Glacier, Kingston.<br/>
		/// </remarks>
		string StoreGDKIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuestView: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "view1" in Glacier, Kingston.<br/>
		/// </remarks>
		string QuestView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreXDKIdentifier: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "35445039-4642-304e-c05a-3456374b3e00" in Glacier, Kingston.<br/>
		/// </remarks>
		string StoreXDKIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// storeTitle: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "kingston" in Glacier, Kingston.<br/>
		/// </remarks>
		string storeTitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LogLevel: 'DicePersistenceLogLevel' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2 in Glacier, Kingston.<br/>
		/// </remarks>
		DicePersistenceLogLevel LogLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SingleplayerTemplate: 'PersistenceData' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IPersistenceData? SingleplayerTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoopTemplate: 'PersistenceData' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IPersistenceData? CoopTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiplayerTemplate: 'PersistenceData' in Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw.<br/>
		/// </remarks>
		IPersistenceData? MultiplayerTemplate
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
		/// RankParams: 'RankParamsAsset' in Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw.<br/>
		/// </remarks>
		IRankParamsAsset? RankParams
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
		/// PersistenceConfigurationGuid: 'Guid' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		Guid PersistenceConfigurationGuid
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
		/// GroupRankParams: 'RankParamsAsset' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IRankParamsAsset? GroupRankParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scoring: 'ScoringData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IScoringData? Scoring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceConfig: 'PersistenceConfiguration' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IPersistenceConfiguration? PersistenceConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DurangoGameProgressRankAdjustment: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: -1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float DurangoGameProgressRankAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DurangoGameProgressDivisor: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 4950.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float DurangoGameProgressDivisor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CacheUnlocksAndConsumableActivation: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool CacheUnlocksAndConsumableActivation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxGrandMasterPrestigeIndex: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 5 in PVZGW3.<br/>
		/// </remarks>
		uint MaxGrandMasterPrestigeIndex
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
		/// ResetPlayersOnLevelLoaded: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool ResetPlayersOnLevelLoaded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
