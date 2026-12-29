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
	/// BodyKitItemData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IBodyKitItemData :
		IRaceItemData
	{
		/// <summary>
		/// The type of BodyKitItemData.ExtraItems, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IGstItemData?&gt;: 'GstItemData[]' from Excalibur.<br/>
		/// IList&lt;IItemData?&gt;: 'ItemData[]' from Genesis, Roboto.<br/>
		/// </remarks>
		public union ExtraItemsUnion(IList<IGstItemData?>, IList<IItemData?>);

		/// <remarks>
		/// ExtraItems: 'GstItemData[]' in Excalibur, 'ItemData[]' in Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		ExtraItemsUnion ExtraItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
