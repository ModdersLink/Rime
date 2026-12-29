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
	/// UIStoreScreenAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIStoreScreenAsset :
		IUILocalizedScreenAsset
	{
		/// <remarks>
		/// Categories: 'UIBWInventoryCategories' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IUIBWInventoryCategories? Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EquipTypeSlotMap: 'UIStoreItemTypeSlotMap[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IUIStoreItemTypeSlotMap> EquipTypeSlotMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartyStorageCategories: 'UIBWInventoryCategories' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IUIBWInventoryCategories? PartyStorageCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
