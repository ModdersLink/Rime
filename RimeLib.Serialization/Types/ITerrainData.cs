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
	/// TerrainData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ITerrainData :
		ITerrainBaseAsset,
		IAsset
	{
		/// <remarks>
		/// OutputExpressionShader: 'ComputeVTData' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { Output: { TextureSetId: 0, Writes: 0, Reads: 0, OpaqueReads: 0, TransparentWrites: 0, CullingMode: 0 }, ShaderKeys: null, Layers: null, SurfaceShaderWithHolesRootName: "", SurfaceShaderRootName: "", SourceShaderRootName: "", ShaderLayerMasks: null, LayerCount: 0, LayerResultCount: 0, DynamicMaskEnable: false } in Beyond, Excalibur, { Output: { TextureSetId: 0, Writes: 0, Reads: 0, OpaqueReads: 0, TransparentWrites: 0, CullingMode: 0 }, ShaderKeys: null, Layers: null, SurfaceShaderWithHolesRootName: "", SurfaceShaderRootName: "", ShaderLayerMasks: null, LayerCount: 0, LayerResultCount: 0, DynamicMaskEnable: false, _field_0x66e14502: false } in Kingston, { Output: { Writes: 0, TextureSetId: 0, OpaqueReads: 0, TransparentWrites: 0, Reads: 0, CullingMode: 0 }, ShaderKeys: null, SurfaceShaderWithHolesRootName: "", SurfaceShaderRootName: "", Layers: null, SourceShaderRootName: "", ShaderLayerMasks: null, LayerResultCount: 0, LayerCount: 0, DynamicMaskEnable: false } in Morrison.<br/>
		/// </remarks>
		IComputeVTData OutputExpressionShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualResource: 'ResourceRef' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ResourceRef VisualResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtraElevationRasters: 'HeightfieldRasterData[]' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IList<IHeightfieldRasterData?> ExtraElevationRasters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainLayerCombination: 'TerrainLayerCombinationsData' in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// </remarks>
		ITerrainLayerCombinationsData? TerrainLayerCombination
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ElevationRaster: 'HeightfieldRasterData' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IHeightfieldRasterData? ElevationRaster
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorRasters: 'RGBRasterData[]' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IList<IRGBRasterData?> ColorRasters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainLayers: 'TerrainLayerData[]' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<ITerrainLayerData?> TerrainLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoleRaster: 'TerrainLayerData' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		ITerrainLayerData? HoleRaster
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BiomeRaster: 'BiomeRasterData' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IBiomeRasterData? BiomeRaster
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DensityMapRaster: 'DensityMapRasterData' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IDensityMapRasterData? DensityMapRaster
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainStreamingTree: 'TerrainStreamingTreeAsset' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ITerrainStreamingTreeAsset? TerrainStreamingTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestructionDepthRaster: 'DestructionDepthRasterData' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IDestructionDepthRasterData? DestructionDepthRaster
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnlightenAlbedoRaster: 'RGBRasterData' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IRGBRasterData? EnlightenAlbedoRaster
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlowMapRaster: 'FlowMapRasterData' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IFlowMapRasterData? FlowMapRaster
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IPGraphExpressionGraphGuid: 'Guid' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Beyond, Excalibur, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		Guid IPGraphExpressionGraphGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetailDisplacementMaxLevelDiff: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 6 in Beyond, Excalibur, FC26, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		uint DetailDisplacementMaxLevelDiff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetailDisplacementIndirectionTextureTileX: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 4 in Beyond, Excalibur, FC26, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		uint DetailDisplacementIndirectionTextureTileX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicMaskEnable: 'Boolean' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, Excalibur, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool DynamicMaskEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainStreamingTreeResource: 'ResourceRef' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ResourceRef TerrainStreamingTreeResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainLayerCombinationsResource: 'ResourceRef' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ResourceRef TerrainLayerCombinationsResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CastShadowsEnable: 'Boolean' in Casablanca, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Whiteshark.<br/>
		/// Default: true in Casablanca, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool CastShadowsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestructionMaskEnable: 'Boolean' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: false in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		bool DestructionMaskEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainLayerGraph: 'TerrainLayerGraphData' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		ITerrainLayerGraphData? TerrainLayerGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa5f61ab3: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		uint _field_0xa5f61ab3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xac9329ba: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		uint _field_0xac9329ba
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtendedVirtualTextureChannelCount: 'ExtendedVirtualTextureChannelCount' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 1 in FC26, Glacier, Madden25.<br/>
		/// </remarks>
		ExtendedVirtualTextureChannelCount ExtendedVirtualTextureChannelCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xebf7a65a: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0xebf7a65a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsLods: 'PhysicsTerrainLod[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IPhysicsTerrainLod> PhysicsLods
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtendedVirtualTextureEnable: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Kingston, Madden25.<br/>
		/// Default: false in FC26, Glacier, Kingston, Madden25.<br/>
		/// </remarks>
		bool ExtendedVirtualTextureEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OccluderPatchFacesPerSide: 'UInt32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 4 in Incom, Walrus.<br/>
		/// </remarks>
		uint OccluderPatchFacesPerSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OccluderLodScale: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.5 in Incom, Walrus.<br/>
		/// </remarks>
		float OccluderLodScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideOccluderSettings: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool OverrideOccluderSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OccluderEnable: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool OccluderEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GiTerrainMeshResource: 'ResourceRef' in Kingston, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Kingston, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		ResourceRef GiTerrainMeshResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GiTerrainAlbedoResource: 'ResourceRef' in Kingston, Talladega.<br/>
		/// Flags: LayoutImmutable in Kingston, Talladega.<br/>
		/// </remarks>
		ResourceRef GiTerrainAlbedoResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GiDebugMeshResource: 'ResourceRef' in Kingston, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Kingston, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		ResourceRef GiDebugMeshResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Water: 'WaterData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IWaterData? Water
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingOccludedDetailReductionFactor: 'QualityScalableFloat' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Low: 12.0, Medium: 8.0, High: 5.0, Ultra: 1.0 } in Talladega.<br/>
		/// </remarks>
		IQualityScalableFloat StreamingOccludedDetailReductionFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureInvisibleDetailReductionFactor: 'QualityScalableFloat' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Low: 12.0, Medium: 8.0, High: 5.0, Ultra: 1.0 } in Talladega.<br/>
		/// </remarks>
		IQualityScalableFloat TextureInvisibleDetailReductionFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingInvisibleDetailReductionFactor: 'QualityScalableFloat' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Low: 10.0, Medium: 5.0, High: 2.0, Ultra: 1.0 } in Talladega.<br/>
		/// </remarks>
		IQualityScalableFloat StreamingInvisibleDetailReductionFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureDetailFalloffCurve: 'QualityScalableFloat' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Low: 1.0, Medium: 2.0, High: 3.0, Ultra: 4.0 } in Talladega.<br/>
		/// </remarks>
		IQualityScalableFloat TextureDetailFalloffCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureDetailFalloffDistance: 'QualityScalableFloat' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Low: 1000.0, Medium: 750.0, High: 1000.0, Ultra: 1250.0 } in Talladega.<br/>
		/// </remarks>
		IQualityScalableFloat TextureDetailFalloffDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureDetailFalloffFactor: 'QualityScalableFloat' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Low: 6.0, Medium: 4.0, High: 1.0, Ultra: 0.0 } in Talladega.<br/>
		/// </remarks>
		IQualityScalableFloat TextureDetailFalloffFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureOccludedDetailReductionFactor: 'QualityScalableFloat' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Low: 12.0, Medium: 8.0, High: 5.0, Ultra: 1.0 } in Talladega.<br/>
		/// </remarks>
		IQualityScalableFloat TextureOccludedDetailReductionFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainHoleByStencil: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool TerrainHoleByStencil
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
