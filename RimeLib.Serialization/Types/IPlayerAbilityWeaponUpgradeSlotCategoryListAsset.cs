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
	/// PlayerAbilityWeaponUpgradeSlotCategoryListAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IPlayerAbilityWeaponUpgradeSlotCategoryListAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SlotCategoryEntries: 'PlayerAbilityWeaponUpgradeSlotCategoryEntry[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPlayerAbilityWeaponUpgradeSlotCategoryEntry> SlotCategoryEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
