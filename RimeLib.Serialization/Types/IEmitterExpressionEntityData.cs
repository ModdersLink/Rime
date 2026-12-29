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
	/// EmitterExpressionEntityData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IEmitterExpressionEntityData :
		IEmitterChildEffectEntityData
	{
		/// <remarks>
		/// EmitterGraphOverrides: 'EmitterGraphOverrides' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { _field_0x911f7800: { x: -1.0, y: -1.0, z: -1.0 }, _field_0xbfad7fa3: { x: 1.0, y: 1.0, z: 1.0 }, SpawnRateModifiers: null, _field_0x65924efa: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0x00d6cc7c: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0xf82876c2: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0x188bb2fd: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, TimeScale: 1.0, _field_0xbb360c22: false, _field_0x03c1920f: false, _field_0xc4778c4c: false, _field_0xd0d1379d: false, _field_0xf726e1e7: false, _field_0x0d7ecfab: false, _field_0x1d9733cb: false, _field_0xc442732b: false, CastSunShadow: false, _field_0xc78e57e9: false, _field_0x1e92234e: false, _field_0x1c87d203: false, _field_0x710139fe: false } in Dingo, { BoundingBoxMin: { X: -1.0, Y: -1.0, Z: -1.0 }, BoundingBoxMax: { X: 1.0, Y: 1.0, Z: 1.0 }, SpawnRateModifiers: null, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, TimeScale: 1.0, IsMaxSpawnDistanceOverrideSet: false, SpawnRateModifierOverride: false, IsParticleMaxCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsCastSunShadowOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsInitialParticleCountOverrideSet: false, CastSunShadow: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false, _field_0x4d4dbfbf: false, IsMinSpawnDistanceOverrideSet: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEmitterGraphOverrides EmitterGraphOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphMesh: 'EmitterExposedMeshInput' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { Mesh: null, ObjectVariationNameHash: 0, _field_0xfef548d8: false, _field_0x81a62927: false, _field_0x75988aa3: false, _field_0x299540d3: false } in Dingo.<br/>
		/// </remarks>
		IEmitterExposedMeshInput EmitterGraphMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphGlobalSortingParameterOverrides: 'EmitterGraphSerializedParameterValue[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IEmitterGraphSerializedParameterValue> EmitterGraphGlobalSortingParameterOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RasterShaderData: 'EmitterExpressionRasterShaderData' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEmitterExpressionRasterShaderData? RasterShaderData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionShaderInstanceKeys: 'UInt64[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<ulong> ExpressionShaderInstanceKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraph: 'EmitterGraphBaseAsset' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEmitterGraphBaseAsset? EmitterGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphChildOverrides: 'EmitterGraphChildOverridePipelineData[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IEmitterGraphChildOverridePipelineData> EmitterGraphChildOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x26a582db: 'EmitterChildEffectEntityData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IEmitterChildEffectEntityData? _field_0x26a582db
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6cfe584a: 'EmitterChildEffectEntityData[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IEmitterChildEffectEntityData?> _field_0x6cfe584a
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
		/// MaxNearbyInstanceCountTagIndex: 'Int32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		int MaxNearbyInstanceCountTagIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideNearbyInstanceCountTagValues: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool OverrideNearbyInstanceCountTagValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4c91c155: 'EmitterChildEffectEntityData[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IEmitterChildEffectEntityData?> _field_0x4c91c155
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x98255a8d: 'EmitterChildEffectEntityData' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEmitterChildEffectEntityData? _field_0x98255a8d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
