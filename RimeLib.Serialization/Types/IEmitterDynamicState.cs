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
	/// EmitterDynamicState, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IEmitterDynamicState
	{
		/// <summary>
		/// The type of EmitterDynamicState.EmitterExposedMeshEmitterInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEmitterExposedAssetInput: 'EmitterExposedAssetInput' from Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// IEmitterExposedMeshEmitterInput: 'EmitterExposedMeshEmitterInput' from Excalibur.<br/>
		/// </remarks>
		public union EmitterExposedMeshEmitterInputUnion(IEmitterExposedAssetInput, IEmitterExposedMeshEmitterInput);

		/// <summary>
		/// The type of EmitterDynamicState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// ushort: 'UInt16' from Incom, Walrus.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(uint, ushort);

		/// <summary>
		/// The type of EmitterDynamicState.EmitterExposedInputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IEmitterExposedInput&gt;: 'EmitterExposedInput[]' from Incom, Walrus.<br/>
		/// IList&lt;IGpuExposedInput&gt;: 'GpuExposedInput[]' from PVZGW3, Roboto.<br/>
		/// </remarks>
		public union EmitterExposedInputsUnion(IList<IEmitterExposedInput>, IList<IGpuExposedInput>);

		/// <remarks>
		/// EmitterGraphOverrides: 'EmitterGraphOverrides' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { BoundingBoxMax: { x: 0.0, y: 0.0, z: 1.0 }, BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, IsMaxSpawnDistanceOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsMinSpawnDistanceOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsBoundingBoxMaxSet: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false } in Beyond, Talladega, { _field_0x911f7800: { x: -1.0, y: -1.0, z: -1.0 }, _field_0xbfad7fa3: { x: 1.0, y: 1.0, z: 1.0 }, SpawnRateModifiers: null, _field_0x65924efa: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0x00d6cc7c: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0xf82876c2: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, _field_0x188bb2fd: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, TimeScale: 1.0, _field_0xbb360c22: false, _field_0x03c1920f: false, _field_0xc4778c4c: false, _field_0xd0d1379d: false, _field_0xf726e1e7: false, _field_0x0d7ecfab: false, _field_0x1d9733cb: false, _field_0xc442732b: false, CastSunShadow: false, _field_0xc78e57e9: false, _field_0x1e92234e: false, _field_0x1c87d203: false, _field_0x710139fe: false } in Dingo, { BoundingBoxMin: { X: -1.0, Y: -1.0, Z: -1.0 }, BoundingBoxMax: { X: 1.0, Y: 1.0, Z: 1.0 }, SpawnRateModifiers: null, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, TimeScale: 1.0, IsMaxSpawnDistanceOverrideSet: false, SpawnRateModifierOverride: false, IsParticleMaxCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsCastSunShadowOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsInitialParticleCountOverrideSet: false, CastSunShadow: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false, _field_0x4d4dbfbf: false, IsMinSpawnDistanceOverrideSet: false } in Dingo_1.0.32.5, { BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, IsMaxSpawnDistanceOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsMinSpawnDistanceOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsBoundingBoxMaxSet: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false } in Excalibur, FC25, Madden25, { BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, SpawnRateModifiers: null, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, SpawnRateModifierOverride: false, IsCastSunShadowOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false, CastSunShadow: false, IsMinSpawnDistanceOverrideSet: false, IsMaxSpawnDistanceOverrideSet: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false } in FC26, Madden26, { BoundingBoxMin: { X: -1.0, Y: -1.0, Z: -1.0 }, BoundingBoxMax: { X: 1.0, Y: 1.0, Z: 1.0 }, SpawnRateModifiers: null, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, CastSunShadow: false, IsMaxSpawnDistanceOverrideSet: false, IsSpawnRateOverrideSet: false, SpawnRateModifierOverride: false, IsMinSpawnDistanceOverrideSet: false, IsBoundingBoxMaxSet: false, IsCastSunShadowOverrideSet: false, IsParticleMaxCountOverrideSet: false, IsBoundingBoxMinSet: false, IsParticleLifeSpanOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsEmitterLifeSpanOverrideSet: false } in Glacier, { SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, IsSpawnRateOverrideSet: false, IsParticleMaxCountOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsEmitterLifeSpanOverrideSet: false } in Incom, { BoundingBoxMax: { X: 1.0, Y: 1.0, Z: 1.0 }, BoundingBoxMin: { X: -1.0, Y: -1.0, Z: -1.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, IsMaxSpawnDistanceOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsMinSpawnDistanceOverrideSet: false, IsInitialParticleCountOverrideSet: false, IsSpawnRateOverrideSet: false, IsBoundingBoxMaxSet: false, IsBoundingBoxMinSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false } in Kingston, { BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, MaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, InitialParticleCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, MinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, IsMaxSpawnDistanceOverrideSet: false, IsParticleMaxCountOverrideSet: false, IsBoundingBoxMinSet: false, IsMinSpawnDistanceOverrideSet: false, IsEmitterLifeSpanOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false, IsSpawnRateOverrideSet: false, IsInitialParticleCountOverrideSet: false } in Morrison, { BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, IsParticleLifeSpanOverrideSet: false, IsSpawnRateOverrideSet: false, IsBoundingBoxMinSet: false, IsParticleMaxCountOverrideSet: false, IsEmitterLifeSpanOverrideSet: false, IsBoundingBoxMaxSet: false } in PVZGW3, { BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 }, IsBoundingBoxMaxSet: false, IsBoundingBoxMinSet: false, IsSpawnRateOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsParticleMaxCountOverrideSet: false, IsEmitterLifeSpanOverrideSet: false } in Roboto, { BoundingBoxMin: { x: -1.0, y: -1.0, z: -1.0 }, BoundingBoxMax: { x: 1.0, y: 1.0, z: 1.0 }, SpawnRate: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, Cinematic: 0.0 }, ParticleMaxCount: { Low: 0, Medium: 0, High: 0, Ultra: 0, Cinematic: 0 }, ParticleLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, Cinematic: 0.0 }, EmitterLifeSpan: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, Cinematic: 0.0 }, EmitterMinSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, Cinematic: 0.0 }, EmitterMaxSpawnDistance: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, Cinematic: 0.0 }, SpawnOutsideViewRadius: 1.5, IsSpawnRateOverrideSet: false, IsParticleMaxCountOverrideSet: false, IsParticleLifeSpanOverrideSet: false, IsEmitterLifeSpanOverrideSet: false, IsBoundingBoxMinSet: false, IsBoundingBoxMaxSet: false, IsEmitterMinSpawnDistanceOverrideSet: false, IsEmitterMaxSpawnDistanceOverrideSet: false, IsSpawnOutsideViewRadiusOverrideSet: false } in Walrus.<br/>
		/// </remarks>
		IEmitterGraphOverrides EmitterGraphOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SplitPlanePos: 'Vec3' in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, { X: 0.0, Y: 0.0, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 SplitPlanePos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourcePt: 'Vec3' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 SourcePt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPt: 'Vec3' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 TargetPt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectPosition: 'Vec3' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 EffectPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OtherPt: 'Vec3' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC25, FC26, Incom, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 OtherPt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightProbeSampleOffset: 'Vec3' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 LightProbeSampleOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterExposedSurfaceShader: 'EmitterExposedSurfaceShader' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: { SurfaceShaderData: { ConditionalParameters: null, Shader: null, TextureParameters: null, VectorParameters: null, SurfaceShaderName: "", BoolParameters: null, VectorArrayParameters: null } } in Beyond, Excalibur, Kingston, Talladega, { SurfaceShaderData: { TextureParameters: null, VectorParameters: null, ConditionalParameters: null, BoolParameters: null, SurfaceShaderName: "", VectorArrayParameters: null, Shader: null } } in Morrison.<br/>
		/// </remarks>
		IEmitterExposedSurfaceShader EmitterExposedSurfaceShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterExposedMeshInput: 'EmitterExposedMeshInput' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: { Mesh: null, ObjectVariationNameHash: 0, IsUsingOpaqueParticleLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingLitRootNode: false, IsUsingOpaqueLitRootNode: false } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { Mesh: null, ObjectVariationNameHash: 0, _field_0xfef548d8: false, _field_0x81a62927: false, _field_0x75988aa3: false, _field_0x299540d3: false } in Dingo, { Mesh: null, ObjectVariationNameHash: 0, IsUsingLitRootNode: false, IsUsingOpaqueLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingOpaqueParticleLitRootNode: false } in Dingo_1.0.32.5, { Mesh: null, ObjectVariationNameHash: 0, IsUsingOpaqueParticleLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingOpaqueLitRootNode: false, IsUsingLitRootNode: false } in Glacier, { Mesh: null, ObjectVariationNameHash: 0, IsUsingLitRootNode: false, IsUsingOpaqueParticleLitRootNode: false, IsUsingParticleLitRootNode: false, IsUsingOpaqueLitRootNode: false } in Morrison, { Mesh: null, ObjectVariationNameHash: 0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IEmitterExposedMeshInput EmitterExposedMeshInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectTransformSpaceParams: 'EffectTransformSpaceParam[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IEffectTransformSpaceParam> EffectTransformSpaceParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterExposedVertexTextureInputs: 'GpuExposedTextureInput[]' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> EmitterExposedVertexTextureInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CtrlPoints: 'EmitterControlPoint[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IEmitterControlPoint> CtrlPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterExposedParameterInputs: 'GpuExposedParameterInput[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IGpuExposedParameterInput> EmitterExposedParameterInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterExposedEffectEventInput: 'EmitterExposedAssetInput' in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { AssetInput: null } in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IEmitterExposedAssetInput EmitterExposedEffectEventInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterExposedMeshEmitterInput: 'EmitterExposedAssetInput' in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, 'EmitterExposedMeshEmitterInput' in Excalibur.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { AssetInput: null } in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, { MeshEmitterAsset: null } in Excalibur.<br/>
		/// </remarks>
		EmitterExposedMeshEmitterInputUnion EmitterExposedMeshEmitterInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterExposedComputeTextureInputs: 'GpuExposedTextureInput[]' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> EmitterExposedComputeTextureInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterGraphChildOverrides: 'EmitterGraphChildOverrideData[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IEmitterGraphChildOverrideData> EmitterGraphChildOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveCtrlPointCount: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		uint ActiveCtrlPointCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// State: 'EmitterState' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		EmitterState State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'UInt16' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludedCullId: 'CullIdHandle' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ICullIdHandle ExcludedCullId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludedCullId: 'CullIdHandle' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ICullIdHandle IncludedCullId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Params: 'EffectParams' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IEffectParams Params
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x23ac4b3e: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x23ac4b3e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x225ad857: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x225ad857
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x585eee26: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x585eee26
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc01665cd: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0xc01665cd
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
		/// _field_0xcd6593a7: 'GpuExposedTextureInput[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> _field_0xcd6593a7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbd159a21: 'GpuExposedTextureInput[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IGpuExposedTextureInput> _field_0xbd159a21
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x48295dec: 'EmitterExposedAssetInput' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetInput: null } in Dingo.<br/>
		/// </remarks>
		IEmitterExposedAssetInput _field_0x48295dec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterBlocks: 'ParamDbBlockHandle[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IParamDbBlockHandle> ParameterBlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2c6aabfe: 'EmitterExposedAssetInput' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetInput: null } in Dingo.<br/>
		/// </remarks>
		IEmitterExposedAssetInput _field_0x2c6aabfe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1d8bddbb: 'EmitterExposedAssetInput' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetInput: null } in Dingo.<br/>
		/// </remarks>
		IEmitterExposedAssetInput _field_0x1d8bddbb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x740ff5f3: 'EmitterExposedAssetInput' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { AssetInput: null } in Dingo.<br/>
		/// </remarks>
		IEmitterExposedAssetInput _field_0x740ff5f3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectTimeDeltaType: 'TimeDeltaType' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		TimeDeltaType EffectTimeDeltaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe8c79624: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xe8c79624
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x59b8f95e: 'CullIdHandle' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		ICullIdHandle _field_0x59b8f95e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalSortingParamOverrides: 'ParamDbBlockHandle' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IParamDbBlockHandle GlobalSortingParamOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8c204422: 'CullIdHandle' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		ICullIdHandle _field_0x8c204422
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterExposedLegacyAudioEventInput: 'EmitterExposedAssetInput' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { AssetInput: null } in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IEmitterExposedAssetInput EmitterExposedLegacyAudioEventInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterExposedAudioEventInput: 'EmitterExposedAssetInput' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { AssetInput: null } in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IEmitterExposedAssetInput EmitterExposedAudioEventInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xef230426: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0xef230426
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterExposedInputs: 'EmitterExposedInput[]' in Incom, Walrus, 'GpuExposedInput[]' in PVZGW3, Roboto.<br/>
		/// Flags: none in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		EmitterExposedInputsUnion EmitterExposedInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SplitPlaneIndex: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		uint SplitPlaneIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PendingDuplicationRemoval: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool PendingDuplicationRemoval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
