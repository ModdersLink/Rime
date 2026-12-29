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
	/// FilmicEffectsComponentData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IFilmicEffectsComponentData :
		IVisualEnvironmentComponentData
	{
		/// <summary>
		/// The type of FilmicEffectsComponentData.HeatRippleTexture, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureBaseAsset?: 'TextureBaseAsset' from Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// ITextureAsset?: 'TextureAsset' from Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		public union HeatRippleTextureUnion(ITextureBaseAsset?, ITextureAsset?);

		/// <remarks>
		/// DepthFlashAtmosColor: 'Vec3' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.24, y: 0.33, z: 0.36 } in Beyond, Casablanca, Contact, DAI, Dingo, Excalibur, FC25, FC26, Genesis, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, { X: 0.24, Y: 0.33, Z: 0.36 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 DepthFlashAtmosColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatRippleTexture: 'TextureBaseAsset' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'TextureAsset' in Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		HeatRippleTextureUnion HeatRippleTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatRippleNearGain: 'Float32' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float HeatRippleNearGain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatRippleNearDistance: 'Float32' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 2000.0 in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float HeatRippleNearDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChromaticAbberationAspectRatio: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.5 in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, 1.0 in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		float ChromaticAbberationAspectRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceBlurHalfDistance: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 40000.0 in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float DistanceBlurHalfDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatRippleHorizontalSpeed: 'Float32' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float HeatRippleHorizontalSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VignettingFalloff: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 10.0 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float VignettingFalloff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrameFlashGain: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.02 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float FrameFlashGain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChromaticAbberationScale: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.003 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ChromaticAbberationScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LensDistortionGain: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float LensDistortionGain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatRippleVerticalSpeed: 'Float32' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.025 in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float HeatRippleVerticalSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatRippleGain: 'Float32' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.01 in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float HeatRippleGain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LensDistortionCubicGain: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float LensDistortionCubicGain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagOverride0: 'UInt32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		uint FieldFlagOverride0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DepthFlashHalfDistance: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 40000.0 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float DepthFlashHalfDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatRippleFarGain: 'Float32' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float HeatRippleFarGain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatRippleFarDistance: 'Float32' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 3500.0 in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float HeatRippleFarDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatRippleNoiseScale: 'Float32' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 5.0 in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float HeatRippleNoiseScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VignettingLuminancePercent: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.5 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float VignettingLuminancePercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LensDistortionStretch: 'Float32' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Kingston, Madden25, Morrison, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Walrus.<br/>
		/// </remarks>
		float LensDistortionStretch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceBlurGain: 'Float32' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float DistanceBlurGain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDepthFlash: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableDepthFlash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDistanceBlur: 'Boolean' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableDistanceBlur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableVignetting: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableVignetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableChromaticAbberation: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableChromaticAbberation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableHeatRipple: 'Boolean' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableHeatRipple
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableLensDistortion: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableLensDistortion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFrameFlash: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableFrameFlash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeBlurGain: 'Float32' in Casablanca, Contact, DAI, FC25, FC26, Genesis, Incom, Madden25, Madden26, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, FC25, Genesis, Incom, Madden25, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in FC26, Madden26.<br/>
		/// Default: 1.0 in Casablanca, Contact, DAI, FC25, FC26, Genesis, Incom, Madden25, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float EdgeBlurGain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeBlurDepthTargetScale: 'Float32' in Casablanca, Contact, DAI, FC25, FC26, Genesis, Incom, Madden25, Madden26, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, FC25, Genesis, Incom, Madden25, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in FC26, Madden26.<br/>
		/// Default: 1000.0 in Casablanca, Contact, DAI, FC25, FC26, Genesis, Incom, Madden25, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float EdgeBlurDepthTargetScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeBlurFadeNearDepth: 'Float32' in Casablanca, Contact, DAI, FC25, FC26, Genesis, Incom, Madden25, Madden26, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, FC25, Genesis, Incom, Madden25, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, FC25, FC26, Genesis, Incom, Madden25, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float EdgeBlurFadeNearDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeBlurFadeFarDepth: 'Float32' in Casablanca, Contact, DAI, FC25, FC26, Genesis, Incom, Madden25, Madden26, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, FC25, Genesis, Incom, Madden25, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in FC26, Madden26.<br/>
		/// Default: 4000.0 in Casablanca, Contact, DAI, FC25, FC26, Genesis, Incom, Madden25, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float EdgeBlurFadeFarDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeBlurMatteDilateSize: 'Float32' in Casablanca, Contact, DAI, FC25, FC26, Genesis, Incom, Madden25, Madden26, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, FC25, Genesis, Incom, Madden25, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in FC26, Madden26.<br/>
		/// Default: 1.0 in Casablanca, Contact, DAI, FC25, FC26, Genesis, Incom, Madden25, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float EdgeBlurMatteDilateSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeBlurMatteBlurKernelSize: 'Float32' in Casablanca, Contact, DAI, FC25, FC26, Genesis, Incom, Madden25, Madden26, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, FC25, Genesis, Incom, Madden25, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in FC26, Madden26.<br/>
		/// Default: 1.0 in Casablanca, Contact, DAI, FC25, FC26, Genesis, Incom, Madden25, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float EdgeBlurMatteBlurKernelSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableEdgeBlur: 'Boolean' in Casablanca, Contact, DAI, FC25, FC26, Genesis, Incom, Madden25, Madden26, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, FC25, Genesis, Incom, Madden25, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in FC26, Madden26.<br/>
		/// Default: false in Casablanca, Contact, DAI, FC25, FC26, Genesis, Incom, Madden25, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableEdgeBlur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagOverride1: 'UInt8' in Casablanca, Contact, FC25, FC26, Glacier, Incom, Madden25, Madden26, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, FC25, Incom, Madden25, Walrus, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Casablanca, Contact, FC25, FC26, Glacier, Incom, Madden25, Walrus.<br/>
		/// </remarks>
		byte FieldFlagOverride1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: 0 in DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrameFlashThresholdMin: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		float FrameFlashThresholdMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DepthFlashAtmosMix: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		float DepthFlashAtmosMix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DepthFlashExponent: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2.0 in DAI.<br/>
		/// </remarks>
		float DepthFlashExponent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceBlurExponent: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2.0 in DAI.<br/>
		/// </remarks>
		float DistanceBlurExponent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x62799854: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x62799854
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4bc90e89: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x4bc90e89
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x487e2adc: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x487e2adc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x821f2619: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 10.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x821f2619
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2368ee5c: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x2368ee5c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4caca385: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x4caca385
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfd7835fe: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xfd7835fe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa3df7477: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 40000.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xa3df7477
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb6ffc67c: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xb6ffc67c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x933762ec: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.5 in Dingo.<br/>
		/// </remarks>
		float _field_0x933762ec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb8f8118f: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.02 in Dingo.<br/>
		/// </remarks>
		float _field_0xb8f8118f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChromaticAbberationMaxSamples: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		uint ChromaticAbberationMaxSamples
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x36ea625f: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x36ea625f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9abbc4fa: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x9abbc4fa
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa803ccfa: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.003 in Dingo.<br/>
		/// </remarks>
		float _field_0xa803ccfa
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa8db7857: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xa8db7857
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x97ab1b63: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x97ab1b63
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe79cdc46: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xe79cdc46
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x90f559f8: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x90f559f8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe871a3d9: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xe871a3d9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x593f2a42: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x593f2a42
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChromaticAbberationScaleMultiply: 'Float32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 1.0 in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		float ChromaticAbberationScaleMultiply
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LensDistortionCenterScaleWidth: 'Float32' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 1.0 in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float LensDistortionCenterScaleWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LensDistortionCenterAttenuation: 'Float32' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.0 in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float LensDistortionCenterAttenuation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LensDistortionCenterScaleHeight: 'Float32' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 1.0 in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float LensDistortionCenterScaleHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChromaticAbberationAttenuation: 'Float32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0.0 in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		float ChromaticAbberationAttenuation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableChromaticAbberationNoise: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool EnableChromaticAbberationNoise
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChromaticAberrationColor1: 'Vec3' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: { x: 1.0, y: 0.0, z: 0.0 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IVec3 ChromaticAberrationColor1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChromaticAberrationColor2: 'Vec3' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IVec3 ChromaticAberrationColor2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChromaticAberrationColorControlEnable: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool ChromaticAberrationColorControlEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
