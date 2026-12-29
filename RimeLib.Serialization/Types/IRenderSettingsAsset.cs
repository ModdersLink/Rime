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
	/// RenderSettingsAsset, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface IRenderSettingsAsset :
		IAsset
	{
		/// <remarks>
		/// DramaMultiplier: 'Vec3' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Madden26.<br/>
		/// </remarks>
		IVec3 DramaMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodGroupOverride: 'MeshLodGroup' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IMeshLodGroup? LodGroupOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewModeConfigName: 'CString' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: "MaddenDefault" in Madden26.<br/>
		/// </remarks>
		string ViewModeConfigName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResolutionTarget: 'ExtendedQualityScalableInt' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { VeryLow: 1080, Low: 1080, Medium: 1080, High: 2160, Ultra: 2160, SuperUltra: 2160 } in Madden26.<br/>
		/// </remarks>
		IExtendedQualityScalableInt ResolutionTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicResolutionMin: 'ExtendedQualityScalableInt' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { VeryLow: 1080, Low: 1080, Medium: 1080, High: 2160, Ultra: 2160, SuperUltra: 2160 } in Madden26.<br/>
		/// </remarks>
		IExtendedQualityScalableInt DynamicResolutionMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicResolutionPaddingPercentage: 'ExtendedQualityScalableFloat' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { VeryLow: 0.0, Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, SuperUltra: 0.0 } in Madden26.<br/>
		/// </remarks>
		IExtendedQualityScalableFloat DynamicResolutionPaddingPercentage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodScale: 'ExtendedQualityScalableFloat' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { VeryLow: 1.0, Low: 1.0, Medium: 1.0, High: 1.0, Ultra: 1.0, SuperUltra: 1.0 } in Madden26.<br/>
		/// </remarks>
		IExtendedQualityScalableFloat LodScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrowdLodScale: 'ExtendedQualityScalableFloat' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { VeryLow: 0.5, Low: 0.5, Medium: 1.0, High: 1.0, Ultra: 2.0, SuperUltra: 2.0 } in Madden26.<br/>
		/// </remarks>
		IExtendedQualityScalableFloat CrowdLodScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLightShadowResolutionUltra: 'QualityScalableInt' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 2048, Medium: 2048, High: 2048, Ultra: 2048 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableInt LocalLightShadowResolutionUltra
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfAbTextureSampleCount: 'QualityScalableUint' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 2048, Medium: 2048, High: 2048, Ultra: 2048 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableUint AfAbTextureSampleCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowmapSliceCount: 'QualityScalableInt' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 1, Medium: 1, High: 1, Ultra: 1 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableInt ShadowmapSliceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrassPatchWidthScale: 'QualityScalableFloat' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 1.0, Medium: 1.0, High: 1.0, Ultra: 1.0 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableFloat GrassPatchWidthScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowMasksFilterType: 'QualityScalableShadowFilterType' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 0, Medium: 0, High: 0, Ultra: 0 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableShadowFilterType ShadowMasksFilterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigamateFaceThreshold: 'QualityScalableFloat' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 12.0, Medium: 12.0, High: 12.0, Ultra: 12.0 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableFloat RigamateFaceThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrassMinScreenSpaceAreaBetweenGeomBladesMultiplier: 'QualityScalableFloat' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 1.0, Medium: 1.0, High: 1.0, Ultra: 1.0 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableFloat GrassMinScreenSpaceAreaBetweenGeomBladesMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AtlasShadowmapsCullExpansion: 'QualityScalableFloat' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 2.0, Medium: 2.0, High: 2.0, Ultra: 2.0 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableFloat AtlasShadowmapsCullExpansion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicAoMethod: 'QualityScalableAo' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Ultra: 0, Low: 0, Med: 0, High: 0 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableAo DynamicAoMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowPriorityHairStrandCountThreshold: 'QualityScalableUint' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 1500, Medium: 1500, High: 1500, Ultra: 1500 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableUint LowPriorityHairStrandCountThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FogQualityLevel: 'QualityScalableQualityLevel' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 1, Medium: 1, High: 1, Ultra: 1 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableQualityLevel FogQualityLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerformancePriorityAdjustmentTarget: 'QualityScalableInt' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 5, Medium: 5, High: 5, Ultra: 5 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableInt PerformancePriorityAdjustmentTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigamateQualityLevel: 'QualityScalableQualityLevel' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 3, Medium: 3, High: 3, Ultra: 3 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableQualityLevel RigamateQualityLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CastRTWShadowQualityLevel: 'QualityScalableQualityLevel' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 2, Medium: 2, High: 2, Ultra: 2 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableQualityLevel CastRTWShadowQualityLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLightShadowAtlasSlotResolution: 'QualityScalableInt' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 512, Medium: 512, High: 512, Ultra: 512 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableInt LocalLightShadowAtlasSlotResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowFilterType: 'QualityScalableShadowFilterType' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 3, Medium: 3, High: 3, Ultra: 3 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableShadowFilterType ShadowFilterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderFPS: 'QualityScalableFloat' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 60.0, Medium: 60.0, High: 60.0, Ultra: 60.0 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableFloat RenderFPS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemporalUpsamplerQualityLevel: 'QualityScalableInt' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 1, Medium: 1, High: 1, Ultra: 1 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableInt TemporalUpsamplerQualityLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumetricParticipatingMediaCameraDepth: 'QualityScalableFloat' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 1024.0, Medium: 1024.0, High: 1024.0, Ultra: 1024.0 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableFloat VolumetricParticipatingMediaCameraDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VFXQualityLevel: 'QualityScalableQualityLevel' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 2, Medium: 2, High: 2, Ultra: 2 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableQualityLevel VFXQualityLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowCascadeSplitDistance1: 'QualityScalableFloat' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: 4.5, Medium: 4.5, High: 4.5, Ultra: 4.5 } in Madden26.<br/>
		/// </remarks>
		IQualityScalableFloat ShadowCascadeSplitDistance1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofMode: 'DofMode' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		DofMode DofMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CircularDofFarBlendingSpeed: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden26.<br/>
		/// </remarks>
		float CircularDofFarBlendingSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LetterBoxScale: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0.75 in Madden26.<br/>
		/// </remarks>
		float LetterBoxScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalMapChaseLerpMultiplier: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden26.<br/>
		/// </remarks>
		float NormalMapChaseLerpMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CircularDofNearBlendingSpeed: 'Float32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden26.<br/>
		/// </remarks>
		float CircularDofNearBlendingSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicResolutionScaleEnable: 'ExtendedQualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { VeryLow: false, Low: false, Medium: false, High: false, Ultra: false, SuperUltra: false } in Madden26.<br/>
		/// </remarks>
		IExtendedQualityScalableBool DynamicResolutionScaleEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslucencyAutoThicknessEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool TranslucencyAutoThicknessEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DxShadowmap16BitEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool DxShadowmap16BitEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLightShadowEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool LocalLightShadowEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicAOEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool DynamicAOEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowmapRectilinearWarpEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool ShadowmapRectilinearWarpEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowmapFixedMovementEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool ShadowmapFixedMovementEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BloomEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool BloomEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawTransparentDecal: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool DrawTransparentDecal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenSpaceContactShadowsEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool ScreenSpaceContactShadowsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CircularDofEnableHighRes: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool CircularDofEnableHighRes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionBlurEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool MotionBlurEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CircularDofEnableFarBlurHighQuality: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool CircularDofEnableFarBlurHighQuality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLightShadowCacheEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool LocalLightShadowCacheEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkyCelestialEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool SkyCelestialEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CircularDofEnableAntiBanding: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool CircularDofEnableAntiBanding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FogEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool FogEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrassEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool GrassEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalVolumeEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool DecalVolumeEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HalfResAOEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool HalfResAOEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlanarReflectionsEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool LocalPlanarReflectionsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemporalUpsamplerEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool TemporalUpsamplerEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenSpaceReflectionsEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool ScreenSpaceReflectionsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistortionEnable: 'QualityScalableBool' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Madden26.<br/>
		/// </remarks>
		IQualityScalableBool DistortionEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HdrToSdrScreenGrabEnable: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool HdrToSdrScreenGrabEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnlightenEnable: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: true in Madden26.<br/>
		/// </remarks>
		bool EnlightenEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCustomLodDetermination: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool UseCustomLodDetermination
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LetterBoxEnable: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool LetterBoxEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysLetterboxFullscreenMovies: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool AlwaysLetterboxFullscreenMovies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistantShadowCacheEnable: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool DistantShadowCacheEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistantShadowCacheMixWithCascades: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool DistantShadowCacheMixWithCascades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowmapFixedViewScaledBiasEnable: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool ShadowmapFixedViewScaledBiasEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
