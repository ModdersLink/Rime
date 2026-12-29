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
	/// AppearanceRecipeMaterial, declared in FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IAppearanceRecipeMaterial
	{
		/// <remarks>
		/// CompositeTextures: 'AppearanceRecipeCompositeTexture[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAppearanceRecipeCompositeTexture> CompositeTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vec4Params: 'AppearanceRecipeMaterialVec4Param[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAppearanceRecipeMaterialVec4Param> Vec4Params
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureParams: 'AppearanceRecipeMaterialStringParam[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAppearanceRecipeMaterialStringParam> TextureParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialName: 'CString' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Glacier, Madden26.<br/>
		/// Default: "" in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		string MaterialName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureResourceIndices: 'Int32[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<int> TextureResourceIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolParams: 'AppearanceRecipeMaterialBoolParam[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAppearanceRecipeMaterialBoolParam> BoolParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
