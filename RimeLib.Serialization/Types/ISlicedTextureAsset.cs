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
	/// SlicedTextureAsset, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ISlicedTextureAsset :
		ITextureAsset,
		IRimeTextureAsset
	{
		/// <remarks>
		/// Slices: 'SlicedTextureBorder' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in Casablanca, PVZGW3, Roboto.<br/>
		/// Default: { Right: 0, Top: 0, Bottom: 0, Left: 0 } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Talladega, { Top: 0, Bottom: 0, Left: 0, Right: 0 } in Casablanca, PVZGW3, { bottom: 0, top: 0, Left: 0, Right: 0 } in Dingo, { Bottom: 0, Left: 0, Top: 0, Right: 0 } in Dingo_1.0.32.5, { Left: 0, Right: 0, Top: 0, Bottom: 0 } in Glacier, { Bottom: 0, Right: 0, Left: 0, Top: 0 } in Morrison, { Right: 0, Bottom: 0, Left: 0, Top: 0 } in Roboto.<br/>
		/// </remarks>
		ISlicedTextureBorder Slices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Padding: 'SlicedTextureBorder' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in Casablanca, PVZGW3, Roboto.<br/>
		/// Default: { Right: 0, Top: 0, Bottom: 0, Left: 0 } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Talladega, { Top: 0, Bottom: 0, Left: 0, Right: 0 } in Casablanca, PVZGW3, { bottom: 0, top: 0, Left: 0, Right: 0 } in Dingo, { Bottom: 0, Left: 0, Top: 0, Right: 0 } in Dingo_1.0.32.5, { Left: 0, Right: 0, Top: 0, Bottom: 0 } in Glacier, { Bottom: 0, Right: 0, Left: 0, Top: 0 } in Morrison, { Right: 0, Bottom: 0, Left: 0, Top: 0 } in Roboto.<br/>
		/// </remarks>
		ISlicedTextureBorder Padding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalRepeat: 'SlicedTextureRepeatMode' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		SlicedTextureRepeatMode HorizontalRepeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalRepeat: 'SlicedTextureRepeatMode' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		SlicedTextureRepeatMode VerticalRepeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FillCenter: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool FillCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xaa0cbb29: 'SlicedTextureRepeatMode' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		SlicedTextureRepeatMode _field_0xaa0cbb29
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3863b19a: 'SlicedTextureRepeatMode' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		SlicedTextureRepeatMode _field_0x3863b19a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
