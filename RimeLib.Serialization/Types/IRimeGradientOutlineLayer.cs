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
	/// RimeGradientOutlineLayer, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IRimeGradientOutlineLayer :
		IRimeOutlineLayer
	{
		/// <summary>
		/// The type of RimeGradientOutlineLayer.StartColor, which differs between games.
		/// </summary>
		/// <remarks>
		/// IColorListValue: 'ColorListValue' from Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// IVec4: 'Vec4' from Casablanca.<br/>
		/// </remarks>
		public union StartColorUnion(IColorListValue, IVec4);

		/// <summary>
		/// The type of RimeGradientOutlineLayer.EndColor, which differs between games.
		/// </summary>
		/// <remarks>
		/// IColorListValue: 'ColorListValue' from Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// IVec4: 'Vec4' from Casablanca.<br/>
		/// </remarks>
		public union EndColorUnion(IColorListValue, IVec4);

		/// <remarks>
		/// Direction: 'RimeGradientDirection' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		RimeGradientDirection Direction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndAlpha: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float EndAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartColor: 'ColorListValue' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Vec4' in Casablanca.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Beyond, Excalibur, FC25, FC26, Madden25, Talladega, { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Casablanca, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, AccessibleAsset: null, SelectedColorId: "", Asset: null } in Dingo_1.0.32.5, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null } in Glacier, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Kingston, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, SelectedColorId: "", Asset: null } in Morrison, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "00000000-0000-0000-0000-000000000000" } in PVZGW3, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, Asset: null, SelectedColorId: "00000000-0000-0000-0000-000000000000" } in Roboto.<br/>
		/// </remarks>
		StartColorUnion StartColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndColor: 'ColorListValue' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Vec4' in Casablanca.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Beyond, Excalibur, FC25, FC26, Madden25, Talladega, { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Casablanca, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, AccessibleAsset: null, SelectedColorId: "", Asset: null } in Dingo_1.0.32.5, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null } in Glacier, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Kingston, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, SelectedColorId: "", Asset: null } in Morrison, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "00000000-0000-0000-0000-000000000000" } in PVZGW3, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, Asset: null, SelectedColorId: "00000000-0000-0000-0000-000000000000" } in Roboto.<br/>
		/// </remarks>
		EndColorUnion EndColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartAlpha: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float StartAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x70c1fbb3: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x70c1fbb3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb71fc1d9: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xb71fc1d9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbff3850d: 'ColorListValue' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, Asset: null, SelectedColorId: "" } in Dingo.<br/>
		/// </remarks>
		IColorListValue _field_0xbff3850d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5a609984: 'ColorListValue' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, Asset: null, SelectedColorId: "" } in Dingo.<br/>
		/// </remarks>
		IColorListValue _field_0x5a609984
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
