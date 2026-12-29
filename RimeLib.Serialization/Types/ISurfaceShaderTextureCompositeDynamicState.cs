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
	/// SurfaceShaderTextureCompositeDynamicState, declared in FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface ISurfaceShaderTextureCompositeDynamicState
	{
		/// <remarks>
		/// ShaderInstanceData: 'SurfaceShaderTextureCompositeShaderInstanceData' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Default: { TextureHandleParameters: null, SurfaceShaderName: "", TextureParameters: null, VectorParameters: null, ConditionalParameters: null, BoolParameters: null, VectorArrayParameters: null, Hash: 0 } in FC25, FC26, Madden25, Talladega, { VectorArrayParameters: null, Hash: 0, EsTextureHandleParameters: null, TextureParameters: null, SurfaceShaderName: "", ExpressionShaderKey: 0, ParamDbBlocks: null, ConditionalParameters: null, BoolParameters: null, VectorParameters: null, TextureHandleParameters: null } in Madden26.<br/>
		/// </remarks>
		ISurfaceShaderTextureCompositeShaderInstanceData ShaderInstanceData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DilationTexture: 'TextureBaseAsset' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		ITextureBaseAsset? DilationTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DilationTextureHandle: 'Int32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		int DilationTextureHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshHandle: 'MeshHandle' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IMeshHandle MeshHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
