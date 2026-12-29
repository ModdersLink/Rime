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
	/// LoadRequest, declared in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ILoadRequest
	{
		/// <remarks>
		/// SetupParams: 'LevelSetup' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: { InitialDSubLevel: "", StartPoint: "", Name: "", InitialStartPoint: "", InclusionOptions: null, DifficultyIndex: 0, ForceReloadResources: false, IsSaveGame: false, HasPersistentSave: false } in Beyond, Excalibur, FC25, Kingston, Madden25, Madden26, Talladega, { Name: "", InclusionOptions: null, DifficultyIndex: 0, StartPoint: "", LevelManagerInitialLevel: "", IsSaveGame: false, HasPersistentSave: false, ForceReloadResources: false, NewGamePlus: false } in Contact, { StartPoint: "", Name: "", InitialDSubLevel: "", InclusionOptions: null, InitialStartPoint: "", DifficultyIndex: 0, _field_0xd3ef0c69: false, _field_0xdadd0079: false, _field_0x5d28c9f1: false, _field_0xe4c79fa9: false } in Dingo, { InclusionOptions: null, StartPoint: "", Name: "", InitialStartPoint: "", InitialDSubLevel: "", DifficultyIndex: 0, _field_0x40a626f7: false, HasPersistentSave: false, IsSaveGame: false, ForceReloadResources: false } in Dingo_1.0.32.5, { Name: "", InitialStartPoint: "", InclusionOptions: null, InitialDSubLevel: "", ServerSubWorlds: null, StartPoint: "", DifficultyIndex: 0, IsSaveGame: false, HasPersistentSave: false, OwnedByClient: false, ForceReloadResources: false } in FC26, { Name: "", InclusionOptions: null, StartPoint: "", InitialStartPoint: "", InitialDSubLevel: "", DifficultyIndex: 0, ForceReloadResources: false, HasPersistentSave: false, IsSaveGame: false } in Glacier, { InclusionOptions: null, Name: "", DifficultyIndex: 0, HumanPlayerTeam: 0, StartPoint: "", LevelManagerInitialLevel: "", LevelManagerStartPoint: "", MultiplayerGameplayLevel: "", IsSaveGame: false, HasPersistentSave: false, ForceReloadResources: false } in Incom, { InitialDSubLevel: "", InitialStartPoint: "", InclusionOptions: null, StartPoint: "", Name: "", DifficultyIndex: 0, ForceReloadResources: false, IsSaveGame: false, HasPersistentSave: false } in Morrison, { InclusionOptions: null, DifficultyIndex: 0, LoadScreen_GameMode: "", StartPoint: "", LevelManagerInitialLevel: "", LoadScreen_LevelName: "", Name: "", LevelManagerStartPoint: "", LoadScreen_LevelAsset: "", Playlist: "", LoadScreen_LevelDescription: "", LoadScreen_LevelCategory: 0, HasPersistentSave: false, ForceReloadResources: false, IsSaveGame: false } in PVZGW3, { InclusionOptions: null, StartPoint: "", DifficultyIndex: 0, Name: "", IsSaveGame: false, ForceReloadResources: false, HasPersistentSave: false } in Roboto, { InclusionOptions: null, Name: "", DifficultyIndex: 0, StartPoint: "", LevelManagerInitialLevel: "", LevelManagerStartPoint: "", IsSaveGame: false, HasPersistentSave: false, ForceReloadResources: false } in Walrus.<br/>
		/// </remarks>
		ILevelSetup SetupParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Filename: 'CString' in Beyond, Contact, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, none in FC26, Madden26.<br/>
		/// Default: "" in Beyond, Contact, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		string Filename
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadFromJuice: 'Boolean' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool LoadFromJuice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FileName: 'CString' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		string FileName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
