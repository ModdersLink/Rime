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
	/// BFUICollectionLoadouts, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IBFUICollectionLoadouts
	{
		/// <remarks>
		/// LoadoutExperienceCategoryData: 'BFUILoadoutExperienceCategoryData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { IsKillSwitched: { SettingReference: { Item: null }, FallbackValue: false }, ExperienceNameSid: null, ExperienceLogo: null, LoadoutExperienceType: 4, RequiresPremium: false } in Glacier.<br/>
		/// </remarks>
		IBFUILoadoutExperienceCategoryData LoadoutExperienceCategoryData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Loadouts: 'BFUILoadoutEntry[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUILoadoutEntry> Loadouts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
