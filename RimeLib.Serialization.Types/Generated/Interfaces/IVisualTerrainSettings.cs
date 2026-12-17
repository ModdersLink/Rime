///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>VisualTerrainSettings, in Venice, Warsaw.</summary>
public interface IVisualTerrainSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	uint BuildJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool BuildSpuJobEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool CastDecal3dEnvmapReflectionEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool CastDecal3dPlanarReflectionEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool CastEnvmapReflectionEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool CastPlanarReflectionEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CastShadowsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CullSampleBoundingBoxHeightEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CullSpuJobEnable { get; set; }
	/// <summary>In Venice.</summary>
	Vec2 DebugOverlayBrushCoverageMin { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DebugOverlayBrushEnable { get; set; }
	/// <summary>In Venice.</summary>
	float DebugOverlayBrushSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DebugOverlayGridEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DebugOverlayGridSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DebugOverlayIsolineSpacing { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DebugOverlayIsolinesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DebugOverlaySketchTextureEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DebugOverlayWireframeEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Decal3dFarDrawDistanceScaleFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DecalEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DecalOffsetY { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DecalZPassDrawDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DestroyAll { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DetailOverlayEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DetailTextureStreamingPrioritizationEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawBadPatchesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugTextEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugTexturesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDecal2dEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDecal3dEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDecalZPassEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDestructionMask { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawMeshScatteringBatchBoxesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawMeshScatteringCellBoxesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawMeshScatteringCulledCellBoxesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawMeshScatteringDebugMaskScaleTexturesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawMeshScatteringEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawMeshScatteringInstanceBoxesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawMeshScatteringNodeBoxesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawMeshScatteringQuadtreeEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawMeshScatteringStatsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawOnlyDecalZPassEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawPatchBoxesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawPatchesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawQuadtreeAtlasTexturesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawQuadtreeStatsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int DrawQuadtreeZoomIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawQuadtreesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawTextureDebugColors { get; set; }
	/// <summary>In Venice.</summary>
	bool DrawTextureDebugDepthComplexity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawTextureTileBoxesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawVertexYTextureEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawWaterEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DxDensityMapEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DxDisplacementMappingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DxTessellatedTriWidth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DxTessellationPatchFacesPerSide { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DxTessellationPatchShrink { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DynamicMaskDecalWidthScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DynamicMaskEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EditServiceEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForceDecalReducedQuality { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForceGraphicsDriverCrash { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForcePatchRebuildEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool GlobalColormapEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool GpuTextureCompressionEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LodCenterExtrapolationDistanceMax { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LodCenterExtrapolationTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LodScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxNonVisibleTextureUpdateCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MeshScatteringBuildChannelCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MeshScatteringBuildChannelsLaunchedPerFrameCountMax { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshScatteringBuildVisibleFirst { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshScatteringCastShadowsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MeshScatteringCellPoolCapacity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MeshScatteringClodFrameCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MeshScatteringCullRecordCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshScatteringCullSpuJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MeshScatteringDensityMarginFactor { get; set; }
	/// <summary>In Venice.</summary>
	float MeshScatteringDensityScaleFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MeshScatteringDistanceScaleFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshScatteringEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshScatteringForceUpdateEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshScatteringInstanceAdditionalCullEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool MeshScatteringInstanceCountLodEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshScatteringInstanceCullBoxTestEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshScatteringInstanceCullDynamicAllocEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool MeshScatteringInstanceCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MeshScatteringInstanceCullJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MeshScatteringInstanceCullListCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshScatteringInstanceCullSpuJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshScatteringInstanceFrustumCullEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MeshScatteringInstanceNewCodeEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshScatteringInstanceOcclusionCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MeshScatteringInstancesPerCellMax { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MeshScatteringInvisibleCellFovFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshScatteringJobsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float MeshScatteringKeepDistanceRatio { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MeshScatteringMergeInstanceLists { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MeshScatteringMeshStreamingPrioritizationEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MeshScatteringPregenerationDistanceRatio { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshScatteringPrioritizationSpuJobEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	QualityLevel MeshScatteringQualityLevel { get; set; }
	/// <summary>In Warsaw.</summary>
	float MeshScatteringSnappingGridMultiplierHorizontal { get; set; }
	/// <summary>In Warsaw.</summary>
	float MeshScatteringSnappingGridMultiplierVertical { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshScatteringSpuJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MeshScatteringTreeNodePoolCapacity { get; set; }
	/// <summary>In Warsaw.</summary>
	int MeshScatteringVirtualTextureBlurriness { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MeshScatteringWindEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MeshScatteringWindSpeed { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OccludedEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float OccludedMinDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OccluderEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint OccluderJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OccluderJobEnable { get; set; }
	/// <summary>In Venice.</summary>
	uint OccluderLodBoostLevelCount { get; set; }
	/// <summary>In Warsaw.</summary>
	float OccluderLodScale { get; set; }
	/// <summary>In Warsaw.</summary>
	uint OccluderPatchFacesPerSide { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OccluderSpuJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float PatchErrorFov { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PatchErrorFovEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint PatchFacesPerSide { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PatchLodTransitionsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PatchMaterialSortingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint PatchSlotCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PrepareBuildSpuJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PrioritizationOcclusionEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PrioritizationSpuJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3MeshScatteringInstanceCellMemoryEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RegenerateTexturesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	TerrainRenderMode RenderMode { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SlotDebugOutputEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint SlotReuseWaitCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TessellationFacesPerSideMin { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TextureAtlasSampleCountXFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TextureAtlasSampleCountYFactor { get; set; }
	/// <summary>In Venice.</summary>
	bool TextureBlockOnStreamingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TextureClodCutoffPriority { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TextureClodEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TextureClodFrameCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TextureCompressFastAlgorithmEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TextureCompressJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TextureCompressSpuJobsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int TextureCompressionQuality { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TextureDetailFalloffCurve { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TextureDetailFalloffDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TextureDetailFalloffFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TextureDetailSlopeBoost { get; set; }
	/// <summary>In Warsaw.</summary>
	float TextureDirtyRetryRate { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TextureDrawTerrainLayersEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	int TextureForceDrawPass { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TextureForceUpdateEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TextureGenerationMipBias { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TextureInvisibleDetailReductionFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TextureKeepPoolFullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TextureLayerCullingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int TextureLevelOffset { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TextureOccludedDetailReductionFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TextureQuadsPerTileLevel { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TextureRenderJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TextureRenderJobsLaunchedPerFrameCountMax { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TextureSamplesPerMeterMax { get; set; }
	/// <summary>In Warsaw.</summary>
	float TextureSkipMipSpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	uint TextureStreamableTextureInstanceBufferSize { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TextureStreamingPrioritizationEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TextureStreamingPrioritizationJobEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TextureStreamingPrioritizationSpuJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TextureTileBorderWidth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TextureTileSamplesPerSide { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TextureVtIndirectionJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TextureVtIndirectionSpuJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TriangleSizeMin { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UpdateJobsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool VertexBufferHeightsEnable { get; set; }
	/// <summary>In Venice.</summary>
	float WaterDepthMetersPerSample { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool WireframeEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ZPassDistance { get; set; }
	/// <summary>In Venice.</summary>
	bool ZeroViewportEnable { get; set; }
}
