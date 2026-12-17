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

/// <summary>ShaderSystemSettings, in Venice, Warsaw.</summary>
public interface IShaderSystemSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool AlphaBlendEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool BoneConstantOptimizationEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ClipPlanesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DatabaseLoadingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 DebugNonFiniteColor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DepthEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DepthTestEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DepthWriteEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DispatchDirectEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DispatchExecuteEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DispatchPrepareBlockEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int DispatchPrepareJobCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DispatchSetupJobEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float DistortionMaxValueScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawAdvancedStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawCallEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DrawCallMultiplier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawInlineBlocks { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawInstancedBlocks { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawNonInstancedBlocks { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawNonStreamedTextureBlocks { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawOpaque { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawOpaqueAlphaTest { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawOpaqueAlphaTestSimple { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawStreamedTextureBlocks { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawTileClassifiedBlocks { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawTransparent { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawTransparentDecal { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawTransparentDepth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawZOnly { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DxBatchedSamplerStatesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DxBatchedTexturesEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DxConstantBufferMethod { get; set; }
	/// <summary>In Venice.</summary>
	bool DxDelayedShaderLoadingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DxDispatchAsync { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DxDispatchJobBlocksPerCommandList { get; set; }
	/// <summary>In Venice.</summary>
	int DxDispatchJobCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DxDispatchJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DxDispatchJobMinBlockCount { get; set; }
	/// <summary>In Venice.</summary>
	uint DxFrameVertexBufferPoolSize { get; set; }
	/// <summary>In Venice.</summary>
	uint DxInstancingBufferHandlingMethod { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DxInstancingBufferMethod { get; set; }
	/// <summary>In Venice.</summary>
	uint DxMaxInstanceCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DxMaxInstructionCount { get; set; }
	/// <summary>In Venice.</summary>
	bool DxMultisampleEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DxNullContextEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool DxParallelShaderLoadingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DxPsExternalConstantBufferSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DxPsFunctionConstantBufferSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DxSamplerStatesEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool DxStatesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DxTransparencySupersamplingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DxVsExternalConstantBufferSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DxVsFunctionConstantBufferSize { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ExternalConstantsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool FlushEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForceDoubleSided { get; set; }
	/// <summary>In Warsaw.</summary>
	int ForceMaxAnisotropy { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForcePointFiltering { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint FrameMemoryBufferSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool GcmReplayMarkersEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Gen4aPlacementConstantBufferEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LogEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MantleDispatchAsyncEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MantleDispatchJobBlockSize { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MantleDispatchJobEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MantleDispatchJobMinBlockCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MantlePrimePipelinesEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MantleReZEnable { get; set; }
	/// <summary>In Venice.</summary>
	uint MaxAnisotropy { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxAnisotropyHigh { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxAnisotropyLow { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxAnisotropyMedium { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxAnisotropyUltra { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxInstanceCount { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxMipmap { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinMipmap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MipmapBias { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MultisampleEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OnDemandBuildingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OnDemandMonitoringEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool OnDemandPrimingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool OrbisDispatchAsync { get; set; }
	/// <summary>In Warsaw.</summary>
	uint OrbisDispatchJobBlockSize { get; set; }
	/// <summary>In Warsaw.</summary>
	int OrbisDispatchJobCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint OrbisDispatchJobMinBlockCount { get; set; }
	/// <summary>In Warsaw.</summary>
	float OrbisDispatchYieldGranularity { get; set; }
	/// <summary>In Warsaw.</summary>
	string OrbisPm4DisasmDispatch { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint OverdrawMaxLayerCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ParallelShaderLoadingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PixBlockEventsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PixelConstantRedundancyCheckingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PixelConstantsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3CmdBufClearEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3CmdBufVertexShaderInlineEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3DispatchBlocksPerJob { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3DispatchFrameBlockEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3DispatchJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3DispatchJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3DispatchJobPriority { get; set; }
	/// <summary>In Venice.</summary>
	uint Ps3DispatchJobSpuCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Ps3DispatchOnlyJob { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3DispatchPrepareSpuJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3DispatchSetupSpuJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3DispatchSpuBufferLinkingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float Ps3DispatchYieldAggressiveGranularity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Ps3DispatchYieldGranularity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3DrawBlockCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3DrawEdgeGeometryEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3DrawNonEdgeGeometryEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool Ps3FinishEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool Ps3FlushEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3FrameGpuWaitEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3GeometryDebugRenderEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3GeometryJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3GeometryJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3GeometryJobPriority { get; set; }
	/// <summary>In Venice.</summary>
	uint Ps3GeometryJobSpuCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3GeometryJobWithoutDispatchJobEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float Ps3GeometryYieldAggressiveGranularity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Ps3GeometryYieldGranularity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3MaxMipmap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3MinMipmap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3PartitionClipPlaneCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3PartitionFrustumCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3PartitionVolumeCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3PixelShaderHashStoreEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3PixelShaderRedundancyCheckingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3SCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3SpuClipPlaneRejectEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3SpuCullVolumesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3SpuInstancingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3SpuYieldingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3TriangleBackfaceCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3TriangleCull1BoneSkinningEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3TriangleCull4BoneSkinningEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3TriangleCullDoubleSidedEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3TriangleCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3TriangleCullZPassEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3TriangleFrustumCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3TrianglePartCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3TxpDemotionEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3ZCullBehindLimit { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3ZCullEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3ZCullInFrontLimit { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PseudoInstancingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ShaderPixScopeEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	QualityLevel ShaderQualityLevel { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SimplePixelShaderEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SimpleTextureFilteringEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SimpleTexturesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SimpleVertexShaderEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SingleFrameBlockLogEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SingleFrameLogEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SingleFrameLogOverwrite { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SinglePrimitiveEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SortBlocksEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StatesEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StencilEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float SubSurfaceScatteringMaxWidth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TextureGammaCorrectionEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TileClassificationEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool VertexConstantRedundancyCheckingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool VertexConstantsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool XenonDispatchAsyncCmdBufEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool XenonDispatchBlockOnCmdBufEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonDispatchBlocksPerJob { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonDispatchCmdBufferSegmentSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonDispatchCmdBufferSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonDispatchJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool XenonDispatchJobEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint XenonDispatchJobPriority { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonDispatchMinJobBlockCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int XenonDispatchOnlyJob { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool XenonHiZEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint XenonTrilinearThreshold { get; set; }
	/// <summary>In Venice.</summary>
	uint ZOnlyMaxAnisotropy { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ZeroViewportEnable { get; set; }
}
