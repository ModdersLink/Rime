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
	/// RaytraceAoSettingsDDF, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IRaytraceAoSettingsDDF
	{
		/// <remarks>
		/// Temporal: 'DynamicAoTemporalSettings' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { DrawDebugMode: 0, DisocclusionRejectionFactor: 0.0, Responsiveness: 1.0, VarianceNeighborhoodMinSize: 0.1, VarianceNeighborhoodStrength: 4.75, DisocclusionRejectionBinaryThreshold: 0.6, AaQuality: 1, DrawDebugAccumulationCount: 32, DepthRejectionThreshold: 10.0, VarianceNeighborhoodMaxVelocity: 0.08, MotionSharpeningFactor: 3.0, AntiflickerStrength: 5.0, DrawDebugMaxDistance: 0.1, DisocclusionRejectionDepthEnable: true, PreBlur: true, DisocclusionRejectionStencilIdEnable: true, FilterEnable: true, DrawDebugEnable: false, VarianceNeighborhoodEnable: true, HistorySharpening: false } in Dingo, { DrawDebugMode: 0, DisocclusionRejectionFactor: 0.0, VarianceNeighborhoodMinSize: 0.1, VarianceNeighborhoodStrength: 4.75, DisocclusionRejectionBinaryThreshold: 0.6, MotionSharpeningFactor: 3.0, DrawDebugMaxDistance: 0.1, AaQuality: 1, Responsiveness: 1.0, AntiFlickerStrength: 5.0, DepthRejectionThreshold: 10.0, VarianceNeighborhoodMaxVelocity: 0.08, DrawDebugAccumulationCount: 32, PreBlur: true, DisocclusionRejectionStencilIdEnable: true, FilterEnable: true, DrawDebugEnable: false, HistorySharpening: false, VarianceNeighborhoodEnable: true, DisocclusionRejectionDepthEnable: true } in Dingo_1.0.32.5, { DrawDebugMode: 0, AaQuality: 1, DrawDebugAccumulationCount: 32, MotionSharpeningFactor: 3.0, DrawDebugMaxDistance: 0.1, Responsiveness: 1.0, DisocclusionRejectionFactor: 0.0, VarianceNeighborhoodMaxVelocity: 0.08, VarianceNeighborhoodStrength: 4.75, AntiflickerStrength: 5.0, DepthRejectionThreshold: 10.0, VarianceNeighborhoodMinSize: 0.1, DisocclusionRejectionBinaryThreshold: 0.6, DrawDebugEnable: false, HistorySharpening: false, FilterEnable: true, VarianceNeighborhoodEnable: true, PreBlur: true, DisocclusionRejectionStencilIdEnable: true, DisocclusionRejectionDepthEnable: true } in FC25, FC26, Madden25, Madden26, { VarianceNeighborhoodStrength: 4.75, DrawDebugMaxDistance: 0.1, DisocclusionRejectionBinaryThreshold: 0.6, AaQuality: 1, DepthRejectionThreshold: 10.0, VarianceNeighborhoodMinSize: 0.1, DisocclusionRejectionFactor: 0.0, MotionSharpeningFactor: 3.0, DrawDebugMode: 0, DrawDebugAccumulationCount: 32, Responsiveness: 1.0, VarianceNeighborhoodMaxVelocity: 0.08, AntiFlickerStrength: 5.0, FilterEnable: true, DisocclusionRejectionDepthEnable: true, DrawDebugEnable: false, HistorySharpening: false, DisocclusionRejectionStencilIdEnable: true, VarianceNeighborhoodEnable: true, PreBlur: true } in Glacier, { AaQuality: 1, VarianceNeighborhoodMaxVelocity: 0.08, DrawDebugMaxDistance: 0.1, VarianceNeighborhoodMinSize: 0.1, DisocclusionRejectionBinaryThreshold: 0.6, Responsiveness: 1.0, DepthRejectionThreshold: 10.0, DrawDebugMode: 0, AntiflickerStrength: 5.0, DrawDebugAccumulationCount: 32, VarianceNeighborhoodStrength: 4.75, DisocclusionRejectionFactor: 0.0, MotionSharpeningFactor: 3.0, PreBlur: true, DisocclusionRejectionDepthEnable: true, FilterEnable: true, DrawDebugEnable: false, DisocclusionRejectionStencilIdEnable: true, VarianceNeighborhoodEnable: true, HistorySharpening: false } in Morrison.<br/>
		/// </remarks>
		IDynamicAoTemporalSettings Temporal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blur: 'DynamicAoBlurSettings' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { EdgeBlurType: 3, NormalInfluence: 1.0, BilateralBlurSharpness: 4.0, BilateralBlurRadius: 8, EdgeBlurGroups: 1, NormalEnable: true, BilateralBlurEnable: true, HalfResEnable: false, UpscaleEnable: false, EdgeBlurEnable: true } in Dingo, { BilateralBlurRadius: 8, NormalInfluence: 1.0, EdgeBlurGroups: 1, BilateralBlurSharpness: 4.0, EdgeBlurType: 3, EdgeBlurEnable: true, HalfResEnable: false, UpscaleEnable: false, NormalEnable: true, BilateralBlurEnable: true } in Dingo_1.0.32.5, { NormalInfluence: 1.0, EdgeBlurType: 3, BilateralBlurSharpness: 4.0, EdgeBlurGroups: 1, BilateralBlurRadius: 8, BilateralBlurEnable: true, EdgeBlurEnable: true, UpscaleEnable: false, NormalEnable: true, HalfResEnable: false } in FC25, FC26, Madden25, Madden26, { EdgeBlurType: 3, BilateralBlurRadius: 8, EdgeBlurGroups: 1, BilateralBlurSharpness: 4.0, NormalInfluence: 1.0, EdgeBlurEnable: true, BilateralBlurEnable: true, HalfResEnable: false, NormalEnable: true, UpscaleEnable: false } in Glacier, { NormalInfluence: 1.0, EdgeBlurType: 3, EdgeBlurGroups: 1, BilateralBlurSharpness: 4.0, BilateralBlurRadius: 8, UpscaleEnable: false, BilateralBlurEnable: true, NormalEnable: true, EdgeBlurEnable: true, HalfResEnable: false, FullResHBAOHalfResRTAO: false } in Morrison.<br/>
		/// </remarks>
		IDynamicAoBlurSettings Blur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayBias: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.0001 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float RayBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SortingMethod: 'RaytraceAoSortingMethod' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 2 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		RaytraceAoSortingMethod SortingMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayLength: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 1.5 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float RayLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayOriginDistanceFactor: 'Float32' in Dingo, Dingo_1.0.32.5, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Madden26.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5, Madden26.<br/>
		/// </remarks>
		float RayOriginDistanceFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResampleNormalWeightFactor: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.85 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float ResampleNormalWeightFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendMultiply: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float BlendMultiply
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObscuranceMethod: 'RaytraceAoObscuranceMethod' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		RaytraceAoObscuranceMethod ObscuranceMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HardwareRayTerminationThreshold: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float HardwareRayTerminationThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendContrast: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float BlendContrast
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HardwareRayMaxAllocationRate: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float HardwareRayMaxAllocationRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResampleDepthWeightFactor: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.025 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float ResampleDepthWeightFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResampleCount: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 8 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint ResampleCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImportanceBalance: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.9 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float ImportanceBalance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Quality: 'RaytraceAoQuality' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 2 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		RaytraceAoQuality Quality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistance: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 800.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SSGeoThickness: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.15 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float SSGeoThickness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendLighten: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float BlendLighten
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HybridMethod: 'RaytraceAoHybridMethod' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		RaytraceAoHybridMethod HybridMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SamplingMethod: 'RaytraceAoSamplingMethod' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		RaytraceAoSamplingMethod SamplingMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AsyncEnable: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool AsyncEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugEnable: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool DebugEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlphaTestedGeometryEnable: 'Boolean' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool AlphaTestedGeometryEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InlineTracingEnable: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool InlineTracingEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideVEEnable: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool OverrideVEEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenSpaceCombine: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool ScreenSpaceCombine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
