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
	/// SurfaceShaderTextureCompositeAsset, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISurfaceShaderTextureCompositeAsset :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Shader: 'SurfaceShaderInstanceDataStruct' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { ConditionalParameters: null, Shader: null, TextureParameters: null, VectorParameters: null, SurfaceShaderName: "", BoolParameters: null, VectorArrayParameters: null } in Madden25.<br/>
		/// </remarks>
		ISurfaceShaderInstanceDataStruct Shader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionShaderKey: 'UInt64' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		ulong ExpressionShaderKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EsParameters: 'ShaderParameterBlockEntryData[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IShaderParameterBlockEntryData> EsParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEdited: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		bool IsEdited
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
