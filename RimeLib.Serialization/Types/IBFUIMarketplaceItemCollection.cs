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
	/// BFUIMarketplaceItemCollection, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFUIMarketplaceItemCollection :
		IDataContainer
	{
		/// <remarks>
		/// MarketplaceItems: 'BFUIMarketplaceItem[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBFUIMarketplaceItem?> MarketplaceItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
