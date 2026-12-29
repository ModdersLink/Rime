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
	/// ParticipatingMediaGraph, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IParticipatingMediaGraph :
		IAsset
	{
		/// <summary>
		/// The type of ParticipatingMediaGraph.PmGraphParams, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IGpuExposedParameterInput&gt;: 'GpuExposedParameterInput[]' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// IList&lt;IGpuExposedInput&gt;: 'GpuExposedInput[]' from PVZGW3, Roboto.<br/>
		/// </remarks>
		public union PmGraphParamsUnion(IList<IGpuExposedParameterInput>, IList<IGpuExposedInput>);

		/// <remarks>
		/// FroxelShader: 'ComputeShaderData' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: { ShaderResources: { RwResourceMap: null, BufferMap: null, ConstantMap: null, TextureMap: null, SamplerMap: null, ConstantBufferSize: 0 }, ShaderCodeDigests: null } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, { ShaderResources: { ConstantMap: null, SamplerMap: null, BufferMap: null, TextureMap: null, RwResourceMap: null, ConstantBufferSize: 0 }, ShaderCodeDigests: null } in Dingo_1.0.32.5, { ShaderResources: { RwResourceMap: null, BufferMap: null, SamplerMap: null, TextureMap: null, ConstantMap: null, ConstantBufferSize: 0 }, ShaderCodeDigests: null } in Glacier, { ShaderResources: { ConstantMap: null, RwResourceMap: null, BufferMap: null, TextureMap: null, SamplerMap: null, ConstantBufferSize: 0 }, ShaderCodeDigests: null } in Morrison, { ShaderResources: { TextureMap: null, SamplerMap: null, ConstantMap: null, BufferMap: null, RwResourceMap: null, ConstantBufferSize: 0 }, CompiledComputeShader: null, RuntimeTextures: null, RuntimeSamplers: null } in PVZGW3, { ShaderResources: { SamplerMap: null, TextureMap: null, RwResourceMap: null, ConstantMap: null, BufferMap: null, ConstantBufferSize: 0 }, RuntimeSamplers: null, RuntimeTextures: null, CompiledComputeShader: null } in Roboto, { ShaderResources: { RwResourceMap: null, BufferMap: null, ConstantMap: null, TextureMap: null, SamplerMap: null, ConstantBufferSize: 0 }, RuntimeSamplers: null, ShaderCodeDigests: null, RuntimeTextures: null } in Talladega.<br/>
		/// </remarks>
		IComputeShaderData FroxelShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtinctionVoxelShader: 'ComputeShaderData' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: { ShaderResources: { RwResourceMap: null, BufferMap: null, ConstantMap: null, TextureMap: null, SamplerMap: null, ConstantBufferSize: 0 }, ShaderCodeDigests: null } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, { ShaderResources: { ConstantMap: null, SamplerMap: null, BufferMap: null, TextureMap: null, RwResourceMap: null, ConstantBufferSize: 0 }, ShaderCodeDigests: null } in Dingo_1.0.32.5, { ShaderResources: { RwResourceMap: null, BufferMap: null, SamplerMap: null, TextureMap: null, ConstantMap: null, ConstantBufferSize: 0 }, ShaderCodeDigests: null } in Glacier, { ShaderResources: { ConstantMap: null, RwResourceMap: null, BufferMap: null, TextureMap: null, SamplerMap: null, ConstantBufferSize: 0 }, ShaderCodeDigests: null } in Morrison, { ShaderResources: { TextureMap: null, SamplerMap: null, ConstantMap: null, BufferMap: null, RwResourceMap: null, ConstantBufferSize: 0 }, CompiledComputeShader: null, RuntimeTextures: null, RuntimeSamplers: null } in PVZGW3, { ShaderResources: { SamplerMap: null, TextureMap: null, RwResourceMap: null, ConstantMap: null, BufferMap: null, ConstantBufferSize: 0 }, RuntimeSamplers: null, RuntimeTextures: null, CompiledComputeShader: null } in Roboto, { ShaderResources: { RwResourceMap: null, BufferMap: null, ConstantMap: null, TextureMap: null, SamplerMap: null, ConstantBufferSize: 0 }, RuntimeSamplers: null, ShaderCodeDigests: null, RuntimeTextures: null } in Talladega.<br/>
		/// </remarks>
		IComputeShaderData ExtinctionVoxelShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FroxelTextures: 'ComputeShaderTextureData' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { RuntimeTextures: null, RuntimeSamplers: null } in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Kingston, Madden25, { RuntimeSamplers: null, RuntimeTextures: null } in Glacier, Morrison.<br/>
		/// </remarks>
		IComputeShaderTextureData FroxelTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtinctionVoxelTextures: 'ComputeShaderTextureData' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { RuntimeTextures: null, RuntimeSamplers: null } in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Kingston, Madden25, { RuntimeSamplers: null, RuntimeTextures: null } in Glacier, Morrison.<br/>
		/// </remarks>
		IComputeShaderTextureData ExtinctionVoxelTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyIdLookupTable: 'PropertyIdLookup[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IPropertyIdLookup> PropertyIdLookupTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphData: 'ExpressionNodeGraphData' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IExpressionNodeGraphData? GraphData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PmGraphEffectParams: 'EffectParameter[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IEffectParameter?> PmGraphEffectParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PmGraphParams: 'GpuExposedParameterInput[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, 'GpuExposedInput[]' in PVZGW3, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		PmGraphParamsUnion PmGraphParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphSampleExclusionVolumes: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool GraphSampleExclusionVolumes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4cc607a5: 'ComputeShaderData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { ShaderResources: { _field_0x9b2ec8b1: null, TextureMap: null, _field_0xba3b9907: null, _field_0xdce93279: null, _field_0xbaa6a7e5: null, ConstantBufferSize: 0 }, ShaderCodeDigests: null } in Dingo.<br/>
		/// </remarks>
		IComputeShaderData _field_0x4cc607a5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd7058b0a: 'ComputeShaderData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { ShaderResources: { _field_0x9b2ec8b1: null, TextureMap: null, _field_0xba3b9907: null, _field_0xdce93279: null, _field_0xbaa6a7e5: null, ConstantBufferSize: 0 }, ShaderCodeDigests: null } in Dingo.<br/>
		/// </remarks>
		IComputeShaderData _field_0xd7058b0a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x409042b4: 'ComputeShaderTextureData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { RuntimeTextures: null, RuntimeSamplers: null } in Dingo.<br/>
		/// </remarks>
		IComputeShaderTextureData _field_0x409042b4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5fc62d97: 'ComputeShaderTextureData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { RuntimeTextures: null, RuntimeSamplers: null } in Dingo.<br/>
		/// </remarks>
		IComputeShaderTextureData _field_0x5fc62d97
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x08036690: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x08036690
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
