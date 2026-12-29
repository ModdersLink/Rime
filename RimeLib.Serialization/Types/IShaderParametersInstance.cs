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
	/// ShaderParametersInstance, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IShaderParametersInstance :
		IAsset
	{
		/// <remarks>
		/// Parameters: 'OverrideShaderParameters' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Shaders: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null } in DAI.<br/>
		/// </remarks>
		IOverrideShaderParameters Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
