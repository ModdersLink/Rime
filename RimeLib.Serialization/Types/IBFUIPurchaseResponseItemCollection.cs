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
	/// BFUIPurchaseResponseItemCollection, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFUIPurchaseResponseItemCollection :
		IDataContainer
	{
		/// <remarks>
		/// PurchaseResponseItems: 'BFUIPurchaseResponseItem[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBFUIPurchaseResponseItem?> PurchaseResponseItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
