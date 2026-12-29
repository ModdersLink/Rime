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
	/// ItemCollectionAssetEntry, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IItemCollectionAssetEntry
	{
		/// <summary>
		/// The type of ItemCollectionAssetEntry.DefaultItem, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGstItemData?: 'GstItemData' from Excalibur.<br/>
		/// IItemData?: 'ItemData' from Roboto.<br/>
		/// </remarks>
		public union DefaultItemUnion(IGstItemData?, IItemData?);

		/// <summary>
		/// The type of ItemCollectionAssetEntry.ItemTemplate, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGstItemData?: 'GstItemData' from Excalibur.<br/>
		/// IItemData?: 'ItemData' from Roboto.<br/>
		/// </remarks>
		public union ItemTemplateUnion(IGstItemData?, IItemData?);

		/// <remarks>
		/// DefaultItem: 'GstItemData' in Excalibur, 'ItemData' in Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		DefaultItemUnion DefaultItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemTemplate: 'GstItemData' in Excalibur, 'ItemData' in Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		ItemTemplateUnion ItemTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
