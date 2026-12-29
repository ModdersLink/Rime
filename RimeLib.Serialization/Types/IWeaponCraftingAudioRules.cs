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
	/// WeaponCraftingAudioRules, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IWeaponCraftingAudioRules :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SortedRules: 'WeaponCraftingRule[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IWeaponCraftingRule> SortedRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
