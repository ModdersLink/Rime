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
	/// UIOnDemandFontComponentData, declared in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIOnDemandFontComponentData :
		IUIComponentData
	{
		/// <summary>
		/// The type of UIOnDemandFontComponentData.FontCollections, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;IUIFontCollection?&gt;: 'UIFontCollection[]' from Venice.<br/>
		/// </remarks>
		public union FontCollectionsUnion(IList<IDataContainer?>, IList<IUIFontCollection?>);

		/// <remarks>
		/// FontCollections: 'DataContainer[]' in MOHW, 'UIFontCollection[]' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		FontCollectionsUnion FontCollections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
