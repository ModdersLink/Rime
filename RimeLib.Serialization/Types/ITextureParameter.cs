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
	/// TextureParameter, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ITextureParameter :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// TextureValue: 'TextureParamAsset[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ITextureParamAsset> TextureValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureParam: 'ShaderParameter' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IShaderParameter? TextureParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
