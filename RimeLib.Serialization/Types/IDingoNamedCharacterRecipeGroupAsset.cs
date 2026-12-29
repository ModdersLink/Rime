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
	/// DingoNamedCharacterRecipeGroupAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoNamedCharacterRecipeGroupAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of DingoNamedCharacterRecipeGroupAsset.Recipes, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x11c794d7?&gt;: '_type_0x11c794d7[]' from Dingo.<br/>
		/// IList&lt;I_type_0x1de5a5ae?&gt;: '_type_0x1de5a5ae[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union RecipesUnion(IList<I_type_0x11c794d7?>, IList<I_type_0x1de5a5ae?>);

		/// <remarks>
		/// RecipeName: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string RecipeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Recipes: '_type_0x11c794d7[]' in Dingo, '_type_0x1de5a5ae[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		RecipesUnion Recipes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
