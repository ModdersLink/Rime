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
	/// UIItemDescriptionAsset, declared in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIItemDescriptionAsset :
		IAsset
	{
		/// <summary>
		/// The type of UIItemDescriptionAsset.Children, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUIItemDescriptionAsset?&gt;: 'UIItemDescriptionAsset[]' from Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union ChildrenUnion(IList<IUIItemDescriptionAsset?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of UIItemDescriptionAsset.Items, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUIItemDescription?&gt;: 'UIItemDescription[]' from Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union ItemsUnion(IList<IUIItemDescription?>, IList<IDataContainer?>);

		/// <remarks>
		/// Children: 'UIItemDescriptionAsset[]' in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ChildrenUnion Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Items: 'UIItemDescription[]' in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ItemsUnion Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoryNameEnumerationAsset: 'DesignerStringEnumeration' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IDesignerStringEnumeration? CategoryNameEnumerationAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
