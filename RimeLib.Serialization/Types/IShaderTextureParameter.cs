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
	/// ShaderTextureParameter, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IShaderTextureParameter
	{
		/// <remarks>
		/// TextureAsset: 'TextureParamAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { TextureIcon: null, TexturePath: "", TextureId: 0 } in Morrison.<br/>
		/// </remarks>
		ITextureParamAsset TextureAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderTextureIcon: 'TextureBaseAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITextureBaseAsset? ShaderTextureIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderTexParam: 'TextureParameter' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITextureParameter? ShaderTexParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
