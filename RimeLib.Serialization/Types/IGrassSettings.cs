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
	/// GrassSettings, declared in Beyond, FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IGrassSettings :
		IDataContainer
	{
		/// <summary>
		/// The type of GrassSettings.PatchWidthScale, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Beyond, FC25, FC26, Madden25, Madden26.<br/>
		/// QualityLevel: 'QualityLevel' from Talladega.<br/>
		/// </remarks>
		public union PatchWidthScaleUnion(float, QualityLevel);

		/// <remarks>
		/// DebugProcessedColorMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.36, y: 0.6 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugProcessedColorMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugGeneratedLengthMultMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.84, y: 0.3 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugGeneratedLengthMultMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugHeightMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.04, y: 0.9 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugHeightMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugIndirectLightMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.52, y: 0.3 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugIndirectLightMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugProcessedHeightMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.04, y: 0.6 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugProcessedHeightMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugCollisionMapValueRange: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: -1.0, y: 1.0 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugCollisionMapValueRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDensityCullMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.2, y: 0.3 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugDensityCullMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugProcessedIndirectLightMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.52, y: 0.3 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugProcessedIndirectLightMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugProcessedSmoothnessMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.84, y: 0.6 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugProcessedSmoothnessMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugSmoothnessMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.84, y: 0.9 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugSmoothnessMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugCullMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.36, y: 0.3 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugCullMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugProcessedReflectanceMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.68, y: 0.6 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugProcessedReflectanceMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugCollisionMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.68, y: 0.3 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugCollisionMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugColorMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.36, y: 0.9 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugColorMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDensityMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.2, y: 0.9 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugDensityMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugReflectanceMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.68, y: 0.9 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugReflectanceMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugIndirectLightMapValueRange: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.0, y: 1.0 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugIndirectLightMapValueRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugHeightMapValueRange: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.1, y: 0.9 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugHeightMapValueRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugProcessedDensityMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.2, y: 0.6 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugProcessedDensityMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugTerrainColorMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.04, y: 0.6 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugTerrainColorMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugNormalMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.52, y: 0.9 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugNormalMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugSliceTexturesXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.04, y: 0.3 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugSliceTexturesXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugProcessedNormalMapTextureXYPos: 'Vec2' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.52, y: 0.6 } in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		IVec2 DebugProcessedNormalMapTextureXYPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugGridForSurface: 'Int32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: -1 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		int DrawDebugGridForSurface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugSliceTexturesLOD: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint DebugSliceTexturesLOD
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugIsolateGeometryDensityDraw: 'Int32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: -1 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		int DebugIsolateGeometryDensityDraw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugDensityCacheStatsForSurface: 'Int32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: -1 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		int DrawDebugDensityCacheStatsForSurface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugSliceTexturesMipIndex: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint DebugSliceTexturesMipIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawSlicesLOD: 'Int32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: -1 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		int DrawSlicesLOD
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawGeometricLOD: 'Int32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: -1 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		int DrawGeometricLOD
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugSliceTexturesSliceIndex: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint DebugSliceTexturesSliceIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceEnable: 'Int32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: -1 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		int SurfaceEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugTexturesForSurface: 'Int32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		int DrawDebugTexturesForSurface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PatchWidthScale: 'Float32' in Beyond, FC25, FC26, Madden25, Madden26, 'QualityLevel' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 1.0 in Beyond, FC25, FC26, Madden25, 2 in Talladega.<br/>
		/// </remarks>
		PatchWidthScaleUnion PatchWidthScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugTerrainColorCacheStatsForSurface: 'Int32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: -1 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		int DrawDebugTerrainColorCacheStatsForSurface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugSliceTextureIndex: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint DebugSliceTextureIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugSliceTexturesXZWidth: 'Float32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0.3 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		float DebugSliceTexturesXZWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugAABBForSurface: 'Int32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: -1 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		int DrawDebugAABBForSurface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugTextureWidth: 'Float32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0.155 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		float DebugTextureWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugTerrainColorMapEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugTerrainColorMapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: true in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugSmoothnessMapEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugSmoothnessMapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableGrassPatchSlicesCommandBufferOptimization: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool EnableGrassPatchSlicesCommandBufferOptimization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionVectorsEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool MotionVectorsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawSlicesEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: true in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawSlicesEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugForceDensityCacheMisses: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DebugForceDensityCacheMisses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawSlicesXZEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: true in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawSlicesXZEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: true in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugDensityMapEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugDensityMapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugSliceTexturesEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugSliceTexturesEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugGenerateCollisionData: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DebugGenerateCollisionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugIndirectLightMapEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugIndirectLightMapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAperiodicTiling: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: true in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool EnableAperiodicTiling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugDensityCullMapEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugDensityCullMapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugNormalMapEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugNormalMapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawSlicesYEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: true in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawSlicesYEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugColorMapEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugColorMapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableGen4aEsramInfiniteGrassUsage: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: true in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool EnableGen4aEsramInfiniteGrassUsage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugReflectanceMapEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugReflectanceMapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugHeightMapEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugHeightMapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugLengthMultMapEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugLengthMultMapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawInfiniteSlicesEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: true in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawInfiniteSlicesEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugCullMapEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugCullMapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawGeometryEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: true in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawGeometryEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugForceTerrainColorCacheMisses: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DebugForceTerrainColorCacheMisses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugAllMapsEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugAllMapsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCompressedTextures: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool UseCompressedTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugCollisionMapEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugCollisionMapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugAperiodicTiling: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawDebugAperiodicTiling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinScreenSpaceAreaBetweenGeomBladesScale: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 1.0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		float MinScreenSpaceAreaBetweenGeomBladesScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfacePerformanceQuality: 'QualityLevel' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 5 in FC26.<br/>
		/// </remarks>
		QualityLevel SurfacePerformanceQuality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionGrassEnabled: 'Boolean' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: true in FC26.<br/>
		/// </remarks>
		bool ExpressionGrassEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalPatchWidthScale: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 1.0 in Talladega.<br/>
		/// </remarks>
		float GlobalPatchWidthScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableGpuProbes: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool EnableGpuProbes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
