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
	/// DingoRecipeParserEntityConfigAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoRecipeParserEntityConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of DingoRecipeParserEntityConfigAsset.FallbackRecipe, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x11c794d7?: '_type_0x11c794d7' from Dingo.<br/>
		/// I_type_0x1de5a5ae?: '_type_0x1de5a5ae' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union FallbackRecipeUnion(I_type_0x11c794d7?, I_type_0x1de5a5ae?);

		/// <remarks>
		/// _field_0xa8cbb04f: '_type_0xee951790[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<I_type_0xee951790> _field_0xa8cbb04f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xddb2d2b6: 'DesignerEnumeration' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IDesignerEnumeration? _field_0xddb2d2b6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf278d58b: 'DingoRecipeParserModifyUpdateRule[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IDingoRecipeParserModifyUpdateRule> _field_0xf278d58b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackRecipe: '_type_0x11c794d7' in Dingo, '_type_0x1de5a5ae' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		FallbackRecipeUnion FallbackRecipe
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

		/// <remarks>
		/// _field_0x70af7528: '_type_0x7bc1a5a9[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<I_type_0x7bc1a5a9> _field_0x70af7528
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultVfx: 'SkaterVfxEffectsAsset' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ISkaterVfxEffectsAsset? DefaultVfx
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbea51de1: 'DingoRecipeParserModifyUpdateRule[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IDingoRecipeParserModifyUpdateRule> _field_0xbea51de1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4c3396f6: '_type_0x06587716[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<I_type_0x06587716> _field_0x4c3396f6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7d7e8bef: '_type_0x54b657b0[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<I_type_0x54b657b0> _field_0x7d7e8bef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x309057e1: 'DesignerEnumeration' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDesignerEnumeration? _field_0x309057e1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
