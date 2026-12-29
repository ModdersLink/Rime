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
	/// CraftingRecipeListAsset, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ICraftingRecipeListAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SalvageRecipes: 'CraftingRecipeData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ICraftingRecipeData> SalvageRecipes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CraftingRecipes: 'CraftingRecipeData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ICraftingRecipeData> CraftingRecipes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
