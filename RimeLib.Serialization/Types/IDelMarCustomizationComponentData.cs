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
	/// DelMarCustomizationComponentData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDelMarCustomizationComponentData :
		IGameComponentData
	{
		/// <summary>
		/// The type of DelMarCustomizationComponentData.DefaultRecipe, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x11c794d7?: '_type_0x11c794d7' from Dingo.<br/>
		/// I_type_0x1de5a5ae?: '_type_0x1de5a5ae' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union DefaultRecipeUnion(I_type_0x11c794d7?, I_type_0x1de5a5ae?);

		/// <remarks>
		/// DebugRecipe: 'DingoCharacterRecipe' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Flags: null, _field_0x46ba7915: null, _field_0x33c65d4b: null, _field_0xad335c59: 0, _field_0xa0267691: false } in Dingo, { _field_0x073f8714: null, _field_0x91ff70c2: null, Flags: null, _field_0x02d22b3d: 0, _field_0x28362fe5: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoCharacterRecipe DebugRecipe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultRecipe: '_type_0x11c794d7' in Dingo, '_type_0x1de5a5ae' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		DefaultRecipeUnion DefaultRecipe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecipeTemplate: 'DingoCharacterRecipeTemplateAsset' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoCharacterRecipeTemplateAsset? RecipeTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
