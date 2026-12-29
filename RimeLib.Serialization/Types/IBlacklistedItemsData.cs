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
	/// BlacklistedItemsData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IBlacklistedItemsData :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of BlacklistedItemsData.Items, which differs between games.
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
	}
}
