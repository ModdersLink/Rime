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

/// <summary>GameRenderSettings, in Venice, Warsaw.</summary>
public interface IGameRenderSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool BlurEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool BuildJobSyncEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float CameraCutMaxFrameTranslation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DebugRenderServiceEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DebugRendererEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DestructionVolumeDrawEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugInfo { get; set; }
	/// <summary>In Venice.</summary>
	bool DrawFps { get; set; }
	/// <summary>In Venice.</summary>
	bool DrawFpsHistogram { get; set; }
	/// <summary>In Venice.</summary>
	uint DrawFpsMethod { get; set; }
	/// <summary>In Venice.</summary>
	bool DrawInfo { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawScreenInfo { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EarlyGpuSyncEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool EdgeModelAdditionalCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EdgeModelCastShadowsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EdgeModelCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EdgeModelDepthBiasEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EdgeModelDrawBoxes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EdgeModelDrawStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int EdgeModelForceLod { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EdgeModelFrustumCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float EdgeModelLodScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint EdgeModelMaxVisibleInstanceCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EdgeModelOcclusionCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float EdgeModelScreenAreaScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EdgeModelShadowDepthBiasEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EdgeModelSpuInstancingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EdgeModelUseLodBox { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EdgeModelUseMainLodEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float EdgeModelViewDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EdgeModelsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EmittersEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EntityRenderEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool FadeEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool FadeWaitingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ForceBlurAmount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ForceFov { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForceOrthoViewEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ForceOrthoViewSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForceSquareOrthoView { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForceVSyncEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ForceWorldFadeAmount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FovMultiplier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Fullscreen { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool GcmHudEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Gen4bColorRemap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool GpuProfilerEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool GpuTextureCompressorEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint InactiveSkipFrameCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool InitialClearEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool JobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LockView { get; set; }
	/// <summary>In Warsaw.</summary>
	int MantleEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MovieVSyncEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float NearPlane { get; set; }
	/// <summary>In Warsaw.</summary>
	bool NullRendererEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool OutputBrightnessTestEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool PerfOverlayEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool PerfOverlayLatestFrameTimeEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool PerfOverlayVisible { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3CellMemoryTexturesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3FrameLocalBufferSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3FrameMainBufferSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3LinearFrameCmdBufEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3Res1280x704Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3VSyncMethod { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Ps3VideoGamma { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ResetLockedView { get; set; }
	/// <summary>In Warsaw.</summary>
	float ResolutionScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SecondaryStreamingViewEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint SplitScreenTestCase { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint SplitScreenTestViewCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint StaticModelCullJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StaticModelCullSpuJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StaticModelDrawBoxes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StaticModelDrawStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StaticModelEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StaticModelMeshesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StaticModelPartCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StaticModelPartFrustumCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StaticModelPartOcclusionCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StaticModelPartOcclusionMaxScreenArea { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StaticModelPartShadowCullEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool StaticModelSurfaceShaderTerrainAccessEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StaticModelZPassEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StereoCrosshairDampingFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StereoCrosshairMaxHitDepth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StereoCrosshairRadius { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool VSyncFlashTestEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ViewDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool XenonBufferTwoFramesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonGammaRampType { get; set; }
	/// <summary>In Warsaw.</summary>
	uint XenonLinearFrameBufferSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonPresentImmediateThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool XenonRes1280x704Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonRingBufferSize { get; set; }
}
