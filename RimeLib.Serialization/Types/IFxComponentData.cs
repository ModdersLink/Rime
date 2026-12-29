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
	/// FxComponentData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IFxComponentData :
		IGameComponentData
	{
		/// <summary>
		/// The type of FxComponentData.OnCollision, which differs between games.
		/// </summary>
		/// <remarks>
		/// OnCollisionDelegate: 'OnCollisionDelegate' from Excalibur.<br/>
		/// IFunctionDelegateRef: 'FunctionDelegateRef' from Roboto.<br/>
		/// </remarks>
		public union OnCollisionUnion(OnCollisionDelegate, IFunctionDelegateRef);

		/// <summary>
		/// The type of FxComponentData.OnHeadlightColorChange, which differs between games.
		/// </summary>
		/// <remarks>
		/// OnHeadlightColorDelegate: 'OnHeadlightColorDelegate' from Excalibur.<br/>
		/// IFunctionDelegateRef: 'FunctionDelegateRef' from Roboto.<br/>
		/// </remarks>
		public union OnHeadlightColorChangeUnion(OnHeadlightColorDelegate, IFunctionDelegateRef);

		/// <remarks>
		/// FacingColor: 'Vec4' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec4 FacingColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultHeadlightsColor: 'Vec3' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: { x: 0.488, y: 0.777, z: 1.0 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IVec3 DefaultHeadlightsColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SharpFlameCustomizationOptions: 'NosFlameCustomizationOptionList' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		INosFlameCustomizationOptionList? SharpFlameCustomizationOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundTexture: 'RaceGroundTextureAsset' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IRaceGroundTextureAsset? GroundTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnCollision: 'OnCollisionDelegate' in Excalibur, 'FunctionDelegateRef' in Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// Default: { TypeInfo: null } in Roboto.<br/>
		/// </remarks>
		OnCollisionUnion OnCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExhaustEffects: 'RaceVehicleEffectSet[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehicleEffectSet?> ExhaustEffects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultNosPop: 'NosPopCustomization' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		INosPopCustomization? DefaultNosPop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TireBurstEffect: 'EffectBlueprint' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IEffectBlueprint? TireBurstEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultNosFlame: 'NosFlameCustomization' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		INosFlameCustomization? DefaultNosFlame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerCameraEffect: 'EffectBlueprint' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IEffectBlueprint? PlayerCameraEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnHeadlightColorChange: 'OnHeadlightColorDelegate' in Excalibur, 'FunctionDelegateRef' in Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// Default: { TypeInfo: null } in Roboto.<br/>
		/// </remarks>
		OnHeadlightColorChangeUnion OnHeadlightColorChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NosPopCustomizationOptions: 'NosPopCustomizationOptionList' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		INosPopCustomizationOptionList? NosPopCustomizationOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DriftThreshold: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.1 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float DriftThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtRainFadeLimit: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.5 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float DirtRainFadeLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DustRainFadeSpeed: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.0001 in Excalibur, Roboto, 0.01 in Genesis.<br/>
		/// </remarks>
		float DustRainFadeSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreakDistortionChangeSpeed: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.1 in Excalibur, Roboto, 0.05 in Genesis.<br/>
		/// </remarks>
		float StreakDistortionChangeSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactMagnitudeScalar: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 2.237 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float ImpactMagnitudeScalar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RainFadeStartValue: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.3 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float RainFadeStartValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReflectXAxisEffectParam_RightWheels: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 1.0 in Excalibur.<br/>
		/// </remarks>
		float ReflectXAxisEffectParam_RightWheels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirtRainFadeSpeed: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 1e-06 in Excalibur, Roboto, 0.01 in Genesis.<br/>
		/// </remarks>
		float DirtRainFadeSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TireHeatBlendSpeed: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.4 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float TireHeatBlendSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultDustFactor: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.01 in Excalibur, Roboto, 0.0 in Genesis.<br/>
		/// </remarks>
		float DefaultDustFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DustRainFadeLimit: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.5 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float DustRainFadeLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LateralSlipToDriftScalar: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.02 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float LateralSlipToDriftScalar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultDirtFactor: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float DefaultDirtFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighSpeedThreshold: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 75.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float HighSpeedThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreakBuildupSpeed: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.001 in Excalibur, Roboto, 0.01 in Genesis.<br/>
		/// </remarks>
		float StreakBuildupSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreakDistortionDropSpeed: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.02 in Excalibur, Roboto, 0.01 in Genesis.<br/>
		/// </remarks>
		float StreakDistortionDropSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BurnoutThreshold: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.1 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float BurnoutThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LongSlipToBurnoutScaleMultiplier: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.2 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float LongSlipToBurnoutScaleMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReflectXAxisEffectParam_LeftWheels: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: -1.0 in Excalibur.<br/>
		/// </remarks>
		float ReflectXAxisEffectParam_LeftWheels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RainFadeSpeed: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 1000.0 in Excalibur, Roboto, 0.01 in Genesis.<br/>
		/// </remarks>
		float RainFadeSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreakDistortionLimit: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.5 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float StreakDistortionLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedScalarForFrontWheelTireBurstEffects: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.8 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float SpeedScalarForFrontWheelTireBurstEffects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOffroad: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0.0 in Jupiter.<br/>
		/// </remarks>
		float IsOffroad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurboAccesoryThreshold: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0.7 in Jupiter.<br/>
		/// </remarks>
		float TurboAccesoryThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TumbleEffect: 'EffectBlueprint' in Jupiter, Roboto.<br/>
		/// Flags: none in Jupiter, Roboto.<br/>
		/// </remarks>
		IEffectBlueprint? TumbleEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpEffect: 'EffectBlueprint' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IEffectBlueprint? JumpEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultBackfire: 'BackfireCustomization' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IBackfireCustomization? DefaultBackfire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackfireCustomizationOptions: 'BackfireCustomizationOptionList' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IBackfireCustomizationOptionList? BackfireCustomizationOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
