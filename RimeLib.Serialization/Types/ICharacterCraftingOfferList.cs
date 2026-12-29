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
	/// CharacterCraftingOfferList, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ICharacterCraftingOfferList :
		IDataContainer
	{
		/// <remarks>
		/// CraftingOffers: 'CharacterCraftingOffer[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<ICharacterCraftingOffer?> CraftingOffers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
