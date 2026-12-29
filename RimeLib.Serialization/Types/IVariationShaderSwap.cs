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
	/// VariationShaderSwap, declared in DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI, Morrison.<br/>
	/// </remarks>
	public interface IVariationShaderSwap
	{
		/// <remarks>
		/// SourceShader: 'SurfaceShaderBaseAsset' in DAI, Morrison.<br/>
		/// Flags: none in DAI, Morrison.<br/>
		/// </remarks>
		ISurfaceShaderBaseAsset? SourceShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplacementShader: 'SurfaceShaderInstanceDataStruct' in DAI, Morrison.<br/>
		/// Flags: none in DAI, Morrison.<br/>
		/// Default: { Shader: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null } in DAI, { TextureParameters: null, VectorParameters: null, ConditionalParameters: null, BoolParameters: null, SurfaceShaderName: "", VectorArrayParameters: null, Shader: null } in Morrison.<br/>
		/// </remarks>
		ISurfaceShaderInstanceDataStruct ReplacementShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
