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
	/// ClientFirstPartyStoreOfferTileDataProviderData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IClientFirstPartyStoreOfferTileDataProviderData :
		IEntityData
	{
		/// <remarks>
		/// TileSizeMetaDataPropertyName: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string TileSizeMetaDataPropertyName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offers: 'FirstPartyStoreOffersListData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFirstPartyStoreOffersListData? Offers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TileSizeData: 'FirstPartyOfferTileSizeData[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IFirstPartyOfferTileSizeData> TileSizeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNumberOffers: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 5 in Incom.<br/>
		/// </remarks>
		uint MaxNumberOffers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
