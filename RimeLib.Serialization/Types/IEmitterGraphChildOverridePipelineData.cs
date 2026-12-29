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
	/// EmitterGraphChildOverridePipelineData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IEmitterGraphChildOverridePipelineData
	{
		/// <remarks>
		/// ChildOverrides: 'EmitterGraphOverrides' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { _field_0x911f7800: { x: -1.0, y: -1.0, z: -1.0 }, _field_0xbfad7fa3: { x: 1.0, y: 1.0, z: 1.0 }, SpawnRateModifiers: null, _field_0x65924efa: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0x00d6cc7c: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0xf82876c2: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0x188bb2fd: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, TimeScale: 1.0, _field_0xbb360c22: false, _field_0x03c1920f: false, _field_0xc4778c4c: false, _field_0xd0d1379d: false, _field_0xf726e1e7: false, _field_0x0d7ecfab: false, _field_0x1d9733cb: false, _field_0xc442732b: false, CastSunShadow: false, _field_0xc78e57e9: false, _field_0x1e92234e: false, _field_0x1c87d203: false, _field_0x710139fe: false } in Dingo, { BoundingBoxMin: { X: -1.0, Y: -1.0, Z: -1.0 }, BoundingBoxMax: { X: 1.0, Y: 1.0, Z: 1.0 }, SpawnRateModifiers: null, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, TimeScale: 1.0, IsMaxSpawnDistanceOverrideSet: false, SpawnRateModifierOverride: false, IsParticleMaxCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsCastSunShadowOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsInitialParticleCountOverrideSet: false, CastSunShadow: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false, _field_0x4d4dbfbf: false, IsMinSpawnDistanceOverrideSet: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEmitterGraphOverrides ChildOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildSurfaceShader: 'EmitterExposedSurfaceShader' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { SurfaceShaderData: { VectorParameters: null, TextureParameters: null, BoolParameters: null, SurfaceShaderName: "", Shader: null, VectorArrayParameters: null, ConditionalParameters: null } } in Dingo, { SurfaceShaderData: { BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, Shader: null, TextureParameters: null, SurfaceShaderName: "", ConditionalParameters: null } } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEmitterExposedSurfaceShader ChildSurfaceShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildMesh: 'EmitterExposedMeshInput' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Mesh: null, ObjectVariationNameHash: 0, _field_0xfef548d8: false, _field_0x81a62927: false, _field_0x75988aa3: false, _field_0x299540d3: false } in Dingo, { Mesh: null, ObjectVariationNameHash: 0, IsUsingLitRootNode: false, IsUsingOpaqueLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingOpaqueParticleLitRootNode: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEmitterExposedMeshInput ChildMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildShaderExpression: 'EmitterGraphRasterShaderData' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEmitterGraphRasterShaderData? ChildShaderExpression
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
		/// ChildParams: 'GpuExposedParameterInput[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IGpuExposedParameterInput> ChildParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6eddd314: 'EmitterGraphSerializedParameterValue[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IEmitterGraphSerializedParameterValue> _field_0x6eddd314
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
		/// ChildEmitterGuid: 'Guid' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		Guid ChildEmitterGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildSortingParams: 'EmitterSortingParameters' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { DrawCameraOffset: 0.0, DrawOrderSlot: 128, OverrideDrawOrder: false } in Dingo, { DrawCameraOffset: 0.0, OverrideDrawOrder: false, DrawOrderSlot: 128 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEmitterSortingParameters ChildSortingParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildVertexShaderTextures: 'GpuExposedTextureInput[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> ChildVertexShaderTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildComputeShaderTextures: 'GpuExposedTextureInput[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> ChildComputeShaderTextures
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

		/// <remarks>
		/// _field_0xd4be1bfd: 'EmitterGraphSerializedParameterValue[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IEmitterGraphSerializedParameterValue> _field_0xd4be1bfd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
