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
	/// MerchantSalvageList, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IMerchantSalvageList :
		IDataContainer
	{
		/// <remarks>
		/// SalvageRecipes: 'MerchantSalvageItemEntry[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IMerchantSalvageItemEntry> SalvageRecipes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
