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
	/// BFUIGameBrowsingManagerConfigAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIGameBrowsingManagerConfigAsset :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// _field_0xa49ae125: '_type_0xd176b9c9' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0x1fd08524: { Identifier: "", TagNameSid: null }, CustomLobby: { Identifier: "", TagNameSid: null }, _field_0x885ed6d7: { Identifier: "", TagNameSid: null }, _field_0xffaf7055: { Identifier: "", TagNameSid: null }, spectatingAllowed: { Identifier: "", TagNameSid: null } } in Glacier.<br/>
		/// </remarks>
		I_type_0xd176b9c9 _field_0xa49ae125
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeForAllGameModeMutator: 'ModBuilderGameModeMutator' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { GameModeMutatorSetting: { Item: null }, GameModeMutator: { Item: null } } in Glacier, { GameModeMutator: { Item: null }, GameModeMutatorSetting: { Item: null } } in Kingston.<br/>
		/// </remarks>
		IModBuilderGameModeMutator FreeForAllGameModeMutator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MutatorFilterSettings: 'MutatorSettingsCollection' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { MutatorSettingsList: null, MutatorToFilterOn: { Item: null } } in Glacier, { MutatorToFilterOn: { Item: null }, MutatorSettingsList: null } in Kingston.<br/>
		/// </remarks>
		IMutatorSettingsCollection MutatorFilterSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterSettings: 'FilterSettingsCollection' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { FilterSearchList: null, FilterSettingList: null } in Glacier, { FilterSettingList: null, FilterSearchList: null } in Kingston.<br/>
		/// </remarks>
		IFilterSettingsCollection FilterSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameBrowsingDataBinding: 'DiceDataBindingDefinitionAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? GameBrowsingDataBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UgcSensitiveToggles: 'FilterUgcSensitiveToggles' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Toggles: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IFilterUgcSensitiveToggles UgcSensitiveToggles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressionModeSettings: 'ProgressionModeSettings' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ProgressionModeUITypeMutator: { Item: null } } in Glacier, Kingston.<br/>
		/// </remarks>
		IProgressionModeSettings ProgressionModeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrossPlatformMappings: 'FilterCrossPlatformMappings' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { AllowedPlatformMappings: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IFilterCrossPlatformMappings CrossPlatformMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
