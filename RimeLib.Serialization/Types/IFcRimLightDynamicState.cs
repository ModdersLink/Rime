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
	/// FcRimLightDynamicState, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IFcRimLightDynamicState
	{
		/// <remarks>
		/// SpotLightDynamicState: 'FcRimLightPbrSpotLightDynamicState' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { Color: { x: 1.0, y: 1.0, z: 1.0 }, ParticleColorScale: { x: 1.0, y: 1.0, z: 1.0 }, RadiosityColorScale: { x: 1.0, y: 1.0, z: 1.0 }, IESProfile: null, HairHeroExponentialShadowPrefilterKernel: 3, DiscRadius: 0.0, CastShadows: 4, LightUnit: 0, ShadowCullDistance: 0.0, OuterAngle: 40.0, Intensity: 1500.0, ShadowFadeScreenArea: 0.0, ShadowUserSortPriority: 0.0, ShadowCullScreenArea: 0.0, ContactShadowLength: 0.025, FieldFlagChanged0: 0, ShadowMaxAngle: 150.0, ShadowNearRadius: 0.2, AttenuationOffset: 0.0, OverrideExposure: 0.0, InnerAngle: 0.0, ShadowFadeOutRange: 10.0, FadeScreenArea: 0.01, CullScreenArea: 0.005, ShadowFadeDistance: 0.0, IntensityMultiplier: 1.0, ShadowFarRadius: 0.0, CastVolumetricShadows: 4, HairHeroExponentialShadowExponent: 30.0, Dimmer: 1.0, IESMultiplier: 1.0, FadeDistance: 0.0, ShadowMask: 0, ShadowResolution: 1, ShadowDimmer: 1.0, CastContactShadows: 4, FieldFlagChanged1: 0, VolumetricScatteringIntensity: 1.0, CullDistance: 0.0, ShadowCacheUpdateCounter: 0, AttenuationRadius: 10.0, CastVolumetric: 4, ShadowCacheEnable: false, IsEnabled: true, IsFirstPerson: false, AffectDiffuse: true, AffectSpecular: true, AllowGlobalShadowCullFadeScale: true, CastContactShadowsEnable: true, CastVolumetricShadowsEnable: true, UseIESProfileAsMask: false, DoNotBakeShadowMask: false, AffectDynamicEnlighten: true, CastHairHeroShadow: false, AffectRadiosity: false, EmissiveShapeEnable: false, ReflectorEnable: false, CastShadowsEnable: true, DirectLightmapEnable: false, AllowGlobalCullFadeScale: true, ExcludedCullId: null, IncludedCullId: null } in FC25, { Color: { x: 1.0, y: 1.0, z: 1.0 }, ParticleColorScale: { x: 1.0, y: 1.0, z: 1.0 }, RadiosityColorScale: { x: 1.0, y: 1.0, z: 1.0 }, IESProfile: null, CullScreenArea: 0.005, CastContactShadows: 4, DiscRadius: 0.0, HairHeroExponentialShadowPrefilterKernel: 3, FieldFlagChanged0: 0, LightUnit: 0, Intensity: 1500.0, CastVolumetric: 4, ShadowFadeScreenArea: 0.0, OuterAngle: 40.0, ShadowResolution: 1, ShadowFarRadius: 0.0, ShadowMaxAngle: 150.0, CastRtVolumetric: 4, FieldFlagChanged1: 0, ShadowCullScreenArea: 0.0, OverrideExposure: 0.0, InnerAngle: 0.0, ShadowFadeOutRange: 10.0, ShadowCullDistance: 0.0, FadeScreenArea: 0.01, ShadowFadeDistance: 0.0, ShadowNearRadius: 0.2, ShadowUserSortPriority: 0.0, HairHeroExponentialShadowExponent: 30.0, Dimmer: 1.0, IESMultiplier: 1.0, AttenuationOffset: 0.0, IntensityMultiplier: 1.0, ShadowMask: 0, ContactShadowLength: 0.025, FadeDistance: 0.0, CastShadows: 4, ShadowDimmer: 1.0, CastRtVolumetricShadows: 4, CastVolumetricShadows: 4, CullDistance: 0.0, ShadowCacheUpdateCounter: 0, AttenuationRadius: 10.0, VolumetricScatteringIntensity: 1.0, IsFirstPerson: false, CastContactShadowsEnable: true, IsEnabled: true, AffectSpecular: true, AllowGlobalShadowCullFadeScale: true, ShadowCacheEnable: false, AffectDiffuse: true, CastVolumetricShadowsEnable: true, EmissiveShapeEnable: false, UseIESProfileAsMask: false, DoNotBakeShadowMask: false, CastShadowsEnable: true, CastHairHeroShadow: false, AffectRadiosity: false, ReflectorEnable: false, DirectLightmapEnable: false, AffectDynamicEnlighten: true, AllowGlobalCullFadeScale: true, IncludedCullId: null, ExcludedCullId: null } in FC26.<br/>
		/// </remarks>
		IFcRimLightPbrSpotLightDynamicState SpotLightDynamicState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraTransform: 'LinearTransform' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in FC25, FC26.<br/>
		/// </remarks>
		ILinearTransform CameraTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeOutAngleEnd: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float FadeOutAngleEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetHeight: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float TargetHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeOutAngleStart: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float FadeOutAngleStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToCharacter: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float DistanceToCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftRightAngleBias: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float LeftRightAngleBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt16' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		ushort FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeOutEnabled: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool FadeOutEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
