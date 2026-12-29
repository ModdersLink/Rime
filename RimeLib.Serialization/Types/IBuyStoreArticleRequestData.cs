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
	/// BuyStoreArticleRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IBuyStoreArticleRequestData
	{
		/// <remarks>
		/// payload: 'ArticlePurchaseDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { currency: "", articleName: "" } in Contact.<br/>
		/// </remarks>
		IArticlePurchaseDto payload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
