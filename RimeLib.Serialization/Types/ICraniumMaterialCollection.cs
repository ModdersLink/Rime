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
	/// CraniumMaterialCollection, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumMaterialCollection :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// MaterialRecipes: 'CraniumMaterialRecipe[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumMaterialRecipe?> MaterialRecipes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialRecipeConstructionInfo: 'MaterialRecipeConstructionInfo[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<IMaterialRecipeConstructionInfo> MaterialRecipeConstructionInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
