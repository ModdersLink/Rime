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
	/// AppearanceTextureOverride, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IAppearanceTextureOverride
	{
		/// <remarks>
		/// ShaderInterface: 'AppearanceShaderInterface' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Slots: null, MaterialName: "", SlotMaterials: null, MaterialHash: 0, ShaderParameterHandle: 0, IsTextureParam: false } in Contact.<br/>
		/// </remarks>
		IAppearanceShaderInterface ShaderInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'TextureBaseAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITextureBaseAsset? Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
