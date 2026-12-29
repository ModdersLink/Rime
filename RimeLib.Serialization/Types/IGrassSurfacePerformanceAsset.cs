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
	/// GrassSurfacePerformanceAsset, declared in Beyond, FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IGrassSurfacePerformanceAsset :
		IAsset
	{
		/// <remarks>
		/// SlicesLOD: 'GrassSurfaceSlicesLODData[]' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IGrassSurfaceSlicesLODData> SlicesLOD
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeometryLOD: 'GrassSurfaceGeometryLODData[]' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IGrassSurfaceGeometryLODData> GeometryLOD
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProcessedNormalRSMapTexelsPerPatch: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 4 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint ProcessedNormalRSMapTexelsPerPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalRSMapTexelsPerPatch: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 4 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint NormalRSMapTexelsPerPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AxisPatchCount: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 64 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint AxisPatchCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowDensityGeomThreshold: 'Float32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0.3 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		float LowDensityGeomThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DensityMapTileCacheSize: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 128 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint DensityMapTileCacheSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeneratedLengthMultMapTexelsPerPatch: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 4 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint GeneratedLengthMultMapTexelsPerPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionColliderCutoff: 'Float32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0.001 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		float CollisionColliderCutoff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfSlicesMinIterHeightFactor: 'Float32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0.4 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		float InfSlicesMinIterHeightFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProcessedHeightMapTexelsPerPatch: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 4 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint ProcessedHeightMapTexelsPerPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlicesXZRMShaderDrawOrder: 'ShaderDrawOrder' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 31 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		ShaderDrawOrder SlicesXZRMShaderDrawOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfSlicesMaxIterDistance: 'Float32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 50.0 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		float InfSlicesMaxIterDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraFadeEndHeight: 'Float32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 50.0 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		float CameraFadeEndHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeometryToSlicesTransitionWidth: 'Float32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 2.0 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		float GeometryToSlicesTransitionWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IndirectLightMapTexelsPerPatch: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 2 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint IndirectLightMapTexelsPerPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfSlicesMaxIterCount: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 12 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint InfSlicesMaxIterCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainTextureHeight: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 512 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint TerrainTextureHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProcessedDensityMapTexelsPerPatch: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 4 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint ProcessedDensityMapTexelsPerPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProcessedIndirectLightMapTexelsPerPatch: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 2 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint ProcessedIndirectLightMapTexelsPerPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionMaxSquareIndex: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 10 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint CollisionMaxSquareIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PatchWidth: 'Float32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0.25 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		float PatchWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorMapTexelsPerPatch: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 4 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint ColorMapTexelsPerPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightMapTexelsPerPatch: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 4 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint HeightMapTexelsPerPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProcessedColorMapTexelsPerPatch: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 4 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint ProcessedColorMapTexelsPerPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainTextureMipmapCount: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 6 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint TerrainTextureMipmapCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfSlicesMinIterCount: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 6 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint InfSlicesMinIterCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainColorMapTexelsPerPatch: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 2 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint TerrainColorMapTexelsPerPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlicesFadeoutTransitionWidth: 'Float32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 2.0 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		float SlicesFadeoutTransitionWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeometryShaderDrawOrder: 'ShaderDrawOrder' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 31 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		ShaderDrawOrder GeometryShaderDrawOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainColorMapTileCacheSize: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 128 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint TerrainColorMapTileCacheSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainTextureWidth: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 512 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint TerrainTextureWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraFadeStartHeight: 'Float32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 20.0 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		float CameraFadeStartHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DensityMapTexelsPerPatch: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 4 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint DensityMapTexelsPerPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionMapTexelsPerPatch: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 8 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint CollisionMapTexelsPerPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableLowDensityGeometryOptimization: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool EnableLowDensityGeometryOptimization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompressionEnabled: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool CompressionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinScreenSpaceAreaBetweenGeomBlades: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 1.125e-07 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		float MinScreenSpaceAreaBetweenGeomBlades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableGeometryDensityLOD: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25.<br/>
		/// </remarks>
		bool EnableGeometryDensityLOD
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeFromDirectionalShadowAccum: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool ExcludeFromDirectionalShadowAccum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeFromScreenSpaceContactShadows: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool ExcludeFromScreenSpaceContactShadows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
