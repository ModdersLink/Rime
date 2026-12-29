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
	/// BFUIWeaponCustomizationViewManagerConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIWeaponCustomizationViewManagerConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// EmptyAttachmentData: 'BFUIEmptyAttachmentData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Image: null, NameSid: null } in Glacier.<br/>
		/// </remarks>
		IBFUIEmptyAttachmentData EmptyAttachmentData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotListMapping: 'BFUIWeaponCustomizationBindingNameSlotIdMapping[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIWeaponCustomizationBindingNameSlotIdMapping> SlotListMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponCustomizationDBD: 'DiceDataBindingDefinitionAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? WeaponCustomizationDBD
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
