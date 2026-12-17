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

/// <summary>WorldRenderSettings, in Venice, Warsaw.</summary>
public interface IWorldRenderSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool ApplyShadowmapsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool BilateralHalfResCompositeEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CloudShadowEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool ColoredShadowmapSlicesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ConeLightsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ConsoleRenderTargetPoolSharingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float CullScreenAreaScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CustomEnvmapEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool CustomEnvmapMipmapClampEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DecalVolumeEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DecalVolumeScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Distortion8BitEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DistortionEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DistortionHalfResEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DistortionTilingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawBoundingSpheres { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugDecalVolumes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugDestructionVolumes { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugDistortion { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugDof { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugDofFullscreen { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugDynamicAO { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugDynamicEnvmap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int DrawDebugDynamicEnvmapMipLevel { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugGBuffer { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DrawDebugGroundHeight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugHalfResEnvironment { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugHalfResHdrTargets { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugIndirectCubeMapEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DrawDebugIndirectCubeMapIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DrawDebugIndirectCubeMapMipLevel { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugLensFlareOccluders { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugLensFlares { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugLightShadowSources { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugLightSources { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugLightStats { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugLightTextureSources { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugLightTileFbGrid { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugLightTileGrid { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugLightTileSources { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugLightTileVolumes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugLightTiles { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugMarschnerTextures { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugMultisampleClassify { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugPlanarReflection { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugPlanarReflectionCullFrustum { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DrawDebugPlanarReflectionMode { get; set; }
	/// <summary>In Venice.</summary>
	bool DrawDebugQuarterShadowmaps { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugShadowmaps { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugSkyEnvmap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int DrawDebugSkyEnvmapMipLevel { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugSkyTextures { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugSpotLightShadowmaps { get; set; }
	/// <summary>In Venice.</summary>
	bool DrawDebugTransShadowmap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugVelocityBuffer { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugVisibleEntityTypes { get; set; }
	/// <summary>In Venice.</summary>
	bool DrawDebugWorldOcclusions { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugZBufferEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawFrustums { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawLightSources { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawLineBoundingBoxes { get; set; }
	/// <summary>In Venice.</summary>
	bool DrawShadowFrustums { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawSolidBoundingBoxes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawTransparent { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawTransparentDecal { get; set; }
	/// <summary>In Venice.</summary>
	bool DxDeferredCsPathEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DxDepthBuffer32BitEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DxGBufferLight16BitEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DxGBufferNormal16BitEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DxLinearDepth32BitFormatEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DxShadowmap16BitEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DxSpotLightShadowmap16BitEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool DynamicCullDrawOccludedBoxesEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool DynamicCullSpuJobEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool DynamicCullZBufferTestEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 DynamicEnvmapDefaultPosition { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DynamicEnvmapEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	MipmapFilterMode DynamicEnvmapFilterMode { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DynamicEnvmapFilterWidth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DynamicEnvmapLightingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DynamicEnvmapMipmapGenEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DynamicEnvmapResolution { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EmissiveEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EmitterShadowingBlendToggle { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EmitterShadowingManySamplesToggle { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool FastHdrEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool FinalPostEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool FinishSyncJobsFirstEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForceFullResEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ForceMotionBlurCutoffGradientScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ForceMotionBlurDepthCutoff { get; set; }
	/// <summary>In Venice.</summary>
	bool ForegroundAsMainEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForegroundDepthClearEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForegroundEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForegroundTransparentEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForegroundZPassEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool FreezePlanarReflectionCullFrustum { get; set; }
	/// <summary>In Warsaw.</summary>
	bool FrustumSilhouetteCullingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float FrustumSilhouetteCullingPadding { get; set; }
	/// <summary>In Venice.</summary>
	bool FxaaEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int FxaaForceVendor { get; set; }
	/// <summary>In Venice.</summary>
	uint FxaaQuality { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool GBufferAlphaTestSimpleEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float GBufferAlphaTestSimpleSmoothness { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool GBufferClearEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float GBufferForceSmoothness { get; set; }
	/// <summary>In Warsaw.</summary>
	float GBufferForceSpecularAlbedo { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint GBufferTestCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Gen4aEsramEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool GenerateShadowmapsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint GenericEntityMaxVisibleEntityCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool GenericEntityRendererEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HairCoverageEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HalfResEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HalfResLensFlaresEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HdrEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint HudTextureHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	uint HudTextureWidth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LensFlareOcclusionEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LensFlaresEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LightAttenuationThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LightAttenuationThresholdEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LightConeCullEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool LightCubeMapStencilEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float LightCubeMapStencilMinArea { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LightCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LightDepthCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LightForceIntensity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LightIntensityNormalizationEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LightIntensityScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LightLodFadeArea { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LightLodMinArea { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LightLodRadiusFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LightLodSpecularFadeAreaEnd { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LightLodSpecularFadeAreaStart { get; set; }
	/// <summary>In Warsaw.</summary>
	float LightNarrowAngleThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LightNormalCullEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool LightOcclusionCullEnable { get; set; }
	/// <summary>In Venice.</summary>
	uint LightOverdrawMaxLayerCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LightProbesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LightRadiusScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LightStencilMethodEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LightStencilMinArea { get; set; }
	/// <summary>In Warsaw.</summary>
	uint LightTileCsAvgLightCountPerTile { get; set; }
	/// <summary>In Warsaw.</summary>
	bool LightTileCsPathEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LightTileMinArea { get; set; }
	/// <summary>In Warsaw.</summary>
	bool LightTileMinMaxUseHTile { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LightTileOverlayEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool LightTileSplitCullingAndLighting { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LightVolumeDepthTestEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LightVolumeMethodEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LightWidthEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LineLightsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MainOpaqueZPassEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxDecalVolumeCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxDestructionVolumeCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxPointLightCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxSpotLightCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MaxSpotLightShadowCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MotionBlurBackgroundPassEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MotionBlurCenteredEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 MotionBlurClearColor { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MotionBlurDebugMode { get; set; }
	/// <summary>In Warsaw.</summary>
	float MotionBlurDepthCheckMaxDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	float MotionBlurDepthCheckThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MotionBlurEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float MotionBlurFixedShutterTime { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MotionBlurForceOn { get; set; }
	/// <summary>In Venice.</summary>
	uint MotionBlurFrameAverageCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MotionBlurGeometryPassEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MotionBlurMax { get; set; }
	/// <summary>In Venice.</summary>
	float MotionBlurMaxFrameTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MotionBlurMaxSampleCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MotionBlurNoiseScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MotionBlurOptimalStableVelocityFormula { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MotionBlurQuality { get; set; }
	/// <summary>In Warsaw.</summary>
	float MotionBlurRadialBlurMax { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MotionBlurScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MotionBlurStencilPassEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MultisampleCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MultisampleThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OccluderMeshZPrepassDebugEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OccluderMeshZPrepassEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int OnlyLightTileIndex { get; set; }
	/// <summary>In Venice.</summary>
	int OnlyLightTileX { get; set; }
	/// <summary>In Venice.</summary>
	int OnlyLightTileY { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int OnlyShadowmapSlice { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int OnlyTileIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OpaqueSortBySolutionEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OutdoorKeyLightEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OutdoorLightEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool OutdoorLightSpecularEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint OutdoorLightTileBatchCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OutdoorLightTileBlendEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OutdoorLightTileRenderEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OutdoorLightTileSimpleShaderEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OutdoorLightTilingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OutdoorSkyLightEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OutputGammaCorrectionEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec4 OverlayColor { get; set; }
	/// <summary>In Warsaw.</summary>
	bool OverlayEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OverrideDynamicAO { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PlanarReflectionBlur { get; set; }
	/// <summary>In Warsaw.</summary>
	bool PlanarReflectionClippingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float PlanarReflectionCullFOV { get; set; }
	/// <summary>In Venice.</summary>
	bool PlanarReflectionDebugCullMode { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PlanarReflectionEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float PlanarReflectionFarPlane { get; set; }
	/// <summary>In Warsaw.</summary>
	bool PlanarReflectionFastHdrEnable { get; set; }
	/// <summary>In Venice.</summary>
	uint PlanarReflectionHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	float PlanarReflectionViewScale { get; set; }
	/// <summary>In Venice.</summary>
	uint PlanarReflectionWidth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PointLightsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	PostProcessAAMode PostProcessAntialiasingMode { get; set; }
	/// <summary>In Warsaw.</summary>
	bool PrepareDispatchListJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3ColorCompressionEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3DepthBoundsLightCullingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3HdrClearEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3LightCullSpuJob { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3LightTileClearAllEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3LightTileJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3LightTileJobMaxFbTileCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3LightTileJobPriority { get; set; }
	/// <summary>In Warsaw.</summary>
	float Ps3LightTileJobYieldAggressiveGranularity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3LightTileJobYieldEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Ps3LightTileJobYieldGranularity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3LightTileMethod { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3RenderTargetPoolGBufferOffsetEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3SCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3Shadowmap16BitEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3ShadowmapTilingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3SpotLightShadowmap16BitEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3TiledHalfTargetEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3TiledSSAOTargetsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3TilingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3ZCullEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RadiositySpotLightShadowCullingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ReadOnlyDepthEnable { get; set; }
	/// <summary>In Venice.</summary>
	uint ReflectionEnvmapSize { get; set; }
	/// <summary>In Warsaw.</summary>
	float ReflectionLodScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderScaleResampleEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	ScaleResampleMode RenderScaleResampleMode { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ScreenEffectEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SetupJobEnable { get; set; }
	/// <summary>In Venice.</summary>
	float ShadowMinScreenArea { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ShadowOcclusionCullingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ShadowOcclusionCullingHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ShadowOcclusionCullingWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ShadowOcclusionTriangleCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ShadowViewportScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ShadowmapAccumBilinearEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ShadowmapAccumEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ShadowmapCullVolumeEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ShadowmapExtrusionLength { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ShadowmapFirstSliceScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ShadowmapFixedDepthEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ShadowmapFixedMovementEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ShadowmapMinFov { get; set; }
	/// <summary>In Venice.</summary>
	float ShadowmapMinScreenArea { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ShadowmapPoissonFilterScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ShadowmapQuality { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ShadowmapResolution { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ShadowmapSizeZScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ShadowmapSliceCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ShadowmapSliceSchemeWeight { get; set; }
	/// <summary>In Warsaw.</summary>
	float ShadowmapTransitionBlendAmount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ShadowmapTransitionBlendEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ShadowmapViewDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ShadowmapViewDistanceScaleEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ShadowmapsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SimpleRenderingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SimpleShadowmapsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SkinLightingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SkyEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SkyEnvmapEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	MipmapFilterMode SkyEnvmapFilterMode { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SkyEnvmapFilterWidth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SkyEnvmapForceUpdateEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SkyEnvmapMipmapGenEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint SkyEnvmapResolution { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint SkyEnvmapSidesPerFrameCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SkyEnvmapUpdateEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SkyEnvmapUse8BitTexture { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SkyFogEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SkyForwardScatteringEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SkyHeightFogEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SkyVisibilityEnvmapScalingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SmaaPredicatedThresholdingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SmaaUseStencil { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SmaaVelocityReprojectionEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SpecularLightingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SpotLightNearPlane { get; set; }
	/// <summary>In Venice.</summary>
	QualityLevel SpotLightShadomapLevel { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SpotLightShadowmapEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	QualityLevel SpotLightShadowmapLevel { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SpotLightShadowmapPoissonFilterScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint SpotLightShadowmapQuality { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint SpotLightShadowmapResolution { get; set; }
	/// <summary>In Warsaw.</summary>
	QualityLevel SpotLightsAsConeLightsLevel { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SpotLightsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StaticEnvmapEnable { get; set; }
	/// <summary>In Venice.</summary>
	Vec3 SubSurfaceColor { get; set; }
	/// <summary>In Venice.</summary>
	float SubSurfaceRolloffKeyLight { get; set; }
	/// <summary>In Venice.</summary>
	float SubSurfaceRolloffLocalLight { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SubSurfaceScatteringEnable { get; set; }
	/// <summary>In Venice.</summary>
	float TempPlanarReflectionY { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TiledHalfResCompositeEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TiledHalfResStencilOccludersEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TranslucencyLightingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TransparencyShadowmapsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TransparencyShadowmapsHalfRes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UnlitEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ViewFxEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	WorldViewMode ViewMode { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ViewportScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool WireframeEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool XenonAsyncLightJobsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonDrawDebugLightTileGridMode { get; set; }
	/// <summary>In Venice.</summary>
	bool XenonFastHdrEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool XenonFloatDepthBufferEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float XenonHdrColorScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float XenonHdrColorScaleFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonLightTileConstantBufferSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool XenonLightTileCpuPointLightCullingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool XenonLightTileCpuSpotLightCullingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool XenonLightTileDownsampleSpecularCheckEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonLightTileMaxLineLightCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonLightTileMaxPointLightCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonLightTileMaxSpotLightCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool XenonLineLightsTilingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool XenonOutdoorLightTilingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool XenonPointLightsTilingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool XenonSpotLightsTilingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ZBufferShadowTestEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ZPassEnable { get; set; }
}
