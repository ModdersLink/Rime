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
	/// AwardRewardInfo, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Walrus.<br/>
	/// </remarks>
	public interface IAwardRewardInfo
	{
		/// <remarks>
		/// CatalogItems: 'CatalogItems' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { Currencies: null, AbilityItems: null, ModifierItems: null, SkinItems: null, TrooperSkinItems: null, CharacterItems: null, EmoteItems: null, VoiceLineItems: null } in Walrus.<br/>
		/// </remarks>
		ICatalogItems CatalogItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomRewardOfferId: 'CString' in Walrus.<br/>
		/// Flags: LayoutImmutable in Walrus.<br/>
		/// Default: "" in Walrus.<br/>
		/// </remarks>
		string CustomRewardOfferId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
