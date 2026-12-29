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
	/// ItemEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IItemEntityData :
		IItemPropertyExposerEntityData,
		IEntityData
	{
		/// <summary>
		/// The type of ItemEntityData.Item, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGstItemData?: 'GstItemData' from Excalibur.<br/>
		/// IItemData?: 'ItemData' from Genesis, Roboto.<br/>
		/// </remarks>
		public union ItemUnion(IGstItemData?, IItemData?);

		/// <remarks>
		/// ItemReference: 'ItemWrt' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IItemWrt? ItemReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Item: 'GstItemData' in Excalibur, 'ItemData' in Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		ItemUnion Item
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplicateNonStockItems: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool ReplicateNonStockItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseExistingItemMatchingData: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: true in Excalibur, Roboto.<br/>
		/// </remarks>
		bool UseExistingItemMatchingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemId: 'UInt64' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		ulong ItemId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
