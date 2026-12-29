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
	/// CraniumMaterialRecipe, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumMaterialRecipe :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Categories: 'CraniumMaterialRecipeCategory[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumMaterialRecipeCategory?> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompatibilityId: 'MaterialRecipeCompatibilityId' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IMaterialRecipeCompatibilityId? CompatibilityId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalLibraryId: 'CraniumDecalLibraryId' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICraniumDecalLibraryId? DecalLibraryId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialName: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string MaterialName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
