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
	/// ComputeShaderData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IComputeShaderData
	{
		/// <remarks>
		/// ShaderResources: 'ComputeShaderResources' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: { RwResourceMap: null, BufferMap: null, ConstantMap: null, TextureMap: null, SamplerMap: null, ConstantBufferSize: 0 } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { _field_0x9b2ec8b1: null, TextureMap: null, _field_0xba3b9907: null, _field_0xdce93279: null, _field_0xbaa6a7e5: null, ConstantBufferSize: 0 } in Dingo, { ConstantMap: null, SamplerMap: null, BufferMap: null, TextureMap: null, RwResourceMap: null, ConstantBufferSize: 0 } in Dingo_1.0.32.5, { RwResourceMap: null, BufferMap: null, SamplerMap: null, TextureMap: null, ConstantMap: null, ConstantBufferSize: 0 } in Glacier, { ConstantMap: null, RwResourceMap: null, BufferMap: null, TextureMap: null, SamplerMap: null, ConstantBufferSize: 0 } in Morrison, { TextureMap: null, SamplerMap: null, ConstantMap: null, BufferMap: null, RwResourceMap: null, ConstantBufferSize: 0 } in PVZGW3, { SamplerMap: null, TextureMap: null, RwResourceMap: null, ConstantMap: null, BufferMap: null, ConstantBufferSize: 0 } in Roboto.<br/>
		/// </remarks>
		IComputeShaderResources ShaderResources
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderCodeDigests: 'ComputeShaderCodePathDigest[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IComputeShaderCodePathDigest> ShaderCodeDigests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompiledComputeShader: 'UInt8[]' in PVZGW3, Roboto.<br/>
		/// Flags: none in PVZGW3, Roboto.<br/>
		/// </remarks>
		IList<byte> CompiledComputeShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeTextures: 'ComputeShaderRuntimeTexture[]' in PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IComputeShaderRuntimeTexture> RuntimeTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeSamplers: 'ComputeShaderRuntimeSampler[]' in PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IComputeShaderRuntimeSampler> RuntimeSamplers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
