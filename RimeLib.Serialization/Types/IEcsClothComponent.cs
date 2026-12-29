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
	/// EcsClothComponent, declared in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IEcsClothComponent :
		IEcsComponent
	{
		/// <remarks>
		/// Cloth: 'ClothAsset' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IClothAsset? Cloth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothWrapping: 'ClothWrappingAsset' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IClothWrappingAsset? ClothWrapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothConfiguration: 'ClothParams' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { ActivationRadius: { Low: 250.0, Medium: 250.0, High: 250.0, Ultra: 250.0 }, SmoothBlendOutDistance: { Low: 50.0, Medium: 50.0, High: 50.0, Ultra: 50.0 }, AerodynamicEffectScale: 1.0, ExternalWindScale: 1.0, UseForBoundingBoxCalculations: false, SupportsPenetrationResolution: true, SolveOnRenderSide: false } in Beyond, Excalibur, FC25, FC26, Madden25, { SmoothBlendOutDistance: { Low: 50.0, Medium: 50.0, High: 50.0, Ultra: 50.0 }, ActivationRadius: { Low: 250.0, Medium: 250.0, High: 250.0, Ultra: 250.0 }, AerodynamicEffectScale: 1.0, ExternalWindScale: 1.0, UseForBoundingBoxCalculations: false, SolveOnRenderSide: false, SupportsPenetrationResolution: true } in Glacier, { ActivationRadius: { Low: 250.0, Medium: 250.0, High: 250.0, Ultra: 250.0 }, SmoothBlendOutDistance: { Low: 50.0, Medium: 50.0, High: 50.0, Ultra: 50.0 }, ExternalWindScale: 1.0, AerodynamicEffectScale: 1.0, SupportsPenetrationResolution: true, UseForBoundingBoxCalculations: false, SolveOnRenderSide: false } in Morrison.<br/>
		/// </remarks>
		IClothParams ClothConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
