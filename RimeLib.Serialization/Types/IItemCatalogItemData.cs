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
	/// ItemCatalogItemData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IItemCatalogItemData :
		IRaceItemData
	{
		/// <summary>
		/// The type of ItemCatalogItemData.Items, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IGstItemData?&gt;: 'GstItemData[]' from Excalibur.<br/>
		/// IList&lt;IItemData?&gt;: 'ItemData[]' from Roboto.<br/>
		/// </remarks>
		public union ItemsUnion(IList<IGstItemData?>, IList<IItemData?>);

		/// <remarks>
		/// Items: 'GstItemData[]' in Excalibur, 'ItemData[]' in Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		ItemsUnion Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinkedGameplayTags: 'GameplayTag[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IGameplayTag?> LinkedGameplayTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinkedGameModeIds: 'GameplayTag[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IGameplayTag?> LinkedGameModeIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
