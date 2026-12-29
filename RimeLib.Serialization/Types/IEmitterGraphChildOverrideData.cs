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
	/// EmitterGraphChildOverrideData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IEmitterGraphChildOverrideData
	{
		/// <remarks>
		/// ChildOverrides: 'EmitterGraphOverrides' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, IsMaxSpawnDistanceOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsMinSpawnDistanceOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsBoundingBoxMaxSet: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false } in Beyond, Excalibur, FC25, Madden25, { _field_0x911f7800: { x: -1.0, y: -1.0, z: -1.0 }, _field_0xbfad7fa3: { x: 1.0, y: 1.0, z: 1.0 }, SpawnRateModifiers: null, _field_0x65924efa: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0x00d6cc7c: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0xf82876c2: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0x188bb2fd: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, TimeScale: 1.0, _field_0xbb360c22: false, _field_0x03c1920f: false, _field_0xc4778c4c: false, _field_0xd0d1379d: false, _field_0xf726e1e7: false, _field_0x0d7ecfab: false, _field_0x1d9733cb: false, _field_0xc442732b: false, CastSunShadow: false, _field_0xc78e57e9: false, _field_0x1e92234e: false, _field_0x1c87d203: false, _field_0x710139fe: false } in Dingo, { BoundingBoxMin: { X: -1.0, Y: -1.0, Z: -1.0 }, BoundingBoxMax: { X: 1.0, Y: 1.0, Z: 1.0 }, SpawnRateModifiers: null, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, TimeScale: 1.0, IsMaxSpawnDistanceOverrideSet: false, SpawnRateModifierOverride: false, IsParticleMaxCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsCastSunShadowOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsInitialParticleCountOverrideSet: false, CastSunShadow: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false, _field_0x4d4dbfbf: false, IsMinSpawnDistanceOverrideSet: false } in Dingo_1.0.32.5, { BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, SpawnRateModifiers: null, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, SpawnRateModifierOverride: false, IsCastSunShadowOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false, CastSunShadow: false, IsMinSpawnDistanceOverrideSet: false, IsMaxSpawnDistanceOverrideSet: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false } in FC26, Madden26, { BoundingBoxMin: { X: -1.0, Y: -1.0, Z: -1.0 }, BoundingBoxMax: { X: 1.0, Y: 1.0, Z: 1.0 }, SpawnRateModifiers: null, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, CastSunShadow: false, IsMaxSpawnDistanceOverrideSet: false, IsSpawnRateOverrideSet: false, SpawnRateModifierOverride: false, IsMinSpawnDistanceOverrideSet: false, IsBoundingBoxMaxSet: false, IsCastSunShadowOverrideSet: false, IsParticleMaxCountOverrideSet: false, IsBoundingBoxMinSet: false, IsParticleLifeSpanOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsEmitterLifeSpanOverrideSet: false } in Glacier, { BoundingBoxMax: { X: 1.0, Y: 1.0, Z: 1.0 }, BoundingBoxMin: { X: -1.0, Y: -1.0, Z: -1.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, IsMaxSpawnDistanceOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsMinSpawnDistanceOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsBoundingBoxMaxSet: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false } in Kingston, { BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, IsMaxSpawnDistanceOverrideSet: false, IsParticleMaxCountOverrideSet: false, IsBoundingBoxMinSet: false, IsMinSpawnDistanceOverrideSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false, IsSpawnRateOverrideSet: false, IsInitialParticleCountOverrideSet: false } in Morrison.<br/>
		/// </remarks>
		IEmitterGraphOverrides ChildOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildSurfaceShader: 'EmitterExposedSurfaceShader' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { SurfaceShaderData: { ConditionalParameters: null, Shader: null, TextureParameters: null, VectorParameters: null, SurfaceShaderName: "", BoolParameters: null, VectorArrayParameters: null } } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, { SurfaceShaderData: { VectorParameters: null, TextureParameters: null, BoolParameters: null, SurfaceShaderName: "", Shader: null, VectorArrayParameters: null, ConditionalParameters: null } } in Dingo, { SurfaceShaderData: { BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, Shader: null, TextureParameters: null, SurfaceShaderName: "", ConditionalParameters: null } } in Dingo_1.0.32.5, { SurfaceShaderData: { Shader: null, ConditionalParameters: null, BoolParameters: null, TextureParameters: null, VectorArrayParameters: null, SurfaceShaderName: "", VectorParameters: null } } in Glacier, { SurfaceShaderData: { TextureParameters: null, VectorParameters: null, ConditionalParameters: null, BoolParameters: null, SurfaceShaderName: "", VectorArrayParameters: null, Shader: null } } in Morrison.<br/>
		/// </remarks>
		IEmitterExposedSurfaceShader ChildSurfaceShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildMesh: 'EmitterExposedMeshInput' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { Mesh: null, ObjectVariationNameHash: 0, IsUsingOpaqueParticleLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingLitRootNode: false, IsUsingOpaqueLitRootNode: false } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, { Mesh: null, ObjectVariationNameHash: 0, _field_0xfef548d8: false, _field_0x81a62927: false, _field_0x75988aa3: false, _field_0x299540d3: false } in Dingo, { Mesh: null, ObjectVariationNameHash: 0, IsUsingLitRootNode: false, IsUsingOpaqueLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingOpaqueParticleLitRootNode: false } in Dingo_1.0.32.5, { Mesh: null, ObjectVariationNameHash: 0, IsUsingOpaqueParticleLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingOpaqueLitRootNode: false, IsUsingLitRootNode: false } in Glacier, { Mesh: null, ObjectVariationNameHash: 0, IsUsingLitRootNode: false, IsUsingOpaqueParticleLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingOpaqueLitRootNode: false } in Morrison.<br/>
		/// </remarks>
		IEmitterExposedMeshInput ChildMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildVertexShaderTextures: 'GpuExposedTextureInput[]' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> ChildVertexShaderTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildParams: 'GpuExposedParameterInput[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IGpuExposedParameterInput> ChildParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildComputeShaderTextures: 'GpuExposedTextureInput[]' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> ChildComputeShaderTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildSortingParams: 'EmitterSortingParameters' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { DrawCameraOffset: 0.0, DrawOrderSlot: 128, OverrideDrawOrder: false } in Beyond, Dingo, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, { DrawCameraOffset: 0.0, OverrideDrawOrder: false, DrawOrderSlot: 128 } in Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		IEmitterSortingParameters ChildSortingParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa7453465: 'GpuExposedTextureInput[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> _field_0xa7453465
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x046b703a: 'UInt64[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<ulong> _field_0x046b703a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x26353d25: 'GpuExposedTextureInput[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> _field_0x26353d25
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalSortingTextures: 'AtlasTextureShaderOverride[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IAtlasTextureShaderOverride> GlobalSortingTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildEmitterGuid: 'Guid' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		Guid ChildEmitterGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalSortingParamOverrides: 'ParamDbBlockHandle' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IParamDbBlockHandle GlobalSortingParamOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xde352a74: 'UInt64[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<ulong> _field_0xde352a74
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
