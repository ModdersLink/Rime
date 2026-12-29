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
	/// LoadLevelInfo, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ILoadLevelInfo
	{
		/// <remarks>
		/// Setup: 'LevelSetup' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { InitialDSubLevel: "", StartPoint: "", Name: "", InitialStartPoint: "", InclusionOptions: null, DifficultyIndex: 0, ForceReloadResources: false, IsSaveGame: false, HasPersistentSave: false } in Beyond, Excalibur, FC25, Kingston, Madden25, Madden26, Talladega, { Name: "", InclusionOptions: null, DifficultyIndex: 0, StartPoint: "", IsSaveGame: false, HasPersistentSave: false, ForceReloadResources: false, IsDedicatedServerSave: false } in Casablanca, { Name: "", InclusionOptions: null, DifficultyIndex: 0, StartPoint: "", LevelManagerInitialLevel: "", IsSaveGame: false, HasPersistentSave: false, ForceReloadResources: false, NewGamePlus: false } in Contact, { Name: "", InclusionOptions: null, DifficultyIndex: 0, StartPoint: "", IsSaveGame: false, HasPersistentSave: false, ForceReloadResources: false, IsTrialSaveGame: false } in DAI, { StartPoint: "", Name: "", InitialDSubLevel: "", InclusionOptions: null, InitialStartPoint: "", DifficultyIndex: 0, _field_0xd3ef0c69: false, _field_0xdadd0079: false, _field_0x5d28c9f1: false, _field_0xe4c79fa9: false } in Dingo, { InclusionOptions: null, StartPoint: "", Name: "", InitialStartPoint: "", InitialDSubLevel: "", DifficultyIndex: 0, _field_0x40a626f7: false, HasPersistentSave: false, IsSaveGame: false, ForceReloadResources: false } in Dingo_1.0.32.5, { Name: "", InitialStartPoint: "", InclusionOptions: null, InitialDSubLevel: "", ServerSubWorlds: null, StartPoint: "", DifficultyIndex: 0, IsSaveGame: false, HasPersistentSave: false, OwnedByClient: false, ForceReloadResources: false } in FC26, { Name: "", InclusionOptions: null, DifficultyIndex: 0, StartPoint: "", IsSaveGame: false, HasPersistentSave: false, ForceReloadResources: false } in Genesis, Pamplona, Tunguska, Whiteshark, { Name: "", InclusionOptions: null, StartPoint: "", InitialStartPoint: "", InitialDSubLevel: "", DifficultyIndex: 0, ForceReloadResources: false, HasPersistentSave: false, IsSaveGame: false } in Glacier, { Name: "", InclusionOptions: null, DifficultyIndex: 0, SubLevelNames: null, StartPoint: "", SubLevelStates: null, IsSaveGame: false, ForceReloadResources: false } in Havana, Jupiter, PVZGW1, Warsaw, { InclusionOptions: null, Name: "", DifficultyIndex: 0, HumanPlayerTeam: 0, StartPoint: "", LevelManagerInitialLevel: "", LevelManagerStartPoint: "", MultiplayerGameplayLevel: "", IsSaveGame: false, HasPersistentSave: false, ForceReloadResources: false } in Incom, { InitialDSubLevel: "", InitialStartPoint: "", InclusionOptions: null, StartPoint: "", Name: "", DifficultyIndex: 0, ForceReloadResources: false, IsSaveGame: false, HasPersistentSave: false } in Morrison, { Name: "", InclusionOptions: null, DifficultyIndex: 0, RoundStartPlayerCount: 0, RoundRestartPlayerCount: 0, SubLevels: null, DynamicSubLevels: null, IsSaveGame: false } in NFS12, { Name: "", InclusionOptions: null, DifficultyIndex: 0, StartPoint: "", Playlist: "", LoadScreen_GameMode: "", LoadScreen_LevelName: "", LoadScreen_LevelDescription: "", LoadScreen_LevelAsset: "", IsSaveGame: false, HasPersistentSave: false, ForceReloadResources: false } in PVZGW2, { InclusionOptions: null, DifficultyIndex: 0, LoadScreen_GameMode: "", StartPoint: "", LevelManagerInitialLevel: "", LoadScreen_LevelName: "", Name: "", LevelManagerStartPoint: "", LoadScreen_LevelAsset: "", Playlist: "", LoadScreen_LevelDescription: "", LoadScreen_LevelCategory: 0, HasPersistentSave: false, ForceReloadResources: false, IsSaveGame: false } in PVZGW3, { InclusionOptions: null, StartPoint: "", DifficultyIndex: 0, Name: "", IsSaveGame: false, ForceReloadResources: false, HasPersistentSave: false } in Roboto, { InclusionOptions: null, Name: "", DifficultyIndex: 0, StartPoint: "", LevelManagerInitialLevel: "", LevelManagerStartPoint: "", IsSaveGame: false, HasPersistentSave: false, ForceReloadResources: false } in Walrus.<br/>
		/// </remarks>
		ILevelSetup Setup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlueprintBundlePreloads: 'BlueprintBundlePreloadInfo[]' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IBlueprintBundlePreloadInfo> BlueprintBundlePreloads
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelSequenceNumber: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint LevelSequenceNumber
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlayerId: 'UInt32' in Casablanca, Havana, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska.<br/>
		/// Default: 0 in Casablanca, Havana, Tunguska.<br/>
		/// </remarks>
		uint LocalPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
