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

/// <summary>WorldRenderSettingsBase, in Warsaw.</summary>
public interface IWorldRenderSettingsBase : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	bool ApplyShadowmapsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool BilateralHalfResCompositeEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ConsoleRenderTargetPoolSharingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float CullScreenAreaScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool CustomEnvmapEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool CustomEnvmapMipmapClampEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Distortion8BitEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DistortionEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DistortionHalfResEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DistortionTilingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawBoundingSpheres { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugDistortion { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugDof { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugDofFullscreen { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugDynamicEnvmap { get; set; }
	/// <summary>In Warsaw.</summary>
	int DrawDebugDynamicEnvmapMipLevel { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugHalfResEnvironment { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugHalfResHdrTargets { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugMarschnerTextures { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugMultisampleClassify { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugShadowmaps { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugSkyEnvmap { get; set; }
	/// <summary>In Warsaw.</summary>
	int DrawDebugSkyEnvmapMipLevel { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugSkyTextures { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugSpotLightShadowmaps { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugVelocityBuffer { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugVisibleEntityTypes { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugZBufferEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawFrustums { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawLightSources { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawLineBoundingBoxes { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawSolidBoundingBoxes { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawTransparent { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawTransparentDecal { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DxDepthBuffer32BitEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DxLinearDepth32BitFormatEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DxShadowmap16BitEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DxSpotLightShadowmap16BitEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 DynamicEnvmapDefaultPosition { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DynamicEnvmapEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	MipmapFilterMode DynamicEnvmapFilterMode { get; set; }
	/// <summary>In Warsaw.</summary>
	float DynamicEnvmapFilterWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DynamicEnvmapMipmapGenEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DynamicEnvmapResolution { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EmitterShadowingBlendToggle { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EmitterShadowingManySamplesToggle { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool FastHdrEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool FinalPostEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool FinishSyncJobsFirstEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForceFullResEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForceMotionBlurCutoffGradientScale { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForceMotionBlurDepthCutoff { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForegroundDepthClearEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForegroundEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForegroundTransparentEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForegroundZPassEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool GenerateShadowmapsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HairCoverageEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HalfResEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HalfResLensFlaresEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HdrEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint HudTextureHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	uint HudTextureWidth { get; set; }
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
	/// <summary>In Warsaw.</summary>
	bool MotionBlurEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float MotionBlurFixedShutterTime { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MotionBlurForceOn { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MotionBlurGeometryPassEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float MotionBlurMax { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MotionBlurMaxSampleCount { get; set; }
	/// <summary>In Warsaw.</summary>
	float MotionBlurNoiseScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MotionBlurOptimalStableVelocityFormula { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MotionBlurQuality { get; set; }
	/// <summary>In Warsaw.</summary>
	float MotionBlurRadialBlurMax { get; set; }
	/// <summary>In Warsaw.</summary>
	float MotionBlurScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MotionBlurStencilPassEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MultisampleCount { get; set; }
	/// <summary>In Warsaw.</summary>
	float MultisampleThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	bool OccluderMeshZPrepassDebugEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool OccluderMeshZPrepassEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	int OnlyShadowmapSlice { get; set; }
	/// <summary>In Warsaw.</summary>
	bool OutputGammaCorrectionEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool PrepareDispatchListJobEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3ColorCompressionEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3HdrClearEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3RenderTargetPoolGBufferOffsetEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3SCullEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3Shadowmap16BitEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3ShadowmapTilingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3SpotLightShadowmap16BitEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3TiledHalfTargetEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3TiledSSAOTargetsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3TilingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3ZCullEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ReadOnlyDepthEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ScreenEffectEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SetupJobEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float ShadowViewportScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ShadowmapAccumBilinearEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ShadowmapAccumEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ShadowmapCullVolumeEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float ShadowmapExtrusionLength { get; set; }
	/// <summary>In Warsaw.</summary>
	float ShadowmapFirstSliceScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ShadowmapFixedDepthEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ShadowmapFixedMovementEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float ShadowmapMinFov { get; set; }
	/// <summary>In Warsaw.</summary>
	float ShadowmapPoissonFilterScale { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ShadowmapQuality { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ShadowmapResolution { get; set; }
	/// <summary>In Warsaw.</summary>
	float ShadowmapSizeZScale { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ShadowmapSliceCount { get; set; }
	/// <summary>In Warsaw.</summary>
	float ShadowmapSliceSchemeWeight { get; set; }
	/// <summary>In Warsaw.</summary>
	float ShadowmapTransitionBlendAmount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ShadowmapTransitionBlendEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float ShadowmapViewDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ShadowmapViewDistanceScaleEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ShadowmapsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SimpleShadowmapsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SkyEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SkyEnvmapEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	MipmapFilterMode SkyEnvmapFilterMode { get; set; }
	/// <summary>In Warsaw.</summary>
	float SkyEnvmapFilterWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SkyEnvmapForceUpdateEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SkyEnvmapMipmapGenEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint SkyEnvmapResolution { get; set; }
	/// <summary>In Warsaw.</summary>
	uint SkyEnvmapSidesPerFrameCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SkyEnvmapUpdateEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SkyEnvmapUse8BitTexture { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SkyFogEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SkyForwardScatteringEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SkyHeightFogEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool StaticEnvmapEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TiledHalfResCompositeEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TiledHalfResStencilOccludersEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TransparencyShadowmapsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TransparencyShadowmapsHalfRes { get; set; }
	/// <summary>In Warsaw.</summary>
	WorldViewMode ViewMode { get; set; }
	/// <summary>In Warsaw.</summary>
	float ViewportScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool WireframeEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool XenonFloatDepthBufferEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float XenonHdrColorScale { get; set; }
	/// <summary>In Warsaw.</summary>
	float XenonHdrColorScaleFactor { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ZPassEnable { get; set; }
}
