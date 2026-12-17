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

/// <summary>GlobalPostProcessSettings, in Venice, Warsaw.</summary>
public interface IGlobalPostProcessSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool BloomBlurEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	BlurFilter BloomBlurFilter { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint BloomBlurIterationCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool BloomEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool BloomFastHdrEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool BloomPyramidAttenuateEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float BloomPyramidAttenuation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool BloomPyramidEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint BloomPyramidFinalLevel { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint BloomPyramidLevelCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool BloomQuarterResEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool BlurBlendEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool BlurEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	BlurMethod BlurMethod { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Brightness { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ColorGradingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ColorGradingForceUpdateAlways { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ColorTransformEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Contrast { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	PostProcessDebugMode DebugMode { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DebugModeStep { get; set; }
	/// <summary>In Venice.</summary>
	bool DiffusionDofEnable { get; set; }
	/// <summary>In Venice.</summary>
	float DiffusionDofLuminance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DirectExposureEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	DofMethod DofMethod { get; set; }
	/// <summary>In Venice.</summary>
	bool DownsampleAverageFromBloomEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DownsampleAverageStartMipmap { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DownsampleBeforeBlurEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DownsampleLogAverageEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugInfo { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawDebugUserBrightnessLUT { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DynamicAOEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	DynamicAOMethod DynamicAOMethod { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ExposureClampEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 FilmGrainColorScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool FilmGrainEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool FilmGrainLinearFilteringEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool FilmGrainRandomEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec2 FilmGrainTextureScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 ForceBloomScale { get; set; }
	/// <summary>In Venice.</summary>
	float ForceBlurAdd { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int ForceChromostereopsisEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int ForceChromostereopsisOffset { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ForceChromostereopsisScale { get; set; }
	/// <summary>In Venice.</summary>
	float ForceDiffusionDofAperture { get; set; }
	/// <summary>In Venice.</summary>
	float ForceDiffusionDofFocalLength { get; set; }
	/// <summary>In Venice.</summary>
	float ForceDiffusionDofPlaneInFocus { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForceDofBlurAdd { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForceDofBlurFactor { get; set; }
	/// <summary>In Venice.</summary>
	float ForceDofBlurFilterDeviation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int ForceDofEnable { get; set; }
	/// <summary>In Venice.</summary>
	float ForceDofFarDistanceScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ForceDofFocusDistance { get; set; }
	/// <summary>In Venice.</summary>
	float ForceDofNearDistanceScale { get; set; }
	/// <summary>In Venice.</summary>
	float ForceDofScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ForceExposure { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForceIronsightsDofActive { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForceLensScopeActive { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ForceMiddleGray { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForceSimpleDofBlurMax { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForceSimpleDofFarEnd { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForceSimpleDofFarStart { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForceSimpleDofNearEnd { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForceSimpleDofNearStart { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForceSpriteDofBlurMax { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForceSpriteDofFarEnd { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForceSpriteDofFarStart { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForceSpriteDofNearEnd { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForceSpriteDofNearStart { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int ForceTonemapMethod { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec4 ForceVignetteColor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ForceVignetteExponent { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec2 ForceVignetteScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HbaoBilateralBlurCsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HbaoBilateralBlurEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint HbaoBilateralBlurRadius { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HbaoBilateralBlurSharpness { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HbaoDirCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int HbaoForceVendor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HbaoGaussianBlurEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HbaoGaussianBlurHalfResEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	BlurFilter HbaoGaussianBlurSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HbaoHalfResDepthEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HbaoHalfResEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HbaoMaxFootprintRadius { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint HbaoQuality { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint HbaoRandomDirVariationCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint HbaoRandomTextureWidth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HbaoStepCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint HbaoTemporalFilterDebugMode { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HbaoTemporalFilterEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint HbaoTemporalFilterMaxNumFrames { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HbaoTemporalFilterThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HbaoTemporalFilterThreshold2 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HbaoVectorizedEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HdrBloomEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HdrBlurEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Hue { get; set; }
	/// <summary>In Warsaw.</summary>
	BlurFilter IronsightsBlurFilter { get; set; }
	/// <summary>In Warsaw.</summary>
	BlurFilter IronsightsBlurFilter720p { get; set; }
	/// <summary>In Warsaw.</summary>
	float IronsightsCoCScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IronsightsDofEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint IronsightsDofResolutionFactor { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IronsightsDofShareBloomDownsample { get; set; }
	/// <summary>In Warsaw.</summary>
	float IronsightsHDRCompression { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LUTGammaB { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LUTGammaCurbOffset { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LUTGammaG { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LUTGammaR { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ldr16BitBloomEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LdrBloomRange { get; set; }
	/// <summary>In Warsaw.</summary>
	float LensScopeColorScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool LensScopeEnable { get; set; }
	/// <summary>In Venice.</summary>
	float LensScopeFilterColorScale { get; set; }
	/// <summary>In Venice.</summary>
	bool LensScopeFilterEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool OverrideIronsightsDofCircleBlur { get; set; }
	/// <summary>In Warsaw.</summary>
	float OverrideIronsightsDofCircleDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	bool OverrideIronsightsDofParams { get; set; }
	/// <summary>In Warsaw.</summary>
	float OverrideIronsightsFocalDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	float OverrideIronsightsHipFade { get; set; }
	/// <summary>In Warsaw.</summary>
	float OverrideIronsightsStartFade { get; set; }
	/// <summary>In Venice.</summary>
	bool Ps3BackBufferAsLdrTargetEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3CompressedRenderTargetsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3EdgeMlaaAbsoluteThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3EdgeMlaaCopyOnly { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3EdgeMlaaEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3EdgeMlaaGpuBlockEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3EdgeMlaaJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3EdgeMlaaJobPriority { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3EdgeMlaaRelativeEdgeDetection { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Ps3EdgeMlaaShowEdges { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3EdgeMlaaThresholdBase { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3EdgeMlaaThresholdFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3TiledBloomMipmapCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3TiledFloatMipmapCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Ps3TiledLdrMipmapCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuarterDownsamplingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Saturation { get; set; }
	/// <summary>In Warsaw.</summary>
	uint SpriteDofActiveLayer { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SpriteDofBuffer32bitEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpriteDofDepthDiscontinuityThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SpriteDofDepthFilterEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SpriteDofEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpriteDofEnergyScaler { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SpriteDofHalfResolutionEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpriteDofInfocusMultiplier { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SpriteDofInstancingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpriteDofMaxBlurScale { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpriteDofMergeColorThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SpriteDofMergeEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpriteDofMergeRadiusThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpriteDofMinRadiusLayer1 { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpriteDofMinradiusLayer2 { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SsaoBlurEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	int SubSurfaceScatteringSampleCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float UIBrightnessNorm { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float UserBrightnessAddScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UserBrightnessLUTEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float UserBrightnessMax { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float UserBrightnessMin { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float UserBrightnessMulScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VignetteEnable { get; set; }
}
