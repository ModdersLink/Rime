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
	/// EmitterGraphEntityData, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IEmitterGraphEntityData :
		IEmitterChildEffectEntityData,
		IChildEffectEntityData
	{
		/// <summary>
		/// The type of EmitterGraphEntityData.EmitterGraphChildOverrides, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IEmitterGraphChildOverrideData&gt;: 'EmitterGraphChildOverrideData[]' from Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// IList&lt;IEmitterGraphChildOverridePipelineData&gt;: 'EmitterGraphChildOverridePipelineData[]' from Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union EmitterGraphChildOverridesUnion(IList<IEmitterGraphChildOverrideData>, IList<IEmitterGraphChildOverridePipelineData>);

		/// <summary>
		/// The type of EmitterGraphEntityData.EmitterGraphMeshEmitter, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEmitterExposedAssetInput: 'EmitterExposedAssetInput' from Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// IEmitterExposedMeshEmitterInput: 'EmitterExposedMeshEmitterInput' from Excalibur.<br/>
		/// </remarks>
		public union EmitterGraphMeshEmitterUnion(IEmitterExposedAssetInput, IEmitterExposedMeshEmitterInput);

		/// <summary>
		/// The type of EmitterGraphEntityData.EmitterGraphParams, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IGpuExposedParameterInput&gt;: 'GpuExposedParameterInput[]' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// IList&lt;IEmitterExposedInput&gt;: 'EmitterExposedInput[]' from Casablanca, Incom, Walrus.<br/>
		/// IList&lt;IGpuExposedInput&gt;: 'GpuExposedInput[]' from PVZGW3, Roboto.<br/>
		/// </remarks>
		public union EmitterGraphParamsUnion(IList<IGpuExposedParameterInput>, IList<IEmitterExposedInput>, IList<IGpuExposedInput>);

		/// <summary>
		/// The type of EmitterGraphEntityData.EmitterGraphVertexShaderTextures, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IGpuExposedTextureInput&gt;: 'GpuExposedTextureInput[]' from Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// IList&lt;IEmitterExposedTextureInput&gt;: 'EmitterExposedTextureInput[]' from Walrus.<br/>
		/// </remarks>
		public union EmitterGraphVertexShaderTexturesUnion(IList<IGpuExposedTextureInput>, IList<IEmitterExposedTextureInput>);

		/// <remarks>
		/// EmitterGraphOverrides: 'EmitterGraphOverrides' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, IsMaxSpawnDistanceOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsMinSpawnDistanceOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsBoundingBoxMaxSet: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false } in Beyond, Excalibur, FC25, Madden25, Talladega, { BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, Cinematic: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0, Cinematic: 0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, Cinematic: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, Cinematic: 0.0 }, EmitterMaxSpawnDistance: 0.0, SpawnOutsideViewRadius: 1.5, SkipSpawnOutsideView: false, IsSpawnRateOverrideSet: false, IsParticleMaxCountOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsEmitterLifeSpanOverrideSet: false, IsBoundingBoxMinOverrideSet: false, IsBoundingBoxMaxOverrideSet: false, IsEmitterMaxSpawnDistanceOverrideSet: false, IsSkipSpawnOutsideViewOverrideSet: false, IsSpawnOutsideViewRadiusOverrideSet: false } in Casablanca, { _field_0x911f7800: { x: -1.0, y: -1.0, z: -1.0 }, _field_0xbfad7fa3: { x: 1.0, y: 1.0, z: 1.0 }, SpawnRateModifiers: null, _field_0x65924efa: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0x00d6cc7c: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0xf82876c2: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0x188bb2fd: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, TimeScale: 1.0, _field_0xbb360c22: false, _field_0x03c1920f: false, _field_0xc4778c4c: false, _field_0xd0d1379d: false, _field_0xf726e1e7: false, _field_0x0d7ecfab: false, _field_0x1d9733cb: false, _field_0xc442732b: false, CastSunShadow: false, _field_0xc78e57e9: false, _field_0x1e92234e: false, _field_0x1c87d203: false, _field_0x710139fe: false } in Dingo, { BoundingBoxMin: { X: -1.0, Y: -1.0, Z: -1.0 }, BoundingBoxMax: { X: 1.0, Y: 1.0, Z: 1.0 }, SpawnRateModifiers: null, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, TimeScale: 1.0, IsMaxSpawnDistanceOverrideSet: false, SpawnRateModifierOverride: false, IsParticleMaxCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsCastSunShadowOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsInitialParticleCountOverrideSet: false, CastSunShadow: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false, _field_0x4d4dbfbf: false, IsMinSpawnDistanceOverrideSet: false } in Dingo_1.0.32.5, { BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, SpawnRateModifiers: null, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, SpawnRateModifierOverride: false, IsCastSunShadowOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false, CastSunShadow: false, IsMinSpawnDistanceOverrideSet: false, IsMaxSpawnDistanceOverrideSet: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false } in FC26, Madden26, { BoundingBoxMin: { X: -1.0, Y: -1.0, Z: -1.0 }, BoundingBoxMax: { X: 1.0, Y: 1.0, Z: 1.0 }, SpawnRateModifiers: null, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, CastSunShadow: false, IsMaxSpawnDistanceOverrideSet: false, IsSpawnRateOverrideSet: false, SpawnRateModifierOverride: false, IsMinSpawnDistanceOverrideSet: false, IsBoundingBoxMaxSet: false, IsCastSunShadowOverrideSet: false, IsParticleMaxCountOverrideSet: false, IsBoundingBoxMinSet: false, IsParticleLifeSpanOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsEmitterLifeSpanOverrideSet: false } in Glacier, { SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, IsSpawnRateOverrideSet: false, IsParticleMaxCountOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsEmitterLifeSpanOverrideSet: false } in Incom, { BoundingBoxMax: { X: 1.0, Y: 1.0, Z: 1.0 }, BoundingBoxMin: { X: -1.0, Y: -1.0, Z: -1.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, IsMaxSpawnDistanceOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsMinSpawnDistanceOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsBoundingBoxMaxSet: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false } in Kingston, { BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, IsMaxSpawnDistanceOverrideSet: false, IsParticleMaxCountOverrideSet: false, IsBoundingBoxMinSet: false, IsMinSpawnDistanceOverrideSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false, IsSpawnRateOverrideSet: false, IsInitialParticleCountOverrideSet: false } in Morrison, { BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, IsParticleLifeSpanOverrideSet: false, IsSpawnRateOverrideSet: false, IsBoundingBoxMinSet: false, IsParticleMaxCountOverrideSet: false, IsEmitterLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false } in PVZGW3, { BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, IsBoundingBoxMaxSet: false, IsBoundingBoxMinSet: false, IsSpawnRateOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false, IsEmitterLifeSpanOverrideSet: false } in Roboto, { BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, Cinematic: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0, Cinematic: 0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, Cinematic: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, Cinematic: 0.0 }, EmitterMinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, Cinematic: 0.0 }, EmitterMaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, Cinematic: 0.0 }, SpawnOutsideViewRadius: 1.5, IsSpawnRateOverrideSet: false, IsParticleMaxCountOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsEmitterLifeSpanOverrideSet: false, IsBoundingBoxMinSet: false, IsBoundingBoxMaxSet: false, IsEmitterMinSpawnDistanceOverrideSet: false, IsEmitterMaxSpawnDistanceOverrideSet: false, IsSpawnOutsideViewRadiusOverrideSet: false } in Walrus.<br/>
		/// </remarks>
		IEmitterGraphOverrides EmitterGraphOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphSurfaceShader: 'EmitterExposedSurfaceShader' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { SurfaceShaderData: { ConditionalParameters: null, Shader: null, TextureParameters: null, VectorParameters: null, SurfaceShaderName: "", BoolParameters: null, VectorArrayParameters: null } } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { SurfaceShaderData: { VectorParameters: null, TextureParameters: null, BoolParameters: null, SurfaceShaderName: "", Shader: null, VectorArrayParameters: null, ConditionalParameters: null } } in Dingo, { SurfaceShaderData: { BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, Shader: null, TextureParameters: null, SurfaceShaderName: "", ConditionalParameters: null } } in Dingo_1.0.32.5, { SurfaceShaderData: { Shader: null, ConditionalParameters: null, BoolParameters: null, TextureParameters: null, VectorArrayParameters: null, SurfaceShaderName: "", VectorParameters: null } } in Glacier, { SurfaceShaderData: { TextureParameters: null, VectorParameters: null, ConditionalParameters: null, BoolParameters: null, SurfaceShaderName: "", VectorArrayParameters: null, Shader: null } } in Morrison.<br/>
		/// </remarks>
		IEmitterExposedSurfaceShader EmitterGraphSurfaceShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphMesh: 'EmitterExposedMeshInput' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: { Mesh: null, ObjectVariationNameHash: 0, IsUsingOpaqueParticleLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingLitRootNode: false, IsUsingOpaqueLitRootNode: false } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { Mesh: null, ObjectVariationNameHash: 0, _field_0xfef548d8: false, _field_0x81a62927: false, _field_0x75988aa3: false, _field_0x299540d3: false } in Dingo, { Mesh: null, ObjectVariationNameHash: 0, IsUsingLitRootNode: false, IsUsingOpaqueLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingOpaqueParticleLitRootNode: false } in Dingo_1.0.32.5, { Mesh: null, ObjectVariationNameHash: 0, IsUsingOpaqueParticleLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingOpaqueLitRootNode: false, IsUsingLitRootNode: false } in Glacier, { Mesh: null, ObjectVariationNameHash: 0, IsUsingLitRootNode: false, IsUsingOpaqueParticleLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingOpaqueLitRootNode: false } in Morrison, { Mesh: null, ObjectVariationNameHash: 0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IEmitterExposedMeshInput EmitterGraphMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphComputeShaderTextures: 'GpuExposedTextureInput[]' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> EmitterGraphComputeShaderTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraph: 'EmitterGraphBaseAsset' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IEmitterGraphBaseAsset? EmitterGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyIdLookupTable: 'PropertyIdLookup[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IPropertyIdLookup> PropertyIdLookupTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphEffectEvent: 'EmitterExposedAssetInput' in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { AssetInput: null } in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IEmitterExposedAssetInput EmitterGraphEffectEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphChildOverrides: 'EmitterGraphChildOverrideData[]' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, 'EmitterGraphChildOverridePipelineData[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		EmitterGraphChildOverridesUnion EmitterGraphChildOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphMeshEmitter: 'EmitterExposedAssetInput' in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, 'EmitterExposedMeshEmitterInput' in Excalibur.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { AssetInput: null } in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, { MeshEmitterAsset: null } in Excalibur.<br/>
		/// </remarks>
		EmitterGraphMeshEmitterUnion EmitterGraphMeshEmitter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphParams: 'GpuExposedParameterInput[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, 'EmitterExposedInput[]' in Casablanca, Incom, Walrus, 'GpuExposedInput[]' in PVZGW3, Roboto.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		EmitterGraphParamsUnion EmitterGraphParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphVertexShaderTextures: 'GpuExposedTextureInput[]' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'EmitterExposedTextureInput[]' in Walrus.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		EmitterGraphVertexShaderTexturesUnion EmitterGraphVertexShaderTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe6305370: 'EmitterExposedAssetInput' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetInput: null } in Dingo.<br/>
		/// </remarks>
		IEmitterExposedAssetInput _field_0xe6305370
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x844fa921: 'EmitterExposedAssetInput' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetInput: null } in Dingo.<br/>
		/// </remarks>
		IEmitterExposedAssetInput _field_0x844fa921
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x745f6c25: 'GpuExposedTextureInput[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> _field_0x745f6c25
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbcdf112b: 'EmitterExposedAssetInput' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetInput: null } in Dingo.<br/>
		/// </remarks>
		IEmitterExposedAssetInput _field_0xbcdf112b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x03bea511: 'EmitterChildEffectEntityData[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IEmitterChildEffectEntityData?> _field_0x03bea511
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x238ee21c: 'EmitterChildEffectEntityData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IEmitterChildEffectEntityData? _field_0x238ee21c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalSortingTextures: 'AtlasTextureShaderOverride[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IAtlasTextureShaderOverride> GlobalSortingTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionShaderInstanceKeys: 'UInt64[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ulong> ExpressionShaderInstanceKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x59f11828: 'EmitterExposedAssetInput' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetInput: null } in Dingo.<br/>
		/// </remarks>
		IEmitterExposedAssetInput _field_0x59f11828
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc6a4755d: 'GpuExposedTextureInput[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> _field_0xc6a4755d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphGlobalSortingParameterOverrides: 'EmitterGraphSerializedParameterValue[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IEmitterGraphSerializedParameterValue> EmitterGraphGlobalSortingParameterOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNearbyInstanceCountTagIndex: 'Int32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		int MaxNearbyInstanceCountTagIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideNearbyInstanceCountTagValues: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool OverrideNearbyInstanceCountTagValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x24553d1b: 'EmitterChildEffectEntityData[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IEmitterChildEffectEntityData?> _field_0x24553d1b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphLegacyAudioEvent: 'EmitterExposedAssetInput' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { AssetInput: null } in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IEmitterExposedAssetInput EmitterGraphLegacyAudioEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphAudioEvent: 'EmitterExposedAssetInput' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { AssetInput: null } in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IEmitterExposedAssetInput EmitterGraphAudioEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4ffdbcc1: 'EmitterChildEffectEntityData' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEmitterChildEffectEntityData? _field_0x4ffdbcc1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Emitter: 'EmitterGraphData' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IEmitterGraphData? Emitter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProbability: 'QualityScalableFloat' in Genesis.<br/>
		/// Flags: Blittable in Genesis.<br/>
		/// Default: { Low: 1.0, Medium: 1.0, High: 1.0, Ultra: 1.0 } in Genesis.<br/>
		/// </remarks>
		new IQualityScalableFloat SpawnProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartDelayRandomness: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0.0 in Genesis.<br/>
		/// </remarks>
		float StartDelayRandomness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepeatCount: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 1 in Genesis.<br/>
		/// </remarks>
		uint RepeatCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawOrderSlot: 'UInt8' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 128 in Genesis.<br/>
		/// </remarks>
		new byte DrawOrderSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlayerOnly: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		new bool LocalPlayerOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
