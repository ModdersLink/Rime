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
	/// StrandHairAppearanceRecipePart, declared in FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IStrandHairAppearanceRecipePart :
		IAppearanceRecipePart
	{
		/// <remarks>
		/// BindAssetOverrideParams: 'StrandHairBindAssetParams' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { TipColor: { x: 0.0, y: 0.0, z: 0.0 }, RootColor: { x: 0.0, y: 0.0, z: 0.0 }, AccentColor: { x: 0.5, y: 0.5, z: 0.5 }, AccentMaskTexture: null, RootThicknessTexture: null, TipColorTexture: null, RootColorTexture: null, StrandWidthTexture: null, RootToTipBlendStart: 0.0, IBLRoughness: 0.8, PrecomputedShadowsScale: 1.0, StrandDecimationScale: 1.0, ColorBlendOffsetRandomization: 0.2, AccentColorRandomization: 0.0, PrecomputedHairCountBias: 0.0, MultipleScatteringScale: 1.0, DOMSelfShadowDensity: 0.5, SunShadowModel: 6, EccentricityRandomization: 0.0, StrandShadingRate: 0, Eccentricity: 0.0, RadialSmoothness: 0.5, Smoothness: 0.6, RadiusHeroShadow: -1.0, RootToTipBlendEnd: 1.0, Shift: 0.3, EnvironmentLightingForwardScatteringScale: 1.0, PrecomputedHairCountScale: 1.0, PrecomputedSelfShadowDensity: 75.0, IBLHairCountMultiplier: 5.0, IBLShadowingBoost: 1.3, LocalLightSelfShadowDensity: 0.5, AccentColorProportion: 0.0, StrandShadingCapacity: 32, PrecomputedShadowsBias: 0.0, EnableIBLTransmittance: false, EnvironmentLightingEnable: false, EnablePrecomputedShadows: true, EnableHeroShadow: true, CastShadows: true, EnablePrecomputedHairCount: false, ApplyIndirectSkinLighting: false } in FC25, { TipColor: { x: 0.0, y: 0.0, z: 0.0 }, AccentColor: { x: 0.5, y: 0.5, z: 0.5 }, RootColor: { x: 0.0, y: 0.0, z: 0.0 }, AccentMaskTexture: null, RootThicknessTexture: null, ShaderKey: 0, TipColorTexture: null, RootColorTexture: null, StrandWidthTexture: null, EccentricityRandomization: 0.0, AccentColorRandomization: 0.0, StrandDecimationScale: 1.0, RootToTipBlendStart: 0.0, PrecomputedSelfShadowDensity: 75.0, PrecomputedHairCountBias: 0.0, IBLHairCountMultiplier: 5.0, MultipleScatteringScale: 1.0, Smoothness: 0.6, DOMSelfShadowDensity: 0.5, EnvironmentLightingForwardScatteringScale: 1.0, ColorBlendOffsetRandomization: 0.2, PrecomputedShadowsBias: 0.0, Eccentricity: 0.0, RadialSmoothness: 0.5, SunShadowModel: 5, RadiusHeroShadow: -1.0, RootToTipBlendEnd: 1.0, Shift: 0.3, StrandShadingCapacity: 32, PrecomputedHairCountScale: 1.0, IBLShadowingBoost: 1.3, IBLRoughness: 0.8, LocalLightSelfShadowDensity: 0.5, AccentColorProportion: 0.0, StrandShadingRate: 0, PrecomputedShadowsScale: 1.0, EnableHeroShadow: true, ApplyIndirectSkinLighting: false, CastShadows: true, EnvironmentLightingEnable: false, EnablePrecomputedHairCount: false, EnablePrecomputedShadows: true, EnableIBLTransmittance: false } in FC26, { RootColor: { X: 0.0, Y: 0.0, Z: 0.0 }, TipColor: { X: 0.0, Y: 0.0, Z: 0.0 }, AccentColor: { X: 0.5, Y: 0.5, Z: 0.5 }, ShaderKey: 0, RootColorTexture: null, RootThicknessTexture: null, StrandWidthTexture: null, TipColorTexture: null, AccentMaskTexture: null, MultipleScatteringScale: 1.0, EnvironmentLightingForwardScatteringScale: 1.0, AccentColorProportion: 0.0, Eccentricity: 0.0, EccentricityRandomization: 0.0, PrecomputedHairCountBias: 0.0, StrandShadingCapacity: 32, RootToTipBlendStart: 0.0, PrecomputedShadowsBias: 0.0, LocalLightSelfShadowDensity: 0.5, SunShadowModel: 2, DOMSelfShadowDensity: 0.5, StrandDecimationScale: 1.0, StrandShadingRate: 0, RadiusHeroShadow: -1.0, Shift: 0.3, PrecomputedSelfShadowDensity: 75.0, RootToTipBlendEnd: 1.0, PrecomputedShadowsScale: 1.0, ColorBlendOffsetRandomization: 0.2, PrecomputedHairCountScale: 1.0, Smoothness: 0.6, AccentColorRandomization: 0.0, RadialSmoothness: 0.5, EnablePrecomputedHairCount: false, EnablePrecomputedShadows: true, ApplyIndirectSkinLighting: false, EnvironmentLightingEnable: false, CastShadows: true, EnableHeroShadow: true } in Glacier, { AccentColor: { x: 0.5, y: 0.5, z: 0.5 }, RootThicknessTexture: null, TipColorTexture: null, RootColorTexture: null, StrandWidthTexture: null, AccentMaskTexture: null, AccentColorProportion: 0.0, MultipleScatteringScale: 1.0, LocalLightSelfShadowDensity: 0.5, ColorBlendOffsetRandomization: 0.2, RootToTipBlendEnd: 1.0, EccentricityRandomization: 0.0, RadialSmoothness: 0.5, SunShadowModel: 3, RadiusHeroShadow: -1.0, Shift: 0.3, Smoothness: 0.6, AccentColorRandomization: 0.0, StrandDecimationScale: 1.0, DOMSelfShadowDensity: 0.5, RootToTipBlendStart: 0.0, Eccentricity: 0.0, EnableHeroShadow: true, CastShadows: true } in Madden25, { TipColor: { x: 0.0, y: 0.0, z: 0.0 }, RootColor: { x: 0.0, y: 0.0, z: 0.0 }, AccentColor: { x: 0.5, y: 0.5, z: 0.5 }, TipColorTexture: null, RootColorTexture: null, RootThicknessTexture: null, AccentMaskTexture: null, StrandWidthTexture: null, ShaderKey: 0, MultipleScatteringScale: 1.0, RadiusHeroShadow: -1.0, StrandDecimationScale: 1.0, Shift: 0.3, LocalLightSelfShadowDensity: 0.5, PrecomputedShadowsBias: 0.0, PrecomputedSelfShadowDensity: 75.0, AccentColorProportion: 0.0, ColorBlendOffsetRandomization: 0.2, RootToTipBlendEnd: 1.0, RadialSmoothness: 0.5, AccentColorRandomization: 0.0, EccentricityRandomization: 0.0, PrecomputedHairCountScale: 1.0, StrandShadingRate: 0, PrecomputedHairCountBias: 0.0, StrandShadingCapacity: 32, RootToTipBlendStart: 0.0, Smoothness: 0.6, SunShadowModel: 2, PrecomputedShadowsScale: 1.0, Eccentricity: 0.0, EnvironmentLightingForwardScatteringScale: 1.0, DOMSelfShadowDensity: 0.5, CastShadows: true, EnablePrecomputedHairCount: false, ApplyIndirectSkinLighting: false, EnvironmentLightingEnable: false, EnableHeroShadow: true, EnablePrecomputedShadows: true } in Madden26.<br/>
		/// </remarks>
		IStrandHairBindAssetParams BindAssetOverrideParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullingMeshResourceIndex: 'Int32' in FC25, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: -1 in FC25, Madden25.<br/>
		/// </remarks>
		int CullingMeshResourceIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccentMaskTextureResourceIndex: 'Int32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: -1 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int AccentMaskTextureResourceIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootColorTextureResourceIndex: 'Int32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: -1 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int RootColorTextureResourceIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrandWidthTextureResourceIndex: 'Int32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: -1 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int StrandWidthTextureResourceIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootThicknessTextureResourceIndex: 'Int32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: -1 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int RootThicknessTextureResourceIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TipColorTextureResourceIndex: 'Int32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: -1 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int TipColorTextureResourceIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
