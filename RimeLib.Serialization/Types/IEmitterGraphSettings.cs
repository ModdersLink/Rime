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
	/// EmitterGraphSettings, declared in PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IEmitterGraphSettings :
		IAsset
	{
		/// <remarks>
		/// DefaultVolumeTag: 'CString' in PVZGW3, Roboto.<br/>
		/// Flags: LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: "" in PVZGW3, Roboto.<br/>
		/// </remarks>
		string DefaultVolumeTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalSortingshader: 'SurfaceShaderInstanceDataStruct' in PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in PVZGW3, Roboto, Talladega.<br/>
		/// Default: { Shader: null, BoolParameters: null, VectorArrayParameters: null, VectorParameters: null, TextureParameters: null, ConditionalParameters: null, SurfaceShaderName: "" } in PVZGW3, { VectorParameters: null, VectorArrayParameters: null, ConditionalParameters: null, BoolParameters: null, TextureParameters: null, Shader: null, SurfaceShaderName: "" } in Roboto, { ConditionalParameters: null, Shader: null, TextureParameters: null, VectorParameters: null, SurfaceShaderName: "", BoolParameters: null, VectorArrayParameters: null } in Talladega.<br/>
		/// </remarks>
		ISurfaceShaderInstanceDataStruct GlobalSortingshader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumeTags: 'VolumeTag[]' in PVZGW3, Roboto.<br/>
		/// Flags: none in PVZGW3, Roboto.<br/>
		/// </remarks>
		IList<IVolumeTag?> VolumeTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalSortingParticleTypes: 'ParticleTypeAsset[]' in PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IParticleTypeAsset?> GlobalSortingParticleTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
