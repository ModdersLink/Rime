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
	/// BFUIExperienceBrowsingManagerConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIExperienceBrowsingManagerConfigAsset :
		IAsset
	{
		/// <remarks>
		/// FilterSettings: 'FilterSettingsCollection' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { FilterSearchList: null, FilterSettingList: null } in Glacier.<br/>
		/// </remarks>
		IFilterSettingsCollection FilterSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExperienceBrowsingDataBinding: 'DiceDataBindingDefinitionAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? ExperienceBrowsingDataBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UgcSensitiveToggles: 'FilterUgcSensitiveToggles' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Toggles: null } in Glacier.<br/>
		/// </remarks>
		IFilterUgcSensitiveToggles UgcSensitiveToggles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
