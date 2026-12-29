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
	/// EmitterGraphComponentState, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEmitterGraphComponentState
	{
		/// <summary>
		/// The type of EmitterGraphComponentState.EmitterGraphChildOverrides, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IEmitterGraphChildOverridePipelineData&gt;: 'EmitterGraphChildOverridePipelineData[]' from Dingo, Dingo_1.0.32.5.<br/>
		/// IList&lt;IEmitterGraphChildOverrideData&gt;: 'EmitterGraphChildOverrideData[]' from FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union EmitterGraphChildOverridesUnion(IList<IEmitterGraphChildOverridePipelineData>, IList<IEmitterGraphChildOverrideData>);

		/// <remarks>
		/// EmitterGraphOverrides: 'EmitterGraphOverrides' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable in FC25, Madden25.<br/>
		/// Default: { _field_0x911f7800: { x: -1.0, y: -1.0, z: -1.0 }, _field_0xbfad7fa3: { x: 1.0, y: 1.0, z: 1.0 }, SpawnRateModifiers: null, _field_0x65924efa: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0x00d6cc7c: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0xf82876c2: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0x188bb2fd: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, TimeScale: 1.0, _field_0xbb360c22: false, _field_0x03c1920f: false, _field_0xc4778c4c: false, _field_0xd0d1379d: false, _field_0xf726e1e7: false, _field_0x0d7ecfab: false, _field_0x1d9733cb: false, _field_0xc442732b: false, CastSunShadow: false, _field_0xc78e57e9: false, _field_0x1e92234e: false, _field_0x1c87d203: false, _field_0x710139fe: false } in Dingo, { BoundingBoxMin: { X: -1.0, Y: -1.0, Z: -1.0 }, BoundingBoxMax: { X: 1.0, Y: 1.0, Z: 1.0 }, SpawnRateModifiers: null, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, TimeScale: 1.0, IsMaxSpawnDistanceOverrideSet: false, SpawnRateModifierOverride: false, IsParticleMaxCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsCastSunShadowOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsInitialParticleCountOverrideSet: false, CastSunShadow: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false, _field_0x4d4dbfbf: false, IsMinSpawnDistanceOverrideSet: false } in Dingo_1.0.32.5, { BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, IsMaxSpawnDistanceOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsMinSpawnDistanceOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsBoundingBoxMaxSet: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false } in FC25, Madden25, { BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, SpawnRateModifiers: null, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, SpawnRateModifierOverride: false, IsCastSunShadowOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false, CastSunShadow: false, IsMinSpawnDistanceOverrideSet: false, IsMaxSpawnDistanceOverrideSet: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false } in FC26, { BoundingBoxMin: { X: -1.0, Y: -1.0, Z: -1.0 }, BoundingBoxMax: { X: 1.0, Y: 1.0, Z: 1.0 }, SpawnRateModifiers: null, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, CastSunShadow: false, IsMaxSpawnDistanceOverrideSet: false, IsSpawnRateOverrideSet: false, SpawnRateModifierOverride: false, IsMinSpawnDistanceOverrideSet: false, IsBoundingBoxMaxSet: false, IsCastSunShadowOverrideSet: false, IsParticleMaxCountOverrideSet: false, IsBoundingBoxMinSet: false, IsParticleLifeSpanOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsEmitterLifeSpanOverrideSet: false } in Glacier, { BoundingBoxMax: { x: 0.0, y: 0.0, z: 1.0 }, BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, SpawnRateModifiers: null, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, SpawnRateModifierOverride: false, IsCastSunShadowOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false, CastSunShadow: false, IsMinSpawnDistanceOverrideSet: false, IsMaxSpawnDistanceOverrideSet: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false } in Madden26.<br/>
		/// </remarks>
		IEmitterGraphOverrides EmitterGraphOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphSurfaceShader: 'EmitterExposedSurfaceShader' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { SurfaceShaderData: { VectorParameters: null, TextureParameters: null, BoolParameters: null, SurfaceShaderName: "", Shader: null, VectorArrayParameters: null, ConditionalParameters: null } } in Dingo, { SurfaceShaderData: { BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, Shader: null, TextureParameters: null, SurfaceShaderName: "", ConditionalParameters: null } } in Dingo_1.0.32.5, { SurfaceShaderData: { ConditionalParameters: null, Shader: null, TextureParameters: null, VectorParameters: null, SurfaceShaderName: "", BoolParameters: null, VectorArrayParameters: null } } in FC25, FC26, Madden25, Madden26, { SurfaceShaderData: { Shader: null, ConditionalParameters: null, BoolParameters: null, TextureParameters: null, VectorArrayParameters: null, SurfaceShaderName: "", VectorParameters: null } } in Glacier.<br/>
		/// </remarks>
		IEmitterExposedSurfaceShader EmitterGraphSurfaceShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphMesh: 'EmitterExposedMeshInput' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Mesh: null, ObjectVariationNameHash: 0, _field_0xfef548d8: false, _field_0x81a62927: false, _field_0x75988aa3: false, _field_0x299540d3: false } in Dingo, { Mesh: null, ObjectVariationNameHash: 0, IsUsingLitRootNode: false, IsUsingOpaqueLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingOpaqueParticleLitRootNode: false } in Dingo_1.0.32.5, { Mesh: null, ObjectVariationNameHash: 0, IsUsingOpaqueParticleLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingLitRootNode: false, IsUsingOpaqueLitRootNode: false } in FC25, FC26, Madden25, Madden26, { Mesh: null, ObjectVariationNameHash: 0, IsUsingOpaqueParticleLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingOpaqueLitRootNode: false, IsUsingLitRootNode: false } in Glacier.<br/>
		/// </remarks>
		IEmitterExposedMeshInput EmitterGraphMesh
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
		/// GlobalSortingTextures: 'AtlasTextureShaderOverride[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IAtlasTextureShaderOverride> GlobalSortingTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyIdLookupTable: 'PropertyIdLookup[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IPropertyIdLookup> PropertyIdLookupTable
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
		/// EmitterGraph: 'EmitterGraphBaseAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IEmitterGraphBaseAsset? EmitterGraph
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
		/// ExpressionShaderInstanceKeys: 'UInt64[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ulong> ExpressionShaderInstanceKeys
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
		/// EmitterGraphChildOverrides: 'EmitterGraphChildOverridePipelineData[]' in Dingo, Dingo_1.0.32.5, 'EmitterGraphChildOverrideData[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		EmitterGraphChildOverridesUnion EmitterGraphChildOverrides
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
		/// EmitterGraphParams: 'GpuExposedParameterInput[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IGpuExposedParameterInput> EmitterGraphParams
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
		/// EmitterGraphVertexShaderTextures: 'GpuExposedTextureInput[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> EmitterGraphVertexShaderTextures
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
		/// EmitterGraphEffectEvent: 'EmitterExposedAssetInput' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { AssetInput: null } in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IEmitterExposedAssetInput EmitterGraphEffectEvent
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
		/// EmitterGraphMeshEmitter: 'EmitterExposedAssetInput' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { AssetInput: null } in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IEmitterExposedAssetInput EmitterGraphMeshEmitter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphComputeShaderTextures: 'GpuExposedTextureInput[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> EmitterGraphComputeShaderTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
