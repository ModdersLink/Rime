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
	/// LootItemAmmo, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ILootItemAmmo :
		ILootItemBase
	{
		/// <remarks>
		/// PickupObjectBlueprint: 'ObjectBlueprint' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IObjectBlueprint? PickupObjectBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PromptOverride: 'BFUIPromptOverride' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIPromptOverride? PromptOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoSpecification: 'AmmoSpecification' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { DefaultAddAmmunition: { SettingReference: { Item: null }, FallbackValue: 0 }, Unlock: null, ExclusiveForCategorizationTags: null, ExclusiveForSharedAmmoType: { Item: null }, DropForEquippedArmor: false } in Glacier.<br/>
		/// </remarks>
		IAmmoSpecification AmmoSpecification
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootItemAmmoAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt LootItemAmmoAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
