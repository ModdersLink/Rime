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
	/// ParticipatingMediaVolumeEntityData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IParticipatingMediaVolumeEntityData :
		ISpatialEntityData
	{
		/// <summary>
		/// The type of ParticipatingMediaVolumeEntityData.PmGraphParams, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IGpuExposedParameterInput&gt;: 'GpuExposedParameterInput[]' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// IList&lt;IGpuExposedInput&gt;: 'GpuExposedInput[]' from PVZGW3, Roboto.<br/>
		/// </remarks>
		public union PmGraphParamsUnion(IList<IGpuExposedParameterInput>, IList<IGpuExposedInput>);

		/// <summary>
		/// The type of ParticipatingMediaVolumeEntityData.ObjectLayers, which differs between games.
		/// </summary>
		/// <remarks>
		/// ushort: 'UInt16' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// byte: 'UInt8' from Roboto.<br/>
		/// </remarks>
		public union ObjectLayersUnion(ushort, byte);

		/// <remarks>
		/// ParticipatingMedia: 'ParticipatingMedia' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { Emissive: { x: 0.0, y: 0.0, z: 0.0 }, Scattering: { x: 0.0, y: 0.0, z: 0.0 }, Albedo: { x: 0.0, y: 0.0, z: 0.0 }, BackgroundOcclusionScale: 1.0, SpecificationMode: 0, Exctinction: 0.0, Phase: 0.0, Absorption: 0.0 } in Beyond, Excalibur, FC25, FC26, Madden25, Talladega, { Scattering: { x: 0.0, y: 0.0, z: 0.0 }, Albedo: { x: 0.0, y: 0.0, z: 0.0 }, Emissive: { x: 0.0, y: 0.0, z: 0.0 }, BackgroundOcclusionScale: 1.0, Exctinction: 0.0, Absorption: 0.0, SpecificationMode: 0, Phase: 0.0 } in Dingo, { Emissive: { X: 0.0, Y: 0.0, Z: 0.0 }, Albedo: { X: 0.0, Y: 0.0, Z: 0.0 }, Scattering: { X: 0.0, Y: 0.0, Z: 0.0 }, Exctinction: 0.0, SpecificationMode: 0, Phase: 0.0, Absorption: 0.0, BackgroundOcclusionScale: 1.0 } in Dingo_1.0.32.5, { Albedo: { X: 0.0, Y: 0.0, Z: 0.0 }, Scattering: { X: 0.0, Y: 0.0, Z: 0.0 }, Emissive: { X: 0.0, Y: 0.0, Z: 0.0 }, BackgroundOcclusionScale: 1.0, SpecificationMode: 0, Phase: 0.0, Absorption: 0.0, Exctinction: 0.0 } in Glacier, { Emissive: { X: 0.0, Y: 0.0, Z: 0.0 }, Scattering: { X: 0.0, Y: 0.0, Z: 0.0 }, Albedo: { X: 0.0, Y: 0.0, Z: 0.0 }, BackgroundOcclusionScale: 1.0, SpecificationMode: 0, Exctinction: 0.0, Phase: 0.0, Absorption: 0.0 } in Kingston, { Scattering: { x: 0.0, y: 0.0, z: 0.0 }, Emissive: { x: 0.0, y: 0.0, z: 0.0 }, Albedo: { x: 0.0, y: 0.0, z: 0.0 }, BackgroundOcclusionScale: 1.0, Phase: 0.0, Exctinction: 0.0, Absorption: 0.0, SpecificationMode: 0 } in Morrison, { Scattering: { x: 0.0, y: 0.0, z: 0.0 }, Emissive: { x: 0.0, y: 0.0, z: 0.0 }, Albedo: { x: 0.0, y: 0.0, z: 0.0 }, Absorption: 0.0, Exctinction: 0.0, SpecificationMode: 0, BackgroundOcclusionScale: 1.0, Phase: 0.0 } in PVZGW3, { Scattering: { x: 0.0, y: 0.0, z: 0.0 }, Albedo: { x: 0.0, y: 0.0, z: 0.0 }, Emissive: { x: 0.0, y: 0.0, z: 0.0 }, Absorption: 0.0, Phase: 0.0, Exctinction: 0.0, BackgroundOcclusionScale: 1.0, SpecificationMode: 0 } in Roboto.<br/>
		/// </remarks>
		IParticipatingMedia ParticipatingMedia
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
		/// DensityTexture: 'TextureBaseAsset' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		ITextureBaseAsset? DensityTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParticipatingMediaGraph: 'ParticipatingMediaGraph' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IParticipatingMediaGraph? ParticipatingMediaGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PmGraphExposedParameterInputs: 'GpuExposedParameterInput[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IGpuExposedParameterInput> PmGraphExposedParameterInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PmGraphExposedTextures: 'GpuExposedTextureInput[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> PmGraphExposedTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeFadeType: 'ParticipatingMediaEdgeFadeType' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		ParticipatingMediaEdgeFadeType EdgeFadeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmbientLightingScale: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float AmbientLightingScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectLayers: 'UInt16' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, 'UInt8' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		ObjectLayersUnion ObjectLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAsGlobalVolume: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool UseAsGlobalVolume
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blocks: 'ParamDbBlockHandle[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IParamDbBlockHandle> Blocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionShaderInstanceKey: 'UInt64' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ulong ExpressionShaderInstanceKey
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

		/// <remarks>
		/// CullingDistance: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		float CullingDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RtReflectionsEnable: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Morrison, true in Madden25.<br/>
		/// </remarks>
		bool RtReflectionsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa221d676: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xa221d676
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x23d9c89b: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x23d9c89b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeDeltaType: 'TimeDeltaType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		TimeDeltaType TimeDeltaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PmGraphExposedInputs: 'GpuExposedInput[]' in PVZGW3, Roboto.<br/>
		/// Flags: none in PVZGW3, Roboto.<br/>
		/// </remarks>
		IList<IGpuExposedInput> PmGraphExposedInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
