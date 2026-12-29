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
	/// CharacterCustomization, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface ICharacterCustomization
	{
		/// <remarks>
		/// ColorShaderData: 'CharacterCustomizationColorShader[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ICharacterCustomizationColorShader> ColorShaderData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vec4ShaderData: 'CharacterCustomizationVec4Shader[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ICharacterCustomizationVec4Shader> Vec4ShaderData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
