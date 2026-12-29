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
	/// WSPersistenceEmoteData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Walrus.<br/>
	/// </remarks>
	public interface IWSPersistenceEmoteData
	{
		/// <remarks>
		/// Emote: 'EmoteAsset' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IEmoteAsset? Emote
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CraftingInfo: 'WSPersistenceCatalogCraftingInfoPack[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IWSPersistenceCatalogCraftingInfoPack?> CraftingInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Walrus.<br/>
		/// Flags: LayoutImmutable in Walrus.<br/>
		/// Default: "" in Walrus.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterClass: 'WSClass' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 49 in Walrus.<br/>
		/// </remarks>
		WSClass CharacterClass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
